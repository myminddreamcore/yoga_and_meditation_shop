using est_Api.models;
using Microsoft.AspNetCore.SignalR.Protocol;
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

namespace Registration_wpf
{
    /// <summary>
    /// Логика взаимодействия для KartochkaTovarKorzina.xaml
    /// </summary>
    public partial class KartochkaTovarKorzina : UserControl
    {
        public KartochkaTovarKorzina()
        {
            InitializeComponent();
        }
        public HttpClient client = new HttpClient();
        private async void deletebasket_Click(object sender, RoutedEventArgs e)
        {
            Basket currentTovar = this.DataContext as Basket;
            MessageBoxResult msg = MessageBox.Show($"вы уверены что вы хотите удалить {currentTovar.Name} из корзины?", "Оповещение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (msg == MessageBoxResult.Yes)
            {
                

                if (currentTovar != null)
                {
                    string url = $"https://localhost:7167/api/Basket/DeleteBasket/{currentTovar.id_busket}";

                    try
                    {
                        HttpResponseMessage response = await client.DeleteAsync(url);
                        if (response.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Вы успешно удалили товар из корзины");
                            var currentWindow = Window.GetWindow(this) as Korzina;
                            if (currentWindow != null)
                            {
                                Korzina newKorzina = new Korzina();
                                newKorzina.Show();
                                currentWindow.Close();
                            }


                        }
                    }
                    catch (HttpRequestException ex)
                    {
                        MessageBox.Show($"HTTP Request Error: {ex.Message}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибки: {ex}");
                    }
                }
            }
        }

        private async void plustovar_Click(object sender, RoutedEventArgs e)
        {
            Basket currentTovar = this.DataContext as Basket;
            if (currentTovar != null)
            {
                string url = $"https://localhost:7167/api/Basket/User/EditBasketPlusOne/{currentTovar.id_busket}";
                var json = JsonConvert.SerializeObject(currentTovar.id_busket);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                try
                {
                    HttpResponseMessage response = await client.PutAsync(url, content);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Вы успешно добавили добавили товар");
                        var currentWindow = Window.GetWindow(this) as Korzina;
                        if (currentWindow != null)
                        {
                            Korzina newKorzina = new Korzina();
                            newKorzina.Show();
                            currentWindow.Close();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Этого товара уже нет в наличии");
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"HTTP Request Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибки: {ex}");
                }
            }
        }

        private async void minustovar_Click(object sender, RoutedEventArgs e)
        {
            Basket currentTovar = this.DataContext as Basket;
            if (currentTovar != null)
            {
                string url = $"https://localhost:7167/api/Basket/User/EditBasketMinusOne/{currentTovar.id_busket}";
                var json = JsonConvert.SerializeObject(currentTovar.id_busket);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                try
                {
                    HttpResponseMessage response = await client.PutAsync(url, content);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Вы успешно уменьшили товар");
                        var currentWindow = Window.GetWindow(this) as Korzina;
                        if (currentWindow != null)
                        {
                            Korzina newKorzina = new Korzina();
                            newKorzina.Show();
                            currentWindow.Close();
                        }
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"HTTP Request Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибки: {ex}");
                }
            }
        }
    }
}
