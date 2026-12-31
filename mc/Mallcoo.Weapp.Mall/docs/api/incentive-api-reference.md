# incentive(满赠) 接口调用清单

> 本文档整理 `views/incentive/` 模块下所有页面与组件调用的后端接口，用于接口维护与知识检索。所有接口均通过 `common.invokeAPI` 调用，请求域名为 `getApp().globalData.domain`。

## 模块概览
- `index/`：满赠活动列表页（有接口调用）
- `detail/`：满赠活动详情页（有接口调用）
- `groupMall/`：参与商场列表页（有接口调用）
- `receive/`：满赠参与领券页（选择消费小票并提交订单）（有接口调用）
- `receiveDetail/`：满赠订单详情页（含补领功能）（有接口调用）
- `receiveRecord/`：满赠领取记录列表页（有接口调用）
- `receiveResult/`：满赠参与结果页（有接口调用）
- `modules/incentive-item/`：满赠列表项组件（无后端接口调用）
- `modules/receiveRecord-item/`：领取记录列表项组件（无后端接口调用）
- `utils/Calc.js`：加法运算工具（无后端接口调用）
- `utils/CouponType.js`：卡券类型展示工具（无后端接口调用）
- `utils/IncentiveDesc.js`：满赠描述拼接工具（无后端接口调用）

## API 根路径约定
- `getApp().globalData.domain` → 主接口域名，所有满赠接口均拼接 `a/incentive/API/...` 路径，统一带 `?_type=3` 查询参数

---

## a/incentive/API/IncentiveInfo/GetList
- **调用文件**：`views/incentive/index/index.js`
- **调用方法**：`searchList`
- **所属模块**：满赠列表
- **触发时机**：进入满赠列表页 `onLoad` 时调用，下拉刷新 `onPullDownRefresh` 与上拉加载 `onReachBottom` 时复用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `IncentiveType`(number, 满赠类型，0 表示所有数据)
  - `PageIndex`(number, 页码)
  - `PageSize`(number, 每页条数)
- **关键字段**：`PictureOne`、`EnableBeginTime`、`EnableEndTime`、`Name`、`ID`
- **业务用途**：分页获取满赠活动列表，格式化封面图与起止时间，根据页码拼接已有列表实现下拉刷新与上拉加载更多，无更多数据时标记 `listFinished`。

---

## a/incentive/API/IncentiveInfo/GetIncentiveBaseInfoByID
- **调用文件**：`views/incentive/detail/detail.js`、`views/incentive/groupMall/groupMall.js`
- **调用方法**：`getBaseInfo`
- **所属模块**：满赠详情、参与商场
- **触发时机**：进入满赠详情页或参与商场页 `onLoad` 时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `IBRID`(string, 满赠活动ID，来自页面参数 options.ibrID)
- **关键字段**：`EnableBeginTime`、`EnableEndTime`、`Name`、`ID`、`JoinMallList`、`JoinShopList`、`ExtraChanceExplain`
- **业务用途**：获取满赠活动基础信息并渲染详情页，格式化起止时间，关联埋点 `_sa`；详情页在 `wx.nextTick` 中计算参与商场与商户的展开按钮显隐，参与商场页则将 `JoinMallList` 处理为「首项默认展开」结构后渲染。

---

## a/incentive/API/IncentiveInfo/GetMeetConditionByIBRID
- **调用文件**：`views/incentive/detail/detail.js`
- **调用方法**：`getMeetCondition`
- **所属模块**：满赠详情-满足条件消费信息
- **触发时机**：进入满赠详情页 `onLoad` 时，若已登录则先 await 调用本接口，再调用活动规则列表接口
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `IBRID`(string, 满赠活动ID)
- **关键字段**：`HasCurrentDayLimitAdvenceRule`、`IsActivityHeapConsume`、`IsEverydayHeapConsume`、`IsSingleConsume`、`IsConsumeQuota`、`IsConsumeMoney`、`IsConsumeScore`、`ConsumeMoney`、`ConsumeScore`、`ConsumeNumber`
- **业务用途**：查询当前用户在该满赠活动下已满足的消费信息，依据返回字段计算累计规则描述（`AHCDesc` 如「单日最高」「单笔最高」）与消费额度值/单位/延展描述，供活动规则列表接口作为入参传递。

---

## a/incentive/API/IncentiveInfo/GetIARListByIBRID
- **调用文件**：`views/incentive/detail/detail.js`
- **调用方法**：`searchList`
- **所属模块**：满赠详情-活动规则列表
- **触发时机**：详情页 `onLoad` 中调用，上拉加载 `onReachBottom` 时复用；未登录时直接调用，已登录时在 `getMeetCondition` 完成后调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `IBRID`(string, 满赠活动ID)
  - `ConsumeMoney`(number, 满足条件消费金额，来自 `getMeetCondition` 返回，无则 0)
  - `ConsumeScore`(number, 满足条件消费积分，同上)
  - `ConsumeNumber`(number, 满足条件消费笔数，同上)
  - `PageIndex`(number, 页码)
  - `PageSize`(number, 每页条数)
