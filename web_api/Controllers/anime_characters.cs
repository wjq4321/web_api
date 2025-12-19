using Microsoft.AspNetCore.Mvc;

namespace web_api.Controllers
{
    [ApiController]
    [Route("api/anime_characters")]
    public class Anime_Characters : ControllerBase
    {
        [HttpGet]
        public IActionResult Getanime_characters()
        {
            //返回ai角色信息
            Anime_Characters_sql anime_characters_sql = new Anime_Characters_sql();
            string jsonResult = anime_characters_sql.getanime_characters();
            return Content(jsonResult, "application/json");
        }
        [HttpPost]
        public IActionResult Getanime_characters([FromForm] LoginUser user)
        {
            return Ok(new { Message = "你的方式错误了" });
        }
    }
}