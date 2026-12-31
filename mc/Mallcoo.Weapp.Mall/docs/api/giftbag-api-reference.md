# giftbag(券包) 接口调用清单

> 本文档整理 `views/giftbag/` 模块下所有页面与组件调用的后端接口，用于接口维护与知识检索。所有接口均通过 `common.invokeAPI` 调用，请求域名为 `getApp().globalData.domain`。

## 模块概览
- `index/`：券包详情与购买页（有接口调用）
- `detail/`：券包订单详情页（有接口调用）
- `order/`：券包订单列表页（有接口调用）
- `payresult/`：支付结果页（无后端接口调用）
- `components/mc-popsession/`：场次选择弹框组件（有接口调用）
- `components/mc-siderlink/`：侧边悬浮链接组件（无后端接口调用）
- `components/lottery-countdown/`：倒计时组件（无后端接口调用）

## API 根路径约定
- `getApp().globalData.domain` → 主接口域名，拼接 `api/giftbag/CouponPackage/*` 券包相关接口
- `api.ApiRootUrl_LiteApp` → 小程序码服务前缀，用于生成分享海报小程序码

---

## api/giftbag/CouponPackage/GetCouponPackage
- **调用文件**：`views/giftbag/index/index.js`
- **调用方法**：`getCouponPackage`
- **所属模块**：券包详情
- **触发时机**：进入券包详情页加载数据时调用
- **请求参数**：
  - `ID`(string, 券包ID，来自页面参数 options.id)
  - `Mallid`(string, 商场ID)
- **关键字段**：`Photo`、`Packages`、`PutInCoupons`、`Name`、`Price`、`Bonus`、`Hasunitprice`、`IsMixedPay`、`IsSupportShare`、`BussinessID`
- **业务用途**：获取券包完整信息并渲染详情页，包含券包图片、名称、价格、积分、包含的优惠券分组列表，处理自定义计价、是否支持分享、生成分享海报数据与底部购买按钮展示。

---

## api/giftbag/CouponPackage/BuyCouponPackage
- **调用文件**：`views/giftbag/index/index.js`
- **调用方法**：`buyCouponPackage`（购买按钮事件）
- **所属模块**：券包购买
- **触发时机**：用户在券包详情页点击购买按钮时调用
- **请求参数**：
  - `ID`(string, 券包ID)
  - `Mallid`(string, 商场ID)
  - `BuyPackages`(array, 购买的券包列表，每项含 `PackageID`、`Num`、`CouponIDs`选中券ID数组、`SessionIDs`场次ID数组)
  - `Price`(number, 支付金额，自定义计价时为 calculatePrice)
  - `Bonus`(number, 支付积分，混合支付时为 calculateBonus)
  - `CallbackUrl`(string, 支付结果回调地址)
- **关键字段**：`PayOrderID`、`OrderID`
- **业务用途**：提交券包购买请求并生成订单，价格大于0时唤起支付弹框完成支付，价格为0时直接跳转支付结果页；支付成功后请求订阅消息。错误码处理：m=110 无购买次数、m=321 需开通会员、et 返回冲突券包ID用于定位。

---

## api/giftbag/CouponPackage/OrderDetail
- **调用文件**：`views/giftbag/detail/index.js`
- **调用方法**：`getOrderDetail`
- **所属模块**：订单详情
- **触发时机**：进入订单详情页 onLoad 时调用
- **请求参数**：
  - `ID`(string, 订单ID，来自页面参数 options.id)
  - `Mallid`(string, 商场ID)
- **关键字段**：`PayOrderID`、`BussinessID`
- **业务用途**：获取券包订单详情并渲染，拼接支付订单查看地址，并根据 BussinessID 加载对应的券组件数据展示已购买的优惠券。

---

## api/giftbag/CouponPackage/GetOrderList
- **调用文件**：`views/giftbag/order/index.js`
- **调用方法**：`getOrderList`
- **所属模块**：订单列表
- **触发时机**：进入订单列表页首次加载及上拉触底分页加载时调用
- **请求参数**：
  - `PageIndex`(number, 页码)
  - `PageSize`(number, 每页条数)
  - `MallID`(string, 商场ID)
- **关键字段**：`Photo`、`PayOrderStatus`
- **业务用途**：分页获取用户券包订单列表，格式化订单图片，根据支付状态设置样式类（4高亮、3蓝色），支持上拉加载更多并处理无数据与加载完成提示。

---

