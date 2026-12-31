# mallcoopay(mallcoo 支付) 接口调用清单

> 本文档整理 `views/mallcoopay/` 模块下所有页面与组件调用的后端接口，用于接口维护与知识检索。所有接口均通过 `common.invokeAPI` 调用，请求域名为 `getApp().globalData.domain`。

## 模块概览
- `index/`：支付主页（输入金额/扫码支付，调起微信支付）（有接口调用）
- `orderList/`：订单列表页（有接口调用）
- `orderDetail/`：订单详情页（有接口调用）
- `orderSnapshot/`：订单快照页（有接口调用）
- `paymentResult/`：支付结果页（有接口调用）
- `error/`：错误页（无后端接口调用）
- `components/`：通用组件（mc-numdot/mc-numkeyboard/mc-popdes）（无后端接口调用）
- `utils/`：工具函数（util.js/WxCountUp.js）（无后端接口调用）

## API 根路径约定
- `api.ApiRoutUrl_MallcooPay` → `getApp().globalData.domain + 'api/mallcoopay/'`，mallcoopay 自有订单与支付接口
- `api.ApiRootUrl_Home` → `getApp().globalData.domain + 'api/home/'`，商场/商户信息接口
- `api.ApiRootUrl_Content` → `getApp().globalData.domain + 'api/content/'`，内容推荐接口

---

## api/mallcoopay/MallPay/AddUuidInfo
- **调用文件**：`views/mallcoopay/index/index.js`、`views/mallcoopay/orderList/index.js`
- **调用方法**：`addUuidInfo()`
- **所属模块**：支付主页 / 订单列表页 - 用户标识埋点
- **触发时机**：支付主页 `getUUID()` 异步获取到 UUID 后调用；订单列表页 `onShow` 时获取 UUID 后调用
- **请求参数**：
  - `MallID`(Number, 商场 ID，取自 `getApp().globalData.mallId`)
  - `UUID`(String, 用户临时标识，由 `common.getLigthUID()` 生成)
  - `UID`(Number, 已登录用户的 `_uid` Cookie 值；未登录传 0)
- **关键字段**：`res.m`
- **业务用途**：服务端建立 UUID 与登录用户的关联，用于跨页面待支付订单聚合、风控反作弊与埋点统计；接口无需处理返回结果，仅做后台写入。

---

## api/mallcoopay/MallPay/CancelOrder
- **调用文件**：`views/mallcoopay/index/index.js`、`views/mallcoopay/orderList/index.js`、`views/mallcoopay/orderSnapshot/index.js`
- **调用方法**：`confirmCallBack()`(index/orderList)、`handleCancel()`(orderSnapshot)
- **所属模块**：支付主页 / 订单列表页 / 订单快照页 - 订单取消
- **触发时机**：用户在待支付订单弹窗点击「确认取消」后调用；订单快照页倒计时结束时自动触发（`isAuto=true`）
- **请求参数**：
  - `OrderID`(Number, 待取消订单 ID)
  - `UUID`(String, 用户临时标识，由 `common.getLigthUID()` 生成)
  - `ShopID`(Number, 商户 ID，orderSnapshot 调用方额外传)
  - `isAuto`(Boolean, 是否系统自动取消，orderSnapshot 调用方传)
- **关键字段**：`res.m`、`res.e`
- **业务用途**：取消待支付订单，服务端释放权益、回退优惠券/积分等占用资源。返回 `m==1` 表示成功，前端隐藏对应订单卡片并刷新列表；`m==1132` 表示订单已取消需提示用户勿重复操作并刷新列表；`m==1135` 表示权益退回失败，弹窗提示用户重试或联系商场服务人员。

---

## api/mallcoopay/MallPay/OutPreOrderCache
- **调用文件**：`views/mallcoopay/index/index.js`
- **调用方法**：`handleOutPreOrderCache()`
- **所属模块**：支付主页 - 预下单缓存清理
- **触发时机**：页面 `onUnload` 卸载时，若存在 `preUserOrderId`（已创建预下单缓存）则调用
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `PreUserOrderId`(String, 预下单缓存 ID，由 `createPreOrderCache` 返回)
- **关键字段**：`res.m`
- **业务用途**：用户离开支付页且未完成正式下单时，通知服务端清理预下单缓存（包含猫管家商户码、用户头像昵称等临时数据），避免脏数据残留影响下次下单。

