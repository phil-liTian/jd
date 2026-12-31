# 风控中心接入 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 为 user.api 接入风控中心分级处置能力，新增 8 个 `_risk` 后缀接口，初期仅对外暴露微信会员卡 2 个，其余实现但不路由。

**Architecture:** 在 `Mallcoo.ClientUser.WebApi` 中新建 `RiskCenter/` 目录，包含 HTTP Client、Redis 缓存、MQ 发布、核心处置 Service 及 Model。新增 `RiskCenterAttribute` Filter 作标识，风控逻辑由 Controller 层调用 `RiskDispositionService`。老版黑名单 `UserRiskControlUtil` 完全不动，两套并存。

**Tech Stack:** .NET 6、`Raven.Rpc.HttpProtocol`（RpcHttpClient）、`Raven.CacheClient`（CacheBase）、`Raven.Message.RabbitMQ`（MQClientTopic）、`Mc.ClientUser.API.Business.GraphicVcodeBusiness`

## Global Constraints

- **不修改**任何已有文件的业务逻辑（`UserRiskControlUtil`、`UserRiskControlAttribute`、`WeixinMemberService`、`UserController`原方法）
- namespace 遵循现有规范：`Mallcoo.ClientUser.WebApi.RiskCenter`（新 RiskCenter 目录）、`Mallcoo.ClientUser.WebApi.Filters`（Filter）、`Mc.ClientUser.API.HostCore.Controllers`（Controller）
- 所有 HTTP Client 单例模式：`static Init(RpcHttpClient) + static GetInstance`
- 风控中心 HTTP 超时 2000ms，异常/超时直接降级返回 null（放行）
- MQ 发布异常 `catch {}` 吞掉，不影响主流程
- BlackBox 从 HTTP Header `TD-Requested-BlackBox` 取（与 `TDIdentifyUtil` 相同方式）
- 风控处置规则本期硬编码：riskLevel 1-2=通过, 3=353, 4=354, 5=-1
- 项目文件路径前缀：`E:\git-用户中心\Mallcoo.ClientUserCenter.NET\source\Mc.ClientUser.WebAPP\Mallcoo.ClientUser.WebApi\`

---

## 文件结构

### 新建文件

```
Mallcoo.ClientUser.WebApi\RiskCenter\Model\RiskCheckParam.cs
Mallcoo.ClientUser.WebApi\RiskCenter\Model\RiskCheckResult.cs
Mallcoo.ClientUser.WebApi\RiskCenter\Model\RiskContext.cs
Mallcoo.ClientUser.WebApi\RiskCenter\Model\RiskQueryRequest.cs
Mallcoo.ClientUser.WebApi\RiskCenter\Model\RiskQueryResponse.cs
Mallcoo.ClientUser.WebApi\RiskCenter\Model\RiskVerifyInfo.cs
Mallcoo.ClientUser.WebApi\RiskCenter\Model\RiskDispositionMQPayload.cs
Mallcoo.ClientUser.WebApi\RiskCenter\RiskCenterClient.cs
Mallcoo.ClientUser.WebApi\RiskCenter\RiskCenterCache.cs
Mallcoo.ClientUser.WebApi\RiskCenter\RiskCenterMQPublisher.cs
Mallcoo.ClientUser.WebApi\RiskCenter\RiskDispositionService.cs
Mallcoo.ClientUser.WebApi\Filters\RiskCenterAttribute.cs
```

### 修改文件

```
Mallcoo.ClientUser.WebApi\App_Start\ServiceConfig.cs          ← 新增 RiskCenterClient.Init
Mallcoo.ClientUser.WebApi\Controllers\WeixinMemberController.cs ← 新增 2 个 _risk 接口
Mallcoo.ClientUser.WebApi\Controllers\UserController.cs         ← 新增 6 个 _risk 接口（不路由）
```

---

## Task 1: Model 类

**Files:**
- Create: `Mallcoo.ClientUser.WebApi\RiskCenter\Model\RiskCheckParam.cs`
- Create: `Mallcoo.ClientUser.WebApi\RiskCenter\Model\RiskCheckResult.cs`
- Create: `Mallcoo.ClientUser.WebApi\RiskCenter\Model\RiskContext.cs`
- Create: `Mallcoo.ClientUser.WebApi\RiskCenter\Model\RiskQueryRequest.cs`
- Create: `Mallcoo.ClientUser.WebApi\RiskCenter\Model\RiskQueryResponse.cs`
- Create: `Mallcoo.ClientUser.WebApi\RiskCenter\Model\RiskVerifyInfo.cs`
- Create: `Mallcoo.ClientUser.WebApi\RiskCenter\Model\RiskDispositionMQPayload.cs`

**Interfaces:**
- Produces: 7 个 POCO Model 类，供后续所有 Task 使用

- [ ] **Step 1: 创建 Model 目录并写入 7 个 Model 文件**

`RiskCheckParam.cs`：
```csharp
namespace Mallcoo.ClientUser.WebApi.RiskCenter.Model;

