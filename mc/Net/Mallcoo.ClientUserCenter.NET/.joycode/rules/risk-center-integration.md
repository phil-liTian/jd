# 用户中心风控中心能力开发规范

**项目：** Mallcoo.ClientUserCenter.NET / user.api
**更新日期：** 2026-07-07
**关键代码：** `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/RiskCenter/`
**设计文档：** `docs/superpowers/specs/2026-06-22-risk-center-integration-design.md`

---

## 1. 能力概述

风控中心（Risk Center）是 user.api 的**分级处置**型风控能力，根据用户风险等级返回 5 种处置动作（放行 / 简单验证码 / 复杂验证码 / 拦截 / 禁止自动登录），支持多步流程（Redis 上下文 + 验证码复核）和处置结果 MQ 回传。能力设计原则是**降级放行**：除同盾 BlackBox 缺失外，所有异常路径均放行，确保注册登录主流程可用。

风控中心与黑名单（老版 `UserRiskControl`）、铜盾风控（`TDIdentifyUtil`）三套机制并存，互不干扰。本文档仅描述风控中心能力。

---

## 2. 架构

```
Controller (UseRiskControl=true 标志位委托)
        │
        ▼
WeixinMemberService.LoginAsync / OpenOrBindCardAsync
        │
        ▼
RiskDispositionService.CheckRiskV2  (核心处置服务)
        ├─ RiskCenterCache (Redis 上下文，独立 Cache_RiskCenter)
        ├─ RiskCenterClient.QueryAsync (首次: 调风控中心 /api/risk/query)
        ├─ GraphicVcodeBusiness.CheckClientRiskCenter (复核: 验证码核验)
        ├─ RiskCenterMQPublisher.Publish (处置结果回传 MQ)
        └─ user.service (拉处置配置 / 解绑SNS)
```

### 2.1 初始化

- `App_Start/ServiceConfig.cs` → `RiskCenterClient.Init(new RpcHttpClient(url, timeout:2000))` 单例初始化
- `Program.cs:79` → `RiskDispositionService.AddHttpContextAccessor(...)` 注入 HttpContextAccessor + GraphicVcodeBusiness

### 2.2 调用链

1. Controller 设 `request.UseRiskControl = true` 委托原方法
2. Service 层根据 `UseRiskControl` 标志位调用 `RiskDispositionService.CheckRiskV2`
3. `CheckRiskV2` 查 Redis context：有 context 走复核/连续调用，无 context 走 `CheckRiskBase`
4. `CheckRiskBase` 拉处置配置 → 检查开关/时间范围 → 调风控中心 → 匹配策略 → 5 种处置
5. 登录/注册成功后调 `NotifyAllowed`（MQ 放行 + 删 Redis）

---

## 3. 处置动作与返回码

| 动作 | 常量 | 返回 Code | MQ category | 行为 |
|------|------|----------|-------------|------|
| 放行 | `ACTION_PASS=1` | 1 | ALLOWED | SaveContext(通过) |
| 简单验证码 | `ACTION_VERIFY_SIMPLE=2` | **353** | VERIFY | SaveContext(需验证,353)，返回 353 |
| 复杂验证码 | `ACTION_VERIFY_COMPLEX=3` | **354** | VERIFY | SaveContext(需验证,354)，返回 354 |
| 拦截 | `ACTION_BLOCK=4` | **-1** | BLOCKED | SaveContext(拦截)，携带 lossAmount |
| 禁止自动登录 | `ACTION_NO_AUTO_LOGIN=5` | **355** | BLOCKED | **解绑 SNS**(`UnBindUserSNSInfoAsync`)，返回 355 |

> `RiskCenterException` 的 Code 字段即上表返回码，由全局异常过滤器处理。

---

## 4. 场景映射（`MapBusinessEventToScene`）

| businessScene | scene | 说明 |
|---------------|-------|------|
| `LOGIN_SMS_CODE` | 1 | 短信验证码登录 |
| `LOGIN_ONE_CLICK` | 2 | 一键授权登录 |
| `REGISTER` | 3 | 注册 |
| `LOGIN_SILENT` | 4 | 静默自动登录 |

处置配置按 scene 从 user.service 拉取（`GetUserRiskCenterDisposeConfigAsync`），每个 scene 独立配置启用开关、时间范围、处置规则表（riskLevel → action）。

---

