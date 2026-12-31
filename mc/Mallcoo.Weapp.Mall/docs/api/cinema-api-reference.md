# 影院模块（views/cinema）接口调用清单

> 本文档沉淀 `views/cinema` 目录下各业务页面调用的后端接口清单。每个接口独立成段，便于 Dify 切片检索。

## 模块概览
影院模块共 3 个子目录、8 个页面：
- `home/index/` 影院首页：展示影院简介与评论入口（接口调用为空壳，仅作占位）
- `home/detail/` 影片详情页：展示影片基本信息与剧照
- `home/selectMovie/` 选片购票页：展示影院影片列表、排片场次、优惠信息、点赞收藏
- `home/seat/` 选座页：展示场次座位图，支持选座、情侣座、分区定价
- `home/orderpay/` 下单支付页：确认订单信息、选优惠、提交支付
- `home/payresult/` 支付结果页：轮询订单状态并跳转订单详情
- `order/list/` 订单列表页：分页加载影院订单，支持状态筛选与倒计时
- `order/detail/` 订单详情页：展示订单详情、出票状态刷新、支付、取消订单
- `utils/` 工具：`util.js` 影院模块常量与工具方法，无后端接口调用

7 个页面调用后端接口（`home/index/` 为空壳页面，仅设置按钮状态与评论列表占位方法）。

## API 根路径约定
- `util.constObject().apiDomain` → `{domain}api/cinema/`，影院主域名，用于影片、场次、座位、订单等接口
- `ApiRootUrl_Home` → `{domain}api/home/`，商场主域名，用于商户点赞、收藏、评论列表接口
- `util.constObject().mDomain` → `{domain}a/cinema/{mallId}/`，影院页面路径，用于页面跳转

---

## Cinema/GetFilmDetail
- **调用文件**：`views/cinema/home/detail/index.js`
- **调用方法**：`getFilm`
- **所属模块**：影片详情页
- **触发时机**：`onLoad` 页面加载时调用
- **请求参数**：
  - `FilmID`(string, 影片ID，从页面参数 FID 获取)
  - `MallID`(string, 商场ID)
  - `CinemaID`(string, 影院ID，从页面参数 CID 获取)
- **关键字段**：`imgs`、剧情简介等其他影片字段
- **业务用途**：获取影片详情。成功后渲染影片信息，并通过 `wx.createSelectorQuery` 测量剧情简介高度决定是否显示「展开/收起」按钮。`imgs` 用于剧照预览。

---

## Cinema/GetCinemaConfig
- **调用文件**：`views/cinema/home/selectMovie/index.js`、`views/cinema/home/orderpay/index.js`
- **调用方法**：`GetCinemaConfig`（selectMovie）、`getCinemaConfig`（orderpay）
- **所属模块**：选片购票页、下单支付页
- **触发时机**：`selectMovie.js` 在 `onLoad` 时调用；`orderpay.js` 在 `onLoad` 时调用
- **请求参数**：
  - `ShopID`(string, 商户ID，从页面参数 SID 获取)
  - `MallID`(string, 商场ID)
- **关键字段**：`CinemaID`、`ShopName`、`Position`、`IsShowPayTicketTreaty`、`PayTicketTreaty`
- **业务用途**：查询影院配置信息。`selectMovie.js` 获取 `CinemaID` 后续调用影片列表与优惠接口，并设置影院名称与地址；若未配置影院则弹窗提示「请先配置影院相关信息」。`orderpay.js` 获取购票协议展示开关与协议内容。

---

## Cinema/GetCinemaDiscount
- **调用文件**：`views/cinema/home/selectMovie/index.js`
- **调用方法**：`getCinemaDiscount`
- **所属模块**：选片购票页
- **触发时机**：`GetCinemaConfig` 成功返回后调用
- **请求参数**：
  - `ShopID`(string, 商户ID)
  - `MallID`(string, 商场ID)
  - `isNeed`(bool, 固定 true)
