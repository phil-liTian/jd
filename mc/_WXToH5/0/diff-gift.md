# gift 模块：老项目领先 / 新项目缺失清单

> 对比对象
> - 老项目（微信原生）：`Mallcoo.Weapp.Mall/views/gift`
> - 新项目（uni-app）：`uni-mall-cli/src/v/marketing/gift`
>
> 说明：仅列「老项目有、新项目缺失或实现不完整」的方向；新项目额外新增（processing 防重复、textarea maxlength 等）已忽略。

## 优先级要点汇总

| # | 页面 | 领先点 | 影响 | 优先级 |
|---|------|--------|------|--------|
| 1 | index/detail | 限时兑换「倒计时」整套（含定时器/校准/清理）缺失 | 距开始/结束倒计时不显示 | 高 |
| 2 | confirm | 图形验证码（Captcha）整套缺失 | 开启验证码的礼品无法兑换 | 高 |
| 3 | confirm | 优惠券/权益（mc-discount）整套缺失 | 无法用券抵扣、不上送 RightsList | 高 |
| 4 | detail | 物流礼品默认收货地址预加载缺失 | 默认地址不自动带出 | 高 |
| 5 | detail | 到货提醒微信订阅消息授权(msgkey 801)缺失 | 到货通知形同虚设 | 高 |
| 6 | redeemcode | 未登录/token 失效跳转缺失 | 未登录点兑换流程中断且丢失兑换码 | 高 |
| 7 | order/detail | 「抵扣金额/支付金额」明细缺失 + 「总价」口径改错 | 用券订单金额展示错误 | 高 |
| 8 | address/manage | 删除后错删列表第一项（确定性 bug） | 删除后界面错乱 | 高 |
| 9 | index/giftlist/order/list | `navigationBarHeight` 未定义 | 高度计算/吸顶失效 | 中高 |
| 10 | confirm | 订阅消息(msgkey 800) + 兑换数量取值来源差异 | 收不到推送、数量可能不准 | 中 |
| 11 | index | 限量库存售罄判断、Labels 标签、分类图标、微信广告参数缺失 | 售罄可点、标签/图标/广告缺失 | 中 |
| 12 | detail | 客服台礼品分支(m==-1000)、海报自适应、分享参数缺失 | 专属提示丢失、海报/分享退化 | 中 |
| 13 | apply/refund-detail | `jifen` 由动态配置改成硬编码「积分」；退款进度条高亮反转 | 积分名不随商场配置、进度可视化误导 | 中 |
| 14 | 多页 | 接口失败 toast 被注释、mc-statistics 埋点移除 | 静默失败、统计缺失 | 中低 |

---

## 一、确认订单（confirm.js/wxml → confirm.vue）差异最大

1. **图形验证码（Captcha）整块缺失**：老 `getGiftInfoDetail` 中 `IsCaptcha` 时 `getGiftInfoDetail:182-184` 拉验证码，`getCaptch`(397-417)、`captchTextarea/captchkeyConfirm/captchkeyCancel`(382-396)、`confirmChange` 弹框(443-448) 并带 `CaptchaVCode/CaptchaKeyword`(466-469)、WXML modal(102-107)；新 `confirm.vue` 全无，`DoExchange`(542-551) 无验证码参数。→ 开启验证码的礼品兑换失败/被风控拦截。
2. **优惠券/权益（discount）整块缺失**：老 WXML `42` `<mc-discount>`，`discountRefresh`(238-247)、优惠/合计展示(53-67)、`confirmChange` 取 `getRightsModelList()` 传 `RightsList`(453,462)；新无 mc-discount、`DoExchange` 无 `RightsList`。
3. **订阅消息(subscribeMessage msgkey 800)缺失**：老 `subscribeMessageConfig`(34-39)、`confirmChange` 取 `AuthApplyId`(452) 传入 `DoExchange`(464)；新无。
4. **兑换数量取值来源差异（潜在 bug）**：老提交 `c: selectComponent('#mcCount').getInput()`(457) 取组件实时值；新 `c: this.buyCount`(545)，手动编辑输入框而 `callbackA` 未同步时数量可能不准。

> 地址确认弹框、未开卡提醒、-909 重试、320 鉴权跳转等新版已覆盖。

## 二、礼品首页/列表（index.js/wxml → index.vue）

