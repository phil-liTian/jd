# 06 · 运行时体系（struts 生命周期 / 网络层 / 埋点日志）

> 基准：2026-09-11 · commit `469a2be66`。所有断言来自源码实读，与 `WIKI.md`/`.claude/docs` 冲突时以本文为准。
> 相关：[03-mall-baseline.md](03-mall-baseline.md) · [05-routing.md](05-routing.md) · [09-pitfalls.md](09-pitfalls.md)

---

## 1. 一句话结构

这个项目**没有用小程序原生 `Page({onLoad})` 直接跑业务**，而是自己实现了一套「struts 配置化生命周期注入」。

```
app.js onLaunch
  └─ structs.init(this, master)               utils/struts/struts.js
       ├─ 读 mallStruts.js（标准配置）
       ├─ 读 ../../extra/customStruts.js（定制配置，try/catch 静默）
       ├─ mergeData 合并成 strutsConfig
       ├─ initialStruts：app 事件立即执行；page 事件注册进 master
       └─ initialOpenEvent（空实现）

页面被 master.build(page) 包裹后
  onLoad  → preLoad[] → 原 onLoad → afterLoad[]（每项可带 callbackEvents）
  onShow  → preShow[] → 原 onShow → afterShow[] → setWatcher → 写 data._sa
  onReady → 原 onReady → afterReady[]
```

| 文件 | 职责 |
|---|---|
| `Mall/app.js` (47L) | 只做 `structs.init` + `changeMid` 处理 + 一条 logInfo |
| `Mall/utils/struts/struts.js` | 骨架 `strutsConfig` + `mergeData` + `initialStruts` |
| `Mall/utils/struts/mallStruts.js` | 标准版事件清单 |
| `Mall/utils/struts/miniLaunch.js` | `execute(app)`：ext.json 注入、全局变量、错误监听、logPool、`app.setMallId` |
| `Mall/utils/app/master.js` | 生命周期改写器，导出 7 个注册函数 + `build` |
| `Mall/utils/app/pageExt.js` (123L) | 往每个 page 实例挂通用方法/字段 |
| `Mall/utils/IMaster.js` (23L) | 极简类工厂 `create()` + `prototype.initialize` |

---

## 2. strutsConfig 骨架 —— 骨架外的 key 会被静默丢弃

`struts.js` 硬编码的骨架**只有这些 key**：

```js
var strutsConfig = {
  statistics: [],
  firstPageLoad: [],
  app:  { onLaunch: [], onShow: [], onHide: [] },
  page: { preLoad: [], afterShow: [], afterLoad: [] }
}
```

合并算法：

```js
mergeData: function (itemFrom, itemTo) {
  for (var item in itemFrom) {        // ← 只遍历「骨架」的 key
    if (!itemTo[item]) continue
    if (itemFrom[item] instanceof Array) {
      itemFrom[item] = itemFrom[item].concat(itemTo[item])
    } else {
      strutsUtil.mergeData(itemFrom[item], itemTo[item])
    }
  }
  return itemFrom
}
```

### 硬性结论

1. **`for...in itemFrom` 决定了：骨架里没有的 key，无论 mallStruts 还是 customStruts 写什么都不会生效，且无任何报错。**
2. `master.js` 导出了 `preShow`/`preInit`/`afterReady`/`catchLoad`，但骨架 `page` 只有 `preLoad`/`afterShow`/`afterLoad` 三个 key ——
   **在 `customStruts.js` 写 `page: { afterReady: [...] }` 完全无效**。要用这四个，只能在页面里手动调 `master.afterReady(fn)`。
3. 合并是**纯 concat，无去重、无 order**（源码注释自认"未来会添加 order"）。定制事件永远排在标准事件**之后**。
4. `getCustomStruts()` 的 `catch` 返回 **`[]`（数组）而非 `{}`**：
   ```js
   try { return require('../../extra/customStruts.js').config }
   catch (ex) { return [] }
   ```
   `mergeData(骨架, [])` 时每个 `itemTo[item]` 都 undefined → 全部 continue → 等价 no-op。
   所以**商场没有 `extra/customStruts.js` 是完全正常的**，不要为"补全"而创建空文件。

### customStruts.js 正确写法

