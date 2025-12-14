using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using AppCar.AppData;

namespace AppCar.Pages
{
    public partial class managerPage : Page
    {
        private List<OrderViewModel> _allOrders = new List<OrderViewModel>();

        public class OrderViewModel
        {
            public int orderID { get; set; }
            public DateTime? date { get; set; }
            public string price { get; set; }
            public string ClientName { get; set; }
            public string FormattedDate => date?.ToString("dd.MM.yyyy") ?? "Нет даты";
            public decimal PriceAsDecimal => decimal.TryParse(price, out decimal result) ? result : 0;
        }

        public managerPage()
        {
            InitializeComponent();
            DataListBox.ItemTemplate = (DataTemplate)Resources["OrdersTemplate"];
            ListTitleMP.Text = "Заказы";
            LoadOrders();
            SearchTextBox.TextChanged += SearchTextBox_TextChanged;
            SortComboBox.SelectionChanged += SortComboBox_SelectionChanged;
            SetUserNameMP();
        }

        // Обработчики кнопок меню
        private void btnCarsMP_Click(object sender, RoutedEventArgs e)
        {
            DataListBox.ItemTemplate = (DataTemplate)Resources["CarsTemplate"];
            ListTitleMP.Text = "Автомобили";
            LoadCars();
        }

        private void btnRoutsMP_Click(object sender, RoutedEventArgs e)
        {
            DataListBox.ItemTemplate = (DataTemplate)Resources["RoutsTemplate"];
            ListTitleMP.Text = "Маршруты";
            LoadRouts();
        }

        private void btnOrdersMP_Click(object sender, RoutedEventArgs e)
        {
            DataListBox.ItemTemplate = (DataTemplate)Resources["OrdersTemplate"];
            ListTitleMP.Text = "Заказы";
            LoadOrders();
        }

        private void btnClientsMP_Click(object sender, RoutedEventArgs e)
        {
            DataListBox.ItemTemplate = (DataTemplate)Resources["ClientsTemplate"];
            ListTitleMP.Text = "Клиенты";
            LoadClients();
        }

        private void btnDriversMP_Click(object sender, RoutedEventArgs e)
        {
            DataListBox.ItemTemplate = (DataTemplate)Resources["DriversTemplate"];
            ListTitleMP.Text = "Водители";
            LoadDrivers();
        }

