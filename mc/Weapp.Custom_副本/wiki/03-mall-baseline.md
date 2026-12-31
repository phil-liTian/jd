# 03 · Mall 标准版基座地图

> **禁止直接修改 `Mall/`**（git 子模块）。读这一篇是为了**复用**基座能力、**定位**标准页面路径、**避免**重复实现。
> 路径前缀统一省略为 `Mall/`，实际绝对路径为 `/Users/liuyong84/Desktop/weapp/Mall/`。

## 1. 顶层目录

| 路径 | 职责 |
|---|---|
| `Mall/app.js` | 入口。仅 ~40 行有效代码：定义 `globalData` + 把生命周期外包给 `utils/struts/struts.js` |
| `Mall/app.json` | 主包 23 页 + **29 个分包**共 248 页；**无 tabBar**；`plugins` 为空对象 |
| `Mall/app.wxss` | 全局样式（基座内是已编译产物） |
| `Mall/ext.json` | ext 配置基线（当前指向测试商场 `mallId: 10008` / `艾逛测试07`） |
| `Mall/components/` | **67 个**全局组件 |
| `Mall/utils/` | **~60 个** js，分 15 个子域 |
| `Mall/pages/` | 主包非业务页（12 页）：授权、加载、地图、支付、重定向、隐私等 |
| `Mall/views/` | **业务页面主战场**，340 个 json（页面 + 页面级组件） |
| `Mall/template/` | **33 个 `*CCode.wxml`** 配置中心模板 + 4 个子目录 |
| `Mall/lib/` | 3 个文件，核心是 `runtime.js`（regenerator，支撑 async/await） |
| `Mall/static/asset/` | 33 个基座默认图标/占位图 |
| `Mall/package/libs/` | 声明为分包但 `pages: []`，只放共享 lib |
| `Mall/uap/` | 统一认证（`uap/miniProgram/face` 人脸认证，在主包） |
| `Mall/miniprogram_npm/` | npm 构建产物 |

### ❌ 基座里**不存在**的目录（常见误判）

| 误以为有 | 真相 |
|---|---|
| `Mall/apis/` | **没有**。接口 URL 常量在 `Mall/utils/config/api.js`；请求走 `utils/util/netUtil.js` |
| `Mall/extra/` | `extra/` 只存在于 `custom/{商场}/extra/` |
| `Mall/behaviors/` | 全局 Behavior 在 `Mall/utils/behavior/baseBehavior.js` |
| `Mall/components/mc-image/` | **`mc-image` 不在基座**！来自 `custom/*/extra/components/mc-image/`。**基座连图片展示组件都没有**（`mc-img` 也不存在；`mc-uploadImg` 是上传用的），基座在 311 个文件里直接用原生 `<image>` |
| `getPageUrl` 函数 | **`Mall/` 全量 grep 零匹配**，是 custom 层自建工具 |
| axios 式 `instance.js` / interceptor | 只存在于 custom 层 |

## 2. `app.json` 关键字段

```json
"subpackages"   // ← 小写 p！不是微信官方推荐的 subPackages
```

| 字段 | 值 |
|---|---|
| `pages` | 23 |
| `subpackages` | 29 个 / 248 页，**全部无 `name` 字段**，只有 `root` + `pages` |
| `tabBar` | **不存在**。底部导航靠 `template/bottomMenuCCode.wxml` + `components/mc-tabbar/` 自绘，由配置中心下发 → **不要用 `wx.switchTab`** |
| `window.navigationStyle` | `"custom"` — 全局自定义导航，页面必须自己放 `mc-navbar` |
| `window.backgroundColor` | `#f4f4f4` |
| `permission` | `scope.userLocation`（定位商场）、`scope.record`（语音） |
| `requiredPrivateInfos` | `["getLocation", "chooseAddress"]` |
| `usingComponents` | 8 个全局组件，**路径写法不统一**：`apadcode`/`mc-statistics`/`mc-goldcoin-ex` 用绝对路径，其余 5 个用相对路径 |
| `networkTimeout` | request 15s / upload 30s |
| `debug` | `true`（基座默认开，发布前需关） |
| `plugins` | `{}`（定制版按需注入，见 [02 §7](02-build-pipeline.md)） |
| `__usePrivacyCheck__` | `true` |

