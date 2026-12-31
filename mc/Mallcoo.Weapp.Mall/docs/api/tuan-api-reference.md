# 团购模块（views/tuan）接口调用清单

> 本文档沉淀 `views/tuan` 目录下各业务页面调用的后端接口清单。每个接口独立成段，便于 Dify 切片检索。

## 模块概览
团购模块共 9 个子模块：
- `index/` 团购首页：展示团购分类、列表、推荐位、分享数据
- `detail/` 团购详情：展示团购详情、拼单列表、倒计时、设置提醒、会员卡优惠、下单校验
- `order/create/` 下单页：团购下单、价格计算、积分抵扣、创建支付单、验证码刷新
- `order/detail/` 订单详情：订单状态展示、券码、拼单详情、取消订单、企业码配置
- `order/index/` 订单列表：分页加载团购订单、状态筛选、倒计时
- `order/payresult/` 支付结果页：支付结果展示、拼单状态、分享数据、企业码配置
- `order/tuandetail/` 团购详单：订单内券码列表、退款状态展示
- `refund/apply/` 退款申请：可退款数量计算、提交退款申请
- `refund/applydetail/` 退款详情：退款单详情、重新申请退款

9 个子模块均调用后端接口，无纯辅助文件。

## API 根路径约定
- `ApiRootUrl_Tuan` → `https://tuanapi{env}.{first_domain}/`，团购主域名，用于团购、订单、退款、消息、公共能力、企业码等接口
- `ApiRootUrl_LiteApp` → `{domain}a/liteapp/api/`，用于直播商品状态查询
- `ApiRootUrl_User` → `{domain}api/user/`，用于用户会员卡查询
- `ApiRootUrl_Content` → `{domain}api/content/`，用于推荐位查询
- `{domain}a/vip/API/` → 付费会员接口，用于查询付费会员状态

---

## Tuan/List
- **调用文件**：`views/tuan/index/index.js`
- **调用方法**：`getList`
- **所属模块**：团购首页
- **触发时机**：`onReady` 初次加载、`loadMore` 上拉加载更多、`tabChange`/`checkviolation` 切换分类
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `CategoryId`(int, 分类ID，0为全部)
  - `PageIndex`(int, 分页游标，初次为0，加载更多递增)
  - `Count`(int, 每页数量，默认5)
  - `DataSource`(int, 数据源，固定10)
  - `QueryCategory`(bool, 是否查询分类列表，仅初次为true)
  - `QueryListType`(bool, 是否查询列表展示类型，仅初次为true)
- **关键字段**：`Tuans`、`Categories`、`ServerTime`、`TuanListType`、`ShowSoldout`
- **业务用途**：拉取团购列表与分类。返回数据后处理商品图片（大图/小图模式）、起止时间、拼团头像、积分抵扣文案、活动标签截断，分页追加到列表，启动倒计时定时器。

---

## Tuan/TuanHomeShare
- **调用文件**：`views/tuan/index/index.js`
- **调用方法**：`getShareData`
- **所属模块**：团购首页
- **触发时机**：`onLoad` 页面加载时调用一次
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`Title`、`Picture`
- **业务用途**：获取团购首页分享数据，用于`onShareAppMessage`与`onShareTimeline`的标题与封面图。

---

## Recommend/GetRecommend
- **调用文件**：`views/tuan/index/index.js`、`views/tuan/order/payresult/result.js`
- **调用方法**：`getRecommend`
- **所属模块**：团购首页、支付结果页
- **触发时机**：团购首页在`getList`调用前同步触发；支付结果页在`onLoad`时触发
- **请求参数**：
  - `RefID`(int, 关联ID，首页为分类ID；支付结果页不传)
  - `MallID`(string, 商场ID)
  - `ModuleID`(int, 模块ID，首页为3，支付结果页为3)
  - `SubModuleID`(int, 子模块ID，首页为31，支付结果页为32)
  - `photoHeight`(int, 图片高度，首页传460)
  - `photoWidth`(int, 图片宽度，首页传750)
  - `AppId`(string, 小程序AppId)
