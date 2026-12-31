# 风控中心接入设计文档

**日期：** 2026-06-22（2026-06-25 更新为最终实现）
**项目：** Mallcoo.ClientUserCenter.NET / user.api
**参考：** passport Java 侧 `mc-usercenter` / `RiskDispositionService.java`

---

## 1. 背景与目标

### 1.1 背景

user.api（`Mallcoo.ClientUser.WebApi`）已有老版用户黑名单能力（`UserRiskControlUtil`）和铜盾风控（`TDIdentifyUtil`），需在此基础上**新增**风控中心（Risk Center）的分级处置能力，参考已落地的 passport Java 侧实现。

### 1.2 目标

- 在微信会员卡登录/开卡接口上叠加风控中心能力（分级处置：通过 / 滑块验证 / 图形验证 / 拦截 / 跳登录页）
- **老版黑名单（`UserRiskControlUtil`）和铜盾（`TDIdentifyUtil`）完全不动**，三套能力并存互不干扰
- 对外暴露 5 个 `_Risk` 后缀接口，通过 `UseRiskControl` 标志位委托原方法

---

## 2. 总体设计原则

1. **零入侵原有接口**：所有原有接口、`UserRiskControlUtil`、`UserRiskControlAttribute`、`TDIdentifyUtil` 均不修改
2. **标志位委托模式**：风控版接口设置 `request.UseRiskControl = true` 后委托原方法，与 Java 侧 `setUseRiskControl(true)` 一致
3. **后缀区分**：风控版接口以 `_Risk` 后缀命名（大写 R，与路由规范一致）
4. **降级放行**：调用风控中心 HTTP 接口异常/超时，直接放行，不阻塞业务
5. **复用已有基础设施**：HTTP Client（`RpcHttpClient`）、Redis（`RedisCacheClient`）、验证码（`GraphicVcodeBusiness`）均使用已有实现模式

---

## 3. 三层风控体系

user.api 现有三套并行的风控机制，互不干扰：

| 机制 | 核心类 | 触发方式 | 能力 |
|------|--------|---------|------|
| 老版黑名单 | `UserRiskControlUtil` / `UserRiskControlAttribute` | Filter 或代码直调 | 黑名单拦截（注册/登录） |
| 铜盾风控 | `TDIdentifyUtil` / `TDIdentifyClient` | 代码直调 | 设备指纹风险评分 |
| **风控中心（本次新增）** | `RiskDispositionService` / `RiskCenterClient` | `UseRiskControl` 标志位 | 分级处置（通过/验证码/拦截/跳登录页） |

---

## 4. 最终文件清单

### 4.1 WebApi 项目新增文件

```
Mallcoo.ClientUser.WebApi\
├── RiskCenter\
│   ├── RiskCenterClient.cs           ← HTTP 客户端（调 /api/risk/query）
│   ├── RiskCenterCache.cs            ← Redis 上下文缓存
│   ├── RiskCenterMQPublisher.cs      ← MQ 发布（处置结果回传）
│   ├── RiskDispositionService.cs     ← 核心处置服务（479行）
│   ├── RiskCenterException.cs        ← 风控异常类
│   └── (Model 已移至 ContractModel)
├── Filters\
│   └── RiskCenterAttribute.cs        ← 标识用 ActionFilter（OnActionExecuting 为空）
└── Models\
    └── RiskRequestModels.cs          ← _Risk 接口请求模型（WxMemberLoginRequestV2Risk 等）
```

### 4.2 ContractModel 项目新增文件

```
Mc.ClientUser.API.ContractModel\
└── RiskCenter\
    └── Model\
        ├── RiskCheckParam.cs         ← 处置入参（MallId/UserId/Phone/BusinessScene）
        ├── RiskCheckDto.cs           ← 处置出参（VerifyType/RiskVerifyMode）
        ├── RiskContext.cs            ← Redis 缓存结构（含 verifyModeDic 多场景）
        ├── RiskQueryRequest.cs       ← 风控中心 HTTP 请求
        ├── RiskQueryData.cs          ← 风控中心 HTTP 响应 + RiskQueryResponse 包装
        ├── RiskVerifyDto.cs          ← 前端验证码信息
        └── RiskDispositionMQPayload.cs ← MQ 处置结果消息体
```

