# giftbag 模块：老项目（微信原生）领先新项目（uni-app）之处

> 一句话总览：新项目基本 1:1 迁移了礼包购买/订单/详情/支付结果四个页面与两个组件，但**「新人专享」整套业务逻辑完全丢失**，**购后订阅消息授权丢失**，并出现**自定义计价积分算错**、**订单状态颜色高亮失效**等回归；同时缺少 onShow 刷新与下拉刷新。以下只列老项目领先（新项目缺失/不完整）的点。

## 文件映射

| 老项目（native） | 新项目（uni-app） | 状态 |
|---|---|---|
| `index/index.{js,wxml}` | `index.vue` | 有较多逻辑缺失 |
| `detail/index.{js,wxml}` | `detail.vue` | 基本等价，小遗漏 |
| `order/index.{js,wxml}` | `order.vue` | 有回归（状态颜色） |
| `payresult/index.{js,wxml}` | `payresult.vue` | 等价 |
| `components/lottery-countdown` | `components/lottery-countdown.vue` | 等价 |
| `components/mc-popsession` | `components/mc-popsession.vue` | 等价 |
| `components/mc-siderlink` | 无 | 老项目 giftbag 未挂载使用，判定为孤儿组件，非真实缺失 |

---

## 一、礼包购买页 index（缺失最严重）

### 1. 「新人专享」整套逻辑完全缺失（最高优先级）
- 老项目 data 中有 `islogin`、`isShowVipConfirm`、`isShowNoPurchaseChance`、`showtip1`、`showtip2`（`index/index.js:20-37`），`onShow` 里 `islogin: common.isLogin()`（`index/index.js:63-69`）。
- 老项目 wxml 有完整分支（`index/index.wxml:96-137`）：
  - 新人专享友情提醒条 `IsNewUserExclusive && showtip1`，展示 `couponData.ExclusiveTips`（`index.wxml:98-103`）。
  - 与「非新人专享活动提醒」`showtip2`（`ShowActivityTip && ActivityTip`）**两条独立提醒**，各带独立关闭按钮（`closeremind1`/`closeremind2`，`index.js:589-599`）。
  - 底部按钮按登录态与专享态分流：未登录/未开专享走老逻辑；已登录且开专享时按 `IsUserCanBuy` 决定按钮是「新人专享 {价格}」高亮还是灰置（`index.wxml:114-136`）。
- 新项目 `index.vue`：`onShow(){}` 为空（`index.vue:248`），data 无 `islogin`/`IsNewUserExclusive`/`showtip1/2`；wxml 只保留**一条**通用 `ShowActivityTip` 提醒（`index.vue:119-126`），底部按钮无登录态/专享态分支（`index.vue:128-152`）。
- 影响：新人专享活动在新项目上**完全失效**——专享资格判断、专享提示文案、"新人专享"按钮态、无资格灰置全部丢失，新用户/非新用户看到的都是同一套通用逻辑。

### 2. 购买成功后的订阅消息授权缺失
- 老项目 data 有 `subscribeMessageConfig`（msgkey 1500，`index.js:38-43`），`gotoPay` 成功回调里 `await _this.requestSubscribeMessageByMsgkey(1500)` 拉起订阅消息授权（`index.js:479`）。
- 新项目 `gotoPay` 成功分支无任何订阅消息请求（`index.vue:608-619`）。
- 影响：用户购买礼包后不再被拉起模板消息订阅授权，后续相关推送收不到。

### 3. 自定义计价积分计算回归（明确 bug）
- 老项目 `calculateUnitPrice`：积分累加 `bonus = bonus + item.Bonus * item.CountPerTimes`（乘每次张数，`index.js:277` 和 `285`）。
- 新项目：`bonus = bonus + item.Bonus`，**漏乘 `item.CountPerTimes`**（`index.vue:531` 和 `538`）。
- 影响：开启自定义计价+混合支付且单券张数>1 时，积分总额少算，底部按钮价格与实际支付不符。