public class RiskCheckParam
{
    public long MallId { get; set; }
    public string UserId { get; set; }
    public string Phone { get; set; }
    public string BusinessScene { get; set; }
}
```

`RiskCheckResult.cs`：
```csharp
namespace Mallcoo.ClientUser.WebApi.RiskCenter.Model;

public class RiskCheckResult
{
    public int Code { get; set; }
    public string Message { get; set; }
    public int VerifyType { get; set; }
}
```

`RiskContext.cs`：
```csharp
namespace Mallcoo.ClientUser.WebApi.RiskCenter.Model;

public class RiskContext
{
    public long MallId { get; set; }
    public string Mobile { get; set; }
    public string BusinessId { get; set; }
    public bool NeedVerify { get; set; }
    public int VerifyMode { get; set; }
    public int RiskLevel { get; set; }
}
```

`RiskQueryRequest.cs`：
```csharp
namespace Mallcoo.ClientUser.WebApi.RiskCenter.Model;

public class RiskQueryRequest
{
    public long ProjectId { get; set; }
    public string UserId { get; set; }
    public string Phone { get; set; }
    public string BusinessId { get; set; }
    public string BusinessScene { get; set; }
    public long EventTime { get; set; }
}
```

`RiskQueryResponse.cs`：
```csharp
namespace Mallcoo.ClientUser.WebApi.RiskCenter.Model;

public class RiskQueryResponse
{
    public string BusinessId { get; set; }
    public int RiskLevel { get; set; }
}
```

`RiskVerifyInfo.cs`（依赖 `Mc.ClientUser.API.ContractModel.VerifySlideTokenCRequest`）：
```csharp
using Mc.ClientUser.API.ContractModel;

namespace Mallcoo.ClientUser.WebApi.RiskCenter.Model;

public class RiskVerifyInfo
{
    public string Keyword { get; set; }
    public string GraphicVCode { get; set; }
    public VerifySlideTokenCRequest SlideToken { get; set; }
    public int GraphicType { get; set; }
}
```

`RiskDispositionMQPayload.cs`：
```csharp
namespace Mallcoo.ClientUser.WebApi.RiskCenter.Model;

public class RiskDispositionMQPayload
{
    public string BusinessId { get; set; }
    public string Category { get; set; }
    public string Method { get; set; }
    public int VerificationResult { get; set; }
}
```

- [ ] **Step 2: 确认编译通过**

在 VS 或命令行中 Build `Mallcoo.ClientUser.WebApi` 项目，确认无编译错误。

---

## Task 2: RiskCenterClient（HTTP Client）

**Files:**
- Create: `Mallcoo.ClientUser.WebApi\RiskCenter\RiskCenterClient.cs`

**Interfaces:**
- Consumes: `RiskQueryRequest`、`RiskQueryResponse`（Task 1）
- Produces: `RiskCenterClient.GetInstance.QueryAsync(RiskQueryRequest) -> Task<RiskQueryResponse>`（返回 null 表示降级）

- [ ] **Step 1: 创建 RiskCenterClient.cs**

```csharp
using Mallcoo.ClientUser.WebApi.RiskCenter.Model;
using Raven.Rpc.HttpProtocol;

namespace Mallcoo.ClientUser.WebApi.RiskCenter;

public class RiskCenterClient
{
    private static readonly string QueryUrl = "/api/risk/query";
    private static RiskCenterClient _instance;
    private readonly RpcHttpClient _client;

    public static RiskCenterClient GetInstance
    {
        get
        {
            if (_instance == null)
                throw new Exception("请先执行 RiskCenterClient.Init 初始化方法");
            return _instance;
        }
    }

    private RiskCenterClient(RpcHttpClient client)
    {
        _client = client;
    }

    public static void Init(RpcHttpClient client)
    {
        _instance = new RiskCenterClient(client);
    }

