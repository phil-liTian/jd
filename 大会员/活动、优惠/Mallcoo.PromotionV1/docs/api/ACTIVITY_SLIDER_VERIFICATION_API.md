# 活动滑块验证码前端接入文档

**最后更新：** 2026-08-14
**模块：** 活动详情 / 活动报名 / 公共滑块接口
**相关接口：**
- 活动详情：`Activity/GetActivityInfo`、`Activity/GetActivityInfoV2`
- 活动报名：`Activity/SignUp`、`Activity/ActivitySignUpWithSignInfo`
- 公共滑块：`Common/GetCaptchaVersion`、`Common/GetSlideSessionId`

**相关变更记录：**
- `docs/change-records/2026-08-13_FEATURE_PromotionCategory子类化及滑块验证码接口.md`
- `docs/change-records/2026-08-13_FEATURE_活动详情返回滑块开关及报名接口滑块验证.md`

---

## 一、整体流程

```
1. 进入活动详情页
   └─ GET Activity/GetActivityInfo 或 GetActivityInfoV2
      └─ 响应 Data.IsEnableSliderVerification (bool)
         ├─ false → 不展示滑块，直接走原报名流程
         └─ true  → 进入步骤 2

2. 准备滑块信息（仅 IsEnableSliderVerification=true 时）
   ├─ POST Common/GetSlideSessionId → 拿到 sessionId / appId / sceneId
   ├─ 客户端集成滑块 SDK，用户完成滑动 → 拿到 verifyToken
   └─ 报名时把 4 个字段一起传给后端

3. 提交报名
   └─ POST Activity/SignUp 或 ActivitySignUpWithSignInfo
      Body 携带 SlideVerifyToken / SlideSessionId / SlideAppId / SlideSceneId
```

> 后端在分类开启滑块时会自行调用 `getCaptchaVersion` 做降级判定。前端**无需**主动调用 `Common/GetCaptchaVersion`，只需按详情接口返回的 `IsEnableSliderVerification` 决定是否展示滑块即可。若后端降级（`slidecaptcha` 服务异常或返回版本 `1`），详情接口会直接返回 `IsEnableSliderVerification=false`，前端按 false 处理。

---

## 二、新增字段总览

### 2.1 活动详情响应（`GetActivityInfo` / `GetActivityInfoV2`）

**响应模型：** `ActivityModel`（`Mc.Mall.ClientApp.Service.ContractModel/Activity/ActivityModel.cs`）

| JSON 字段 | 类型 | 必出 | 说明 |
|-----------|------|------|------|
| `IsEnableSliderVerification` | bool | 是（bool 恒输出） | 分类级滑块验证开关。`true` 需展示滑块；`false`（含分类未开启、或后端降级）不展示 |

**取值规则（后端逻辑，前端仅需消费结果）：**
- 活动一级分类 `IsEnableSliderVerification=false` → 详情返回 `false`
- 分类开启 + `getCaptchaVersion` 返回非 `1` → 详情返回 `true`
- 分类开启 + `getCaptchaVersion` 返回 `1`（或服务异常默认 `1`） → 详情返回 `false`（降级）

### 2.2 报名入参（`SignUp` / `ActivitySignUpWithSignInfo`）

**请求模型：** `ActivitySignRequest`（`Mc.Mall.ClientApp.Service.ContractModel/Activity/ActivitySignInfoModel.cs`）

| JSON 字段 | 类型 | 必填条件 | 说明 |
|-----------|------|----------|------|
| `SlideVerifyToken` | string | 详情 `IsEnableSliderVerification=true` 时必填 | 滑块验证 token，客户端 SDK 完成滑动后获取 |
| `SlideSessionId` | string | 同上 | 滑块会话 ID，由 `Common/GetSlideSessionId` 返回 |
| `SlideAppId` | long | 同上 | 滑块应用 ID，由 `Common/GetSlideSessionId` 返回 |
| `SlideSceneId` | long | 同上 | 滑块场景 ID，由 `Common/GetSlideSessionId` 返回 |

