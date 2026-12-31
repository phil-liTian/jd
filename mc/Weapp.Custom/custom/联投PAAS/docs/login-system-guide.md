# 小程序登录体系开发参考文档

## 一、缓存字段总览

登录成功后，通过 `setUserCookie()` 写入以下 6 个字段到本地缓存（`wx.setStorageSync`），默认有效期 **30 天**。

| Cookie Key     | 常量名                          | 说明                                    | 数据来源                                         |
| -------------- | ------------------------------- | --------------------------------------- | ------------------------------------------------ |
| `_token`       | `Cookie_TokenName`              | 用户令牌，格式：`{token},{projectType}` | 后端接口返回 `res.d.token` + `res.d.projectType` |
| `_uid`         | `Cookie_UidName`                | 用户 ID                                 | 后端接口返回 `res.d.userId`                      |
| `_mnp_openid`  | `Cookie_MiniProgramOpenIDName`  | 小程序 OpenID                           | 后端接口返回 `res.d.mpOpenId`                    |
| `_mnp_unionid` | `Cookie_MiniProgramUnionIDName` | 微信 UnionID                            | 后端接口返回 `res.d.unionId`                     |
| `_light_uid`   | `Cookie_LightUID`               | 轻量用户 ID（未登录标识）               | 后端接口返回 `res.d.lightUid`                    |
| `_mobile`      | `Cookie_Mobile`                 | 手机号                                  | 后端接口返回 `res.d.mobile`                      |

> **重要**：所有 6 个字段均由**后端接口返回**，小程序端不直接从微信获取任何缓存数据。小程序端仅提供 `wx.login` 的 code 和手机号授权的 `encryptedData` 等原始凭证给后端。

### 缓存存储格式

```
encodeURIComponent(value) + '|' + 过期时间戳 + '|' + path + '|' + domain
```

- 工具方法位于 `utils/util/util.js`
- `setCookie(key, value, exp)` — 写入，exp 以天为单位，默认 30 天
- `getCookie(key)` — 读取并校验过期
- `getcode(callback)` — 封装 `wx.login` 获取临时 code

---

## 二、登录方式与接口

### 2.1 自动静默登录 — `autoAuth()`

- **触发时机**：进入登录页时自动执行（无 authcode 参数时 / 有 authcode + wxAppid 时）
- **接口**：`POST {domain}api/passport/wx/mp/login`
- **参数**：

| 参数         | 说明                        | 来源                         |
| ------------ | --------------------------- | ---------------------------- |
| `mallId`     | 商场 ID                     | `getApp().globalData.mallId` |
| `mpAppId`    | 小程序 AppID                | `getApp().globalData.appId`  |
| `mpAuthCode` | 微信临时 code               | `wx.login()`                 |
| `authCode`   | 公众号 OAuth 授权码（可选） | URL 参数 `options.authcode`  |
| `appId`      | 公众号 AppID（可选）        | URL 参数 `options.wxAppid`   |

- **成功**：`setUserCookie(res)` → 检查是否有手机号 → 开卡判断
- **失败**：跳转 H5 中间页获取公众号 OpenID

### 2.2 微信手机号快捷登录 — `authLogin()`

- **触发时机**：用户点击「快捷登录」授权手机号
- **接口**：`POST {domain}api/passport/wx/mp/loginByEncrypt`
- **参数**：

| 参数                    | 说明                | 来源                      |
| ----------------------- | ------------------- | ------------------------- |
| `authCode`              | 公众号 OAuth 授权码 | `this.data.wxOpenCode`    |
| `code`                  | 手机号授权的 code   | `getPhoneNumber` 事件     |
| `encryptedData`         | 加密手机号数据      | `getPhoneNumber` 事件     |
| `iv`                    | 加密向量            | `getPhoneNumber` 事件     |
| `mallId`                | 商场 ID             | globalData                |
| `mpAppId`               | 小程序 AppID        | globalData                |
| `mpAuthCode`            | 微信临时 code       | `wx.login()`              |
| `lightUid`              | 轻量用户 ID         | `getCookie('_light_uid')` |
| `businessSourceId/Data` | 业务来源            | 页面参数                  |
| `scene`                 | 场景值              | 固定为 1                  |

- **成功**：`setUserCookie(res)` → 确认协议 → 开卡判断

### 2.3 短信验证码登录 — `smsLogin()`

- **触发时机**：用户输入手机号 + 验证码，点击登录
- **接口**：`POST {domain}api/passport/wx/mp/loginByMobile`
- **参数**：

| 参数                                | 说明                | 来源                      |
| ----------------------------------- | ------------------- | ------------------------- |
| `authCode`                          | 公众号 OAuth 授权码 | `this.data.wxOpenCode`    |
| `countryCode`                       | 国际区号            | 用户选择，默认 86         |
| `mobile`                            | 手机号              | 用户输入                  |
| `smsCode`                           | 短信验证码          | 用户输入                  |
| `smsType`                           | 验证码类型          | 固定为 1                  |
| `lightUid`                          | 轻量用户 ID         | `getCookie('_light_uid')` |
| `mallId` / `mpAppId` / `mpAuthCode` | 同上                | 同上                      |

