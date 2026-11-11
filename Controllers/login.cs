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
            return Ok(new { Message = "请使用 POST 表单提交登录" });
        }

        [HttpPost]
        public IActionResult GetLogin([FromForm] LoginUser user)
        {
            if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrEmpty(user.Password))
                return BadRequest(new { Message = "用户名和密码不能为空" });

            var mysql = new Users_Mysql();
            bool ok = mysql.VerifyLogin(user.Username, user.Password);

            // 统一提示语，避免暴露“该用户名是否存在”
            return ok
                ? Ok(new { Message = "登录成功" })
                : Unauthorized(new { Message = "用户名或密码错误" });
        }
    }

    public class LoginUser
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
