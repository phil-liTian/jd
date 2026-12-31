# payment(支付) 接口调用清单

> 本文档整理 `views/payment/` 模块下所有页面调用的后端接口，用于接口维护与知识检索。所有接口均通过 `common.invokeAPI` 调用，请求域名为 `getApp().globalData.domain`（页面中保存为 `self.domain`），接口前缀为 `api/pay/`。模块涵盖支付订单详情与退款详情展示。

## 模块概览
- `index/`：支付订单详情页（展示订单金额/支付状态/支付信息/订单信息/倒计时/退款进度）（有接口调用）
- `refund/`：退款详情页（展示退款单号/原因/途径/金额/退款进度/商场客服电话）（有接口调用）
- `utils/`：工具函数（PUtil.js 等）（无后端接口调用）

## API 根路径约定
- `$SiteDomain_API = 'api/pay/'` → 拼接 `self.domain + 'api/pay/' + 'pay/XXX'`，所有 payment 模块接口均走此前缀
- `$SiteDomain = 'a/pay/'` → H5 页面路由前缀，用于跳转退款详情页 `a/pay/<mid>/pay/refunddetail?id=<orderNO>`
- `self.domain` → 页面通过 `master.build` 注入的商场域名（等同于 `getApp().globalData.domain`）
- `master.build` → 页面构造器封装，注入 `domain`、`popPay` 等通用能力

---

## api/pay/pay/GetOrderLog
- **调用文件**：`views/payment/index/detail.js`、`views/payment/refund/detail.js`
- **调用方法**：`getOrderLog`（index 页）、`getdata`（refund 页）
- **所属模块**：支付详情-退款日志、退款详情-退款日志
- **触发时机**：index 页进入 `onLoad` 调用 `getdata` 后，若订单存在退款列表（`d.RefundList`）则对每条退款单循环调用本接口查询退款日志；refund 页进入 `onLoad` 调用 `getdata` 时直接调用本接口
- **请求参数**：
  - `OrderNo`(string, 订单号，index 页来自循环项 `refundList[i]`，refund 页来自 `this.data._oid` 即页面参数 options.id)
  - `MallId`(string, 商场ID，来自 `getApp().globalData.mallId`)
- **关键字段**：`Amount`、`Logs`、`Logs[0].EventTime`、`RefundId`、`RefundReson`、`Channel`、`MallTel`
- **业务用途**：查询退款单的金额与处理日志。index 页用于在支付详情页底部渲染退款进度条目（金额、最新事件时间、跳转退款详情页链接），仅取 `Logs[0]` 作为最新进度；refund 页用于完整渲染退款详情（退款单号、原因、途径、金额）与退款进度时间线（遍历 `Logs` 数组），同时取出 `MallTel` 提供客服电话拨打入口。失败时仅 console 打印错误不 toast。

---

## api/pay/pay/getorderinfo
- **调用文件**：`views/payment/index/detail.js`
- **调用方法**：`getdata`
- **所属模块**：支付详情-订单详情（已登录）
- **触发时机**：进入支付详情页 `onLoad` 时调用（`common.isLogin()` 返回 true 时走本接口，否则走 `GetOrderInfoWithOutLogin`）
- **请求参数**：
  - `OrderId`(string, 订单ID，来自页面参数 `options.id` 存入 `_oid`)
  - `DataSource`(number, 固定值 10)
  - `MallId`(string, 商场ID)
  - `SupportAliOpenPay`(boolean, 固定 false)
- **关键字段**：`State`、`Amount`、`ExpireTime`、`OrderTitle`、`OrderType`、`PayChannel`、`PaymentTime`、`TransactionId`、`OrderInfo`、`RefundList`
- **业务用途**：查询支付订单详情。依据 `State`（1 待支付/2 支付中/3 成功/4 关闭）分支渲染：待支付/支付中启动倒计时（`ExpireTime`）并标记 `isPaying`，展示订单金额与支付单号；支付成功额外展示支付方式（`PayChannel`）与支付时间（`PaymentTime`）及支付方订单号（`TransactionId`）；遍历 `OrderInfo` 对象渲染订单信息键值对列表；存在 `RefundList` 时对每条退款单调用 `GetOrderLog` 渲染退款进度。失败时 console 打印并置 `isPaying` 为 false。

