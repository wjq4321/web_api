using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Data;
namespace web_api.Controllers {
    public class Users_Mysql 
    { 
    //无用的构造函数
    public Users_Mysql() { }
        //连接用户数据库的字符串
        private string sql = "Server=localhost;Port=3306;Database=website_service_db;Uid=root;Pwd=root;Charset=utf8mb4;";
        //注册账号的方法
        public string Register(string Username,string Nickname,string Email,string Password) 
        {
            //打开数据库
            using (var conn = new MySqlConnection(sql)) {
                conn.Open();//打开连接
                //查询用户名
                string sql = @"SELECT COUNT(1) FROM users 
               WHERE username = @Username;";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    // 添加参数防止SQL注入
                    cmd.Parameters.AddWithValue("@Username", Username);

                    // ExecuteScalar 返回第一行第一列的值
                    long count = Convert.ToInt64(cmd.ExecuteScalar());
                    if (count == 0)
                    {
                        //执行注册指令
                        string sql2 = "INSERT INTO users(username, nickname, email, password_hash)VALUES(@username, @nickname,@email, @password_hash)";
                        //建立连接
                        using (var cmd2 = new MySqlCommand(sql2, conn))
                        {
                            cmd2.Parameters.AddWithValue("@Username", Username);
                            cmd2.Parameters.AddWithValue("@nickname", Nickname);
                            cmd2.Parameters.AddWithValue("@email", Email);
                            cmd2.Parameters.AddWithValue("@password_hash", Password);
                            //执行指令
                            cmd2.ExecuteNonQuery();
                            return Username;
                        }
                    }
                    else {
                        return "用户名存在或出现未知错误";
                    }
                }
            }
            //返回信息
            return "没做完";
        }
        public string Login(string Username, string Password)
        {
            //打开数据库
            using (var conn = new MySqlConnection(sql))
            {
                conn.Open();//打开连接
                            // 3. 参数化查询 SQL（防止 SQL 注入！绝对不要拼接字符串）
                            // 假设用户表名：users，字段：username(用户名)、password(加密后的密码)、status(账号是否启用 1=启用)
                string sql = @"SELECT password_hash FROM users 
                          WHERE username = @Username AND status = 1 
                          LIMIT 1;";

            }
            //返回信息
            return "没做完";
        }
    }
    public class Anime_Characters_sql {
        //连接用户数据库的字符串
        private string sql = "Server=localhost;Port=3306;Database=website_service_db;Uid=root;Pwd=root;Charset=utf8mb4;";
        //无用的构造函数
        public Anime_Characters_sql() {}
        public string getanime_characters()
        {
            //存储数据
            DataTable resultTable = new DataTable();
            //打开数据库
            using (var conn = new MySqlConnection(sql))
            {
                conn.Open();//打开连接
                //定义查询语句用于查询anime_characters表的所有数据
                string query = "SELECT * FROM anime_characters;";
                //执行查询（MySqlDataAdapter自动处理DataReader的释放）
                using (var adapter = new MySqlDataAdapter(query, conn))
                {
                    //填充数据到DataTable
                    adapter.Fill(resultTable);
                }
                //将DataTable转换为JSON字符串返回（方便前端/其他系统解析）
                if (resultTable.Rows.Count > 0)
                {
                    return JsonConvert.SerializeObject(resultTable, Formatting.Indented);
                }
                else
                {
                    return JsonConvert.SerializeObject(new { message = "查询成功，无数据返回" });
                }

            }
        }
    }
}