### 主包 23 页

```
views/home/index/index                 ← 真首页（ext.homePageRoute 默认值）
pages/identity/identity                ← 授权页（ext.authPageRoute 默认值）
pages/index/index                      ← 兜底入口，历史遗留，不是首页
pages/load/load  pages/map/map  pages/pay/pay  pages/redirect/redirect
pages/channelStats/index  pages/oauth/oauth  pages/aim/login
pages/order/order  pages/share/index  pages/privacy/privacy
uap/miniProgram/face
views/payment/index/detail  views/payment/refund/detail
views/home/mall/introduction/index  views/home/mall/about/index
views/home/Shop/FavouriteList          ← 注意 Shop 首字母大写
views/identity/agreement/agreement
views/identity/relatedMemberAgreement/relatedMemberAgreement
views/home/chooseMall/index  views/index/index
```

### 29 个分包全量

| root | 页数 | 业务 |
|---|---|---|
| `package/libs` | **0** | 空分包，仅承载共享 lib |
| `views/commonPackage` | **0** | 空 pages，目录下有 2 个组件 json |
| `views/user` | **38** | 个人中心（center/积分/勋章/签到/消息/权益/OBC/实名/改手机） |
| `views/shopping` | **29** | 电商/积分商城（商品/购物车/订单/退款/物流/地址/拼团/秒杀/分销） |
| `views/park` | **24** | 停车（缴费/发票/绑车/找车/进出场/平安码/月卡 yd） |
| `views/content` | 15 | 内容（服务/邀请奖励/租赁 rent） |
| `views/gift` | 14 | 积分换礼 |
| `views/lipstickmachine` | 12 | 口红机/抓娃娃等互动游戏（pyj/jdxmf/ydmf） |
| `views/activity` | 11 | 活动（列表/详情/报名/记录/发票/聚合） |
| `views/general` | 11 | 杂项（微信商圈/直播/企微 wecom/京东活动/抖音券/金币乐园） |
| `views/storedCard` | 11 | 储值卡（购买/钱包/转赠/消费记录） |
| `views/tuan` | 9 | 团购 |
| `views/cinema` | 8 | 影院 |
| `views/payvip` | 7 | 付费会员 |
| `views/coupon` | 7 | 我的券 |
| `views/incentive` | 7 | 激励/发券活动 |
| `views/mallcoopay` | 6 | 猫酷支付 |
| `views/withdraw` | 5 | 提现 |
| `views/article` | 5 | 文章资讯 |
| `views/invoicecenter` | 5 | 发票中心 |
| `views/lottery` | 5 | 抽奖 |
| `views/promotion` | 4 | 优惠活动 |
| `views/giftbag` | 4 | 礼包 |
| `views/consumeAssistant` | 3 | 消费助手 AI 对话 |
| `views/comment` | 2 | 评论 |
| `views/shop` | 2 | 店铺 |
| `views/mix` | 2 | 券中心 couponCenter / 智能客服 aics |
| `views/oauth` | 1 | 插件授权 pluginOauth |
| `views/goldtransition` | 1 | 金币过渡页 |

## 3. `components/` — 67 个组件

### 组件命名规律 ★

```
Mall/components/mc-xxx/mc-xxx.js     ← 文件名 = 目录名，不是 index.js
```

```json
"mc-navbar": "/components/mc-navbar/mc-navbar"
```

**目录名 ≠ 文件名的 4 个例外：**

| 目录 | 实际入口文件 | 组件名 |
|---|---|---|
| `components/adPlugin/` | `apadcode.js` | `apadcode`（非 mc- 前缀） |
| `components/mc-pull-refresh2/` | `mc-pull-refresh.js` | **少了 2** |
| `components/mc-shopping-head/` | `mc-head.js` | |
| `components/mc-richtext/` | `html2wxml.json` + 内嵌 `mp-html/index.json` | |