        private void btnExitMP_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new authorizationPage());
        }

        // Методы загрузки данных
        private void LoadCars()
        {
            using (var db = new Motor_companyEntities())
            {
                var cars = db.auto
                    .Select(a => new
                    {
                        a.brand,
                        a.model,
                        Availibility = a.auto_status.status,
                        a.gosnomer
                    })
                    .ToList();

                DataListBox.ItemsSource = cars;
            }
        }

        private void LoadRouts()
        {
            using (var db = new Motor_companyEntities())
            {
                DataListBox.ItemsSource = db.route.ToList();
            }
        }

        private void LoadOrders()
        {
            using (var db = new Motor_companyEntities())
            {
                _allOrders = db.order
                    .Select(o => new OrderViewModel
                    {
                        orderID = o.orderID,
                        date = o.date,
                        price = o.price,
                        ClientName = o.client.company_name.company_name1
                    })
                    .ToList();

                ApplySearchAndSort();
            }
        }

        private void LoadClients()
        {
            using (var db = new Motor_companyEntities())
            {
                var clients = db.client
                    .Select(c => new
                    {
                        c.clientID,
                        c.phone_number,
                        FirmName = c.company_name.company_name1,
                        c.contact_person
                    })
                    .ToList();

                DataListBox.ItemsSource = clients;
            }
        }

        private void LoadDrivers()
        {
            using (var db = new Motor_companyEntities())
            {
                DataListBox.ItemsSource = db.driver.ToList();
            }
        }

        // Поиск и сортировка
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (DataListBox.ItemTemplate?.Equals(Resources["OrdersTemplate"]) == true)
            {
                ApplySearchAndSort();
            }
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataListBox.ItemTemplate?.Equals(Resources["OrdersTemplate"]) == true)
            {
                ApplySearchAndSort();
            }
        }

        private void ApplySearchAndSort()
        {
            if (DataListBox.ItemTemplate?.Equals(Resources["OrdersTemplate"]) != true)
                return;

            string searchText = SearchTextBox.Text.ToLower();

            IEnumerable<OrderViewModel> filtered;

            if (string.IsNullOrWhiteSpace(searchText))
            {
                filtered = _allOrders;
            }
            else
            {
                filtered = _allOrders.Where(o =>
                    o.orderID.ToString().Contains(searchText) ||
                    (o.ClientName ?? "").ToLower().Contains(searchText) ||
                    (o.price ?? "").ToLower().Contains(searchText) ||
                    o.FormattedDate.ToLower().Contains(searchText)
                );
            }

            var sorted = ApplySorting(filtered);
            DataListBox.ItemsSource = sorted.ToList();
        }

        private IEnumerable<OrderViewModel> ApplySorting(IEnumerable<OrderViewModel> orders)
        {
            if (SortComboBox.SelectedIndex == 1)
            {
                return orders.OrderBy(o => o.orderID);
            }
            else if (SortComboBox.SelectedIndex == 2)
            {
                return orders.OrderBy(o => o.ClientName);
            }
            else if (SortComboBox.SelectedIndex == 3)
            {
                return orders.OrderByDescending(o => o.ClientName);
            }
            else if (SortComboBox.SelectedIndex == 4)
            {
                return orders.OrderByDescending(o => o.date ?? DateTime.MinValue);
            }
            else
            {
                return orders.OrderBy(o => o.orderID);
            }
        }

        // Измененная кнопка "Детали"
        private void btnAddMP_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем, что выбран элемент в ListBox
            if (DataListBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите элемент для просмотра деталей", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Получаем ID выбранного заказа
            int selectedOrderId = 0;

            if (DataListBox.ItemTemplate?.Equals(Resources["OrdersTemplate"]) == true &&
                DataListBox.SelectedItem is OrderViewModel order)
            {
                selectedOrderId = order.orderID;
            }
            else if (DataListBox.ItemTemplate?.Equals(Resources["ClientsTemplate"]) == true)
            {
                dynamic client = DataListBox.SelectedItem;
                selectedOrderId = client.clientID;
            }
            else if (DataListBox.ItemTemplate?.Equals(Resources["DriversTemplate"]) == true)
            {
                dynamic driver = DataListBox.SelectedItem;
                selectedOrderId = driver.driverID;
            }

            // Переходим на страницу деталей, передавая ID выбранного элемента
            NavigationService.Navigate(new detailsPage(selectedOrderId, GetCurrentListType()));
        }

        // Вспомогательный метод для определения типа списка
        private string GetCurrentListType()
        {
            if (DataListBox.ItemTemplate?.Equals(Resources["OrdersTemplate"]) == true)
                return "Orders";
            else if (DataListBox.ItemTemplate?.Equals(Resources["ClientsTemplate"]) == true)
                return "Clients";
            else if (DataListBox.ItemTemplate?.Equals(Resources["DriversTemplate"]) == true)
                return "Drivers";
            else if (DataListBox.ItemTemplate?.Equals(Resources["CarsTemplate"]) == true)
                return "Cars";
            else if (DataListBox.ItemTemplate?.Equals(Resources["RoutsTemplate"]) == true)
                return "Routs";
            else
                return "Unknown";
        }

        private void SetUserNameMP()
        {
            try
            {
                if (!string.IsNullOrEmpty(CurrentUser.Instance.Name))
                {
                    UserNameRunMP.Text = CurrentUser.Instance.Name;
                    WelcomeTextMP.Visibility = Visibility.Visible;
                }
                else
                {
                    WelcomeTextMP.Visibility = Visibility.Collapsed;
                    UserNameRunMP.Text = "Гость";
                }
            }
            catch (Exception ex)
            {
                WelcomeTextMP.Visibility = Visibility.Collapsed;
                MessageBox.Show($"Ошибка при установке имени: {ex.Message}");
            }
        }
    }
}