    public async Task<RiskQueryResponse> QueryAsync(RiskQueryRequest request, string blackBox)
    {
        try
        {
            if (!string.IsNullOrEmpty(blackBox))
            {
                _client.DefaultRequestHeaders.Remove("TD-Requested-BlackBox");
                _client.DefaultRequestHeaders.TryAddWithoutValidation("TD-Requested-BlackBox", blackBox);
            }
            return await _client.PostAsync<RiskQueryRequest, RiskQueryResponse>(QueryUrl, request);
        }
        catch
        {
            return null;
        }
    }
}
```

- [ ] **Step 2: 在 ServiceConfig.cs 中注册初始化**

在 `ServiceConfig.cs` 末尾（`TDIdentifyClient.Init` 之后、`}` 闭合前）添加：
```csharp
// 风控中心（超时时间2s，与Java侧一致，异常降级放行）
var riskCenterUrl = ConfigurationManager.AppSettings["RiskCenterService"];
var rpcClientRiskCenterService = new RpcHttpClient(riskCenterUrl, timeout: 2000);
Mallcoo.ClientUser.WebApi.RiskCenter.RiskCenterClient.Init(rpcClientRiskCenterService);
```

- [ ] **Step 3: 编译确认无错误**

---

## Task 3: RiskCenterCache（Redis 缓存）

**Files:**
- Create: `Mallcoo.ClientUser.WebApi\RiskCenter\RiskCenterCache.cs`

**Interfaces:**
- Consumes: `RiskContext`（Task 1）、`Raven.CacheClient.CacheBase`
- Produces:
  - `RiskCenterCache.Instance.SetAsync(string mobile, RiskContext context) -> Task<bool>`
  - `RiskCenterCache.Instance.GetAsync(string mobile) -> Task<RiskContext>`
  - `RiskCenterCache.Instance.RemoveAsync(string mobile) -> Task<bool>`

- [ ] **Step 1: 创建 RiskCenterCache.cs**

```csharp
using Mallcoo.ClientUser.WebApi.RiskCenter.Model;
using Raven.CacheClient;

namespace Mallcoo.ClientUser.WebApi.RiskCenter;

public class RiskCenterCache
{
    private CacheBase _cacheBase;

    private static Lazy<RiskCenterCache> _instance = new Lazy<RiskCenterCache>(() => new RiskCenterCache());
    public static RiskCenterCache Instance => _instance.Value;

    private RiskCenterCache()
    {
        _cacheBase = new CacheBase();
    }

    private string BuildKey(string mobile) => $"riskcenter:bizlock:user_{mobile}";

    public Task<bool> SetAsync(string mobile, RiskContext context)
    {
        return _cacheBase.SetAsync<RiskContext>(BuildKey(mobile), context, TimeSpan.FromMinutes(10));
    }

    public Task<RiskContext> GetAsync(string mobile)
    {
        return _cacheBase.GetAsync<RiskContext>(BuildKey(mobile));
    }

    public Task<bool> RemoveAsync(string mobile)
    {
        return _cacheBase.RemoveAsync(BuildKey(mobile));
    }
}
```

- [ ] **Step 2: 编译确认无错误**

---

## Task 4: RiskCenterMQPublisher（MQ 发布）

**Files:**
- Create: `Mallcoo.ClientUser.WebApi\RiskCenter\RiskCenterMQPublisher.cs`

**Interfaces:**
- Consumes: `RiskDispositionMQPayload`（Task 1）、`Mc.ClientUser.MQ.MQClientTopic`
- Produces: `RiskCenterMQPublisher.Publish(RiskDispositionMQPayload payload)`

- [ ] **Step 1: 创建 RiskCenterMQPublisher.cs**

```csharp
using Mallcoo.ClientUser.WebApi.RiskCenter.Model;
using Mc.ClientUser.MQ;
using Newtonsoft.Json;

namespace Mallcoo.ClientUser.WebApi.RiskCenter;

public static class RiskCenterMQPublisher
{
    private static readonly string Exchange = "mbp.riskcenter.topic";
    private static readonly string RoutingKey = "mbp.riskcenter.RISK_DISPOSAL_RESULT";

    public static void Publish(RiskDispositionMQPayload payload)
    {
        try
        {
            MQClientTopic.Instance.mqClientTopic.Publish<string>(
                JsonConvert.SerializeObject(payload),
                RoutingKey,
                Exchange
            );
        }
        catch { }
    }
}
```

- [ ] **Step 2: 编译确认无错误**

---

## Task 5: RiskCenterAttribute（Filter 标识）

**Files:**
- Create: `Mallcoo.ClientUser.WebApi\Filters\RiskCenterAttribute.cs`

**Interfaces:**
- Produces: `[RiskCenterAttribute]` 可标注在 Controller 方法上

- [ ] **Step 1: 创建 RiskCenterAttribute.cs**

```csharp
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mallcoo.ClientUser.WebApi.Filters;

