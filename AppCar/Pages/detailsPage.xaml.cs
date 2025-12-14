using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AppCar.AppData;

namespace AppCar.Pages
{
    public partial class detailsPage : Page
    {
        private int _itemId;
        private string _listType;

        public detailsPage(int itemId, string listType)
        {
            InitializeComponent();
            _itemId = itemId;
            _listType = listType;
            LoadItemDetails();
        }

        public detailsPage()
        {
            InitializeComponent();
        }

        private void LoadItemDetails()
        {
            try
            {
                using (var db = new Motor_companyEntities())
                {
                    switch (_listType)
                    {
                        case "Orders":
                            LoadOrderDetails(db);
                            break;
                        case "Clients":
                            LoadClientDetails(db);
                            break;
                        case "Drivers":
                            LoadDriverDetails(db);
                            break;
                        case "Cars":
                            LoadCarDetails(db);
                            break;
                        case "Routs":
                            LoadRouteDetails(db);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadOrderDetails(Motor_companyEntities db)
        {
            // Сначала получаем данные без форматирования строк
            var order = db.order
                .Where(o => o.orderID == _itemId)
                .Select(o => new
                {
                    o.orderID,
                    o.date,
                    o.price,
                    ClientName = o.client.company_name.company_name1,
                    ClientType = o.client.client_type.client_type1,
                    ContactPerson = o.client.contact_person,
                    Phone = o.client.phone_number,
                    OrderStatus = o.order_status.order_status1,
                    PaymentType = o.payment_type.payment_type1,
                    Trip = o.trip != null ? new
                    {
                        DateTrip = o.trip.date_trip,
                        DriverSurname = o.trip.driver != null ? o.trip.driver.surname : null,
                        DriverName = o.trip.driver != null ? o.trip.driver.name : null,
                        CarBrand = o.trip.auto != null ? o.trip.auto.brand : null,
                        CarModel = o.trip.auto != null ? o.trip.auto.model : null,
                        CarGosnomer = o.trip.auto != null ? o.trip.auto.gosnomer : null,
                        StartPoint = o.trip.route != null ? o.trip.route.start_point : null,
                        EndPoint = o.trip.route != null ? o.trip.route.end_point : null,
                        Distance = o.trip.route != null ? o.trip.route.distance : "0",
                        TripStatus = o.trip.trip_status != null ? o.trip.trip_status.trip_status1 : "Не указан"
                    } : null
                })
                .FirstOrDefault();

            if (order != null)
            {
                var stackPanel = new StackPanel();

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Номер заказа: {order.orderID}",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 10)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Дата заказа: {order.date:dd.MM.yyyy}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Стоимость: {order.price} руб.",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Статус заказа: {order.OrderStatus}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Способ оплаты: {order.PaymentType}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                // Информация о клиенте
                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Клиент: {order.ClientName}",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 10, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Тип клиента: {order.ClientType}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Контактное лицо: {order.ContactPerson}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Телефон: {order.Phone}",
                    Margin = new Thickness(0, 0, 0, 10)
                });

                if (order.Trip != null)
                {
                    // Форматируем строки уже в памяти после получения данных
                    string driverName = order.Trip.DriverSurname != null && order.Trip.DriverName != null
                        ? $"{order.Trip.DriverSurname} {order.Trip.DriverName}"
                        : "Не назначен";

                    string carInfo = order.Trip.CarBrand != null && order.Trip.CarModel != null && order.Trip.CarGosnomer != null
                        ? $"{order.Trip.CarBrand} {order.Trip.CarModel} ({order.Trip.CarGosnomer})"
                        : "Не назначен";

                    string routeInfo = order.Trip.StartPoint != null && order.Trip.EndPoint != null
                        ? $"{order.Trip.StartPoint} → {order.Trip.EndPoint}"
                        : "Не указан";

                    stackPanel.Children.Add(new TextBlock
                    {
                        Text = "Информация о поездке:",
                        FontWeight = FontWeights.Bold,
                        Margin = new Thickness(0, 10, 0, 5)
                    });

                    stackPanel.Children.Add(new TextBlock
                    {
                        Text = $"Дата поездки: {(order.Trip.DateTrip.HasValue ? order.Trip.DateTrip.Value.ToString("dd.MM.yyyy") : "Не указана")}",
                        Margin = new Thickness(0, 0, 0, 5)
                    });

                    stackPanel.Children.Add(new TextBlock
                    {
                        Text = $"Водитель: {driverName}",
                        Margin = new Thickness(0, 0, 0, 5)
                    });

                    stackPanel.Children.Add(new TextBlock
                    {
                        Text = $"Автомобиль: {carInfo}",
                        Margin = new Thickness(0, 0, 0, 5)
                    });

                    stackPanel.Children.Add(new TextBlock
                    {
                        Text = $"Маршрут: {routeInfo}",
                        Margin = new Thickness(0, 0, 0, 5)
                    });

                    stackPanel.Children.Add(new TextBlock
                    {
                        Text = $"Расстояние: {order.Trip.Distance} км",
                        Margin = new Thickness(0, 0, 0, 5)
                    });

                    stackPanel.Children.Add(new TextBlock
                    {
                        Text = $"Статус поездки: {order.Trip.TripStatus}",
                        Margin = new Thickness(0, 0, 0, 10)
                    });
                }

                Border contentBorder = FindName("ContentBorder") as Border;
                if (contentBorder != null)
                {
                    contentBorder.Child = stackPanel;
                }
            }
        }

        private void LoadClientDetails(Motor_companyEntities db)
        {
            // Сначала получаем данные без вычисления суммы
            var client = db.client
                .Where(c => c.clientID == _itemId)
                .Select(c => new
                {
                    c.clientID,
                    c.contact_person,
                    c.phone_number,
                    CompanyName = c.company_name.company_name1,
                    ClientType = c.client_type.client_type1,
                    OrdersCount = c.order.Count,
                    Orders = c.order.ToList() // Загружаем заказы в память
                })
                .FirstOrDefault();

            if (client != null)
            {
                // Теперь вычисляем сумму в памяти
                decimal totalSpent = 0;
                foreach (var order in client.Orders)
                {
                    if (decimal.TryParse(order.price, out decimal price))
                    {
                        totalSpent += price;
                    }
                }

                var stackPanel = new StackPanel();

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"ID клиента: {client.clientID}",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 10)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Компания: {client.CompanyName}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Тип клиента: {client.ClientType}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Контактное лицо: {client.contact_person}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Телефон: {client.phone_number}",
                    Margin = new Thickness(0, 0, 0, 10)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Всего заказов: {client.OrdersCount}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Общая сумма заказов: {totalSpent:N0} руб.",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                Border contentBorder = FindName("ContentBorder") as Border;
                if (contentBorder != null)
                {
                    contentBorder.Child = stackPanel;
                }
            }
        }

        private void LoadDriverDetails(Motor_companyEntities db)
        {
            var driver = db.driver
                .Where(d => d.driverID == _itemId)
                .Select(d => new
                {
                    d.driverID,
                    d.name,
                    d.surname,
                    d.birthday_date,
                    d.driving_license_category,
                    d.experience,
                    TripsCount = d.trip.Count
                })
                .FirstOrDefault();

            if (driver != null)
            {
                var stackPanel = new StackPanel();

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Водитель: {driver.surname} {driver.name}",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 10)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Дата рождения: {driver.birthday_date:dd.MM.yyyy}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Категория прав: {driver.driving_license_category}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Стаж: {driver.experience} лет",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Всего поездок: {driver.TripsCount}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                Border contentBorder = FindName("ContentBorder") as Border;
                if (contentBorder != null)
                {
                    contentBorder.Child = stackPanel;
                }
            }
        }

        private void LoadCarDetails(Motor_companyEntities db)
        {
            var car = db.auto
                .Where(a => a.autoID == _itemId)
                .Select(a => new
                {
                    a.autoID,
                    a.brand,
                    a.model,
                    a.gosnomer,
                    a.year,
                    a.probeg,
                    AutoStatus = a.auto_status.status,
                    AutoType = a.auto_type.auto_type1,
                    TripsCount = a.trip.Count
                })
                .FirstOrDefault();

            if (car != null)
            {
                var stackPanel = new StackPanel();

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"{car.brand} {car.model}",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 10)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Гос. номер: {car.gosnomer}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Год выпуска: {car.year}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Пробег: {car.probeg} км",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Статус: {car.AutoStatus}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Тип: {car.AutoType}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Поездок: {car.TripsCount}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                Border contentBorder = FindName("ContentBorder") as Border;
                if (contentBorder != null)
                {
                    contentBorder.Child = stackPanel;
                }
            }
        }

        private void LoadRouteDetails(Motor_companyEntities db)
        {
            var route = db.route
                .Where(r => r.routeID == _itemId)
                .Select(r => new
                {
                    r.routeID,
                    r.start_point,
                    r.end_point,
                    r.distance,
                    TripsCount = r.trip.Count
                })
                .FirstOrDefault();

            if (route != null)
            {
                var stackPanel = new StackPanel();

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Маршрут №{route.routeID}",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 10)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"От: {route.start_point}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"До: {route.end_point}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Расстояние: {route.distance} км",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Поездок по маршруту: {route.TripsCount}",
                    Margin = new Thickness(0, 0, 0, 5)
                });

                Border contentBorder = FindName("ContentBorder") as Border;
                if (contentBorder != null)
                {
                    contentBorder.Child = stackPanel;
                }
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new managerPage());
        }
    }
}