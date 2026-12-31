# oauth(插件授权) 接口调用清单

> 本文档整理 `views/oauth/` 模块下所有页面调用的后端接口，用于接口维护与知识检索。所有接口均通过 `common.invokeAPI` 调用，请求域名为 `getApp().globalData.domain`。模块用于第三方小程序插件接入 mallcoo 时的用户授权与会员卡校验。

## 模块概览
- `pluginOauth`：插件授权页（第三方小程序通过 `requirePlugin` 获取 OAppID/OPublicKey/OIsMember 后进入，判断用户是否已授权，未授权则展示授权弹窗，已授权或授权完成后携带 ticket 跳回第三方小程序）（有接口调用）

## API 根路径约定
- `api.ApiRootUrl_LiteApp` → `getApp().globalData.domain + 'a/liteapp/api/'`，轻应用授权相关接口（OAuth/CheckIsUserAuthored、OAuth/GetTicket）
- `api.ApiRootUrl_Home` → `getApp().globalData.domain + 'api/home/'`，商场信息接口（mall/get）
- `api.ApiRootUrl_User` → `getApp().globalData.domain + 'api/user/'`，用户与会员卡接口（user/GetMallCardForMember）
- `a/user/<mid>/pluginOauth` → H5 授权页路由前缀，未开卡时跳转 `a/user/<mid>/obc` 完成开卡后回到本页
- `requirePlugin(appId).OAppID/OPublicKey/OIsMember` → 通过小程序插件能力从宿主小程序获取授权配置，写入 cookie 供后续接口使用

---

## api/user/user/GetMallCardForMember
- **调用文件**：`views/oauth/pluginOauth.js`
- **调用方法**：`GetMallCardForMember`
- **所属模块**：插件授权-会员卡校验
- **触发时机**：进入授权页 `onLoad` 时，若用户已登录（`common.getAuthToken()` 为真）且 `isMember == 1`（第三方插件要求会员身份）且存在 UID 时调用
- **请求参数**：
  - `MallID`(string, 商场ID，来自 `getApp().globalData.mallId`)
  - `UserID`(string, 用户ID，来自 `common.getCookie(siteCommon.Cookie_UidName)`)
- **关键字段**：`SyncState`
- **业务用途**：根据 UID 获取当前商场的会员卡，依据 `SyncState` 判断会员卡同步状态：`0` 或 `3` 表示未开卡或同步异常，跳转 H5 开卡页 `a/user/<mid>/obc` 完成开卡后回到本页（`redirectUrl` 携带本页 URL）；其余状态继续后续授权流程；失败时 toast 提示 `err.e`。

---

## a/liteapp/api/Oauth/CheckIsUserAuthored
- **调用文件**：`views/oauth/pluginOauth.js`
- **调用方法**：`isAuthorize`
- **所属模块**：插件授权-授权状态校验
- **触发时机**：进入授权页 `onLoad` 时，已登录用户在调用 `GetMallCardForMember` 之后并行调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `AppID`(string, 第三方插件 AppID，来自 `common.getCookie('pluginOauth_appid')`)
  - `PublicKey`(string, 第三方插件公钥，来自 `common.getCookie('pluginOauth_publicKey')`)
- **关键字段**：`Ticket`、`DevName`、`DevLogo`
- **业务用途**：校验当前用户是否已对第三方插件授权，已授权时返回 `Ticket` 与开发者信息（`DevName`/`DevLogo` 用于授权页展示开发者标识，缺省时回退到商场名称与商场 Logo）。若 `Ticket` 存在则直接调用 `backThirdMiniProgram` 携带 ticket 跳回第三方小程序；否则展示「信息授权」弹窗等待用户确认。失败时也展示授权弹窗。

---

## a/liteapp/api/OAuth/GetTicket
- **调用文件**：`views/oauth/pluginOauth.js`
- **调用方法**：`oauthConfirm`
- **所属模块**：插件授权-同意授权
- **触发时机**：用户在授权弹窗中点击「同意授权并继续」按钮，且当前 `oauthTicket` 为空（即未授权）时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `AppID`(string, 第三方插件 AppID)
  - `PublicKey`(string, 第三方插件公钥)
- **关键字段**：`Ticket`
- **业务用途**：为当前用户对第三方插件生成授权 ticket，成功时将 `Ticket` 写入 cookie（`pluginOauth_Ticket`），更新页面状态切换到「继续」步骤（`step: 2`），toast「您已授权完成」等待用户点击「继续」按钮跳回第三方小程序；失败时 toast 提示 `err.e`。若进入 `oauthConfirm` 时已存在 `oauthTicket` 则跳过本接口直接跳回。

---

## api/home/mall/get
- **调用文件**：`views/oauth/pluginOauth.js`
- **调用方法**：`getMall`
- **所属模块**：插件授权-商场信息
- **触发时机**：进入授权页 `onLoad` 时，已登录用户与 `GetMallCardForMember`、`isAuthorize` 并行调用
- **请求参数**：
  - `ID`(string, 商场ID，来自 `getApp().globalData.mallId`)
- **关键字段**：`Name`、`Logo`
- **业务用途**：获取当前商场信息，将商场名称与商场 Logo 渲染于授权页（用于授权弹窗展示授权方标识），Logo 字段通过 `common.formatImgUrl` 格式化为 CDN 完整地址；失败时 `wx.showLoading` 展示 `err.e`。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | api/user/user/GetMallCardForMember | 插件授权-会员卡校验 | pluginOauth.js |
| 2 | a/liteapp/api/Oauth/CheckIsUserAuthored | 插件授权-授权状态校验 | pluginOauth.js |
| 3 | a/liteapp/api/OAuth/GetTicket | 插件授权-同意授权 | pluginOauth.js |
| 4 | api/home/mall/get | 插件授权-商场信息 | pluginOauth.js |

---

## 关键业务流程串联
### 流程1：第三方插件授权完整链路
1. 第三方小程序通过 `requirePlugin(appId)` 获取 `OAppID`/`OPublicKey`/`OIsMember` 配置，跳转 mallcoo 小程序本授权页 `pluginOauth`，URL 携带 `path`（回跳地址）与 `appId`（插件 appId）
2. 授权页 `onLoad` 时将插件配置写入 cookie，并判断登录态：未登录跳转登录页，已登录则并行调用 `user/GetMallCardForMember`（仅 `isMember == 1`）、`Oauth/CheckIsUserAuthored`、`mall/get`
3. `GetMallCardForMember` 校验会员卡同步状态：`SyncState` 为 `0` 或 `3` 时跳转 H5 开卡页 `a/user/<mid>/obc` 完成开卡后回到本页
4. `CheckIsUserAuthored` 校验授权状态：已授权（返回 `Ticket`）直接跳回第三方小程序携 `po_ticket` 参数；未授权展示授权弹窗（含商场与开发者信息）
5. 用户点击「同意授权并继续」→ 调用 `OAuth/GetTicket` 生成 ticket → 写入 cookie → 切换到「继续」步骤
6. 用户点击「继续」→ 通过 `wx.redirectTo` 跳回第三方小程序，URL 携带 `po_ticket` 参数
7. 用户点击「我不同意授权」→ `navigateBack` 返回上一页或跳转 `goRoutePage`