## api/giftbag/CouponPackage/CancelOrder
- **调用文件**：`views/giftbag/order/index.js`
- **调用方法**：`cancelOrder`
- **所属模块**：订单列表
- **触发时机**：用户确认取消订单或支付倒计时结束自动取消时调用
- **请求参数**：
  - `ID`(string, 订单ID，手动传入或取 checkedOrderId)
- **关键字段**：`m`(操作结果标识)
- **业务用途**：取消指定券包订单，手动取消成功后提示并重置列表重新加载；倒计时自动取消（auto=true）时静默处理并刷新列表。

---

## api/giftbag/CouponPackage/RefundOrder
- **调用文件**：`views/giftbag/order/index.js`
- **调用方法**：`refundConfirm`
- **所属模块**：订单列表
- **触发时机**：用户在退款弹框点击确定退款时调用
- **请求参数**：
  - `ID`(string, 退款订单ID)
  - `Mallid`(string, 商场ID)
- **关键字段**：`m`(操作结果标识)
- **业务用途**：对已支付券包订单申请退款，成功后提示退款成功并刷新订单列表。

---

## api/giftbag/CouponPackage/CouponSessionList
- **调用文件**：`views/giftbag/components/mc-popsession/mc-popsession.js`
- **调用方法**：`getCouponSessionList`
- **所属模块**：场次选择
- **触发时机**：打开场次选择弹框时调用
- **请求参数**：
  - `ID`(string, 券包ID)
  - `PackageID`(string, 子券包ID)
  - `RuleID`(string, 规则ID)
  - `Mallid`(string, 商场ID)
- **关键字段**：`Sessions`、`RemainCount`
- **业务用途**：获取指定券包规则下的可选场次列表（按日期分组），供用户在购买含场次券(VoucherType=7)时选择具体使用场次。

---

## api/giftbag/CouponPackage/CheckCouponSession
- **调用文件**：`views/giftbag/components/mc-popsession/mc-popsession.js`
- **调用方法**：`checkCouponSession`
- **所属模块**：场次选择
- **触发时机**：用户在场次弹框选中某个场次确认时调用
- **请求参数**：
  - `SessionID`(string, 选中场次ID)
  - `ID`(string, 券包ID)
  - `PackageID`(string, 子券包ID)
  - `RuleID`(string, 规则ID)
  - `Mallid`(string, 商场ID)
- **关键字段**：`m`(校验结果标识)
- **业务用途**：校验选中场次是否可用，校验通过(m=1)则触发 checkSession 事件将场次回传给购买页；校验失败则将该场次剩余数置0并提示。

---

## 辅助文件说明
- **`views/giftbag/payresult/index.js`**：支付结果展示页，无后端接口调用。
- **`views/giftbag/components/mc-siderlink/mc-siderlink.js`**：侧边悬浮链接组件，负责展示与跳转，无后端接口调用。
- **`views/giftbag/components/lottery-countdown/lottery-countdown.js`**：倒计时组件，纯前端计时逻辑，无后端接口调用。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | api/giftbag/CouponPackage/GetCouponPackage | 券包详情 | index/index.js |
| 2 | api/giftbag/CouponPackage/BuyCouponPackage | 券包购买 | index/index.js |
| 3 | api/giftbag/CouponPackage/OrderDetail | 订单详情 | detail/index.js |
| 4 | api/giftbag/CouponPackage/GetOrderList | 订单列表 | order/index.js |
| 5 | api/giftbag/CouponPackage/CancelOrder | 订单列表 | order/index.js |
| 6 | api/giftbag/CouponPackage/RefundOrder | 订单列表 | order/index.js |
| 7 | api/giftbag/CouponPackage/CouponSessionList | 场次选择 | components/mc-popsession/mc-popsession.js |
| 8 | api/giftbag/CouponPackage/CheckCouponSession | 场次选择 | components/mc-popsession/mc-popsession.js |

---

## 关键业务流程串联
### 券包购买流程
1. 进入详情页 `getCouponPackage` 获取券包信息与优惠券分组
2. 若包含场次券，通过 `CouponSessionList` 获取场次并 `CheckCouponSession` 校验场次
3. 点击购买调用 `BuyCouponPackage` 生成订单
4. 价格大于0唤起支付弹框，价格为0直接跳转支付结果页 `payresult`

### 订单管理流程
1. 订单列表页 `GetOrderList` 分页加载订单
2. 未支付订单可点击进入 `OrderDetail` 查看详情
3. 未支付订单可 `CancelOrder` 取消（或倒计时自动取消）
4. 已支付订单可 `RefundOrder` 申请退款