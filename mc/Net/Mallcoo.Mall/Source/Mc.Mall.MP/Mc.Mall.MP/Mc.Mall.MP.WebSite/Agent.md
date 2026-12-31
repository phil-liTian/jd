# Agent.md

本文件供 Claude Code 等 AI 代理使用，梳理 Mc.Mall.MP 项目结构、开发规范及需求文档索引。

---

## 项目概述

**Mc.Mall.MP** — Mallcoo 商场管理平台（MP = Management Platform）。
ASP.NET MVC 5 + .NET Framework 4.6.1，服务端渲染页面与 Web API 混合架构，主要供商场运营人员使用。

---

## 项目结构

```
Mc.Mall.MP/                              # 解决方案根目录
├── Mc.Mall.MP.WebSite/                  # 主 MVC Web 应用（入口）
│   ├── Controllers/                     # MVC 控制器（约55个，按业务域命名）
│   ├── Views/                           # Razor 视图（与 Controllers 同名文件夹）
│   ├── Areas/
│   │   ├── API/Controllers/             # 对外 Web API 控制器（小程序/移动端）
│   │   └── PQR/                         # 扫码（PQR）功能区域
│   ├── Filter/                          # 全局 MVC 过滤器
│   ├── Models/                          # Controller 层专用请求/响应模型
│   ├── Util/                            # 工具类（Excel、压缩、HTTP、权限等）
│   ├── App_Start/                       # 启动配置（路由、服务客户端、Web API）
│   ├── html/ htmlV2/                    # 静态/模板 HTML 文件
│   ├── Json/ JsonV2/                    # 页面搭建用 JSON 配置模板
│   ├── assets/                          # 前端静态资源
│   ├── Web.config                       # 主配置（连接字符串、appSettings）
│   ├── Web.Debug.config                 # 本地/测试环境覆盖
│   ├── Web.prd.config                   # 生产环境覆盖
│   ├── WebConfig.cs                     # 所有配置项的统一读取类
│   └── Global.asax.cs                   # 应用启动入口
├── Mc.Mall.MP.Business/                 # 业务逻辑层
│   ├── Shop/                            # 商铺业务
│   ├── Mall/                            # 商场业务
│   ├── Activity/ ActivityCycle/         # 活动 & 多场次活动
│   ├── Coupon/                          # 优惠券
│   ├── Operation/                       # 运营
│   ├── PageBuild/ PageBuildV2/          # 页面搭建（V1/V2）
│   ├── Core/                            # 核心公共业务
│   └── ...                              # 其他域（Ics, Maintenance, PQR 等）
├── Mc.Mall.MP.Repository/               # 数据访问层（MongoDB）
│   ├── Base/                            # 基础 Mongo 仓储
│   ├── Activity/ Promotion/ Shop/ ...   # 各域 Repo
│   └── *.cs                             # 直接挂根目录的 Repo 文件
Mc.Mall.Shared/
└── Mc.Mall.ViewModel/                   # 跨项目共享 DTO / ViewModel
```

---

## 共享仓库（跨项目依赖）

以下仓库提供公共实体、数据访问、服务客户端等基础设施，**修改 Entity、Repo、Client 接口时必须先在对应仓库中操作，再更新 NuGet 包引用**：

| 本地路径 | 用途 |
|----------|------|
| `D:\work\Mallcoo.SharedModel` | 共享实体类（Entity）定义，如 `Mc.Mall.SPEntity`（`Shop`、`ShopConfig` 等）、`Mc.Mall.Enum` 等 |
| `D:\work\Mallcoo.SharedDataAccess` | 共享数据访问基础设施（Base Repository、MongoDB 基类等） |
| `D:\work\Mallcoo.SharedLibrary` | 共享工具库（公共帮助类、扩展方法等） |
| `D:\work\Mallcoo.SharedServiceClient` | 共享服务客户端（RPC Client 基类、接口定义等） |

> **关键路径**：`ShopConfig` 实体源码位于 `D:\work\Mallcoo.SharedModel\source\Mc.Entity\Mc.Mall.SPEntity\ShopConfig.cs`，`Shop` 实体位于同目录 `Shop.cs`。修改实体字段后需重新打包并在 `Mc.Mall.MP` 中更新包版本。

---

## 分层调用规则

```
Controller  →  Business  →  Repository
```

- Controller **不得**直接调用 Repository。
- 所有 MVC Controller 继承 `BaseController`，自动附加 `[CheckLogin]`、`[Basic]`、`[TracingLog]` 三个过滤器。
- `BaseController` 提供：
  - `Identity`：当前登录用户上下文（`IdentityContext`）
  - `JsonSuccess(msg, obj)` / `JsonError(msg, code, obj)`：统一 JSON 响应

---

## 数据存储

| 存储 | 用途 | 配置键 |
|------|------|--------|
| MongoDB | 主持久化，`Mc.Mall.MP.Repository` 统一访问 | `MongoDB_Mall`、`MongoDB_UserCenter`、`MongoDB_SP_Mall` 等 |
| Redis | 缓存（StackExchange.Redis） | `Cache_Home`、`Cache_Mall`、`Cache_Theme`、`Promotion_Host` |

