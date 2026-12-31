# Ticket 登录页开发上下文

## 一、需求背景

联投PAAS项目需要一个独立的 Ticket 登录空白页，用于**第三方小程序跳转**场景。第三方小程序跳转到当前小程序时携带 `ticket` 参数，空白页负责获取必要的登录凭证并调用 Ticket 登录接口完成登录。

**核心要点**：
- 这是联投PAAS的**定制页面**，标准版不包含此页面
- 登录成功后的返回数据和处理逻辑完全参考现有 `identity.js` 登录方式
- 仅多了一个 Ticket 参数，其他逻辑与标准登录一致

---

## 二、页面信息

- **页面路径**：`pages/identity/ticketAuth`
- **页面文件**：
  - `ticketAuth.js` — 核心逻辑
  - `ticketAuth.json` — 页面配置
  - `ticketAuth.wxml` — 页面模板（空白页，仅显示"登录中..."或错误信息）
  - `ticketAuth.wxss` — 页面样式

---

## 三、Ticket 登录接口

- **接口地址**：`api/user/MallCard/GetUserByTicket`
- **请求参数**（首字母大写）：

| 参数        | 说明                       | 来源         | 参数        | 说明                       | 来源         | 参数        | 说明                       | 来源         | 参数        | 说明                       | 来源         | 参数        | 说明                       | 来源 th 授权码    | 参数 中间页回传 `options.authcode`          |
| `MallID`    | 商场 ID        | `MallID`    | 商场 ID        | `MallID`    | 商场 ID        | `MallID`    | 商场 ID  | `MallID`    | 商场 ID        | `MallID`    | 商场 ID        Code`| 微信临时 code       | `MallID`    | 商场 ID        | `               |
| `MiniOpenID`| 小程序 OpenID              | `getMiniOpenIdSync()` → `_mnp_openid`     |
| `LightUID`  | 轻量用户 ID                | `getCookie('_light_uid')`             | `LightUID`  | 轻量用户与标准登录接口一致，包含 token、userId、mpOpenId、unionId、lightUid、mobile 等

---

## 四、完整登录流程

```
第三方小程序跳转
  → /pages/identity/ticketAuth?ticket=xxx&redirectUrl=xxx
     │
     ├── 有 authcode 参数（从H5中间页回来）？
     │     └── YES → startTicketLogin()
     │
     └── NO → tryAutoOrRedirect()
               │
               ├── 静默登录 api/passport/wx/mp/login
               │     ├── 成功 → setUserCookie → startTicketLogin()
               │     └── 失败 → 跳转 H5 中间页获取公众号 authCode
               │                  → getopenid 中间页
               │                  → 公众号 OAuth
               │                  → 带 authcode ��到 ticketAuth 页
               │                  → startTicketLogin()
               │
               └── startTicketLogin()
                     ├── 1. getMiniOpenIdSync() 获取 miniOpenId
                     ├── 2. getCookie('_light_uid') 获取 lightUid
                     ├── 3. wx.login() 获取 code
                     ├── 4. 调用 api/user/MallCard/GetUserByTicket
                     │
                     ├── 成功 → setUserCookie(res)
                     │          → getMallCardForMember()
                     │          → 跳转 redirectUrl
                     │
                     └── 失败 → 显示错误信息 → 2秒后跳首页
```

---

## 五、关键参数获取链路

### 5.1 authCode（公众号 OAuth 授权码）

1. 进入页面无 authcode → 先尝试静默登录
2. 静默登录失败 → 跳转 H5 中间页 `{domain}/v/view/getopenid?mid={mallId}&callbackUrl=...`
3. H5 中间页触发公众号网页授权 OAuth 2.0
4. 微信回调 → H5 获取授权码 → 302 重定向回 ticketAuth 页面
5. ticketAuth onLoad → `options.authcode` → `wxOpenCode`

### 5.2 miniOpenId（小程序 OpenID）

- 通过 `getMiniOpenIdSync()` 获取（`utils/app/basicData.js`）
- 内部调用 `identitys/GetWxMiniOpenID` 接口
- 获取后存入缓存 `_mnp_openid`

### 5.3 lightUid（轻量用户标识）

- 从缓存 `getCookie('_light_uid')` 读取
- 从缓存 `getCookie('_light_uid')` 读取
sicDat��独获取
- 用途：未登录用户唯一标识

---

## 六、依赖文件

ticketAuth.js 中 require 的路径基于构建后的 dist 目录结构：

| 引用路径                          | 实际文件                       | 说明                        |
| --------------------------------- | ------------------------------ | --------------------------- |
| `../../utils/config/api.js`       | `utils/config/api.js`          | 接口地址常量定义            |
| `../../utils/common.js`           | `utils/common.js`              | 通用工具（登录、缓存、跳转）|
| `../../utils/config/site.js`      | `utils/config/site.js`         | Cookie Key 常量定义         |
| `../../utils/app/basicData.js`    | `utils/app/basicData.js`       | miniOpenId 获取             |

这些都是主项目 `Mallcoo.Weapp.Mall` 中的基础模块，构建后会在 dist 中就位，require 路径无需修改。

---

## 七、与标准登录的差异对比

| 对比项     | 标准登录 (identity.js)           | Ticket 登录 (ticketAuth.js)              |
| ---------- | -------------------------------- | ---------------------------------------- |
| 入口       | 内部跳转/路由拦截                | 第三方小程序跳转，携带 ticket            |
| 触发方式   | 自动/用户交互（手机号/验证码）   | 全自动（空白页无交互）                   |
| 登录接口   | `api/passport/wx/mp/login` 等    | `api/user/MallCard/GetUserByTicket`      |
| 特殊参数   | encryptedData/iv/smsCode 等      | Ticket                                   |
| 登录后逻辑 | 开卡/绑卡/协议确认/手机号绑定    | 仅 getMallCardForMember → 跳转           |
| 页面 UI    |�整登录界面                     | 空白页（"登录中..."）                    |

---

## 八、后续开发注意事项

1. **接口地址**已确认为 `api/user/MallCard/GetUserByTicket`，参数名首字母大写
2. **app.json 注册**：需要在目标项目的 app.json 中添加 `"pages/identity/ticketAuth"` 路由
3. **getOpenUrl() 中的回调地址**：`callbackUrl = /pages/identity/ticketAuth?ticket=...&redirectUrl=...`，确保路径与实际注册路径一致
4. **错误处理**：登录失败后显示错误信息 2 秒，然后自动跳转首页
5. **redirectUrl**：跳转来源可通过此参数��定登录成功后的目标页，默认为首页
6. 参考文档 `docs/login-system-guide.md` 了解完整的登录体系、缓存机制和接口清单