### 3.1 全量 67 个组件（实测 `ls -d Mall/components/*/`）

> ⚠️ **下面这份是唯一权威名单。** 不在表内的 `mc-*` 名字在基座里**不存在** ——
> 特别是 `mc-image` / `mc-img` / `mc-video` / `mc-toast` / `mc-tabbar` / `mc-modal` / `mc-popup` / `mc-product` / `mc-input`
> 这类"听起来一定有"的组件**都没有**。用之前先 `ls` 确认。

```
adPlugin                    mc-halfScreen-changeMall   mc-popshare
mc-addmini                  mc-head                    mc-pull-refresh2
mc-alert                    mc-livingsymbol            mc-qycode
mc-ani-rain                 mc-loading                 mc-refreshlist
mc-areacode-picker          mc-marquee                 mc-resulttip
mc-bindmobile               mc-medal-mission           mc-richtext
mc-bottom-confirm           mc-moveblock               mc-search
mc-bubble                   mc-navbar                  mc-share
mc-calendar                 mc-newcountdown            mc-shop-hotbrand
mc-changeMall               mc-numdot                  mc-shop-waterfall
mc-confirm                  mc-official-account        mc-shopping-head
mc-confirm-relatedMember    mc-paymember-bottom        mc-shopping-limit
mc-count                    mc-paymember-card          mc-shopping-limitnormal
mc-countdown                mc-paymember-modal         mc-shopping-list
mc-datetime-picker          mc-phonemodal              mc-shopping-model
mc-delinput                 mc-popad                   mc-shopping-tuan
mc-dialog                   mc-poparch                 mc-slide-process
mc-discount                 mc-popgift                 mc-star
mc-empty                    mc-popjifen                mc-statistics
mc-featured                 mc-poppay                  mc-swiper
mc-float-navi               mc-popprotocol             mc-trackPanel
mc-floatad                                             mc-uploadImg
mc-floatnavi-global
mc-goldcoin-ex
```

### 3.2 按用途分组（**只列名单内真实存在的**）

| 用途 | 组件 |
|---|---|
| 导航 / 头部 | `mc-navbar`（自绘导航栏，配 `navigationStyle:custom`）、`mc-head`、`mc-shopping-head`（入口是 `mc-head.js`） |
| 悬浮 / 浮层导航 | `mc-float-navi`、`mc-floatnavi-global`、`mc-floatad`、`mc-moveblock` |
| 列表 / 刷新 | `mc-refreshlist`、`mc-pull-refresh2`（入口 `mc-pull-refresh.js`）、`mc-shop-waterfall`、`mc-shopping-list`、`mc-empty` |
| 弹窗（`mc-pop*` 家族） | `mc-popad`、`mc-poparch`、`mc-popgift`、`mc-popjifen`、`mc-poppay`、`mc-popprotocol`、`mc-popshare`、`mc-phonemodal`、`mc-paymember-modal` |
| 对话 / 确认 | `mc-dialog`、`mc-alert`、`mc-confirm`、`mc-confirm-relatedMember`、`mc-bottom-confirm`、`mc-resulttip` |
| 加载 / 提示 | `mc-loading`、`mc-marquee`、`mc-bubble`、`mc-numdot`、`mc-star` |
| 媒体 / 富文本 | `mc-swiper`（轮播）、`mc-richtext`（入口 `html2wxml.js`，内嵌 `mp-html/`）、`mc-uploadImg`（**上传**，非展示）、`mc-ani-rain`（动画） |
| 会员 / 付费会员 | `mc-paymember-card`、`mc-paymember-bottom`、`mc-paymember-modal`、`mc-medal-mission`、`mc-goldcoin-ex`、`mc-qycode`、`mc-livingsymbol` |
| 登录 / 手机号 | `mc-bindmobile`、`mc-phonemodal`、`mc-areacode-picker`、`mc-delinput` |
| 商品 / 交易 | `mc-shopping-limit`、`mc-shopping-limitnormal`、`mc-shopping-model`、`mc-shopping-tuan`、`mc-discount`、`mc-count`、`mc-slide-process` |
| 店铺 / 商场 | `mc-shop-hotbrand`、`mc-featured`、`mc-changeMall`、`mc-halfScreen-changeMall`、`mc-search` |
| 时间 / 日期 | `mc-calendar`、`mc-datetime-picker`、`mc-countdown`、`mc-newcountdown`（两套倒计时并存） |
| 埋点 / 广告 | `mc-statistics`、`mc-trackPanel`（调试面板）、`adPlugin`（入口 `apadcode.js`） |
| 分享 / 推广 | `mc-share`、`mc-addmini`、`mc-official-account` |

