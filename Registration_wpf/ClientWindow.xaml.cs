using est_Api.models;
using Microsoft.VisualBasic;
using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Registration_wpf
{
    public partial class ClientWindow : Window
    {
        private static readonly HttpClient client = new HttpClient();

        public User user;
        public ClientWindow(User s)
        {

            InitializeComponent();
            user = s;
            StaticUser.usercurrent = user;
            
            LoadBusket();
            if (user.Photo != null)
            {
                try
                {
                    BitmapImage bitmap = new BitmapImage(new Uri(user.Photo));
                    photo.Source = bitmap;
                }
                catch
                {
                    MessageBox.Show("ошибка в выводе фото");
                }
            }

            LoadUser();
        }
        public async void LoadBusket()
        {

            string url = $"https://localhost:7167/api/Basket/User_{StaticUser.Id}";
            string url2 = $"https://localhost:7167/api/Basket/UserAll_{StaticUser.Id}";
            List<Basket> basket = new List<Basket>();
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                HttpResponseMessage response2 = await client.GetAsync(url2);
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
        public void LoadUser()
        {
            fio.Text = $"{user.Surname} {user.Name} {user.Patronymic}";
            
            phone.Text = user.Phone;
            email.Text = user.Email;

        }
        private async void updateUser()
        {

            string url = $"https://localhost:7167/api/User/{user.Id}";
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string responseResult = await response.Content.ReadAsStringAsync();
                    var userLoad = JsonConvert.DeserializeObject<User>(responseResult);
                    user = userLoad;
                    StaticUser.usercurrent = userLoad;
                    StaticUser.Id = userLoad.Id;
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Error {ex.Message}");
            }
            
            LoadUser();

        }
        private void Vaxod_Click(object sender, RoutedEventArgs e)
        {
            MainWindow authorization = new MainWindow();
            authorization.Show();
            Close();
        }

        private async void EditButt_Click(object sender, RoutedEventArgs e)
        {
            if (!V())
            {
                return;
            }

            string url = $"https://localhost:7167/api/User/EditUser";

            string[] nameParts = fio.Text.Trim().Split(' ');
            if (nameParts.Length < 2)
            {
                MessageBox.Show("Введите Фамилию и Имя через пробел");
                return;
            }

            User olduser = new User
            {
                Id = user.Id,
                Surname = nameParts[0],
                Name = nameParts[1],
                Phone = phone.Text.Trim(),
                Patronymic = nameParts.Length > 2 ? nameParts[2] : "",
                Email = email.Text.Trim(),
                Password = user.Password,
                Photo = user.Photo!=null ? user.Photo : null,
                PhotoMobile = user.PhotoMobile != null ? user.PhotoMobile : null,
                Role = user.Role,
                status = user.status,
                adresses = user.adresses
            };
            var json = JsonConvert.SerializeObject(olduser);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            try
            {
                HttpResponseMessage response = await client.PutAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Вы успешно изменили данные в своем профиле!");
                    updateUser();
                }
                else
                {
                    MessageBox.Show("Произошли неполадки, вы не смогли отредактировать данные в личном профиле!");
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"HTTP Error {ex.Message}");
            }

        }

        private bool V()
        {
            if (!FIO())
                return false;
            if (!Phone())
                return false;
            if (!Email())
                return false;
            

            return true;
        }

        private bool FIO()
        {
            string fioText = fio.Text.Trim();

            if (string.IsNullOrWhiteSpace(fioText))
            {
                MessageBox.Show("Введите ФИО");
                return false;
            }

            string[] nameParts = fioText.Split(' ');

            if (nameParts.Length < 2)
            {
                MessageBox.Show("Введите Фамилию и Имя через пробел");
                return false;
            }

            foreach (string part in nameParts)
            {
                if (!Regex.IsMatch(part, @"^[а-яА-ЯёЁa-zA-Z\-]+$"))
                {
                    MessageBox.Show("ФИО может содержать только буквы и дефисы");
                    return false;
                }
            }

            return true;
        }

        private bool Phone()
        {
            string phoneText = phone.Text.Trim();

            if (string.IsNullOrWhiteSpace(phoneText))
            {
                MessageBox.Show("Введите номер телефона");
                return false;
            }


            if (!Regex.IsMatch(phoneText, @"^(\+?7|8)\d{10}$"))
            {
                MessageBox.Show("Введите корректный номер телефона\nФормат: +7XXXXXXXXXX или 8XXXXXXXXXX");
                return false;
            }

            return true;
        }

        private bool Email()
        {
            string emailText = email.Text.Trim();

            if (string.IsNullOrWhiteSpace(emailText))
            {
                MessageBox.Show("Введите email адрес");
                return false;
            }
            if (!Regex.IsMatch(emailText,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Введите корректный email адрес\nПример: example@mail.ru");
                return false;
            }
            return true;
        }

       
        private void ___goout_Click(object sender, RoutedEventArgs e)
        {

        }

        private void red_Копировать2_Click(object sender, RoutedEventArgs e)
        {
            string ad = "";
            if (user.adresses.Count == 0)
            {
                ad = "У вас нет адресов доставки";
            }
            else
            {
                Adresses adresses = new Adresses();
                adresses.Show();
                Close();
            }
            
        }

        private async void DeleteUser(object sender, RoutedEventArgs e)
        {
            MessageBoxResult msg = MessageBox.Show("вы уверены что вы хотите удалить свой профиль?", "Оповещение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (msg == MessageBoxResult.Yes)
            {
                string url = $"https://localhost:7167/api/User/DeleteUser";
                var json = JsonConvert.SerializeObject(user);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                try
                {
                    HttpResponseMessage res = await client.PutAsync(url, content);
                    if (res.IsSuccessStatusCode)
                    {
                        MessageBox.Show("вы успешно удалили свой профиль");
                        MainWindow authorization = new MainWindow();
                        authorization.Show();
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Произошли неполадки, вы не смогли отредактировать данные в личном профиле!");
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"HTTP Error {ex.Message}");
                }
            }
        }

        private void glavnaya_TouchUp(object sender, TouchEventArgs e)
        {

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

        private void zakazy_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Orders orders = new Orders();
            orders.Show();
            Close();
        }

        
        private async void addphoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp";

            if (openFileDialog.ShowDialog() == true)
            {
                string selectedImagePath = openFileDialog.FileName;
                string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".bmp" };
                string fileExtension = System.IO.Path.GetExtension(selectedImagePath).ToLower();

                if (allowedExtensions.Contains(fileExtension))
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(selectedImagePath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();

                    user.Photo = selectedImagePath;
                    string url = $"https://localhost:7167/api/User/EditUser";

                    var json = JsonConvert.SerializeObject(user);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    try
                    {
                        HttpResponseMessage response = await client.PutAsync(url, content);
                        if (response.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Вы успешно изменили данные в своем профиле!");
                            updateUser();
                            BitmapImage bitmap2 = new BitmapImage(new Uri(user.Photo));
                            photo.Source = bitmap2;
                        }
                        else
                        {
                            MessageBox.Show("Произошли неполадки, вы не смогли отредактировать данные в личном профиле!");
                        }
                    }
                    catch (HttpRequestException ex)
                    {
                        MessageBox.Show($"HTTP Error {ex.Message}");
                    }
                    MessageBox.Show("Фото успешно добавлено!", "Успех", MessageBoxButton.OK);
                }
                else
                {
                    MessageBox.Show("неверный формат файла фото");
                }
            }
        }

        private void fio_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!Regex.IsMatch(e.Text, @"^[а-яА-ЯёЁa-zA-Z\s\-]$"))
            {
                e.Handled = true;
            }

            TextBox textBox = sender as TextBox;
            if (textBox != null && textBox.Text.Length >= 100)
            {
                e.Handled = true;
            }
        }

        private void phone_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!Regex.IsMatch(e.Text, @"^[\d+]$"))
            {
                e.Handled = true;
            }

            TextBox textBox = sender as TextBox;
            if (textBox != null && textBox.Text.Length >= 12)
            {
                e.Handled = true;
            }
        }

        private void email_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!Regex.IsMatch(e.Text, @"^[a-zA-Z0-9@._\-]$"))
            {
                e.Handled = true;
            }
            TextBox textBox = sender as TextBox;
            if (textBox != null && textBox.Text.Length >= 50)
            {
                e.Handled = true;
            }
        }

        


        private void vvod_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            e.CancelCommand();
        }

        private void fio_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LWin || e.Key == Key.RWin || e.Key == Key.RightCtrl || e.Key == Key.LeftCtrl)
            {
                MessageBox.Show("вставка запрещена");
                e.Handled = true; return;
            }
        }

        private void phone_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LWin || e.Key == Key.RWin || e.Key == Key.RightCtrl || e.Key == Key.LeftCtrl)
            {
                MessageBox.Show("вставка запрещена");
                e.Handled = true; return;
            }
        }

        private void email_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LWin || e.Key == Key.RWin || e.Key == Key.RightCtrl || e.Key == Key.LeftCtrl)
            {
                MessageBox.Show("вставка запрещена");
                e.Handled = true; return;
            }
        }

       

        private void pd_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LWin || e.Key == Key.RWin || e.Key == Key.RightCtrl || e.Key == Key.LeftCtrl)
            {
                MessageBox.Show("вставка запрещена");
                e.Handled = true; return;
            }
        }


        private async void шя(object sender, RoutedEventArgs e)
        {
            string login = Interaction.InputBox("Введите старый пароль:", "Изменить пароль");
            string password = Interaction.InputBox("Введите новый пароль:", "Изменить пароль");
            if (login != null && password != null)
            {
                updateUser();
                if (login == user.Password)
                {
                    if (password != login)
                    {
                        if (password.Length < 8)
                        {
                            MessageBox.Show("длина пароля 8 символов");
                            return;
                        }
                        int chislo = 0;
                        int up = 0;
                        int down = 0;
                        foreach (char v in password)
                        {
                            if (Char.IsDigit(v))
                            {
                                chislo++;
                            }
                            if (Char.IsLower(v))
                            {
                                down++;
                            }
                            if (Char.IsUpper(v))
                            {
                                up++;
                            }
                        }
                        if (up > 0 && chislo > 0 && down > 0)
                        {
                            string url = $"https://localhost:7167/api/User/EditUser";

                            user.Password = password;

                            var json = JsonConvert.SerializeObject(user);
                            var content = new StringContent(json, Encoding.UTF8, "application/json");
                            try
                            {
                                HttpResponseMessage response = await client.PutAsync(url, content);
                                if (response.IsSuccessStatusCode)
                                {
                                    MessageBox.Show("Вы успешно изменили пароль!");
                                    updateUser();
                                }
                                else
                                {
                                    MessageBox.Show("Произошли неполадки, вы не смогли изменить пароль в личном профиле!");
                                }
                            }
                            catch (HttpRequestException ex)
                            {
                                MessageBox.Show($"HTTP Error {ex.Message}");
                            }
                        }
                        else
                        {
                            MessageBox.Show("пароль должен содержать хотя бы одну заглавную букву, одну строчную и одну цифруч");
                        }
                    }
                    else
                    {
                        MessageBox.Show("пароли совпадают");
                    }
                }
                else
                {
                    MessageBox.Show("неверный старый пароль");
                }
            }
            else
            {
                MessageBox.Show("надо было заполнить все данные");
            }
        }
    }
}