路径固定 `custom/{商场}/extra/customStruts.js`（构建后 → `dist/extra/customStruts.js`）。
`struts.js` 用相对路径 `../../extra/customStruts.js` require，**基准是 `dist/utils/struts/`**。

```js
// custom/{商场}/extra/customStruts.js
var struts = {
  page: {
    afterLoad: [
      { url: '../../extra/behaviors/myHook.js', eventName: 'execute' }
    ]
  }
}
module.exports = { config: struts }
```

`url` 同样是 `require` 相对路径、基准同为 `dist/utils/struts/`（因为 `require(launchEvent.url)` 就写在 struts.js 内）。
`eventName` 指向该模块导出对象上的键。

---

## 3. app 级事件 vs page 级事件：注入方式不对称

| 类别 | 处理方式 | 出错行为 |
|---|---|---|
| `app.onLaunch` | 立即 `require(url)` 并 `event[eventName](app)` | try/catch + `console.log`，**静默继续** |
| `app.onShow` | 注册 `wx.onAppShow(cb)`，回调里循环执行 | 整个循环包一个 try，**一个抛错后面全不执行** |
| `app.onHide` | 注册 `wx.onAppHide(cb)` | 同上 |
| `page.*` | `require` 后取函数，`master[pageEvent](mainEvent, subEvents)` | try/catch 静默 |

- **`app.onShow` 不走 `App({onShow})`，走 `wx.onAppShow`**。`Mall/app.js` 自己的 `onShow` 只做 `this.globalData.redirectUrl = options.query.redirectUrl`。
- `app.onLaunch` 事件入参**只有 `app`，没有 `options`**。源码注释明确："拒绝传递 options，需要请用 `wx.getLaunchOptionsSync`"。

### 标准版 mallStruts.js 全量清单（实测）

```
statistics:     googleAnalytics.js / mallcooSA.js / wxSA.js
app.onLaunch:   ./miniLaunch.js#execute       ← ext.json 整合、globalData 初始化
                ../api/api.js#execute
page.preLoad:   ../app/pageExt.js#pageExt     ← 页面通用方法注入
                ../app/qdAd.js#qdAd
page.afterShow: ../statistics/statistics.js#statistics
page.afterLoad: ../auth/auth.js#auth                    集团版 openid 校验
                ../app/privacyAgreement.js#execute      隐私协议版本
                  └ callbackEvents: ../app/changeMall.js#execute
                ../app/userAgreement.js#execute         用户协议版本
                ../app/basicData.js#execute             用户基础数据
```

**已注释掉、别以为它在跑的**：
- `page.preLoad` 的 `../app/userAuth.js#execute`（token 校验）
- `page.afterLoad` 末尾的 `../app/changeMall.js#execute`（现改为 privacyAgreement 的 callbackEvent）

`app.onShow` / `app.onHide` / `firstPageLoad` 在标准版里**都是空数组**。

---

## 4. master.js：页面生命周期改写器

### 4.1 导出面

```js
module.exports = {
  preLoad, preShow, preInit,
  afterLoad, afterShow, afterReady, catchLoad,
  build
}
```

7 个注册函数各自 push 进模块级数组（`preLoadFunctionList` 等）。**模块级 = 全局单例，所有页面共享同一份事件列表。**

### 4.2 事件以「构造器」形式调用

所有事件都用 **`new Fn(this, options)`** 调用，不是 `Fn(this, options)`：

```js
for (var i = 0; i < preLoadFunctionList.length; i++) {
  if (typeof preLoadFunctionList[i] == 'function') {
    new preLoadFunctionList[i](this, options)
  }
}
```

所以事件模块导出值必须是**可 new 的构造器**，配 `IMaster.create()` + `prototype.initialize`（见 `pageExt.js` 结尾）。
**写成箭头函数会抛 `is not a constructor`，而 try/catch 会吞掉它 —— 事件静默不生效。**

### 4.3 三个生命周期的确切顺序

```
build(page):   preInit[] 逐个 new(page)        ← 此时页面还没 onLoad
onLoad(options):
    this.mallId = options?.mallId
    preLoad[] 逐个 new(this, options)
    catchLoadFunctionList.length > 0
        ? new catchLoadFunctionList[0](this, options, () => 原onLoad)   ← 只用第 0 个
        : 原 onLoad
    afterLoad[i] 逐个 new(this, options, callback)
        callback 执行 afterLoadFunctionSubList[i] 的全部二级事件
onShow(options):
    preShow[] → 原 onShow → afterShow[]
    setWatcher(this)
    this.data._sa = { id:0, tit:'', mrk: router?.meta?.mrk, hasRef: router?.meta?.hasRef }
onReady:  原 onReady → afterReady[]
```