**注意：**
- 仅当详情返回 `IsEnableSliderVerification=true` 时才传这 4 个字段。
- 详情返回 `false` 时（含降级），**不要**传滑块字段，后端会跳过滑块验证直接放行。
- 即使前端误传了滑块字段，后端在分类未开启或降级场景下也不会校验。

---

## 三、接口详情

### 3.1 活动详情（`Activity/GetActivityInfo` / `Activity/GetActivityInfoV2`）

**方法：** `POST`
**鉴权：** 可不登录（带 `UserToken` 时会解析 `UID` 用于个人维度字段）

#### 请求（`ActivityRequest`，节选）

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| `MallID` | long | 是 | 商场ID |
| `PromotionID` | long | 是 | 活动ID |
| `UserToken` | string | 否 | 用户 Token，登录态下传入 |

#### 响应（`ActivityResponse`，节选 `Data`）

```json
{
  "m": 1,
  "e": "成功",
  "d": {
    "ID": 88001,
    "Name": "夏日积分秒杀季",
    "IsShowAntiBrushing": true,
    "CodeImage": "data:image/png;base64,...",
    "ImageKeyword": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
    "IsEnableSliderVerification": true
  }
}
```

> `IsEnableSliderVerification` 与既有图形验证码（`IsShowAntiBrushing` / `CodeImage` / `ImageKeyword`）是**两套并行**的防刷机制。两者可同时为 true，前端需同时处理。

---

### 3.2 获取滑块会话 ID（`Common/GetSlideSessionId`）

**方法：** `POST`
**鉴权：** 需登录（`[CheckUserToken]`）

#### 请求（`GetSlideSessionIdRequest`）

`ip` 由服务端从客户端真实 IP 注入（取 `X-Forwarded-For` / `X-Real-IP` / `CF-Connecting-IP` / `RemoteIpAddress`），前端**不要传**，传了也会被服务端覆盖。`clientVersion` 可选，不传时由服务端置空。其余字段由客户端传入。

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| `ip` | string | 否（服务端注入） | 客户端 IP，前端传了也会被服务端覆盖 |
| `userAgent` | string | 是 | 用户代理 |
| `clientType` | string | 是 | 客户端类型：`android` / `ios` / `pc` / `wxapp` / `m` |
| `clientVersion` | string | 否 | 客户端版本，不传时由服务端置空 |
| `uuid` | string | 否 | iOS 传 openudid、Android 传 androidid，其余平台传空字符串 |
| `fingerPrint` | string | 否 | iOS/Android 从 SDK 获取，其余平台传空字符串 |

> 字段定义见 `source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service/Proxy/GetSlideSessionIdRequest.cs`。服务端注入逻辑见 `CommonController.GetSlideSessionId` + `GetClientRealIpAddress`。

#### 请求示例（不传 `clientVersion`）

```json
{
  "userAgent": "Mozilla/5.0",
  "clientType": "ios",
  "uuid": "xxxx-openudid-xxxx",
  "fingerPrint": "xxxx-fp-xxxx"
}
```

#### 请求示例（传 `clientVersion`）

```json
{
  "userAgent": "Mozilla/5.0",
  "clientType": "ios",
  "clientVersion": "1.0.0",
  "uuid": "xxxx-openudid-xxxx",
  "fingerPrint": "xxxx-fp-xxxx"
}
```

#### 响应（`GetSlideSessionIdResponse : ResponseModel<SlideSessionModel>`）

```json
{
  "m": 1,
  "e": "成功",
  "d": {
    "appId": 10001,
    "sceneId": 20001,
    "code": "0000",
    "sessionId": "xxxx-session-id-xxxx"
  }
}
```

| 字段 | 类型 | 说明 |
|------|------|------|
| `appId` | long | 滑块应用 ID，报名时回传为 `SlideAppId` |
| `sceneId` | long | 滑块场景 ID，报名时回传为 `SlideSceneId` |
| `code` | string | `"0000"` 通过、`"0001"` 拒绝、`"0002"` 内部错误、`"0003"` 需补充验证 |
| `sessionId` | string | 滑块会话 ID，报名时回传为 `SlideSessionId` |