---

## 外部服务客户端

均在 `App_Start/ServiceConfig.cs` 中通过 `Raven.Rpc.HttpProtocol.RpcHttpClient` 初始化：

| 客户端 | 用途 |
|--------|------|
| `OPServiceClient` | 微信 / OP 运营服务 |
| `Mc.ClientUser.Service.Client.APIClient` | 用户中心 |
| `Mc.CardVoucher.Service.Client.APIClient` / `Mc.Coupon.API.Client` | 优惠券 / 电子凭证 |
| `Mc.Mall.Client.APIClient` | 商场服务 |
| `Mc.MessageCenter.Client` / `Mc.MessageCenter2.Client` | 消息中心（v1/v2） |
| `Mc.AppStore.Client.APIClient` | 服务市场 |
| `Mc.Lottery.Service.Client.APIClient` / `Mallcoo.Fun.Service.Client.APIClient` | 抽奖（v1/v2） |
| `Mc.Tuan.Service.Client.APIClient` | 团购 |
| 其他 | VIP 付费会员、集团券、云闪付等 |

新增外部服务客户端，必须在 `ServiceConfig.Init()` 中完成初始化并注册 Tracing。

---

## 过滤器（Filter/）

| 过滤器 | 作用 |
|--------|------|
| `CheckLoginAttribute` | 登录验证，未登录跳转 |
| `BasicAttribute` | 填充商场上下文到 `Identity` |
| `CheckPermissionAttribute` | 角色 / 功能权限校验 |
| `CheckServiceMarketPermissionAttribute` | 服务市场权限校验 |
| `TracingLogAttribute` | 分布式追踪（Kafka） |

---

## XSS 防护

`BaseController.OnActionExecuting` 使用 `Ganss.XSS.HtmlSanitizer` 对所有表单入参做净化。
以下字段含合法 HTML，已加入白名单 `pageIgnoreKeys`，新增类似字段须同步加入：
`pageData`、`strPageItemList`、`resListData`、`rowResListData`、`bottomResListData`、`htmlListData`、`remark`

---

## 配置管理

- 所有配置读取统一通过 `WebConfig.cs`，**禁止**在业务代码中直接调用 `ConfigurationManager`。
- `EnvironmentType`：`0` = 本地/测试，`1` = 预生产，`2` = 生产。
- 图片地址 = `DynamicImagePath` + `DynamicImgFolder` + 文件名。

---

## 日志 & 追踪

- 分布式链路追踪：`Raven.Rpc.Tracing`，不得绕过。
- 业务操作日志：`Mallcoo.BzLog.RMQ.RabbitMQClient`（在 `Global.asax.cs` 初始化）。

---

## 开发完成后的标准流程

每次完成一个需求，**必须按以下顺序**执行：

### 1. 编译

在 Visual Studio 中执行 **生成 → 重新生成解决方案**，或在解决方案目录下运行：

```powershell
msbuild Mc.Mall.MP.WebSite.sln /p:Configuration=Debug /t:Rebuild
```

确保 0 错误后继续。

### 2. 测试

- 在本地 IIS Express 启动项目，验证改动的功能页面/接口。
- 检查浏览器控制台无 JS 错误，Network 面板接口返回 `Code: 200`。
- 如涉及权限过滤器，切换不同角色账号验证权限边界。

### 3. 沉淀需求文档

在 `DOCS/` 目录下按以下规则创建 Markdown 文件，并将链接追加到本文件末尾的 [需求文档索引](#需求文档索引) 中：

```
DOCS/<模块名>/<需求简述>_YYYYMMDD.md
```

文档模板：

```markdown
# <需求标题>

## 需求描述
简述本次需求背景和目标。

## 涉及文件
- `Controllers/XxxController.cs`
- `Business/Xxx/XxxBusiness.cs`
- `Repository/XxxRepo.cs`
- `Views/Xxx/*.cshtml`

## 核心改动
描述关键逻辑变更点。

## 测试验证
描述验证步骤和结果。

## 上线日期
YYYY-MM-DD
```

---

## 打 TAG 规则

需求上线后，在 Git 中打 TAG，格式：

```
release_<当前日期>_demo_<当前时间>
```

示例：

```
release_20260617_demo_1430
```

执行命令：

```powershell
# 将日期和时间替换为实际值
git tag release_20260617_demo_1430
git push origin release_20260617_demo_1430
```

---

## 需求文档索引

> 每次完成需求后，将文档链接追加到此处。

<!-- 格式：- [需求标题](DOCS/模块/文件名.md) — YYYY-MM-DD -->

- [商户详情页楼层及铺位号（高阶地图）](DOCS/Shop/商户详情楼层铺位号_20260711.md) — 2026-07-11
- [隐藏 ASP.NET 错误页版本信息并跳转 Error 页](DOCS/隐藏错误页版本信息_20260716.md) — 2026-07-16
- [新增商户防重复保存](DOCS/Shop/新增商户防重复保存_20260717.md) — 2026-07-17
- [商户 AI 标签批量更新项目配额](DOCS/Shop/商户AI标签批量更新项目配额_20261010.md) — 2026-10-10
