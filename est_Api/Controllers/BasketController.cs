using est_Api.models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace est_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketController : ControllerBase
    {
        static string path = Environment.CurrentDirectory + "/Data/Baskets.json";
        // GET api/<UserController>/5
        [HttpGet("User_{id}")]
        public ActionResult<Basket> Get(int id)
        {
            var user = JsonClass.GetBasket().FindAll(x => x.id_user == id);
            var tovars = JsonClass.GetTovar() ?? new List<Tovar>();
            List<Basket> f = new List<Basket>();
            
            if (user != null)
            {

                if (tovars != null)
                {
                    foreach (var item in user)
                    {
                        var v = tovars.FirstOrDefault(x => x.Id == item.Id_tovar);
                        if (v.Col >= item.Col_tovar)
                        {
                            f.Add(item);
                        }
                    }

                    return f.Count() == 0 ? NotFound("не найдены заказы в корзине") : Ok(f);
                }
                else
                {
                    return BadRequest("товаров нет");
                }
            }
            else
            {
                return BadRequest("корзины нет");
            }


        }
        [HttpGet("UserAll_{id}")]
        public ActionResult<List<Basket>> GetAllID(int id)
        {
            var user = JsonClass.GetBasket().FindAll(x => x.id_user == id);
            //var tovars = JsonClass.GetTovar() ?? new List<Tovar>();
            //List<Basket> f = new List<Basket>();
            //foreach (var item in user)
            //{
            //    var v = tovars.FirstOrDefault(x => x.Id == item.Id_tovar);
            //    if(v.Col >= item.Col_tovar)
            //    {
            //        f.Add(item);
            //    }
            //}

            return user.Count() == 0 ? NotFound("не найдены заказы в корзине") : Ok(user);
        }



        [HttpPost("User/PutIntoBasket")]
        public ActionResult<Basket> PutIntoBasket(Basket t)
        {
            List<Basket> users = JsonClass.GetBasket() ?? new List<Basket>();
            var usercheck = JsonClass.GetTovar().FirstOrDefault(x => x.Id == t.Id_tovar);
            int col = JsonClass.GetTovar().FirstOrDefault(x => x.Id == usercheck.Id).Col;
            var m = users.Where(x => x.Id_tovar == t.Id_tovar && x.id_user == t.id_user).FirstOrDefault();
            if (m != null)
            {
                if (col >= m.Col_tovar + 1)
                {
                    m.Col_tovar++;
                    string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                    System.IO.File.WriteAllText(path, newJson);
                    return StatusCode(201, "вы добавили товар в корзину");
                }
                else
                {
                    return BadRequest("этого товара уже нет в нужно количестве");
                }
            }
            if (usercheck != null)
            {
                if (col >= 1)
                {
                    int maxId = users.Count > 0 ? users.Max(x => x.id_busket) : 0;
                    t.id_busket = maxId + 1;
                    users.Add(t);
                    string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                    System.IO.File.WriteAllText(path, newJson);
                    return StatusCode(201, "вы добавили товар в корзину");
                }
                else
                {
                    return BadRequest("этого товара уже нет в нужно количестве");
                }
            }
            else
            {
                
                
                return BadRequest("этого товара нет в списке товаров");
                
            }
        }

        // PUT api/<UserController>/5
        [HttpPut("User/EditBasketPlusOne/{id}")]
        public ActionResult<Basket> EditUserPlus(int id)
        {
            List<Basket> users = JsonClass.GetBasket() ?? new List<Basket>();
            var usercheck = users.FirstOrDefault(x => x.id_busket == id);
            int col = JsonClass.GetTovar().FirstOrDefault(x => x.Id == usercheck.Id_tovar).Col;
            if (usercheck != null)
            {

                if (col >= usercheck.Col_tovar + 1)
                {
                    usercheck.Col_tovar++;
                    string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                    System.IO.File.WriteAllText(path, newJson);
                    return StatusCode(201, "товар увеличился на одну единицу");
                }
                else
                {
                    return BadRequest("этого товара уже нет в нужном количестве");
                }

            }
            else
            {
                return NotFound("такого в корзине нет");
            }
        }
        // PUT api/<UserController>/5
        [HttpPut("User/EditBasketMinusOne/{id}")]
        public ActionResult<Basket> EditUserMinus(int id)
        {
            List<Basket> users = JsonClass.GetBasket();
            var usercheck = users.FirstOrDefault(x => x.id_busket == id);
            if (usercheck != null)
            {

                if (usercheck.Col_tovar > 1)
                {
                    usercheck.Col_tovar--;
                    string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                    System.IO.File.WriteAllText(path, newJson);
                    return Ok("вы успешно уменьшили товар на 1");
                }
                else
                {
                    users.Remove(usercheck);
                    string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                    System.IO.File.WriteAllText(path, newJson);
                    return Ok("вы успешно удалили товар из корзины");
                }


            }
            else
            {
                return NotFound("такого в корзине нет");
            }
        }

        // DELETE api/<UserController>/5
        [HttpDelete("DeleteBasket/{id}")]
        public ActionResult<Basket> DeleteBasket(int id)
        {
            List<Basket> users = JsonClass.GetBasket() ?? new List<Basket>();
            var usercheck = users.FirstOrDefault(x => x.id_busket == id);
            if (usercheck != null)
            {
                users.Remove(usercheck);
                string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                System.IO.File.WriteAllText(path, newJson);
                return Ok("вы успешно удалили товар из корзины");
            }
            else
            {
                return NotFound("такого в корзине нет");
            }
        }
    }
}