> `code != "0000"` 时不应继续走报名流程；`code == "0003"` 表示需补充验证，由 SDK 侧处理。

---

### 3.3 滑块 SDK 集成（客户端侧）

前端集成滑块 SDK 后，传入 `sessionId` / `appId` / `sceneId` 拉起滑块组件，用户完成滑动后 SDK 会回调返回 `verifyToken`。该 token 即报名入参的 `SlideVerifyToken`。

> SDK 集成方式详见滑块服务方提供的客户端文档。本仓库不维护 SDK 本身。

---

### 3.4 活动报名（`Activity/SignUp` / `Activity/ActivitySignUpWithSignInfo`）

**方法：** `POST`
**鉴权：** 需登录（`[CheckUserToken]`）

两个接口入参模型相同（`ActivitySignRequest`），区别是 `ActivitySignUpWithSignInfo` 用于"填写报名信息"流程，`SignUp` 用于"无需填写报名信息"流程。滑块字段在两者上行为一致。

#### 请求（`ActivitySignRequest`，仅列出滑块相关字段）

| 字段 | 类型 | 必填条件 | 说明 |
|------|------|----------|------|
| `MallID` | long | 是 | 商场ID |
| `PromotionID` | long | 是 | 活动ID |
| `SessionID` | string | 多场次必填 | 场次ID |
| `ImageKeyword` | string | `IsShowAntiBrushing=true` 时必填 | 图形验证码 GUID（既有防刷流程，与滑块并行） |
| `InputCode` | string | `IsShowAntiBrushing=true` 时必填 | 用户输入的图形验证码 |
| `SlideVerifyToken` | string | `IsEnableSliderVerification=true` 时必填 | 滑块 token |
| `SlideSessionId` | string | 同上 | 滑块会话 ID |
| `SlideAppId` | long | 同上 | 滑块应用 ID |
| `SlideSceneId` | long | 同上 | 滑块场景 ID |

#### 请求示例（`IsEnableSliderVerification=true` 且 `IsShowAntiBrushing=true`）

```json
{
  "MallID": 1001,
  "PromotionID": 88001,
  "SessionID": "10001",
  "ImageKeyword": "graphic-code-guid",
  "InputCode": "ABCD",
  "SlideVerifyToken": "slide-verify-token-from-sdk",
  "SlideSessionId": "slide-session-id",
  "SlideAppId": 10001,
  "SlideSceneId": 20001
}
```

#### 响应（`ActivitySubmitSignInfoResponse`）

与原报名接口结构一致，无新增字段。滑块验证失败时返回：

```json
{
  "m": <GraphicVcodeIsError 的 Code 值>,
  "e": "滑块验证失败"
}
```

#### 报名失败场景（滑块相关）

| 触发条件 | 响应 Code | 响应 Message | Redis 库存 |
|----------|-----------|--------------|-----------|
| `IsEnableSliderVerification=true` 且 `getCaptchaVersion` 返回非 `1`，但缺 `SlideVerifyToken` 或 `SlideSessionId` | `GraphicVcodeIsError` | "滑块验证失败" | 已回滚 |
| 同上场景 + 错误 token（`verifySlideToken` 返回非 `"0000"`） | `GraphicVcodeIsError` | "滑块验证失败" | 已回滚 |
| 同上场景 + `verifySlideToken` 服务异常（catch） | `GraphicVcodeIsError` | "滑块验证失败" | 已回滚 |

> 后端降级场景（`getCaptchaVersion` 返回 `1` 或服务异常默认 `1`）下，报名接口会**跳过滑块验证**直接放行，前端不传滑块字段也可报名成功。

---

## 四、前端接入步骤

### 4.1 详情页

1. 调用 `GetActivityInfo` 或 `GetActivityInfoV2` 拿到 `Data.IsEnableSliderVerification`。
2. 若 `true`：在报名按钮上方/报名表单中预留滑块验证区域。
3. 若 `false`：不展示滑块，按原报名流程处理。
4. 若 `IsShowAntiBrushing=true`（图形验证码防刷），按既有逻辑处理 `CodeImage` / `ImageKeyword` / `InputCode`，与滑块互不影响。