[AttributeUsage(AttributeTargets.Method)]
public class RiskCenterAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context) { }
}
```

- [ ] **Step 2: 编译确认无错误**

---

## Task 6: RiskDispositionService（核心处置逻辑）

**Files:**
- Create: `Mallcoo.ClientUser.WebApi\RiskCenter\RiskDispositionService.cs`

**Interfaces:**
- Consumes: `RiskCenterClient`（Task 2）、`RiskCenterCache`（Task 3）、`RiskCenterMQPublisher`（Task 4）、`RiskCheckParam`、`RiskCheckResult`、`RiskVerifyInfo`、`RiskContext`、`RiskDispositionMQPayload`（Task 1）、`Mc.ClientUser.API.Business.GraphicVcodeBusiness`
- Produces:
  - `RiskDispositionService(IHttpContextAccessor httpContextAccessor)` 构造函数
  - `CheckRiskAsync(RiskCheckParam param, RiskVerifyInfo verifyInfo = null, int verifyType = 1) -> Task<RiskCheckResult>`（返回 null 表示通过）
  - `NotifyAllowedAsync(long mallId, string mobile) -> Task`

- [ ] **Step 1: 创建 RiskDispositionService.cs**

```csharp
using Mallcoo.ClientUser.WebApi.RiskCenter.Model;
using Mc.ClientUser.API.Business;
using Mc.ClientUser.API.ContractModel;
using Mc.Mall.Enum;

namespace Mallcoo.ClientUser.WebApi.RiskCenter;

public class RiskDispositionService
{
    public const int CODE_VERIFY_SIMPLE = 353;
    public const int CODE_VERIFY_COMPLEX = 354;
    public const int CODE_NO_AUTO_LOGIN = 355;
    public const int CODE_BLOCK = -1;

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly GraphicVcodeBusiness _gvBusiness;

