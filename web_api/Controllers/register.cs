using Microsoft.AspNetCore.Mvc;

namespace web_api.Controllers
{
    [ApiController]
    [Route("api/register")]
    public class Register : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult GetLogin([FromForm] RegisterUser user)
        {
            //读取post数据
            string username = user.Username;
            string nickname = user.Nickname;
            string password = user.Password;
            string email = user.Email;
            //调用方法
            Users_Mysql mysql = new Users_Mysql();
            string register_message = mysql.Register(username,nickname,email, password);
            //返回消息
            if (register_message == username)
            {
                return Ok($"注册成功，你的用户名是: {register_message}");
            }
            else {
                return Ok($"注册失败: {register_message}");
            }
            
        }
    }
    //登陆输入模型
    public class RegisterUser
    {
        public string Username { get; set; }
        public string Nickname { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