- **关键字段**：`Photo`、`Title`、`ResUrl`、`ShowType`、`ResUrlModelList`、`WechatAdID`、`WechatAdType`
- **业务用途**：查询推荐位广告素材。团购首页用于展示分类顶部 banner；支付结果页用于展示支付失败/成功后的推荐商品图。

---

## Tuan/Detail
- **调用文件**：`views/tuan/detail/detail.js`、`views/tuan/order/detail/detail.js`、`views/tuan/order/payresult/result.js`
- **调用方法**：`getdata`（详情页）、`getTuanDetail`（订单详情/支付结果页）
- **所属模块**：团购详情、订单详情、支付结果页
- **触发时机**：团购详情页`onReady`初次渲染；订单详情页在获取订单数据后联动查询；支付结果页在拼单类型订单获取到GroupId/TuanId后调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `TuanId`(string, 团购ID)
  - `DataSource`(int, 数据源，固定10)
- **关键字段**：`Tuan`、`TuanGoods`、`ServerTime`、`Applied`、`NewPay`、`IsBuyChanceLimit`、`CanUseBuyChance`、`BuyChanceTotalLimit`、`ExtraChanceDesc`、`MemberCardDiscountParams`
- **业务用途**：团购详情核心接口。详情页据此渲染商品图、价格（团购价/拼团价/拼主价）、限购规则、退款标记、积分抵扣、会员卡折扣、活动浮层、分享海报，并联动获取会员卡与付费会员信息；订单详情页用其展示团购价/拼主价用于分享海报绘制；支付结果页用其绘制拼单分享海报。

---

## LiveInfo/GoodsIsLive
- **调用文件**：`views/tuan/detail/detail.js`
- **调用方法**：`getDetailLiving`
- **所属模块**：团购详情
- **触发时机**：`onShow` 页面显示时调用（先校验直播插件是否可用）
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `AppId`(string, 小程序AppId)
  - `SystemId`(int, 系统ID，固定13)
  - `GoodsId`(string, 团购ID)
- **关键字段**：`IsLive`、`RoomId`
- **业务用途**：查询团购商品是否在直播中。若在播，详情页展示直播标识并记录房间号。

---

## Tuan/GetGroupOrderList
- **调用文件**：`views/tuan/detail/detail.js`
- **调用方法**：`getGroupOrderList`
- **所属模块**：团购详情
- **触发时机**：拼团类型(Type==2)团购在`onShow`触发`groupOrderListInterval`定时器，首次调用并每30秒轮询
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `TuanId`(string, 团购ID)
  - `UserId`(string, 当前用户UID)
  - `Count`(int, 拉取数量，固定10)
- **关键字段**：`GroupOrders`、`ServerTime`
- **业务用途**：拉取正在拼单的列表，用于详情页底部"正在拼单"浮层。处理团长/成员头像、过期时间，并启动100ms 倒计时定时器更新剩余时间。

---

## Tuan/GetGroupDetail
- **调用文件**：`views/tuan/detail/detail.js`、`views/tuan/order/detail/detail.js`、`views/tuan/order/payresult/result.js`
- **调用方法**：`getGroupDetail`
- **所属模块**：团购详情、订单详情、支付结果页
- **触发时机**：详情页`onLoad`带`-`分隔的gid时、点击"正在拼单"列表项时；订单详情页根据订单GroupStatus(0/10/20/40)触发；支付结果页在拼单订单支付成功后调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `TuanId`(string, 团购ID)
  - `GroupId`(string, 拼单ID)
  - `UserId`(string, 当前用户UID)
