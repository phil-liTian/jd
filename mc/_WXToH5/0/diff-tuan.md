# tuan（拼团）模块：老项目领先 / 新项目缺失清单

> 对比对象
> - 老项目（微信原生）：`Mallcoo.Weapp.Mall/views/tuan`
> - 新项目（uni-app）：`uni-mall-cli/src/v/marketing/tuan`
>
> 说明：仅列「老项目有、新项目缺失或实现不完整」的方向；新项目额外新增（posterdata、按平台算 DataSource、图片 `_raw` 高清等）已忽略。

## 优先级要点汇总

| # | 页面 | 领先点 | 影响 | 优先级 |
|---|------|--------|------|--------|
| 1 | create/detail/order | 会员卡等级折扣（MemberCardDiscount/VIP）整套缺失 | 折扣不展示、下单不传参、按原价计费 | 高 |
| 2 | payresult | 未成团「扫码凑团二维码」缺失 | 好友无法扫码入团，核心凑团转化断裂 | 高 |
| 3 | detail(tuandetail) | 「查看券码/核销」弹窗被整体移除 | 团购单核销入口丢失 | 高 |
| 4 | create/detail | 拼团订阅消息(msgkey 102)缺失 | 收不到成团/拼团结果推送 | 高 |
| 5 | order/index | 上拉分页「加载更多」失效 | 订单列表只能看第一页 | 高 |
| 6 | refund/detail | 无退款单时「跳转申请页」被外层判断吞掉 | 无退款记录用户停在空白页 | 高 |
| 7 | detail | 发券状态 getCouponStatus / 发券失败重建券列表缺失 | 发券异常状态不可见 | 中高 |
| 8 | index | 推荐位多图+微信广告、页面级组件（统计/弹窗/浮动广告/浮动导航）缺失 | 推荐位与运营位失效 | 中高 |
| 9 | create | 下单参数 `IsSupportShareProfit`、支付弹窗传 `PayOrderId`→`OrderId` 改错 | 分销链路失效、支付可能取不到信息 | 中高 |
| 10 | index/detail/order | navigationBarHeight 未定义、scroll-view→view | 吸顶定位错乱、滚动交互变化 | 中 |
| 11 | 各页 | 分享 path+cid 注入、onShareTimeline query、AllowShare、tapProxy 埋点缺失 | 分享回流与统计缺失 | 中 |
| 12 | create | limitStr 限购文案不完整且未渲染、支付按钮「支出」错别字 | 限购提示缺失、文案错误 | 中低 |

---

## 一、下单页 create（create.js/wxml → create.vue）

1. **会员卡等级折扣（MemberCardDiscount）整套缺失（严重）**：老 data `cardId/isVipCard/discountData`(42-44)、`onLoad` 读 `cardId/IsVipCard`(734-735)、getdata 选卡(182-190)、`confirmact` 折扣计算(68-73)、`switchOn` 折扣分支(92-105)、`calculate` 折扣(550-553,651-677)、`createOrderHandle` 传 `PaidMemberCardLevelId/MemberCardLevelId` 与 `TuanPrice=discountData.Price`(338-341)、WXML 小计/会员优惠/积分抵扣/合计(60-80) 与会员卡价(15,19)；新 `create.vue` 全部去掉，`createOrderHandle`(416-430) 不传会员卡参数、按原价计费。
2. **拼团订阅消息(msgkey 102)缺失**：老 `subscribeMessageConfig`(36-41)，`createOrder` type==2 时先 `subscribeMessage()→requestSubscribeMessageByMsgkey(102)` 再下单(285-294)；新直接 `createOrderHandle()`(394-415)。
3. **下单参数 `IsSupportShareProfit: true` 缺失**(309→418-430)。→ 分销/返利链路可能不生效。
4. **支付弹窗取单传参改错 + isShow 丢失**：老成功后 `accquireOrderInfo(res.d.PayOrderId)`(352)、`paytab` 置 `isShow:true`(706-709)、WXML `mc-poppay isShow`(117)；新传 `res.d.OrderId`(473)、`paytab` 只置 `showMask=false` 无 isShow(748-750)。→ 支付弹窗可能取不到支付单信息或不弹出。
5. 支付按钮文案错别字：创建支付单失败时 `payButtonTitle` 老为「支付」(368)、新误写「支出」(484)。
6. 限购文案 `limitStr` 不完整且未渲染：老含日/周/月/**单笔(SingleBuyLimit)**/最多可购(166-171) 并渲染(WXML 33)；新漏 `SingleBuyLimit`(320-324)、`limitStr` 未在 data 声明（对 undefined 赋值→「undefined…」）、模板改成写死「（可购买数量:maxLimit件）」(31)。
7. 购买次数上限取值字段不一致：老 `bLiParams.BuyableQuantity`(157) → 新 `data.BuyLimit`(315)，若接口无该字段可能 NaN/0。

