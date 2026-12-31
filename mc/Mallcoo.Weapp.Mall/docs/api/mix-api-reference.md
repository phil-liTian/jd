# mix 模块接口调用参考

## 模块概览
mix 是混合业务模块，聚合了多个独立子业务页面。当前包含两个子模块：智能客服接入（aics）与领券中心（couponCenter）。前者负责将用户接入京东智能客服机器人 webview，后者是一套完整的领券中心页面。两套业务共 8 个后端接口调用。

## API 根路径约定
接口根路径常量定义于 `utils/config/api.js`。mix 模块涉及以下根路径：
- `ApiRootUrl_User` = domain + `api/user/`，用户与通用能力（图形验证码、用户卡信息）。
- `api/ics/`：智能客服业务前缀，直接拼接于 domain 后。
- `ApiRootUrl_Cougethub` = domain + `api/cougethub/`，领券中心业务前缀。

---

## 判断商场是否开通客服机器人
接口路径：`api/ics/plugin/isGranted`
所属子模块：aics 智能客服接入（`views/mix/aics/index/index.js`）
调用方法：`handleIcsURL()`
请求参数：
- `mallId`：商场 ID
- `appId`：应用 ID
业务用途：页面加载且用户已登录时调用，判断当前商场是否已购买并开通智能客服机器人插件。若已开通则继续获取机器人账号，否则中止接入流程。
关键字段：mallId、appId。

---

## 获取智能客服机器人账号
接口路径：`api/ics/account/getIcsAccount`
所属子模块：aics 智能客服接入（`views/mix/aics/index/index.js`）
调用方法：`getICSData()`
请求参数：
- `mallId`：商场 ID
- `appType`：应用类型，固定传 `'1'`
业务用途：确认商场已开通客服后调用，获取机器人服务状态与 webview 入口地址。
关键字段：status（机器人状态）、appType、robotUrl（机器人 webview 地址，后续拼接加密 token）。

---

## 获取用户与商场卡信息
接口路径：`ApiRootUrl_User` + `user/GetUserAndMallCard`
所属子模块：aics 智能客服接入（`views/mix/aics/index/index.js`）
调用方法：`getUserInfoData(url)`
请求参数：
- `MallId`：商场 ID
业务用途：拿到 robotUrl 后调用，获取用户昵称等信息，将用户身份信息经 RSA 加密生成 token 拼接到 robotUrl，最终由 webview 加载客服页面。RSA 加密由 `RsaEntry` 方法完成，使用 `secretConfig.JD_CS_TOKEN_RSA_KEY` 密钥，配合 `aics/rsa/jsentry.js` 与 `aics/rsa/base64.js` 工具实现。
关键字段：NickName、加密 token。

---

## 获取图形验证码
接口路径：`ApiRootUrl_User` + `GraphicVcode/Get`
所属子模块：couponCenter 领券中心（`views/mix/couponCenter/home/home.js`）
调用方法：`refreshCaptch()`
请求参数：
- `MallId`：商场 ID
- `type`：类型，固定传 `2`
- `Scene`：场景，固定传 `7`
- `width`：验证码宽度，`60`
- `Height`：验证码高度，`30`
业务用途：领券触发高级验证（openHighVerify）时调用，获取图形验证码供用户校验。
关键字段：Keyword（验证码关键字）、Image（验证码图片）。

---

## 获取领券中心配置
接口路径：`ApiRootUrl_Cougethub` + `advancesetting/get`
所属子模块：couponCenter 领券中心（`views/mix/couponCenter/home/home.js`）
调用方法：`getSet()`
请求参数：
- `mallId`：商场 ID
业务用途：页面加载时调用，获取领券中心页面级配置，用于渲染头图、页面标题与分享信息。
关键字段：indexPosterImg（首页海报）、projectName（项目名称）、shareTitle（分享标题）、sharePosterImg（分享海报）。

---

## 获取标签分类列表
接口路径：`ApiRootUrl_Cougethub` + `tag/getAll`
所属子模块：couponCenter 领券中心（`views/mix/couponCenter/home/home.js`）
调用方法：`getTagList()`
请求参数：
- `mallId`：商场 ID
- `pageIndex`：页码
- `pageSize`：每页数量
- `sortType`：排序方式
- `tagId`：标签 ID
- `cvrTypeList`：券类型列表
业务用途：页面加载时调用，获取领券中心的标签分类，用于顶部标签筛选导航。
关键字段：tagList（标签列表）。

