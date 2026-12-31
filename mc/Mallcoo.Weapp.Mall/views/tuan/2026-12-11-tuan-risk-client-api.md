# 团购下单风控接口对接说明（C 端）

更新日期 2026-12-16 · 测试环境 `https://tuanapi-t.mallcoo.cn`

适用于调用团购 `/Order/CreateNew` 的客户端。继续使用现有登录鉴权和团购下单参数。响应字段沿用团购接口约定，`m` 为业务码，`e` 为提示文案，`d` 为业务数据。

`d` 和其中的空字段可能为 null 或省略。以下示例只展示业务字段，公共鉴权参数沿用原封装。所有 `CreateNew` 请求示例都需要合并到完整的下单请求中，保留商场、商品、版本、价格、数量及设备凭证等参数。

**本次接入重点**　收到 `1539` 时同时检查风控方式和防刷图片，两者可以同时出现。收到 `1529/1530` 时也要检查 `BusinessId`，有编号却按首次请求提交可能导致重复验证。不要收到验证码响应就自动重发下单请求。

## 提交订单 `POST /Order/CreateNew`

### 首次提交

沿用原下单请求，新增 `BlackBox`（字符串），传设备安全 SDK 生成的凭证。首次提交时 `IsVerify` 省略或传 `false`。首次不传 `BusinessId`、`RiskVerify` 和图片答案。`BlackBox` 与滑块验证令牌用途不同，不能互相替代。

收到防刷图片响应 `1529` 或 `1530` 后，带上最新的顶层 `CaptchKey` 和 `Captch`。若响应携带 `BusinessId`，保留该编号并传 `IsVerify=true`，已通过的滑块或短信无需再提交。没有编号时按首次提交处理。

### 一次返回全部验证要求

按同一次响应独立判断两项要求，收齐后在同一个 CreateNew 请求中提交。下表仅列需要用户操作的情况。

| m | VerificationMethod | Captch 和 CaptchKey | 同一次续提需提交 |
|---|---|---|---|
| 1539 | 1 | 无 | RiskVerify 内的滑块凭证 |
| 1539 | 1 | 有 | 滑块凭证及顶层图片答案和 Key |
| 1539 | 2 | 无 | RiskVerify.SmsVcode |
| 1539 | 2 | 有 | 短信验证码及顶层图片答案和 Key |
| 1529 / 1530 | 空 | 有 | 仅顶层图片答案和 Key，包括滑块降级及风控已通过的情况 |

始终使用最新响应的要求和图片。只有响应携带有效 BusinessId 才传 IsVerify=true。直接放行且事件已保存时，防刷重试复用该编号，不需要 RiskVerify。拦截时不再展示任何验证。

### 滑块与防刷图片同时出现的完整示例

首次下单返回以下业务字段时，展示滑块和一张普通图片。响应的 `Captch` 是图片，续提的 `Captch` 是用户输入的答案。

```json
{
  "m": 1539,
  "d": {
    "BusinessId": "tuanExample001",
    "VerificationMethod": 1,
    "Captch": "<图片内容>",
    "CaptchKey": "key-1"
  }
}
```

用户完成两项验证后，向原下单请求合并以下字段，只调用一次 `CreateNew`。示例中的滑块参数均需替换为当前滑块组件的实际值。

```json
{
  "IsVerify": true,
  "BusinessId": "tuanExample001",
  "Captch": "A7B2",
  "CaptchKey": "key-1",
  "RiskVerify": {
    "SlideVerifyToken": "<滑块验证令牌>",
    "SlideSessionId": "<同一次验证的会话 ID>",
    "SlideAppId": 123,
    "SlideSceneId": 456,
    "SlideUserAgent": "<客户端 User-Agent>",
    "SlideClientType": "wxapp"
  }
}
```

若滑块已通过、图片答错，返回 `1530`，且 `d` 中只有原 `BusinessId`、新图片和新 `CaptchKey`，则移除上一次的 `RiskVerify`，只补交新图片答案。假设新 Key 为 `key-2`，重试字段如下。

```json
{
  "IsVerify": true,
  "BusinessId": "tuanExample001",
  "Captch": "B832",
  "CaptchKey": "key-2"
}
```

若 `1529/1530` 未携带事件编号，传 `IsVerify=false`，省略 `BusinessId` 和 `RiskVerify`，只附上图片答案及 Key。滑块降级与原防刷同时触发时，只展示、提交一张图片。

