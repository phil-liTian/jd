# 用户中心黑名单能力开发规范

**项目：** Mallcoo.ClientUserCenter.NET / user.api
**更新日期：** 2026-07-07
**关键代码：** `source/Mc.ClientUser.WebAPP/Mallcoo.ClientUser.WebApi/UserRiskControl/`

---

## 1. 能力概述

用户中心黑名单能力为 user.api 提供注册/登录环节的用户风险拦截，通过调用统一的风控网关接口 `/user/intercept`，根据返回的拦截码决定放行、引导或拦截。能力设计原则是**降级放行**：任何未知异常均不阻断业务，确保注册登录主流程可用。

黑名单能力与风控中心（Risk Center，`UseRiskControl` 标志位体系）、铜盾风控（`TDIdentifyUtil`）三套机制并存，互不干扰。本文档仅描述黑名单能力。

---

## 2. 架构

```
Controller / Service
        │
        ▼
UserRiskControlUtil (静态包装层，异常降级)
        │
        ▼
UserRiskControlClient (单例，RpcHttpClient)
        │
        ▼
POST /user/intercept  (风控网关)
```

### 2.1 初始化

- 启动时在 `App_Start/ServiceConfig.cs:121` 调用 `UserRiskControlClient.Init(rpcClient)` 完成单例初始化。
- `RpcHttpClient` 实例由 DI 注入，使用 MsgPack 协议。

### 2.2 调用链

1. 业务代码调用 `UserRiskControlUtil.InterceptXxx(mallId, mobile, snsType, ...)`
2. Util 包装层调用 `UserRiskControlClient.GetInstance.InterceptXxx(...)`
3. Client 构造 `UserInterceptRequest`（含 `InterceptPoint`：1=注册，2=登录）POST 到 `/user/intercept`
4. Util 包装层 `DisposeInterceptResponse` 解析响应，命中拦截码则抛 `UserRiskControlException`
5. 未知异常被 catch 后降级放行（记日志，不抛出）

---

## 3. 拦截码定义

| InterceptCode | 含义 | 处理方式 |
|---------------|------|---------|
| 0 | 不拦截 | 放行 |
| 10 | 用户冻结 | 维持原冻结拦截（登录拦截） |
| 20 | 黑名单禁止 | 抛 `UserRiskControlException`，引导用户前往客服台 |
| 30 | 号段禁止 | 同 20 |
| 31 | 号段需小程序组件登录 | 抛异常，小程序环境引导「快捷登录」，H5 环境引导「从小程序登录」 |

网关响应结构：`Response.Data.BizCode`（业务码，1=有效）→ `Data.Data.InterceptCode`（拦截码）。网关 `Code != 1` 或 `BizCode != 1` 均放行。

---

## 4. 核心类

### 4.1 UserRiskControlClient

`UserRiskControl/UserRiskControlClient.cs`

单例模式，封装对风控网关的 HTTP 调用。

| 方法 | InterceptPoint | 说明 |
|------|----------------|------|
| `InterceptRegister(mallId, mobile, useComponent, snsType)` | 1 | 注册拦截 |
| `InterceptLogin(mallId, mobile, useComponent, snsType, cardNo)` | 2 | 登录拦截 |

### 4.2 UserRiskControlUtil

`UserRiskControl/UserRiskControlUtil.cs`

静态包装层，负责异常降级和拦截码处理。

| 方法 | 机制 | 行为 |
|------|------|------|
| `InterceptRegister(mallId, mobile, snsType, useComponent)` | HTTP | 命中拦截码抛 `UserRiskControlException`，未知异常降级放行 |
| `InterceptLogin(mallId, mobile, snsType, useComponent, openId)` | HTTP | 同上，命中时携带 openId 加密签名 |
| `InterceptByOpenId(mallId, openId)` | **Redis 缓存**（`BlackUserCache`） | 异步，命中抛异常，不走 HTTP |
| `DisposeInterceptResponse(res, openId)` | — | 私有方法，解析拦截码并抛异常 |

> `InterceptByOpenId` 是基于 Redis 缓存的轻量二次校验，避免每次登录都调网关。目前仅 `AlipayService.LoginAsync` 使用。

### 4.3 UserRiskControlAttribute

`Filters/UserRiskControlAttribute.cs`

`ActionFilterAttribute`，声明式接入方式。