---

## api/mallcoopay/MallPay/AddMXFQUserInfo
- **调用文件**：`views/mallcoopay/index/index.js`
- **调用方法**：`addMXFQUserInfo()`
- **所属模块**：支付主页 - 猫星分期用户信息埋点
- **触发时机**：`onLoad` 时检测到 `IsSignUp` 参数或 `actStatus==1`（活动报名场景）时调用
- **请求参数**：
  - `MallID`(Number, 商场 ID)
- **关键字段**：`res.m`
- **业务用途**：向服务端写入当前用户参与了猫星分期（MXFQ）相关活动的报名信息，用于活动方统计与资格校验；前端无需处理返回。

---

## api/mallcoopay/MallPay/GetStatus
- **调用文件**：`views/mallcoopay/index/index.js`
- **调用方法**：`getStatus()`
- **所属模块**：支付主页 - 商户支付状态校验
- **触发时机**：页面 `onShow` 时调用；首次加载时显示 loading
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `ShopID`(Number, 商户 ID)
  - `CBUrl`(String, 当前页面 URL，用于回跳)
- **关键字段**：`res.d.IsNormal`、`res.d.IsAlipaySCF`、`res.d.IsSupportMXFQJD`、`res.d.MXFQJDUrl`
- **业务用途**：校验当前商户是否支持扫码买单、是否仅支持支付宝扫码、是否支持猫星分期白条以及白条跳转链接。若商户不支持则弹窗提示用户并引导跳转，若支持白条则记录白条 URL 供「使用白条」按钮跳转。

---

## api/mallcoopay/MallPay/GetOrderList
- **调用文件**：`views/mallcoopay/index/index.js`、`views/mallcoopay/orderList/index.js`
- **调用方法**：`getWaitPayOrderList()`(index)、`getOrderList()`(orderList)
- **所属模块**：支付主页待支付订单 / 订单列表页分页加载
- **触发时机**：支付主页 `getUUID()` 异步获取 UUID 后调用，订单取消成功后或关闭支付弹窗后刷新调用；订单列表页 `onShow`、搜索、下拉刷新、加载更多、取消订单后调用
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `ShopID`(Number, 商户 ID，仅 index 调用方传)
  - `OrderStatus`(Number, 订单状态过滤，index 固定传 1=待支付)
  - `UUID`(String, 用户临时标识)
  - `LastID`(Number, 分页游标，orderList 调用方传，首页传 0)
  - `Count`(Number, 每页条数，orderList 默认 10)
  - `ShopName`(String, 商户名搜索关键字，orderList 调用方传)
- **关键字段**：`OrderID`、`PayOrderID`、`PaymentOrderStatus`、`PaymentAmount`、`TotalFreeAmount`、`OrderPrice`、`RefundUserAmount`、`ShopID`、`ShopName`、`ShopLogo`、`ExpireDate`、`NowDate`、`IsAliSCF`
- **业务用途**：获取用户的订单列表（支付主页只取待支付订单用于显示顶部待支付卡片，订单列表页用于完整列表分页）。前端计算 `ExpireDate - NowDate` 倒计时，根据 `PaymentOrderStatus` 跳转快照页或详情页，金额字段统一由 `util.priceToYuan` 转元，并格式化商户 logo 与超长商户名。

---

## api/mallcoopay/MallPay/CreateOrder
- **调用文件**：`views/mallcoopay/index/index.js`
- **调用方法**：`handleCreateOrder()`
- **所属模块**：支付主页 - 创建订单
- **触发时机**：用户点击「确认支付」按钮，触发节流后调用
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `ShopID`(Number, 商户 ID)
  - `BuyType`(Number, 买单方式：1=线下物料码，2=猫管家商户码，3=猫管家指定金额，4=应用内链接进入)
  - `PaymentPrice`(Number, 支付金额，单位分)
  - `NotPartInPrice`(Number, 不参与优惠金额，单位分)
  - `FreeAmount`(Number, 抹零金额，单位分)
  - `RightsModelList`(Array, 选中的权益模型列表)
  - `MallName`(String, 商场名称)
  - `UUID`(String, 用户临时标识)
  - `WxOpenID`(String, 微信 OpenID)
  - `MPAccountName`(String, 猫管家账户名，BuyType 2/3 时传)
  - `MPAccountUserId`(Number, 猫管家账户用户 ID)
  - `PreUserOrderId`(String, 预下单缓存 ID)
  - `CDescriptionID`(String, 商户说明 ID，无则空字符串)
  - `CurrentSource`(Number, 当前来源，固定 0)
