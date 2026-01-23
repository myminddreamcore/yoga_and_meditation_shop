using est_Api.models;
using Microsoft.AspNetCore.SignalR.Protocol;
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
    /// Логика взаимодействия для KartochkaTovarAdmin.xaml
    /// </summary>
    public partial class KartochkaTovarAdmin : UserControl
    {
        public KartochkaTovarAdmin()
        {
            InitializeComponent();

        }

        private void nameclick_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Tovar currentTovar = this.DataContext as Tovar;
            
            var currentWindow = Window.GetWindow(this) as AdminWindow;
            if (currentWindow != null)
            {
                OpisanieTovaraAdmin opisanieTovaraAdmin = new OpisanieTovaraAdmin(currentTovar);
                opisanieTovaraAdmin.Show();
                currentWindow.Close();
            }
        }
        public HttpClient client = new HttpClient();
        //private async void del_Click(object sender, RoutedEventArgs e)
        //{
        //    Tovar currentTovar = this.DataContext as Tovar;
        //    if (currentTovar != null)
        //    {
        //        string url = $"https://localhost:7167/api/Tovar/EditTovar";


        //        currentTovar.Col = 0;
        //        var json = JsonConvert.SerializeObject(currentTovar);
        //        var content = new StringContent(json, Encoding.UTF8, "application/json");
        //        try
        //        {
        //            HttpResponseMessage response = await client.PutAsync(url, content);
        //            if (response.IsSuccessStatusCode)
        //            {
        //                MessageBox.Show("Вы успешно добавили в корзину");
        //            }
        //            else
        //            {
        //                MessageBox.Show("Этого товара не хватит в наличии");
        //            }
        //        }
        //        catch (HttpRequestException ex)
        //        {
        //            MessageBox.Show($"HTTP Request Error: {ex.Message}");
        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show($"Ошибки: {ex}");
        //        }
        //    }
        //}
    }
}