## 二、订单列表 order/index（index.js/wxml → index.vue）

1. **上拉分页「加载更多」失效（严重）**：老 `loadMore(){getList(false)}`(349-351)、WXML `scroll-view bindscrolltolower="loadMore"`(16)；新外层 `<view scroll-y>` 无 `@scrolltolower`(13)、页面级 `onReachBottom` 生命周期为空(185)、真正的 `onReachBottom` 被写进 `methods`(441-443) 永不触发。→ 只能加载第一页(count=5)。
2. 加载中 Loading 提示缺失(67-74→187-239)。
3. `navigationBarHeight/windowHeight` 未定义：模板用 `top:navigationBarHeight+px`(6) → `top:undefinedpx`，data()(79-129) 未定义。
4. 待支付订单支付跳转分支被注释(160-177→275-288)，两者最终都进详情页，影响较小，但新老支付链路判断能力丢失。

## 三、拼团详情 detail + tuandetail（detail.js/wxml, tuandetail.* → detail.vue, tuandetail.vue）

1. **[拼团单列表] 「查看券码/核销」弹窗整体移除**：老 `quanData/quanListScroll/isShowCoupoonCode`(40-41)、`codeBtnClicked`、`quanModalClose/Open`(192-204)、WXML 查看券码按钮(30-38)、兑换券弹窗 + `mc-quan` 核销组件(85-99)；新 `tuandetail.vue` 只展示 `CardVcode` 文本，第 29 行注释「bindtap='codeBtnClicked' 暂时隐藏」，核销全缺。
2. **[订单详情] 会员优惠/付费会员折扣(VIP)整块缺失**：老算 `isVipCard/disPrice`(358-365)、WXML 会员优惠行 + VIP 图标(33-37)；新 `handel_item` 无该逻辑，模板只有拼单优惠/积分抵扣(26-33)。
3. **[订单详情] 拼团付款前订阅消息(msgkey 102)缺失**：老 `subscribeMessageConfig`(38-43)、`paytabHandle` 在 `TuanType==2` 时 `await requestSubscribeMessageByMsgkey(102)` 再付款(700-707)；新无 `paytabHandle`，模板直接 `@tap="paytab"`(133)。
4. **[订单详情] 发券状态提示 getCouponStatus/couponStatus 缺失**：老映射「未发券/发券失败/部分发券/发券中」(127-152) 并展示(WXML 47)；新无。
5. **[订单详情] 发券失败(SendCouponStatus==20)重建券列表缺失**：老 `getTuanDetail` 判断后调 `handelDetailGoods`(191-193,570-586)；新无该分支与函数。
6. [订单详情] 已支付-非拼团分支券组件参数不全：老传 `pageRef/longTouch/quanList`(540-550)、WXML 长按提示(84)；新只传 maxDisplay/BusinessIDList/showCustomCode/pageUrl(813-821)。
7. [订单详情] 点击商品跳转团购详情缺失：老 `gotoDetail`(WXML 9,js 1147-1150)；新无 `@tap` 与方法。
8. [订单详情] `onShareTimeline` 缺 query(oid/changeMid)(1084-1089→974-978)。
9. [订单详情] `AllowShare` 控制分享菜单缺失(187)。
10. [拼团单列表] 退款箭头颜色 `arrowClass` 缺失(86,174,WXML 57)，纯视觉。
11. [订单详情] `getTuanQrCodeConfig` 用 `MallId: this.mid`(998) 疑似取空（同文件其它处用 `this.$store.getters.mid`），需核实全局 mixin。
12. [订单详情] 海报分享由本地 canvas(823-1067,WXML 143-168) 改为 `mc-share` 组件，需验证长按保存海报/二维码绘制是否对等。

## 四、拼团支付结果 payresult（result.js/wxml → payresult.vue）