---

## 获取券规则列表
接口路径：`ApiRootUrl_Cougethub` + `rule/getList`
所属子模块：couponCenter 领券中心（`views/mix/couponCenter/home/home.js`）
调用方法：`getList(first)`
请求参数：
- `mallId`：商场 ID
- `pageIndex`：页码
- `pageSize`：每页数量
- `sortType`：排序方式
- `tagId`：标签 ID
- `cvrTypeList`：券类型列表
业务用途：页面加载与切换标签、分页加载时调用，获取当前标签下的券规则列表用于展示。
关键字段：ruleList（券规则列表）、bizCode（业务状态码，用于结果判断）。

---

## 提交领券
接口路径：`ApiRootUrl_Cougethub` + `order/submit`
所属子模块：couponCenter 领券中心（`views/mix/couponCenter/home/home.js`）
调用方法：`handleSubmitFn(item)`
请求参数：
- `mallId`：商场 ID
- `ruleId`：券规则 ID
- `graphicVCode`：图形验证码值（需验证时传入）
- `keyWord`：验证码关键字（需验证时传入）
- `graphicType`：图形验证类型，固定传 `2`
- `scene`：场景，固定传 `7`
业务用途：用户点击领券时调用，提交领券请求。根据返回的 bizCode 分支处理：`1` 领券成功、`9` 需要图形验证码（触发 refreshCaptch 弹验证码）、`10` 验证码错误、`11` 其他失败。
关键字段：bizCode（1 成功、9 需验证码、10 验证码错误、11 其他）。

---

## 辅助文件说明
以下文件不包含后端接口调用，仅提供加密能力支撑智能客服 token 生成：
- `views/mix/aics/rsa/jsentry.js`：RSA 加密入口工具。
- `views/mix/aics/rsa/base64.js`：Base64 编解码工具。

## 接口汇总表
| 序号 | 子模块 | 接口路径 | 调用方法 | 业务用途 |
| --- | --- | --- | --- | --- |
| 1 | aics | `api/ics/plugin/isGranted` | handleIcsURL | 判断商场是否开通客服机器人 |
| 2 | aics | `api/ics/account/getIcsAccount` | getICSData | 获取机器人账号与 robotUrl |
| 3 | aics | `ApiRootUrl_User`+`user/GetUserAndMallCard` | getUserInfoData | 获取用户信息并加密 token |
| 4 | couponCenter | `ApiRootUrl_User`+`GraphicVcode/Get` | refreshCaptch | 获取图形验证码 |
| 5 | couponCenter | `ApiRootUrl_Cougethub`+`advancesetting/get` | getSet | 获取领券中心配置 |
| 6 | couponCenter | `ApiRootUrl_Cougethub`+`tag/getAll` | getTagList | 获取标签分类列表 |
| 7 | couponCenter | `ApiRootUrl_Cougethub`+`rule/getList` | getList | 获取券规则列表 |
| 8 | couponCenter | `ApiRootUrl_Cougethub`+`order/submit` | handleSubmitFn | 提交领券 |

## 关键业务流程串联
### 智能客服接入流程（aics）
页面 onLoad 判断登录态：未登录跳授权页，已登录调用 `handleIcsURL()`。流程为：`isGranted` 判断商场是否开通客服 → 开通则 `getIcsAccount` 获取机器人状态与 robotUrl → `GetUserAndMallCard` 获取用户信息 → 用 `JD_CS_TOKEN_RSA_KEY` 经 RSA 加密生成 token 拼接到 robotUrl → webview 加载客服页面。

### 领券中心流程（couponCenter）
页面 onLoad 并行初始化：`getList(true)` 拉取券规则列表 + `getTagList()` 拉取标签分类 + `getSet()` 拉取页面配置。用户点击领券时调用 `handleSubmitFn`：若返回 bizCode=9（需验证），触发 `refreshCaptch` 弹出图形验证码，用户确认后带 graphicVCode/keyWord 再次提交；bizCode=1 领券成功，10 为验证码错误需重试，11 为其他失败。