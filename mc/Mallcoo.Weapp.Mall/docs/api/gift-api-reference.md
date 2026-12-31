# 礼品模块（views/gift）接口调用清单

> 本文档沉淀 `views/gift` 目录下各业务页面调用的后端接口清单。每个接口独立成段，便于 Dify 切片检索。

## 模块概览
礼品模块共 8 个子模块：
- `index/` 礼品首页：分类、列表、推荐位、分享数据、会员积分
- `detail/` 礼品详情：详情渲染、会员卡校验、到货通知、地址、兑换校验
- `confirm/` 兑换确认：详情、会员卡、地址、验证码、提交兑换
- `giftlist/` 礼品列表：订单内券码列表、退款状态展示
- `order/` 订单：列表分页、订单详情、支付结果
- `redeemcode/` 兑换码：兑换码配置、提交兑换、兑换记录
- `refund/` 退款：退款申请、退款详情
- `address/` 收货地址：列表选择、新增编辑、管理删除

8 个子模块均调用后端接口，无纯辅助文件。

## API 根路径约定
- `ApiRootUrl_Gift` → `{domain}api/gift/`，礼品主域名，用于礼品详情、列表、订单、退款、兑换码、会员卡、到货通知等接口
- `ApiRootUrl_User` → `{domain}api/user/`，用于收货地址列表、详情、新增、删除
- `ApiRootUrl_Content` → `{domain}api/content/`，用于推荐位查询
- `ApiRootUrl_Home` → `{domain}api/home/`，用于商场信息查询（客服电话）

---

## giftmanager/GetGiftInfoList
- **调用文件**：`views/gift/index/index.js`
- **调用方法**：`getData`
- **所属模块**：礼品首页
- **触发时机**：`onShow` 后由 `basicInit`/`filterCatekey`/`getPointData`/`getSortData`/`getCanExchangeData`/`loadMore` 触发，支持首次加载与分页
- **请求参数**：
  - `mid`(string, 商场ID)
  - `pi`(int, 页码，从1开始)
  - `ps`(int, 每页数量，默认10)
  - `cid`(string, 分类ID，0为全部)
  - `bs`(string, 积分排序，0升序1降序)
  - `ce`(int, 是否仅看可兑换，0全部1可兑换)
- **关键字段**：`d`、`id`、`n`、`p`、`tn`、`iht`、`b`、`PayMoney`、`PayType`、`IsVipPrice`、`DiscountBonus`、`DiscountPayMoney`、`MarketPrice`、`sc`、`ExchangeStartTime`、`ExchangeEndTime`、`CurrentTime`、`IsShowCountdown`、`IsAboutBegin`、`LimitStockType`、`LimitStockCount`、`Labels`
- **业务用途**：分页拉取礼品列表。处理礼品图片、积分/现金价（含会员价）、库存、兑换起止时间、倒计时、活动标签，分页追加到列表并启动倒计时定时器。

---

## giftmanager/GetGiftCategoryList
- **调用文件**：`views/gift/index/index.js`
- **调用方法**：`basicInit`
- **所属模块**：礼品首页
- **触发时机**：`onLoad` 时初始化获取分类
- **请求参数**：
  - `mid`(string, 商场ID)
- **关键字段**：`d`、`ID`、`n`、`p`、`isp`
- **业务用途**：拉取礼品分类列表。处理分类图标与选中态，若 URL 带 `cid` 则定位到对应分类，否则加载全部礼品。

---

