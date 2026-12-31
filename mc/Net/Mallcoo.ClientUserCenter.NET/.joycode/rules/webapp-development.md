# WebApi / WebApp 开发规范

## 概述

WebApi(user.api)是面向小程序/H5/APP的API接口层。
- API项目: `Mallcoo.ClientUser.WebApi.csproj` - REST API
- WebApp项目: `Mallcoo.ClientUser.WebAPP.csproj` - H5页面(MVC)

## WebApi项目结构

```
Mallcoo.ClientUser.WebApi/
├── Controllers/           # API控制器
├── Program.cs             # 启动配置
├── appsettings.json
└── NLog.config

Mc.ClientUser.API.Business/    # API业务层
Mc.ClientUser.API.ContractModel/ # API契约模型
Mc.ClientUser.API.Repository/   # API数据仓储
Mc.ClientUser.API.BaseRepository/ # API基础仓储
```

## Controller规范

### 基类

```csharp
public class XxxController : BaseApiController
```

继承自 `Mc.Mobile.API.Util.Controllers.BasicApiController`。

### API接口模式

```csharp
[Route("[controller]/[action]")]
[ApiController]
public class UserController : BaseApiController
{
    [HttpPost]
    [CheckUserToken]
    public EnvelopeResult<UserInfoResponse> GetInfo()
    {
        var result = EnvelopeResult<UserInfoResponse>.Empty();
        
        // 1. 从请求上下文获取用户信息
        var userToken = GetUserToken();
        
        // 2. 调用Service Client
        var request = new RequestModel<UserGetRequest>
        {
            Header = new RequestHeader { MallId = userToken.MallId },
            Data = new UserGetRequest { UserId = userToken.UserId }
        };
        var response = APIClient.GetInstance.UserGet(request);
        
        // 3. 处理响应
        if (response.Code == CodeEnum.Success.GetValue())
        {
            result.WithOK();
            result.Data = ModelConverter.ConvertObject<UserGetResponse, UserInfoResponse>(response.Data);
        }
        else
        {
            result.With(response.Code, response.Message);
        }
        
        return result;
    }
}
```

### 关键约定

1. 所有接口使用 `[HttpPost]`
2. 需要登录的接口标记 `[CheckUserToken]`
3. 返回类型统一使用 `EnvelopeResult<T>`
4. **不直接访问数据库**，通过Service Client调用user.service
5. 参数校验在Controller层完成
6. 异常由全局Filter(`GlobalExceptionAttribute`)捕获

## EnvelopeResult用法

```csharp
var result = EnvelopeResult<T>.Empty();

// 成功
result.WithOK();
result.Data = data;

// 参数错误
result.With(CodeEnum.ParamsError);

// 透传服务端错误
result.With(response.Code, response.Message);

// 自定义错误
result.With(-1, "自定义错误消息");
```

## 用户Token

```csharp
// 从请求头获取并解析UserToken
var userToken = GetUserToken();
var userId = userToken.UserId;
var mallId = userToken.MallId;
```

## WebApp (H5) 项目

### MVC结构

```
Mallcoo.ClientUser.WebAPP/
├── Controllers/
│   └── UserController.cs     # 页面Controller
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml    # 移动端布局
│   │   ├── Header.cshtml     # 头部组件
│   │   └── MemberInfo.cshtml # 会员信息组件
│   ├── User/                 # 用户页面
│   │   ├── Register.cshtml   # 注册
│   │   ├── Login.cshtml      # 登录
│   │   ├── Center.cshtml     # 用户中心
│   │   └── Info.cshtml       # 个人信息
│   ├── Checkin/              # 签到
│   ├── Bonus/                # 积分
│   └── ...
├── wwwroot/
│   ├── css/
│   │   ├── pg_wx.css         # 微信端样式
│   │   ├── pg_app.css        # APP端样式
│   │   └── smc_user.scss     # SCSS源文件
│   └── js/                   # 页面JS
```

### 路由

```
{mid}/{controller=User}/{action=Center}/{id?}
```

- `mid` 为商场ID
- 默认路由到 `User/Center`

### 平台适配

```csharp
// Controller中设置平台标识
ViewBag.IsFromMp = isFromMiniProgram;
ViewBag.IsFromApp = isFromApp;
ViewBag.IsFromALi = isFromAlipay;
```

```html
<!-- cshtml中根据平台加载不同资源 -->
@if (ViewBag.IsFromMp) {
    <!-- 小程序特有逻辑 -->
}
```

### 移动端技术栈

- Zepto.js / jQuery (DOM操作)
- WeUI CSS (微信UI组件)
- jQuery WeUI (增强组件)
- FastClick (点击优化)
- Hammer.js (手势)
- doT.js (模板渲染)
- 微信JSSDK (`jweixin-1.3.2.js`)

## 新增API接口全链路开发流程

### 1. 定义ContractModel

在 `Mc.ClientUser.Service.ContractModel` 中:

```csharp
public class Feature_Action_Request
{
    public long MallId { get; set; }
    public long UserId { get; set; }
    // 业务参数
}

public class Feature_Action_Response
{
    // 响应数据
}
```

### 2. 实现Service方法

在 `Mc.ClientUser.Service` 中:

```csharp
public static class FeatureService
{
    public static ResponseModel<Feature_Action_Response> DoAction(
        RequestModel<Feature_Action_Request> request)
    {
        var result = new ResponseModel<Feature_Action_Response>();
        // 实现业务逻辑
        return result;
    }
}
```

