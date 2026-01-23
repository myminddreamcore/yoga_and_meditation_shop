using est_Api.models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для OformlenieZakaza.xaml
    /// </summary>
    public partial class OformlenieZakaza : Window
    {
        public OformlenieZakaza()
        {
            InitializeComponent();
            Load();

        }
        public string []adresses = {"ул. бакалинская д. 56", "ул. революционная д. 78", "ул. октябрьской революции д. 90", "ул. советская д. 5", };
        public bool adress = false;
        public bool dostavka = false;
        public bool oplata = false;
        private void nazadkorzina_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Korzina k = new Korzina();
            k.Show();
            Close();
        }
        public void Load()
        {
            
            var list = StaticUser.usercurrent.adresses;
            cbadress.ItemsSource = list; 
            cbpunct.ItemsSource = adresses;
        }
        

        private void samovyvoz_Checked(object sender, RoutedEventArgs e)
        {
            labelpunkt.Visibility=Visibility.Visible;
            cbpunct.Visibility = Visibility.Visible;
            addadresschb.IsChecked = false;
            labeladress.Visibility = Visibility.Hidden;
            cbadress.Visibility = Visibility.Hidden;
            addadresschb.Visibility = Visibility.Hidden;
            dostavka = true;
           
        }

        private void kyrier_Checked(object sender, RoutedEventArgs e)
        {
            labelpunkt.Visibility = Visibility.Hidden;
            cbpunct.Visibility = Visibility.Hidden;
            labeladress.Visibility = Visibility.Visible;
            cbadress.Visibility = Visibility.Visible;
            addadresschb.Visibility = Visibility.Visible;
            dostavka = true;

        }

        private void addadresschb_Unchecked(object sender, RoutedEventArgs e)
        {
            labelstreet.Visibility = Visibility.Hidden;
            street.Visibility = Visibility.Hidden;
            labelhouse.Visibility = Visibility.Hidden;
            house.Visibility = Visibility.Hidden;
            lableflat.Visibility = Visibility.Hidden;
            flat.Visibility = Visibility.Hidden;
            addadress.Visibility = Visibility.Hidden;
        }

        private void addadresschb_Checked(object sender, RoutedEventArgs e)
        {
            labelstreet.Visibility = Visibility.Visible;
            street.Visibility = Visibility.Visible;
            labelhouse.Visibility = Visibility.Visible;
            house.Visibility = Visibility.Visible;
            lableflat.Visibility = Visibility.Visible;
            flat.Visibility = Visibility.Visible;
            addadress.Visibility = Visibility.Visible;

        }

        private void card_Checked(object sender, RoutedEventArgs e)
        {
            dannyekarty.Visibility = Visibility.Visible;
            number.Visibility = Visibility.Visible;
            numbercard.Visibility = Visibility.Visible;
            date.Visibility = Visibility.Visible;
            datecard.Visibility = Visibility.Visible;
            cvc.Visibility = Visibility.Visible;
            cvccard.Visibility = Visibility.Visible;
            oplatit.Visibility = Visibility.Visible;
            
            
        }

        private async void nalich_Checked(object sender, RoutedEventArgs e)
        {
            dannyekarty.Visibility = Visibility.Hidden;
            number.Visibility = Visibility.Hidden;
            numbercard.Visibility = Visibility.Hidden;
            date.Visibility = Visibility.Hidden;
            datecard.Visibility = Visibility.Hidden;
            cvc.Visibility = Visibility.Hidden;
            cvccard.Visibility = Visibility.Hidden;
            oplatit.Visibility = Visibility.Hidden;
            
            if ((cbadress.SelectedItem != null || cbpunct.SelectedItem != null) && (nalich.IsChecked==true || card.IsChecked==true))

            {
                string url = $"https://localhost:7167/api/Basket/User_{StaticUser.Id}";
                try
                {
                    HttpResponseMessage response = await tov.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string responseResult = await response.Content.ReadAsStringAsync();
                        var userLoad = JsonConvert.DeserializeObject<List<Basket>>(responseResult);
                        double sum = 0;
                        if (userLoad != null)
                        {
                            foreach (var item in userLoad)
                            {
                                opisanie.Content += $"{item.Name} {item.Price} рублей {item.Col_tovar} шт\n";
                                sum += item.Price * item.Col_tovar;
                            }
                            sum += 200;
                            opisanie.Content += $"Итоговая стоимость: {sum} рублей";
                            opisanie.Content += $"Всего: {userLoad.Count} товаров";
                        }
                        
                            }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Error {ex.Message}");
                }

                adressdostavki.Content = "Адрес доставки:";
                adressdostavki.Content += cbadress.SelectedItem != null ? cbadress.SelectedItem.ToString() : cbpunct.SelectedItem.ToString();
                cbadress.IsEnabled = false;
                cbpunct.IsEnabled = false;
                samovyvoz.IsEnabled = false;
                kyrier.IsEnabled = false;
                nalich.IsEnabled = false;
                card.IsEnabled = false;
                oplata = true;
            }
            
        }
        public HttpClient tov = new HttpClient();
        private async void addadress_Click(object sender, RoutedEventArgs e)
        {
            string full_adress = $"ул. {street.Text} д. {house.Text} кв.{flat.Text}";
            string url = $"https://localhost:7167/api/User/AddAdress/{StaticUser.Id}/{full_adress}";

            try
            {
                HttpResponseMessage response = await tov.PutAsync(url, null);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Новый адрес успешно добавлен");
                    street.Text = "";
                    house.Text = "";
                    flat.Text = "";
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
                    MessageBox.Show($"Ошибка при добавлении адреса: {response.StatusCode} - {errorContent}");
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

        private async void oplatit_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateCardNumber())
            {
                MessageBox.Show("Введите корректный номер карты (16 цифр)");
                return;
            }

            if (!ValidateCardDate())
            {
                MessageBox.Show("Введите корректный срок действия карты (MM/YY)");
                return;
            }

            if (!ValidateCardCVC())
            {
                MessageBox.Show("Введите корректный CVC код (3-4 цифры)");
                return;
            }
            MessageBox.Show("опалата прошла успешно");
            if ((cbadress.SelectedItem != null || cbpunct.SelectedItem != null))
            {
                if (oplata)
                {
                    MessageBox.Show("вы уже оплатили заказ");
                    return;
                }
                cvccard.Text = "";
                datecard.Text = "";
                numbercard.Text = "";
                opisanie.Content = $"Описание заказа:";
                string url = $"https://localhost:7167/api/Basket/User_{StaticUser.Id}";
                try
                {
                    HttpResponseMessage response = await tov.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string responseResult = await response.Content.ReadAsStringAsync();
                        var userLoad = JsonConvert.DeserializeObject<List<Basket>>(responseResult);
                        double sum = 0;
                        if (userLoad != null)
                        {
                            foreach (var item in userLoad)
                            {
                                opisanie.Content += $"{item.Name} {item.Price} рублей {item.Col_tovar} шт\n";
                                sum += item.Price * item.Col_tovar;
                            }
                            sum += 200;
                            opisanie.Content += $"Итоговая стоимость: {sum} рублей";
                            opisanie.Content += $"Всего: {userLoad.Count} товаров";
                        }
                        oplata = true;
                        adressdostavki.Content = "Адрес доставки:";
                        adressdostavki.Content += cbadress.SelectedItem != null ? cbadress.SelectedItem.ToString() : cbpunct.SelectedItem.ToString();

                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Error {ex.Message}");
                }

                
            }
            else
            {
                MessageBox.Show("заполните адрес, способ оплаты и доставки");
            }
        }

        private async void podtverdit_Click(object sender, RoutedEventArgs e)
        {
            if (adress && oplata&&dostavka)
            {
                string url = $"https://localhost:7167/api/Order/PutNewOrder";
                Order olduser = new Order
                {
                    Id = 0,
                    user_Id = StaticUser.Id,
                    adress = cbadress.SelectedItem != null ? cbadress.SelectedItem.ToString() : cbpunct.SelectedItem.ToString(),
                    type_order = kyrier.IsChecked == true ? kyrier.Content.ToString() : samovyvoz.Content.ToString(),
                    type_pay = card.IsChecked == true ? card.Content.ToString() : nalich.Content.ToString(),
                    description = opisanie.Content.ToString()
                };

                var json = JsonConvert.SerializeObject(olduser);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                try
                {
                    HttpResponseMessage response = await tov.PostAsync(url, content);


                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Вы успешно сдделали заказ!");
                        Orders orders = new Orders();
                        orders.Show();
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Произошли неполадки, вы не смогли сделать заказ!");
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"HTTP Error {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("заполните адрес, способ оплаты и доставки");
            }
        }

        private void street_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LWin || e.Key == Key.LWin || e.Key == Key.RightCtrl || e.Key == Key.LeftCtrl)
            {
                MessageBox.Show("вставка запрещена");
                e.Handled = true; return;

            }
        }

        private void house_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LWin || e.Key == Key.LWin || e.Key == Key.RightCtrl || e.Key == Key.LeftCtrl)
            {
                MessageBox.Show("вставка запрещена");
                e.Handled = true; return;

            }
        }

        private void flat_PreviewKeyDown(object sender, KeyEventArgs e)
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

        private void numbercard_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!Regex.IsMatch(e.Text, @"^[\d]$"))
            {
                e.Handled = true;
                return;
            }

            TextBox textBox = sender as TextBox;
            if (textBox != null)
            {
                if (textBox.Text.Length >= 19)
                {
                    e.Handled = true;
                    return;
                }

                string currentText = textBox.Text.Replace(" ", "");
                if (currentText.Length > 0 && currentText.Length % 4 == 0 && currentText.Length < 16)
                {
                    textBox.Text += " ";
                    textBox.CaretIndex = textBox.Text.Length;
                }
            }
        }

        private void datecard_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!Regex.IsMatch(e.Text, @"^[\d]$"))
            {
                e.Handled = true;
                return;
            }

            TextBox textBox = sender as TextBox;
            if (textBox != null)
            {
                if (textBox.Text.Length >= 5)
                {
                    e.Handled = true;
                    return;
                }

                string currentText = textBox.Text.Replace("/", "");
                if (currentText.Length == 2 && textBox.Text.Length == 2)
                {
                    textBox.Text += "/";
                    textBox.CaretIndex = textBox.Text.Length;
                }

                if (currentText.Length == 2)
                {
                    int month = int.Parse(currentText);
                    if (month > 12 || month == 0)
                    {
                        e.Handled = true;
                        MessageBox.Show("Месяц должен быть от 01 до 12");
                        return;
                    }
                }
            }
        }

        private void cvccard_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!Regex.IsMatch(e.Text, @"^[\d]$"))
            {
                e.Handled = true;
                return;
            }

            TextBox textBox = sender as TextBox;
            if (textBox != null)
            {
                if (textBox.Text.Length >= 3)
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        


        private bool ValidateCardNumber()
        {
            string cardNumber = numbercard.Text.Replace(" ", "");
            return cardNumber.Length == 16 && Regex.IsMatch(cardNumber, @"^\d{16}$");
        }

        private bool ValidateCardDate()
        {
            string date = datecard.Text;
            if (date.Length != 5 || !Regex.IsMatch(date, @"^\d{2}/\d{2}$"))
                return false;

            string[] parts = date.Split('/');
            int month = int.Parse(parts[0]);
            int year = int.Parse(parts[1]);
            if (month < 1 || month > 12)
                return false;

            int currentYear = DateTime.Now.Year % 100;
            int currentMonth = DateTime.Now.Month;

            if (year < currentYear || (year == currentYear && month < currentMonth))
                return false;

            return true;
        }

        private bool ValidateCardCVC()
        {
            string cvc = cvccard.Text;
            return cvc.Length >= 3 && cvc.Length <= 4 && Regex.IsMatch(cvc, @"^\d+$");
        }

        private void flat_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (flat.Text.Length < 3)
            {
                if (!Regex.IsMatch(e.Text, @"^[\d]$"))
                {
                    e.Handled = true;
                    return;
                }
            }
            else
            {
                e.Handled = true;
                return;
            }
        }

        private void house_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {

            if (house.Text.Length < 2)
            {
                if (!Regex.IsMatch(e.Text, @"^[\d]$"))
                {
                    e.Handled = true;
                    return;
                }
            }
            else
            {
                e.Handled = true;
                return;
            }
            
        }

        private void street_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (street.Text.Length < 20)
            {
                if (!Regex.IsMatch(e.Text, @"^[а-яА-ЯёЁa-zA-Z\s\-]$"))
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = true;
                return;
            }
            
        }

        private async void cbadress_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if ((cbadress.SelectedItem != null || cbpunct.SelectedItem != null) && (nalich.IsChecked == true || card.IsChecked == true) && (kyrier.IsChecked==true || nalich.IsChecked==true))

            {
                string url = $"https://localhost:7167/api/Basket/User_{StaticUser.Id}";
                try
                {
                    HttpResponseMessage response = await tov.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string responseResult = await response.Content.ReadAsStringAsync();
                        var userLoad = JsonConvert.DeserializeObject<List<Basket>>(responseResult);
                        double sum = 0;
                        if (userLoad != null)
                        {
                            foreach (var item in userLoad)
                            {
                                opisanie.Content += $"{item.Name} {item.Price} рублей {item.Col_tovar} шт\n";
                                sum += item.Price * item.Col_tovar;
                            }
                            sum += 200;
                            opisanie.Content += $"Итоговая стоимость: {sum} рублей";
                            opisanie.Content += $"Всего: {userLoad.Count} товаров";
                        }
                        adress = true;
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Error {ex.Message}");
                }

                adressdostavki.Content = "Адрес доставки:";
                adressdostavki.Content += cbadress.SelectedItem != null ? cbadress.SelectedItem.ToString() : cbpunct.SelectedItem.ToString();
                cbadress.IsEnabled = false;
                cbpunct.IsEnabled = false;
                samovyvoz.IsEnabled = false;
                kyrier.IsEnabled = false;
                nalich.IsEnabled = false;
                card.IsEnabled = false;
            }
            else
            {
                string url = $"https://localhost:7167/api/Basket/User_{StaticUser.Id}";
                try
                {
                    HttpResponseMessage response = await tov.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string responseResult = await response.Content.ReadAsStringAsync();
                        var userLoad = JsonConvert.DeserializeObject<List<Basket>>(responseResult);

                        adress = true;
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Error {ex.Message}");
                }
            }
        }

        private async void cbpunct_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if ((cbadress.SelectedItem != null || cbpunct.SelectedItem != null) && (nalich.IsChecked == true || card.IsChecked == true) && (kyrier.IsChecked == true || nalich.IsChecked == true))

            {
                string url = $"https://localhost:7167/api/Basket/User_{StaticUser.Id}";
                try
                {
                    HttpResponseMessage response = await tov.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string responseResult = await response.Content.ReadAsStringAsync();
                        var userLoad = JsonConvert.DeserializeObject<List<Basket>>(responseResult);
                        double sum = 0;
                        if (userLoad != null)
                        {
                            foreach (var item in userLoad)
                            {
                                opisanie.Content += $"{item.Name} {item.Price} рублей {item.Col_tovar} шт\n";
                                sum += item.Price * item.Col_tovar;
                            }
                            sum += 200;
                            opisanie.Content += $"Итоговая стоимость: {sum} рублей";
                            opisanie.Content += $"Всего: {userLoad.Count} товаров";
                        }
                        adress = true;
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Error {ex.Message}");
                }

                adressdostavki.Content = "Адрес доставки:";
                adressdostavki.Content += cbadress.SelectedItem != null ? cbadress.SelectedItem.ToString() : cbpunct.SelectedItem.ToString();
                cbadress.IsEnabled = false;
                cbpunct.IsEnabled = false;
                samovyvoz.IsEnabled = false;
                kyrier.IsEnabled = false;
                nalich.IsEnabled = false;
                card.IsEnabled = false;
            }
            else
            {
                string url = $"https://localhost:7167/api/Basket/User_{StaticUser.Id}";
                try
                {
                    HttpResponseMessage response = await tov.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string responseResult = await response.Content.ReadAsStringAsync();
                        var userLoad = JsonConvert.DeserializeObject<List<Basket>>(responseResult);
                        
                        adress = true;
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Error {ex.Message}");
                }
            }
        }

        private void datecard_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LWin || e.Key == Key.RWin || e.Key == Key.RightCtrl || e.Key == Key.LeftCtrl)
            {
                MessageBox.Show("вставка запрещена");
                e.Handled = true; return;
            }
        }

        private void cvccard_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LWin || e.Key == Key.RWin || e.Key == Key.RightCtrl || e.Key == Key.LeftCtrl)
            {
                MessageBox.Show("вставка запрещена");
                e.Handled = true; return;
            }
        }

        private void numbercard_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LWin || e.Key == Key.RWin || e.Key == Key.RightCtrl || e.Key == Key.LeftCtrl)
            {
                MessageBox.Show("вставка запрещена");
                e.Handled = true; return;
            }
        }
    }
}