---

## api/pay/pay/GetOrderInfoWithOutLogin
- **调用文件**：`views/payment/index/detail.js`
- **调用方法**：`getdata`
- **所属模块**：支付详情-订单详情（未登录）
- **触发时机**：进入支付详情页 `onLoad` 时调用（`common.isLogin()` 返回 false 时走本接口，URL 与已登录分支不同但请求参数与响应结构完全一致）
- **请求参数**：
  - `OrderId`(string, 订单ID)
  - `DataSource`(number, 固定值 10)
  - `MallId`(string, 商场ID)
  - `SupportAliOpenPay`(boolean, 固定 false)
- **关键字段**：`State`、`Amount`、`ExpireTime`、`OrderTitle`、`OrderType`、`PayChannel`、`PaymentTime`、`TransactionId`、`OrderInfo`、`RefundList`
- **业务用途**：未登录场景下的订单详情查询，与 `pay/getorderinfo` 字段与渲染逻辑完全一致，仅 URL 不同以支持未登录访问。具体渲染分支参见 `pay/getorderinfo` 条目。

> 注：`getorderinfo` 与 `GetOrderInfoWithOutLogin` 在代码中通过 `needLogin ? 'pay/getorderinfo' : 'pay/GetOrderInfoWithOutLogin'` 三元运算分支，前者注意 URL 全小写而后者为驼峰，文档按代码原样记录。

---

## 辅助文件说明
- **`views/payment/utils/PUtil.js`**：payment 模块工具函数，提供 `getPayStateStr(state)`（支付状态码转中文文案）、`processOrderNo(orderNo)`（订单号格式化展示，如每 4 位加空格）等工具方法。无后端接口调用。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | api/pay/pay/GetOrderLog | 支付详情/退款详情-退款日志 | index/detail.js、refund/detail.js |
| 2 | api/pay/pay/getorderinfo | 支付详情-订单详情（已登录） | index/detail.js |
| 3 | api/pay/pay/GetOrderInfoWithOutLogin | 支付详情-订单详情（未登录） | index/detail.js |

---

## 关键业务流程串联
### 流程1：支付订单详情完整链路
1. 用户从订单列表或支付结果跳转进入支付详情页 `index/` → `onLoad` 取 `options.id` 存入 `_oid` → 调用 `getdata`
2. `getdata` 依据 `common.isLogin()` 分支：已登录调用 `pay/getorderinfo`，未登录调用 `pay/GetOrderInfoWithOutLogin`
3. 订单详情返回后依据 `State` 渲染：待支付/支付中启动 `countDown` 倒计时（基于 `ExpireTime`），标记 `isPaying`；支付成功展示支付方式与支付时间
4. 渲染订单信息列表（遍历 `OrderInfo` 对象）、支付单号（`processOrderNo` 格式化）、支付方订单号（支付成功时展示）
5. 若返回 `RefundList` 非空 → 对每条退款单循环调用 `pay/GetOrderLog` → 渲染退款进度条目（金额、最新事件时间、跳转退款详情页链接 `a/pay/<mid>/pay/refunddetail?id=<orderNO>`）

### 流程2：退款详情查看链路
1. 用户从支付详情页底部退款进度条目点击跳转，或从订单列表点击退款单 → 进入退款详情页 `refund/` → `onLoad` 取 `options.id` 存入 `_oid` → 调用 `getdata`
2. `getdata` 调用 `pay/GetOrderLog` 查询退款单详情
3. 渲染退款单号（`RefundId` 经 `processOrderNo` 格式化）、退款原因（`RefundReson`）、退款途径（`Channel`）、退款金额（`Amount`）
4. 遍历 `Logs` 数组渲染退款进度时间线（每条含 `Remark` 与 `EventTime`），首项标记 `first: true` 作为时间线起点
5. 顶部展示商场客服电话（`MallTel`），用户点击可调起 `wx.makePhoneCall` 拨打