1. **「倒计时」整套缺失**：老 data `dateNow/timeDiff/intervalStarted/setTimeInterval/isShowCountdown`(44-47)，`getData` 解析 `IsShowCountdown/ExchangeStartTime/ExchangeEndTime/CurrentTime`(204-247)，`handleInterval/timeInterval/wen/countDown`(288-357)，`onShow` 校准续跑(650-657)、`onHide/onUnload` 清理(666-681)，WXML 距开始/结束天时分秒(82-91)；新完全无。
2. **限量库存售罄判断缺失**：老 push `LimitStockType/LimitStockCount`(236-237)，WXML 用 `LimitStockCount<=0` 判售罄(81,93)；新仅用 `stock<=0`。→ 限量抢完仍可点进。
3. **商品标签 Labels 缺失**：老 push `Labels`(238)+WXML tags(94-96)；新无。
4. **分类图标图 + 首项默认图缺失**：老 `basicInit`(534,537-539) 设 `imgURL` 与第 0 项默认图，WXML `<image>`(65)；新计算了 imgURL(608) 但模板只渲染文字，无 `<image>`、无默认图。
5. **推荐位微信广告参数缺失**：老 mc-featured 传 `recommendData/wechatAdID/WechatAdType`(28)；新只传 linkUrl/customStyle/imgUrlList。
6. **`navigationBarHeight` 未定义（疑似 bug）**：模板(6,29)、`onPageScroll`(283) 引用 `this.navigationBarHeight`，data()(116-171) 未定义 → `calc(100vh - undefinedpx)` 异常。
7. `getRecommend` 缺 `AppId`(723→730-735)；「即将开始」标签缺 `!isShowCountdown` 守卫。

## 三、礼品单列表（giftlist）

1. **onShow 未刷新订单详情**：老同时调 `getdata()+giftOrderDetail()`(193-196)；新只 `getdata()`(262-264) → 从退款页返回后 `recordInfo` 不刷新，底部退款按钮显示条件停留旧状态。
2. 券码弹窗数据缺 `pageRef/pageUrl`：老 `codeBtnClicked` 传(133-137)；新注释掉(205-210)。
3. tab 吸顶改为静态：老 `top:navigationBarHeight`(6)；新 `position:static`(4)。
4. `res.d` 空值保护变弱：老 `res!=null && res.d!=null`(83)；新 `if(res)` 后直接 forEach(154-156)。

## 四、礼品详情（detail.js/wxml → detail.vue）

1. **「倒计时」整套缺失**：老 data(54-57)、`getGiftInfoDetail`(281-284,323-325)、定时器(358-422)、`onHide/onUnload`(110-125)、WXML tag3(28-35)；新全无。
2. **物流礼品默认地址预加载缺失**：老 `ExpressType==1` 时 `getDefaultShippingAddress()`(331-333,657-690) 写 cookie `_SelShippingAddress`；新无该函数与调用。
3. **到货提醒微信订阅消息(msgkey 801)缺失**：老 `subscribeMessageConfig`(46-51)、`doArrivalNotice`(613-621) 取 `AuthApplyId` 提交；新(710-716) 不请求订阅、不传 AuthApplyId。
4. **客服台礼品分支(m==-1000)缺失**：老 errorCallback(342-348) 设 `isServiceGift` 弹专用 mc-confirm(WXML 225-226)、`serGiftConfirm` 返回上页(423-427)；新不处理 -1000。
5. **分享海报生成退化**：老用 `getImageInfo` 探测宽高决定 `isSquareGoodsImg`(285-311)、`GetWxaShortCodeV2`、字段 `Name`；新硬编码 `750x750`(521-530)、降为 `GetWxaShortCode`(V1)、字段改 `shareTitle`。
6. `onShareTimeline` 缺 query（gid/mid/pageUrl）(150-155→387-391)。
7. `ShareContent.Photo` 未用作海报主图(199-201)。
8. `checkToken` 变更后强制重新登录守卫缺失：老 `!getAuthToken() || checkToken != getAuthToken()`(766)；新只判 `!getAuthToken()`(789)。
9. 优惠券详情弹窗模板缺失（老 WXML 164-188，触发点未见，影响低）。
10. 错误处理小瑕疵：`res.m===320` 鉴权后未 return，多弹一条 toast(537-541)。

## 五、地址类（addindex / fillindex / manageindex）

> 三页老项目均无微信 `chooseAddress`，不构成差异。

**新增地址列表 addindex**
1. 接口失败 toast 被删：老独立 `errorCallback` toast(121-124)；新 else 分支 toast 被注释(136-139)，静默失败。
2. 列表 key 由 `item.ID` 退化为 `index`(8→7)。

