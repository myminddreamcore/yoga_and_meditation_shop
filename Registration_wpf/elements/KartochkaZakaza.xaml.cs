using est_Api.models;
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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Registration_wpf
{
    /// <summary>
    /// Логика взаимодействия для KartochkaZakaza.xaml
    /// </summary>
    public partial class KartochkaZakaza : UserControl
    {
        public KartochkaZakaza()
        {
            InitializeComponent();
            
            Loaded += KartochkaZakaza_Loaded;
        }

        private void KartochkaZakaza_Loaded(object sender, RoutedEventArgs e)
        {
            LoadPhotos();
        }

        private void LoadPhotos()
        {
            Order order1 = this.DataContext as Order;
            if (order1.status == "Доставляется")
            {
                statuss.Foreground = new SolidColorBrush(Colors.Green);
            }
            if (order1.status == "Завершен")
            {
                statuss.Foreground = new SolidColorBrush(Colors.Red);
            }
            if (order1.status == "Отменен")
            {
                statuss.Foreground = new SolidColorBrush(Colors.Black);
            }
            data.Content = System.String.Format("дата заказа: {0:dd.MM.yyyy}", order1.date);
            dynamic order = DataContext;

            
            if (order?.order != null)
            {
                var photos = ((IEnumerable<dynamic>)order.order)
                    .Select(item => (string)item.Photo)
                    .ToList();

                ItemsControlTovars.ItemsSource = photos;
            }
        }

        private void dallee_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Order currentTovar = this.DataContext as Order;
            
            var currentWindow = Window.GetWindow(this) as Orders;
            if (currentWindow != null)
            {
                DescriptionZakaz descriptionZakaz = new DescriptionZakaz(currentTovar);
                descriptionZakaz.Show();
                currentWindow.Close();
            }
        }
    }
}