- **关键字段**：`GroupInfo`、`ServerTime`、`GroupStatus`、`OfferedNumber`、`GroupPeopleNumber`、`ExpireTime`、`LeaderAvatar`、`GroupMemberInfos`、`IsMaster`、`FormSuccessTime`
- **业务用途**：查询拼单详情。详情页用于展示拼单弹框与跳转参团；订单详情页用于展示拼单倒计时、拼单成功时间、是否可邀请好友；支付结果页用于展示拼单等待状态、拼单成功提示及倒计时结束跳转订单详情。

---

## Common/ServerTime
- **调用文件**：`views/tuan/detail/detail.js`
- **调用方法**：`handelTime`、`UpdateStatus`
- **所属模块**：团购详情
- **触发时机**：`handelTime`在`getdata`成功后用于初始化倒计时；`UpdateStatus`在倒计时结束、状态切换时调用
- **请求参数**：无（空对象）
- **关键字段**：`d`（服务器秒级时间戳）
- **业务用途**：获取服务器时间，计算本地与服务器时间差，用于团购开始/结束倒计时与状态切换校准。

---

## TuanMessage/ApplyMessageV2
- **调用文件**：`views/tuan/detail/detail.js`
- **调用方法**：`applyMsg`
- **所属模块**：团购详情
- **触发时机**：点击"设置提醒/取消提醒"按钮（`remindclick` 节流触发）
- **请求参数**：
  - `TuanId`(string, 团购ID)
  - `Canceled`(bool, 是否取消提醒，true为取消，false为设置)
- **关键字段**：`RemindMinutes`（提醒提前分钟数）
- **业务用途**：设置或取消团购开抢前提醒。设置成功展示"将于开抢前N分钟提醒"，取消成功展示"取消提醒成功"。

---

## Tuan/RefundReadme
- **调用文件**：`views/tuan/detail/detail.js`
- **调用方法**：`showRefuse`
- **所属模块**：团购详情
- **触发时机**：点击"退款详情/任性退/过期退"等退款说明标记时（`showRefuse` 节流触发）
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`d`（退款说明HTML字符串）
- **业务用途**：获取退款政策说明文案，弹框展示退款详情内容。

---

## user/GetMallCard
- **调用文件**：`views/tuan/detail/detail.js`
- **调用方法**：`getMallCard`
- **所属模块**：团购详情
- **触发时机**：`getdata`成功且团购开启会员卡等级优惠(`IsOpenMemberLevelDiscount`)且用户已登录时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`CardTypeID`、`CardTitle`
- **业务用途**：查询用户当前商场会员卡类型，用于团购详情页会员卡折扣栏的选中态判断，并联动调用付费会员接口。

---

## a/vip/API/MemberPlus/Get
- **调用文件**：`views/tuan/detail/detail.js`
- **调用方法**：`getMemberPlus`
- **所属模块**：团购详情
- **触发时机**：`getMallCard`成功后联动调用
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`MemberPlusStatus`、`CardLevelID`
- **业务用途**：查询用户付费会员状态。`MemberPlusStatus==2`表示已开通付费会员，结合团购的付费会员卡折扣列表，决定折扣栏默认选中项与展示价。

---

## Tuan/CheckMarketActivityLimit
- **调用文件**：`views/tuan/detail/detail.js`
- **调用方法**：`pay`（节流）
- **所属模块**：团购详情
- **触发时机**：点击"立即抢购/马上抢"按钮且用户已登录且仍有购买机会时
- **请求参数**：
  - `TuanId`(string, 团购ID)
  - `MallID`(string, 商场ID)
- **关键字段**：`IsCanBuy`（错误码1631表示活动限购）
- **业务用途**：下单前校验活动限购资格。校验通过则继续校验会员身份；失败时弹出活动限购提示弹框或Toast错误信息。

---