- **关键字段**：`Name`、`ID`、`JoinCountLimit`、`JoinLimitCount`、`IsSendCoupon`、`JoinCouponList`、`JoinCardTypeDesc`
- **业务用途**：分页获取满赠活动规则列表，根据规则数量生成「活动规则1/活动规则2」名称，并通过 `IncentiveDesc` 与 `CouponType` 工具格式化参与条件、参与次数限制、卡券类型简称与样式，列表仅一项时默认展开，无更多数据时标记 `listFinished`。

---

## a/incentive/API/order/ConfirmCheck
- **调用文件**：`views/incentive/detail/detail.js`
- **调用方法**：`handleJoin`（立即参与按钮事件）
- **所属模块**：满赠详情-立即参与校验
- **触发时机**：用户在满赠详情页点击「立即参与」按钮时调用（已登录且按钮未禁用）
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `IBRID`(string, 满赠活动ID)
  - `IARID`(string, 满赠规则ID，来自点击项的 dataset.item.ID)
- **关键字段**：`UserBonus`
- **业务用途**：提交参与前进行资格校验，成功时跳转至参与领券页（携带 ibrID、iarID、ruleName、userBonus 参数）；失败时按错误码 `m` 显示对应弹窗：6009 不满足会员等级、6006 积分不足、6018/6021 已抢光、6030 没有参与机会、6020 未开始，并将按钮文案置为对应终态、禁用按钮。

---

## a/incentive/API/order/GetIARInfoByID
- **调用文件**：`views/incentive/receive/receive.js`
- **调用方法**：`getRuleInfo`
- **所属模块**：满赠参与领券-规则信息
- **触发时机**：进入参与领券页 `onLoad` 时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `IBRID`(string, 满赠活动ID)
  - `IARID`(string, 满赠规则ID)
- **关键字段**：`JoinCountLimit`、`JoinLimitCount`、`ExtraChanceExplain`、`IsEverydayHeapConsume`、`IsSingleConsume`、`IsConsumeNumber`、`IsConsumeQuota`、`IsConsumeMoney`、`IsConsumeScore`、`ConsumeMoney`、`ConsumeScore`、`ConsumeNumber`、`ConsumeMoneyMax`、`ConsumeScoreMax`、`ConsumeNumberMax`、`ReceiveLimit`、`ReceiveLimitCount`、`StoreOverJoinCount`、`IsSubtractScore`、`SubtractScore`、`JoinCardTypeDesc`
- **业务用途**：获取满赠规则详情，通过 `IncentiveDesc` 拼接参与条件与次数限制描述，关联埋点 `_sa`，并为后续消费小票选择、最多可领取数量计算、积分扣减校验等提供规则字段。

---

## a/incentive/API/order/GetCBHByPage
- **调用文件**：`views/incentive/receive/receive.js`
- **调用方法**：`searchList`
- **所属模块**：满赠参与领券-消费记录列表
- **触发时机**：用户首次点击「选择消费记录」时在 `wx.nextTick` 中调用，消费记录区域上拉加载时复用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `IBRID`(string, 满赠活动ID)
  - `IARID`(string, 满赠规则ID)
  - `IncentiveType`(number, 0 表示所有数据)
  - `PageIndex`(number, 页码)
  - `PageSize`(number, 每页条数)
- **关键字段**：`ID`、`TradeTime`、`RealAmount`、`RealBonus`、`CBHState`、`DayString`
- **业务用途**：分页获取用户消费小票列表，格式化交易时间与 ID 字符串，依据 `CBHState` 标记小票可用性（非 1 即置灰），并根据规则类型（单笔/每日累计）对已选小票做日期互斥置灰，无更多数据时标记 `listFinished`。

---

## a/incentive/API/order/SubmitOrder
- **调用文件**：`views/incentive/receive/receive.js`
- **调用方法**：`submitMain`（确认参与按钮事件 `handleSubmit` 的最终调用）
- **所属模块**：满赠参与领券-提交订单
- **触发时机**：用户点击「确认参与」并通过基本数据验证（已选小票、数量大于 0、剩余名额充足、积分足够）后，二次确认弹窗 confirm 时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `IBRID`(string, 满赠活动ID)
  - `IARID`(string, 满赠规则ID)
  - `SendIARCount`(number, 领取数量，来自 `smtTotal.v`)
  - `SmallTicketIDList`(array, 选中的小票ID数组)
  - `DataSource`(number, 固定值 3)
