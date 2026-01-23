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
    public partial class AdminWindowZakazy : Window
    {
        public AdminWindowZakazy()
        {
            InitializeComponent();
            LoadTovar();
        }
        private static readonly HttpClient tov = new HttpClient();

        public List<Order> Tovars = new List<Order>();
        public int vybor = 0;

        public async void LoadTovar()
        {
            if (vybor == 0)
            {
                Tovars.Clear();
                string url = $"https://localhost:7167/api/Order/Admin/GetAllOrderActive";
                try
                {
                    HttpResponseMessage response = await tov.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string responseResult = await response.Content.ReadAsStringAsync();
                        var userLoad = JsonConvert.DeserializeObject<List<Order>>(responseResult);
                        if (userLoad != null && userLoad.Any())
                        {
                            Tovars = userLoad;
                            ItemsControlTovars.ItemsSource = Tovars;
                        }
                        else
                        {
                            ItemsControlTovars.ItemsSource = null;
                        }
                    }
                    else
                    {
                        ItemsControlTovars.ItemsSource = null;
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Error {ex.Message}");
                    ItemsControlTovars.ItemsSource = null;
                }
            }
            if (vybor == 1)
            {
                Tovars.Clear();
                string url = $"https://localhost:7167/api/Order/Admin/GetAllOrderDisActive";
                try
                {
                    HttpResponseMessage response = await tov.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string responseResult = await response.Content.ReadAsStringAsync();
                        var userLoad = JsonConvert.DeserializeObject<List<Order>>(responseResult);
                        if (userLoad != null && userLoad.Any())
                        {
                            Tovars = userLoad;
                            ItemsControlTovars.ItemsSource = Tovars;
                        }
                        else
                        {
                            ItemsControlTovars.ItemsSource = null;
                        }
                    }
                    else
                    {
                        ItemsControlTovars.ItemsSource = null;
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Error {ex.Message}");
                    ItemsControlTovars.ItemsSource = null;
                }
            }
        }
        public async void LoadTovar2()
        {
            if (vybor == 0)
            {
                string url = $"https://localhost:7167/api/Order/Admin/GetAllOrderActive";
                try
                {
                    HttpResponseMessage response = await tov.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string responseResult = await response.Content.ReadAsStringAsync();
                        var userLoad = JsonConvert.DeserializeObject<List<Order>>(responseResult);
                        if (userLoad != null && userLoad.Any())
                        {
                            Tovars = userLoad;
                        }
                        else
                        {
                            ItemsControlTovars.ItemsSource = null;
                        }
                    }
                    else
                    {
                        ItemsControlTovars.ItemsSource = null;
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Error {ex.Message}");
                    ItemsControlTovars.ItemsSource = null;
                }
            }
            if (vybor == 1)
            {
                string url = $"https://localhost:7167/api/Order/Admin/GetAllOrderDisActive";
                try
                {
                    HttpResponseMessage response = await tov.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string responseResult = await response.Content.ReadAsStringAsync();
                        var userLoad = JsonConvert.DeserializeObject<List<Order>>(responseResult);
                        if (userLoad != null && userLoad.Any())
                        {
                            Tovars = userLoad;
                        }
                        else
                        {
                            ItemsControlTovars.ItemsSource = null;
                        }
                    }
                    else
                    {
                        ItemsControlTovars.ItemsSource = null;
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Error {ex.Message}");
                    ItemsControlTovars.ItemsSource = null;
                }
            }
        }
        private void disactual_MouseDown(object sender, MouseButtonEventArgs e)
        {
            vybor = 1;
            disactualborder.Visibility = Visibility.Visible;
            actualborder.Visibility = Visibility.Hidden;
            LoadTovar();
        }

        private void actual_MouseDown(object sender, MouseButtonEventArgs e)
        {
            vybor = 0;
            disactualborder.Visibility = Visibility.Hidden;
            actualborder.Visibility = Visibility.Visible;
            LoadTovar();

        }

        private void polzovateli_MouseDown(object sender, MouseButtonEventArgs e)
        {
            PolzovateliAdminWindow polzovateliAdminWindow = new PolzovateliAdminWindow();
            polzovateliAdminWindow.Show();
            Close();
        }

        private void tovars_MouseDown(object sender, MouseButtonEventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow();
            adminWindow.Show();
            Close();
        }

        private void ___goout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();   
            mainWindow.Show();
            Close();
        }

        private void search_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (search.Text != "")
            {
                LoadTovar2();
                Tovars = Tovars.Where(x => x.Id==Convert.ToInt32(search.Text)).ToList();
                ItemsControlTovars.ItemsSource = Tovars;
            }
            else
            {
                LoadTovar();
                ItemsControlTovars.ItemsSource = Tovars;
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

        private void search_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (search.Text.Length < 10)
            {
                foreach(char v  in e.Text)
                {
                    if (!Char.IsDigit(v))
                    {
                        e.Handled = true; return;
                    }
                }
            }
            else
            {
                e.Handled = true;
                return;
            }
        }

        private void poisk_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (search.Text != "")
            {
                LoadTovar2();
                Tovars = Tovars.Where(x => x.Id == Convert.ToInt32(search.Text)).ToList();
                if(Tovars.Count > 0)
                {
                    ItemsControlTovars.ItemsSource = Tovars;
                }
                else
                {
                    MessageBox.Show("не найдено");
                }
                   
            }
        }
    }
}