## Tuan/CheckUserMember
- **调用文件**：`views/tuan/detail/detail.js`
- **调用方法**：`checkUserMember`
- **所属模块**：团购详情
- **触发时机**：`CheckMarketActivityLimit`校验通过后调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `TuanId`(string, 团购ID)
- **关键字段**：`IsMember`、`IsMatchMallCard`、`IsPaidMembersOnly`
- **业务用途**：校验用户会员身份与卡类型是否满足团购购买条件。未开卡引导开卡，卡类型不匹配弹会员专享弹框，校验通过跳转下单页（携带cardId与IsVipCard参数）。

---

## Tuan/Share
- **调用文件**：`views/tuan/detail/detail.js`、`views/tuan/order/detail/detail.js`、`views/tuan/order/payresult/result.js`
- **调用方法**：`getShareData`
- **所属模块**：团购详情、订单详情、支付结果页
- **触发时机**：团购详情页`onReady`初次渲染；订单详情页在`handel_item`处理订单时调用；支付结果页在`getdata`获取支付结果后调用
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `TuanId`(string, 团购ID)
- **关键字段**：`Title`、`Picture`
- **业务用途**：获取团购分享数据，用于`onShareAppMessage`与`onShareTimeline`的分享卡片标题与封面图。

---

## Tuan/DetailConfirm
- **调用文件**：`views/tuan/order/create/create.js`
- **调用方法**：`getdata`
- **所属模块**：下单页
- **触发时机**：`onShow` 页面显示时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `TuanId`(string, 团购ID)
  - `DataSource`(int, 数据源，固定10)
  - `IsGroupOrder`(bool, 是否拼团下单，Type==2时true)
  - `IsMasterGroupOrder`(bool, 是否开团，gid==0时true)
- **关键字段**：`Tuan`、`TotalScore`、`IsBuyChanceLimit`、`CanUseBuyChance`、`BuyLimitParams`、`MemberCardDiscountParams`
- **业务用途**：拉取下单确认页数据。处理商品图、限购规则、积分抵扣档位（最小/最大抵扣分及对应金额）、拼主价/拼团价/团购价、会员卡折扣价，并触发`calculate`计算总价。

---

## Order/CreateNew
- **调用文件**：`views/tuan/order/create/create.js`
- **调用方法**：`createOrderHandle`（由`createOrder`节流触发）
- **所属模块**：下单页
- **触发时机**：点击"确认下单"按钮，拼团订单先订阅订阅消息(msgkey=102)再调用
- **请求参数**：
  - `Count`(int, 购买数量)
  - `TuanId`(string, 团购ID)
  - `TuanPrice`(string, 团购单价，含拼主价/拼团价/会员卡折扣价)
  - `Channel`(string, 支付渠道，固定空)
  - `MallId`(string, 商场ID)
  - `TuanVersion`(int, 团购版本号，来自DetailConfirm)
  - `SSL`(bool, 固定true)
  - `CaptchKey`(string, 验证码Key)
  - `Captch`(string, 用户输入的验证码)
  - `BuyerMessage`(string, 买家留言)
  - `IsSupportShareProfit`(bool, 固定true)
  - `IsGroupOrder`(bool, 是否拼团，Type==2时true)
  - `GroupId`(string, 拼单ID，参团时传入)
  - `IsUseScroe`(bool, 是否使用积分抵扣)
  - `UsedScore`(int, 使用积分数量)
  - `ScorePrice`(string, 积分抵扣金额)
  - `PaidMemberCardLevelId`(string, 付费会员卡等级ID，选付费卡时传入)
  - `MemberCardLevelId`(string, 商场会员卡等级ID，选商场卡时传入)
  - `_R`(string, 订单生成码Guid，用于幂等)
- **关键字段**：`PayOrderCreated`、`OrderId`、`PayOrderId`、`IsFullScorePayment`
- **业务用途**：创建团购订单。成功且支付单创建后调起支付组件(`popPay`)；全积分支付直接跳支付结果页；支付单创建失败则按钮变为"支付"。错误码1529/1530触发验证码弹框，1602/1603/1604/1601/1605提示团购状态异常，1502/1501提示库存/价格变更并刷新页面，1405引导绑定手机号。

