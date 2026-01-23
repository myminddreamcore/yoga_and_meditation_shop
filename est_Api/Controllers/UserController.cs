using est_Api.models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Formatting = Newtonsoft.Json.Formatting;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace est_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        static string path = Environment.CurrentDirectory + "/Data/User.json";
        // GET api/<UserController>/5
        [HttpGet("{id}")]
        public ActionResult<User> Get(int id)
        {
            var user = JsonClass.GetUser().FirstOrDefault(x => x.Id == id&&x.status=="Действителен");
            return user == null ? NotFound("Пользователь не найден") : Ok(user);

        }
        [HttpGet("Parol/{email}")]
        public ActionResult<User> Get(string email)
        {
            var user = JsonClass.GetUser().FirstOrDefault(x => x.Email == email && x.status == "Действителен");
            return user == null ? NotFound("Пользователь не найден") : Ok(user);

        }
        [HttpGet("GetAll")]
        public ActionResult<User> GetAll()
        {
            var user = JsonClass.GetUser().Where(x=>x.status=="Действителен"&&x.Role!="Администратор").ToList();
            return user.Count() == 0 ? NotFound("Файл пустой") : Ok(user);

        }
        [HttpGet("GetAllDel")]
        public ActionResult<User> GetAllDel()
        {
            var user = JsonClass.GetUser().Where(x => x.status != "Действителен" && x.Role != "Администратор").ToList();
            return user.Count() == 0 ? NotFound("Файл пустой") : Ok(user);

        }
        // POST api/<UserController>
        [HttpPost("Authorization/{login}/{password}")]
        public ActionResult<User> Post(string login, string password)
        {
            var user = JsonClass.GetUser().FirstOrDefault(x => x.Email == login && x.Password == password&&x.status!= "Удален");
            return user == null  ? NotFound("такого пользователя нет") : Ok(user);
        }
        [HttpPost("Registration")]
        public ActionResult<User> Registration(User t)
        {
            List<User> users = JsonClass.GetUser() ?? new List<User>();
            var usercheck = JsonClass.GetUser().FirstOrDefault(x => x.Email.ToLower() == t.Email.ToLower());
            if (usercheck == null)
            {
                int maxId = users.Count > 0 ? users.Max(x => x.Id) : 0;
                t.Id = maxId + 1;
                t.status = "Действителен";
                t.Role = "Пользователь";
                users.Add(t);
                string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                System.IO.File.WriteAllText(path, newJson);
                return StatusCode(201, "вы успешно зарегистрированы");

            }
            else
            {
                return BadRequest("такой пользователь уже существует");
            }
        }

        // PUT api/<UserController>/5
        [HttpPut("EditUser")]
        public ActionResult<User> EditUser(User s)
        {
            List<User> users = JsonClass.GetUser() ?? new List<User>();
            var usercheck = users.FirstOrDefault(x => x.Id == s.Id);
            if (usercheck != null)
            {
                if (usercheck.Email != s.Email || usercheck.Phone != s.Phone)
                {
                    bool l = users.Any(u => u.Id != s.Id && (u.Email == s.Email || u.Phone == s.Phone));
                    if (l)
                    {
                        return BadRequest("пользователь с таким логином уже сущетсвует");
                    }
                    usercheck.Surname = s.Surname;
                    usercheck.Name = s.Name;
                    usercheck.Email = s.Email;
                    usercheck.Password = s.Password;
                    usercheck.Patronymic = s.Patronymic;
                    usercheck.Phone = s.Phone;
                    usercheck.Photo = s.Photo;
                    usercheck.PhotoMobile = s.PhotoMobile;
                    string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                    System.IO.File.WriteAllText(path, newJson);
                    return Ok(usercheck);
                }
                else
                {
                    usercheck.Surname = s.Surname;
                    usercheck.Name = s.Name;
                    usercheck.Email = s.Email;
                    usercheck.Password = s.Password;
                    usercheck.Patronymic = s.Patronymic;
                    usercheck.Phone = s.Phone;
                    usercheck.Photo = s.Photo;
                    usercheck.PhotoMobile = usercheck.PhotoMobile;
                    string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                    System.IO.File.WriteAllText(path, newJson);
                    return Ok(usercheck);
                }

            }
            else
            {
                return NotFound("такого пользователя нет");
            }
        }
        [HttpPut("AddAdress/{id}/{stroka}")]
        public ActionResult<User> AddAdress(int id, string stroka)
        {
            List<User> users = JsonClass.GetUser() ?? new List<User>();
            var usercheck = users.FirstOrDefault(x => x.Id == id);
            if (usercheck != null)
            {
                if (!usercheck.adresses.Contains(stroka))
                {
                    usercheck.adresses.Add(stroka);
                    string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                    System.IO.File.WriteAllText(path, newJson);
                    return Ok("вы успешно добавили новый адресс");
                }
                else
                {
                    return BadRequest("такой адрес уже есть");
                }
                

            }
            else
            {
                return NotFound("такого пользователя нет");
            }
        }
        [HttpPut("DelAdress/{id}/{stroka}")]
        public ActionResult<User> DelAdress(int id, string stroka)
        {
            List<User> users = JsonClass.GetUser() ?? new List<User>();
            var usercheck = users.FirstOrDefault(x => x.Id == id);
            if (usercheck != null)
            {
                if (usercheck.adresses.Contains(stroka))
                {
                    usercheck.adresses.Remove(stroka);
                    string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                    System.IO.File.WriteAllText(path, newJson);
                    return Ok("вы успешно удалили адресс");
                }
                else
                {
                    return BadRequest("такого адреса нет");
                }


            }
            else
            {
                return NotFound("такого пользователя нет");
            }
        }
        [HttpPut("DeleteUser")]
        public ActionResult<User> DeleteUser(User s)
        {
            List<User> users = JsonClass.GetUser() ?? new List<User>();
            var usercheck = users.FirstOrDefault(x => x.Id == s.Id);
            if (usercheck != null)
            {
                
                usercheck.status = "Удален";
                string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                System.IO.File.WriteAllText(path, newJson);
                return Ok(usercheck);
                

            }
            else
            {
                return NotFound("такого пользователя нет");
            }
        }
        [HttpPut("ReturnUser")]
        public ActionResult<User> ReturnUser(User s)
        {
            List<User> users = JsonClass.GetUser() ?? new List<User>();
            var usercheck = users.FirstOrDefault(x => x.Id == s.Id);
            if (usercheck != null)
            {
                
                usercheck.status = "Действителен";
                string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                System.IO.File.WriteAllText(path, newJson);
                return Ok("вы успешно отредактировали свои данные");
                

            }
            else
            {
                return NotFound("такого пользователя нет");
            }
        }
    }
}