- **发送验证码接口**：`POST {ApiRootUrl_User}User/GetCode`

### 2.4 集团版登录 — `groupAuth()`

- **触发条件**：`isGroup === true` 且用户已登录（有 token），同时携带 authcode
- **接口**：`POST {domain}api/passport/wx/mp/loginAndBind`
- **参数**：

| 参数                                | 说明                |
| ----------------------------------- | ------------------- |
| `authCode`                          | 公众号 OAuth 授权码 |
| `mallId` / `mpAppId` / `mpAuthCode` | 同上                |

- **成功**：`setUserCookie(res)` → 检查手机号 → 开卡判断

### 2.5 Ticket 登录（第三方小程序跳转）— `ticketAuth.js`

- **触发时机**：第三方小程序跳转到 `/pages/identity/ticketAuth?ticket=xxx`
- **接口**：`POST {domain}api/passport/wx/mp/loginByTicket`（待替换为实际地址）
- **参数**：

| 参数         | 说明                | 来源                                  |
| ------------ | ------------------- | ------------------------------------- |
| `ticket`     | 第三方传入的票据    | URL 参数 `options.ticket`             |
| `authCode`   | 公众号 OAuth 授权码 | H5 中间页回传                         |
| `mallId`     | 商场 ID             | globalData                            |
| `mpAppId`    | 小程序 AppID        | globalData                            |
| `mpAuthCode` | 微信临时 code       | `wx.login()`                          |
| `miniOpenId` | 小程序 OpenID       | `getMiniOpenIdSync()` → `_mnp_openid` |
| `lightUid`   | 轻量用户 ID         | `getCookie('_light_uid')`             |

- **流程**：进入空白页 → 无 authcode 先静默登录/跳 H5 中间页 → 有 authcode 后获取 miniOpenId + lightUid → 调接口 → `setUserCookie(res)` → 跳转
- **成功**：`setUserCookie(res)` → `getMallCardForMember()` → 跳转 redirectUrl
- **失败**：显示错误信息，2 秒后跳首页

### 2.6 页面级自动登录 — `auth.js`

- **触发时机**：每个使用 `iMaster` 的页面初始化时自动执行
- **接口**：同 `api/passport/wx/mp/login`
- **逻辑**：检查 token → 有则跳过 → 无则调用 login → 失败时写入 `_mnp_openid` 和 `_light_uid`（错误码 328/334）

---

## 三、关键字段获取链路

### 3.1 authCode（公众号 OAuth 授权码）

```
自动登录失败
  ↓
跳转 H5 中间页: {domain}/v/view/getopenid?mid={mallId}&callbackUrl={identity页地址}
  ↓
H5 页面触发公众号网页授权 OAuth 2.0
  ↓
微信回调 → H5 获取授权码
  ↓
302 重定向回小程序页面: callbackUrl?authcode=xxx&wxAppid=xxx
  ↓
identity.js onLoad → options.authcode → wxOpenCode
```

**作用**：关联公众号 OpenID，实现跨平台（小程序 + 公众号 H5）用户统一。

### 3.2 miniOpenId（小程序 OpenID）

**路径一：独立获取（basicData.js）**

```
应用启动 → buildBasicData()
  ↓
wx.login() → code
  ↓
POST identitys/GetWxMiniOpenID { MallId, MpAppId, MpAuthCode: code }
  ↓
后端用 code 向微信换取 session_key + openid
  ↓
返回 WxMiniOpenId / WxMiniUnionId → setCookie('_mnp_openid') / setCookie('_mnp_unionid')
```

**路径二：登录接口顺带返回**

```
任何登录接口成功 → res.d.mpOpenId → setUserCookie() → setCookie('_mnp_openid')
```

### 3.3 lightUid（轻量用户标识）

**用途**：未登录用户的唯一标识，用于埋点、行为追踪等场景。

**页面白名单**：仅在路径包含 `park`、`mallcoopay`、`user` 的页面触发获取。

```
页面命中白名单
  ↓
检查 _light_uid 缓存 → 有则直接返回
  ↓
检查 _mnp_openid 前置依赖 → 无则先获取 miniOpenId
  ↓
wx.login() → code
  ↓
POST api/passport/wx/mp/getLightUid { MallId, MpAppId, MpAuthCode: code }
  ↓
返回 LightUID → setCookie('_light_uid')
```

**路径二：登录接口顺带返回**

- 登录成功：`res.d.lightUid` → `setUserCookie()`
- 登录失败（328/334）：`auth.js` 中也会写入 `res.d.lightUid`

---

## 四、登录流程图

