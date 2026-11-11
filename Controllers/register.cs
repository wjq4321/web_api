using Microsoft.AspNetCore.Mvc;

namespace web_api.Controllers
{
    [ApiController]
    [Route("api/register")]
    public class Register : ControllerBase
    {
        [HttpPost]
        public IActionResult GetLogin([FromForm] RegisterUser user)
        {
            var mysql = new Users_Mysql();
            string result = mysql.Register(user.Username, user.Nickname, user.Email, user.Password);

            if (result == user.Username)
                return Ok(new { Message = "注册成功", Username = result });

            return BadRequest(new { Message = result });
        }
    }

    public class RegisterUser
    {
        public string Username { get; set; } = "";
        public string Nickname { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
