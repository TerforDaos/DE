using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace ShoeStore
{
    public partial class OrdersWindow : Window
    {
        private readonly string _connectionString;
        private readonly string _userRole;

        public OrdersWindow(string connectionString, string userRole)
        {
            InitializeComponent();
            _connectionString = connectionString;
            _userRole = userRole;
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT 
                            o.[Номер заказа],
                            o.[Дата заказа],
                            u.[ФИО] AS Клиент,
                            o.[Статус заказа],
                            dp.[Адрес] AS [Точка доставки]
                        FROM Orders o
                        INNER JOIN Users u ON o.UserID = u.UserID
                        INNER JOIN DeliveryPoints dp ON o.DeliveryPointID = dp.PointID
                        ORDER BY o.[Номер заказа]";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        OrdersDataGrid.ItemsSource = table.DefaultView;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}