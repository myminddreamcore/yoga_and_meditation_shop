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
using System.Windows.Shapes;

namespace Registration_wpf
{
    /// <summary>
    /// Логика взаимодействия для TovarDescription.xaml
    /// </summary>
    public partial class TovarDescription : Window
    {
        public Tovar tovar;
        public TovarDescription(Tovar t)
        {
            InitializeComponent();
            tovar = t;
            photo.Source = new BitmapImage(new Uri(tovar.Photo, UriKind.RelativeOrAbsolute));
            zen.Content = $"{tovar.Price} рублей";
            rate.Content = tovar.Rating;
            name.Content = tovar.Name;
            description.Text = tovar.Description;

        }

        private void nazadglavnaya_MouseDown(object sender, MouseButtonEventArgs e)
        {
            KatalogTovar katalogTovar = new KatalogTovar();
            katalogTovar.Show();
            Close();
        }
        public HttpClient client = new HttpClient();
        private async void add_Click(object sender, RoutedEventArgs e)
        {
            if (tovar != null)
            {
                string url = $"https://localhost:7167/api/Basket/User/PutIntoBasket";


                Basket b = new Basket()
                {
                    id_user = StaticUser.Id,
                    Col_tovar = 1,
                    Id_tovar = tovar.Id,
                    Name = tovar.Name,
                    Price = tovar.Price,
                    Photo = tovar.Photo

                };
                var json = JsonConvert.SerializeObject(b);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                try
                {
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Вы успешно добавили в корзину");

                    }
                    else
                    {
                        MessageBox.Show("Этого товара не хватит в наличии");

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
    }
}
