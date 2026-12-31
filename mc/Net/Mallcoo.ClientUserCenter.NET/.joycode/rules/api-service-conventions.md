# API与服务通信规范

## 服务间通信

### RPC客户端模式

所有服务间调用通过 `Raven.Rpc.HttpProtocol.RpcHttpClient` 进行:

```csharp
// 初始化(在Program.cs中)
var rpcHttpClient = new RpcHttpClient(new RpcHttpClientOptions
{
    Timeout = TimeSpan.FromSeconds(30),
    BaseAddress = new Uri(serviceUrl)
});
Mc.ClientUser.Service.Client.APIClient.Init(rpcHttpClient);

// 调用
var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.UserGet(request);
```

### 请求/响应模型

#### 请求模型

```csharp
public class RequestModel<TData>
{
    public RequestHeader Header { get; set; }
    public TData Data { get; set; }
}

public class RequestHeader
{
    public string Token { get; set; }
    public long MallId { get; set; }
    // 其他公共头信息
}
```

#### 响应模型

```csharp
// 有数据
ResponseModel<TData> : Raven.Rpc.IContractModel.ResponseModel<TData, int>
{
    [DataMember(Name = "m")] int Code;       // 1=成功, -1=错误
    [DataMember(Name = "d")] TData Data;
    [DataMember(Name = "e")] string Message;
}

// 无数据
ResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
{
    [DataMember(Name = "m")] int Code;
    [DataMember(Name = "e")] string Message;
}
```

### 状态码规范

- 支付宝小程序`Login/Login_Risk`仅在内部返回`UserIsNullForLogin`时保留`m=1`轻用户兼容；其它登录失败透传Code/Message。无响应或成功响应缺少有效UserID/MallID/Token时返回`CodeEnum.Fail`，不包装成UID=0的登录成功。正常登录继续执行原黑名单、风控和响应映射。
- `CodeEnum.Success.GetValue()` = 1 (成功)
- `CodeEnum.ParamsError` (参数错误)
- `CodeEnum.UserTokenError` (Token无效)
- `CodeEnum.UserIsFreezeForLogin` (用户冻结)
- `CodeEnum.SystemError` (系统错误)

判断成功:
```csharp
if (response.Code == CodeEnum.Success.GetValue()) { /* 成功 */ }
```

## Service Client SDK规范

### 创建新的Service方法

1. 在 `Mc.ClientUser.Service.ContractModel` 中定义Request/Response模型
2. 在 `Mc.ClientUser.Service` 项目中实现静态Service方法
3. 在 `Mc.ClientUser.Service.HostWeb` Controller中暴露HTTP接口
4. 在 `Mc.ClientUser.Service.Client` 中添加SDK调用方法

### ContractModel命名

```csharp
// 请求
public class User_GetByMobile_Request { ... }
public class MallCard_Create_Request { ... }

// 响应
public class User_GetByMobile_Response { ... }
public class MallCard_Create_Response { ... }

// 通用模型
public class MallCardSettingCModel { ... }
```

## Controller路由规范

### Service Host

```csharp
[Route("[controller]/[action]")]
[ApiController]
public class UserController : BaseApiController
{
    [HttpPost]
    public ResponseModel<UserGetResponse> GetUser([FromBody] RequestModel<UserGetRequest> request)
    {
        return UserService.GetUser(request);
    }
}
```

### WebApi (API)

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
        // 调用Service Client
        var response = APIClient.GetInstance.UserGet(request);
        if (response.Code == CodeEnum.Success.GetValue())
        {
            result.WithOK();
            result.Data = response.Data;
        }
        else
        {
            result.With(response.Code, response.Message);
        }
        return result;
    }
}
```

### MP (后台MVC)

```csharp
public class MemberController : BaseController
{
    [CheckLogin]
    public IActionResult UserList()
    {
        return View();
    }

    [HttpPost]
    [CheckLogin]
    public IActionResult UserListView(int pageIndex, string keyword)
    {
        // 查询数据
        return PartialView(model);
    }

    [HttpPost]
    [CheckLogin]
    public JsonResult SaveUser(UserEditModel model)
    {
        return JsonSuccess("保存成功");
        // 或 return JsonError("保存失败");
    }
}
```

## MQ消息规范

### 发送消息

```csharp
MQClient.Instance.Publish(
    exchange: "event_exchange",
    routingKey: "user.bindCard",
    message: new MQMessage { ... }
);
```

### 消息序列化

使用Newtonsoft.Json序列化。

## 外部服务集成

支付宝 3.1 项目级会员卡模板的创建、修改共用 `AliPayProjectTemplateSaver`。卡行动点使用 `url_type=miniAppUrl` 和 `mini_app_url`，省略旧 `url`；`mini_app_id` 通过 OP `GetAppIDAsync`（`PlatForm=Ali`、`AppType=Mini`）单独获取。官方的 `mini_page_param` 指定页面，`mini_query_param` 自定义字符串以 `query` 为参数名提交，不能假定会自动展开为 `url`。当前代码仍在页面字段内拼接 `v/index/index?url={编码后的H5 URL}`，平台兼容性待联调；改为字段拆分前需确认承接页解析 `options.query` 以及创建接口接受查询字段，核对记录见 `docs/alipay/3.1/02-会员卡模板扩展版BizContent.md` §4.4。自定义栏位保持 `openWeb`，`more_info.url` 使用 `alipays://platformapi/startapp?appId={小程序AppID}&page={再次编码后的承接页路径}`。`//` 原地址先补 `http:`。仅在 3.1 模板组包时转换，不回写功能链接、不改变生效版本；3.0 等级模板保持原组包。