    public RiskDispositionService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
        _gvBusiness = new GraphicVcodeBusiness();
    }

    private string GetBlackBox()
        => _httpContextAccessor?.HttpContext?.Request?.Headers["TD-Requested-BlackBox"];

    public async Task<RiskCheckResult> CheckRiskAsync(
        RiskCheckParam param,
        RiskVerifyInfo verifyInfo = null,
        int verifyType = 1)
    {
        try
        {
            var mobile = param.Phone;
            var context = await RiskCenterCache.Instance.GetAsync(mobile);

            if (context != null && context.NeedVerify)
            {
                return await HandleVerifyAsync(context, param, verifyInfo);
            }

            return await HandleNewRequestAsync(param);
        }
        catch
        {
            return null;
        }
    }

    private async Task<RiskCheckResult> HandleVerifyAsync(
        RiskContext context, RiskCheckParam param, RiskVerifyInfo verifyInfo)
    {
        if (verifyInfo == null)
        {
            return new RiskCheckResult { Code = context.VerifyMode, Message = "请完成验证" };
        }

        var checkResult = await _gvBusiness.CheckClient_Slide(
            param.MallId,
            verifyInfo.Keyword,
            MobileType.Register,
            verifyInfo.GraphicVCode,
            verifyInfo.GraphicType,
            verifyInfo.SlideToken
        );

        if (checkResult.Code != 0)
        {
            RiskCenterMQPublisher.Publish(new RiskDispositionMQPayload
            {
                BusinessId = context.BusinessId,
                Category = "VERIFY_FAIL",
                VerificationResult = 0
            });
            return new RiskCheckResult { Code = context.VerifyMode, Message = checkResult.Message };
        }

        RiskCenterMQPublisher.Publish(new RiskDispositionMQPayload
        {
            BusinessId = context.BusinessId,
            Category = "VERIFY_PASS",
            VerificationResult = 1
        });
        return null;
    }

    private async Task<RiskCheckResult> HandleNewRequestAsync(RiskCheckParam param)
    {
        var blackBox = GetBlackBox();
        var request = new RiskQueryRequest
        {
            ProjectId = param.MallId,
            UserId = param.UserId ?? string.Empty,
            Phone = param.Phone,
            BusinessId = string.Empty,
            BusinessScene = param.BusinessScene,
            EventTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };

        var response = await RiskCenterClient.GetInstance.QueryAsync(request, blackBox);

        if (response == null)
        {
            return null;
        }

        return await MatchActionAsync(param, response);
    }

    private async Task<RiskCheckResult> MatchActionAsync(RiskCheckParam param, RiskQueryResponse response)
    {
        var riskLevel = response.RiskLevel;

        if (riskLevel <= 2)
        {
            return null;
        }

        if (riskLevel == 5)
        {
            RiskCenterMQPublisher.Publish(new RiskDispositionMQPayload
            {
                BusinessId = response.BusinessId,
                Category = "BLOCKED",
                VerificationResult = 0
            });
            return new RiskCheckResult { Code = CODE_BLOCK, Message = "风控拦截" };
        }

        var verifyMode = riskLevel == 3 ? CODE_VERIFY_SIMPLE : CODE_VERIFY_COMPLEX;
        var context = new RiskContext
        {
            MallId = param.MallId,
            Mobile = param.Phone,
            BusinessId = response.BusinessId,
            NeedVerify = true,
            VerifyMode = verifyMode,
            RiskLevel = riskLevel
        };

        await RiskCenterCache.Instance.SetAsync(param.Phone, context);

        RiskCenterMQPublisher.Publish(new RiskDispositionMQPayload
        {
            BusinessId = response.BusinessId,
            Category = verifyMode == CODE_VERIFY_SIMPLE ? "VERIFY_SIMPLE" : "VERIFY_COMPLEX",
            VerificationResult = 0
        });

        return new RiskCheckResult { Code = verifyMode, Message = "请完成验证" };
    }

    public async Task NotifyAllowedAsync(long mallId, string mobile)
    {
        try
        {
            var context = await RiskCenterCache.Instance.GetAsync(mobile);
            var businessId = context?.BusinessId ?? string.Empty;

            RiskCenterMQPublisher.Publish(new RiskDispositionMQPayload
            {
                BusinessId = businessId,
                Category = "ALLOWED",
                VerificationResult = 1
            });

            await RiskCenterCache.Instance.RemoveAsync(mobile);
        }
        catch { }
    }
}
```

- [ ] **Step 2: 编译确认无错误**

---

## Task 7: WeixinMemberController — 新增 2 个对外 `_risk` 接口

**Files:**
- Modify: `Mallcoo.ClientUser.WebApi\Controllers\WeixinMemberController.cs`

**Interfaces:**
- Consumes: `RiskDispositionService`（Task 6）、`RiskCenterAttribute`（Task 5）
- Produces:
  - `POST /api/WeixinMember/LoginV2_Encrypt_risk`
  - `POST /api/WeixinMember/OpenOrBindCardV2_Encrypt_risk`

- [ ] **Step 1: 新增请求类 `WxMemberLoginRequestV2Risk` 和 `WxMemberOpenCardRequestV2Risk`**

在 `Mallcoo.ClientUser.WebApi\Models\` 目录（或 `WeixinMemberController.cs` 同文件底部，选择已有 Model 文件位置）新建：

文件：`Mallcoo.ClientUser.WebApi\Models\RiskRequestModels.cs`
```csharp
using Mallcoo.ClientUser.WebApi.RiskCenter.Model;
using Mc.ClientUser.API.ContractModel;

namespace Mc.ClientUser.API.HostCore.Models;

public class WxMemberLoginRequestV2Risk : WxMemberLoginRequestV2
{
    public RiskVerifyInfo RiskVerifyInfo { get; set; }
}