- **关键字段**：`FirstAllowanceIsOpen`、`FirstAllowance`、`DefaultAllowanceIsOpen`、`DefaultAllowance`、`MemberAllowanceIsOpen`、`MemberAllowance`、`PaidMemberDiscount`、`CinemaPayType`
- **业务用途**：查询影院优惠信息。处理新用户首单立减、购票立减、会员优惠（统一折扣或按会员等级折扣）、付费会员折扣，组装优惠列表 `dList` 并拆分为首屏与展开两部分。`CinemaPayType=2` 标记支持混合支付（积分+现金）。

---

## Cinema/GetFilmList
- **调用文件**：`views/cinema/home/selectMovie/index.js`
- **调用方法**：`getMvieData`
- **所属模块**：选片购票页
- **触发时机**：`GetCinemaConfig` 成功返回后调用
- **请求参数**：
  - `ShopID`(string, 商户ID)
  - `MallID`(string, 商场ID)
  - `CinemaID`(string, 影院ID)
- **关键字段**：`filmId`、`filmTypes`、`cast`、`Plays.CinemaPlayList`、`dayList.showTime`、`dayList.endTime`
- **业务用途**：查询影院当前上映的影片列表。处理影片类型描述（按 `|` 分割取首项）、演员描述（按空格分割取前 3 项）、影片详情跳转 URL。从首部影片的 `Plays.CinemaPlayList` 提取场次列表，格式化场次时间（`hh:mm`）。无影片时弹窗提示「当前影院暂无电影上映」。

---

## Cinema/GetPlayList
- **调用文件**：`views/cinema/home/selectMovie/index.js`
- **调用方法**：`getPlayList`
- **所属模块**：选片购票页
- **触发时机**：用户切换影片 swiper（`bindanimationfinish`）时调用
- **请求参数**：
  - `FilmID`(string, 影片ID，取当前选中影片的 filmId)
  - `MallID`(string, 商场ID)
  - `CinemaID`(string, 影院ID)
- **关键字段**：`CinemaPlayList`、`dayList.showTime`、`dayList.endTime`
- **业务用途**：查询单部影片的排片场次列表。格式化场次时间（`hh:mm`），重置选中日期为 0，更新播放列表与日期选择器显示。失败时清空播放列表。

---

## Cinema/GetSeatList
- **调用文件**：`views/cinema/home/seat/index.js`
- **调用方法**：`getSeat`
- **所属模块**：选座页
- **触发时机**：`onShow` 页面显示时调用；用户点击确认弹窗的「确定」按钮（`ctype=2`）时重新调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `CinemaID`(string, 影院ID)
  - `FilmID`(string, 影片ID)
  - `PlayID`(string, 场次ID，从页面参数 ShowID 获取)
- **关键字段**：`seats`、`IsSupportArea`、`AreaPrice`、`MaxUsableBonus`、`MaxColNo`、`MaxRowNo`、`restrictions`、`FilmDateStr`、`FilmName`、`HallName`、`ShopName`、`ShowVersionType`、`SettlePrice`
- **业务用途**：查询场次座位图。无座位数据时弹窗提示「座位数据延迟，请再次刷新尝试」；支持分区定价时弹窗提示并解析 `AreaPrice`（格式 `areaId:X,price:Y;...`）按价格升序分配样式 class。处理座位行号列号、最大选座数 `restrictions`、结算价 `SettlePrice`，并计算座位区域尺寸。网络失败时弹窗「啊哦，没有网络呦」。

---

## Cinema/GetFilmOthersInfo
- **调用文件**：`views/cinema/home/orderpay/index.js`
- **调用方法**：`getFilmInfo`
- **所属模块**：下单支付页
- **触发时机**：`onShow` 页面显示时调用；价格变动弹窗确认（`ctype=3`）后重新调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `CinemaID`(string, 影院ID)
  - `FilmID`(string, 影片ID)
  - `PlayID`(string, 场次ID)
- **关键字段**：`IsSupportArea`、`AreaPrice`、`ShopName`、`FilmName`、`ShowVersionType`、`HallName`、`FilmDateStr`、`SettlePrice`、`FilmImage`、`showTime`
- **业务用途**：查询场次附加信息（影片图片、影厅、场次时间、结算价、分区定价等）。处理分区金额，计算购票总价（分区价累加或单价×数量），渲染页面标题与影片信息，并继续调用 `getDiscount` 拉取优惠列表。