### 4.3 Business 项目新增文件

```
Mc.ClientUser.API.Business\
├── Cache\
│   ├── RiskCenterCacheBase.cs        ← Redis 基类（独立 Cache_RiskCenter 配置）
│   └── RiskCenterCacheHelper.cs      ← Redis Helper（含 KeyTimeToLiveAsync）
└── GraphicVcodeBusiness.cs           ← 新增 CheckClientRiskCenter 方法
```

### 4.4 MQ 项目新增文件

```
Mc.ClientUser.MQ\
└── MQClientRiskCenter.cs             ← 独立 RabbitMQ 客户端（mbp.riskcenter.topic Exchange）
```

### 4.5 修改的已有文件

| 文件 | 变更内容 |
|------|---------|
| `App_Start/ServiceConfig.cs` | 追加 `RiskCenterClient.Init` 初始化（2s 超时） |
| `Controllers/WeixinMemberController.cs` | 追加 5 个 `_Risk` 接口方法 |
| `Program.cs` | 追加 `RiskDispositionService.AddHttpContextAccessor` |
| `appsettings.*.json` | 追加 `RiskCenterService`、`Cache_RiskCenter` 配置项 |
| `Mallcoo.ClientUser.WebApi.csproj` | 追加 `Mc.ClientUser.MQ` 项目引用 |
| `Mc.ClientUser.API.Business.csproj` | Service.Client 升级至 3.1.25，ContractModel 升级至 2.1.55 |

---

## 5. 核心类设计

### 5.1 RiskDispositionService（核心处置服务）

**namespace：** `Mallcoo.ClientUser.WebApi.RiskCenter`
**文件：** `RiskCenter/RiskDispositionService.cs`（479行）

#### 常量定义

```csharp
// 处置动作
ACTION_PASS=1, ACTION_VERIFY_SIMPLE=2, ACTION_VERIFY_COMPLEX=3, ACTION_BLOCK=4, ACTION_NO_AUTO_LOGIN=5
// 返回码
CODE_VERIFY_SIMPLE=353, CODE_VERIFY_COMPLEX=354, CODE_NO_AUTO_LOGIN=355, CODE_BLOCK=-1
```

#### 核心方法

| 方法 | 签名 | 说明 |
|------|------|------|
| `CheckRiskV2` | `Task<ResponseModel<RiskCheckDto>> (RiskCheckParam, RiskVerifyDto, int verifyType)` | 入口：Redis查context → 有context走复核/连续调用 → 无context走CheckRiskBase |
| `CheckRiskBase` | `Task<ResponseModel<RiskCheckDto>> (RiskCheckParam, string businessId, int riskLevel)` | 基础检查：拉配置→检查开关→时间范围→调风控中心→匹配策略→5种处置 |
| `NotifyAllowed` | `Task (long mallId, string mobile)` | 登录/注册成功后通知风控"放行"（MQ + 删Redis） |
| `GetRiskContext` | `Task<RiskContext> (long mallId, string mobile)` | 从 Redis 获取风控上下文 |
| `SaveContext` | `Task (long, string, string, bool, bool, string, int, int)` | 保存风控上下文到 Redis |
| `SaveContextObj` | `Task (RiskContext)` | 保存上下文（含 verifyModeDic 合并、TTL 保留） |
| `RemoveContext` | `Task (long mallId, string mobile)` | 删除 Redis 上下文 |
| `CheckSlideCode` | `Task<bool> (long mallId, RiskVerifyDto)` | 验证码核验（委托 `GraphicVcodeBusiness.CheckClientRiskCenter`） |
| `GetDisposeConfig` | `Task<DisposeConfigItem> (long mallId, int scene)` | 从 user.service 拉取商场风控处置配置 |
| `MatchAction` | `int (DisposeConfigItem, int riskLevel)` | 按规则表匹配 riskLevel → action |
| `SendDisposition` | `void (string, string, string, decimal?, string)` | MQ 发送处置结果 |
| `GenerateBusinessId` | `string ()` | 生成 `"IDENTITY_" + GUID` |