---

## Order/CreatePayOrder
- **调用文件**：`views/tuan/order/create/create.js`、`views/tuan/order/detail/detail.js`
- **调用方法**：`createpayorder`（下单页）、`createPayOrder`（订单详情页）
- **所属模块**：下单页、订单详情页
- **触发时机**：下单页订单创建后支付单未生成时由用户点击"支付"触发；订单详情页订单为待支付且`NewPay`机制下支付单未创建时自动触发
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `SSL`(bool, 固定true)
  - `Id`(string, 下单页传团购ID(`_tid`)；订单详情页传订单ID(`_oid`))
- **关键字段**：`OrderId`
- **业务用途**：创建支付单。下单页成功后跳转支付页`/Pay/PayOrder?id={OrderId}`；订单详情页成功后跳转支付页（注意：订单详情页代码中跳转使用的`payurl`变量未定义，存在历史Bug）。

---

## Order/RefreshCaptch
- **调用文件**：`views/tuan/order/create/create.js`
- **调用方法**：`refreshCaptch`
- **所属模块**：下单页
- **触发时机**：需要刷新验证码时调用（如验证码看不清）
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`CaptchKey`、`Captch`
- **业务用途**：刷新下单验证码图片与Key，用于`Order/CreateNew`的验证码校验。

---

## Order/Detail
- **调用文件**：`views/tuan/order/detail/detail.js`
- **调用方法**：`getdata`
- **所属模块**：订单详情页
- **触发时机**：`onShow` 页面显示时调用，取消订单/券码确认后再次调用刷新
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OrderId`(string, 订单ID)
- **关键字段**：`Order`、`GoodsInfos`、`Phone`、`IsOpenBuyerMsg`、`NewPay`
- **业务用途**：拉取订单详情。处理订单状态文案(待支付/已支付/订单关闭)、券码类型(代金/折扣/兑换/优惠/停车/团购/入场)、拼单状态(GroupStatus 0/10/20/30/40)、支付信息、分享链接、退款标记，并联动调用团购详情、拼单详情、企业码配置。

---

## Order/CancelOrder
- **调用文件**：`views/tuan/order/detail/detail.js`
- **调用方法**：`cancelOrder`
- **所属模块**：订单详情页
- **触发时机**：点击取消订单弹框的确认按钮
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `OrderId`(string, 订单ID)
- **关键字段**：`OrderCanceled`
- **业务用途**：取消团购订单。成功后清空底部按钮文案并重新拉取订单详情。

---

## Enterprise/QueryEnterpriseConfig
- **调用文件**：`views/tuan/order/detail/detail.js`、`views/tuan/order/payresult/result.js`
- **调用方法**：`getTuanQrCodeConfig`
- **所属模块**：订单详情页、支付结果页
- **触发时机**：订单详情页在`getdata`成功后调用；支付结果页在`getdata`成功后调用
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `TuanId`(string, 团购ID)
  - `Channel`(int, 渠道，固定1)
  - `DataSource`(int, 数据源，固定10)
  - `PageLocation`(int, 页面位置，1=订单详情页，2=支付结果页)
- **关键字段**：`BusinessConfigId`、`Extend.MainTitle`、`Extend.SubTitle`
- **业务用途**：查询企业码配置。若存在`BusinessConfigId`则初始化企业码组件，订单详情页`codeType=3`，支付结果页`codeType=2`。

---

## Order/ListById2
- **调用文件**：`views/tuan/order/index/index.js`
- **调用方法**：`getList`
- **所属模块**：订单列表页
- **触发时机**：`onReady`初次加载、`loadMore`上拉加载、`orderstateBtnClicked`切换状态筛选
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `Count`(int, 每页数量，默认5)
  - `CutId`(string, 上一页最后一条订单ID，初次为空)
  - `OrderStatus`(string, 状态筛选，"全部/待支付/已支付/订单关闭"对应ID拼接)
  - `DataSource`(int, 数据源，固定10)
  - `PageIndex`(int, 页码，从1开始)
- **关键字段**：`Orders`、`NewPay`
- **业务用途**：分页拉取团购订单列表。处理商品图、订单类型(普通团购/秒杀/多人拼团)、支付信息、订单状态文案与跳转链接、拼单状态文案(待开团/拼团中/拼团失败/拼团成功)，并启动待支付订单倒计时。

---

## Order/GetPayResult
- **调用文件**：`views/tuan/order/payresult/result.js`
- **调用方法**：`getdata`
- **所属模块**：支付结果页
- **触发时机**：`onLoad` 页面加载时调用；积分扣减中(`ScoreStatus==70`)时递归调用直至终态
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OrderId`(string, 订单ID)
- **关键字段**：`Payed`、`TuanId`、`TuanType`、`GroupId`、`IsUsedScore`、`ScoreStatus`
- **业务用途**：拉取支付结果。处理支付成功/失败文案与图标；积分扣减中(`ScoreStatus==70`)递归轮询；积分扣减失败(`ScoreStatus==90`)强制显示交易失败；拼单订单联动拉取拼单详情、团购详情、企业码配置。