---

## Cinema/GetDiscountList
- **调用文件**：`views/cinema/home/orderpay/index.js`
- **调用方法**：`getDiscount`
- **所属模块**：下单支付页
- **触发时机**：`getFilmInfo` 成功返回后调用；优惠弹窗确认（`ctype=0`）后重新调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `CinemaID`(string, 影院ID)
  - `FilmID`(string, 影片ID)
  - `PlayID`(string, 场次ID)
  - `ShopID`(string, 商户ID)
  - `UID`(string, 用户ID)
  - `BuyCount`(int, 购票数量，即选中座位数)
  - `NeedPayAmount`(number, 单座最高价×100，单位分)
  - `ExtendFields`(string, JSON 字符串，含 `IsSupportArea` 标识是否分区优惠)
- **关键字段**：`IsShow`、`ShowType`、`Status`、`Checked`、`NeedMany`、`SelectedMaxCount`、`RuleName`、`RightsList`、`RightsList.RightsType`、`RightsList.Amount`、`RightsList.Minutes`、`RightsList.RightsID`
- **业务用途**：查询当前订单可用的优惠规则列表。筛选 `IsShow=true` 的优惠，按 `ShowType`（0 单选、1 多选、2 多选且需成组）初始化优惠数据。`ShowType=0 且 Checked=true` 时标记需刷新价格。调用 `RefreshPrice` 重新计算优惠后金额。

---

## CinemaOrder/Pay
- **调用文件**：`views/cinema/home/orderpay/index.js`
- **调用方法**：`payOrder`
- **所属模块**：下单支付页
- **触发时机**：用户点击支付按钮且手机号校验通过时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `CinemaID`(string, 影院ID)
  - `Seat`(string, 座位描述，逗号分隔)
  - `SeatID`(string, 座位ID，逗号分隔)
  - `UID`(string, 用户ID)
  - `FilmID`(string, 影片ID)
  - `PlayID`(string, 场次ID)
  - `BuyCount`(int, 购票数量)
  - `TelPhone`(string, 取票手机号)
  - `Price`(number, 单座价格×100，单位分)
  - `FreeAmount`(number, 优惠金额×100，单位分)
  - `OrderPrice`(number, 应付金额×100，单位分)
  - `FilmName`(string, 影片名)
  - `HallName`(string, 影厅名)
  - `ShowVersionType`(string, 版本类型)
  - `RightsModelList`(array, 选中的优惠规则列表)
  - `showTime`(string, 场次时间)
  - `FilmImage`(string, 影片图片)
  - `ReturnUrl`(string, 支付结果回跳 URL)
  - `qmmTradeNo`(string, 重复支付时传入上次的 PayOrderId)
  - `IsSupportArea`(bool, 是否分区定价)
  - `TotalPrice`(number, 原价×100，单位分)
- **关键字段**：`OrderID`、`PayOrderId`
- **业务用途**：提交影院订单并发起支付。`PayOrderId` 为空表示无需拉起支付（0 元单），直接跳转支付结果页；非空则调用支付组件 `popPay.accquireOrderInfo` 拉起支付并轮询支付状态。失败时根据 `m` 码（1213/1214 重新选座、1216 价格变动需传入 `qmmTradeNo` 重试）展示对应弹窗。

---