踩点：

- **`catchLoad` 只取 `[0]`**，注册第二个是死代码。语义是"接管 onLoad 时机"（第三参是放行回调）。
- `afterLoad` 二级事件按注册顺序对位 `afterLoadFunctionSubList[i]`；不带二级事件时 push 一个 `[]` 占位，所以对位不会错乱 —— 但**不要直接操作这两个数组**。
- `page.watch._sa` 是在 `build` 阶段挂上的（不是 onShow），配合 `utils/util/watch.js` 的 `setWatcher`。
- `reWriteEvent` 开头 `var pageResult = common.copy(page)`，原生命周期从**副本**上取。
  → `onLoad` 里 `this` 是真实实例，但函数体来自副本；**页面对象上后期动态赋值的 `onLoad` 不会生效**。

### 4.4 `_sa.mrk` 来自 routeConfig

`onShow` 里 `route.findRouter(this.route)` 反查 `routeConfig`，取 `meta.mrk` 与 `meta.hasRef`：

- `mrk` 为空 → `watch._sa` 的 handler 直接 `return`，**该页面不上报 PV**。
- `hasRef=true` → 需业务方补 `id`/`tit` 才上报（活动详情、商户详情等）。补法：`this.setData({'_sa.id': x, '_sa.tit': y})`。

**新增页面没配 `meta.mrk` 就没有页面埋点，且不会报错。** 定制页在 `custom/{商场}/config/route.js` 的 `meta` 里配。

---

## 5. pageExt.js：每个页面实例上白送的东西

`page.preLoad` 首个事件，通过 `common.extend(page, ext)` 往页面挂：

| 成员 | 类型 | 说明 |
|---|---|---|
| `needAuth` | Boolean=true | `gotoPage` 默认要登录 |
| `gotoPage(e)` | 方法 | 读 `dataset.url` + `dataset.routeType\|routetype` → `goRoutePage(url, routeType, false, this.needAuth)` |
| `tapProxy(e)` | 方法 | 埋点 + 订阅消息代理 |
| `requestSubscribeMessageByMsgkey(msgkey)` | 方法 | 手动触发订阅 |
| `domain` / `domain_res` / `uid` | String | 取自 `globalData` / cookie |
| `data.wrapStyle` | String | `padding-top:{statusBarHeight+44}px`，**并且 setData 下去** |
| `hooks` | Object={} | 页面钩子容器，`hooks.tokenInvalid` 会被网络层调用 |
| `serverData` | Object | `{serverTimeDiff, isSetServerTime}` |
| `canClick` | Boolean=true | 订阅消息 500ms 防抖标志 |
| `pageUrl` / `shareUrl` | String | **仅当 `options.pageUrl` 存在时才挂** |

### 5.1 `wrapStyle` 是自绘导航栏的地基

`statusBarHeight + 44`，44 是硬编码导航栏高度（px）。`app.json` 全局 `navigationStyle: custom`，页面必须自己留顶部空间。
**所有页面直接用 `{{wrapStyle}}`，不要自己再算一遍。**

### 5.2 `tapProxy` 分支逻辑（`baseBehavior.js` 里有一份几乎相同的拷贝，供自定义组件用）

```
读 dataset: { eventarg, eventargs, msgkey, tap }
  ├─ eventarg 或 eventargs 存在 → common.saAddEventArg(dataset)    动作埋点
  └─ msgkey 存在 ? requestSubscribeMessage(e, this)   [canClick 500ms 防抖]
                : this[tap].call(this, e)            ← 转发到真实方法
```

用法：`bindtap="tapProxy" data-tap="onRealTap" data-eventarg="xxx"`。

两个坑：
1. 这四个 key 全是**全小写**：`data-eventarg`、`data-eventargs`、`data-msgkey`、`data-tap`。
   **与本项目 `data-*` 用小驼峰的规范（[07-conventions.md](07-conventions.md)）在这四个字段上属基座既有例外。**