## giftmanager/GetMallCard
- **调用文件**：`views/gift/index/index.js`、`views/gift/detail/detail.js`、`views/gift/confirm/confirm.js`
- **调用方法**：`getMallCard`
- **所属模块**：礼品首页、礼品详情、兑换确认
- **触发时机**：首页 `onShow` 已登录时调用；详情页 `getGiftInfoDetail` 成功且已登录时调用；兑换页 `getGiftInfoDetail` 成功后调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ISRealBonus`(bool, 是否查询真实积分，固定true)
- **关键字段**：`Bonus`、`CacheBonus`、`CardTypeID`
- **业务用途**：查询用户商场会员卡与积分余额。首页用于顶部积分展示；详情页用于校验卡等级是否满足兑换条件；兑换页用于校验积分是否充足并计算兑换金额。

---

## giftmanager/GetShareContent
- **调用文件**：`views/gift/index/index.js`
- **调用方法**：`getShareContent`
- **所属模块**：礼品首页
- **触发时机**：`onLoad` 时调用一次
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`Title`、`Photo`
- **业务用途**：获取礼品首页分享数据，用于`onShareAppMessage`与`onShareTimeline`的标题与封面图。

---

## Recommend/GetRecommend
- **调用文件**：`views/gift/index/index.js`
- **调用方法**：`getRecommend`
- **所属模块**：礼品首页
- **触发时机**：`onShow` 时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ModuleID`(int, 模块ID，固定8)
  - `RefID`(string, 关联ID，空)
  - `SubModuleID`(int, 子模块ID，固定81)
  - `AppId`(string, 小程序AppId)
- **关键字段**：`Photo`、`Title`、`ResUrl`、`ResUrlModelList`、`WechatAdID`、`WechatAdType`
- **业务用途**：查询礼品首页推荐位广告素材，用于展示顶部 banner。

---

## giftmanager/GetGiftInfoDetail
- **调用文件**：`views/gift/detail/detail.js`、`views/gift/confirm/confirm.js`
- **调用方法**：`getGiftInfoDetail`
- **所属模块**：礼品详情、兑换确认
- **触发时机**：详情页 `onShow` 时调用；兑换页 `onShow` 时调用
- **请求参数**：
  - `mid`(string, 商场ID)
  - `gid`(string, 礼品ID)
  - `m`(string, 当前用户UID)
  - `did`(string, 优惠ID，兑换页传入；详情页不传)
- **关键字段**：`p`、`Photos`、`n`、`cn`、`WheelPlantingRate`、`IsWheelPlanting`、`DiscountPrice`、`DiscountPrices`、`MarketPrice`、`mtl`、`IsNeedVIPCard`、`VipCardName`、`CanExchange`、`NewPeopleCanBuy`、`IsShare`、`ShareContent`、`CouponList`、`ExchangeStartTime`、`ExchangeEndTime`、`CurrentTime`、`IsShowCountdown`、`ExpressType`、`IsCaptcha`、`sec`、`mcc`、`IsNeedConfirmTakePlace`、`istp`
- **业务用途**：礼品详情核心接口。详情页据此渲染头图轮播、价格（含会员价/折扣价）、限购规则、卡等级限制、分享海报、倒计时，并联动调用会员卡与默认地址；兑换页据此计算兑换数量、积分/现金价、验证码与地址逻辑，并联动调用会员卡与默认地址。

---

## giftmanager/ArrivalNotice
- **调用文件**：`views/gift/detail/detail.js`
- **调用方法**：`doArrivalNotice`
- **所属模块**：礼品详情
- **触发时机**：点击"到货通知/取消到货通知"按钮，弹出确认框后触发（`arrivalNotice` 节流）
- **请求参数**：
  - `mid`(string, 商场ID)
  - `gid`(string, 礼品ID)
  - `m`(string, 当前用户UID)
  - `ia`(int, 1设置到货通知，0取消)
  - `AuthApplyId`(string, 订阅消息授权ID，仅设置时传入，msgkey=801)
- **关键字段**：无（成功后回调）
- **业务用途**：设置或取消礼品到货通知。设置时先订阅消息(msgkey=801)再调用，成功后更新礼品详情的到货通知状态。

---