- **关键字段**：`res.d.PayOrderID`、`res.d.OrderID`、`res.e`、`res.d.OrderID`(错误时)
- **业务用途**：创建支付订单。成功后若返回 `PayOrderID` 则调起支付弹窗组件 `popPay`；若仅返回 `OrderID` 则跳转到支付结果页；失败时若返回 `OrderID` 跳支付结果页带错误信息，否则跳错误页。下单成功后清空 `preUserOrderId` 避免重复清理。

---

## api/mallcoopay/shop/get
- **调用文件**：`views/mallcoopay/index/index.js`、`views/mallcoopay/paymentResult/index.js`
- **调用方法**：`getShopDetail()`
- **所属模块**：支付主页 / 支付结果页 - 商户详情
- **触发时机**：支付主页 `onShow` 时调用；支付结果页 `onLoad` 时若携带 `error` 参数（下单失败场景）调用
- **请求参数**：
  - `ID`(Number, 商户 ID)
  - `MallID`(Number, 商场 ID)
- **关键字段**：`Logo`、`Photo`、`Name`、`ShopID`
- **业务用途**：获取商户基本信息（Logo、Banner、名称）。支付主页用于头部展示与 Banner 渲染；支付结果页失败场景下用于组装订单信息卡片（商户名、Logo、跳转商户详情链接），并在缺少 Logo 时使用默认占位图。

---

## api/home/Mall/Get
- **调用文件**：`views/mallcoopay/index/index.js`
- **调用方法**：`getMallDetail()`
- **所属模块**：支付主页 - 商场详情
- **触发时机**：页面 `onShow` 时调用
- **请求参数**：
  - `ID`(Number, 商场 ID)
- **关键字段**：`Logo`、`Name`
- **业务用途**：获取商场信息用于支付页头部展示商场名称与 Logo，Logo 缺失时不做替换。商场名称同时作为 `CreateOrder` 请求参数传给服务端。

---

## api/mallcoopay/MallPay/CreatePreOrderCache
- **调用文件**：`views/mallcoopay/index/index.js`
- **调用方法**：`createPreOrderCache()`
- **所属模块**：支付主页 - 预下单缓存创建
- **触发时机**：页面 `onShow` 中，`getUserInfo()` 与 `getUUID()` 均 resolve 后，若 `BuyType==2||3` 且存在 `MPAccountName` 且尚未创建缓存时调用
- **请求参数**：
  - `ShopID`(Number, 商户 ID)
  - `MPAccountName`(String, 猫管家账户名)
  - `UUID`(String, 用户临时标识)
  - `NickName`(String, 用户昵称)
  - `Avatar`(String, 用户头像 URL)
- **关键字段**：`res.m`、`res.d.PreUserOrderId`
- **业务用途**：服务端创建预下单缓存，记录猫管家账户名、用户头像昵称等临时信息。返回 `PreUserOrderId` 保存到 `data`，后续 `CreateOrder` 时传入，页面卸载时通过 `OutPreOrderCache` 清理。

---

## api/mallcoopay/MallPay/GetUserInfo
- **调用文件**：`views/mallcoopay/index/index.js`
- **调用方法**：`getUserInfo()`
- **所属模块**：支付主页 - 用户信息
- **触发时机**：页面 `onShow` 中通过 `Promise.all` 与 `getUUID()` 并行调用
- **请求参数**：
  - `MallID`(Number, 商场 ID)
- **关键字段**：`Avatar`、`NickName`、`Bonus`
- **业务用途**：获取用户在当前商场的账户信息（积分、昵称、头像）用于支付页头部展示。积分超过 9999 时格式化为「1w」或「100w+」展示。头像缺失时使用全局默认头像占位。

---

