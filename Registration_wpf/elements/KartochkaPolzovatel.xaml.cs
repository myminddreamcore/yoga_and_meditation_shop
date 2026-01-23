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
    /// Логика взаимодействия для KartochkaPolzovatel.xaml
    /// </summary>
    public partial class KartochkaPolzovatel : UserControl
    {
        public KartochkaPolzovatel()
        {
            InitializeComponent();
        }


        private async void delete_Click(object sender, RoutedEventArgs e)
        {
            User s = this.DataContext as User;
            if (s.status == "Действителен")
            {
                string url = $"https://localhost:7167/api/User/DeleteUser";
            try
            {
                var json = JsonConvert.SerializeObject(s);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await tov.PutAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("успешно удален");
                    var currentWindow = Window.GetWindow(this) as PolzovateliAdminWindow;
                    if (currentWindow != null)
                    {
                        PolzovateliAdminWindow s1 = new PolzovateliAdminWindow();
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
                MessageBox.Show("пользователь итак удален");
            }
}
        public HttpClient tov = new HttpClient();
        private async void _return_Click(object sender, RoutedEventArgs e)
        {
            User s = this.DataContext as User;
            if (s.status == "Удален")
            {
                string url = $"https://localhost:7167/api/User/ReturnUser";
                try
                {
                    var json = JsonConvert.SerializeObject(s);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await tov.PutAsync(url, content);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("успешно восстановлен");
                        var currentWindow = Window.GetWindow(this) as PolzovateliAdminWindow;
                        if (currentWindow != null)
                        {
                            PolzovateliAdminWindow s1 = new PolzovateliAdminWindow();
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
                MessageBox.Show("пользователь итак действителен");
            }
            
        }
    }
}