2. 走了 `msgkey` 分支就**不会**调 `this[tap]`。既要订阅又要执行业务，得在 `requestSubscribeMessage` 回调里处理。
3. `baseBehavior` 版的 `tapProxy` **没有 `canClick` 防抖**（组件里无该字段），仅页面版有。

### 5.3 pageExt 里藏了一次网络请求

`initWithPage` 末尾有**商圈会员停车状态同步**：登录态下，若 `parkEntranceTime` 不存在 / 换过商场 / 超 4 小时，就打一次
`{domain}api/businesscircle/BusinessCircle/Entrance`，靠 `globalData.parkEntranceTime` 节流。
它跑在**每个页面的 preLoad**。调试网络时看到这个请求属正常，不是你的代码。

### 5.4 `layoutInit`：按 `views/{模块}` 自动套配置

```js
const routeRegex = /views\/(\w*)/
var layout = require('../../utils/sub_layoutConfig/' + regCol[1] + '.js')
common.extend(page, layout.layoutConfig)
page.setData(layout.layoutConfig.data)
```

页面路径形如 `views/park/xxx` → 尝试加载 `utils/sub_layoutConfig/park.js`，把 `layoutConfig` 整体 extend 进页面。
**找不到就 try/catch 静默跳过。** 新增分包模块想共享一批方法/data，可在此加文件，不必每页重复写。

---

## 6. 网络层 `netUtil.js`（287L）

### 6.1 唯一入口

```js
import { invokeAPI } from '../../utils/common.js'      // 门面（推荐）
// 或 const netUtil = require('../../utils/util/netUtil.js')

invokeAPI(url, data = {}, option = {})   // → Promise
```

`netUtil` 导出 7 个：`invokeAPI` `getAuthToken` `isLogin` `getUid` `getNetType` `removeUserCookie` `setUserCookie`。
**没有 axios、没有 instance、没有拦截器链**（唯一"拦截器"是隐私字段加解密，见 6.5）。

### 6.2 option 全字段（实测默认值）

| 字段 | 默认 | 说明 |
|---|---|---|
| `method` | `'POST'` | |
| `contentType` | `'application/json'` | 写进 `header['Content-Type']` |
| `isShowLoading` | `false` | true 则 `wx.showLoading({title:'数据加载中'})`，在 complete 里 hideLoading |
| `retryCount` | `0` | **仅 `errorCallback` 路径生效**（网络失败 / statusCode ≥ 500），业务码错误不重试 |
| `successCallback` | — | 见 6.3 陷阱 |
| `errorCallback` | — | 承接 statusCode≥500、`fail`、以及 `m` 非 1/320/311 |
| `completeCallback` | — | 总会调，入参 `res.data` |
| `tokenInvalid` | `null` | token 失效时的自定义处理，返回后**不跳登录** |
| `noHeader` | — | true 则**不注入** `data.Header` |
| `noLog` | — | true 则不写 log（logInfo/logError 都跳过） |

### 6.3 ⚠️ 传了 `successCallback` 就永远不会 resolve

```js
case 1:
  if (typeof option.successCallback == 'function') {
    option.successCallback(res)            // ← 只走回调，不 resolve
  } else if (typeof option.errorCallback == 'function') {
    option.errorCallback(res)              // ← 注意：成功码也可能走 errorCallback
  } else {
    resolve(res)
  }
```

**`await invokeAPI(url, data, { successCallback })` 会永久 pending。**
两种风格二选一，**不要混用**：

```js
// ✅ Promise 风格：option 里不放 successCallback
const res = await invokeAPI(api.UserGetUser, { mallId })

// ✅ 回调风格
invokeAPI(api.UserGetUser, { mallId }, {
  successCallback: res => {},
  errorCallback: res => {}
})
```

还有一条反直觉：**`m === 1`（成功）且只传了 `errorCallback` 没传 `successCallback` 时，成功数据会被送进 `errorCallback`**。所以要么两个都传，要么都不传。

### 6.4 请求/响应约定

**Token 走 body，不走 header**（除 `noHeader`）：

```js
data.Header = {
  Token: util.getCookie('_token'),
  systemInfo: { model, SDKVersion, system, version, miniVersion }
}
```

> 在 Charles / 抓包 / Tracing 里查 token 要看**请求体的 `Header.Token`**，不是 HTTP header。

**响应体约定**：