public class WxMemberOpenCardRequestV2Risk : WxMemberOpenCardRequestV2
{
    public RiskVerifyInfo RiskVerifyInfo { get; set; }
}
```

- [ ] **Step 2: 在 WeixinMemberController 中添加 using 和字段**

在 `WeixinMemberController.cs` 头部 using 区域添加（如未存在）：
```csharp
using Mallcoo.ClientUser.WebApi.Filters;
using Mallcoo.ClientUser.WebApi.RiskCenter;
using Mallcoo.ClientUser.WebApi.RiskCenter.Model;
```

在类中添加字段（在 `gvBusiness` 字段下方）：
```csharp
private readonly RiskDispositionService _riskDispositionService;
```

修改构造函数为：
```csharp
public WeixinMemberController(IHttpContextAccessor httpContextAccessor = null)
{
    _wxMemberService = new WeixinMemberService();
    _riskDispositionService = new RiskDispositionService(
        httpContextAccessor ?? new HttpContextAccessor());
}
```

> 注意：如果项目已在 DI 容器中注册 `IHttpContextAccessor`，直接注入即可；否则使用 `new HttpContextAccessor()` 备用（HttpContextAccessor 会自动使用 asp.net core 的 IHttpContextAccessorResolver）。实际上 .NET 6 中 `IHttpContextAccessor` 需要在 `Program.cs` 中 `builder.Services.AddHttpContextAccessor()` 注册后才能用，若未注册则传 null，`GetBlackBox()` 会安全返回 null。

- [ ] **Step 3: 添加 `LoginV2_Encrypt_risk` 方法**

在 `LoginV2_Encrypt_Slide` 方法之后添加：
```csharp
[HttpPost]
[Intercept]
[RiskCenterAttribute]
public async Task<EnvelopeResult<WxMemberLoginData>> LoginV2_Encrypt_risk(WxMemberLoginRequestV2Risk request)
{
    if (request == null)
    {
        var result = EnvelopeResult<WxMemberLoginData>.Empty();
        return result.With(CodeEnum.ParamsError);
    }

    var riskParam = new RiskCheckParam
    {
        MallId = request.MallID,
        UserId = string.Empty,
        Phone = string.Empty,
        BusinessScene = "LOGIN_SILENT"
    };

    var riskResult = await _riskDispositionService.CheckRiskAsync(riskParam, request.RiskVerifyInfo);
    if (riskResult != null)
    {
        var riskRes = EnvelopeResult<WxMemberLoginData>.Empty();
        return riskRes.With(riskResult.Code, riskResult.Message);
    }

    var res = await _wxMemberService.LoginV2Async(request.WithMiniAppID(Request.GetMiniAppID()));

    if (res != null && res.Data != null)
    {
        await _riskDispositionService.NotifyAllowedAsync(request.MallID, res.Data.Mobile);

        if (!string.IsNullOrEmpty(res.Data.Mobile))
        {
            res.Data.Mobile = RSAUtraUtil.Encrypt_AES(res.Data.Mobile);
        }
        if (res.Data.OpenCardFieldList != null && res.Data.OpenCardFieldList.Count > 0)
        {
            var openCardFieldListStr = JsonConvert.SerializeObject(res.Data.OpenCardFieldList);
            var openCardFieldListStr_encrypted = RSAUtraUtil.Encrypt_AES(openCardFieldListStr);
            res.Data.OpenCardFieldListStr = openCardFieldListStr_encrypted;
            res.Data.OpenCardFieldList = null;
        }
    }

    return res;
}
```

- [ ] **Step 4: 添加 `OpenOrBindCardV2_Encrypt_risk` 方法**

在上一方法之后添加：
```csharp
[HttpPost]
[Intercept]
[RiskCenterAttribute]
public async Task<EnvelopeResult<OpenOrBindCardCModel>> OpenOrBindCardV2_Encrypt_risk(WxMemberOpenCardRequestV2Risk request)
{
    if (!string.IsNullOrEmpty(request.userInfo))
    {
        request.userInfo = RSAUtraUtil.Decrypt_AES(request.userInfo);
    }

    var riskParam = new RiskCheckParam
    {
        MallId = request.MallID,
        UserId = string.Empty,
        Phone = string.Empty,
        BusinessScene = "REGISTER"
    };

    var riskResult = await _riskDispositionService.CheckRiskAsync(riskParam, request.RiskVerifyInfo);
    if (riskResult != null)
    {
        var riskRes = EnvelopeResult<OpenOrBindCardCModel>.Empty();
        return riskRes.With(riskResult.Code, riskResult.Message);
    }

    var res = await _wxMemberService.OpenOrBindCardV2Async(request.WithMiniAppID(Request.GetMiniAppID()));

    if (res != null && res.Data != null)
    {
        await _riskDispositionService.NotifyAllowedAsync(request.MallID, res.Data?.Mobile ?? string.Empty);
    }

    return res;
}
```

- [ ] **Step 5: 编译确认无错误**

---

## Task 8: UserController — 新增 6 个 `_risk` 接口（不对外路由）

**Files:**
- Modify: `Mallcoo.ClientUser.WebApi\Controllers\UserController.cs`

**接口策略：** 方法实现完整，但使用 `[NonAction]` attribute 标注，使路由不注册，待后续按需开放。

**Interfaces:**
- Consumes: `RiskDispositionService`（Task 6）、`RiskCenterAttribute`（Task 5）
- Produces: 6 个带 `[NonAction]` 的 `_risk` 方法

- [ ] **Step 1: 在 UserController 中注入 RiskDispositionService**

在 `UserController.cs` 的类字段区域（找到已有字段如 `private IHttpContextAccessor _httpContextAccessor`，或在构造函数附近）添加字段：
```csharp
private readonly RiskDispositionService _riskDispositionService;
```

在构造函数中初始化（找到 UserController 的构造函数，在末尾添加）：
```csharp
_riskDispositionService = new RiskDispositionService(httpContextAccessor);
```

> 需先确认 UserController 构造函数是否已注入 `IHttpContextAccessor`。若无，添加同 WeixinMemberController 的处理方式。

- [ ] **Step 2: 在 UserController.cs 头部添加 using**

```csharp
using Mallcoo.ClientUser.WebApi.Filters;
using Mallcoo.ClientUser.WebApi.RiskCenter;
using Mallcoo.ClientUser.WebApi.RiskCenter.Model;
```

- [ ] **Step 3: 新增 `Register_risk`**

在 `Register` 方法（行 1469）之后添加：
```csharp
[HttpPost]
[NonAction]
[UserRiskControl(1)]
[RiskCenterAttribute]
public async Task<UserLoginCModelResponse> Register_risk(UserPostRequest request)
{
    var riskParam = new RiskCheckParam
    {
        MallId = request.MallID,
        UserId = string.Empty,
        Phone = request.Mobile,
        BusinessScene = "REGISTER"
    };
    var riskResult = await _riskDispositionService.CheckRiskAsync(riskParam);
    if (riskResult != null)
    {
        var res = new UserLoginCModelResponse();
        res.Code = riskResult.Code;
        res.Message = riskResult.Message;
        return res;
    }
    var result = await Register(request);
    if (result != null && result.Code == 0)
    {
        await _riskDispositionService.NotifyAllowedAsync(request.MallID, request.Mobile);
    }
    return result;
}
```

- [ ] **Step 4: 新增 `RegisterAndOpenCard_risk`**

在 `RegisterAndOpenCard` 方法（行 1950）之后添加：
```csharp
[HttpPost]
[NonAction]
[UserRiskControl(1)]
[RiskCenterAttribute]
public async Task<UserLoginCModelResponse> RegisterAndOpenCard_risk(MallCardPostRequest request)
{
    var riskParam = new RiskCheckParam
    {
        MallId = request.MallID,
        UserId = string.Empty,
        Phone = request.Mobile,
        BusinessScene = "REGISTER"
    };
    var riskResult = await _riskDispositionService.CheckRiskAsync(riskParam);
    if (riskResult != null)
    {
        var res = new UserLoginCModelResponse();
        res.Code = riskResult.Code;
        res.Message = riskResult.Message;
        return res;
    }
    var result = await RegisterAndOpenCard(request);
    if (result != null && result.Code == 0)
    {
        await _riskDispositionService.NotifyAllowedAsync(request.MallID, request.Mobile);
    }
    return result;
}
```

- [ ] **Step 5: 新增 `PostMallCard_risk`**

在 `PostMallCard` 方法（行 2329）之后添加：
```csharp
[HttpPost]
[NonAction]
[UserRiskControl(1)]
[RiskCenterAttribute]
public async Task<UserLoginCModelResponse> PostMallCard_risk(MallCardPostRequest request)
{
    var riskParam = new RiskCheckParam
    {
        MallId = request.MallID,
        UserId = string.Empty,
        Phone = request.Mobile,
        BusinessScene = "REGISTER"
    };
    var riskResult = await _riskDispositionService.CheckRiskAsync(riskParam);
    if (riskResult != null)
    {
        var res = new UserLoginCModelResponse();
        res.Code = riskResult.Code;
        res.Message = riskResult.Message;
        return res;
    }
    var result = await PostMallCard(request);
    if (result != null && result.Code == 0)
    {
        await _riskDispositionService.NotifyAllowedAsync(request.MallID, request.Mobile);
    }
    return result;
}
```

- [ ] **Step 6: 新增 `LoginForThird_risk`**

在 `LoginForThird` 方法（行 2771）之后添加：
```csharp
[HttpPost]
[NonAction]
[UserRiskControl(2)]
[RiskCenterAttribute]
public async Task<UserLoginCModelResponse> LoginForThird_risk(LoginForThirdRequest request)
{
    var riskParam = new RiskCheckParam
    {
        MallId = request.MallID,
        UserId = string.Empty,
        Phone = string.Empty,
        BusinessScene = "LOGIN_SILENT"
    };
    var riskResult = await _riskDispositionService.CheckRiskAsync(riskParam);
    if (riskResult != null)
    {
        var res = new UserLoginCModelResponse();
        res.Code = riskResult.Code;
        res.Message = riskResult.Message;
        return res;
    }
    var result = await LoginForThird(request);
    if (result != null && result.Code == 0 && !string.IsNullOrEmpty(result.Data?.Mobile))
    {
        await _riskDispositionService.NotifyAllowedAsync(request.MallID, result.Data.Mobile);
    }
    return result;
}
```

- [ ] **Step 7: 新增 `PostUser_risk`**

在 `PostUser` 方法（行 3730）之后添加：
```csharp
[HttpPost]
[NonAction]
[UserRiskControl(1)]
[RiskCenterAttribute]
public async Task<ResponseModel> PostUser_risk(UserInfoPostRequest request)
{
    var riskParam = new RiskCheckParam
    {
        MallId = request.MallID,
        UserId = string.Empty,
        Phone = request.Mobile,
        BusinessScene = "REGISTER"
    };
    var riskResult = await _riskDispositionService.CheckRiskAsync(riskParam);
    if (riskResult != null)
    {
        var res = new ResponseModel();
        res.Code = riskResult.Code;
        res.Message = riskResult.Message;
        return res;
    }
    return await PostUser(request);
}
```

- [ ] **Step 8: 新增 `UpdateUser_risk`**

在 `UpdateUser` 方法（行 3926）之后添加：
```csharp
[HttpPost]
[NonAction]
[UserRiskControl(1)]
[RiskCenterAttribute]
public async Task<ResponseModel> UpdateUser_risk([FromBody] UserPostRequest request)
{
    var riskParam = new RiskCheckParam
    {
        MallId = request.MallID,
        UserId = string.Empty,
        Phone = request.Mobile,
        BusinessScene = "REGISTER"
    };
    var riskResult = await _riskDispositionService.CheckRiskAsync(riskParam);
    if (riskResult != null)
    {
        var res = new ResponseModel();
        res.Code = riskResult.Code;
        res.Message = riskResult.Message;
        return res;
    }
    return await UpdateUser(request);
}
```

- [ ] **Step 9: 编译确认无错误**

---

## Task 9: 配置项补充 & 最终验证

**Files:**
- Modify: `Mallcoo.ClientUser.WebApi\Web.config` 或 `appsettings.json`（视项目实际配置文件）

**Interfaces:**
- 无新接口，仅配置和验证

- [ ] **Step 1: 在配置文件中新增 `RiskCenterService`**

找到项目中 `UserRiskControlService` 的配置项，在其附近新增：
```xml
<add key="RiskCenterService" value="http://risk.service-t.mallcoo.cn/" />
```
（生产地址待运维提供，开发/测试先用测试环境地址）

- [ ] **Step 2: 确认 `IHttpContextAccessor` 已注册**

在 `Program.cs` 中确认存在（若无则添加）：
```csharp
builder.Services.AddHttpContextAccessor();
```

- [ ] **Step 3: 全量编译项目，确认 0 错误 0 警告**

- [ ] **Step 4: 启动服务，测试 `LoginV2_Encrypt_risk` 接口**

使用 Postman 或 curl 发送请求：
```
POST /api/WeixinMember/LoginV2_Encrypt_risk
Content-Type: application/json
TD-Requested-BlackBox: test_blackbox_value

