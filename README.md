# web_api

ASP.NET Core 8 的用户注册/登录示例后端，配套网站前端使用。

## 接口

| 方法 | 路径 | 说明 |
|---|---|---|
| POST | `/api/register` | 注册（表单：username, nickname, email, password） |
| POST | `/api/login` | 登录（表单：username, password） |
| GET | `/api/anime_characters` | AI 角色列表 |
| GET | `/api/run` | 健康检查 |

密码使用 **BCrypt 哈希**存储；数据库连接串从 `appsettings.json` 读取。

## 部署步骤

1. 修改 `appsettings.json` 中 `ConnectionStrings:Default` 为真实数据库凭据（**不要提交真实密码**）
2. 按需修改 `Cors:Origins` 白名单为前端实际域名
3. 建表 SQL：`users(username, nickname, email, password_hash, status, ...)`，`anime_characters(...)`
4. 生产环境建议：Nginx 反向代理 + HTTPS，Swagger 仅在 Development 环境开启

## 安全要求

- 数据库账号使用最小权限（不要用 root 跑业务）
- 仓库里不得出现真实密码、密钥
- 上线前阅读 `PRIVACY.md` 的合规清单
