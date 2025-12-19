using Microsoft.AspNetCore.Mvc;

namespace web_api.Controllers
{
    [ApiController]
    [Route("api/login")]
    public class LoginController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetLogin()
        {
            return Ok(new { Message = "你的登录方式错误了" });
        }
        [HttpPost]
        public IActionResult GetLogin([FromForm] LoginUser user)
        {
            //读取post数据
            string username = user.Username;
            string password = user.Password;
            //调用方法
            Users_Mysql mysql = new Users_Mysql();
            string login_message = mysql.Login(username, password);
            //返回消息
            return Ok($"Username: {login_message}");
        }
    }
    //登陆输入模型
    public class LoginUser
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}