支付宝 3.1 的开卡 SPI 由 ISV 在 OP 承接，模板创建、修改的 `spi_app_id` 使用所选会员卡授权记录的 `ISVAppID`。授权记录按正常、已激活且 `AuthAppId` 非空筛选，集团会员卡优先、普通会员卡兜底，与 OP 实际授权选择一致；同优先级不同商户/ISV 拒绝。所选记录缺少服务商 AppID 时停止推送，不替换为商户 AppID 或其他授权记录。业务类型优先使用 `AppTypes`，旧记录才回退 `AppType`。开卡组件 `templateAppId` 使用模板所属商户的 `AuthAppId`；跳转的 `mini_app_id` 使用单独查询的小程序 AppID。

支付宝 3.1 SPI 的 out_string 必填：四段/七段均从前四段解析 MallID、BusinessSourceID、BusinessSourceData、DataSource；MallID 以首段为准，不回退 OP 独立字段。非法渠道直接参数错误，不静默改为小程序来源。新 User 与 PostMallCard 使用解析后的渠道，经既有 AddMember 转换统计；已有用户/会员及有效重试不覆盖首次来源。后三段不启用 SPI 风控中心。OP 保留透传串，后续通知的业务 MallID 通过领卡记录还原；修改、评审或排查路由及渠道统计时读取 `docs/alipay/3.1/03-会员卡开卡接口开发需求.md` §4.1。

集团 SPI/通知契约新增 `AuthAppID`、`ISVAppID`。SPI 商户取经过 OP 入口校验的 `biz_app_id/merchant_app_id`，两者冲突拒绝；ISV 取 OP 的 `IsvAppConfig`，不能用 invoke_app_id 代替。普通通知带 auth_app_id 对应的商户；开卡结果通知公共 app_id 是 ISV，验证配置后传 MallID=0，由 .NET 限量查询领卡记录并核对商户/ISV/模板/UID 定位。普通通知旧商场查询异常也可携真实身份传0，不把错误首商场当作最终归属。多个合法集团商场分别处理 NORMAL，UNBUND 按组处理一次；仅在一次通知内复用已验证整组授权，不做跨请求配置缓存。无记录、身份冲突、早到或处理失败返回重试，旧 OP 缺 ISV 不得处理集团通知。开查改删用 `AliRequest.AppId` 固定实际商户。首期范围与联调约束见 `docs/alipay/3.1/15-集团版本支持差异分析与整改建议.md`。

普通 `/cardNotify` 由 OP 使用已有支付宝公钥及 `rsaCheckV1` 校验完整表单，重复参数、验签失败或异常返回 fail，不调用用户中心。仅验签成功后由服务端设置 `ApliUserCardNotifyRequest.SignatureVerified=true`；字段缺失默认为 false，集团通知重建请求时透传。集团 UNBUND 的仅卡号查询兼容路径必须同时具备该标记及完整身份、原事件时间和重领保护；旧 OP 仍须远端明确缺卡。标记来自内部 OP RPC，不能接受外部业务请求自行声明验签成功。

支付宝 3.1 组件 SPI 不调用 OP `CardOpen`，支付宝卡由组件先创建；但旧 H5 开卡链接是兼容例外。已有猫酷会员的 H5 显式开卡任务保持 `Act = 1`。首次注册走 `AddMember` 异步开卡，完成通知保留公共 `Act = 2`，用专用 `AliPayH5OpenID` 传递原 H5 开卡意图：仅同商场/用户、正常支付宝来源且 OauthID、Access_Token 非空的 AddMember 可产生标记。本地开卡及 CRM2/CRM3 新增回调均携带该字段，SNS 消费透传到通知契约；仅支付宝观察者在生效31、无卡关系且 Primary 核验当前 UID 绑定后，将自己的克隆请求转成显式开卡，其他平台仍执行原同步。成功后补写 `MallCardDistributeRecord`，`MsgID` 必须为 OP 返回的 `biz_card_no`，`RefID` 为真实猫酷卡号或假卡号。没有标记的普通同步、无 H5 Token 的组件 SPI 不得借此触发 `CardOpen`，旧任务不自动补标记。