```csharp
[UserRiskControl(1)]  // 1=注册拦截，2=登录拦截
[HttpPost]
public async Task<...> XxxAction(...) { }
```

- `OnActionExecuting` 从 query/form/body 反射提取 `mallid`、`mobile`、`snstype`
- 根据 `InterceptPoint` 调用 `UserRiskControlUtil.InterceptRegister`
- 参数缺失或解析失败时放行

> 注意：当前实现中 `InterceptPoint == 2` 分支也调用了 `InterceptRegister`（`UserRiskControlAttribute.cs:108`），属已知缺陷，新增接入不应依赖此特性做登录拦截，建议改用代码直调。

---

## 5. 接入方式

### 方式 A：ActionFilter 特性声明

适用于参数体中直接含 `mallid`/`mobile`/`snstype` 的接口。

```csharp
[UserRiskControl(1)]  // 注册拦截
[HttpPost]
public async Task<ApiCModel.UserLoginCModelResponse> Register(ApiCModel.UserPostRequest request) { }
```

### 方式 B：代码直调（推荐）

适用于需要在业务流程特定节点拦截的场景。

```csharp
// 注册拦截
UserRiskControlUtil.InterceptRegister(request.MallID, request.Mobile, (int)request.SNSType);

// 登录拦截（带 openId 时携带加密签名）
UserRiskControlUtil.InterceptLogin(request.MallID, request.Mobile, (int)request.SNSType, openId: openId);

// 基于 OpenId 的缓存拦截（异步）
await UserRiskControlUtil.InterceptByOpenId(request.MallID, openId);
```

### 选型建议

| 场景 | 推荐方式 |
|------|---------|
| 接口入参含 mallid+mobile，拦截在入口 | 特性声明 |
| 需在业务流程中段拦截（如换取手机号后） | 代码直调 |
| 登录拦截 | 代码直调（避开特性缺陷） |
| 高频登录二次校验 | `InterceptByOpenId` 缓存 |

---

## 6. 已接入接口清单

路由约定：`BaseApiController` 上 `[Route("[controller]/[action]")]`。

### 6.1 UserController（`/User/{action}`）

| 接口 | 接入方式 | 拦截点 | 关键位置 |
|------|---------|--------|---------|
| `Register` | 特性 `[UserRiskControl(1)]` + 直调 `InterceptLogin` | 注册+登录 | `UserController.cs:1467` / via `_Login` |
| `RegisterAndOpenCard` | 特性 `[UserRiskControl(1)]` + 直调 `InterceptLogin` | 注册+登录 | `:1948` / via `_ModifyMallCard` |
| `OpenOrBindCard` | 直调 `InterceptLogin` | 登录 | `:2164` / via `_ModifyMallCard` |
| `OpenOrBindCard_Encrypt` | 直调 `InterceptLogin` | 登录 | `:2310` / via `_ModifyMallCard` |
| `PostMallCard` | 特性 `[UserRiskControl(1)]` + 直调 `InterceptLogin` | 注册+登录 | `:2328` / via `_PostMallCard` |
| `ChangeCard` | 直调 `InterceptLogin` | 登录 | `:2501` / via `_ModifyMallCard` |
| `Login` | 直调 `InterceptLogin` | 登录 | `:2602` / via `_Login:2616` |
| `LoginForThird` | 特性 `[UserRiskControl(2)]` | 登录 | `:2768` |
| `ChangeAcount` | 直调 `InterceptLogin` | 登录 | `:2780` / via `_Login` |
| `LoginWX` | 直调 `InterceptLogin` | 登录 | `:2804:2860` |
| `AddUserAndLogin` | 直调 `InterceptLogin` | 登录 | `:3592` / via `_Login` |
| `AddUserAndLoginV2` | 直调 `InterceptLogin` | 登录 | `:3646` / via `_Login` |
| `PostUser` | 特性 `[UserRiskControl(1)]` | 注册 | `:3729` |
| `PostUser_Encrypt` | 直调 `InterceptRegister` | 注册 | `:3906:3918` |
| `UpdateUser` | 特性 `[UserRiskControl(1)]` | 注册 | `:3925` |
| `RegisterIsLogin` | 直调 `InterceptLogin` + `InterceptRegister` | 登录+注册 | `UserController\`.cs:108`（H5 版） |

### 6.2 AlipayController（`/Alipay/{action}`）