## api/mallcoopay/MallPay/GetShopDesc
- **调用文件**：`views/mallcoopay/index/index.js`
- **调用方法**：`getDesc()`
- **所属模块**：支付主页 - 商户说明
- **触发时机**：`onLoad` 时若 URL 参数携带 `cdid`（商户说明 ID）则调用
- **请求参数**：
  - `ID`(Number, 商户说明 ID)
- **关键字段**：`res.m`、`res.d.Desc`
- **业务用途**：获取商户说明富文本（活动规则、用券说明等），保存到 `payDesc` 供「商户说明」弹窗组件展示。

---

## api/mallcoopay/MallPay/GetOrderInfo
- **调用文件**：`views/mallcoopay/orderDetail/index.js`、`views/mallcoopay/paymentResult/index.js`
- **调用方法**：`getOrderInfo()`
- **所属模块**：订单详情页 / 支付结果页 - 订单详情
- **触发时机**：订单详情页 `onLoad` 获取 UUID 后调用，下拉刷新时重新调用；支付结果页 `onLoad` 时（无 error 参数）获取 UUID 后调用
- **请求参数**：
  - `OrderID`(Number, 订单 ID)
  - `UUID`(String, 用户临时标识)
  - `ShopID`(Number, 商户 ID，orderDetail 调用方传)
- **关键字段**：`PaymentAmount`、`NotPartInDiscountAmount`、`TotalFreeAmount`、`OrderPrice`、`RefundUserAmount`、`RefundOrderModelList`、`DeductionDetailsModel`、`ShopID`、`ShopName`、`ShopLogo`、`PaymentOrderStatus`、`OrderID`
- **业务用途**：获取订单完整详情用于详情页/支付结果页展示。金额字段统一转元，退款记录与抵扣明细遍历处理；组装商户详情跳转链接与订单详情跳转链接。支付结果页会根据 `PaymentOrderStatus` 是否为终态（3=成功，4=失败）决定是否进入订单状态轮询。

---

## api/mallcoopay/MallPay/GetOrderSnapShot
- **调用文件**：`views/mallcoopay/orderSnapshot/index.js`
- **调用方法**：`getOrderSnapShot()`
- **所属模块**：订单快照页 - 订单快照查询
- **触发时机**：页面 `onShow` 时获取 UUID 后调用；倒计时结束后重新拉取
- **请求参数**：
  - `OrderID`(Number, 订单 ID)
  - `ShopID`(Number, 商户 ID)
  - `UUID`(String, 用户临时标识)
- **关键字段**：`PaymentAmount`、`NotPartInDiscountAmount`、`TotalFreeAmount`、`OrderPrice`、`DeductionDetailsModel`、`ShopID`、`ShopLogo`、`NowDate`、`ExpireDate`、`ShowDiscountTip`
- **业务用途**：获取待支付订单的快照信息用于快照页展示。前端根据 `NowDate` 与 `ExpireDate` 启动倒计时，倒计时归零自动调用 `CancelOrder`（isAuto=true）取消订单并跳转订单详情页。错误码 `1124` 表示订单已不存在或状态异常，直接跳转详情页。

---

## api/mallcoopay/MallPay/GetOrderStateInfo
- **调用文件**：`views/mallcoopay/paymentResult/index.js`
- **调用方法**：`getOrderStateInfo()`
- **所属模块**：支付结果页 - 订单状态首次查询
- **触发时机**：支付结果页 `getOrderInfo()` 返回订单非终态（`PaymentOrderStatus` 不为 3/4）时调用
- **请求参数**：
  - `OrderID`(Number, 订单 ID)
  - `UUID`(String, 用户临时标识)
- **关键字段**：`res.d.PaymentOrderStatus`
- **业务用途**：首次查询订单支付状态。若仍非终态则启动 3 秒间隔的 `setInterval` 轮询 `getOrderStateInfoAgain`；若已到终态则隐藏 loading 并更新 `orderInfo.PaymentOrderStatus` 渲染最终结果。

---

## api/mallcoopay/MallPay/GetOrderStateInfoOnce
- **调用文件**：`views/mallcoopay/paymentResult/index.js`
- **调用方法**：`getOrderStateInfoAgain()`
- **所属模块**：支付结果页 - 订单状态轮询单次
- **触发时机**：支付结果页轮询定时器每 3 秒触发；`onShow` 时若定时器存在且未在查询中则立即触发一次
- **请求参数**：
  - `OrderID`(Number, 订单 ID)
  - `UUID`(String, 用户临时标识)