支付宝 3.1 项目开卡表单通过 `CardFormTemplateSetAsync` 同步。`BizContent` 为整体 JSON 字符串，其中 `fields` 是对象，`required` 与 `optional` 是各自包含 `common_fields` 数组的 JSON 字符串；必须先序列化内层对象再序列化整体请求，无选填字段也提交 `{"common_fields":[]}`。MP 开卡及卡详情配置的新版通知均使用现有 30 秒专用 RPC 客户端，覆盖版本31和升级准备阶段；Service 调用 OP 仍遵循现有下游超时。

### CRM集成 (ThirdPartAgent)

通过 `Mc.ClientUser.ThirdPartAgent` 项目与CRM系统交互:
- CRM 1.0 / 2.0 / 3.0 不同版本有不同的Agent实现
- CRM3使用 `Mc.CRM3OpenApi` 客户端

### 第三方平台

| 平台 | 客户端项目 |
|------|-----------|
| 美团 | Mc.ClientUser.MeiTuanOP.Client |
| 抖音 | Mc.ClientUser.DouyinOP.Client |
| OP平台 | Mc.OPService.Client (NuGet) |
| 商城 | Mc.Mall.Client (NuGet) |
| 卡券 | Mc.Coupon.API.Client (NuGet) |
| OCR | Mc.OCR.Client (NuGet) |

## Swagger

Service Host和WebApi项目启用Swagger:
```csharp
// 仅在Development环境
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

## 模型转换

使用 `ModelConverter.ConvertObject<TSource, TDest>()` 进行DTO转换:

```csharp
var viewModel = ModelConverter.ConvertObject<UserEntity, UserViewModel>(entity);
```

## 风控中心接口约定

### 接口命名规范

风控版接口在原接口名后追加 `_Risk` 后缀（注意是大写R）：

```csharp
// 原接口
[HttpPost]
public async Task<EnvelopeResult<WxMemberLoginData>> LoginV2_Encrypt(WxMemberLoginRequestV2 request)

// 风控版接口
[HttpPost]
public async Task<EnvelopeResult<WxMemberLoginData>> LoginV2_Encrypt_Risk(WxMemberLoginRequestV2 request)
{
    request.UseRiskControl = true;
    return await LoginV2_Encrypt(request);
}
```

### UseRiskControl 标志位模式

风控中心通过请求体的 `UseRiskControl` 布尔属性触发，不通过Filter拦截：

1. `_Risk` 接口设置 `request.UseRiskControl = true` 后委托原方法
2. 原方法内部判断该标志位，决定是否调用 `RiskDispositionService`
3. 原接口不设置该标志位，行为完全不变

### 风控处置返回码

风控中心介入后，响应可能携带以下处置码：

| Code | 含义 | 前端处理 |
|------|------|----------|
| 1 | 通过（或降级放行） | 正常继续业务流程 |
| 353 | 需简单验证码（图形验证码） | 弹出图形验证码，用户输入后带 `RiskVerifyDto` 重新请求 |
| 354 | 需复杂验证码（滑块验证码） | 弹出滑块验证码，验证后带 `RiskVerifyDto` 重新请求 |
| 355 | 不自动登录（需跳转登录页） | 跳转登录页，不自动登录 |
| -1 | 拦截 | 提示用户被拦截 |

### RiskVerifyDto 参数

首次请求不传 `RiskVerifyDto`（为null）。当风控返回353/354后，前端完成验证码，重新请求时需携带：

```csharp
public class RiskVerifyDto
{
    public string Keyword { get; set; }           // 图形验证码keyword
    public string Scene { get; set; }             // 场景：登录/注册/完善手机
    public int? GraphicType { get; set; }         // 1=短信, 2=图形
    public string GraphicVCode { get; set; }      // 图形验证码
    public VerifySlideTokenCRequest VerifySlideTokenCRequest { get; set; } // 滑块验证参数
}
```

### 风控中心HTTP客户端

```csharp
// 调用风控中心 POST /api/risk/query
var response = RiskCenterClient.GetInstance.QueryAsync(request);
// 超时2秒，异常返回null（降级放行）
// 请求体必须包含 blackBox 字段（从 HTTP Header TD-Requested-BlackBox 获取）
```

### 现有 _Risk 接口清单

| 接口 | 路由 | 所在Controller |
|------|------|----------------|
| `LoginV2_Risk` | POST WeixinMember/LoginV2_Risk | WeixinMemberController |
| `LoginV2_Encrypt_Risk` | POST WeixinMember/LoginV2_Encrypt_Risk | WeixinMemberController |
| `LoginV2_Encrypt_Slide_Risk` | POST WeixinMember/LoginV2_Encrypt_Slide_Risk | WeixinMemberController |
| `OpenOrBindCardV2_Risk` | POST WeixinMember/OpenOrBindCardV2_Risk | WeixinMemberController |
| `OpenOrBindCardV2_Encrypt_Risk` | POST WeixinMember/OpenOrBindCardV2_Encrypt_Risk | WeixinMemberController |
