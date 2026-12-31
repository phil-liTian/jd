# Work Plan: Slide Captcha API Integration

## Overview
对接 Swagger 文档中的三个滑块验证码接口：
1. POST /vCode/verifySlideToken - 验证滑块验证码token
2. POST /vCode/getSlideSessionId - 获取滑块验证码会话ID
3. POST /vCode/getCaptchaVersion - 获取验证码版本

## Technical Approach
- 使用 RpcHttpClient 进行 HTTP 调用（单例模式）
- 参考 EnterpriseWxClient.cs 的封装方式
- 对外接口暴露在 GraphicVcodeController.cs
- 配置项：AppSettings["SlideCaptchaService"]

## Tasks

### Phase 1: Model Layer (8 files)
**Directory**: `Mallcoo.ClientUser.WebApi/Models/SlideCaptcha/`

#### 1.1 Create VerifySlideTokenRequest.cs
```csharp
namespace Mallcoo.ClientUser.WebApi.Models.SlideCaptcha;

using Newtonsoft.Json;

/// <summary>
/// 验证滑块验证码token请求
/// </summary>
public class VerifySlideTokenRequest
{
    /// <summary>
    /// 验证token（客户端sdk获取）
    /// </summary>
    [JsonProperty("verifyToken")]
    public string VerifyToken { get; set; }

    /// <summary>
    /// 会话ID（getsessionid返回）
    /// </summary>
    [JsonProperty("sessionId")]
    public string SessionId { get; set; }

    /// <summary>
    /// 应用ID
    /// </summary>
    [JsonProperty("appId")]
    public long AppId { get; set; }

    /// <summary>
    /// 场景ID
    /// </summary>
    [JsonProperty("sceneId")]
    public long SceneId { get; set; }

    /// <summary>
    /// 密钥
    /// </summary>
    [JsonProperty("secret")]
    public string Secret { get; set; }

    /// <summary>
    /// 客户端IP
    /// </summary>
    [JsonProperty("ip")]
    public string Ip { get; set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    [JsonProperty("userAgent")]
    public string UserAgent { get; set; }

    /// <summary>
    /// 客户端类型（android, ios, pc, wxapp, m）
    /// </summary>
    [JsonProperty("clientType")]
    public string ClientType { get; set; }

    /// <summary>
    /// 客户端版本
    /// </summary>
    [JsonProperty("clientVersion")]
    public string ClientVersion { get; set; }
}
```

#### 1.2 Create VerifySlideTokenResponse.cs
```csharp
namespace Mallcoo.ClientUser.WebApi.Models.SlideCaptcha;

using System.Runtime.Serialization;
using Mc.ClientUser.API.ContractModel;
using Newtonsoft.Json;

[DataContract]
public class VerifySlideTokenResponse : ResponseModel<SlideVerifyModel>
{
}

public class SlideVerifyModel
{
    /// <summary>
    /// 响应码（"0000":验证成功，"0001":验证失败，"0002":内部错误）
    /// </summary>
    [JsonProperty("code")]
    public string Code { get; set; }

    /// <summary>
    /// 会话ID（验证失败后返回）
    /// </summary>
    [JsonProperty("sessionId")]
    public string SessionId { get; set; }
}
```

#### 1.3 Create GetSlideSessionIdRequest.cs
```csharp
namespace Mallcoo.ClientUser.WebApi.Models.SlideCaptcha;

using Newtonsoft.Json;

/// <summary>
/// 获取滑块验证码会话ID请求
/// </summary>
public class GetSlideSessionIdRequest
{
    /// <summary>
    /// 应用ID
    /// </summary>
    [JsonProperty("appId")]
    public long AppId { get; set; }

    /// <summary>
    /// 场景ID
    /// </summary>
    [JsonProperty("sceneId")]
    public long SceneId { get; set; }

    /// <summary>
    /// 密钥
    /// </summary>
    [JsonProperty("secret")]
    public string Secret { get; set; }

    /// <summary>
    /// 客户端IP
    /// </summary>
    [JsonProperty("ip")]
    public string Ip { get; set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    [JsonProperty("userAgent")]
    public string UserAgent { get; set; }

    /// <summary>
    /// 客户端类型（android, ios, pc, wxapp, m）
    /// </summary>
    [JsonProperty("clientType")]
    public string ClientType { get; set; }

    /// <summary>
    /// 客户端版本
    /// </summary>
    [JsonProperty("clientVersion")]
    public string ClientVersion { get; set; }

    /// <summary>
    /// UUID（ios客户端传openudid, android客户端传androidid, m, pc, wxapp客户端此值为空即可）
    /// </summary>
    [JsonProperty("uuid")]
    public string Uuid { get; set; }

    /// <summary>
    /// 指纹（ios和android客户端从sdk获取, m, pc, wxapp客户端此值为空即可）
    /// </summary>
    [JsonProperty("fingerPrint")]
    public string FingerPrint { get; set; }
}
```

