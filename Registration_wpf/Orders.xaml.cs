using est_Api.models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для Orders.xaml
    /// </summary>
    public partial class Orders : Window
    {
        public Orders()
        {
            InitializeComponent();
            LoadBusket();
            Load();
        }
        public int variant = 0;
        public HttpClient tov = new HttpClient();
        public ObservableCollection<Order> Orderr = new ObservableCollection<Order>();
        public async void LoadBusket()
        {

            string url = $"https://localhost:7167/api/Basket/User_{StaticUser.Id}";
            string url2 = $"https://localhost:7167/api/Basket/UserAll_{StaticUser.Id}";
            List<Basket> basket = new List<Basket>();
            try
            {
                HttpResponseMessage response = await tov.GetAsync(url);
                HttpResponseMessage response2 = await   tov.GetAsync(url2);
                if (response.IsSuccessStatusCode)
                {
                    string responseResult = await response.Content.ReadAsStringAsync();
                    var userLoad = JsonConvert.DeserializeObject<List<Basket>>(responseResult);
                    string responseResult2 = await response2.Content.ReadAsStringAsync();
                    var userLoad2 = JsonConvert.DeserializeObject<List<Basket>>(responseResult2);
                    double sum = 0;
                    if (userLoad2.Count > 0)
                    {
                        foreach (var item2 in userLoad2)
                        {
                            int count = 0;
                            foreach (var item in userLoad)
                            {
                                if (item.Id_tovar == item2.Id_tovar)
                                {
                                    count++;
                                    basket.Add(item);
                                    sum += item.Price * item.Col_tovar;
                                    break;
                                }
                            }

                        }
                    }
                    if (basket.Count > 0)
                    {
                        BitmapImage bitmap = new BitmapImage(new Uri("C:\\Users\\User\\source\\repos\\est_Api\\Registration_wpf\\Src\\korzinaestbelaya.png"));

                        korzina.Source = bitmap;
                    }
                    else
                    {
                        BitmapImage bitmap = new BitmapImage(new Uri("C:\\Users\\User\\source\\repos\\est_Api\\Registration_wpf\\Src\\Снимок экрана 2025-11-01 103023.png"));

                        korzina.Source = bitmap;
                    }
                }



                else
                {
                    BitmapImage bitmap = new BitmapImage(new Uri("C:\\Users\\User\\source\\repos\\est_Api\\Registration_wpf\\Src\\Снимок экрана 2025-11-01 103023.png"));

                    korzina.Source = bitmap;
                }

            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Error {ex.Message}");
            }
        }
        public async void Load()
        {
            if (variant == 0)
            {
                Orderr.Clear();
                string url = $"https://localhost:7167/api/Order/OrderByIdUser/Actual/{StaticUser.Id}";
                try
                {
                    HttpResponseMessage response = await tov.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string responseResult = await response.Content.ReadAsStringAsync();
                        var userLoad = JsonConvert.DeserializeObject<List<Order>>(responseResult);
                        
                        if (userLoad != null)
                        {

                            foreach (var order in userLoad)
                            {
                                Orderr.Add(order);
                            }
                            //Orderr.OrderByDescending(x => x.date);
                            
                            ItemsControlTovars.ItemsSource = Orderr;
                        }

                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Error {ex.Message}");
                }
            }
            else if (variant == 1)
            {
                Orderr.Clear();
                string url = $"https://localhost:7167/api/Order/OrderByIdUser/DisActual/{StaticUser.Id}";
                try
                {
                    HttpResponseMessage response = await tov.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string responseResult = await response.Content.ReadAsStringAsync();
                        var userLoad = JsonConvert.DeserializeObject<List<Order>>(responseResult);
                        if (userLoad != null)
                        {
                            foreach (var order in userLoad)
                            {
                                Orderr.Add(order);
                            }
                            //Orderr.OrderByDescending(x => x.date);

                            ItemsControlTovars.ItemsSource = Orderr;
                        }

                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Error {ex.Message}");
                }
            }
        }
        private void glavnaya_MouseDown(object sender, MouseButtonEventArgs e)
        {
            KatalogTovar katalogTovar = new KatalogTovar();
            katalogTovar.Show();
            Close();
        }

        private void korzina_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Korzina k = new Korzina();
            k.Show();
            Close();
        }

        private void profil_MouseDown(object sender, MouseButtonEventArgs e)
        {
            ClientWindow clientWindow = new ClientWindow(StaticUser.usercurrent);
            clientWindow.Show();
            Close();
}

        private void actual_MouseDown(object sender, MouseButtonEventArgs e)
        {
            variant = 0;
            disactualborder.Visibility = Visibility.Hidden;
            actualborder.Visibility = Visibility.Visible;
            Load();
        }

        private void disactual_MouseDown(object sender, MouseButtonEventArgs e)
        {
            variant = 1;
            disactualborder.Visibility = Visibility.Visible;
            actualborder.Visibility = Visibility.Hidden;
            Load();
        }
    }
}