### 风控核验续提

在原下单参数上增加以下字段。

| 字段 | 类型 | 续提要求 |
|---|---|---|
| `IsVerify` | boolean | 传 `true` |
| `BusinessId` | string | 传本次下单首次返回的 `d.BusinessId` |
| `RiskVerify` | object | 按 `d.VerificationMethod` 传对应凭证 |

- **图形核验，方式 `1`**。滑块凭证放在 `RiskVerify` 内，字符串字段为 `SlideVerifyToken`、`SlideSessionId`、`SlideUserAgent`、`SlideClientType`，整数（long）字段为 `SlideAppId`、`SlideSceneId`。降级时提交顶层 `CaptchKey` 和 `Captch`，可省略 `RiskVerify`。收到 1529 或 1530 时使用返回的新图片及 Key，保留 IsVerify 和原 BusinessId 重试。
- **短信核验，方式 `2`**。先调用下文的团购发码接口，在 `RiskVerify.SmsVcode` 中提交四位数字字符串。

滑块沿用客户端现有组件获取会话及凭证。团购不新增对外的 `GetCaptchaVersion`、`GetSlideSessionId` 接口。停用旧的 `RiskVerify.ImageKeyword` 和 `RiskVerify.InputCode`。

仅短信核验时，续提字段如下。若同时返回防刷图片，还要在顶层附上 `Captch` 和 `CaptchKey`。短信验证码按字符串传递，保留前导零。

```json
{
  "IsVerify": true,
  "BusinessId": "<首次返回的事件 ID>",
  "RiskVerify": {
    "SmsVcode": "0123"
  }
}
```

### 下单响应

| `m` | 含义 | 客户端处理 |
|---|---|---|
| `1` | 下单成功 | 沿用现有订单及支付跳转 |
| `1529`、`1530` | 需要防刷图片或图片错误 | 使用新图片和 Key，若有 BusinessId 则按续提处理 |
| `1539` | 需要风控核验，或凭证未通过 | 读 `d.BusinessId` 和 `d.VerificationMethod`。首次展示对应核验，续提收到此码时沿用原事件重试 |
| `1540` | 风控拦截 | 展示 `e` 中的规则文案，结束本次提交 |
| `1541` | 原事件失效、过期或与当前登录用户及商场不匹配 | 清理本地待核验信息，提示重新提交并走首次提交流程 |
| `1407` | 风控核验服务或数据处理异常 | 展示 `e`，提示稍后重试。续提遇到该码时保留原事件信息 |

直接放行和待核验事件从首次处置起有效 10 分钟，重试不会续期。用户关闭核验或修改购买商品、数量后，客户端清理本次待核验信息，下次按首次提交处理。正常续提继续送原下单参数，有效事件可复用已通过的风控核验结果，随后仍要经过原限流和防刷。原有下单错误码仍按现有逻辑处理。

## 刷新防刷图片 `POST /Order/RefreshCaptch`

用户主动换图时沿用原登录鉴权，传当前商场 ID。

```json
{
  "MallId": 10008
}
```

成功响应示例

```json
{
  "m": 1,
  "d": {
    "Captch": "<新图片内容>",
    "CaptchKey": "key-2"
  }
}
```

同步替换图片和 Key，清空旧图片答案。保留本次下单的事件编号和风控要求。换图成功不代表验证通过，无需重新发起首次下单。

## 短信发码 `POST /Order/SendSmsVCode`

仅在 `VerificationMethod=2` 时调用。沿用团购登录鉴权，传当前商场及首次提交返回的原事件 ID。发码手机号取自后端保存的原事件。

```json
{
  "MallId": 10008,
  "BusinessId": "<待短信核验的事件 ID>"
}
```

| `m` | 含义 |
|---|---|
| `1` | 发码成功 |
| `1405` | 用户手机号为空 |
| `1407` | 发送或保存结果失败，按 `e` 提示稍后重试 |
| `1409` | 发送频繁或事件已通过，展示 `e` |
| `1413` | 当前来源或商场校验失败 |
| `1541` | 原事件无效、过期或核验类型不匹配，提示重新提交 |

短信有效期 2 分钟。同商场、同手机号每 2 分钟最多申请发送一次，每个验证码最多实际校验 5 次。客户端可在发码成功后展示 120 秒倒计时，以服务端返回为准。