| 字段 | 含义 |
|---|---|
| `res.m` | 业务码。`1` = 成功 |
| `res.d` | 数据载荷 |
| `res.i` / `res.v` 等 | 其余辅助字段视接口而定 |

**分支路由表**：

| 条件 | 行为 |
|---|---|
| `statusCode >= 500` | → `errorCallback`（可 retry） |
| `wx.request` `fail` | → `errorCallback`（可 retry） |
| `m === 1` | successCallback / errorCallback / resolve（见 6.3） |
| `m === 320` | token 不正确 |
| `m === 311` | redis 有 token，但对应 UID 在 DB 不存在 |
| 其它 `m` | `errorCallback` 或 `reject(res)` |

**320 / 311 的处理链（顺序固定）**：

```
1. tokenUtil.removeUserCookie()      清 _token/_uid/_wx_openid/_mobile
2. 当前页 pages[last].hooks.tokenInvalid 存在 → 调用它，return false（不再跳登录）
3. option.tokenInvalid 存在 → 调用它，return false
4. 都没有 → route.goAuthPage(option.pageUrl, '', '', 'redirectTo')
```

> 页面想自己接管掉线（例如只弹个提示不跳走），在 `onLoad` 里写 `this.hooks.tokenInvalid = function(){}`（`hooks` 由 pageExt 预置为 `{}`）。

### 6.5 三个容易忽略的副作用

**① `processData` 会把返回 JSON 里所有「积分」二字替换成商场自定义叫法**

```js
if (getApp().globalData.jifen === '积分' || url?.includes('/api/shopping')) return data
var newData = JSON.stringify(data).replace(/积分/g, getApp().globalData.jifen)
return JSON.parse(newData)
```

这是**全量字符串替换，不区分 key 还是 value**。商场把积分叫"金豆"时，返回的字段名里若含"积分"也会被改掉。
跳过条件只有两个：`jifen === '积分'`、或 URL 含 `/api/shopping`。

**② 服务器时间差**

`setPageServerTime` 从响应 header 的 `Date` 算 `timeDiff`，写进 `common.setTimeDiff()` 与当前页 `serverData.serverTimeDiff`（每页只写第一次）。
**倒计时/秒杀一律用 `common.getServerTime()`，不要用 `Date.now()`。**

**③ TraceId**

`completeCallback` 从 header 取 `R-TraceId` / `R-Traceid`（大小写两种都试），有则 `log.logInfo('', 2, url, traceId, statusCode)`。
这个 traceId 就是 Tracing 平台查日志用的键（配合 `query-trace-logs` skill）。

**④ 隐私字段加解密**

```js
import privacyApiInterceptor from '../../lib/jsencrypt/privacyApiInterceptor.js'
const res = await privacyApiInterceptor.encryptRequestData(url, data)   // 请求前
await privacyApiInterceptor.decryptReponseData(url, res.d)              // 成功/失败后都做
```

**注意 `invoke` 内部是 `new Promise(async function ...)`**，加密是 await 的 → `invokeAPI` 是异步启动的，同步代码里紧跟着改 `data` 对象会影响已"发出"的请求。

### 6.6 接口地址常量 `utils/config/api.js`

**这个文件在模块顶层就调了 `getApp().globalData`**：

```js
const globalData = getApp().globalData
const cDomain = common.getDomainArr(globalData.domain)
```

→ **`api.js` 不能在 `app.js` 的 `onLaunch` 之前被 require**（`getApp()` 还是 undefined）。它由 `mallStruts` 的 `app.onLaunch` 阶段 `../api/api.js#execute` 拉起。
定制代码里 `require('../../utils/config/api.js')` 只在页面/组件里用是安全的。

域名族（都基于 `globalData.domain` 拼）：

```
ApiRootUrl_LiteApp      {domain}a/liteapp/api/
ApiRootUrl_User         {domain}api/user/
ApiRootUrl_Home         {domain}api/home/
ApiRootUrl_Shopping     {domain}api/shopping/
ApiRootUrl_Content      {domain}api/content/
ApiRootUrl_Custom       {domain}api/custom/
ApiRootUrl_Gift         {domain}api/gift/
ApiRootUrl_Pay          {domain}api/pay/
ApiRootUrl_Businesscircle {domain}api/businesscircle/
ApiRootUrl_Hui          https://huiapi{env}.{first_domain}/     ← 独立域名
ApiRootUrl_Tuan         https://tuanapi{env}.{first_domain}/    ← 独立域名
ApiRootUrl_GoldParadise {domain}api/goldpark/
... 另有 storedCard / Invoicecenter / MallcooPay / Cougethub / Medal / Aim / Msg2 / Enterprisewx / MallcooTranfer
```

