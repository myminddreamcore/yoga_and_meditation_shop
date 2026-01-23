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
using System.Xml.Linq;

namespace Registration_wpf
{
    /// <summary>
    /// Логика взаимодействия для KatalogTovar.xaml
    /// </summary>
    public partial class KatalogTovar : Window
    {
        private static readonly HttpClient tov = new HttpClient();

        public List<Tovar> Tovars = new List<Tovar>();
        
        public KatalogTovar()
        {
            InitializeComponent();
            cbrating.ItemsSource = new string[] { "по убыванию рейтинга", "по возрастанию рейтинга" };
            cbzen.ItemsSource = new string[] { "по убыванию цены" , "по возрастанию цены" };
            cbrazdel.ItemsSource = new string[] { "медитация", "йога" };
            LoadBusket();
            LoadTovar();
        }
        public async void LoadBusket()
        {

            string url = $"https://localhost:7167/api/Basket/User_{StaticUser.Id}";
            string url2 = $"https://localhost:7167/api/Basket/UserAll_{StaticUser.Id}";
            List<Basket> basket = new List<Basket>();
            try
            {
                HttpResponseMessage response = await tov.GetAsync(url);
                HttpResponseMessage response2 = await tov.GetAsync(url2);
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
        public async void  LoadTovar()
        {

            string url = $"https://localhost:7167/api/Tover/GetAllActualTovars";
            try
            {
                HttpResponseMessage response = await tov.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string responseResult = await response.Content.ReadAsStringAsync();
                    var userLoad = JsonConvert.DeserializeObject<List<Tovar>>(responseResult);
                    if (userLoad != null)
                    {
                        
                        Tovars = userLoad;
                        ItemsControlTovars.ItemsSource = Tovars;
                    }

                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Error {ex.Message}");
            }
        }

        private void Korzina_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Korzina k = new Korzina();
            k.Show();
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

        private void search_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (search.Text != "")
            {
                Tovars = Tovars.Where(x => x.Name.ToLower().Contains(search.Text.ToLower())).ToList();
                ItemsControlTovars.ItemsSource = Tovars;
            }
            else
            {
                
                ItemsControlTovars.ItemsSource = Tovars; 
            }
            
        }

        private void cbrating_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbrating.SelectedItem != null)
            {
                if (cbrating.SelectedItem.ToString() == "по возрастанию рейтинга")
                {
                    Tovars = Tovars.OrderBy(x => x.Rating).ToList();
                    ItemsControlTovars.ItemsSource = Tovars;
                }
                if (cbrating.SelectedItem.ToString() == "по убыванию рейтинга")
                {
                    Tovars = Tovars.OrderByDescending(x => x.Rating).ToList();
                
                ItemsControlTovars.ItemsSource = Tovars;
                }
            }
        }

        private void cbzen_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbzen.SelectedItem != null)
            {
                if (cbzen.SelectedItem.ToString() == "по возрастанию цены")
                {
                    Tovars= Tovars.OrderBy(x => x.Rating).ToList();
                    ItemsControlTovars.ItemsSource = Tovars;
                }
                if (cbzen.SelectedItem.ToString() == "по убыванию цены")
                {
                    Tovars= Tovars.OrderByDescending(x => x.Rating).ToList();
                    ItemsControlTovars.ItemsSource = Tovars;
                }
            }
        }

        private void cbrazdel_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbrazdel.SelectedItem != null)
            {
                if (cbrazdel.SelectedItem.ToString() == "медитация")
                {
                    Tovars = Tovars.Where(x => x.Razdel == "медитация").ToList();
                    ItemsControlTovars.ItemsSource = Tovars;
                }
                if (cbrazdel.SelectedItem.ToString() == "йога")
                {
                    Tovars = Tovars.Where(x => x.Razdel == "йога").ToList();
                    ItemsControlTovars.ItemsSource = Tovars;
                }
            }
        }

        private void search_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LWin || e.Key == Key.LWin || e.Key == Key.RightCtrl || e.Key == Key.LeftCtrl)
            {
                MessageBox.Show("вставка запрещена");
                e.Handled = true; return;

            }
        }
        private void vvod_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            e.CancelCommand();
        }

        private void sbros_Click(object sender, RoutedEventArgs e)
        {
            LoadTovar();
            cbrating.SelectedItem = null;
            cbzen.SelectedItem = null;
            cbrazdel.SelectedItem = null;
            search.Text = string.Empty;
        }

        private void search_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if(search.Text.Length>50)
            {
                e.Handled = true;
                return;
            }
        }
    }
}