> 注意几组**同类并存**：倒计时有 `mc-countdown` + `mc-newcountdown`；切商场有 `mc-changeMall` + `mc-halfScreen-changeMall`；浮动导航有 `mc-float-navi` + `mc-floatnavi-global`。**改之前先确认页面用的是哪一个。**

### 3.3 全局注册的 8 个（`Mall/app.json` 的 `usingComponents`）

这 8 个**任何页面都能直接用，不需要在页面 json 里再写 `usingComponents`**：

```json
"apadcode":                 "/components/adPlugin/apadcode"
"mc-statistics":            "/components/mc-statistics/mc-statistics"
"mc-goldcoin-ex":           "/components/mc-goldcoin-ex/mc-goldcoin-ex"
"mc-popprotocol":            "components/mc-popprotocol/mc-popprotocol"
"mc-changeMall":             "components/mc-changeMall/mc-changeMall"
"mc-halfScreen-changeMall":  "components/mc-halfScreen-changeMall/mc-halfScreen-changeMall"
"mc-trackPanel":             "components/mc-trackPanel/mc-trackPanel"
"mc-popjifen":               "components/mc-popjifen/mc-popjifen"
```

> ⚠️ **前 3 个带前导 `/`，后 5 个不带** —— 基座里就是这么写的，混用但都能跑。你自己写页面 json 时**一律用带 `/` 的绝对路径**（[P6](09-pitfalls.md)）。

### 3.4 基座没有的图片展示组件

基座**没有任何图片展示组件**（`mc-image`、`mc-img` 都不存在），基座自己在 **311 个文件**里直接用原生 `<image>`。

定制层必须改用共享层提供的 `mc-image`，且外层要有 `<view>` 包裹：

```json
"mc-image": "/extra/components/mc-image/index"
```

**基座那 311 处原生 `<image>` 是历史代码，不要去改，也不要当范例照抄**（[07 红线 2](07-conventions.md)）。

> 另有 **12 个 `views/**/components/` 目录**是分包私有组件，不在全局 `components/` 内。

## 4. `utils/` — 按需查表

### 4.1 `utils/common.js` — 唯一门面，最常 import

**聚合 re-export**，把 `util/`、`route/`、`config/`、`statistics/` 的函数全部平铺导出。业务代码 90% 只需：

```js
const common = require('/utils/common.js')
```

导出涵盖：`invokeAPI` `getCookie/setCookie` `isLogin` `getQueryString` `goRoutePage` `goAuthPage` `goHomePage` `formatImgUrl` `dateFormat` `Guid` `saAddEventArg` 等。

### 4.2 路由体系 `utils/route/`（**8 个文件**，实测）

详解见 [05-routing.md](05-routing.md)。速查：

| 路径 | 职责 |
|---|---|
| `utils/route/route.js`（387 行） | 路由主入口，**导出 7 个函数**：`init` `findRouter` `goRoutePage` `goHomePage` `goAuthPage` `goAuthPageParamter` `addParametsForLoginAndOpencard` |
| `utils/route/routeConfig.js` | 规则表：33 个业务域 / 268 条 path |
| `utils/route/vrouteConfig.js` | v 短链 → a 长链换算 |
| `utils/route/shop.js` / `storedCard.js` / `incentive.js` / `assistant.js` | 域子文件 |
| `utils/route/qy.js` | 企微客服链接识别 |