1. **未成团「扫码凑团二维码」整体缺失（高）**：老未成团分支有「扫描右方二维码参与拼团」+ `<image src="{{tuanDetail.qrShare}}">`(WXML 46-53)，`getTuanDetail` 构建 `qrShare`(GetWxaShortCodeV2, 215-224)；新注释掉(46-48) 且 `getTuanDetail`(382-451) 不生成 qrShare。→ 差 N 人成团时无扫码入团入口。
2. **AllowShare 分享开关缺失**：老 `AllowShare ? showShareMenu() : hideShareMenu()`(248)；新无。
3. **getShareData 丢失分享标题 Title**：老 `shareData=data`(含 Title/Picture)(185-190)；新只取 imageUrl(367-381)，标题改依赖仅成团才跑的 `getGroupDetail`(358)。
4. `onShareTimeline` 丢失 query(oid/changeMid)(726-731→530-534)。
5. `onShareAppMessage` 非成团分享 path 不完整：老每次动态构建 `tuan/detail?tid(&gid)`(713-725)；新直接 `return this.shareData`(227-230)，path 仅成团时构建。
6. 自定义 canvas 海报生成与保存相册整套缺失(canvasT/saveFile/getCanvasImg/drawImg 等，WXML 82-107)，改为 `mc-share`，需确认对等。
7. mc-featured 缺 `WechatAdType/wechatAdID/needReLaunch/imgName`(74→86)。
8. getRecommend 缺 `AppId`(336→515-519)。
9. 用户信息授权处理缺失(472-497,657)，可能已由全局登录接管，优先级低。

> 附：新 `getTuanQrCodeConfig`(555) 用 `this.mid` 而非 `this.$store.getters.mid`，可能 undefined，需核对。

## 五、拼团首页 index（index.js/wxml → index.vue）

1. **推荐位「多图模式 + 微信原生广告」整体缺失（严重）**：老 `getRecommend` 读 `ShowType/ResUrlModelList(多图)/currentCategoryImageName(标题)/wechatAdID/WechatAdType`(268-290)、WXML 按 ShowType 分多图/单图(34-39)；新只设单图 `currentCategoryImage/resUrl`(667-694)、模板单个 mc-featured(31)。
2. **页面级组件全缺失（严重）**：`mc-statistics`(埋点)、`mc-popad`(弹窗广告)、`mc-floatad`(浮动广告)、`mc-floatnavi-global`(全局浮动导航)（WXML 352-355），新一个都没有。
3. **分享 path + 分类 cid 注入缺失（严重）**：老 `replaceCidWithRegex`(561-576) + `onShareAppMessage`(581-594) 把 categoryID 注入分享 URL；新 `onShareAppMessage`(455-457) 仅返回 title/imageUrl，`shareData` 无 path、无 cid，`replaceCidWithRegex` 不存在。
4. 点击埋点 `tapProxy + data-eventarg`(TuanClickTuanGroup/TuanClickTuan)缺失(WXML 11,46,169→8,37,160)。
5. `navigationBarHeight/windowHeight` 未在 data 定义(36-37)，模板仍引用 `wrapStyle`(4)、`navigationBarHeight`(6)，需确认全局 mixin。
6. 列表容器 `scroll-view`+`loadMore`(WXML 31)→ 普通 `view`+页面 `onReachBottom`(28,804-806)，`loadMore` 已删。
7. `getRecommend` 无数据时未清空旧推荐图(286-290)，切分类残留脏数据。
8. 大图模式活动标签由 `idx2<5`(WXML 158) 减为 `idx2<3`(148)，少显示 2 个。
9. `getRecommend/getList` 错误处理弱化(239-245,292-294)，无 try/catch，网络异常卡加载中。

## 六、退款 refund（apply/index, applydetail → apply.vue, detail.vue）

1. **无退款单时「跳转申请页」被外层判断吞掉（功能失效）**：老 `if(!res) return` 后 `res.d==null||RefundOrder==null` 时 redirect 到 `/Refund/Apply`(24,27-29)；新把整段包在 `if(res.m===1 && !isNullOrEmpty(res.d))`(154) 内，`res.d` 为空时进不去 if，跳转分支(158-161)永不执行。→ 无退款记录用户停在空白页。
2. **会员优惠(isVipCard/disPrice)计算与展示整体丢失**：老申请页(48-63,payment-=disPrice 61-63)+WXML(29-33)、详情页(60-76)+WXML(29-34)；新 apply.vue(179-196)/detail.vue(199-216) 全无，模板删掉「会员优惠」行。→ 会员订单实付金额偏高。
3. **提交防重复节流(throttle)失效**：老 `poparch: common.throttle(function(){...})`(138) 定义时创建一次；新 `poparch(e){ this.$common.throttle(()=>{...})() }`(249-266) 现建现调 → 快速连点可能重复提交退款单。
4. 统计埋点 mc-statistics 缺失，尤其详情页带 `title/signid/hasRef` 参数(申请页 WXML 72、详情页 70-72)。
5. mc-head 缺 `backdelta/homeurl`(3)，返回层级/首页兜底可能不一致。

> 退款原因、RefundNum、退款金额、`ResetApply` 撤销/重新申请、状态码 10/30/40/90 按钮态均已完整迁移。