---

## Order/TuanDetail
- **调用文件**：`views/tuan/order/tuandetail/tuandetail.js`
- **调用方法**：`getdata`
- **所属模块**：团购详单页
- **触发时机**：`onShow` 页面显示时调用，券码弹框确认后再次调用刷新，tab切换时按状态筛选重新调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OrderId`(string, 订单ID)
  - `CouponFilterStatus`(int, 券状态筛选，0=全部/1=未使用/2=已使用/3=退款)
- **关键字段**：`Order`、`Orders`、`Coupons`、`IsRefund`、`RefundStatus`、`RefundOrderId`、`ScoreReturnStatus`、`SequenceCodeScore`、`IsCanRefund`
- **业务用途**：拉取团购订单内券码明细。处理券状态文案与颜色、券码图片地址；处理退款状态(0申请/10待审核/20手动取消/30审核失败/40审核成功/50等待退款/60退款成功/70退款失败/80手动退款/90)，计算退款按钮跳转地址与积分退还提示。

---

## Refund/Detail
- **调用文件**：`views/tuan/refund/apply/index.js`
- **调用方法**：`getdata`
- **所属模块**：退款申请页
- **触发时机**：`onShow` 页面显示时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OrderId`(string, 订单ID)
- **关键字段**：`OrderItemDetail`、`TuanSmallImage`、`TuanBigImage`、`TuanType`、`TuanPrice`、`OrderItemCount`、`RefundOrderItemCount`、`RefundOrderItemList`、`UsedScore`、`PaidMemberDiscountPrice`、`MemberDiscountPrice`、`GroupMasterPrice`、`GroupPrice`
- **业务用途**：拉取可退款订单明细。处理商品图、团购类型、单价、可退数量、退款明细列表（每项含ItemCash/ItemScore），计算默认退款金额，触发`calculate`根据退款数量重算金额。

---

## Refund/Apply
- **调用文件**：`views/tuan/refund/apply/index.js`
- **调用方法**：`poparch`（节流）
- **所属模块**：退款申请页
- **触发时机**：点击"提交退款"按钮，弹出确认框后触发
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OrderId`(string, 订单ID)
  - `RefundNum`(int, 退款数量)
  - `RefundReason`(string, 退款理由，买家留言)
- **关键字段**：`d`（退款单ID）
- **业务用途**：提交退款申请。成功后跳转退款详情页`/Refund/ApplyDetail?oid={OrderId}&refundOrderId={RefundOrderId}`。

---

## Refund/ApplyDetail
- **调用文件**：`views/tuan/refund/applydetail/applydetail.js`
- **调用方法**：`getdata`
- **所属模块**：退款详情页
- **触发时机**：`onReady` 初次渲染时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OrderId`(string, 订单ID)
  - `RefundOrderId`(string, 退款单ID)