### 4.3 网络层 `utils/util/netUtil.js`（287 行）

详解见 [06-runtime.md](06-runtime.md)。**核心事实：token 不走 HTTP header，塞进请求体 `data.Header.Token`。**

### 4.4 `utils/` 全表

| 路径 | 导出 / 职责 |
|---|---|
| `utils/util/dateUtil.js` | `formatTime` `dateFormat` `formatNumber` `judgeDate` `getDay` `getTimePeriod` `dateSlotFromat` `getAgeByBirthday` `setTimeDiff` `getServerTime` |
| `utils/util/imgUtil.js`（410 行） | `formatImgUrl`（拼 CDN + 尺寸）`formatRichText` `getAvatar` `imgPreview` `img_folder` `uploadBase64` `formatPxToRpx` `setWxImageToBase64Url` `getCompressWxImage` `checkImageFit` `getUploadImageData` |
| `utils/util/urlUtil.js` | `matchUrl` `getQueryString` `queryStringToObj` `objToQueryString` `getShareUrl` |
| `utils/util/util.js` | 深拷贝/类型判断/Guid 等 |
| `utils/util/device.js` | `getDeviceId`（Guid + 永久 cookie） |
| `utils/util/session.js` | `getSessionId` |
| `utils/util/watch.js` | data 监听器（31 行，无 `module.exports`，挂载式） |
| `utils/util/mobile.js` | `mobileDimmed`（手机号脱敏） |
| `utils/util/checkIDCard.js` | 身份证校验 |
| `utils/util/checkpage.js` | 页面/开卡来源参数计算（被 `route.js` 调用） |
| `utils/statistics/statistics.js` | 埋点调度总入口（`page.afterShow` 触发） |
| `utils/statistics/mallcooSA.js` | 猫酷自有 BI |
| `utils/statistics/wxSA.js` | 新版日志分析（**不走 `wx.request`**） |
| `utils/statistics/googleAnalytics.js` | GA |
| `utils/statistics/pageViewSA.js` / `clickEventSA.js` / `globalEventSA.js` | PV / 点击 / 全局事件 |
| `utils/log/log.js` `logEntity.js` `logPool.js` | 本地日志池（批量上报） |
| `utils/app/master.js` | **页面生命周期编排器**：`preLoad` `preShow` `preInit` `afterLoad` `afterShow` `afterReady` `catchLoad` `build(page)` |
| `utils/app/pageExt.js` | 页面级通用方法注入 |
| `utils/app/basicData.js` | 用户基础数据拉取 |
| `utils/app/changeMall.js` | 按定位提示切换商场 |
| `utils/app/privacyAgreement.js` | 隐私协议版本校验 + `checkPrivacyAuth(url)` |
| `utils/app/userAgreement.js` | 用户协议版本校验 |
| `utils/app/userAuth.js` | token 有效性校验 —— ⚠️ **在 `mallStruts.js` 里已被注释掉，不生效** |
| `utils/app/qdAd.js` | 渠道广告 |
| `utils/auth/auth.js` | 集团版 openid 校验 |
| `utils/auth/getOpenId.js` / `switchMall.js` | openid 获取 / 商场切换 |
| `utils/userInfo/global.js` | `setStepList` `getStepCount`（微信运动步数） |
| `utils/userInfo/lightUser.js` | `getLigthUID` `getLigthUIDSync` ⚠️ **拼写错误 `Ligth` 非 `Light`** |
| `utils/behavior/baseBehavior.js` | 唯一全局 Behavior，见 §7 |
| `utils/page/getData.js` | `getPageData` |
| `utils/page/initPageData.js` `land.js` `msgTemplate.js` | 页面数据初始化 / 落地页 / 订阅消息模板 |
| `utils/page/templates.wxml` | ⚠️ **utils 目录里混了一个 wxml** |
| `utils/config/api.js` | 接口路径常量表（`ApiRootUrl_*` + 数百 endpoint） |
| `utils/config/msg.js` / `custom_msg.js` | 文案常量 |
| `utils/config/site.js` | 站点与域名常量 |
| `utils/sub_layoutConfig/park.js` | 停车分包专属楼层配置 |
| `utils/IMaster.js` | master 接口声明（文档性质） |
| `utils/struts/struts.js` `mallStruts.js` `miniLaunch.js` | 配置驱动架构，见 [06](06-runtime.md) |