## CinemaOrder/GetOrderDetail
- **调用文件**：`views/cinema/home/payresult/index.js`、`views/cinema/order/detail/index.js`
- **调用方法**：`getDetail`（payresult、order/detail）、`refreshStatus`（order/detail）
- **所属模块**：支付结果页、订单详情页
- **触发时机**：`payresult.js` 在 `onShow` 时调用；`order/detail.js` 在 `onShow` 时调用 `getDetail`，用户点击「刷新状态」按钮时调用 `refreshStatus`
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OID`(string, 订单ID)
  - `OrderTradeNo`(string, 订单交易号，仅 `order/detail.js` 传)
- **关键字段**：`OrderTradeNo`、`CinemaOrderStatus`、`CinemaTicketStatus`、`TicketList`、`TicketList.Value`、`TimeDesc`、`ID`
- **业务用途**：查询影院订单详情。`payresult.js` 检测 `CinemaOrderStatus=3` 且 `CinemaTicketStatus=2或3`（出票成功）时跳转订单详情，否则启动 10 秒倒计时定时器自动跳转。`order/detail.js` 根据 `CinemaOrderStatus` 与 `CinemaTicketStatus` 映射订单状态文案与样式（待支付/出票中/出票成功/出票失败/订单关闭），格式化券码 `Value`，待支付订单启动倒计时定时器。

---

## CinemaOrder/OrderPay
- **调用文件**：`views/cinema/order/detail/index.js`
- **调用方法**：`tapPay`
- **所属模块**：订单详情页
- **触发时机**：用户在订单详情页点击「去支付」按钮且订单为待支付状态时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OrderID`(string, 订单ID)
  - `ReturnUrl`(string, 支付结果回跳 URL)
- **关键字段**：`OrderID`、`PayOrderId`
- **业务用途**：对待支付订单发起支付。`PayOrderId` 为空表示 0 元单直接跳转支付结果页；非空则调用支付组件 `popPay.accquireOrderInfo` 拉起支付并轮询支付状态。失败时弹窗提示错误信息。

---