```
用户进入登录页 (identity.js onLoad)
          │
          ├── 有 authcode 参数？
          │       │
          │       ├── YES ──┬── isGroup && isLogin → groupAuth()
          │       │         │                         ↓ api/passport/wx/mp/loginAndBind
          │       │         │
          │       │         └── 有 wxAppid → autoAuth({authCode, appId})
          │       │                           ↓ api/passport/wx/mp/login
          │       │
          │       └── NO ────→ autoAuth() (无参数静默登录)
          │                      ↓ api/passport/wx/mp/login
          │
          ├── 登录成功 ──→ setUserCookie(res)
          │                  ↓
          │               有手机号？──→ getMallCardForMember()
          │                  │            ↓
          │                  │册即开卡？ → openOrBindCard()
          │                  │            ↓
          │                  │         跳转成功页/返回原页面
          │                  │
          │                  └── 无手机号 → 跳转绑定手机号页
          │
          └── 登录失败 ──→ 跳转 H5 中间页 (getopenid)
                            ↓
                         公众号 OAuth
                            ↓
                         带 authcode 回到 identity 页
                            ↓
                         显示登录界面
                            ├── 微信快捷登录 → authLogin()
                            │                   ↓ api/passport/wx/mp/loginByEncrypt
                            └── 短信验证码登录 → smsLogin()
                                                ↓ api/passport/wx/mp/loginByMobile
```

---

## 五、接口清单速查

| 用途                | 接口地址                                             | 触发方法                           |
| ------------------- | ---------------------------------------------------- | ---------------------------------- |
| 自动静默登录        | `api/passport/wx/mp/login`                           | `autoAuth()` / `auth.js login()`   |
| 微信手机号快捷登录  | `api/passport/wx/mp/loginByEncrypt`                  | `authLogin()`                      |
| 短信验证码登录      | `api/passport/wx/mp/loginByMobile`                   | `smsLogin()`                       |
| 集团版登录绑定      | `api/passport/wx/mp/loginAndBind`                    | `groupAuth()`                      |
| Ticket 登录(第三方) | `api/passport/wx/mp/loginByTicket`                   | `ticketAuth.js startTicketLogin()` |
| 获取小程序 OpenID   | `identitys/GetWxMiniOpenID`                          | `basicData.getMiniOpenId()`        |
| 获取轻量用户 ID     | `api/passport/wx/mp/getLightUid`                     | `lightUser.getLigthUIDSync()`      |
| 发送短信验证码      | `{ApiRootUrl_User}User/GetCode`                      | `sendMessage()`                    |
| 开卡/绑卡           | `{UserOpenOrBindCard}`                               | `openOrBindCard()`                 |
| 获取会员卡信息      | `{UserGetMallCardForMember}`                         | `getMallCardForMember()`           |
| 获取商场开卡配置    | `{UserGetMallCardSetting}`                           | `getMallCardSetting()`             |
| 确认用户协议        | `{ApiRootUrl_User}Agreement/NewUserAgreementConfirm` | `acceptCurrentAgreement()`         |

---

## 六、常用 API 使用示例

### 判断是否已登录

```javascript
const common = require('utils/common.js')
if (common.isLogin()) {
  // 已登录
}
```

### 获取当前用户 Token

```javascript
const token = common.getAuthToken() // 返回 _token 的值
```

### 获取当前用户 UID

```javascript
const uid = common.getUid() // 返回 _uid 的值
```

### 获取任意 Cookie

```javascript
const common = require('utils/common.js')
const openId = common.getCookie('_mnp_openid')
const lightUid = common.getCookie('_light_uid')
```

### 获取微信临时 Code

```javascript
common.getcode(function(code) {
  // code 用于传给后端接口
})
```

### 清除登录态

```javascript
common.removeUserCookie() // 清除所有用户相关缓存
```

---

## 七、关键文件索引

| 文件                           | 职责                                                              |
| ------------------------------ | ----------------------------------------------------------------- |
| `pages/identity/identity.js`   | 登录页核心逻辑（4 种登录方式、开卡、协议）                        |
| `pages/identity/ticketAuth.js` | Ticket 登录空白页（第三方小程序跳转入口）                         |
| `utils/auth/auth.js`           | 页面级自动静默登录                                                |
| `utils/util/netUtil.js`        | `setUserCookie` / `removeUserCookie` / `getAuthToken` / `isLogin` |
| `utils/util/util.js`           | `setCookie` / `getCookie` / `getcode` 底层工具                    |
| `utils/config/site.js`         | Cookie Key 常量定义                                               |
| `utils/app/basicData.js`       | 应用启动获取 miniOpenId                                           |
| `utils/userInfo/lightUser.js`  | 轻量用户 lightUid 获取                                            |
| `utils/route/route.js`         | 统一页面跳转、H5 webview 打开                                     |

---

## 八、注意事项

1. **所有登录接口都需要 `mpAuthCode`**（`wx.login` 的 code），且 code 是一次性的，每次调接口前需重新获取
2. **authCode 是公众号 OAuth 授权码**，非小程序的 code，来源是 H5 中间页回传
3. **lightUid 有页面白名单限制**，仅 park/mallcoopay/user 路径的页面会触发获取
4. **开卡流程**在登录成功后自动触发，会覆盖写入 `_token` 和 `_uid`
5. **错误码 328/334** 表示登录失败但会写入 `_mnp_openid` 和 `_light_uid`，不会清空
6. **图形验证码**有两种：自研（type=1）和京东滑块（type=2），由商场配置决定
