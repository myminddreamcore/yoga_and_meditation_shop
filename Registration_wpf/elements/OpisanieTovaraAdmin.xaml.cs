using est_Api.models;
using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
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

namespace Registration_wpf.elements
{
    /// <summary>
    /// Логика взаимодействия для OpisanieTovaraAdmin.xaml
    /// </summary>
    public partial class OpisanieTovaraAdmin : Window
    {
        public Tovar q;
        public OpisanieTovaraAdmin(Tovar t)
        {
            InitializeComponent();
            if (t != null)
            {
                redact.Visibility = Visibility.Visible;
                razdel.ItemsSource = new string[] { "медитация", "йога" };
                name.Text = t.Name;
                q = t;
                col.Text = t.Col.ToString();
                zen.Text = t.Price.ToString();
                description.Text = t.Description.ToString();
                rating.Text = t.Rating.ToString();
                razdel.SelectedItem = t.Razdel;
            }
            else
            {
                razdel.ItemsSource = new string[] { "медитация", "йога" };
                add.Visibility = Visibility.Visible;
            }
        }
        public string path_photo = "";
        public HttpClient client = new HttpClient();
        private async void add_Click(object sender, RoutedEventArgs e)
        {
            if (name.Text != "" && description.Text != "" && zen.Text != "" &&
    rating.Text != "" && col.Text != "" && razdel.SelectedItem != null &&
    path_photo != "" && Convert.ToDouble(rating.Text) <= 5)
            {
                Tovar tttttt = new Tovar()
                {
                    Name = name.Text,
                    Description = description.Text,
                    Price = Convert.ToDouble(zen.Text),
                    Rating = Convert.ToDouble(rating.Text),
                    Col = Convert.ToInt32(col.Text),
                    Razdel = razdel.SelectedItem.ToString(),
                    Photo = path_photo
                };


                string url = "https://localhost:7167/api/Tover/PutTovar";
                var json = JsonConvert.SerializeObject(tttttt);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                try
                {
                    HttpResponseMessage response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {

                        MessageBox.Show("Вы успешно добавили новый товар");
                        AdminWindow adminWindow = new AdminWindow();
                        adminWindow.Show();
                        Close();
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        MessageBox.Show($"Ошибка добавления: {response.StatusCode}\n{errorContent}");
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
            else
            {
                MessageBox.Show("заполните все поля и введите корректный рейтинг");
            }
        }

        private async void redact_Click(object sender, RoutedEventArgs e)
        {
            if (name.Text != "" && description.Text != "" && zen.Text != "" &&
rating.Text != "" && col.Text != "" && razdel.SelectedItem != null &&
 Convert.ToDouble(rating.Text) <= 5)
            {
                Tovar tttttt;
            if (path_photo == "")
            {
                    tttttt = new Tovar()
                    {
                        Id = q.Id,
                        Photo = q.Photo,
                        Name = name.Text,
                        Description = description.Text,
                        Price = Convert.ToDouble(zen.Text),
                        Rating = Convert.ToDouble(rating.Text),
                        Col = Convert.ToInt32(col.Text),
                        Razdel = razdel.SelectedItem.ToString(),

                    };
            }
            else
            {
                    tttttt = new Tovar()
                    {
                        Id =q.Id,
                    Name = name.Text,
                        Description = description.Text,
                        Price = Convert.ToDouble(zen.Text),
                        Rating = Convert.ToDouble(rating.Text),
                        Col = Convert.ToInt32(col.Text),
                        Razdel = razdel.SelectedItem.ToString(),
                        Photo = path_photo
                    };
            }
            string url = "https://localhost:7167/api/Tover/EditTovar";
            var json = JsonConvert.SerializeObject(tttttt);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                HttpResponseMessage response = await client.PutAsync(url, content);

                if (response.IsSuccessStatusCode)
                {

                    MessageBox.Show("Вы успешно отредактировали  товар");
                    AdminWindow adminWindow = new AdminWindow();
                    adminWindow.Show();
                        Close();
                    }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка редактирования: {response.StatusCode}\n{errorContent}");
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
            else
            {
                MessageBox.Show("заполните все поля и введите корректный рейтинг");
            }
}

        private void photo_Click(object sender, RoutedEventArgs e)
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

                    path_photo = selectedImagePath;
                    
                }
                else
                {
                    MessageBox.Show("неверный формат файла фото");
                }
            }
        }

        private void obratno_MouseDown(object sender, MouseButtonEventArgs e)
        {
            AdminWindow a = new AdminWindow();
            a.Show();
            Close();
        }

        private void zen_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (zen.Text.Length < 4)
            {
                foreach (char t in e.Text)
                {
                    if (t == ',' && (zen.Text.Contains(".") || zen.Text.Length == 0))
                    {
                        e.Handled = true;
                        return;
                    }
                    else if (t != ',' && !Char.IsDigit(t))
                    {
                        e.Handled = true;
                        return;
                    }
                }
            }
            else
            {
                e.Handled = true;
                return;
            }
        }

        private void col_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (col.Text.Length < 3)
            {
                foreach (char t in e.Text)
                {
                    
                    if (!Char.IsDigit(t))
                    {
                        e.Handled = true;
                        return;
                    }
                }
            }
            else
            {
                e.Handled = true;
                return;
            }
        }

        private void rating_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (rating.Text.Length < 3)
            {
                foreach (char t in e.Text)
                {
                    if (t == ',' && (rating.Text.Contains(".") || rating.Text.Length == 0))
                    {
                        e.Handled = true;
                        return;
                    }
                    else if (t != ',' && !Char.IsDigit(t))
                    {
                        e.Handled = true;
                        return;
                    }
                }
            }
            else
            {
                e.Handled = true;
                return;
            }
        }

        private void name_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (name.Text.Length < 50)
            {

            }
            else
            {
                e.Handled= true;
                return;
            }
        }

        private void description_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (description.Text.Length < 100)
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