- **关键字段**：`OrderID`、`IsSuccess`、`StoreOverJoinCount`
- **业务用途**：提交满赠订单并跳转至结果页（携带 `OrderID` 与 `IsSuccess`）；失败时按错误码 `m` 处理：6018 已抢光、6009 会员等级不满足、6020 未开始、6021 已结束、6030 没有参与机会、6019 剩余名额不足（弹窗确认后自动将领取数量调整为剩余名额并递归重新提交），其余错误读取 `res.e` 提示并禁用按钮。

---

## a/incentive/API/Order/GetOrderBaseInfo
- **调用文件**：`views/incentive/receiveDetail/receiveDetail.js`
- **调用方法**：`getBaseInfo`
- **所属模块**：满赠订单详情
- **触发时机**：进入订单详情页 `onLoad` 时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ID`(string, 订单ID，来自页面参数 options.id)
- **关键字段**：`IBRName`、`ID`、`CreateTime`、`OrderState`、`IsSameSubGroup`、`IsCurrentMall`、`SendScoreList`、`SendCouponList`、`SendLotteryList`
- **业务用途**：获取满赠订单基础信息并渲染详情页，格式化创建时间，关联埋点 `_sa`；当 `OrderState === 1`（参与成功）时，调用 `handleReceiveInfo` 将积分/卡券/抽奖三类发放记录按发送状态（成功/等待/失败）分组并初始化各列表展开态，同时调用 `getUseRecord` 加载消费记录。

---

## a/incentive/API/Order/GetSendOneFail
- **调用文件**：`views/incentive/receiveDetail/receiveDetail.js`
- **调用方法**：`handleResetReceive`（重新领取按钮事件）
- **所属模块**：满赠订单详情-单条补领
- **触发时机**：用户在订单详情页点击某条发放失败赠品的「重新领取」按钮时调用（按钮未在处理中时）
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OrderID`(string, 订单ID)
  - `SendID`(string, 发放ID，来自 dataset.sendid)
  - `SendType`(number, 发放类型，来自 dataset.type)
  - `BIID`(string, 业务ID，来自 dataset.biid，默认 0)
  - `PICMID`(string, 图形码ID，来自 dataset.picmid，默认 0)
- **关键字段**：`SendState`、`SendMsg`
- **业务用途**：对单条发放失败的赠品（积分/卡券/抽奖）发起补领，成功时弹窗提示并刷新基础信息；失败时（`SendState === 3`）弹窗提示失败原因并更新对应赠品项的 `SendMsg`，处理期间禁用按钮避免重复点击。

---

## a/incentive/API/Order/GetSendAllFail
- **调用文件**：`views/incentive/receiveDetail/receiveDetail.js`
- **调用方法**：`handleOneKeyReceive`（一键补领按钮事件）
- **所属模块**：满赠订单详情-一键补领
- **触发时机**：用户在订单详情页点击「一键补领」按钮时调用（按钮未在处理中时）
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OrderID`(string, 订单ID)
- **关键字段**：`IsAllSuccess`、`IsAllFail`、`Msg`
- **业务用途**：对订单内所有发放失败的赠品批量补领，依据返回结果分支提示：全部成功、全部失败、部分成功（读取 `Msg` 显示明细），处理后重新加载基础信息以刷新赠品列表状态。

---

## a/incentive/API/Order/GetOrderSMTList
- **调用文件**：`views/incentive/receiveDetail/receiveDetail.js`
- **调用方法**：`getUseRecord`
- **所属模块**：满赠订单详情-消费记录
- **触发时机**：订单详情页 `getBaseInfo` 成功且 `OrderState === 1` 时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ID`(string, 订单ID)
- **关键字段**：`OrderSMTList`、`TradeTime`
- **业务用途**：获取订单关联的消费小票列表，格式化每条小票的交易时间，并在 `wx.nextTick` 中计算消费记录区域高度以决定是否显示展开按钮，超过 100px 时显示展开按钮。

---