## giftmanager/GetDefaultShippingAddress
- **调用文件**：`views/gift/detail/detail.js`、`views/gift/confirm/confirm.js`
- **调用方法**：`getDefaultShippingAddress`
- **所属模块**：礼品详情、兑换确认
- **触发时机**：详情页 `getGiftInfoDetail` 成功且 `ExpressType==1`（快递类型）时调用；兑换页 `getGiftInfoDetail` 成功且 `ExpressType==1` 且无 cookie 地址时调用
- **请求参数**：无（空对象）
- **关键字段**：`ID`、`ShippingName`、`Mobile`、`ProvincialAreas`、`Address`
- **业务用途**：查询用户默认收货地址。详情页写入 cookie 供兑换页使用；兑换页直接展示并启用兑换按钮，无默认地址时禁用兑换。

---

## giftmanager/CheckForExchangeGift
- **调用文件**：`views/gift/detail/detail.js`
- **调用方法**：`checkForExchangeGift`
- **所属模块**：礼品详情
- **触发时机**：点击"立即兑换"按钮且已登录且卡等级校验通过时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `GID`(string, 礼品ID)
  - `UID`(string, 当前用户UID)
- **关键字段**：`m`（成功状态码）
- **业务用途**：兑换前校验礼品兑换资格。校验通过跳转兑换确认页（携带 `gid` 与 `did`），失败时 Toast 提示错误信息。

---

## giftmanager/GiftOrderDetail
- **调用文件**：`views/gift/giftlist/index.js`、`views/gift/order/detail.js`、`views/gift/refund/apply/index.js`
- **调用方法**：`giftOrderDetail`（giftlist、order/detail）、`getdata`（refund/apply）
- **所属模块**：礼品列表、订单详情、退款申请
- **触发时机**：礼品列表 `onShow` 时调用；订单详情 `onShow` 时调用、取消订单后再次调用刷新；退款申请 `onShow` 时调用
- **请求参数**：
  - `mid`(string, 商场ID)
  - `id`(string, 订单ID，giftlist/order/refund 均传订单ID)
  - `m`(string, 当前用户UID)
- **关键字段**：`OrderNo`、`CreateTime`、`Count`、`RealCount`、`RealFee`、`PayMoney`、`AllMoney`、`DiscountMoney`、`GiftPayType`、`Status`、`PayStatus`、`CountdownSeconds`、`Photo`、`Thumbnail`、`GiftName`、`GiftID`、`ExpressType`、`ShippingName`、`ShippingMobile`、`ProvincialAreas`、`ShippingAddress`、`TakePlace`、`IsShowTakePlace`、`ExchangeMethod`、`RefundOrderInfo`、`RefundStatus`、`RefundCount`、`RefundBonus`、`RefundAmount`、`IsAnyTimeRefund`、`CouponList`、`GiftCoupons`、`BusinessIDList`、`ReduceFeeStatus`、`SendCouponStatus`、`PayOrderId`
- **业务用途**：拉取礼品订单详情。处理订单状态文案(兑换中/待支付/兑换成功/已取消/兑换失败)、券码列表、退款状态、收货地址、倒计时、失败原因、抵扣金额，并联动调用券码组件与倒计时定时器；退款申请页用其展示商品图、单价、可退数量、退款明细列表。

---