### 4. onShow 不刷新 + 无下拉刷新
- 老项目：`onShow` 每次显示都重新 `getCouponPackage()`（`index.js:63-75`）；`index.json` 配置 `enablePullDownRefresh:true` 且实现 `onPullDownRefresh`（`index.js:80-83`）刷新券状态。
- 新项目：数据只在 `onLoad` 拉一次（`index.vue:239-243`），`onShow` 为空，无 `onPullDownRefresh`。
- 影响：从支付/开卡/订单页返回后，券的售罄/选中状态不刷新；无法下拉刷新。

### 5. 单价为 0 时不显示「0元」的细节
- 老项目：单价用 `wx:if="{{item2.Price>0}}"` 控制，为 0 不显示金额（`index.wxml:43`）。
- 新项目：恒显示 `{{ item2.Price }}元`（`index.vue:48`），纯积分券会出现"单价: 0元"。
- 影响：轻微展示瑕疵。

### 6. 分享菜单主动开启缺失（可能有意）
- 老项目 `IsSupportShare` 时 `wx.showShareMenu()`（`index.js:200-204`）。
- 新项目对应处被注释掉，仅保留 `hideShareMenu`（`index.vue:444-453`，注明支付宝端差异）。
- 影响：微信端支持分享的礼包不再主动打开分享菜单，疑似有意为之，优先级低。

---

## 二、订单列表页 order

### 7. 订单状态文字颜色高亮失效（回归）
- 老项目 `getOrderList` 给每条订单计算 `statusClass`：`PayOrderStatus==4 → 'hight-color'`（红）、`==3 → 'f-blue'`（蓝）、其余空（`order/index.js:107-113`）；wxml 用 `class="{{item.statusClass}}"`。
- 新项目 `order.vue` 循环里**只赋 `Photo`，从未计算/赋值 `statusClass`**（`order.vue:159-161`），但模板仍绑定 `:class="item.statusClass"`（`order.vue:12`），且 scss 里定义了 `.hight-color`（`order.vue:331`）。
- 影响：已退款/退款中状态的颜色高亮恒不生效（`statusClass` 始终 undefined），是明确遗漏。

### 8. 订单图片尺寸参数丢失
- 老项目 `formatImgUrl(Photo, 120,120,1,80,'jpg')` 带裁剪压缩参数（`order/index.js:106`）。
- 新项目 `formatImgUrl(Photo)` 无参数（`order.vue:160`）。
- 影响：列表图未按 120×120 裁剪，可能加载原图、性能/显示略差。

（老项目 `onLoad` 里 `wx.getSystemInfo` 取 windowHeight 供分页，新项目改走 `onReachBottom`，属等价实现，不算缺失。）

---

## 三、订单详情页 detail

### 9. handleQuanData 丢失 pageRef
- 老项目 `handleQuanData` 传 `pageRef: _this` 给券组件（`detail/index.js:34`）。
- 新项目未传 `pageRef`（`detail.vue:49-54`）。
- 影响：若 mc-quan 依赖 pageRef 回调宿主页面（如核销后刷新），新项目可能失效；需结合 mc-quan 实现确认，优先级中低。

---

## 四、支付结果页 payresult / 组件
- payresult：两版逻辑等价（返回首页 / 查看订单）。
- lottery-countdown、mc-popsession：逻辑等价迁移，无老项目独有功能。
- 说明：老 `mc-popsession.wxml` 尾部还挂了两个 mc-confirm（支付失败/支付渠道提示），但其回调 `hideDiscountMcComformModel`/`hideChannelsConfirmModal` 在 .js 中并不存在，属老项目死代码，新项目移除无损失。

---

## 结论（按影响排序）
1. **新人专享整套逻辑缺失**（index）——功能级缺失，影响面最大。
2. **购后订阅消息授权缺失**（index）——触达能力缺失。
3. **自定义计价积分少乘张数**（index）——金额计算回归 bug。
4. **订单状态颜色高亮失效**（order）——展示回归。
5. onShow 不刷新 / 无下拉刷新（index）、单价 0 元展示、订单图裁剪参数、detail 的 pageRef——次要。