- **关键字段**：`RefundOrder`、`RefundStatus`、`Cash`、`Score`、`TuanSmallImage`、`TuanBigImage`、`TuanType`、`TuanPrice`、`OrderItemCount`、`PaidMemberDiscountPrice`、`MemberDiscountPrice`、`UsedScore`、`GroupMasterPrice`、`GroupPrice`
- **业务用途**：拉取退款单详情。若退款单不存在或状态为0/20跳转申请页，其他非审核中(10/30/40/90)状态跳转订单详情页；处理退款金额、按钮可用状态(`RefundStatus==10/90`禁用按钮)，展示退款金额(现金+积分)。

---

## Refund/ResetApply
- **调用文件**：`views/tuan/refund/applydetail/applydetail.js`
- **调用方法**：`reApply`
- **所属模块**：退款详情页
- **触发时机**：退款审核失败(`RefundStatus==30`)时点击"重新申请"按钮
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `OrderId`(string, 订单ID)
  - `RefundOrderId`(string, 退款单ID)
- **关键字段**：无（成功后跳转）
- **业务用途**：重置退款申请。成功后跳转退款申请页`/Refund/Apply?oid={OrderId}`重新填写退款信息。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | Tuan/List | 团购首页 | index/index.js |
| 2 | Tuan/TuanHomeShare | 团购首页 | index/index.js |
| 3 | Recommend/GetRecommend | 团购首页/支付结果页 | index/index.js, payresult/result.js |
| 4 | Tuan/Detail | 团购详情/订单详情/支付结果页 | detail/detail.js, order/detail/detail.js, order/payresult/result.js |
| 5 | LiveInfo/GoodsIsLive | 团购详情 | detail/detail.js |
| 6 | Tuan/GetGroupOrderList | 团购详情 | detail/detail.js |
| 7 | Tuan/GetGroupDetail | 团购详情/订单详情/支付结果页 | detail/detail.js, order/detail/detail.js, order/payresult/result.js |
| 8 | Common/ServerTime | 团购详情 | detail/detail.js |
| 9 | TuanMessage/ApplyMessageV2 | 团购详情 | detail/detail.js |
| 10 | Tuan/RefundReadme | 团购详情 | detail/detail.js |
| 11 | user/GetMallCard | 团购详情 | detail/detail.js |
| 12 | a/vip/API/MemberPlus/Get | 团购详情 | detail/detail.js |
| 13 | Tuan/CheckMarketActivityLimit | 团购详情 | detail/detail.js |
| 14 | Tuan/CheckUserMember | 团购详情 | detail/detail.js |
| 15 | Tuan/Share | 团购详情/订单详情/支付结果页 | detail/detail.js, order/detail/detail.js, order/payresult/result.js |
| 16 | Tuan/DetailConfirm | 下单页 | order/create/create.js |
| 17 | Order/CreateNew | 下单页 | order/create/create.js |
| 18 | Order/CreatePayOrder | 下单页/订单详情 | order/create/create.js, order/detail/detail.js |
| 19 | Order/RefreshCaptch | 下单页 | order/create/create.js |
| 20 | Order/Detail | 订单详情 | order/detail/detail.js |
| 21 | Order/CancelOrder | 订单详情 | order/detail/detail.js |
| 22 | Enterprise/QueryEnterpriseConfig | 订单详情/支付结果页 | order/detail/detail.js, order/payresult/result.js |
| 23 | Order/ListById2 | 订单列表 | order/index/index.js |
| 24 | Order/GetPayResult | 支付结果页 | order/payresult/result.js |
| 25 | Order/TuanDetail | 团购详单 | order/tuandetail/tuandetail.js |
| 26 | Refund/Detail | 退款申请 | refund/apply/index.js |
| 27 | Refund/Apply | 退款申请 | refund/apply/index.js |
| 28 | Refund/ApplyDetail | 退款详情 | refund/applydetail/applydetail.js |
| 29 | Refund/ResetApply | 退款详情 | refund/applydetail/applydetail.js |