## giftmanager/GetOrderItem
- **调用文件**：`views/gift/giftlist/index.js`
- **调用方法**：`getdata`
- **所属模块**：礼品列表
- **触发时机**：`onShow` 时调用，券码弹框确认后再次调用刷新，tab切换时按状态筛选重新调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OrderId`(string, 订单ID)
  - `QueryType`(string, 券状态筛选，""全部/"1"未使用/"2"已使用/"3"退款)
- **关键字段**：`d`、`Status`、`RefundId`、`OrderId`
- **业务用途**：拉取礼品订单内券码明细。处理券状态文案与颜色（退款审核中/退款中/退款审核驳回/退款成功/退款失败），并组装退款详情与退款申请跳转链接。

---

## giftmanager/GetGiftOrderList
- **调用文件**：`views/gift/order/list.js`
- **调用方法**：`getGiftOrderList`
- **所属模块**：订单列表
- **触发时机**：`onShow` 初次加载、`loadMore` 上拉加载、`selectedtab` 切换状态筛选
- **请求参数**：
  - `mid`(string, 商场ID)
  - `pi`(int, 页码，从1开始)
  - `ps`(int, 每页数量，默认10)
  - `m`(string, 当前用户UID)
  - `st`(string, 状态筛选，""全部/"2"待支付/"1"兑换成功/"12"兑换失败/"22"退款)
- **关键字段**：`d`、`ID`、`Thumbnail`、`Photo`、`OrderNo`、`Status`、`PayStatus`、`CountdownSeconds`、`RealFee`、`PayMoney`、`RealCount`、`IsHasRefund`、`RefundOrderInfo`、`GiftName`
- **业务用途**：分页拉取礼品订单列表。处理商品图、订单状态文案、待支付订单倒计时、退款状态(部分退款/已退款/兑换成功有退款)，并启动倒计时定时器。

---

## giftmanager/CancelGiftOrder
- **调用文件**：`views/gift/order/detail.js`
- **调用方法**：`cancelfunction`（用户主动取消）、`countdown`（倒计时结束自动取消）
- **所属模块**：订单详情
- **触发时机**：点击取消订单弹框的确认按钮；待支付订单倒计时结束自动触发
- **请求参数**：
  - `mid`(string, 商场ID)
  - `id`(string, 订单ID)
  - `m`(string, 当前用户UID)
  - `ito`(bool, 是否倒计时自动取消，仅倒计时结束时传true)
- **关键字段**：无（成功后重新拉取订单详情）
- **业务用途**：取消礼品订单。成功后 Toast 提示并重新拉取订单详情刷新状态。

---

## giftmanager/GetGiftPayOrder
- **调用文件**：`views/gift/payresult/result.js`
- **调用方法**：`getdata`
- **所属模块**：支付结果页
- **触发时机**：`onShow` 页面显示时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OrderID`(string, 订单ID)
- **关键字段**：`PayStatus`、`PayOrderId`
- **业务用途**：拉取支付结果。根据 `PayStatus` 处理支付中/支付成功/交易失败/支付失败文案与按钮（继续兑换/查看订单/重新支付），并支持调起支付组件重新支付。

---

## giftmanager/GetRefundAmont
- **调用文件**：`views/gift/refund/apply/index.js`
- **调用方法**：`calculate`
- **所属模块**：退款申请
- **触发时机**：`getdata` 成功后初始化调用、`callbackA` 数量变更时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OrderId`(string, 订单ID)
  - `Count`(int, 退款数量)
- **关键字段**：`GiftPayType`、`RefundBonus`、`RefundAmount`
- **业务用途**：根据退款数量计算可退金额。按兑换类型（纯积分/积分+现金）组装退款金额文案，并更新按钮可用状态。

---

## GiftManager/RefundOrder
- **调用文件**：`views/gift/refund/apply/index.js`
- **调用方法**：`poparch`（节流）
- **所属模块**：退款申请
- **触发时机**：点击"提交退款"按钮，校验退款数量为整数后触发
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OrderId`(string, 订单ID)
  - `Count`(int, 退款数量)
  - `Reason`(string, 退款理由，买家留言)
  - `DataSource`(int, 数据源，固定11)
- **关键字段**：`d.ID`（退款单ID）
- **业务用途**：提交退款申请。成功后跳转退款详情页 `a/gift/{mallId}/refund/detail?id={RefundOrderId}`。

---

## GiftManager/GetRefundOrder
- **调用文件**：`views/gift/refund/detail/index.js`
- **调用方法**：`giftOrderDetail`
- **所属模块**：退款详情
- **触发时机**：`onLoad` 时调用，重新申请退款后再次调用刷新
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `id`(string, 退款单ID)
- **关键字段**：`OrderNo`、`GiftName`、`GiftID`、`CreateTime`、`Count`、`RefundReason`、`GiftPayType`、`RefundBonus`、`RefundAmount`、`Status`
- **业务用途**：拉取退款单详情。处理退款金额（积分+现金）与退款状态文案（提交退款申请/退款审核驳回/退款中/已退款），并展示兑换编号、礼品名称、申请时间、申请数量、申请说明。