## CinemaOrder/CancelOrder
- **调用文件**：`views/cinema/order/detail/index.js`
- **调用方法**：`cancelOrder`
- **所属模块**：订单详情页
- **触发时机**：用户在订单详情页点击取消订单按钮时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OrderID`(string, 订单ID)
  - `UID`(string, 用户ID)
- **关键字段**：`OrderID`
- **业务用途**：取消影院订单。成功后记录 `OrderID`；失败时弹窗提示错误信息。

---

## CinemaOrder/GetOrderList
- **调用文件**：`views/cinema/order/list/index.js`
- **调用方法**：`getList`
- **所属模块**：订单列表页
- **触发时机**：`onShow` 页面显示时调用；用户切换 Tab（`changeType`）时调用；上拉加载更多（`loadMore`）时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `pageIndex`(int, 当前页码)
  - `pageSize`(int, 每页数量，默认 10)
  - `CinemaOrderStatus`(int, 订单状态 tab，1 待支付、3 已完成等)
  - `UID`(string, 用户ID)
- **关键字段**：`OrderTradeNo`、`CinemaOrderStatus`、`TimeDesc`、`TimeDesc_New`
- **业务用途**：分页查询影院订单列表。返回数据追加到列表，返回数量小于 `pageSize` 时标记加载完成；无数据时显示空状态。`type=0或1`（待支付/全部）时启动 1 秒倒计时定时器，遍历列表将 `CinemaOrderStatus=1` 的订单的 `TimeDesc` 解析为「剩余支付时间 N分N秒」，倒计时结束时标记订单超时。

---

## Comment/GetList
- **调用文件**：`views/cinema/home/selectMovie/index.js`
- **调用方法**：`commentList`
- **所属模块**：选片购票页
- **触发时机**：影院评论入口触发（当前代码为占位实现，未在生命周期或事件中直接调用）
- **请求参数**：
  - `RID`(string, 商户ID)
  - `MallID`(string, 商场ID)
  - `CommentType`(int, 固定 1，商户评论类型)
- **关键字段**：评论列表数据、`addCommentUrl`
- **业务用途**：查询影院商户的评论列表。组装 `addCommentUrl` 用于跳转写评论页。当前页面未在生命周期中直接调用此方法，属于预留接口。

---

## shop/IsLaud
- **调用文件**：`views/cinema/home/selectMovie/index.js`
- **调用方法**：`laudCount`
- **所属模块**：选片购票页
- **触发时机**：影院信息加载完成后调用（当前代码为占位实现，未在生命周期中直接调用）
- **请求参数**：
  - `RID`(string, 商户ID)
  - `MID`(string, 商场ID)
  - `Type`(int, 固定 1，商户类型)
- **关键字段**：`IsLaud`、`LaundCount`
- **业务用途**：查询影院是否已点赞与点赞数。`IsLaud=true` 时设置点赞高亮 class，`LaundCount≥1000` 显示「999+」。

---

## shop/IsCollection
- **调用文件**：`views/cinema/home/selectMovie/index.js`
- **调用方法**：`favourite`
- **所属模块**：选片购票页
- **触发时机**：影院信息加载完成后调用（当前代码为占位实现，未在生命周期中直接调用）
- **请求参数**：
  - `RID`(string, 商户ID)
  - `MID`(string, 商场ID)
  - `Type`(int, 固定 3，收藏类型)
- **关键字段**：`d`（bool，是否已收藏）
- **业务用途**：查询影院是否已收藏。`d=true` 设置收藏高亮 class 与 `isCancel=true`（下次点击将取消收藏）。

---

## shop/LaudInsertAsy
- **调用文件**：`views/cinema/home/selectMovie/index.js`
- **调用方法**：`toLaud`
- **所属模块**：选片购票页
- **触发时机**：用户点击点赞按钮且已登录时调用；未登录跳转授权页
- **请求参数**：
  - `RID`(string, 商户ID)
  - `MID`(string, 商场ID)
  - `Type`(int, 固定 1)
- **关键字段**：`d`（点赞后的总数）
- **业务用途**：点赞影院商户。成功后更新点赞数（≥1000 显示「999+」）与高亮 class。

---

## shop/Favourite
- **调用文件**：`views/cinema/home/selectMovie/index.js`
- **调用方法**：`collection`
- **所属模块**：选片购票页
- **触发时机**：用户点击收藏按钮且已登录时调用；未登录跳转授权页
- **请求参数**：
  - `RID`(string, 商户ID)
  - `MID`(string, 商场ID)
  - `Type`(int, 固定 3)
  - `IsCancel`(bool, 是否为取消收藏操作，取自 `isCancel` 状态)
- **关键字段**：`d`（bool，操作后的收藏状态）
- **业务用途**：收藏或取消收藏影院商户。成功后根据 `d` 更新收藏高亮 class 与 `isCancel` 状态。

---

## 辅助文件说明
- **`views/cinema/utils/util.js`**：影院模块常量与工具方法。`constObject()` 返回 `apiDomain`（`{domain}api/cinema/`）、`mDomain`（`{domain}a/cinema/{mallId}/`）、`siteDomain_Map_WebSite`、`pageSize` 等常量；`apiPrefix(url)` 拼接影院 API 前缀；提供 `trim`、`showTimeFormat`、`getStrSplit`、`signFigures`（有效数字四舍五入）、`priceToYuan`（分转元）、`formatVCode`、`isToday`、`hasServiceFee`（按 mallID 白名单控制是否显示服务费）、`newGoToPage`（页面栈满时自动切换 redirectTo）等工具方法。无后端接口调用。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
|------|---------|------|---------|
| 1 | Cinema/GetFilmDetail | 影片详情 | home/detail/index.js |
| 2 | Cinema/GetCinemaConfig | 选片购票、下单支付 | home/selectMovie/index.js、home/orderpay/index.js |
| 3 | Cinema/GetCinemaDiscount | 选片购票 | home/selectMovie/index.js |
| 4 | Cinema/GetFilmList | 选片购票 | home/selectMovie/index.js |
| 5 | Cinema/GetPlayList | 选片购票 | home/selectMovie/index.js |
| 6 | Cinema/GetSeatList | 选座 | home/seat/index.js |
| 7 | Cinema/GetFilmOthersInfo | 下单支付 | home/orderpay/index.js |
| 8 | Cinema/GetDiscountList | 下单支付 | home/orderpay/index.js |
| 9 | CinemaOrder/Pay | 下单支付 | home/orderpay/index.js |
| 10 | CinemaOrder/GetOrderDetail | 支付结果、订单详情 | home/payresult/index.js、order/detail/index.js |
| 11 | CinemaOrder/OrderPay | 订单详情 | order/detail/index.js |
| 12 | CinemaOrder/CancelOrder | 订单详情 | order/detail/index.js |
| 13 | CinemaOrder/GetOrderList | 订单列表 | order/list/index.js |
| 14 | Comment/GetList | 选片购票 | home/selectMovie/index.js |
| 15 | shop/IsLaud | 选片购票 | home/selectMovie/index.js |
| 16 | shop/IsCollection | 选片购票 | home/selectMovie/index.js |
| 17 | shop/LaudInsertAsy | 选片购票 | home/selectMovie/index.js |
| 18 | shop/Favourite | 选片购票 | home/selectMovie/index.js |

---

## 关键业务流程串联
### 流程1：影片浏览与选座购票
1. 用户进入 `selectMovie` 选片购票页，`onLoad` 调用 `Cinema/GetCinemaConfig` 查询影院配置获取 `CinemaID`
2. 配置成功后并行调用 `Cinema/GetFilmList` 拉取影片列表与 `Cinema/GetCinemaDiscount` 拉取优惠信息
3. 用户切换影片 swiper，触发 `Cinema/GetPlayList` 拉取该影片的场次列表
4. 用户点击场次（校验未停售）跳转 `seat` 选座页，`onShow` 调用 `Cinema/GetSeatList` 拉取座位图
5. 用户选座（校验最大选座数、情侣座成对、不留单个空位）后点击确认，跳转 `orderpay` 下单支付页

### 流程2：下单支付
1. `orderpay` 页面 `onLoad` 调用 `Cinema/GetCinemaConfig` 拉取购票协议
2. `onShow` 解析座位信息，调用 `Cinema/GetFilmOthersInfo` 拉取场次附加信息与分区定价
3. 附加信息加载成功后调用 `Cinema/GetDiscountList` 拉取可用优惠列表
4. 用户选择优惠（单选/多选/成组券），`RefreshPrice` 实时计算优惠后金额
5. 用户填写手机号并点击支付，调用 `CinemaOrder/Pay` 提交订单
6. `PayOrderId` 为空（0 元单）直接跳转 `payresult`；非空拉起支付组件并轮询支付状态
7. 支付失败根据 `m` 码（1213/1214 重新选座、1216 价格变动）展示对应弹窗，1216 时记录 `qmmTradeNo` 供重试使用

### 流程3：支付结果轮询
1. 支付完成跳转 `payresult` 页面，`onShow` 调用 `CinemaOrder/GetOrderDetail` 查询订单状态
2. 订单状态为「出票成功」直接跳转订单详情页
3. 否则启动 10 秒倒计时定时器，倒计时结束自动跳转订单详情页

### 流程4：订单列表与详情
1. 用户进入 `order/list` 订单列表页，`onShow` 调用 `CinemaOrder/GetOrderList` 拉取订单列表
2. 待支付订单启动 1 秒倒计时定时器，实时更新「剩余支付时间」
3. 用户点击订单跳转 `order/detail` 订单详情页，`onShow` 调用 `CinemaOrder/GetOrderDetail` 拉取详情
4. 待支付订单启动倒计时，超时后弹窗「订单已关闭，请您重新下单」
5. 用户可点击「去支付」调用 `CinemaOrder/OrderPay` 重新发起支付
6. 用户可点击「取消订单」调用 `CinemaOrder/CancelOrder` 取消订单
7. 出票中状态可点击「刷新状态」调用 `CinemaOrder/GetOrderDetail` 刷新出票结果

### 流程5：影院点赞与收藏
1. 用户进入选片购票页，预留调用 `shop/IsLaud` 与 `shop/IsCollection` 查询初始点赞与收藏状态
2. 用户点击点赞按钮，未登录跳转授权页，已登录调用 `shop/LaudInsertAsy` 更新点赞数与高亮 class
3. 用户点击收藏按钮，未登录跳转授权页，已登录调用 `shop/Favourite` 切换收藏状态（依据 `IsCancel` 决定收藏或取消）
