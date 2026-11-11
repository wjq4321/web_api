using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using System.Data;

namespace web_api.Controllers
{
    /// <summary>
    /// 数据库连接统一从 appsettings.json 的 ConnectionStrings:Default 读取。
    /// 禁止在源码中硬编码数据库密码。
    /// </summary>
    public static class Db
    {
        private static readonly Lazy<string> _connectionString = new(() =>
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var cs = config.GetConnectionString("Default");
            if (string.IsNullOrWhiteSpace(cs))
                throw new InvalidOperationException(
                    "缺少数据库连接字符串：请在 appsettings.json 配置 ConnectionStrings:Default（不要把真实密码提交到仓库）");
            return cs;
        });

        public static string ConnectionString => _connectionString.Value;
    }

    /// <summary>用户表数据访问。</summary>
    public class Users_Mysql
    {
        /// <summary>注册新用户。密码使用 BCrypt 哈希后入库，绝不存明文。</summary>
        public string Register(string Username, string Nickname, string Email, string Password)
        {
            if (string.IsNullOrWhiteSpace(Username) || Username.Length > 32)
                return "用户名不能为空且最长 32 个字符";
            if (string.IsNullOrEmpty(Password) || Password.Length < 8)
                return "密码不能少于 8 位";
            if (string.IsNullOrWhiteSpace(Email) || !Email.Contains('@'))
                return "邮箱格式不正确";

            using (var conn = new MySqlConnection(Db.ConnectionString))
            {
                conn.Open();

                using (var cmd = new MySqlCommand(
                    "SELECT COUNT(1) FROM users WHERE username = @Username;", conn))
                {
                    cmd.Parameters.AddWithValue("@Username", Username);
                    long count = Convert.ToInt64(cmd.ExecuteScalar());
                    if (count > 0)
                        return "用户名已存在";
                }

                using (var cmd2 = new MySqlCommand(
                    "INSERT INTO users(username, nickname, email, password_hash) " +
                    "VALUES(@username, @nickname, @email, @password_hash)", conn))
                {
                    cmd2.Parameters.AddWithValue("@username", Username);
                    cmd2.Parameters.AddWithValue("@nickname", (object?)Nickname ?? DBNull.Value);
                    cmd2.Parameters.AddWithValue("@email", Email);
                    // 安全修复：原来直接把明文密码写进 password_hash 字段，现在改为 BCrypt 哈希
                    cmd2.Parameters.AddWithValue("@password_hash",
                        BCrypt.Net.BCrypt.HashPassword(Password));
                    cmd2.ExecuteNonQuery();
                    return Username;
                }
            }
        }

        /// <summary>校验用户名密码。历史遗留的明文记录无法通过校验，需要用户重置密码。</summary>
        public bool VerifyLogin(string Username, string Password)
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
                return false;

            using (var conn = new MySqlConnection(Db.ConnectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(
                    "SELECT password_hash FROM users WHERE username = @Username AND status = 1 LIMIT 1;", conn))
                {
                    cmd.Parameters.AddWithValue("@Username", Username);
                    var hash = cmd.ExecuteScalar() as string;
                    if (string.IsNullOrEmpty(hash))
                        return false;

                    try
                    {
                        return BCrypt.Net.BCrypt.Verify(Password, hash);
                    }
                    catch (SaltParseException)
                    {
                        // 字段里不是合法的 BCrypt 哈希（历史明文数据），一律拒绝
                        return false;
                    }
                }
            }
        }
    }

    /// <summary>AI 角色表数据访问。</summary>
    public class Anime_Characters_sql
    {
        public string getanime_characters()
        {
            DataTable resultTable = new DataTable();
            using (var conn = new MySqlConnection(Db.ConnectionString))
            {
                conn.Open();
                using (var adapter = new MySqlDataAdapter("SELECT * FROM anime_characters;", conn))
                {
                    adapter.Fill(resultTable);
                }

                return resultTable.Rows.Count > 0
                    ? JsonConvert.SerializeObject(resultTable, Formatting.Indented)
                    : JsonConvert.SerializeObject(new { message = "查询成功，无数据返回" });
            }
        }
    }
}