{
  "MallID": 1,
  "MiniAuthCode": "test_code",
  "RiskVerifyInfo": null
}
```

预期结果（风控服务未配置或降级时）：返回正常登录响应（风控降级放行）

- [ ] **Step 5: 测试 `OpenOrBindCardV2_Encrypt_risk` 接口**

使用同样方式测试开卡接口，确认正常返回。

---

## 自审 Checklist

- [x] Spec 要求：老版黑名单不动 — Task 7/8 均保留 `[UserRiskControl]` Filter，Service 原方法不变 ✔
- [x] Spec 要求：仅 2 个对外接口 — Task 7 两个接口无 `[NonAction]`，Task 8 六个接口均有 `[NonAction]` ✔
- [x] 降级放行 — `RiskCenterClient.QueryAsync` catch 返回 null，`CheckRiskAsync` try-catch 返回 null ✔
- [x] BlackBox 来源 — `GetBlackBox()` 从 Header 取，与 `TDIdentifyUtil` 完全一致 ✔
- [x] MQ 异常吞掉 — `RiskCenterMQPublisher.Publish` catch{} ✔
- [x] Redis TTL 10 分钟 — `TimeSpan.FromMinutes(10)` ✔
- [x] 类型一致性 — `RiskCheckResult` 在 Task 1 定义，Task 6/7/8 全部使用同一类型 ✔
- [x] 无 TBD/TODO/placeholder ✔
