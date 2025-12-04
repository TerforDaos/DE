using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace ShoeStore
{
    public partial class AdminPanelWindow : Window
    {
        private readonly string _connectionString;

        public AdminPanelWindow(string connectionString)
        {
            InitializeComponent();
            _connectionString = connectionString;
            LoadAllData();
        }

        private void LoadAllData()
        {
            LoadUsersData();
            LoadProductsData();
            LoadOrdersData();
            LoadDeliveryPointsData();
        }

        private void LoadData(string tableName, DataGrid dataGrid)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = $"SELECT * FROM {tableName}";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dataGrid.ItemsSource = table.DefaultView;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка загрузки {tableName}: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadUsersData() => LoadData("Users", UsersDataGrid);
        private void LoadProductsData() => LoadData("Products", ProductsDataGrid);
        private void LoadOrdersData() => LoadData("Orders", OrdersDataGrid);
        private void LoadDeliveryPointsData() => LoadData("DeliveryPoints", DeliveryPointsDataGrid);
    }
}