---

## GiftManager/ReapplyRefundOrder
- **调用文件**：`views/gift/refund/detail/index.js`
- **调用方法**：`reApply`（节流）
- **所属模块**：退款详情
- **触发时机**：点击"重新申请"按钮
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ID`(string, 退款单ID)
- **关键字段**：无（成功后重新拉取退款详情）
- **业务用途**：重新提交退款申请。成功后重新调用 `GetRefundOrder` 刷新退款详情状态。

---

## GiftManager/CancelRefund
- **调用文件**：`views/gift/refund/detail/index.js`
- **调用方法**：`cancelfunction`（节流）
- **所属模块**：退款详情
- **触发时机**：点击"取消退款"弹框的确认按钮
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `id`(string, 退款单ID)
- **关键字段**：无（成功后返回上一页）
- **业务用途**：取消退款申请。成功后 Toast 提示并返回上一页。

---

## Mall/Get
- **调用文件**：`views/gift/refund/detail/index.js`
- **调用方法**：`getMallData`
- **所属模块**：退款详情
- **触发时机**：`onLoad` 时调用一次
- **请求参数**：
  - `ID`(string, 商场ID)
- **关键字段**：`Telphone`
- **业务用途**：查询商场信息，获取客服电话，用于退款详情页"联系客服"弹框。

---

## giftmanager/DoExchange
- **调用文件**：`views/gift/confirm/confirm.js`
- **调用方法**：`confirmChange`（由 `click` 触发）
- **所属模块**：兑换确认
- **触发时机**：点击"确认兑换"按钮，校验登录/积分/地址/验证码后触发
- **请求参数**：
  - `mid`(string, 商场ID)
  - `gid`(string, 礼品ID)
  - `c`(string, 兑换数量)
  - `s`(string, 来源渠道，固定"11")
  - `cbu`(string, 兑换成功跳转URL前缀)
  - `exp`(object, 收货地址，快递类型传入)
  - `did`(string, 优惠ID)
  - `RightsList`(array, 优惠权益列表)
  - `IsSplitOrder`(bool, 是否拆单，固定true)
  - `AuthApplyId`(string, 订阅消息授权ID，msgkey=800)
  - `CaptchaVCode`(string, 验证码输入值，需验证码时传入)
  - `CaptchaKeyword`(string, 验证码Key，需验证码时传入)
- **关键字段**：`pid`（支付单ID，非空则需调起支付）、`oid`（订单ID）
- **业务用途**：提交礼品兑换。成功后若有支付单则调起支付组件 `popPay`，无支付单则 Toast 提示兑换成功并跳转订单详情；错误码320跳转登录，-909提示服务繁忙。

---

## GiftManager/GetVCode
- **调用文件**：`views/gift/confirm/confirm.js`
- **调用方法**：`getCaptch`
- **所属模块**：兑换确认
- **触发时机**：`getGiftInfoDetail` 成功且 `IsCaptcha==true` 时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`Image`、`Keyword`
- **业务用途**：获取兑换验证码图片与Key，用于 `DoExchange` 的验证码校验。

---

## RedeemCode/GetRedeemCodeConfig
- **调用文件**：`views/gift/redeemcode/index.js`
- **调用方法**：`getConfig`
- **所属模块**：兑换码
- **触发时机**：`onLoad` 时调用一次
- **请求参数**：
  - `mid`(string, 商场ID)
- **关键字段**：`Photo`
- **业务用途**：查询兑换码页面配置，获取顶部 banner 图。

---

## RedeemCode/DoRedeem
- **调用文件**：`views/gift/redeemcode/index.js`
- **调用方法**：`exchange`
- **所属模块**：兑换码
- **触发时机**：点击"立即兑换"按钮，校验兑换码非空后触发
- **请求参数**：
  - `mid`(string, 商场ID)
  - `c`(string, 兑换码)
  - `oid`(string, 用户OpenID，优先小程序OpenID)
  - `_s`(int, 来源渠道，固定9)
- **关键字段**：`PageUrl`（兑换成功跳转URL）
- **业务用途**：提交兑换码兑换。成功后展示兑换成功弹框，点击确认跳转 `PageUrl`；Token 失效时跳转登录页并携带兑换码参数。

---

## RedeemCode/GetRedeemRecords
- **调用文件**：`views/gift/redeemcode/list.js`
- **调用方法**：`getRecords`
- **所属模块**：兑换记录
- **触发时机**：`onLoad` 初次加载、`loadMore` 上拉加载更多
- **请求参数**：
  - `mid`(string, 商场ID)
  - `oid`(string, 用户OpenID)
  - `pi`(int, 页码，从1开始)
  - `ps`(int, 每页数量，默认10)
- **关键字段**：`CreateTime`、`PageUrl`
- **业务用途**：分页拉取兑换码兑换记录。处理创建时间格式化，无数据时展示空态，加载完成显示"以上为全部"。

---

## user/GetShippingAddressList
- **调用文件**：`views/gift/address/addindex.js`、`views/gift/address/manageindex.js`
- **调用方法**：`getShippingAddressList`
- **所属模块**：地址选择、地址管理
- **触发时机**：地址选择页 `onLoad` 与 `onShow` 时调用；地址管理页 `onReady` 与 `onShow` 时调用
- **请求参数**：无（空对象）
- **关键字段**：`ID`、`ShippingName`、`Mobile`、`ProvincialAreas`、`Address`、`IsDefaultAddress`
- **业务用途**：查询用户收货地址列表。处理手机号中间四位隐藏，列表为空时跳转新增地址页。

---

## user/GetShippingAddress
- **调用文件**：`views/gift/address/fillindex.js`
- **调用方法**：`getShippingAddress`
- **所属模块**：地址编辑
- **触发时机**：`onLoad` 时若 `id` 大于0则调用（编辑模式）
- **请求参数**：
  - `ID`(string, 地址ID)
  - `UID`(string, 当前用户UID)
- **关键字段**：`ID`、`ShippingName`、`Mobile`、`Post`、`ProvincialAreas`、`ProvincialAreasNew`、`Address`、`IsDefaultAddress`
- **业务用途**：查询收货地址详情。回填表单字段并初始化省市区选择器，若 `ProvincialAreasNew` 与原地区不一致则清空地区选择。

---

## user/RegisterShippingAddress
- **调用文件**：`views/gift/address/fillindex.js`
- **调用方法**：`btnSave`
- **所属模块**：地址编辑
- **触发时机**：点击"保存"按钮，`dataValidate` 校验通过后触发
- **请求参数**：
  - `ID`(string, 地址ID，新增时为0)
  - `UID`(string, 当前用户UID)
  - `ShippingName`(string, 联系人)
  - `Mobile`(string, 手机号)
  - `Post`(string, 邮政编码)
  - `ProvincialAreas`(string, 省市区文本)
  - `ProvincialAreasNew`(string, 省市区JSON，含ProvinceID/CityID/DistrictsID)
  - `Address`(string, 详细地址)
  - `IsDefaultAddress`(bool, 是否设为默认地址)
- **关键字段**：`m`（成功状态码）
- **业务用途**：新增或编辑收货地址。成功后若 cookie 中的选中地址与当前编辑地址一致则清空 cookie，并返回上一页。

---

## user/DelShippingAddress
- **调用文件**：`views/gift/address/manageindex.js`
- **调用方法**：`confirmfunction`（节流）
- **所属模块**：地址管理
- **触发时机**：点击地址项的删除按钮，弹出确认框后点击"确定删除"
- **请求参数**：
  - `ID`(string, 地址ID)
- **关键字段**：`m`（成功状态码）
- **业务用途**：删除收货地址。成功后从列表移除该项，若 cookie 中的选中地址与删除地址一致则清空 cookie。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | giftmanager/GetGiftInfoList | 礼品首页 | index/index.js |
| 2 | giftmanager/GetGiftCategoryList | 礼品首页 | index/index.js |
| 3 | giftmanager/GetMallCard | 礼品首页/礼品详情/兑换确认 | index/index.js, detail/detail.js, confirm/confirm.js |
| 4 | giftmanager/GetShareContent | 礼品首页 | index/index.js |
| 5 | Recommend/GetRecommend | 礼品首页 | index/index.js |
| 6 | giftmanager/GetGiftInfoDetail | 礼品详情/兑换确认 | detail/detail.js, confirm/confirm.js |
| 7 | giftmanager/ArrivalNotice | 礼品详情 | detail/detail.js |
| 8 | giftmanager/GetDefaultShippingAddress | 礼品详情/兑换确认 | detail/detail.js, confirm/confirm.js |
| 9 | giftmanager/CheckForExchangeGift | 礼品详情 | detail/detail.js |
| 10 | giftmanager/GiftOrderDetail | 礼品列表/订单详情/退款申请 | giftlist/index.js, order/detail.js, refund/apply/index.js |
| 11 | giftmanager/GetOrderItem | 礼品列表 | giftlist/index.js |
| 12 | giftmanager/GetGiftOrderList | 订单列表 | order/list.js |
| 13 | giftmanager/CancelGiftOrder | 订单详情 | order/detail.js |
| 14 | giftmanager/GetGiftPayOrder | 支付结果 | payresult/result.js |
| 15 | giftmanager/GetRefundAmont | 退款申请 | refund/apply/index.js |
| 16 | GiftManager/RefundOrder | 退款申请 | refund/apply/index.js |
| 17 | GiftManager/GetRefundOrder | 退款详情 | refund/detail/index.js |
| 18 | GiftManager/ReapplyRefundOrder | 退款详情 | refund/detail/index.js |
| 19 | GiftManager/CancelRefund | 退款详情 | refund/detail/index.js |
| 20 | Mall/Get | 退款详情 | refund/detail/index.js |
| 21 | giftmanager/DoExchange | 兑换确认 | confirm/confirm.js |
| 22 | GiftManager/GetVCode | 兑换确认 | confirm/confirm.js |
| 23 | RedeemCode/GetRedeemCodeConfig | 兑换码 | redeemcode/index.js |
| 24 | RedeemCode/DoRedeem | 兑换码 | redeemcode/index.js |
| 25 | RedeemCode/GetRedeemRecords | 兑换记录 | redeemcode/list.js |
| 26 | user/GetShippingAddressList | 地址选择/地址管理 | address/addindex.js, address/manageindex.js |
| 27 | user/GetShippingAddress | 地址编辑 | address/fillindex.js |
| 28 | user/RegisterShippingAddress | 地址编辑 | address/fillindex.js |
| 29 | user/DelShippingAddress | 地址管理 | address/manageindex.js |

---

## 关键业务流程串联
### 流程1：礼品浏览与兑换
1. 用户进入礼品首页（`index`）`onLoad` 调用 `giftmanager/GetGiftCategoryList` 拉取分类，`onShow` 调用 `giftmanager/GetMallCard` 查询积分、`Recommend/GetRecommend` 拉取推荐位
2. `onLoad` 调用 `giftmanager/GetShareContent` 获取分享数据
3. 切换分类、切换排序、上拉加载触发 `giftmanager/GetGiftInfoList` 分页查询
4. 点击礼品跳转礼品详情页（`detail`），`onShow` 调用 `giftmanager/GetGiftInfoDetail` 渲染详情
5. 已登录用户联动调用 `giftmanager/GetMallCard` 校验卡等级，快递类型礼品调用 `giftmanager/GetDefaultShippingAddress` 写入 cookie
6. 点击"到货通知"调用 `giftmanager/ArrivalNotice`（先订阅消息 msgkey=801）
7. 点击"立即兑换"先调 `giftmanager/CheckForExchangeGift` 校验，通过后跳转兑换确认页（携带 `gid` 与 `did`）

### 流程2：兑换下单与支付
1. 兑换确认页（`confirm`）`onShow` 调用 `giftmanager/GetGiftInfoDetail` 拉取详情
2. 联动调用 `giftmanager/GetMallCard` 校验积分、`giftmanager/GetDefaultShippingAddress` 获取地址
3. 需要验证码时调用 `GiftManager/GetVCode` 获取验证码图片
4. 用户调整数量、选择地址、填写验证码后点击"确认兑换"
5. 调用 `giftmanager/DoExchange` 创建兑换订单（先订阅消息 msgkey=800）
6. 成功后若有支付单(`pid`)则调起支付组件 `popPay`，无支付单则提示兑换成功并跳转订单详情

### 流程3：订单查询与管理
1. 订单列表（`order/list`）`onShow` 调用 `giftmanager/GetGiftOrderList` 分页拉取，切换状态筛选重新加载
2. 待支付订单启动倒计时，倒计时结束自动调 `giftmanager/CancelGiftOrder`（`ito=true`）
3. 点击订单跳转订单详情（`order/detail`），`onShow` 调用 `giftmanager/GiftOrderDetail` 拉取订单
4. 订单详情联动处理券码组件、退款状态、倒计时
5. 用户主动取消订单调 `giftmanager/CancelGiftOrder`，成功后刷新订单详情
6. 点击礼品列表跳转 `giftlist`，调 `giftmanager/GetOrderItem` 拉取券码明细，按券状态筛选

### 流程4：支付结果
1. 支付完成跳支付结果页（`payresult`），`onShow` 调 `giftmanager/GetGiftPayOrder`
2. 根据 `PayStatus` 处理支付中/支付成功/交易失败/支付失败文案与按钮
3. 支付失败可点击"重新支付"调起支付组件 `popPay`

### 流程5：退款流程
1. 从订单详情或礼品列表进入退款申请页（`refund/apply`），`onShow` 调 `giftmanager/GiftOrderDetail` 拉取可退明细
2. 用户调整退款数量触发 `giftmanager/GetRefundAmont` 重算退款金额
3. 填写退款理由后点击"提交退款"调 `GiftManager/RefundOrder`，成功跳转退款详情页
4. 退款详情页（`refund/detail`）`onLoad` 调 `GiftManager/GetRefundOrder` 拉取退款单状态，同时调 `Mall/Get` 获取客服电话
5. 退款审核驳回(`Status==30`)可点击"重新申请"调 `GiftManager/ReapplyRefundOrder`，成功后刷新退款详情
6. 退款中状态可点击"取消退款"调 `GiftManager/CancelRefund`，成功后返回上一页

### 流程6：兑换码兑换
1. 用户进入兑换码页（`redeemcode`），`onLoad` 调 `RedeemCode/GetRedeemCodeConfig` 拉取页面配置
2. 输入兑换码后点击"立即兑换"调 `RedeemCode/DoRedeem`
3. 成功后展示兑换成功弹框，点击确认跳转 `PageUrl`；Token 失效跳转登录页并携带兑换码参数
4. 点击"兑换记录"跳转兑换记录页，`onLoad` 调 `RedeemCode/GetRedeemRecords` 分页拉取

### 流程7：收货地址管理
1. 兑换页选择地址跳转地址选择页（`address/add`），`onLoad` 调 `user/GetShippingAddressList` 拉取列表
2. 列表为空跳转新增地址页（`address/fill`），`onLoad` 调 `user/GetShippingAddress` 回填（编辑模式）
3. 用户填写表单后点击"保存"调 `user/RegisterShippingAddress`，成功后返回上一页
4. 地址管理页（`address/manage`）`onReady` 调 `user/GetShippingAddressList` 拉取列表
5. 点击删除按钮弹确认框，确认后调 `user/DelShippingAddress`，成功后从列表移除
