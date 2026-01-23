using Newtonsoft.Json;
using System;
namespace est_Api.models
{
    public class JsonClass
    {
        static string path = Environment.CurrentDirectory + "/Data/User.json";
        public static List<User> GetUser()
        {
            if (!File.Exists(path))
            {
                File.WriteAllText(path, "[]");
            }
            return JsonConvert.DeserializeObject<List<User>>(File.ReadAllText(path));
        }
        static string path2 = Environment.CurrentDirectory + "/Data/Baskets.json";
        public static List<Basket> GetBasket()
        {
            if (!File.Exists(path2))
            {
                File.WriteAllText(path2, "[]");
            }
            return JsonConvert.DeserializeObject<List<Basket>>(File.ReadAllText(path2));
        }
        static string path3 = Environment.CurrentDirectory + "/Data/Orders.json";
        public static List<Order> GetOrder()
        {
            if (!File.Exists(path3))
            {
                File.WriteAllText(path3, "[]");
            }
            return JsonConvert.DeserializeObject<List<Order>>(File.ReadAllText(path3));
        }
        static string path4 = Environment.CurrentDirectory + "/Data/Tovar.json";
        public static List<Tovar> GetTovar()
        {
            if (!File.Exists(path4))
            {
                File.WriteAllText(path4, "[]");
            }
            return JsonConvert.DeserializeObject<List<Tovar>>(File.ReadAllText(path4));
        }
    }
}