#### 1.4 Create GetSlideSessionIdResponse.cs
```csharp
namespace Mallcoo.ClientUser.WebApi.Models.SlideCaptcha;

using System.Runtime.Serialization;
using Mc.ClientUser.API.ContractModel;
using Newtonsoft.Json;

[DataContract]
public class GetSlideSessionIdResponse : ResponseModel<SlideSessionModel>
{
}

public class SlideSessionModel
{
    /// <summary>
    /// 响应码（"0000":通过，"0001":拒绝，"0002":内部错误，"0003":补充验证）
    /// </summary>
    [JsonProperty("code")]
    public string Code { get; set; }

    /// <summary>
    /// 会话ID（0003补充验证时返回）
    /// </summary>
    [JsonProperty("sessionId")]
    public string SessionId { get; set; }
}
```

#### 1.5 Create GetCaptchaVersionRequest.cs
```csharp
namespace Mallcoo.ClientUser.WebApi.Models.SlideCaptcha;

using Newtonsoft.Json;

/// <summary>
/// 获取验证码版本请求
/// </summary>
public class GetCaptchaVersionRequest
{
    /// <summary>
    /// 场景标识
    /// </summary>
    [JsonProperty("scene")]
    public string Scene { get; set; }
}
```

#### 1.6 Create GetCaptchaVersionResponse.cs
```csharp
namespace Mallcoo.ClientUser.WebApi.Models.SlideCaptcha;

using System.Runtime.Serialization;
using Mc.ClientUser.API.ContractModel;
using Newtonsoft.Json;

[DataContract]
public class GetCaptchaVersionResponse : ResponseModel<int>
{
    /// <summary>
    /// 验证码版本（1=图形验证码，2=滑块验证码）
    /// </summary>
    [JsonProperty("d")]
    public new int Data
    {
        get => base.Data;
        set => base.Data = value;
    }
}
```

#### 1.7 Create APIModel Request/Response for GetSlideSessionId
**File**: `Mc.ClientUser.API.ContractModel/SlideCaptchaCModel.cs`
```csharp
namespace Mc.ClientUser.API.ContractModel;

/// <summary>
/// 滑块验证码模型
/// </summary>
public class SlideCaptchaCModel
{
    /// <summary>
    /// 会话ID
    /// </summary>
    public string SessionId { get; set; }

    /// <summary>
    /// 响应码
    /// </summary>
    public string Code { get; set; }
}

/// <summary>
/// 获取滑块会话ID请求
/// </summary>
public class GetSlideSessionIdCRequest
{
    public long AppId { get; set; }
    public long SceneId { get; set; }
    public string Secret { get; set; }
    public string Ip { get; set; }
    public string UserAgent { get; set; }
    public string ClientType { get; set; }
    public string ClientVersion { get; set; }
    public string Uuid { get; set; }
    public string FingerPrint { get; set; }
}

/// <summary>
/// 获取滑块会话ID响应
/// </summary>
public class GetSlideSessionIdCResponse : ResponseModel<SlideCaptchaCModel>
{
}

/// <summary>
/// 验证滑块token请求
/// </summary>
public class VerifySlideTokenCRequest
{
    public string VerifyToken { get; set; }
    public string SessionId { get; set; }
    public long AppId { get; set; }
    public long SceneId { get; set; }
    public string Secret { get; set; }
    public string Ip { get; set; }
    public string UserAgent { get; set; }
    public string ClientType { get; set; }
    public string ClientVersion { get; set; }
}

/// <summary>
/// 验证滑块token响应
/// </summary>
public class VerifySlideTokenCResponse : ResponseModel<SlideCaptchaCModel>
{
}

/// <summary>
/// 获取验证码版本请求
/// </summary>
public class GetCaptchaVersionCRequest
{
    public string Scene { get; set; }
}

/// <summary>
/// 获取验证码版本响应
/// </summary>
public class GetCaptchaVersionCResponse : ResponseModel<int>
{
}
```