| 接口 | 接入方式 | 拦截点 | Service 方法 |
|------|---------|--------|-------------|
| `Login` | `InterceptByOpenId`(缓存) + `InterceptLogin` | 登录 | `AlipayService.LoginAsync:61` |
| `OpenCardFromAli` (HttpGet) | `InterceptLogin` + `InterceptRegister` | 登录+注册 | `OpenCardFromAliAsync→OpenCardAsync:385` |
| `RegisterIsLogin` | `InterceptRegister` + `InterceptLogin` | 注册+登录 | `RegisterIsLoginAsync:969`→`GetUserLoginCModelResponseAsync:786` |

### 6.3 WechatController（`/Wechat/{action}`）

| 接口 | 接入方式 | 拦截点 | Service 方法 |
|------|---------|--------|-------------|
| `MemberRegisterIsLogin` | `InterceptRegister` + `InterceptLogin` | 注册+登录 | `WechatService.MemberRegisterIsLoginAsync:23` |
| `LoginByAuthCode` | `InterceptLogin` | 登录 | `LoginByAuthCodeAsync:83` |
| `RegisterIsLogin` | `InterceptRegister` + `InterceptLogin` | 注册+登录 | `RegisterIsLoginAsync:130` |

### 6.4 YunshanfuController（`/Yunshanfu/{action}`）

| 接口 | 接入方式 | 拦截点 | Service 方法 |
|------|---------|--------|-------------|
| `Login` | `InterceptLogin` | 登录 | `YunshanfuService.LoginAsync:96` |
| `RegisterIsLogin` | `InterceptRegister` + `InterceptLogin` | 注册+登录 | `RegisterIsLoginAsync:144` |

### 6.5 WeixinMemberController（`/WeixinMember/{action}`）

| 接口 | 接入方式 | 拦截点 | Service 方法 |
|------|---------|--------|-------------|
| `Login` | `InterceptLogin` | 登录 | `LoginAsync:131`（InterceptLogin@324） |
| `LoginV2` 系列（含 `_Risk`/`_Encrypt`/`_Slide` 变体） | `InterceptLogin` | 登录 | `LoginV2Async:418→LoginAsync:131` |
| `OpenOrBindCard` | `InterceptRegister` + `InterceptLogin` | 注册+登录 | `OpenOrBindCardAsync:506` |
| `OpenOrBindCardV2` 系列（含 `_Risk`/`_Encrypt` 变体） | `InterceptRegister` + `InterceptLogin` | 注册+登录 | `OpenOrBindCardV2Async:647→OpenOrBindCardAsync:506` |

> `Areas/TDCustom/` 下的 `AlipayController`、`WeixinMemberController` 实例化同一套 Service，同样接入黑名单，路由带 TDCustom area 前缀。

---

## 7. 新接口接入流程

1. **判断接入点**：注册流程在创建用户前拦截；登录流程在校验密码/验证码后、签发 token 前拦截。
2. **选择方式**：参照第 5 节选型建议。登录拦截一律用代码直调。
3. **添加调用**：在 Service 方法或 Controller Action 中调用对应 `UserRiskControlUtil.InterceptXxx`。
4. **异常处理**：`UserRiskControlException` 由全局异常过滤器统一处理，业务代码无需 catch；业务代码只 catch 其他异常做降级。
5. **测试验证**：构造命中黑名单的手机号验证拦截行为，构造异常手机号验证降级放行。

---

## 8. 注意事项

1. **降级放行**：黑名单能力失败时必须放行，不可阻断注册登录主流程。新增接入点不得移除 try-catch 降级逻辑。
2. **`InterceptByOpenId` 仅缓存校验**：不调用网关，依赖 `BlackUserCache` 的数据时效性，不适合作为唯一拦截手段。
3. **特性登录拦截缺陷**：`UserRiskControlAttribute` 的 `InterceptPoint == 2` 分支当前调用 `InterceptRegister`，新增登录拦截不要用特性，用代码直调。
4. **与风控中心区分**：`UseRiskControl` 标志位体系是风控中心（Risk Center）能力，与本文档的黑名单能力相互独立，详见 `docs/superpowers/specs/2026-06-22-risk-center-integration-design.md`。
5. **并行实现**：`Mc.ClientUser.WebAPP.Util.UserRiskControl` 是旧 WebAPP 项目的并行实现，仅 `CommonBusiness.LoginWX` 使用，不在 user.api 部署链路上，不要混用。
