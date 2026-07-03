# EasyOrder 易点餐

扫码点餐与餐厅管理系统。前端使用 uni-app、Vue 3 和 TypeScript，可构建 H5 与微信小程序；后端使用 ASP.NET Core、EF Core 和 MySQL。

## 当前能力

- 扫码选桌、菜单、购物车、堂食/外送下单
- 同桌加菜合单，创建请求与结算请求幂等
- `Submitted → Preparing → Served → Paid → Completed` 受控订单状态流
- 优惠券、地址、发票、评价、消息和客服会话
- 独立的菜单、订单、桌码、用户、优惠券、评价和销售管理页
- JWT 认证、角色授权、上传图片校验、登录限流和受限 CORS
- EF Core migrations、后端集成测试、前端类型检查和 CI

## 环境

- .NET 9 SDK/Runtime，或允许主版本前滚的更新版 SDK/Runtime
- Node.js 20.19.5 及以上
- MySQL 9.x

## 本地配置

敏感配置不在仓库中保存。进入 `EasyOrderBackend` 后使用 User Secrets：

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=EasyOrderDB;User=easyorder;Password=替换为强密码;SslMode=Preferred"
dotnet user-secrets set "Jwt:SecretKey" "替换为至少32字节的随机字符串"
dotnet user-secrets set "Seed:AdminPassword" "替换为至少12位的初始管理员密码"
dotnet user-secrets set "WeChat:AppId" "微信小程序AppId"
dotnet user-secrets set "WeChat:AppSecret" "微信小程序AppSecret"
```

首次启动会应用 `InitialCreate` migration，并在配置了 `Seed:AdminPassword` 时创建管理员 `admin`。密码只用于首次创建，不会在后续启动时覆盖。

旧版本使用 `EnsureCreated` 创建的数据库没有 migration 历史。升级时请先备份，再迁移到一个新数据库；不要直接对旧库运行 `InitialCreate`。

## 启动

后端：

```powershell
cd EasyOrderBackend
dotnet restore
dotnet run --launch-profile http
```

- API：`http://localhost:5000/api`
- Swagger（开发环境）：`http://localhost:5000/swagger`

前端：

```powershell
cd EasyOrderFrontend
npm ci
npm run dev:h5
```

- H5：`http://localhost:8081`，通过 Vite 将 `/api` 代理到后端
- 微信小程序：`npm run dev:mp-weixin`，导入 `dist/dev/mp-weixin`
- 真机调试需要在 `.env.local` 中设置 `VITE_MP_API_BASE_URL` 为开发机局域网地址

可复制 [EasyOrderFrontend/.env.example](EasyOrderFrontend/.env.example) 作为环境配置起点。

## 验证

```powershell
dotnet test EasyOrderBackend.Tests/EasyOrderBackend.Tests.csproj
cd EasyOrderFrontend
npm run check
```

`npm run check` 会依次执行 TypeScript 检查、H5 构建和微信小程序构建。GitHub Actions 会执行同样的后端与前端检查。

## 生产注意事项

- 开发环境提供模拟结算；Production 环境会拒绝模拟支付。接入微信/支付宝服务端支付、签名验证和异步回调前，不应开放真实收款。
- 微信登录通过官方 `jscode2session` 获取 OpenId，生产环境必须配置真实 AppId/AppSecret。
- CORS 来源通过 `Cors:AllowedOrigins` 配置；不要使用通配来源。
- 上传接口仅允许管理员上传经文件头验证的 JPG、PNG、WebP，最大 5 MB。
- 运行期上传目录、User Secrets、微信私有项目配置和 `.env` 文件都不会进入版本控制。

## 目录

```text
EasyOrderApp/
├── EasyOrderBackend/        ASP.NET Core API、EF migrations
├── EasyOrderBackend.Tests/  xUnit 集成与工作流测试
├── EasyOrderFrontend/       uni-app H5/微信小程序
└── .github/workflows/       CI
```
