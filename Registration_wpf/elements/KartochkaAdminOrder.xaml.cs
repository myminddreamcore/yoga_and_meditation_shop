using est_Api.models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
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

namespace Registration_wpf.elements
{
    /// <summary>
    /// Логика взаимодействия для KartochkaAdminOrder.xaml
    /// </summary>
    public partial class KartochkaAdminOrder : UserControl
    {
        public KartochkaAdminOrder()
        {
            InitializeComponent();
            Loaded += KartochkaAdminOrder_Loaded;
        }

        private void KartochkaAdminOrder_Loaded(object sender, RoutedEventArgs e)
        {
            LoadPhotos();
        }
        public void LoadPhotos()
        {
            Order order2 = this.DataContext as Order;
            if (order2.status == "Доставляется")
            {
                statuss.Foreground = new SolidColorBrush(Colors.Green);
            }
            if (order2.status == "Завершен")
            {
                statuss.Foreground = new SolidColorBrush(Colors.Red);
            }
            if (order2.status == "Отменен")
            {
                statuss.Foreground = new SolidColorBrush(Colors.Black);
            }
        }
        public HttpClient tov = new HttpClient();
        private async void stop_Click(object sender, RoutedEventArgs e)
        {
            Order ssss = this.DataContext as Order;
            if (ssss.status == "Доставляется")
            {
                string url = $"https://localhost:7167/api/Order/Admin/EditOrder";
                try
                {
                    ssss.status = "Отменен";
                    var json = JsonConvert.SerializeObject(ssss);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await tov.PutAsync(url, content);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("успешно отменен");
                        var currentWindow = Window.GetWindow(this) as AdminWindowZakazy;
                        if (currentWindow != null)
                        {
                            AdminWindowZakazy s1 = new AdminWindowZakazy();
                            s1.Show();
                            currentWindow.Close();
                        }
                    }

                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Error {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("заказ итак отменен или завершен");
            }
        }
        public HttpClient client = new HttpClient();
       
        private async void end_Click(object sender, RoutedEventArgs e)
        {
            Order t = this.DataContext as Order;
            if (t.status == "Доставляется")
            {
                string url = $"https://localhost:7167/api/Order/Admin/EditOrder";
                try
                {
                    t.status = "Завершен";
                    var json = JsonConvert.SerializeObject(t);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await tov.PutAsync(url, content);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("успешно завершен");
                        var currentWindow = Window.GetWindow(this) as AdminWindowZakazy;
                        if (currentWindow != null)
                        {
                            AdminWindowZakazy s1 = new AdminWindowZakazy();
                            s1.Show();
                            currentWindow.Close();
                        }
                    }

                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Error {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("заказ итак завершен или отменен");
            }
        }

        private async void see_Click(object sender, RoutedEventArgs e)
        {
            Order w = this.DataContext as Order;
            string url = $"https://localhost:7167/api/Order/GetReceipt/{w.Id}";
            try
            {
                HttpResponseMessage response = await tov.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string receiptContent = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(receiptContent, "Квитанция заказа");
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Error {ex.Message}");
            }
        }
    }
}