#### 场景映射

| businessScene | scene | 说明 |
|---------------|-------|------|
| `LOGIN_SMS_CODE` | 1 | 短信验证码登录 |
| `LOGIN_ONE_CLICK` | 2 | 一键授权登录 |
| `REGISTER` | 3 | 注册 |
| `LOGIN_SILENT` | 4 | 静默自动登录 |

### 5.2 RiskCenterClient（HTTP 客户端）

**namespace：** `Mallcoo.ClientUser.WebApi.RiskCenter`
**模式：** `static Init(RpcHttpClient) + static GetInstance` 单例

- `QueryAsync(RiskQueryRequest)` → `Task<RiskQueryResponse>`
- 超时 2000ms，异常返回 null（降级放行）
- 调用 `POST /api/risk/query`

### 5.3 RiskCenterCache（Redis 缓存）

**namespace：** `Mallcoo.ClientUser.WebApi.RiskCenter`
**底层：** `RiskCenterCacheHelper` → `RiskCenterCacheBase`（继承 `RedisCacheClient`）

- Redis Key：`riskcenter:bizlock:user_{mallId}_{mobile}`
- TTL：10 分钟，已有 key 时保留剩余 TTL
- 存储：JSON string（`JsonConvert.SerializeObject`）
- `verifyModeDic` 多场景合并（不覆盖其他 scene 的已有 verifyMode）
- 独立配置：`Cache_RiskCenter` / `Cache_RiskCenter_DB`

### 5.4 RiskCenterMQPublisher（MQ 发布）

**namespace：** `Mallcoo.ClientUser.WebApi.RiskCenter`
**底层：** `MQClientRiskCenter`（独立 `IRabbitClient` 实例）

- Exchange：`mbp.riskcenter.topic`（Topic 类型）
- RoutingKey：`mbp.riskcenter.RISK_DISPOSAL_RESULT`
- 异常 `catch` 吞掉（Console.WriteLine 日志），不阻塞业务

### 5.5 RiskCenterException（异常类）

**namespace：** `Mallcoo.ClientUser.WebApi.RiskCenter`

- 属性：`Code`（int）、`Message`（string）、`RiskCheckDto`（RiskCheckDto）
- Code 含义：353=简单验证码，354=复杂验证码，355=不自动登录，-1=拦截

### 5.6 RiskCenterAttribute（标识 Filter）

**namespace：** `Mallcoo.ClientUser.WebApi.Filters`

- 继承 `ActionFilterAttribute`
- `OnActionExecuting` 为空方法，仅作标识用

### 5.7 GraphicVcodeBusiness.CheckClientRiskCenter（验证码核验）

**namespace：** `Mc.ClientUser.API.Business`

- 先调 `SlideCaptchaClient.GetCaptchaVersionAsync` 获取验证码类型
- type=1：图形验证码（调 `CommonServiceClient.CheckVCodeCSAsync`）
- type=2：京东滑块验证码（调 `SlideCaptchaClient.VerifySlideTokenAsync`）
- 异常时放行（返回成功）

---

## 6. 核心流程

### 6.1 CheckRiskV2 主流程

```
CheckRiskV2(param, riskVerifyDto, verifyType)
  │
  ├─ GetRiskContext(mallId, mobile)  ← Redis 查上下文
  │
  ├─ [有 context]
  │    ├─ verifyMode = context.GetVerifyMode(businessScene)
  │    │
  │    ├─ [verifyMode > 0] 复核路径
  │    │    ├─ riskVerifyDto == null → throw RiskCenterException(verifyMode)
  │    │    ├─ verifyType == 2 → 直接返回 success（上一步已核验通过）
  │    │    ├─ CheckSlideCode(mallId, riskVerifyDto)
  │    │    │    ├─ 核验失败 → SendDisposition(VERIFY, FAIL) → throw
  │    │    │    └─ 核验通过 → SendDisposition(VERIFY, PASS) → SaveContext(riskPassed=true)
  │    │    └─ 返回 result（VerifyType=2）
  │    │
  │    └─ [verifyMode == 0] 连续调用路径
  │         └─ CheckRiskBase(param, context.businessId, context.riskLevel)
  │
  └─ [无 context] 新请求路径
       └─ CheckRiskBase(param, "", 0)
```

