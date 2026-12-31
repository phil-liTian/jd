# 风控中心接入 - API 接口文档

**日期：** 2026-06-25
**项目：** Mallcoo.ClientUserCenter.NET / user.api
**Controller：** `WeixinMemberController`

---

## 概述

本次新增 5 个 `_Risk` 后缀接口，对应微信会员卡的登录和开卡场景。所有接口通过 `UseRiskControl` 标志位委托原方法实现，请求参数与原接口一致。

### 风控处置码

| Code | 含义 | 前端处理 |
|------|------|---------|
| 1 | 成功（风控通过或降级放行） | 正常处理 |
| 353 | 需要简单验证码（图形验证码） | 弹出图形验证码 |
| 354 | 需要复杂验证码（滑块验证码） | 弹出滑块验证码 |
| 355 | 不允许自动登录，跳转登录页 | 跳转登录页 |
| -1 | 拦截 | 提示"环境不安全" |

### RiskVerifyDto 参数

风控复核场景（Code=353/354 时再次调用需携带）：

| 字段 | 类型 | 说明 |
|------|------|------|
| `Keyword` | string | 图形验证码 Keyword |
| `Scene` | int? | 场景（对应 MobileType 枚举） |
| `GraphicType` | int | 类型：1=短信，2=图形 |
| `GraphicVCode` | string | 图形验证码 |
| `VerifySlideTokenCRequest` | VerifySlideTokenCRequest | 京东滑块验证码参数 |

---

## 接口清单

### 1. LoginV2_Risk

微信会员卡登录（风控版）

- **路由：** `POST /WeixinMember/LoginV2_Risk`
- **请求类型：** `WxMemberLoginRequestV2`
- **响应类型：** `EnvelopeResult<WxMemberLoginData>`
- **委托方法：** `LoginV2`

```json
// 请求示例
{
  "MallID": 10008,
  "MiniAuthCode": "xxx",
  "MiniAppID": "xxx"
}
```

```json
// 风控拦截响应示例（Code=353）
{
  "Code": 353,
  "Message": "需要进行安全验证",
  "Data": {
    "RiskVerifyMode": 353
  }
}
```

---

### 2. LoginV2_Encrypt_Risk

微信会员卡登录 + AES 加密（风控版）

- **路由：** `POST /WeixinMember/LoginV2_Encrypt_Risk`
- **请求类型：** `WxMemberLoginRequestV2`
- **响应类型：** `EnvelopeResult<WxMemberLoginData>`
- **委托方法：** `LoginV2_Encrypt`

---

### 3. LoginV2_Encrypt_Slide_Risk

微信会员卡登录 + 滑块验证 + AES 加密（风控版）

- **路由：** `POST /WeixinMember/LoginV2_Encrypt_Slide_Risk`
- **请求类型：** `WxMemberLoginRequestV2`
- **响应类型：** `EnvelopeResult<WxMemberLoginData>`
- **委托方法：** `LoginV2_Encrypt_Slide`

---

### 4. OpenOrBindCardV2_Risk

微信会员卡注册开卡（风控版）

- **路由：** `POST /WeixinMember/OpenOrBindCardV2_Risk`
- **请求类型：** `WxMemberOpenCardRequestV2`
- **响应类型：** `EnvelopeResult<OpenOrBindCardCModel>`
- **委托方法：** `OpenOrBindCardV2`

```json
// 请求示例
{
  "MallID": 10008,
  "MiniAuthCode": "xxx",
  "MiniAppID": "xxx",
  "userInfo": "加密的用户信息",
  "RefID": "xxx",
  "DataSource": 1,
  "UnionID": "xxx"
}
```

---

### 5. OpenOrBindCardV2_Encrypt_Risk

微信会员卡注册开卡 + AES 加密（风控版）

- **路由：** `POST /WeixinMember/OpenOrBindCardV2_Encrypt_Risk`
- **请求类型：** `WxMemberOpenCardRequestV2`
- **响应类型：** `EnvelopeResult<OpenOrBindCardCModel>`
- **委托方法：** `OpenOrBindCardV2_Encrypt`

---

## 风控流程说明

### 首次请求

1. 前端调用 `_Risk` 接口，请求中**不携带** `RiskVerifyDto`
2. 后端设置 `UseRiskControl = true`，委托原方法
3. Service 层触发 `RiskDispositionService.CheckRiskV2`
4. 若风控返回 353/354，前端弹出对应验证码

### 复核请求

1. 前端完成验证码后，再次调用同一 `_Risk` 接口
2. 请求中**携带** `RiskVerifyDto`（含验证码信息）
3. 后端触发 `CheckRiskV2`，走复核路径
4. `verifyType` 参数传 1（首次核验）或 2（上一步已核验通过）

### 成功后

登录/开卡成功后，Service 层调用 `NotifyAllowed` 通知风控中心放行，并清除 Redis 上下文。

---

## 降级放行场景

以下场景风控会自动降级放行，不影响业务：

- 风控中心配置未启用或不在时间范围内
- 调用风控中心 HTTP 接口超时（2s）或异常
- Redis 读取/写入异常
- MQ 发送异常（不影响主流程，仅 Console 日志）
- `CheckRiskBase` 内部未捕获异常（catch 后降级放行）