## a/incentive/API/order/GetOrderList
- **调用文件**：`views/incentive/receiveRecord/receiveRecord.js`
- **调用方法**：`searchList`
- **所属模块**：满赠领取记录列表
- **触发时机**：进入领取记录页 `onLoad` 时调用，上拉加载 `onReachBottom` 时复用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PageIndex`(number, 页码)
  - `PageSize`(number, 每页条数)
- **关键字段**：`CreateTime`
- **业务用途**：分页获取用户满赠领取记录列表，格式化每条记录的创建时间，根据页码拼接列表实现上拉加载更多，无更多数据时标记 `listFinished`。

---

## a/incentive/API/order/GetOrderStateByID
- **调用文件**：`views/incentive/receiveResult/receiveResult.js`
- **调用方法**：`getOrderState`
- **所属模块**：满赠参与结果
- **触发时机**：进入结果页 `onLoad` 时，若 `isSuccess != 1`（即提交订单时未完全成功）则调用本接口轮询订单状态
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `OrderID`(string, 订单ID，来自页面参数 options.id)
- **关键字段**：`OrderState`
- **业务用途**：获取订单当前状态以支持用户在「提交订单中」状态手动刷新页面时状态会变，将 `OrderState` 映射为页面态：1 → 成功(orderStatus=1)、2/3 → 处理中(orderStatus=0)、4 → 失败(orderStatus=2)。

---

## 辅助文件说明
- **`views/incentive/utils/Calc.js`**：加法运算工具，用于消费小票金额/积分的精确累加，避免浮点误差。无后端接口调用。
- **`views/incentive/utils/CouponType.js`**：卡券类型展示工具，提供 `getDesc(type)` 获取卡券类型简称（代金券/折扣券/兑换券等）与 `getClass(type)` 获取对应样式类名。无后端接口调用。
- **`views/incentive/utils/IncentiveDesc.js`**：满赠描述拼接工具，提供 `JoinConditionDesc(rule)` 拼接参与条件描述、`JoinCountLimitDesc(limit, count)` 拼接参与次数限制描述。无后端接口调用。
- **`views/incentive/modules/incentive-item/`**：满赠列表项展示组件。无后端接口调用。
- **`views/incentive/modules/receiveRecord-item/`**：领取记录列表项展示组件。无后端接口调用。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | IncentiveInfo/GetList | 满赠列表 | index/index.js |
| 2 | IncentiveInfo/GetIncentiveBaseInfoByID | 满赠详情/参与商场 | detail/detail.js、groupMall/groupMall.js |
| 3 | IncentiveInfo/GetMeetConditionByIBRID | 满赠详情-满足条件 | detail/detail.js |
| 4 | IncentiveInfo/GetIARListByIBRID | 满赠详情-活动规则 | detail/detail.js |
| 5 | order/ConfirmCheck | 满赠详情-立即参与校验 | detail/detail.js |
| 6 | order/GetIARInfoByID | 满赠参与领券-规则信息 | receive/receive.js |
| 7 | order/GetCBHByPage | 满赠参与领券-消费记录 | receive/receive.js |
| 8 | order/SubmitOrder | 满赠参与领券-提交订单 | receive/receive.js |
| 9 | Order/GetOrderBaseInfo | 满赠订单详情 | receiveDetail/receiveDetail.js |
| 10 | Order/GetSendOneFail | 满赠订单详情-单条补领 | receiveDetail/receiveDetail.js |
| 11 | Order/GetSendAllFail | 满赠订单详情-一键补领 | receiveDetail/receiveDetail.js |
| 12 | Order/GetOrderSMTList | 满赠订单详情-消费记录 | receiveDetail/receiveDetail.js |
| 13 | order/GetOrderList | 满赠领取记录列表 | receiveRecord/receiveRecord.js |
| 14 | order/GetOrderStateByID | 满赠参与结果 | receiveResult/receiveResult.js |

---

## 关键业务流程串联
### 流程1：满赠参与完整链路
1. 用户进入满赠列表页 `index/` → 调用 `IncentiveInfo/GetList` 加载活动列表
2. 用户点击某个满赠活动进入详情页 `detail/` → 并行/串行调用 `IncentiveInfo/GetIncentiveBaseInfoByID`、`IncentiveInfo/GetMeetConditionByIBRID`、`IncentiveInfo/GetIARListByIBRID`
3. 用户点击「立即参与」→ 调用 `order/ConfirmCheck` 校验资格
4. 校验成功后跳转参与领券页 `receive/` → 调用 `order/GetIARInfoByID` 加载规则详情，调用 `order/GetCBHByPage` 加载消费小票
5. 用户选择小票并点击「确认参与」→ 调用 `order/SubmitOrder` 提交订单
6. 提交成功后跳转结果页 `receiveResult/` → 若未完全成功则调用 `order/GetOrderStateByID` 轮询订单状态

### 流程2：满赠订单补领链路
1. 用户进入订单详情页 `receiveDetail/` → 调用 `Order/GetOrderBaseInfo` 加载订单基础信息
2. 若订单参与成功（`OrderState === 1`）→ 调用 `Order/GetOrderSMTList` 加载消费记录，同时本地处理赠品分组
3. 用户对发放失败的赠品点击「重新领取」→ 调用 `Order/GetSendOneFail` 单条补领
4. 或用户点击「一键补领」→ 调用 `Order/GetSendAllFail` 批量补领
5. 补领完成后重新调用 `Order/GetOrderBaseInfo` 刷新赠品列表