**填写/编辑 fillindex**
3. 旧地址缺 `ProvincialAreasNew`（无编码）时「选择地区」文本不回显：老 `getAreaData` 回调总执行并 `setData initAddr`(138-152)；新 `initAddr` 只在 `areaCodesWrong` 事件里赋值(173-184)，而该事件仅当传入编码时才 emit → 历史数据地区不回显。
4. 选择器「重复打开」防护丢失(182-185→166-169)。
5. 打开选择器未传当前地址文本作默认定位(186-189)，取决于组件实现，风险低。

**地址管理 manageindex**
6. **删除后本地列表移除逻辑改坏（最严重）**：老用 `findIndex(item.ID==id)` 取下标 splice(146,152-153)；新(188-227) `throttle(async(id)=>{})()` 立即无参调用 → `id` 为 undefined，且用 `find`(返回对象)当下标 `splice(addItem,1)` 等价 `splice(0,1)` → **删掉列表第一项而非被删项**，cookie 也不清。服务端删对了、前端删错了。
7. 删除 throttle 现建现调防抖失效；`$axios` 丢了老项目 `invokeAPI(...,1)` 的标志位(175)。
8. 接口失败 toast 被注释(101-104→141-144)。

## 六、兑换码（redeemcode/index + list）

**index**
1. **未登录/token 失效处理缺失（重要）**：老 `exchange` 有 `tokenInvalid` 回调(133-141)，token 失效时把兑换码拼进 url 后 `goAuthPage` 跳登录，回来带回兑换码继续；新整体注释掉(173-180)。→ 未登录点「立即兑换」流程中断且丢失兑换码。
2. `getConfig` 错误处理缺失：老 `errorCallback: showToast(res.e)`(66-69)；新(101-117) 无错误分支，接口失败 `res.d` 为 undefined 执行 `data.Photo` 报错。

**list**
- `gotoPage` 方法两边都缺失（老 bug，非新版遗漏，不算领先）。
- 成功判断 `res.d`(84) vs successCallback，行为基本一致，无回归。

## 七、订单详情 / 列表 / 退款（order + refund）

**订单详情 detail.js/wxml → detail.vue**
1. **缺「抵扣金额/支付金额」两行明细（最重要）**：老 `handleData` `DiscountMoney>0` 时 push「抵扣金额」「支付金额」(322-336)；新完全删除。
2. **「总价」口径改错**：老 `GiftPayType==1` 用 `AllMoney`(原价，220-223) 并 `numSeparateFormat` 格式化(137-138)；新改用 `PayMoney`(实付，297-300)，不读 AllMoney/DiscountMoney。
3. 丢失「兑换方式 ExchangeMethod」字段回退(406-409→496-498)。
4. 缺快递订单「礼品单」固底按钮(WXML 73-75)；券包 footer 去掉 `ExpressType==0` 限定(69→64)会在快递订单误显示。
5. 价格模板 `PayMoney>0` 守卫与「0元」兜底丢失(20-27→16-19)。
6. 「查看付款明细」少 `PayMoney>0` 守卫(61→57)。
7. `formatImgUrl` 图片参数简化 `(750,375,4,80,'jpg')`→`(750,375,4)`(129,131→192,195)。
8. mc-statistics 埋点移除(121)。

**订单列表 list.js/wxml → list.vue**
1. **`navigationBarHeight` 未定义**：模板(10) `calc(100vh - navigationBarHeight px)`，data()(101-149) 未定义 → 滚动区高度异常。
2. **`wx:else` 误留在 Vue 模板**：老 `<block wx:else>`(47)；新 `<template wx:else>`(46) 未改 `v-else` → `isPartRefund` 为 true 时排他失效，RefundStatus 分支可能重复渲染。
3. mc-statistics 埋点移除(129)。

**退款申请 apply/index → apply.vue**
1. `jifen` 由 `getApp().globalData.jifen`(133-135) 改成硬编码 `'积分'`(206)（同项目 detail/list 用动态 `this.ext.jifen`，唯独 apply/refund-detail 写死）。
2. mc-statistics 埋点注释掉(52)。

**退款详情 refund/detail → refund/detail.vue**
1. `jifen` 同样硬编码 `'积分'`(24-27→94)。
2. **进度条第一段连接线高亮逻辑反转**：老 `Status==10 ? 'dis' : ''`(27)（待审核时未激活）；新 `Status==10 ? '' : 'dis'`(27) → 待审核反而显示已连通，误导。
3. mc-statistics 埋点注释掉(69-70)。

> 订单详情/列表被删的「退款售后」弹层在老版是死代码(isFadeIn 从未启用)，影响很小。