`env` 与 `first_domain` 由 `common.getDomainArr(globalData.domain)` 从当前域名反解，**所以测试/生产自动切换，代码里不要硬编码域名**。

---

## 7. Cookie / 登录态

项目用 `common.setCookie/getCookie/removeCookie` 包装 storage（不是真 cookie）。名字全在 `Mall/utils/config/site.js`：

| 常量 | 键名 | 内容 |
|---|---|---|
| `Cookie_MallID` | `_mid` | 商场 ID |
| `Cookie_TokenName` | `_token` | **`${token},${projectType}`** —— 逗号拼接，取用时注意 |
| `Cookie_UidName` | `_uid` | 用户 UID |
| `Cookie_WxOpenIDName` | `_wx_openid` | 公众号 openid |
| `Cookie_MiniProgramOpenIDName` | `_mnp_openid` | 小程序 openid |
| `Cookie_MiniProgramUnionIDName` | `_mnp_unionid` | unionid |
| `Cookie_Mobile` / `Cookie_New_Mobile` | `_mobile` / `_new_mobile` | 手机号 |
| `Cookie_LightUID` | `_light_uid` | 轻用户 UID |
| `Cookie_InviterID` | `_inviterid` | 邀请人 |
| `Cookie_User_OBC_*` | `_user_obc_*` | 开卡流程中间态（5 个） |
| `Cookie_User_Login_Steps` / `_BackUrl` | `_user_login_userInfo_step` / `_user_login_backUrl` | 登录流程中间态 |
| `Cookie_ExpiresDays` | — | `30`，默认过期天数 |

- `setUserCookie(res)` 一次写 6 个：token / userId / mpOpenId / unionId / lightUid / mobile（均 `res.d?.x &&` 守卫）。
- `removeUserCookie()` 只清 4 个：token / uid / wxOpenId / mobile —— **`_mnp_openid`、`_light_uid` 不清**。
- 判断登录：`common.isLogin()`（= `!!getCookie('_token')`）。**不要自己读 storage 判断。**
- `app.setMallId(mallId, domain)` 换商场时会清 `_maskADS` / `_mc_fullSite` / `_floatADS` 三个 storage（在 `miniLaunch.js`）。

---

## 8. 埋点体系（statistics/）

7 个文件：

| 文件 | 角色 |
|---|---|
| `statistics.js` | 总控。导出 `statistics`（page.afterShow 事件）+ `setPageData` / `addEventArg` / `setUtmData` / `trackOpts` |
| `mallcooSA.js` | 猫酷自有 SA 上报通道 |
| `wxSA.js` | 微信 `wx.reportAnalytics` 通道 |
| `googleAnalytics.js` | GA 通道 |
| `pageViewSA.js` | PV 事件 |
| `clickEventSA.js` | 点击/动作事件 |
| `globalEventSA.js` | 全局事件 |

前三个注册在 `strutsConfig.statistics`；后三个被 `statistics.js` 直接 require。

### 8.1 门面（在 `common.js` 上）

```js
common.saSetPageData   // = statistics.setPageData  触发页面埋点，只一次
common.saAddEventArg   // = addEventArg             动作埋点，每次点击
common.saSetUtmData    // = setUtmData              外部渠道来源
common.saTrackOpts     // = sa.params.commonData    公共埋点数据对象（可读）
```

### 8.2 `commonData` 结构（`sa.params.commonData`）

```
app    { appId, appName }
basic  { projectId, mid, mallName }
user   { mobile, wxMiniOpenId, uid }
visit  { csrc, psrc, mrk, pmrk, pt, uuid, pPageUrl, cPageUrl, scene, type }
page   { pageTitle, signId, sid, pageUrl, path }
utm    { sceneSource, ... }
```

