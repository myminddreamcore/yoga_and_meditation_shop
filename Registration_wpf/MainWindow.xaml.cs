using est_Api.models;
using Microsoft.AspNetCore.Identity.Data;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Registration_wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static readonly HttpClient client = new HttpClient(); //экзамплер нашего класса для отправки запросa в апи(сервер)
        
        public MainWindow()

        {

            InitializeComponent();

        }


        private async void AuvtorizButton_Click(object sender, RoutedEventArgs e)

        {

            string url = $"https://localhost:7167/api/User/Authorization/{email.Text}/{password.Text}";

            var oldUser = new User

            {

                Email = email.Text,

                Password = password.Text,

            };

            var json = JsonConvert.SerializeObject(oldUser); // сериализует объект oldUser в Json

            var content = new StringContent(json, Encoding.UTF8, "application/json"); // преобразование(http тип) которое принимает наша апишка

            try

            {

                HttpResponseMessage response = await client.PostAsync(url, content);//вызываем класс HttpResponseMessage. PostAsync - Post тк в апи регистарция этого метода 

                //в скабках(путь, данные которые принимает метод) await - ожидание

                if (response.IsSuccessStatusCode)//если твой код успешен

                {

                    User user = JsonConvert.DeserializeObject<User>(response.Content.ReadAsStringAsync().Result);//экземпляр класса создаем и сериализуем и ждем результат
                    

                    if (user.Role == "Администратор")

                    {

                        AdminWindow adminWindow = new AdminWindow();
                        adminWindow.Show();
                        Close();

                    }

                    else

                    {
                        StaticUser.Id = user.Id;
                        StaticUser.usercurrent = user;
                        ClientWindow userWindow = new ClientWindow(user);

                        userWindow.Show();

                        Close();

                    }



                    MessageBox.Show("Вы успешно вошли в систему!", "Оповещание", MessageBoxButton.OK, MessageBoxImage.Exclamation);

                }

                else

                {

                    MessageBox.Show("Произошли неполадки, вы не найдены в систему", "Оповещение");

                }

            }

            catch (HttpRequestException ex)

            {

                MessageBox.Show($"HTTP Request Error: {ex.Message}");

            }

        }



        private void RegistrButton_Click(object sender, RoutedEventArgs e)

        {

            Registration registration = new Registration();

            registration.Show();

            Close();

        }

        private void hidden_parol_Checked(object sender, RoutedEventArgs e)
        {
            password.Visibility = Visibility.Hidden;
            pd.Visibility = Visibility.Visible;
            pd.Password = password.Text;
        }

        private void hidden_parol_Unchecked(object sender, RoutedEventArgs e)
        {
            password.Visibility = Visibility.Visible;
            pd.Visibility = Visibility.Hidden;
            password.Text = pd.Password;
        }

        private async void zabyliparol_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (email.Text != "")
            {
                MessageBox.Show($"вам отправлен ваш временный пароль, зайдите под ним и вашим логином");
                Random rand = new Random();
                string r = "";
                string allChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

                for (int i = 0; i < 8; i++)
                {
                    int index = rand.Next(allChars.Length);
                    r += allChars[index];
                }
                string url = $"https://localhost:7167/api/User/Parol/{email.Text}";

                try

                {

                    HttpResponseMessage response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)

                    {

                        User user = JsonConvert.DeserializeObject<User>(response.Content.ReadAsStringAsync().Result);
                        user.Password = r;
                        string url2 = "https://localhost:7167/api/User/EditUser";
                        var json = JsonConvert.SerializeObject(user);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");

                        
                        HttpResponseMessage response2 = await client.PutAsync(url2, content);

                        if (response.IsSuccessStatusCode)
                        {
                            MessageBox.Show(r);
                        }
                        else
                        {
                               
                            MessageBox.Show($"Ошибка: {response.StatusCode}");
                        }
                        



                    }

                    else

                    {

                        MessageBox.Show("Произошли неполадки с временным паролем");

                    }

                }

                catch (HttpRequestException ex)

                {

                    MessageBox.Show($"HTTP Request Error: {ex.Message}");

                }
            }
            else
            {
                MessageBox.Show("введите ваш логин");
            }

        }

        private void email_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (email.Text.Length < 50)
            {

            }
            else
            {
                e.Handled = true;
                return;
            }
        }

        private void password_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (password.Text.Length < 8)
            {

            }
            else
            {
                e.Handled = true;
                return;
            }
        }
    }
}