## 5. 主要业务页面路径速查

| 业务 | 路径 |
|---|---|
| **首页** | `views/home/index/index`（主包） |
| 商场介绍 / 关于 | `views/home/mall/introduction/index` / `views/home/mall/about/index` |
| 收藏店铺 | `views/home/Shop/FavouriteList` |
| 选择商场 | `views/home/chooseMall/index` |
| **个人中心** | `views/user/center/center` |
| 我的积分 | `views/user/point/index/index` `point/list/index` `point/details/index` |
| 我的勋章 | `views/user/medal/center/index` `medal/wall/index` `medal/detail/index` |
| 签到 | `views/user/checkin/index/index` |
| 消息中心 | `views/user/message/index/index` |
| 会员权益 | `views/user/right/privilege/index/index` |
| **停车首页** | `views/park/index/index` |
| 停车缴费 | `views/park/ParkFee/FeeDetails/FeeDetails` `ParkFee/PayByBarcode/PayByBarcode` |
| 绑车管理 | `views/park/BindCar/BindCarManage` / `BindCarManageV2`（**双版本并存**） |
| 找车 | `views/park/Park/FindCar` |
| **我的券** | `views/coupon/mycoupon/index` `mycoupon/details` `mycoupon/getCouponList` |
| 券中心 | `views/mix/couponCenter/home/home` |
| **优惠活动** | `views/promotion/index/index` `list/list` `detail/detail` |
| **活动详情** | `views/activity/detail/detail` `list/index` `join/join` |
| **店铺详情** | `views/shop/detail/detail` / `views/shop/index/index` |
| **积分商城首页** | `views/shopping/home/index` |
| 电商首页（旧） | `views/shopping/index/index` |
| 商品详情 | `views/shopping/product/detail/detail` |
| 购物车 | `views/shopping/user/shoppingcart/index` |
| 积分换礼 | `views/gift/index/index` `gift/detail/detail` |
| 储值卡 | `views/storedCard/index/index` `mywallet/index` |
| 付费会员 | `views/payvip/home/index` |
| 影院 | `views/cinema/home/index/index` |
| 团购 | `views/tuan/index/index` |
| 抽奖 | `views/lottery/list/index` |
| 智能客服 | `views/mix/aics/index/index` |
| 消费助手 | `views/consumeAssistant/pages/chat/chat`（**多一层 `pages/`**） |
| 发票中心 | `views/invoicecenter/apply/index` |
| 文章 | `views/article/index/index` |
| 提现 | `views/withdraw/index/index` |
| 直播 | `views/general/liveRoomList/liveRoomList` |
| 支付详情 | `views/payment/index/detail`（主包） |

## 6. `template/` — 配置中心（CCode）驱动渲染 ★

33 个 `*CCode.wxml`，每个对应后台配置的一种**楼层类型**。这是"首页/个人中心由运营在后台拖拽配置"的实现基础。

| 分类 | 模板 |
|---|---|
| 轮播 | `focusPhotosCCode` |
| 导航 | `menuCCode` `naviCCode` `floatNaviCCode` `bottomMenuCCode` |
| 店铺 | `shopListCCode` `shopWaterfallCCode` `shopBottomMenuCCode` |
| 内容 | `activityCCode` `ArticleCCode` `discountCCode` `exchangeCCode` `waterfallCCode` `rowCCode` `longimgCCode` `emptyCCode` |
| 广告 | `wxadCCode` |
| 会员 | `userCardCCode` `userCardPlusCCode` `userInfoCCode` `userQRCCode` `userkbCCode` `ucMenuCCode` `memberCenterCCode` `medalMissionCCode` |
| 付费会员 | `payMemberCardCCode` `payMemberBottomCCode` `payMemberModalCCode` |
| 电商 | `shoppingModelCCode` `shoppingLimitCCode` `shoppingLimitNormalCCode` `tuanShoppingCCode` `distributionCCode` |

