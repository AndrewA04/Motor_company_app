using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AppCar.AppData;
using System.Windows.Media.Imaging;
using ZXing;
using ZXing.Common;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace AppCar.Pages
{
    public partial class driverPage : Page
    {
        // Класс для отображения заказов
        public class DriverOrderViewModel
        {
            public int orderID { get; set; }
            public DateTime? date { get; set; }
            public string price { get; set; }
            public string ClientName { get; set; }

            // Свойство для отображения в ListBox
            public string DisplayText => $"Заказ #{orderID}";

            public string FormattedDate => date?.ToString("dd.MM.yyyy HH:mm") ?? "Дата не указана";
        }

        public driverPage()
        {
            InitializeComponent();
            SetUserNameDP();
            LoadDriverOrders(); // Загружаем поездки по умолчанию
        }

        private void btnExitDP_Click(object sender, RoutedEventArgs e)
        {
            // Очищаем данные пользователя
            CurrentUser.Instance.Clear();
            NavigationService.Navigate(new authorizationPage());
        }

        private void SetUserNameDP()
        {
            try
            {
                if (!string.IsNullOrEmpty(CurrentUser.Instance.Name))
                {
                    UserNameRunDP.Text = CurrentUser.Instance.Name;
                    WelcomeTextDP.Visibility = Visibility.Visible;
                }
                else
                {
                    WelcomeTextDP.Visibility = Visibility.Collapsed;
                    UserNameRunDP.Text = "Гость";
                }
            }
            catch (Exception ex)
            {
                WelcomeTextDP.Visibility = Visibility.Collapsed;
                MessageBox.Show($"Ошибка при установке имени: {ex.Message}");
            }
        }

        // Обработчик для кнопки "Мои поездки"
        private void BtnMyInfoDP_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Показываем заголовок
                ListTitleDP.Text = "Мои поездки";

                // Скрываем QR-код
                QrCodeBorder.Visibility = Visibility.Collapsed;

                // Показываем ListBox
                DataListBoxDP.Visibility = Visibility.Visible;

                // Загружаем данные
                LoadDriverOrders();

                MessageBox.Show("Список поездок загружен", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поездок: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadDriverOrders()
        {
            try
            {
                using (var db = new Motor_companyEntities())
                {
                    // Получаем userID текущего пользователя (водителя)
                    int currentUserId = CurrentUser.Instance.userID;

                    // Получаем заказы, где userID совпадает с ID текущего пользователя
                    var driverOrders = db.order
                        .Where(o => o.userID == currentUserId)
                        .Select(o => new DriverOrderViewModel
                        {
                            orderID = o.orderID,
                            date = o.date,
                            price = o.price,
                            ClientName = o.client.company_name.company_name1
                        })
                        .OrderByDescending(o => o.date)
                        .ToList();

                    DataListBoxDP.ItemsSource = driverOrders;

                    if (driverOrders.Count > 0)
                    {
                        ListTitleDP.Text = $"Мои поездки ({driverOrders.Count})";
                    }
                    else
                    {
                        ListTitleDP.Text = "У вас нет назначенных поездок";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке заказов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);

                DataListBoxDP.ItemsSource = null;
                ListTitleDP.Text = "Ошибка загрузки данных";
            }
        }

        // Метод генерации QR-кода
        private void LoadQR()
        {
            try
            {
                // 1. Создаем генератор QR-кода
                var writer = new BarcodeWriterPixelData
                {
                    Format = BarcodeFormat.QR_CODE,
                    Options = new EncodingOptions
                    {
                        Width = 300,
                        Height = 300,
                        Margin = 1
                    }
                };

                // 2. Текст для QR-кода (можно добавить данные пользователя)
                string userName = CurrentUser.Instance.Name ?? "Водитель";
                string qrText = $"Отчет водителя: {userName}\n" +
                               $"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}\n" +
                               $"ID пользователя: {CurrentUser.Instance.userID}";

                // 3. Генерируем QR-код
                var pixelData = writer.Write(qrText);

                // 4. Создаем изображение для WPF
                var bitmap = new WriteableBitmap(
                    pixelData.Width,
                    pixelData.Height,
                    96, // DPI X
                    96, // DPI Y
                    System.Windows.Media.PixelFormats.Bgra32, // Формат
                    null);

                // 5. Копируем данные в изображение
                bitmap.WritePixels(
                    new Int32Rect(0, 0, pixelData.Width, pixelData.Height),
                    pixelData.Pixels,
                    pixelData.Width * 4, // stride
                    0);

                // 6. Показываем QR-код
                imgQr.Source = bitmap;
                qrInfoText.Text = $"Отчет создан: {DateTime.Now:HH:mm}\nВодитель: {userName}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\n\n" +
                               "Убедитесь, что пакет ZXing.Net установлен!",
                               "Ошибка",
                               MessageBoxButton.OK,
                               MessageBoxImage.Error);
            }
        }

        // Обработчик кнопки "Создать отчет"
        private void BtnMyRoutsDP_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Меняем заголовок
                ListTitleDP.Text = "QR-код отчета";

                // Показываем QR-код
                QrCodeBorder.Visibility = Visibility.Visible;

                // Скрываем ListBox с поездками
                DataListBoxDP.Visibility = Visibility.Collapsed;

                // Генерируем QR-код
                LoadQR();

                MessageBox.Show("QR-код отчета создан", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания отчета: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Метод создания пустого PDF с логотипом
        // Метод создания PDF с логотипом
        // Метод создания PDF с логотипом
        // Метод создания PDF с логотипом
        // Метод создания PDF с логотипом
        // Метод создания PDF с логотипом
        // Метод создания PDF с логотипом
        // Метод создания PDF с логотипом
        // Метод создания PDF с логотипом
        // Метод создания PDF с логотипом
        // Метод создания PDF с логотипом
        private void CreateEmptyPdfWithLogo(DriverOrderViewModel order)
        {
            try
            {
                // Получаем информацию о машине и маршруте из БД
                string carInfo = "Машина: не указана";
                string routeInfo = "Маршрут: не указан";

                using (var db = new Motor_companyEntities())
                {
                    // Получаем информацию о машине и маршруте для данного заказа
                    var tripData = db.order
                        .Where(o => o.orderID == order.orderID)
                        .Join(db.trip,
                            o => o.tripID,
                            t => t.tripID,
                            (o, t) => new { o, t })
                        .Select(combined => new
                        {
                            Auto = combined.t.auto,
                            Route = combined.t.route
                        })
                        .FirstOrDefault();

                    if (tripData != null)
                    {
                        // Информация о машине
                        if (tripData.Auto != null)
                        {
                            carInfo = $"Машина: {tripData.Auto.brand} {tripData.Auto.model}\n" +
                                     $"Гос. номер: {tripData.Auto.gosnomer}";
                        }

                        // Информация о маршруте
                        if (tripData.Route != null)
                        {
                            routeInfo = $"Маршрут: {tripData.Route.start_point} → {tripData.Route.end_point}\n" +
                                       $"Расстояние: {tripData.Route.distance} км";
                        }
                    }
                }

                // Путь для сохранения на рабочем столе
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string fileName = $"Отчет_поездка_{order.orderID}.pdf";
                string filePath = Path.Combine(desktopPath, fileName);

                // Создаем документ формата A4
                Document document = new Document(PageSize.A4);

                // Создаем writer для записи в файл
                PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));

                // Открываем документ для записи
                document.Open();

                // Пробуем загрузить русский шрифт (если есть)
                BaseFont baseFont = null;
                try
                {
                    // Ищем стандартные шрифты Windows с поддержкой кириллицы
                    string fontsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                    if (File.Exists(fontsPath))
                    {
                        baseFont = BaseFont.CreateFont(fontsPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    }
                    else
                    {
                        // Используем стандартный шрифт
                        baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    }
                }
                catch
                {
                    baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                }

                Font font = new Font(baseFont, 12, Font.NORMAL);
                Font titleFont = new Font(baseFont, 14, Font.BOLD);

                // Получаем путь к папке проекта
                string projectDirectory = System.IO.Directory.GetParent(System.IO.Directory.GetCurrentDirectory()).Parent.FullName;

                // Путь к логотипу в папке Resources проекта
                string logoPath = System.IO.Path.Combine(projectDirectory, "Resources", "logo.png");

                // Добавляем логотип
                if (File.Exists(logoPath))
                {
                    try
                    {
                        iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(logoPath);
                        logo.Alignment = iTextSharp.text.Image.ALIGN_CENTER;
                        logo.ScaleToFit(200, 100);
                        document.Add(logo);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка при добавлении логотипа: {ex.Message}");
                    }
                }

                // Добавляем пустой параграф для отступа
                document.Add(new Paragraph(" "));

                // Заголовок отчета
                Paragraph reportTitle = new Paragraph($"ОТЧЕТ ПО ПОЕЗДКЕ №{order.orderID}", titleFont);
                reportTitle.Alignment = Element.ALIGN_CENTER;
                reportTitle.SpacingAfter = 20f;
                document.Add(reportTitle);

                // Получаем имя и фамилию пользователя
                string userName = CurrentUser.Instance.Name;
                string userSurname = CurrentUser.Instance.Surname?.Trim('"');

                // Добавляем текущую дату
                Paragraph dateParagraph = new Paragraph($"Дата формирования отчета: {DateTime.Now:dd.MM.yyyy HH:mm}", font);
                dateParagraph.Alignment = Element.ALIGN_LEFT;
                document.Add(dateParagraph);

                // Добавляем информацию о водителе
                string driverText;

                if (!string.IsNullOrWhiteSpace(userSurname) && userSurname != "\"")
                {
                    driverText = $"Водитель: {userSurname} {userName}";
                }
                else
                {
                    driverText = $"Водитель: {userName}";
                }

                Paragraph userParagraph = new Paragraph(driverText, font);
                userParagraph.Alignment = Element.ALIGN_LEFT;
                userParagraph.SpacingAfter = 10f;
                document.Add(userParagraph);

                // Добавляем информацию о заказе
                Paragraph orderInfo = new Paragraph($"Информация о заказе:\n" +
                                                   $"Номер заказа: {order.orderID}\n" +
                                                   $"Дата поездки: {order.FormattedDate}\n" +
                                                   $"Стоимость: {order.price} руб.\n" +
                                                   $"Клиент: {order.ClientName}", font);
                orderInfo.Alignment = Element.ALIGN_LEFT;
                orderInfo.SpacingAfter = 10f;
                document.Add(orderInfo);

                // Добавляем информацию о машине
                Paragraph carParagraph = new Paragraph(carInfo, font);
                carParagraph.Alignment = Element.ALIGN_LEFT;
                carParagraph.SpacingAfter = 10f;
                document.Add(carParagraph);

                // Добавляем информацию о маршруте
                Paragraph routeParagraph = new Paragraph(routeInfo, font);
                routeParagraph.Alignment = Element.ALIGN_LEFT;
                routeParagraph.SpacingAfter = 50f; // Отступ в 5 строк
                document.Add(routeParagraph);

                // Добавляем статус
                Paragraph statusParagraph = new Paragraph("Статус: заказ выполнен", font);
                statusParagraph.Alignment = Element.ALIGN_LEFT;
                document.Add(statusParagraph);

                // Добавляем подпись водителя
                Paragraph signatureParagraph = new Paragraph("Подпись водителя: _________________________", font);
                signatureParagraph.Alignment = Element.ALIGN_LEFT;
                signatureParagraph.SpacingBefore = 10f;
                document.Add(signatureParagraph);

                // Закрываем документ
                document.Close();

                // Сообщение об успешном создании
                MessageBox.Show($"PDF отчет создан и сохранен на рабочем столе:\n{fileName}",
                    "PDF отчет создан",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании PDF: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Обработчик кнопки "PDF отчет"
        private void BtnPdfReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Получаем кнопку, которая была нажата
                Button button = sender as Button;

                if (button != null && button.Tag is DriverOrderViewModel order)
                {
                    // Создаем PDF отчет
                    CreateEmptyPdfWithLogo(order);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}