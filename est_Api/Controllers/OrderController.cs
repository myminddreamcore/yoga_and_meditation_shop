using est_Api.models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace est_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        static string path = Environment.CurrentDirectory + "/Data/Orders.json";
        static string path2 = Environment.CurrentDirectory + "/Data/Baskets.json";
        static string path3 = Environment.CurrentDirectory + "/Data/Tovar.json";
        static string path1 = Environment.CurrentDirectory + "/Data/User.json";
        // GET api/<UserController>/5
        [HttpGet("Admin/Order/{id}")]
        public ActionResult<Order> GetOrder(int id)
        {
            var user = JsonClass.GetOrder().FirstOrDefault(x => x.Id == id);
            return user == null ? NotFound("заказ не найден") : Ok(user);

        }
        [HttpGet("OrderByIdUser/{id}")]
        public ActionResult<Order> GetAllOrderUser(int id)
        {
            var user = JsonClass.GetOrder().FindAll(x => x.user_Id == id);
            return user.Count() == 0 ? NotFound("заказы не найдены") : Ok(user);

        }
        [HttpGet("OrderByIdUser/Actual/{id}")]
        public ActionResult<Order> GetOrderUser(int id)
        {
            var user = JsonClass.GetOrder().FindAll(x => x.user_Id == id&& x.status=="Доставляется").OrderByDescending(x => x.date);
            return user.Count()==0 ? NotFound("заказы не найдены") : Ok(user);

        }
        [HttpGet("OrderByIdUser/DisActual/{id}")]
        public ActionResult<Order> DisGetOrderUser(int id)
        {
            var user = JsonClass.GetOrder().FindAll(x => x.user_Id == id && x.status != "Доставляется").OrderByDescending(x => x.date);
            return user.Count() == 0 ? NotFound("заказы не найдены") : Ok(user);

        }
        [HttpGet("Admin/GetAllOrderActive")]
        public ActionResult<Order> GetAllOrdersActive()
        {
            var user = JsonClass.GetOrder().Where(x=>x.status== "Доставляется").OrderByDescending(x=>x.date).ToList();
            return user.Count() == 0 ? NotFound("Файл пустой") : Ok(user);

        }
        [HttpGet("Admin/GetAllOrderDisActive")]
        public ActionResult<Order> GetAllOrdersDisactive()
        {
            var user = JsonClass.GetOrder().Where(x => x.status != "Доставляется").OrderByDescending(x => x.date).ToList();
            return user.Count() == 0 ? NotFound("Файл пустой") : Ok(user);

        }
        [HttpGet("GetReceipt/{orderId}")]
        public IActionResult GetReceipt(int orderId)
        {
            List<Order> orders = JsonClass.GetOrder() ?? new List<Order>();
            int userid = orders.FirstOrDefault(x => x.Id == orderId).user_Id;
            List<User> user = JsonClass.GetUser() ?? new List<User>();
            User curr = user.FirstOrDefault(x => x.Id == userid);
            if (curr.docs == null || !curr.docs.ContainsKey(orderId))
            {
                return NotFound("Квитанция не найдена");
            }
            string filePath = curr.docs[orderId];
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("Файл квитанции не найден");
            }
            try
            {
               
                string receiptContent = System.IO.File.ReadAllText(filePath, Encoding.UTF8);
                return Ok(receiptContent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка при чтении квитанции: {ex.Message}");
            }
        }
        [HttpGet("GetReceiptFile/{orderId}")]
        public IActionResult GetReceiptFile(int orderId)
        {
            List<Order> orders = JsonClass.GetOrder() ?? new List<Order>();
            int userid = orders.FirstOrDefault(x => x.Id == orderId).user_Id;
            List<User> user = JsonClass.GetUser() ?? new List<User>();
            User curr = user.FirstOrDefault(x => x.Id == userid);
            if (curr.docs == null || !curr.docs.ContainsKey(orderId))
                return NotFound();

            string filePath = curr.docs[orderId];
            byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
            string fileName = Path.GetFileName(filePath);

            return File(fileBytes, "text/plain", fileName);
        }
        [HttpPost("PutNewOrder")]
        public ActionResult<Tovar> PutOrder(Order t)
        {
            List<Order> users = JsonClass.GetOrder() ?? new List<Order>();
            List<Basket> basket = JsonClass.GetBasket() ?? new List<Basket>();
            List<Tovar> tovars = JsonClass.GetTovar() ?? new List<Tovar>();
            List<User> user = JsonClass.GetUser() ?? new List<User>();
            User curr = user.FirstOrDefault(x => x.Id == t.user_Id);
            var r = basket.Where(x => x.id_user == t.user_Id).ToList();
            List<Basket> end = new List<Basket>();
            foreach (var b in r)
            {
                var s = tovars.FirstOrDefault(x => x.Id == b.Id_tovar);
                if (s.Col >= b.Col_tovar)
                {
                    end.Add(b);
                }
            }

            if (end.Count() > 0)
            {
                int maxId = users.Count > 0 ? users.Max(x => x.Id) : 0;
                t.order = end;
                t.Id = maxId + 1;
                t.date = DateTime.Today;
                t.status = "Доставляется";
                t.Full_name = $"{curr.Surname} {curr.Name[0]}. {curr.Patronymic[0]}.";
                foreach (var v in end)
                {
                    var f = tovars.FirstOrDefault(x => x.Id == v.Id_tovar);
                    f.Col = f.Col - v.Col_tovar;
                }

                basket.RemoveAll(x => x.id_user == t.user_Id);
                
                users.Add(t);

                
                string projectPath = Directory.GetCurrentDirectory();
                string receiptsFolder = Path.Combine(projectPath, "Receipts");
                if (!Directory.Exists(receiptsFolder))
                {
                    Directory.CreateDirectory(receiptsFolder);
                }

                string fileName = $"Receipt_Order_{t.Id}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                string filePath = Path.Combine(receiptsFolder, fileName);
                string receiptContent = Sozdatreceipt(t, t.order, tovars);
                System.IO.File.WriteAllText(filePath, receiptContent, Encoding.UTF8);
                
                curr.docs.Add(t.Id, filePath);
                string newJson1 = JsonConvert.SerializeObject(user, Formatting.Indented);
                System.IO.File.WriteAllText(path1, newJson1);

                string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                System.IO.File.WriteAllText(path, newJson);
                string newJson2 = JsonConvert.SerializeObject(tovars, Formatting.Indented);
                System.IO.File.WriteAllText(path3, newJson2);
                string newJs = JsonConvert.SerializeObject(basket, Formatting.Indented);
                System.IO.File.WriteAllText(path2, newJs);
                return StatusCode(201, t);
            }
            else
            {
                return BadRequest("у пользователя нет товаров в корзине");
            }
        }
        

        private string Sozdatreceipt(Order order, List<Basket> orderItems, List<Tovar> tovars)
        {
            StringBuilder receipt = new StringBuilder();

            receipt.AppendLine("=================================");
            receipt.AppendLine("           КВИТАНЦИЯ            ");
            receipt.AppendLine("=================================");
            receipt.AppendLine($"Номер заказа: #{order.Id}");
            receipt.AppendLine($"Дата: {order.date:dd.MM.yyyy}");
            receipt.AppendLine($"Статус: {order.status}");
            receipt.AppendLine($"Пользователь: {order.Full_name}");
            receipt.AppendLine("---------------------------------");
            receipt.AppendLine("ТОВАРЫ:");
            receipt.AppendLine("---------------------------------");

            double totalAmount = 0;

            foreach (var item in orderItems)
            {
                var tovar = tovars.FirstOrDefault(t => t.Id == item.Id_tovar);
                if (tovar != null)
                {
                    double itemTotal = tovar.Price * item.Col_tovar;
                    totalAmount += itemTotal;

                    receipt.AppendLine($"{tovar.Name}");
                    receipt.AppendLine($"  Цена: {tovar.Price} x {item.Col_tovar} шт.");
                    receipt.AppendLine($"  Сумма: {itemTotal}");
                    receipt.AppendLine();
                }
            }
            receipt.AppendLine($"Доставка  Сумма: 200");

            receipt.AppendLine("---------------------------------");
            receipt.AppendLine($"ИТОГО: {totalAmount+200} РУБЛЕЙ");
            receipt.AppendLine("=================================");
            receipt.AppendLine("Спасибо за ваш заказ!");
            receipt.AppendLine("=================================");

            return receipt.ToString();
        }
                
                
            
            
        

        // PUT api/<UserController>/5
        [HttpPut("Admin/EditOrder")]
        public ActionResult<Order> EditOrder(Order s)
        {
            List<Order> users = JsonClass.GetOrder() ?? new List<Order>();
            var usercheck = users.FirstOrDefault(x => x.Id == s.Id);
            if (usercheck != null)
            {
                
                usercheck.status = s.status;
                string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                System.IO.File.WriteAllText(path, newJson);
                return Ok("вы успешно отредактировали заказ");
                

            }
            else
            {
                return NotFound("такого заказа нет");
            }
        }
    }
}