### Phase 2: Proxy Layer (1 file)
**File**: `Mc.ClientUser.API.HostCore/Proxy/SlideCaptchaClient.cs`

```csharp
using Mallcoo.ClientUser.WebApi.Models.SlideCaptcha;
using Raven.Rpc.HttpProtocol;

namespace Mc.ClientUser.API.HostCore.Proxy;

/// <summary>
/// 滑块验证码Service接口
/// </summary>
public class SlideCaptchaClient
{
    private static readonly string VerifySlideTokenPath = "/vCode/verifySlideToken";
    private static readonly string GetSlideSessionIdPath = "/vCode/getSlideSessionId";
    private static readonly string GetCaptchaVersionPath = "/vCode/getCaptchaVersion";

    private static SlideCaptchaClient _instance = null;
    private RpcHttpClient _client;

    /// <summary>
    /// 获取实例
    /// </summary>
    public static SlideCaptchaClient GetInstance
    {
        get
        {
            if (_instance == null)
            {
                throw new Exception("请先执行SlideCaptchaClient.Init初始化方法");
            }
            return _instance;
        }
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="client"></param>
    private SlideCaptchaClient(RpcHttpClient client)
    {
        _client = client;
    }

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="client"></param>
    public static void Init(RpcHttpClient client)
    {
        _instance = new SlideCaptchaClient(client);
    }

    /// <summary>
    /// 验证滑块验证码token
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<VerifySlideTokenResponse> VerifySlideTokenAsync(VerifySlideTokenRequest request)
    {
        return await _client.PostAsync<VerifySlideTokenRequest, VerifySlideTokenResponse>(VerifySlideTokenPath, request);
    }

    /// <summary>
    /// 获取滑块验证码会话ID
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<GetSlideSessionIdResponse> GetSlideSessionIdAsync(GetSlideSessionIdRequest request)
    {
        return await _client.PostAsync<GetSlideSessionIdRequest, GetSlideSessionIdResponse>(GetSlideSessionIdPath, request);
    }

    /// <summary>
    /// 获取验证码版本
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<GetCaptchaVersionResponse> GetCaptchaVersionAsync(GetCaptchaVersionRequest request)
    {
        return await _client.PostAsync<GetCaptchaVersionRequest, GetCaptchaVersionResponse>(GetCaptchaVersionPath, request);
    }
}
```

### Phase 3: Configuration Layer (3 files)
**Files**: `Mallcoo.ClientUser.WebApi/appsettings.{env}.json`

#### 3.1 Add configuration to appsettings.Development.json
Add after line 63 (after EnterpriseWxService):
```json
"SlideCaptchaService": "http://localhost:8080/",
```

#### 3.2 Add configuration to appsettings.product.json
Add after line 63 (after EnterpriseWxService):
```json
"SlideCaptchaService": "http://slidecaptcha.service.mallcoo.cn/",
```
**Note**: 使用假设值，发布前请确认实际的生产环境 URL

#### 3.3 Add configuration to appsettings.test.json
Add after line 60 (after EnterpriseWxService):
```json
"SlideCaptchaService": "http://slidecaptcha.service-t.mallcoo.cn/",
```
**Note**: 使用假设值，请确认实际的测试环境 URL

### Phase 4: Initialization Layer (1 file)
**File**: `Mallcoo.ClientUser.WebApi/App_Start/ServiceConfig.cs`

Add initialization after line 102 (after EnterpriseWxApiClient.Init):
```csharp
// 滑块验证码（超时时间3秒，与OPService、CouponService一致）
var slideCaptchaUrl = ConfigurationManager.AppSettings["SlideCaptchaService"];
var rpcClientSlideCaptchaService = new RpcHttpClient(slideCaptchaUrl, timeout: 3000);
rpcClientSlideCaptchaService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
SlideCaptchaClient.Init(rpcClientSlideCaptchaService);
```

### Phase 5: Controller Layer (1 file)
**File**: `Mallcoo.ClientUser.WebApi/Controllers/GraphicVcodeController.cs`

Add three new methods after existing methods:

```csharp
using Mallcoo.ClientUser.WebApi.Models.SlideCaptcha;
using Mc.ClientUser.API.HostCore.Proxy;

// ... existing code ...

/// <summary>
/// 获取滑块验证码会话ID
/// </summary>
/// <param name="request"></param>
/// <returns></returns>
[HttpPost]
public async Task<APIModel.GetSlideSessionIdCResponse> GetSlideSessionId(APIModel.GetSlideSessionIdCRequest request)
{
    APIModel.GetSlideSessionIdCResponse result = new APIModel.GetSlideSessionIdCResponse();

    // Convert APIModel to Request
    var slideRequest = new GetSlideSessionIdRequest
    {
        AppId = request.AppId,
        SceneId = request.SceneId,
        Secret = request.Secret,
        Ip = request.Ip,
        UserAgent = request.UserAgent,
        ClientType = request.ClientType,
        ClientVersion = request.ClientVersion,
        Uuid = request.Uuid,
        FingerPrint = request.FingerPrint
    };

    GetSlideSessionIdResponse res = await SlideCaptchaClient.GetInstance.GetSlideSessionIdAsync(slideRequest);
    if (res.Code != 1)
    {
        result.Code = res.Code;
        result.Message = res.Message;
        return result;
    }

    // Convert Response to APIModel
    result.Data = new APIModel.SlideCaptchaCModel
    {
        SessionId = res.Data.SessionId,
        Code = res.Data.Code
    };

    return result;
}

/// <summary>
/// 验证滑块验证码token
/// </summary>
/// <param name="request"></param>
/// <returns></returns>
[HttpPost]
public async Task<APIModel.VerifySlideTokenCResponse> VerifySlideToken(APIModel.VerifySlideTokenCRequest request)
{
    APIModel.VerifySlideTokenCResponse result = new APIModel.VerifySlideTokenCResponse();

    // Convert APIModel to Request
    var slideRequest = new VerifySlideTokenRequest
    {
        VerifyToken = request.VerifyToken,
        SessionId = request.SessionId,
        AppId = request.AppId,
        SceneId = request.SceneId,
        Secret = request.Secret,
        Ip = request.Ip,
        UserAgent = request.UserAgent,
        ClientType = request.ClientType,
        ClientVersion = request.ClientVersion
    };

    VerifySlideTokenResponse res = await SlideCaptchaClient.GetInstance.VerifySlideTokenAsync(slideRequest);
    if (res.Code != 1)
    {
        result.Code = res.Code;
        result.Message = res.Message;
        return result;
    }

    // Convert Response to APIModel
    result.Data = new APIModel.SlideCaptchaCModel
    {
        SessionId = res.Data.SessionId,
        Code = res.Data.Code
    };

    return result;
}

/// <summary>
/// 获取验证码版本
/// </summary>
/// <param name="request"></param>
/// <returns></returns>
[HttpPost]
public async Task<APIModel.GetCaptchaVersionCResponse> GetCaptchaVersion(APIModel.GetCaptchaVersionCRequest request)
{
    APIModel.GetCaptchaVersionCResponse result = new APIModel.GetCaptchaVersionCResponse();

    var slideRequest = new GetCaptchaVersionRequest
    {
        Scene = request.Scene
    };

    GetCaptchaVersionResponse res = await SlideCaptchaClient.GetInstance.GetCaptchaVersionAsync(slideRequest);
    if (res.Code != 1)
    {
        result.Code = res.Code;
        result.Message = res.Message;
        return result;
    }

    result.Data = res.Data;

    return result;
}
```

## Execution Order
1. Create Model layer files (Phase 1)
2. Create Proxy class (Phase 2)
3. Add configuration to all 3 appsettings files (Phase 3)
4. Add initialization to ServiceConfig.cs (Phase 4)
5. Add Controller methods (Phase 5)

## Verification
- [ ] Build project successfully
- [ ] No compilation errors
- [ ] No lint errors (if applicable)
- [ ] Verify all 3 Controller methods are accessible via HTTP

## Notes
- All models follow existing patterns from EnterpriseWX
- Response models inherit from ResponseModel<T>
- Request models use [JsonProperty] attributes
- Singleton pattern for Proxy client
- Controller methods use ModelConverter for object conversion (following pattern from existing Get method)
- **Timeout**: RpcHttpClient 使用 3000ms 超时（与 OPService、CouponService 一致）
- **Configuration**: 生产/测试环境 URL 使用假设值，发布前需确认实际地址
