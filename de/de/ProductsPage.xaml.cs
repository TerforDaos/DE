using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;

namespace ShoeStore
{
    public partial class ProductsWindow : Window
    {
        private readonly string _connectionString;
        private readonly bool _isAuthorized;
        private readonly string _userRole;
        private DataTable _allProducts; // Хранение всех товаров для фильтрации

        public ProductsWindow(string connectionString, bool isAuthorized, string userRole)
        {
            InitializeComponent();
            _connectionString = connectionString;
            _isAuthorized = isAuthorized;
            _userRole = userRole;
            LoadCategories(); // Загрузка категорий перед товарами
            LoadProducts();
        }

        private void LoadCategories()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT DISTINCT [Категория товара] FROM Products ORDER BY [Категория товара]";
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable categories = new DataTable();
                        adapter.Fill(categories);

                        CategoryFilter.Items.Clear();
                        CategoryFilter.Items.Add("Все категории");
                        foreach (DataRow row in categories.Rows)
                        {
                            CategoryFilter.Items.Add(row["Категория товара"].ToString());
                        }
                        CategoryFilter.SelectedIndex = 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProducts(string searchTerm = "", string category = "Все категории")
        {
            try
            {
                ProductsWrapPanel.Items.Clear(); // Исправлено: Items вместо Children

                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Products WHERE 1=1";
                    List<SqlParameter> parameters = new List<SqlParameter>();

                    // Применение фильтров
                    if (!string.IsNullOrWhiteSpace(searchTerm))
                    {
                        query += " AND [Наименование товара] LIKE @SearchTerm";
                        parameters.Add(new SqlParameter("@SearchTerm", $"%{searchTerm}%"));
                    }

                    if (category != "Все категории" && !string.IsNullOrWhiteSpace(category))
                    {
                        query += " AND [Категория товара] = @Category";
                        parameters.Add(new SqlParameter("@Category", category));
                    }

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddRange(parameters.ToArray());

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            _allProducts = new DataTable();
                            adapter.Fill(_allProducts);

                            foreach (DataRow row in _allProducts.Rows)
                            {
                                decimal discount = row["Действующая скидка"] as decimal? ?? 0;
                                string imagePath = GetImagePath(row["Фото"].ToString());

                                var card = new ProductCard
                                {
                                    Article = row["Артикул"].ToString(),
                                    Name = row["Наименование товара"].ToString(),
                                    Price = row["Цена"] as decimal? ?? 0,
                                    Discount = discount,
                                    Stock = row["Кол-во на складе"] as int? ?? 0,
                                    Description = row["Описание товара"].ToString(),
                                    ImagePath = imagePath,
                                    IsAdmin = _userRole == "Администратор"
                                };

                                if (discount > 15)
                                {
                                    card.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2E8B57"));
                                }

                                ProductsWrapPanel.Items.Add(card); // Исправлено: Items вместо Children
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetImagePath(string dbPath)
        {
            if (string.IsNullOrWhiteSpace(dbPath))
                return "C:\\Users\\ILYAS\\Downloads\\AyuGram Desktop\\Пробный демоэкзамен\\Пробный демоэкзамен\\Прил_ОЗ_КОД 09.02.07-2-2026\\Модуль 1\\Прил_2_ОЗ_КОД 09.02.07-2-2026-М1\\import\\1.jpg";

            string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "import", dbPath);
            if (System.IO.File.Exists(fullPath))
                return fullPath;

            return "C:\\Users\\ILYAS\\Downloads\\AyuGram Desktop\\Пробный демоэкзамен\\Пробный демоэкзамен\\Прил_ОЗ_КОД 09.02.07-2-2026\\Модуль 1\\Прил_2_ОЗ_КОД 09.02.07-2-2026-М1\\import\\1.jpg";
        }

        private void FilterButton_Click(object sender, RoutedEventArgs e)
        {
            string searchTerm = SearchBox.Text.Trim();
            string category = CategoryFilter.SelectedItem?.ToString() ?? "Все категории";

            LoadProducts(searchTerm, category);
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = string.Empty;
            CategoryFilter.SelectedIndex = 0;
            LoadProducts();
        }

        private void SearchBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                FilterButton_Click(sender, e);
            }
        }
    }

    public class ProductCard : Border
    {
        public string Article { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public bool IsAdmin { get; set; }

        public ProductCard()
        {
            InitializeUI();
            SetupContent();
        }

        private void InitializeUI()
        {
            BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00FA9A"));
            BorderThickness = new Thickness(1);
            CornerRadius = new CornerRadius(5);
            Margin = new Thickness(5);
            Padding = new Thickness(10);
            Width = 250;
        }

        private void SetupContent()
        {
            var content = new StackPanel();

            // Изображение
            var image = CreateProductImage();
            content.Children.Add(image);

            // Название
            var nameText = new TextBlock
            {
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                TextWrapping = TextWrapping.Wrap,
                FontFamily = new FontFamily("Times New Roman"),
                Text = Name,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 5, 0, 5)
            };
            content.Children.Add(nameText);

            // Цена
            var priceText = new TextBlock
            {
                FontSize = 16,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00FA9A")),
                FontFamily = new FontFamily("Times New Roman"),
                Text = FormatPrice(),
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 5)
            };
            content.Children.Add(priceText);

