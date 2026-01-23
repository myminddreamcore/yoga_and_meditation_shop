using est_Api.models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Registration_wpf
{
    public partial class Registration : Window
    {
        private static readonly HttpClient client = new HttpClient();

        public Registration()
        {
            InitializeComponent();
        }

        private async void RegistrButton_Click(object sender, RoutedEventArgs e)
        {
            if (!V() )
            {
                return;
            }
            if (chb.IsChecked != true)
            {
                MessageBox.Show("разрешите обработку персональных данных");
                return;
            }

            string url = "https://localhost:7167/api/User/Registration";
            string[] nameParts = fio.Text.Trim().Split(' ');

            if (nameParts.Length < 3)
            {
                MessageBox.Show("Введите Фамилию, Имя и Отчество через пробел");
                return;
            }

            User newuser = new User
            {
                Surname = nameParts[0],
                Name = nameParts[1],
                Patronymic = nameParts[2],
                Phone = phone.Text.Trim(),
                Email = email.Text.Trim(),
                Password = password.Text
            };

            var json = JsonConvert.SerializeObject(newuser);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                HttpResponseMessage response = await client.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    StaticUser.Id = newuser.Id;
                    StaticUser.usercurrent = newuser;
                    MainWindow m = new MainWindow();
                    m.Show();
                    Close();
                    MessageBox.Show("Вы успешно зарегистрировались");
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка регистрации: {response.StatusCode}\n{errorContent}");
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}");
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
            if (!Password())
                return false;
            if (!PasswordMatch())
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

            if (nameParts.Length < 3)
            {
                MessageBox.Show("Введите Фамилию, Имя и Отчество через пробел");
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
                MessageBox.Show("Введите корректный номер телефона\nФормат: +7 XXX XXX-XX-XX или 8 XXX XXX-XX-XX");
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
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase))
            {
                MessageBox.Show("Введите корректный email адрес\nПример: example@mail.ru");
                return false;
            }
            return true;
        }

        private bool Password()
        {
            string passwordText = password.Text;

            if (string.IsNullOrWhiteSpace(passwordText))
            {
                MessageBox.Show("Введите пароль");
                return false;
            }
            if (passwordText.Length < 8)
            {
                MessageBox.Show("Пароль должен содержать минимум 8 символов");
                return false;
            }
            if (!passwordText.Any(char.IsUpper))
            {
                MessageBox.Show("Пароль должен содержать хотя бы одну заглавную букву");
                return false;
            }
            if (!passwordText.Any(char.IsLower))
            {
                MessageBox.Show("Пароль должен содержать хотя бы одну строчную букву");
                return false;
            }
            if (!passwordText.Any(char.IsDigit))
            {
                MessageBox.Show("Пароль должен содержать хотя бы одну цифру");
                return false;
            }
            if (!Regex.IsMatch(passwordText, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]"))
            {
                MessageBox.Show("Пароль должен содержать хотя бы один специальный символ\n(! @ # $ % ^ & * и т.д.)");
                return false;
            }

            return true;
        }

        private bool PasswordMatch()
        {
            if (password.Text != povtorparol.Text)
            {
                MessageBox.Show("Пароли не совпадают");
                return false;
            }
            return true;
        }



        
        private void email_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LWin || e.Key == Key.LWin || e.Key == Key.RightCtrl || e.Key == Key.LeftCtrl)
            {
                MessageBox.Show("вставка запрещена");
                e.Handled = true; return;

            }
        }

        private void password_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LWin || e.Key == Key.LWin || e.Key == Key.RightCtrl || e.Key == Key.LeftCtrl)
            {
                MessageBox.Show("вставка запрещена");
                e.Handled = true; return;

            }
        }

        private void phone_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LWin || e.Key == Key.LWin || e.Key == Key.RightCtrl || e.Key == Key.LeftCtrl)
            {
                MessageBox.Show("вставка запрещена");
                e.Handled = true; return;

            }
        }

        private void fio_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LWin || e.Key == Key.LWin || e.Key == Key.RightCtrl || e.Key == Key.LeftCtrl)
            {
                MessageBox.Show("вставка запрещена");
                e.Handled = true; return;

            }
        }

        private void povtorparol_PreviewKeyDown(object sender, KeyEventArgs e)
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

        private void NazadButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow authorization = new MainWindow();
            authorization.Show();
            Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MainWindow authorization = new MainWindow();
            authorization.Show();
            Close();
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

        private void password_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (e.Text == " ")
            {
                e.Handled = true;
                MessageBox.Show("Пароль не может содержать пробелы");
                return;
            }
            TextBox textBox = sender as TextBox;
            if (textBox != null && textBox.Text.Length >= 8)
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

        private void povtorparol_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (e.Text == " ")
            {
                e.Handled = true;
                return;
            }
            TextBox textBox = sender as TextBox;
            if (textBox != null && textBox.Text.Length >= 8)
            {
                e.Handled = true;
            }
        }
    }
}