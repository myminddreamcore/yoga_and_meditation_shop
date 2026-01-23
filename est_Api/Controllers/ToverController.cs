using est_Api.models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace est_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToverController : ControllerBase
    {
        static string path = Environment.CurrentDirectory + "/Data/Tovar.json";
        // GET api/<UserController>/5
        [HttpGet("Tovar/{id}")]
        public ActionResult<Tovar> GetTovar(int id)
        {
            var user = JsonClass.GetTovar().FirstOrDefault(x => x.Id == id);
            return user == null ? NotFound("Товар не найден") : Ok(user);

        }
        [HttpGet("GetAllTovars")]
        public ActionResult<Tovar> GetAllTovars()
        {
            var user = JsonClass.GetTovar().ToList();
            return user.Count() == 0 ? NotFound("Файл пустой") : Ok(user);

        }
        [HttpGet("GetAllActualTovars")]
        public ActionResult<Tovar> GetAllActualTovars()
        {
            var user = JsonClass.GetTovar().Where(x=>x.Col>0).ToList();
            return user.Count() == 0 ? NotFound("Файл пустой") : Ok(user);

        }


        [HttpPost("PutTovar")]
        public ActionResult<Tovar> PutTovar(Tovar t)
        {
            try
            {
                List<Tovar> users = JsonClass.GetTovar() ?? new List<Tovar>();
                var usercheck = JsonClass.GetTovar().FirstOrDefault(x => x.Name.ToLower() == t.Name.ToLower());
                if (usercheck == null)
                {
                    int maxId = users.Count > 0 ? users.Max(x => x.Id) : 0;
                    t.Id = maxId + 1;
                    users.Add(t);
                    string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                    System.IO.File.WriteAllText(path, newJson);
                    return StatusCode(201, "вы успешно добавили товар");

                }
                else
                {
                    return BadRequest("такой товар уже существует");
                }
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // PUT api/<UserController>/5
        [HttpPut("EditTovar")]
        public ActionResult<Tovar> EditTovar(Tovar s)
        {
            List<Tovar> users = JsonClass.GetTovar() ?? new List<Tovar>();
            var usercheck = users.FirstOrDefault(x => x.Id == s.Id);
            if (usercheck != null)
            {
                bool l = users.Any(u => u.Id != s.Id && u.Name == s.Name );
                if (l)
                {
                    return BadRequest("товар с таким названием уже сущетсвует");
                }
                else
                {

                    usercheck.Description = s.Description;
                    usercheck.Rating = s.Rating;
                    usercheck.Col = s.Col;
                    usercheck.Price = s.Price;
                    usercheck.Name = s.Name;
                    usercheck.Photo = s.Photo;
                    usercheck.PhotoMobile = s.PhotoMobile;
                    usercheck.Razdel = s.Razdel;

                    string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                    System.IO.File.WriteAllText(path, newJson);
                    return Ok("вы успешно отредактировали товар");
                }

            }
            else
            {
                return NotFound("такого товара нет");
            }
        }

    }
}