### 3. 暴露Service Host接口

在 `Mc.ClientUser.Service.HostWeb` Controller中:

```csharp
[HttpPost]
public ResponseModel<Feature_Action_Response> DoAction(
    [FromBody] RequestModel<Feature_Action_Request> request)
{
    return FeatureService.DoAction(request);
}
```

### 4. 添加Service Client方法

在 `Mc.ClientUser.Service.Client` 中:

```csharp
public Feature_Action_Response DoAction(RequestModel<Feature_Action_Request> request)
{
    return Call<Feature_Action_Response>("Feature/DoAction", request);
}
```

### 5. 添加WebApi接口

在 `Mallcoo.ClientUser.WebApi` Controller中:

```csharp
[HttpPost]
[CheckUserToken]
public EnvelopeResult<FeatureResult> DoAction([FromBody] FeatureActionParam param)
{
    var result = EnvelopeResult<FeatureResult>.Empty();
    var response = APIClient.GetInstance.DoAction(request);
    // 处理响应
    return result;
}
```

## 风控中心接口开发规范

### 新增 _Risk 接口流程

为现有接口添加风控中心能力，按以下步骤：

#### 1. 确认原接口在 Service 层有 UseRiskControl 判断

在 Service 方法中（如 `WeixinMemberService.LoginV2Async`），通过 `request.UseRiskControl` 判断是否调用 `RiskDispositionService`：

```csharp
// Service方法内部
if (request.UseRiskControl)
{
    var riskParam = new RiskCheckParam
    {
        MallId = request.MallID,
        Phone = mobile,
        BusinessScene = "LOGIN_ONE_CLICK"  // 业务场景
    };
    var riskResult = await _riskDispositionService.CheckRiskV2(riskParam, request.RiskVerifyDto, 1);
    if (riskResult != null && !riskResult.IsSuccess())
    {
        throw new RiskCenterException(riskResult.Code, riskResult.Message, riskResult.Data);
    }
}
// ... 原业务逻辑 ...
// 成功后通知放行
if (request.UseRiskControl && /* 业务成功 */)
{
    await _riskDispositionService.NotifyAllowed(mallId, mobile);
}
```

#### 2. 在 Controller 中新增 _Risk 接口

```csharp
[HttpPost]
[Intercept]
public async Task<EnvelopeResult<WxMemberLoginData>> LoginV2_Encrypt_Risk(WxMemberLoginRequestV2 request)
{
    request.UseRiskControl = true;
    return await LoginV2_Encrypt(request);
}
```

**关键点：**
- 方法名 = 原方法名 + `_Risk`（大写R）
- 设置 `request.UseRiskControl = true`
- 直接委托原方法，不重复业务逻辑
- 不需要挂 `[RiskCenterAttribute]`（风控逻辑在 Service 内部触发，Filter 仅作标识用，目前不强制要求）

#### 3. 请求模型处理

若原请求模型不支持 `UseRiskControl` 和 `RiskVerifyDto`：

- **原模型可继承**：创建子类追加两个字段
  ```csharp
  public class WxMemberLoginRequestV2Risk : WxMemberLoginRequestV2
  {
      public bool UseRiskControl { get; set; }
      public RiskVerifyDto RiskVerifyDto { get; set; }
  }
  ```

- **原模型 sealed**：用 composition 模式 + `ToBase()` 转换方法
  ```csharp
  public class WxMemberOpenCardRequestV2Risk
  {
      // 复制原模型所有字段
      public bool UseRiskControl { get; set; }
      public RiskVerifyDto RiskVerifyDto { get; set; }
      public WxMemberOpenCardRequestV2 ToBase() { /* 映射字段 */ }
  }
  ```

### BusinessScene 取值

风控中心通过 `BusinessScene` 标识业务事件，对应 Java 端枚举：

| BusinessScene | 场景 | scene整数（用于拉处置配置） |
|---------------|------|---------------------------|
| `LOGIN_SILENT` | 静默自动登录 | 4 |
| `LOGIN_ONE_CLICK` | 一键授权登录 | 2 |
| `LOGIN_SMS_CODE` | 短信验证码登录 | 1 |
| `REGISTER` | 注册 | 3 |

### 风控异常处理

`RiskDispositionService` 抛出 `RiskCenterException`，包含 `Code`（处置码 353/354/355/-1）和 `RiskCheckDto`。需确认全局异常过滤器（`GlobalExceptionAttribute`）能正确处理该异常并返回对应 code 给前端。

### 配置项要求

在 `appsettings.{Environment}.json` 中必须配置：

```json
{
  "RiskCenterService": "http://risk.service-t.mallcoo.cn/",
  "Cache_RiskCenter": "redis连接串",
  "Cache_RiskCenter_DB": "8"
}
```

### 初始化要求

`ServiceConfig.cs` 中初始化风控中心客户端：

```csharp
var riskCenterUrl = ConfigurationManager.AppSettings["RiskCenterService"];
var rpcClientRiskCenterService = new RpcHttpClient(riskCenterUrl, timeout: 2000);
rpcClientRiskCenterService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
RiskCenterClient.Init(rpcClientRiskCenterService);
```

`Program.cs` 中注入 HttpContextAccessor（RiskDispositionService 需要从 Header 读取 BlackBox）：

```csharp
builder.Services.AddHttpContextAccessor();
RiskDispositionService.AddHttpContextAccessor(httpContextAccessor);
```
