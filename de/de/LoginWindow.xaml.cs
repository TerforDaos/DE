using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ShoeStore
{
    public partial class LoginWindow : Window
    {
        private readonly string _connectionString = "Server=DESKTOP-MN18R1C\\SQLEXPRESS;Database=SHOE;Trusted_Connection=True;TrustServerCertificate=True;";

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (AuthenticateUser(login, password, out string role, out string fullName))
            {
                MainWindow mainWindow = new MainWindow(_connectionString, role, fullName);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool AuthenticateUser(string login, string password, out string role, out string fullName)
        {
            role = string.Empty;
            fullName = string.Empty;

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT [Роль сотрудника], [ФИО] 
                        FROM Users 
                        WHERE [Логин] = @Login AND [Пароль] = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Login", login);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                role = reader["Роль сотрудника"].ToString();
                                fullName = reader["ФИО"].ToString();
                                return true;
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}\nПроверьте правильность строки подключения и доступность сервера.", "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return false;
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            ProductsWindow productsWindow = new ProductsWindow(_connectionString, false, string.Empty);
            productsWindow.Show();
            this.Close();
        }
    }
}