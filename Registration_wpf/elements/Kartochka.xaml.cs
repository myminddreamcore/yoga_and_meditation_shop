using est_Api.models;
using Microsoft.AspNetCore.SignalR.Protocol;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Registration_wpf
{
    /// <summary>
    /// Логика взаимодействия для Kartochka.xaml
    /// </summary>
    public partial class Kartochka : UserControl
    {
        public HttpClient client = new HttpClient();

        public Kartochka()
        {
            InitializeComponent();
        }

        private async  void add_Click(object sender, RoutedEventArgs e)
        {
            Tovar currentTovar = this.DataContext as Tovar;
            if (currentTovar != null)
            {
                string url = $"https://localhost:7167/api/Basket/User/PutIntoBasket";
                
                
                Basket b = new Basket()
                {
                    id_user = StaticUser.Id,
                    Col_tovar = 1,
                    Id_tovar = currentTovar.Id,
                    Name = currentTovar.Name,
                    Price = currentTovar.Price,
                    Photo = currentTovar.Photo

                };
                var json = JsonConvert.SerializeObject(b);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                try
                {
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Вы успешно добавили в корзину");
                        var currentWindow = Window.GetWindow(this) as KatalogTovar;
                        if (currentWindow != null)
                        {
                            KatalogTovar s = new KatalogTovar();
                            s.Show();
                            currentWindow.Close();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Этого товара не хватит в наличии");
                        var currentWindow = Window.GetWindow(this) as KatalogTovar;
                        if (currentWindow != null)
                        {
                            KatalogTovar s = new KatalogTovar();
                            s.Show();
                            currentWindow.Close();
                        }
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"HTTP Request Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибки: {ex}");
                }
            }
        }

        private void nameclick_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Tovar currentTovar = this.DataContext as Tovar;
            
            var currentWindow = Window.GetWindow(this) as KatalogTovar;
            if (currentWindow != null)
            {
                TovarDescription s = new TovarDescription(currentTovar);
                s.Show();
                currentWindow.Close();
            }
        }
    }
}
