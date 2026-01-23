using est_Api.models;
using Newtonsoft.Json;
using Registration_wpf.elements;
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
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            LoadTovar();
        }
        private static readonly HttpClient tov = new HttpClient();

        public List<Tovar> Tovars = new List<Tovar>();

        public async void LoadTovar()
        {

            string url = $"https://localhost:7167/api/Tover/GetAllTovars";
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
        public async void LoadTovar2()
        {

            string url = $"https://localhost:7167/api/Tover/GetAllTovars";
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
                        
                    }

                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Error {ex.Message}");
            }
        }
        private void ___goout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }

        private void zakazy_MouseDown(object sender, MouseButtonEventArgs e)
        {
            AdminWindowZakazy adminWindowZakazy  = new AdminWindowZakazy();
            adminWindowZakazy.Show();
            Close();
        }

        private void polzovateli_MouseDown(object sender, MouseButtonEventArgs e)
        {
            PolzovateliAdminWindow polzovateli = new PolzovateliAdminWindow();
            polzovateli.Show();
            Close();
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            OpisanieTovaraAdmin r = new OpisanieTovaraAdmin(null);
            r.Show();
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
                foreach (char v in e.Text)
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
                ItemsControlTovars.ItemsSource = Tovars;
            }
        }
    }
}