### 4.2 报名页（`IsEnableSliderVerification=true` 时）

1. 用户点击"报名"按钮后，先调用 `Common/GetSlideSessionId` 拿到 `sessionId` / `appId` / `sceneId`。
   - 若 `code != "0000"`，提示用户并阻止报名。
2. 用拿到的 `sessionId` 等参数拉起滑块 SDK，等待用户完成滑动。
   - SDK 回调成功后获得 `verifyToken`。
   - SDK 回调失败 / 用户取消，提示并阻止报名。
3. 调用 `Activity/SignUp` 或 `Activity/ActivitySignUpWithSignInfo`，请求体携带：
   - 原报名必填字段（`MallID` / `PromotionID` / `SessionID` 等）
   - 图形验证码字段（若 `IsShowAntiBrushing=true`）
   - 滑块 4 字段：`SlideVerifyToken` / `SlideSessionId` / `SlideAppId` / `SlideSceneId`
4. 响应 `Code != Success` 时按 `Message` 提示；滑块相关失败统一展示"滑块验证失败"并引导用户重试（重新走步骤 1）。

### 4.3 报名页（`IsEnableSliderVerification=false` 时）

- 按原报名流程提交，**不要**传滑块 4 字段。

---

## 五、常见问题

### 5.1 为什么详情返回 `IsEnableSliderVerification=false`，但分类配置明明开启了滑块？

后端在分类开启滑块时会调用 `getCaptchaVersion` 做降级判定。若返回版本 `1` 或 `slidecaptcha` 服务异常（默认返回 `1`），详情会自动置为 `false`。这是预期行为，前端按 `false` 处理即可，不展示滑块。

### 5.2 报名接口会不会出现"详情返回 false 但报名仍要求滑块"的情况？

不会。报名接口同样会调用 `getCaptchaVersion` 做降级判定，返回 `1` 时跳过滑块验证。两端降级语义一致。

### 5.3 `SlideAppId` / `SlideSceneId` 从哪里取？

从 `Common/GetSlideSessionId` 响应的 `appId` / `sceneId` 取，回传给报名接口。不要在前端硬编码。

### 5.4 滑块与图形验证码（`IsShowAntiBrushing`）是什么关系？

两套并行的防刷机制：
- `IsShowAntiBrushing`（既有）：图形验证码，字段 `ImageKeyword` / `InputCode` / `CodeImage`。
- `IsEnableSliderVerification`（新增）：滑块验证码，字段 `SlideVerifyToken` / `SlideSessionId` / `SlideAppId` / `SlideSceneId`。

两者可同时为 `true`，前端需同时处理两套验证字段；也可只开其一；也可都关闭。

### 5.5 滑块验证失败后能重试吗？

可以。响应 `Message="滑块验证失败"` 时，Redis 库存已回滚，用户可重新走"获取 sessionId → 完成滑动 → 报名"流程。

### 5.6 `GetSlideSessionId` 的 `ip` 要传吗？

不要传。服务端会从 `HttpContext`（`X-Forwarded-For` → `X-Real-IP` → `CF-Connecting-IP` → `RemoteIpAddress`）取真实 IP 注入到 `request.Ip`，前端传了也会被覆盖。`clientVersion` 也非必传，不传时由服务端置空。

---

## 六、相关文件

| 类型 | 路径 |
|------|------|
| 详情响应模型 | `source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service.ContractModel/Activity/ActivityModel.cs` |
| 报名入参模型 | `source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service.ContractModel/Activity/ActivitySignInfoModel.cs` |
| 业务服务 | `source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service/ActivityService.cs` |
| 滑块代理客户端 | `source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service/Proxy/SlideCaptchaClient.cs` |
| 公共控制器 | `source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.API.HostCore/Controllers/CommonController.cs` |
| 活动控制器 | `source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.API.HostCore/Controllers/ActivityController.cs` |
| 服务配置 | `source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.API.HostCore/Config/ServiceConfig.cs` |
