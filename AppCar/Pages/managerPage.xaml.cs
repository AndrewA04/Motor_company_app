using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AppCar.AppData;

namespace AppCar.Pages
{
    public partial class managerPage : Page
    {


        public managerPage()
        {
            InitializeComponent();
            LoadCars();
        }

        private void LoadCars()
        {
            using (var db = new Motor_companyEntities())
            {
                // Просто получаем список машин и привязываем к ListBox
                var cars = db.auto.ToList();
                DataListBoxMP.ItemsSource = cars;
            }
        }
    }
    
}
