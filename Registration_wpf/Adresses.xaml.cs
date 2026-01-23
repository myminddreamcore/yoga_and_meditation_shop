using est_Api.models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Логика взаимодействия для Adresses.xaml
    /// </summary>
    public partial class Adresses : Window
    {
        public Adresses()
        {
            InitializeComponent();
            Load();
            
        }
        public void Load()
        {
            lb.ItemsSource = StaticUser.usercurrent.adresses;
        }
        private void nazadkorzina_MouseDown(object sender, MouseButtonEventArgs e)
        {
            ClientWindow client = new ClientWindow(StaticUser.usercurrent);
            client.Show();
            Close();
        }
        public HttpClient tov = new HttpClient();

        private async void del_Click(object sender, RoutedEventArgs e)
        {
            if (lb.SelectedItem != null)
            {
                string url = $"https://localhost:7167/api/User/DelAdress/{StaticUser.Id}/{lb.SelectedItem.ToString()}";

                try
                {
                    HttpResponseMessage response = await tov.PutAsync(url, null);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Новый адрес успешно удален");
                        
                        string url2 = $"https://localhost:7167/api/User/{StaticUser.Id}";

                        try
                        {
                            HttpResponseMessage response2 = await tov.GetAsync(url2);

                            if (response2.IsSuccessStatusCode)
                            {
                                string responseResult = await response2.Content.ReadAsStringAsync();
                                var userLoad = JsonConvert.DeserializeObject<User>(responseResult);
                                StaticUser.usercurrent = userLoad;
                                StaticUser.Id = userLoad.Id;

                                Load();
                            }
                            else
                            {
                                MessageBox.Show("Ошибка при получении обновленных данных пользователя");
                            }
                        }
                        catch (HttpRequestException ex)
                        {
                            MessageBox.Show($"Ошибка при получении данных пользователя: {ex.Message}");
                        }
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        //MessageBox.Show($"Ошибка при удалении адреса: {response.StatusCode} - {errorContent}");
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Ошибка сети: {ex.Message}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Общая ошибка: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("выберите адрес, который нужно удалить");
            }
        }
    }
}