---

## 关键业务流程串联
### 流程1：团购浏览与下单
1. 用户进入团购首页（`index`）调用`Tuan/List`拉取分类与列表，同时调用`Tuan/TuanHomeShare`获取分享数据
2. 切换分类或上拉加载触发`Tuan/List`分页查询
3. 点击团购项跳转团购详情页（`detail`），`onReady`调用`Tuan/Detail`渲染详情，同时调用`Tuan/Share`获取分享数据
4. 拼团类型详情页`onShow`调用`Tuan/GetGroupOrderList`轮询正在拼单列表（30秒间隔），并调用`Common/ServerTime`校准倒计时
5. 详情页`onShow`调用`LiveInfo/GoodsIsLive`查询直播状态
6. 已登录用户开启会员卡等级优惠时联动调用`user/GetMallCard`→`a/vip/API/MemberPlus/Get`确定折扣选中态
7. 点击"设置提醒"调用`TuanMessage/ApplyMessageV2`，点击"退款详情"调用`Tuan/RefundReadme`
8. 点击"立即抢购"先调`Tuan/CheckMarketActivityLimit`再调`Tuan/CheckUserMember`，校验通过跳转下单页（携带cardId/IsVipCard）

### 流程2：下单与支付
1. 下单页（`order/create`）`onShow`调用`Tuan/DetailConfirm`拉取下单确认数据
2. 用户调整数量、积分抵扣开关、留言后点击"确认下单"
3. 调用`Order/CreateNew`创建团购订单，拼团订单先订阅消息(msgkey=102)
4. 创建成功若需验证码(错误码1529/1530)调`Order/RefreshCaptch`刷新并弹框
5. 支付单创建成功调起支付组件`popPay`；全积分支付直接跳支付结果页
6. 支付单未创建时按钮变"支付"，点击调`Order/CreatePayOrder`后跳支付页

### 流程3：订单查询与管理
1. 订单列表（`order/index`）`onReady`调`Order/ListById2`分页拉取，切换状态筛选重新加载
2. 点击订单跳转订单详情（`order/detail`），`onShow`调`Order/Detail`拉取订单
3. 订单详情联动调用`Tuan/Detail`、`Tuan/GetGroupDetail`、`Tuan/Share`、`Enterprise/QueryEnterpriseConfig`
4. 待支付订单倒计时，可点击"取消订单"调`Order/CancelOrder`
5. 点击团购详单跳转`order/tuandetail`，调`Order/TuanDetail`拉取券码明细，按券状态筛选

### 流程4：支付结果与拼单
1. 支付完成跳支付结果页（`order/payresult`），`onLoad`调`Order/GetPayResult`
2. 积分扣减中(`ScoreStatus==70`)递归轮询`Order/GetPayResult`直至终态
3. 拼单订单联动调`Tuan/GetGroupDetail`、`Tuan/Detail`、`Tuan/Share`、`Enterprise/QueryEnterpriseConfig`
4. 拼单中(`GroupStatus==20`)启动倒计时，结束后跳转订单详情页
5. 同时调用`Recommend/GetRecommend`拉取支付结果页推荐位

### 流程5：退款流程
1. 从订单详情或团购详单进入退款申请页（`refund/apply`），`onShow`调`Refund/Detail`拉取可退明细
2. 用户调整退款数量、填写退款理由后点击提交
3. 调`Refund/Apply`创建退款单，成功跳转退款详情页`refund/applydetail`
4. 退款详情页`onReady`调`Refund/ApplyDetail`拉取退款单状态
5. 退款审核失败(`RefundStatus==30`)可点击"重新申请"调`Refund/ResetApply`，成功跳回退款申请页
