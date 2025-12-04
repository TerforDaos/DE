using System.Windows;

namespace ShoeStore
{
    public partial class MainWindow : Window
    {
        private readonly string _connectionString;
        private readonly string _userRole;
        private readonly string _userFullName;

        public MainWindow(string connectionString, string userRole, string userFullName)
        {
            InitializeComponent();
            _connectionString = connectionString;
            _userRole = userRole;
            _userFullName = userFullName;
            SetupUI();
        }

        private void SetupUI()
        {
            Title = $"Система управления ООО «Обувь» - {_userRole} ({_userFullName})";

            if (_userRole == "Администратор")
            {
                AdminPanelBtn.Visibility = Visibility.Visible;
                OrdersBtn.Visibility = Visibility.Visible;
            }
            else if (_userRole == "Менеджер")
            {
                AdminPanelBtn.Visibility = Visibility.Collapsed;
                OrdersBtn.Visibility = Visibility.Visible;
            }
            else
            {
                AdminPanelBtn.Visibility = Visibility.Collapsed;
                OrdersBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void ProductsBtn_Click(object sender, RoutedEventArgs e)
        {
            ProductsWindow productsWindow = new ProductsWindow(_connectionString, true, _userRole);
            productsWindow.Show();
        }

        private void OrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow ordersWindow = new OrdersWindow(_connectionString, _userRole);
            ordersWindow.Show();
        }

        private void AdminPanelBtn_Click(object sender, RoutedEventArgs e)
        {
            AdminPanelWindow adminPanel = new AdminPanelWindow(_connectionString);
            adminPanel.Show();
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}