- `csrc`/`psrc` 默认 `11`（datasource）；`type` 默认 `1`（1 静态标识 / 2 动态标识）。
- `mrk` = 当前页标记，`pmrk` = 上一页标记，`pt` = 上一页访问时间 —— 这三个靠 cookie 接力：
  `_currPn`（当前页 mrk）、`_currVT`（当前页访问时间）、`_pageUrl`（当前页 H5 url）。
  **也就是说"上一页"信息不是从页面栈拿的，而是从上一次写入的 cookie 里读的。** 跨小程序冷启动会串。
- 其它 cookie：`_uuid`（设备唯一）、`_fullSite`（项目）、`_systemInfo`、`_location`。
- 两个 ready 标志：`data.pageDataReady` / `data.commonDataReady` —— **公共数据没就绪时 PV 会被延后而不是丢弃**。

### 8.3 页面埋点怎么落地

1. **PV（自动）**：`master.onShow` 写 `data._sa = { id, tit, mrk, hasRef }` → `watch._sa` 监听 → `common.saSetPageData`。
   前提是 `routeConfig` 里该页 `meta.mrk` 非空。
2. **详情类页面（半自动）**：`meta.hasRef = true`，业务在拿到数据后
   `this.setData({ '_sa.id': shopId, '_sa.tit': shopName })` 触发 watch 上报。
3. **动作埋点（手动）**：WXML 用 `bindtap="tapProxy" data-tap="realFn" data-eventarg="事件标记"`，
   `tapProxy` 自动调 `common.saAddEventArg(dataset)`。`data-eventargs` 是「定制动作埋点」通道。

### 8.4 埋点配置校验脚本 `npm run check` 只查一个字段

`package.json` 的 `"check": "node checkTrackConfig"` **是可用的只读脚本**（根目录 `checkTrackConfig.js`，41 行）：
读 `.env.local` 的 `MALL` → require `custom/{MALL}/config/route.js` → 逐条断言 `typeof route.meta.businessSrc === 'number'`。

- **只查 `businessSrc`，不查 `mrk`** → `meta.mrk` 缺失依然是静默失败，这个脚本查不出来。
- 读源码不读 `dist/`，不需要先构建。
- **实测当前商场基线就 throw**（有条目缺 `businessSrc`），当增量指标用。
- 判断通过看输出最后一行是否为「恭喜：埋点配置校验通过~~」。

详见 [10-tooling.md §6](10-tooling.md)。

---

## 9. 日志体系（log/）

3 个文件：`log.js`（门面）、`logEntity.js`（日志实体）、`logPool.js`（批量池）。

```js
common.logInfo(msg, type, url, traceId, statusCode, mallId)
common.logError(msg, type, url, traceId, statusCode)
common.logWarn(...)
common.getErrors()
```

- `logPool` 由 `miniLaunch.execute()` 里的 `startLogPool()` 启动 —— **批量上报，不是即时**。
- `miniLaunch` 还注册了 `registeMemoryWarning()` 与 `registeError()`（全局错误捕获）。
- `netUtil` 自动打两类日志：成功 `logInfo('', 2, url, traceId, statusCode)`、失败 `logError(JSON.stringify(res), 2, url, '', statusCode)`。
  `type=2` 表示接口日志。**`option.noLog = true` 可关掉**（高频轮询接口建议关）。
- `app.js` 的 `onLaunch` 里有一条 `logInfo('app-options:' + JSON.stringify(options), 1, options.path, '', 200, mallId)`，`type=1` 表示启动日志。

---

## 10. 本篇速查：定制开发要记住的 8 条

1. 请求一律 `common.invokeAPI`；**不要**混用 `successCallback` 与 `await`。
2. token 在 **body 的 `data.Header.Token`**，不在 HTTP header。
3. 成功判据是 `res.m === 1`，数据在 `res.d`。
4. 掉线自定义处理：`this.hooks.tokenInvalid = fn`（页面）或 `option.tokenInvalid`（单次请求）。
5. 时间敏感逻辑用 `common.getServerTime()`，别用 `Date.now()`。
6. 顶部留白用 `{{wrapStyle}}`；判断登录用 `common.isLogin()`。
7. 新页面要埋点 → `route.js` 的 `meta.mrk` 必填；详情页加 `meta.hasRef` 并 setData `_sa.id`/`_sa.tit`。
8. 想挂生命周期钩子 → 只能用 `page.preLoad` / `page.afterLoad` / `page.afterShow` 三个 key，其它写了等于没写。
