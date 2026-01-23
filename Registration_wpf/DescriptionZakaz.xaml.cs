using est_Api.models;
using Microsoft.Win32;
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

namespace Registration_wpf
{
    /// <summary>
    /// Логика взаимодействия для DescriptionZakaz.xaml
    /// </summary>
    public partial class DescriptionZakaz : Window
    {
        public Order order;
        public DescriptionZakaz(Order o)
        {
            InitializeComponent();
            order = o;
            number.Content = $"Номер заказа: {o.Id}";
            date.Content = String.Format("дата заказа: {0:dd.MM.yyyy}", o.date);
            adress.Content = $"Адрес: {o.adress}";
            pay.Content = $"Оплата: {o.type_pay}";
            description.Content = "Описание:";
            double sum = 0;
            foreach (var v in o.order)
            {
                description.Content += $"{v.Name} {v.Col_tovar}шт. {v.Price} рублей\n";
                sum += v.Price;
            }
            description.Content += "Стоимоcть доставки: 200 рублей";
            sum += 200;
            price.Content = $"Итоговая стоимость: {sum} рублей";
            LoadTovar();
        }
        private static readonly HttpClient tov = new HttpClient();

        public List<string> Tovars = new List<string>();

        public async void LoadTovar()
        {
            try
            {
                List<string> list = new List<string>();
                foreach(var v in order.order)
                {
                    list.Add(v.Photo);
                }
                Tovars = list;
                ItemsControlTovars.ItemsSource = Tovars;
                

                
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Error {ex.Message}");
            }
        }

        private void nazadglavnaya_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Orders s = new Orders();
            s.Show();
            Close();
        }

        private async void see_Click(object sender, RoutedEventArgs e)
        {
            string url = $"https://localhost:7167/api/Order/GetReceipt/{order.Id}";
            try
            {
                HttpResponseMessage response = await tov.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string receiptContent = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(receiptContent, "Квитанция заказа");
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Error {ex.Message}");
            }
        }

        private async void save_Click(object sender, RoutedEventArgs e)
        {
            
           

            try
            {
                string url = $"https://localhost:7167/api/Order/GetReceiptFile/{order.Id}";
                

                HttpResponseMessage response = await tov.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    SaveFileDialog saveDialog = new SaveFileDialog();
                    saveDialog.FileName = $"Квитанция_{order.Id}.txt";
                    saveDialog.Filter = "Текстовые файлы|*.txt";

                    if (saveDialog.ShowDialog() == true)
                    {
                        byte[] fileBytes = await response.Content.ReadAsByteArrayAsync();
                        System.IO.File.WriteAllBytes(saveDialog.FileName, fileBytes);
                        MessageBox.Show("Квитанция сохранена!");
                    }
                }
                else
                {
                    MessageBox.Show("Квитанция не найдена");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
    
}
