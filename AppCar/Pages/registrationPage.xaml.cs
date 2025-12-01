using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using AppCar.AppData;

namespace AppCar.Pages
{

    public partial class registrationPage : Page
    {
        public registrationPage()
        {
            InitializeComponent();
        }
        // кнопка регистрации
        private void registerButton_Click(object sender, RoutedEventArgs e)
        {

            using (var db = new Motor_companyEntities())
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        var newUser = new Users
                        {
                            Surname = LastNameTextBox.Text,
                            Name = FirstNameTextBox.Text,
                            Login = LoginBox.Text,
                            Password = PasswordBox.Password,
                            roleID = 2
                        };

                        db.Users.Add(newUser);
                        db.SaveChanges();
                        transaction.Commit();

                        MessageBox.Show("Регистрация прошла успешно!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        NavigationService?.Navigate(new authorizationPage());
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"Ошибка при регистрации: {ex.Message}\n" +
                            "Детали: " + ex.InnerException?.Message,
                            "Ошибка базы данных",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                    }
                }
            }
        }   
        // кнопка назад

        private void backButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new authorizationPage());
        }
    } 
}
