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
    /// Логика взаимодействия для Korzina.xaml
    /// </summary>
    public partial class Korzina : Window
    {
        private static readonly HttpClient tov = new HttpClient();

        public ObservableCollection<Basket> Tovars = new ObservableCollection<Basket>();

       
        public Korzina()
        {
            InitializeComponent();
            LoadBusket2();
            LoadBusket();

        }
        public async void LoadBusket2()
        {

            string url = $"https://localhost:7167/api/Basket/User_{StaticUser.Id}";
            string url2 = $"https://localhost:7167/api/Basket/UserAll_{StaticUser.Id}";
            List<Basket> basket = new List<Basket>();
            try
            {
                HttpResponseMessage response = await tov.GetAsync(url);
                HttpResponseMessage response2 = await tov.GetAsync(url2);
                List<Basket> userLoad = new List<Basket>();
                List<Basket> userLoad2 = new List<Basket>();

                if (response.IsSuccessStatusCode)
                {
                    string responseResult = await response.Content.ReadAsStringAsync();
                    userLoad = JsonConvert.DeserializeObject<List<Basket>>(responseResult);
                }
                if (response2.IsSuccessStatusCode)
                {
                    string responseResult2 = await response2.Content.ReadAsStringAsync();
                    userLoad2 = JsonConvert.DeserializeObject<List<Basket>>(responseResult2);
                }
                double sum = 0;
                if (userLoad2.Count > 0 || userLoad.Count > 0)
                {
                    foreach (var item2 in userLoad2)
                    {
                        int count = 0;
                        foreach (var item in userLoad)
                        {
                            if (item.Id_tovar == item2.Id_tovar)
                            {
                                
                                basket.Add(item);
                                break;
                            }
                        }
                        
                    }
                }
                if (basket.Count > 0)
                    {
                        BitmapImage bitmap = new BitmapImage(new Uri("C:\\Users\\User\\source\\repos\\est_Api\\Registration_wpf\\Src\\korzinaesttemnaya.png"));

                        korzina.Source = bitmap;
                    }
                    else
                    {
                        BitmapImage bitmap = new BitmapImage(new Uri("C:\\Users\\User\\source\\repos\\est_Api\\Registration_wpf\\Src\\Снимок экрана 2025-11-03 210548.png"));

                        korzina.Source = bitmap;
                    }
               
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Error {ex.Message}");
            }
        }
        public async void LoadBusket()
        {
            string url = $"https://localhost:7167/api/Basket/User_{StaticUser.Id}";
            string url2 = $"https://localhost:7167/api/Basket/UserAll_{StaticUser.Id}";
            try
            {
                HttpResponseMessage response = await tov.GetAsync(url);
                HttpResponseMessage response2 = await tov.GetAsync(url2);
                List<Basket> userLoad = new List<Basket>();
                List<Basket> userLoad2 = new List<Basket>();

                if (response.IsSuccessStatusCode)
                {
                    string responseResult = await response.Content.ReadAsStringAsync();
                    userLoad = JsonConvert.DeserializeObject<List<Basket>>(responseResult);
                }
                if (response2.IsSuccessStatusCode)
                {
                    string responseResult2 = await response2.Content.ReadAsStringAsync();
                    userLoad2 = JsonConvert.DeserializeObject<List<Basket>>(responseResult2);
                }
                double sum = 0;
                if (userLoad2.Count > 0 || userLoad.Count > 0)
                {
                    foreach (var item2 in userLoad2)
                    {
                        int count = 0;
                        foreach (var item in userLoad)
                        {
                            if (item.Id_tovar==item2.Id_tovar && !Tovars.Contains(item))
                            {
                                count++;
                                Tovars.Add(item);
                                sum += item.Price * item.Col_tovar;
                                break;
                            }
                        }
                        if (count == 0)
                        {
                            nonalichie.Text += $"Товара: {item2.Name} нет в наличии\n";
                        }
                    }
                }
                if (Tovars.Count > 0)
                {
                    sum += 200;
                    ListViewTovars.ItemsSource = Tovars;
                    itog.Content = $"Итоговая стоимость: {sum} рублей";
                    dostavka.Content = $"Доставка: 200 рублей";
                    vsego.Content = $"Всего: {Tovars.Count} товаров";
                }
                else
                {
                    vsego.Content = "Ваша корзина пуста.";
                }
                


            
             
        
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Error {ex.Message}");
            }
        }

        private void glavnaya_MouseDown(object sender, MouseButtonEventArgs e)
        {
            KatalogTovar clientWindow = new KatalogTovar();
            clientWindow.Show();
            Close();
        }

        private void zakazy_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Orders o = new Orders();
            o.Show();
            Close();
        }

        private void profil_MouseDown(object sender, MouseButtonEventArgs e)
        {
            ClientWindow clientWindow = new ClientWindow(StaticUser.usercurrent);
            clientWindow.Show();
            Close();
        }

        private void oformit_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (Tovars.Count > 0)
            {
                OformlenieZakaza oformlenieZakaza = new OformlenieZakaza();
                oformlenieZakaza.Show();
                Close();
            }
        }

        private void oformit_Click(object sender, RoutedEventArgs e)
        {
            if (Tovars.Count > 0)
            {
                OformlenieZakaza oformlenieZakaza = new OformlenieZakaza();
                oformlenieZakaza.Show();
                Close();
            }
            else
            {
                MessageBox.Show("у вас нет товаров в корзине!");
            }
        }
    }
}