子目录：`template/AreaPicker/` `template/getMobile/` `template/global/` `template/layout/`

> 做"配置驱动组件"时参考 skill `config-driven-component`。

## 7. `utils/behavior/baseBehavior.js` — 唯一全局 Behavior

| 生命周期 | 行为 |
|---|---|
| `ready` | 拉取订阅消息模板 |
| `tapProxy(e)` | **统一代理点击**：读 `dataset` 的 `eventarg`/`eventargs`（埋点）、`msgkey`（订阅消息）、`tap`（实际回调） |

这解释了为什么大量 wxml 写成：

```xml
<view bindtap="tapProxy" data-tap="realHandler" data-eventarg="xxx" data-msgkey="yyy" />
```

## 8. `app.js` 与 `globalData`

```js
// app.js 仅 ~40 行
App({
  globalData: { ... },
  onLaunch (options) {
    require('./utils/app/master.js')
    structs.init(this, master)          // ← 全部逻辑在这
    // options.query.changeMid → setCookie('selectMallId')
  }
})
```

### `globalData` 初始字段（13 个）

| 字段 | 初值 | 说明 |
|---|---|---|
| `appId` | `undefined` | 由 ext.json 注入 |
| `mallId` | `0` | 由 ext.json 注入 |
| `callbackurl2` | `'../identity/identity'` | 授权回跳 |
| `domain` | `undefined` | H5 域名，`goRoutePage` 拼相对 url 时用 |
| `domain_res` | `undefined` | 静态资源域名 |
| `statusBarHeight` | `''` | 自定义导航栏计算用 |
| `windowHeight` | `''` | |
| `defaultImgUrl` | 硬编码 mallcoo CDN 图 | 默认占位图 |
| `tracker` | `null` | 埋点实例 |
| `regeneratorRuntime` | `require('./lib/runtime')` | async 兼容 |
| `fromToken` / `fromMallId` / `fromMobile` | `undefined` | 跨商场/集团版免登传参 |

运行时由 `utils/struts/miniLaunch.js` 追加 ext 字段：`homePageUrl` `homePageRoute` `authPageRoute` `needLogin` `isGroup` `jifen` `currentVersion` 等。

## 9. 基座的 5 条反直觉事实

1. **组件入口文件名 = 目录名**（`mc-navbar/mc-navbar.js`），而 custom 层清一色 `index.js` —— 两套约定并存，且基座有 4 个目录名 ≠ 文件名的例外。
2. **`goRoutePage` 第一个参数是 H5 网址，不是小程序路径**；`getPageUrl` 在 `Mall/` 中根本不存在。
3. **token 塞在请求体 `data.Header.Token`，不走 HTTP header**；没有 axios 式 instance/interceptor。
4. **`app.json` 无 `tabBar`，`subpackages` 小写 p，29 个分包全无 `name`，2 个分包 `pages` 是空数组**；底部导航自绘 → **不要用 `wx.switchTab`**。
5. **历史遗留一大把**：`pages/index/index` 不是首页；`views/home/Shop/` 首字母大写；`views/park/` 全用 PascalCase 而其他分包 camelCase；`BindCarManage` 与 `BindCarManageV2` 并存；`getLigthUID` 拼错；`views/consumeAssistant/` 多一层 `pages/`；`utils/page/templates.wxml` 混在 JS 目录里；`mallStruts.js` 中 `userAuth.js#execute` 和 preLoad 位的 `changeMall.js` **已被注释**（看到文件别以为在生效）。