- **关键字段**：`res.d.PaymentOrderStatus`
- **业务用途**：轮询单次查询订单支付状态。`stateSearchLoading` 标志位防止并发请求。若返回 `PaymentOrderStatus==3||4` 表示到达终态，更新 `orderInfo`、清除定时器并隐藏 loading；非终态则继续等待下次定时器触发。

---

## api/content/Recommend/GetRecommend
- **调用文件**：`views/mallcoopay/paymentResult/index.js`
- **调用方法**：`getRecommend()`
- **所属模块**：支付结果页 - 商场推荐位
- **触发时机**：代码中 `getRecommend()` 方法定义但 `onLoad` 中已被注释（`// this.getRecommend()`），目前未触发
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `ModuleID`(Number, 模块 ID，固定 1)
  - `RefID`(String, 引用 ID，空字符串)
  - `SubModuleID`(Number, 子模块 ID，固定 12)
  - `photoWidth`(Number, 推荐图宽度，686)
  - `photoHeight`(Number, 推荐图高度，244)
  - `AppId`(String, 小程序 AppId)
- **关键字段**：`Photo`、`ResUrl`
- **业务用途**：获取商场推荐位内容（图片+跳转链接）展示在支付结果页底部。当前已注释，预留扩展。

---

## 辅助文件说明
- **`views/mallcoopay/error/index.js`**：错误页，仅展示 `options.error` 错误文案与返回按钮，返回按钮跳转到支付主页（重置金额为 0）。无后端接口调用。
- **`views/mallcoopay/utils/util.js`**：mallcoopay 模块本地工具函数，包含 `signFigures`（有效数字处理，金额转分）、`priceToYuan`（金额分转元）、`formatDuring`（毫秒倒计时格式化为「分秒」）等。无后端接口调用。
- **`views/mallcoopay/utils/WxCountUp.js`**：数字动画工具类，用于支付页实际支付金额的滚动动画展示。无后端接口调用。
- **`views/mallcoopay/components/mc-numdot/`**：数字点组件，配合 `mc-numkeyboard` 输入金额时显示数字光标点。无后端接口调用。
- **`views/mallcoopay/components/mc-numkeyboard/`**：数字键盘组件，封装金额输入交互（光标、限制、确认），通过 `handleKeyBoardInput`/`handleKeyBoardConfirm` 事件向页面传值。无后端接口调用。
- **`views/mallcoopay/components/mc-popdes/`**：弹窗描述组件，用于展示商户说明富文本 `payDesc`。无后端接口调用。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | api/mallcoopay/MallPay/AddUuidInfo | 支付主页/订单列表页 | index/index.js、orderList/index.js |
| 2 | api/mallcoopay/MallPay/CancelOrder | 支付主页/订单列表页/订单快照页 | index/index.js、orderList/index.js、orderSnapshot/index.js |
| 3 | api/mallcoopay/MallPay/OutPreOrderCache | 支付主页 | index/index.js |
| 4 | api/mallcoopay/MallPay/AddMXFQUserInfo | 支付主页 | index/index.js |
| 5 | api/mallcoopay/MallPay/GetStatus | 支付主页 | index/index.js |
| 6 | api/mallcoopay/MallPay/GetOrderList | 支付主页/订单列表页 | index/index.js、orderList/index.js |
| 7 | api/mallcoopay/MallPay/CreateOrder | 支付主页 | index/index.js |
| 8 | api/home/shop/get | 支付主页/支付结果页 | index/index.js、paymentResult/index.js |
| 9 | api/home/Mall/Get | 支付主页 | index/index.js |
| 10 | api/mallcoopay/MallPay/CreatePreOrderCache | 支付主页 | index/index.js |
| 11 | api/mallcoopay/MallPay/GetUserInfo | 支付主页 | index/index.js |
| 12 | api/mallcoopay/MallPay/GetShopDesc | 支付主页 | index/index.js |
| 13 | api/mallcoopay/MallPay/GetOrderInfo | 订单详情页/支付结果页 | orderDetail/index.js、paymentResult/index.js |
| 14 | api/mallcoopay/MallPay/GetOrderSnapShot | 订单快照页 | orderSnapshot/index.js |
| 15 | api/mallcoopay/MallPay/GetOrderStateInfo | 支付结果页 | paymentResult/index.js |
| 16 | api/mallcoopay/MallPay/GetOrderStateInfoOnce | 支付结果页 | paymentResult/index.js |
| 17 | api/content/Recommend/GetRecommend | 支付结果页 | paymentResult/index.js（已注释） |