### 6.2 CheckRiskBase 基础检查流程

```
CheckRiskBase(param, businessId, riskLevel)
  │
  ├─ businessId 为空 → GenerateBusinessId()
  │
  ├─ try
  │    ├─ GetDisposeConfig(mallId, scene)  ← 从 user.service 拉配置
  │    ├─ 配置未启用 / 不在时间范围 → 降级放行
  │    │
  │    ├─ [riskLevel <= 0] 首次请求
  │    │    ├─ BlackBox = Header["TD-Requested-BlackBox"]
  │    │    ├─ BlackBox 为空 → 返回 Code=-1（行为异常）
  │    │    ├─ RiskCenterClient.QueryAsync(request)  ← 调风控中心
  │    │    └─ 异常/返回异常 → 降级放行
  │    │
  │    ├─ action = MatchAction(config, riskLevel)
  │    │
  │    ├─ switch(action)
  │    │    ├─ PASS(1)        → SaveContext(通过) + MQ(ALLOWED) + 放行
  │    │    ├─ VERIFY_SIMPLE(2) → SaveContext(需验证,353) + MQ(VERIFY) + 返回353
  │    │    ├─ VERIFY_COMPLEX(3)→ SaveContext(需验证,354) + MQ(VERIFY) + 返回354
  │    │    ├─ BLOCK(4)       → SaveContext(拦截) + MQ(BLOCKED) + 返回-1
  │    │    └─ NO_AUTO_LOGIN(5)→ SaveContext + MQ(BLOCKED) + 解绑SNS + 返回355
  │    │
  │    └─ default → 放行
  │
  └─ catch → SaveContext(riskPassed=true) + 降级放行
```

### 6.3 NotifyAllowed 流程

```
NotifyAllowed(mallId, mobile)
  │
  ├─ GetRiskContext(mallId, mobile)
  ├─ [有 context]
  │    ├─ SendDisposition(businessId, "ALLOWED", "正常放行", 0, null)
  │    └─ RemoveContext(mallId, mobile)
  └─ catch → Console.WriteLine
```

---

## 7. Controller 层接入模式

### 7.1 标志位委托模式

风控版接口统一采用 `UseRiskControl` 标志位委托模式，与 Java 侧一致：

```csharp
[HttpPost]
[Intercept]
public async Task<EnvelopeResult<WxMemberLoginData>> LoginV2_Encrypt_Risk(WxMemberLoginRequestV2 request)
{
    request.UseRiskControl = true;
    return await LoginV2_Encrypt(request);
}
```

- Controller 仅设置标志位并委托原方法
- 风控逻辑由 Service 层根据 `UseRiskControl` 标志位触发
- 零入侵原有业务逻辑

### 7.2 对外暴露的 5 个接口

| 方法名 | 路由 | 委托方法 |
|--------|------|---------|
| `LoginV2_Risk` | `WeixinMember/LoginV2_Risk` | `LoginV2` |
| `LoginV2_Encrypt_Risk` | `WeixinMember/LoginV2_Encrypt_Risk` | `LoginV2_Encrypt` |
| `LoginV2_Encrypt_Slide_Risk` | `WeixinMember/LoginV2_Encrypt_Slide_Risk` | `LoginV2_Encrypt_Slide` |
| `OpenOrBindCardV2_Risk` | `WeixinMember/OpenOrBindCardV2_Risk` | `OpenOrBindCardV2` |
| `OpenOrBindCardV2_Encrypt_Risk` | `WeixinMember/OpenOrBindCardV2_Encrypt_Risk` | `OpenOrBindCardV2_Encrypt` |

---

## 8. 配置项

### 8.1 appsettings 新增配置

```json
// 风控中心服务地址
"RiskCenterService": "http://risk.service-t.mallcoo.cn/"

// 风控中心专用 Redis（与 Cache_ClientUser 分离）
"Cache_RiskCenter": "master-t.redis,password=ls9PlY978jgYrw6"
```

