using AppCar.AppData;
using System.Windows.Navigation;
using System.Windows;
using System;
using System.Windows.Controls;
using System.Linq;

namespace AppCar.Pages
{
    // кнопка вход
    public partial class authorizationPage : Page
    {
        public authorizationPage()
        {
            InitializeComponent();
        }
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Password))
                {
                    MessageBox.Show("Поля логина и пароля не могут быть пустыми!", "Ошибка ввода",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var userObj = AppConnect.model01.Users.FirstOrDefault(x =>
                    x.Login == txtLogin.Text &&
                    x.Password == txtPassword.Password);

                if (userObj == null)
                {
                    MessageBox.Show("Пользователь с такими данными не найден!", "Ошибка авторизации",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    CurrentUser.Instance.Name = userObj.Name;
                    CurrentUser.Instance.Surname = userObj.Surname;
                    CurrentUser.Instance.userID = userObj.userID;
                    CurrentUser.Instance.roleID = userObj.roleID;

                    switch (userObj.roleID)
                    {
                        case 1:
                            MessageBox.Show($"Здравствуйте, Менеджер {userObj.Name}!",
                                "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);
                            NavigationService.Navigate(new managerPage());
                            break;
                        case 2:
                            MessageBox.Show($"Здравствуйте, Водитель {userObj.Name}!",
                                "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);
                            NavigationService.Navigate(new driverPage());
                            break;

                        default:
                            MessageBox.Show("Ваша роль не определена! Обратитесь к администратору.",
                                "Неизвестная роль", MessageBoxButton.OK, MessageBoxImage.Warning);
                            break;
                    }
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show($"Критическая ошибка приложения: {Ex.Message}\n\nПожалуйста, обратитесь в техническую поддержку.",
                    "Фатальная ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // кнопка регистрация
        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            {
                NavigationService.Navigate(new registrationPage());
            }




        }
    }
}