---

## 关键业务流程串联

### 流程1：支付主页进入与下单
1. `onLoad` 解析 URL 参数（`bt`/`mid`/`sid`/`payment_price`/`notpartin_price`/`cdid` 等），计算金额并初始化键盘
2. 若携带 `cdid` 调用 `MallPay/GetShopDesc` 拉取商户说明
3. 若 `IsSignUp||actStatus==1` 调用 `MallPay/AddMXFQUserInfo` 埋点猫星分期活动
4. `onShow` 并行调用 `MallPay/GetStatus`（商户支付状态）、`shop/get`（商户详情）、`Mall/Get`（商场详情）、`MallPay/GetUserInfo`（用户信息）、`MallPay/AddUuidInfo`（UUID 关联）
5. UUID 获取成功后调用 `MallPay/GetOrderList` 拉取待支付订单列表，渲染顶部待支付卡片
6. 若 `BuyType==2||3` 且有猫管家账户名则调用 `MallPay/CreatePreOrderCache` 创建预下单缓存
7. 用户输入金额，触发优惠弹窗组件（`discountModal`）计算权益
8. 用户点击「确认支付」节流触发 `MallPay/CreateOrder` 创建订单
9. 成功返回 `PayOrderID` 调起支付弹窗组件 `popPay`；仅返回 `OrderID` 跳支付结果页；失败跳错误页
10. `onUnload` 时若存在 `preUserOrderId` 调用 `MallPay/OutPreOrderCache` 清理缓存

### 流程2：订单列表页加载与取消
1. `onLoad` 解析 `pageUrl` 并标记登录按钮可见性
2. `onShow` 拉取 UUID 后调用 `MallPay/AddUuidInfo` 埋点
3. 调用 `MallPay/GetOrderList` 拉取首页 10 条订单
4. 前端按 `PaymentOrderStatus` 组装跳转链接（1=快照页，其他=详情页），启动倒计时
5. 用户搜索：输入关键字后重新 `setData({LastID:0})` 并调用 `MallPay/GetOrderList`
6. 用户点击「取消订单」弹窗确认后调用 `MallPay/CancelOrder`
7. 取消成功隐藏对应卡片，延时 300ms 后重置 `LastID=0` 重新拉取列表

### 流程3：订单快照页倒计时与自动取消
1. `onLoad` 解析 `orderid` 与 `sid`
2. `onShow` 获取 UUID 后调用 `MallPay/GetOrderSnapShot` 拉取快照
3. 根据 `NowDate`/`ExpireDate` 计算剩余倒计时并启动 `setTimeout` 定时器
4. 倒计时归零自动调用 `MallPay/CancelOrder`（`isAuto=true`），成功后跳转订单详情页
5. 用户主动点击「取消订单」弹窗确认后调用 `MallPay/CancelOrder`（`isAuto=false`），成功后跳转详情页
6. 错误码 `1124` 表示订单状态已变更，直接跳转详情页

### 流程4：支付结果页状态轮询
1. `onLoad` 解析 `orid` 与 `error` 参数
2. 无 `error`：获取 UUID 后调用 `MallPay/GetOrderInfo` 拉取订单详情
3. 有 `error`：调用 `shop/get` 拉取商户信息，组装失败订单卡片
4. `GetOrderInfo` 返回非终态订单（`PaymentOrderStatus` 不为 3/4）则调用 `MallPay/GetOrderStateInfo` 首次查询
5. 首次查询仍非终态则启动 3 秒间隔 `setInterval` 调用 `MallPay/GetOrderStateInfoOnce` 轮询
6. 轮询到达终态（3=成功，4=失败）后更新 `orderInfo.PaymentOrderStatus`、清除定时器、隐藏 loading
7. `onHide`/`onUnload` 时 `clearInterval` 停止轮询，`onShow` 时若定时器存在则恢复轮询