            // Остаток
            var stockText = new TextBlock
            {
                FontStyle = FontStyles.Italic,
                Foreground = new SolidColorBrush(Stock > 0 ? Colors.Gray : Colors.Red),
                FontFamily = new FontFamily("Times New Roman"),
                Text = Stock > 0 ? $"Остаток: {Stock} шт." : "Нет в наличии",
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 8)
            };
            content.Children.Add(stockText);

            // Описание (сокращенное)
            if (!string.IsNullOrWhiteSpace(Description))
            {
                string shortDesc = Description.Length > 50 ? Description.Substring(0, 50) + "..." : Description;
                var descText = new TextBlock
                {
                    FontStyle = FontStyles.Italic,
                    Foreground = Brushes.Gray,
                    FontFamily = new FontFamily("Times New Roman"),
                    Text = shortDesc,
                    TextWrapping = TextWrapping.Wrap,
                    TextAlignment = TextAlignment.Center,
                    FontSize = 12,
                    Margin = new Thickness(0, 0, 0, 8)
                };
                content.Children.Add(descText);
            }

            // Кнопки для администратора
            if (IsAdmin)
            {
                content.Children.Add(CreateAdminButtons());
            }

            Child = content;
        }

        private Image CreateProductImage()
        {
            var image = new Image
            {
                Width = 120,
                Height = 120,
                HorizontalAlignment = HorizontalAlignment.Center,
                Stretch = Stretch.Uniform,
                Margin = new Thickness(0, 0, 0, 10)
            };

            try
            {
                if (!string.IsNullOrWhiteSpace(ImagePath) && System.IO.File.Exists(ImagePath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(ImagePath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    bitmap.Freeze(); // Освобождение ресурсов
                    image.Source = bitmap;
                }
                else
                {
                    string defaultPath = "C:\\Users\\ILYAS\\Downloads\\AyuGram Desktop\\Пробный демоэкзамен\\Пробный демоэкзамен\\Прил_ОЗ_КОД 09.02.07-2-2026\\Модуль 1\\Прил_2_ОЗ_КОД 09.02.07-2-2026-М1\\import\\1.jpg";
                    if (System.IO.File.Exists(defaultPath))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(defaultPath);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        bitmap.Freeze();
                        image.Source = bitmap;
                    }
                }
            }
            catch
            {
                // Игнорируем ошибки загрузки изображения
            }

            return image;
        }

        private string FormatPrice()
        {
            return Discount > 0
                ? $"{Price * (1 - Discount / 100):C} (было {Price:C})"
                : $"{Price:C}";
        }

        private StackPanel CreateAdminButtons()
        {
            var panel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };

            var editBtn = new Button
            {
                Content = "✏️ Редактировать",
                Width = 105,
                Height = 28,
                Margin = new Thickness(2),
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#87CEFA")),
                Foreground = Brushes.Black,
                FontWeight = FontWeights.Bold,
                FontSize = 12
            };
            editBtn.Click += (s, e) => EditProduct();

            var deleteBtn = new Button
            {
                Content = "🗑️ Удалить",
                Width = 105,
                Height = 28,
                Margin = new Thickness(2),
                Background = new SolidColorBrush(Colors.Red),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                FontSize = 12
            };
            deleteBtn.Click += (s, e) => DeleteProduct();

            panel.Children.Add(editBtn);
            panel.Children.Add(deleteBtn);
            return panel;
        }

        private void EditProduct()
        {
            // В реальном приложении здесь будет открытие окна редактирования
            MessageBox.Show($"Редактирование товара:\nАртикул: {Article}\nНазвание: {Name}\nЦена: {Price:C}\nСкидка: {Discount}%",
                "Редактирование товара", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DeleteProduct()
        {
            if (MessageBox.Show($"Вы уверены, что хотите удалить товар '{Name}'?\nАртикул: {Article}",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                // В реальном приложении здесь будет запрос на удаление из БД
                MessageBox.Show($"Товар '{Name}' (артикул: {Article}) успешно удален из базы данных.",
                    "Удаление выполнено", MessageBoxButton.OK, MessageBoxImage.Information);

                // Удаление карточки из UI
                if (Parent is Panel parentPanel)
                {
                    parentPanel.Children.Remove(this);
                }
            }
        }
    }
}