## 5. 核心类

### 5.1 RiskCenterClient

`RiskCenter/RiskCenterClient.cs`（43 行）

单例模式（`static Init + static GetInstance`），封装对风控中心的 HTTP 调用。

| 方法 | 说明 |
|------|------|
| `Init(RpcHttpClient client)` | 初始化单例 |
| `QueryAsync(RiskQueryRequest) → Task<RiskQueryResponse>` | POST `/api/risk/query`，异常返回 null（降级） |

### 5.2 RiskDispositionService

`RiskCenter/RiskDispositionService.cs`（490 行）

核心处置服务，实例化使用（非静态）。

| 方法 | 说明 |
|------|------|
| `CheckRiskV2(param, riskVerifyDto, verifyType)` | 入口：Redis 查 context → 有 context 走复核/连续调用 → 无 context 走 CheckRiskBase |
| `CheckRiskBase(param, businessId, riskLevel)` | 基础检查：拉配置→开关→时间范围→调风控中心→匹配策略→5 种处置 |
| `NotifyAllowed(mallId, mobile)` | 登录/注册成功后通知放行（MQ + 删 Redis） |
| `GetRiskContext(mallId, mobile)` | 从 Redis 获取上下文 |
| `SaveContext(...)` / `SaveContextObj(context)` | 保存上下文（含 verifyModeDic 合并、TTL 保留） |
| `RemoveContext(mallId, mobile)` | 删除 Redis 上下文 |
| `CheckSlideCode(mallId, riskVerifyDto)` | 验证码核验（委托 `GraphicVcodeBusiness.CheckClientRiskCenter`） |
| `GetDisposeConfig(mallId, scene)` | 从 user.service 拉处置配置 |
| `MatchAction(config, riskLevel)` | 按规则表匹配 riskLevel → action |
| `SendDisposition(...)` | MQ 发送处置结果 |
| `GenerateBusinessId()` | 生成 `"IDENTITY_" + GUID` |

### 5.3 RiskCenterCache

`RiskCenter/RiskCenterCache.cs`（61 行）

- Redis Key：`riskcenter:bizlock:user_{mallId}_{mobile}`
- TTL：10 分钟，已有 key 时保留剩余 TTL
- 存储：JSON string
- `verifyModeDic` 多场景合并（不覆盖其他 scene 的已有 verifyMode）
- 独立配置：`Cache_RiskCenter` / `Cache_RiskCenter_DB`（与 `Cache_ClientUser` 分离）

### 5.4 RiskCenterMQPublisher

`RiskCenter/RiskCenterMQPublisher.cs`（27 行）

静态类，处置结果回传。
- Exchange：`mbp.riskcenter.topic`（Topic 类型）
- RoutingKey：`mbp.riskcenter.RISK_DISPOSAL_RESULT`
- 异常 catch 吞掉（Console.WriteLine 日志），不阻塞业务

### 5.5 RiskCenterException

`RiskCenter/RiskCenterException.cs`（34 行）

属性：`Code`（int）、`Message`（string）、`RiskCheckDto`。Code 含义见第 3 节。

---

## 6. 接入方式：UseRiskControl 标志位委托

### 6.1 模式说明

风控版接口统一采用 `UseRiskControl` 标志位委托模式，与 Java passport 侧一致：

```csharp
// Controller: 仅设置标志位并委托原方法
[HttpPost]
public async Task<EnvelopeResult<WxMemberLoginData>> LoginV2_Encrypt_Risk(WxMemberLoginRequestV2 request)
{
    request.UseRiskControl = true;
    return await LoginV2_Encrypt(request);
}
```

- Controller 零入侵业务逻辑，仅设 `UseRiskControl=true`
- Service 层根据标志位触发 `CheckRiskV2` / `NotifyAllowed`
- Request 模型均带 `public bool UseRiskControl { get; set; } = false;`

### 6.2 Service 层接入模板

```csharp
// 1. 风控检查（登录/注册入口处）
if (request.UseRiskControl)
{
    var riskParam = new RiskCheckParam
    {
        MallId = request.MallID,
        UserId = userId?.ToString(),
        Phone = mobile,
        BusinessScene = "LOGIN_SILENT"  // 或 REGISTER / LOGIN_SMS_CODE / LOGIN_ONE_CLICK
    };
    var checkRiskV2Res = await riskDispositionService.CheckRiskV2(riskParam, request.RiskVerifyDto, 1);
    // checkRiskV2Res.Code != 1 时由全局异常过滤器处理
}

// 2. 登录/注册成功后通知放行
if (request.UseRiskControl && verifyType == 1)
{
    await riskDispositionService.NotifyAllowed(request.MallID, mobile);
}
```