### 8.2 ServiceConfig.cs 初始化

```csharp
var riskCenterUrl = ConfigurationManager.AppSettings["RiskCenterService"];
var rpcClientRiskCenterService = new RpcHttpClient(riskCenterUrl, timeout: 2000);
rpcClientRiskCenterService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
RiskCenterClient.Init(rpcClientRiskCenterService);
```

### 8.3 MQ 配置

- 复用 `RabbitMQ_Data` 连接串
- `MQClientRiskCenter` 在构造时注册 `mbp.riskcenter.topic` Exchange（Topic 类型）

### 8.4 NuGet 包升级

| 包名 | 原版本 | 新版本 | 原因 |
|------|--------|--------|------|
| `Mc.ClientUser.Service.Client` | — | 3.1.25 | `GetUserRiskCenterDisposeConfigAsync` 方法 |
| `Mc.ClientUser.Service.ContractModel` | — | 2.1.55 | `DisposeConfigItem` / `GetUserRiskCenterDisposeConfigRequest` 等契约 |

---

## 9. 与 Java passport 的对齐说明

### 9.1 完全对齐的逻辑

| 逻辑点 | 对齐情况 |
|--------|---------|
| CheckRiskV2 主流程（context → verifyMode 分支 → 核验/连续调用） | ✅ 一比一 |
| CheckRiskBase 配置拉取 + 开关检查 + 时间范围 | ✅ 一比一 |
| BlackBox 必填校验（Header `TD-Requested-BlackBox`） | ✅ 一比一 |
| 5 种处置动作（PASS/VERIFY_SIMPLE/VERIFY_COMPLEX/BLOCK/NO_AUTO_LOGIN） | ✅ 一比一 |
| NO_AUTO_LOGIN 解绑 SNS（`UnBindUserSNSInfoAsync`） | ✅ 一比一 |
| CheckRiskBase catch 降级（saveContext + 放行） | ✅ 一比一 |
| verifyModeDic 多场景合并 | ✅ 一比一 |
| Redis TTL 保留（已有 key 复用剩余 TTL） | ✅ 一比一 |
| NotifyAllowed 时序（读 context → MQ → 删 Redis） | ✅ 一比一 |
| MQ payload 字段（businessId/category/method/lossAmount/time/verificationResult） | ✅ 一比一 |
| scene 映射（LOGIN_SMS_CODE=1, LOGIN_ONE_CLICK=2, REGISTER=3, LOGIN_SILENT=4） | ✅ 一比一 |
| businessId 生成（`"IDENTITY_" + UUID`） | ✅ 一比一 |

### 9.2 合理的 C# 适配

| 适配点 | Java | C# | 说明 |
|--------|------|-----|------|
| 验证码核验 | `checkSlideCode` 内部分支 | `GraphicVcodeBusiness.CheckClientRiskCenter` | 封装更好 |
| 异常传递 | `ResultVOUtil.fail` 返回 | `throw RiskCenterException` | 符合 C# 异常模式 |
| Redis 操作 | Redisson `RBucket` | `RiskCenterCache` + `RedisCacheClient` | 合理封装 |
| MQ 发送 | `rabbitTemplate.convertAndSend` | `MQClientRiskCenter` + `Publish` | 独立 Exchange 注册 |
| Model 位置 | passport-core 内 | `ContractModel.RiskCenter.Model` | 可跨项目共享 |

---

## 10. 已知差异与待确认项

1. **`hasExistingBusiness` 方法未实现**：Java 有此方法用于判断是否有已存在的 business，C# 暂未实现
2. **BlackBox 缺失时 Code=-1**：与 `CODE_BLOCK` 值相同，可能被调用方误判，建议后续用不同 Code
3. **UserController 未接入风控中心**：当前仅 WeixinMemberController 的 5 个接口接入，UserController 后续按需补齐
4. **`RiskCenterException` 全局异常处理**：需确认是否有 `ExceptionFilter` 将其转换为正确的 HTTP 响应