---

## 7. 已接入接口清单

当前仅 **WeixinMemberController** 的 5 个接口接入风控中心。

### 7.1 WeixinMemberController（`/WeixinMember/{action}`）

| 接口 | 路由 | 委托方法 | Service 调用点 |
|------|------|---------|---------------|
| `LoginV2_Risk` | `WeixinMember/LoginV2_Risk` | `LoginV2` | `LoginAsync:335`(CheckRiskV2) / `:407`(NotifyAllowed) |
| `LoginV2_Encrypt_Risk` | `WeixinMember/LoginV2_Encrypt_Risk` | `LoginV2_Encrypt` | 同上 |
| `LoginV2_Encrypt_Slide_Risk` | `WeixinMember/LoginV2_Encrypt_Slide_Risk` | `LoginV2_Encrypt_Slide` | 同上 |
| `OpenOrBindCardV2_Risk` | `WeixinMember/OpenOrBindCardV2_Risk` | `OpenOrBindCardV2` | `OpenOrBindCardAsync:569`(CheckRiskV2) / `:623`(NotifyAllowed) |
| `OpenOrBindCardV2_Encrypt_Risk` | `WeixinMember/OpenOrBindCardV2_Encrypt_Risk` | `OpenOrBindCardV2_Encrypt` | 同上 |

> Controller 中 `UseRiskControl=true` 的设置点：`WeixinMemberController.cs:66,104,143,172,191`。

---

## 8. 新接口接入流程

1. **Request 模型**：在请求模型中添加 `public bool UseRiskControl { get; set; } = false;` 和 `RiskVerifyDto RiskVerifyDto { get; set; }` 字段。
2. **Controller**：新增 `_Risk` 后缀方法，设 `request.UseRiskControl = true` 后委托原方法。
3. **Service 层**：在登录/注册入口处加 `if (request.UseRiskControl)` 分支调 `CheckRiskV2`；在成功后调 `NotifyAllowed`。
4. **场景选择**：根据业务选 `BusinessScene`（LOGIN_SILENT / LOGIN_SMS_CODE / LOGIN_ONE_CLICK / REGISTER）。
5. **前端配合**：前端需在同盾 SDK 初始化后，将 BlackBox 放入请求 Header `TD-Requested-BlackBox`，并支持 353/354 验证码复核回调。
6. **测试验证**：构造命中各 riskLevel 的场景验证 5 种处置；构造 BlackBox 缺失场景验证拦截；构造风控中心异常验证降级放行。

---

## 9. 注意事项

1. **降级放行**：风控中心失败时默认放行（`CheckRiskBase` 整体 catch → SaveContext(通过) + 放行）。新增接入不得移除降级逻辑。
2. **同盾 BlackBox 必填**：Header `TD-Requested-BlackBox` 缺失时返回 `Code=-1 "行为异常，请刷新后重试"`，这是唯一不降级的路径。前端必须接入同盾 SDK。
3. **Redis 上下文**：10 分钟 TTL，支持多步流程（首次查风控 → 返回验证码 → 复核验证码）。`verifyModeDic` 按 businessScene 隔离，同一用户多场景互不干扰。
4. **NO_AUTO_LOGIN 会解绑 SNS**：处置动作 5 会调 `UnBindUserSNSInfoAsync` 解除微信绑定，业务层需感知此副作用。
5. **与黑名单区分**：黑名单（`UserRiskControl`）是二值拦截，单次 HTTP 无状态；风控中心是分级处置，有状态多步流程。两者相互独立，详见 `blacklist-integration.md`。
6. **接入范围小**：当前仅 WeixinMember 5 个接口接入，UserController 等未接入。新增接入按第 8 节流程。
7. **MQ 异步回传**：处置结果通过 RabbitMQ 回传风控中心，异常被吞掉不影响业务，但可能影响风控中心数据统计。
8. **独立 Redis 配置**：风控中心使用独立 `Cache_RiskCenter` 配置，与业务 Redis `Cache_ClientUser` 分离，避免相互影响。
