# withdraw(提现) 接口调用清单

> 本文档整理 `views/withdraw/` 模块下所有页面调用的后端接口，用于接口维护与知识检索。所有接口均通过 `common.invokeAPI` 调用，请求域名通过 `api.ApiRoutUrl_MallcooTranfer`（指向 `a/transfer/` 子路径）与 `getApp().globalData.domain` 拼接。模块涵盖提现订单选择、提现确认、提现详情、提现记录、提现结果（含商家转账领取与状态轮询）等业务。

## 模块概览
- `index/`：提现订单选择页（顶部金额概览、按场景/状态筛选、订单分页、批量选择、创建临时提现单）（有接口调用）
- `confirm/`：提现确认页（金额展示、渠道选择、 YunAccount 银行卡+身份证输入、协议确认、5 秒倒计时、提交提现）（有接口调用）
- `detail/`：提现详情页（订单信息、关联订单列表、24 小时倒计时、商家转账领取、复制提现号）（有接口调用）
- `list/`：提现记录页（分页加载历史提现单，下拉刷新与上拉加载）（有接口调用）
- `result/`：提现结果页（订单状态展示、2 秒轮询提现中状态、24 小时倒计时、商家转账领取）（有接口调用）

## API 根路径约定
- `api.ApiRoutUrl_MallcooTranfer` → `getApp().globalData.domain + 'a/transfer/'`，提现模块主接口前缀，所有 `transferOrder/GetCurrentAccount`、`transferOrder/GetTransferOrders`、`Withdrawal/CreateTempWithdrawal`、`Withdrawal/GetTempWithdrawal`、`Withdrawal/ConfirmWithDrawal`、`Withdrawal/GetWithdrawalDetail`、`Withdrawal/ConfirmReceipt`、`Withdrawal/GetWithDrawalRecord` 接口均走此前缀（页面拼接为 `api.ApiRoutUrl_MallcooTranfer + 'api/Withdrawal/XXX'` 或 `api/transferOrder/XXX`）
- `getApp().globalData.domain + 'a/transfer/api/UserSign/GetContract'` → 协议查询接口前缀（直连 path，用于获取云账户等渠道的协议信息）
- `getApp().globalData.domain + 'a/withdraw/<mid>/*'` → H5 页面路由前缀，用于跳转提现确认页（`withdraw/confirm`）、提现结果页（`withdraw/result`）、提现详情页（`withdraw/detail`）、提现记录页（`withdraw/list`）
- `master.build` → 页面构造器封装，注入 `domain`、`mallId`、`pageUrl` 等通用能力

---

## api/transferOrder/GetCurrentAccount
- **调用文件**：`views/withdraw/index/index.js`
- **调用方法**：`getBaseSetting`
- **所属模块**：提现订单选择-金额概览与筛选项
- **触发时机**：进入提现订单选择页 `onShow` 时调用（与订单列表加载并行）
- **请求参数**：
  - `Mallid`(string, 商场ID)
- **关键字段**：`CanWithdrawAmount`、`AlreadyWithDrawAmount`、`FrozenAmount`、`OrderBusiness`、`OrderBusiness[].BusinessKey`、`BusinessDescription`、`OrderStatus`、`OrderStatus[].StatusKey`、`StatusDescription`
- **业务用途**：获取提现页顶部金额概览（可提现/已提现/冻结金额通过 `common.priceToYuan` 转元展示）与场景、状态筛选项列表。依据当前 `businessKey` 与 `statusKey` 匹配出 `businessDescription` 与 `statusDescription` 写入 data，驱动顶部筛选按钮文案；筛选项列表写入 `orderBusiness`/`orderStatus`，驱动筛选弹窗渲染。失败时无显式处理。

---

## api/transferOrder/GetTransferOrders
- **调用文件**：`views/withdraw/index/index.js`、`views/withdraw/detail/detail.js`
- **调用方法**：`getPagingList`、`getList`（index）、`getOrderList`（detail）
- **所属模块**：提现订单选择-分页/全部列表、提现详情-关联订单列表
- **触发时机**：index 页 `onShow` 时依据 `statusKey` 调用 `getList`（状态 2 待提现，一次加载 500 条）或 `getPagingList`（其他状态分页加载）；上拉加载 `onReachBottom` 时复用 `getPagingList`；用户切换筛选弹窗 `handleClickFilterItem` 后重置列表并复用调用。detail 页 `onLoad` 时调用 `getOrderList` 加载关联订单分页，下拉刷新 `handleRefresh` 与上拉加载 `handleLoadMore` 时复用调用。
- **请求参数**：
  - `Mallid`(string, 商场ID，index 与 detail 字段名大小写不同)
  - `TransferOrderState`(number, 提现状态，index 来自 `statusKey`，detail 不传)
  - `SystemTransferBusiness`(number, 业务场景，index 来自 `businessKey`，detail 不传)
  - `PageIndex`(number, 页码，从 1 开始)
  - `PageSize`(number, 每页条数，index 分页 10、一次加载 500，detail 固定 10)
  - `TempWithOrderId`(string, 临时提现单 ID，仅 detail 页携带，来自页面参数)
- **关键字段**：`Data`、`Data[].ID`、`Amount`、`CreateTime`、`Selected`、`TotalCount`
- **业务用途**：分页或一次性获取提现订单列表。index 页每条订单 `Amount` 通过 `common.priceToYuan` 转元、`CreateTime` 格式化为 `yyyy-MM-dd HH:mm`、追加 `Selected: false` 字段；分页加载时单页不足 `PageSize` 标记 `isOver` 停止上拉，首次无数据标记 `noData`；用户勾选/全选订单后通过 `getResult` 计算选中金额与 `transferOrderIds` 列表，驱动底部「下一步」按钮禁用态。detail 页关联订单金额转元、时间格式化为 `yyyy-MM-dd HH:mm:ss`，按 `PageIndex` 拼接已有列表，通过 `pullDownComponent.loadingStatus` 控制下拉组件状态（1 加载中/2 加载完成/0 无数据/-1 加载失败）。失败时 detail 页调用 `pullDownComponent.loadingStatus(-1)`。

---

## api/Withdrawal/CreateTempWithdrawal
- **调用文件**：`views/withdraw/index/index.js`
- **调用方法**：`gotoConfirmPage`
- **所属模块**：提现订单选择-创建临时提现单
- **触发时机**：用户在提现订单选择页勾选订单后点击底部「下一步」按钮，按钮禁用态解除后调用（`isDisabled` 为 false 时）
- **请求参数**：
  - `Mallid`(string, 商场ID)
  - `TransferOrderIds`(array, 提现订单 ID 列表，来自 `transferOrderIds`，由用户勾选项汇总)
- **关键字段**：`TempWithDrawalId`、（无错误字段时直接跳转）
- **业务用途**：依据用户勾选的提现订单创建临时提现单。成功（`res.m == 1`）且返回 `TempWithDrawalId` 非空时，拼接提现确认页跳转链接 `a/withdraw/<mid>/withdraw/confirm?id=<TempWithDrawalId>&mallID=<mid>&name=<name>&idNbr=<idNbr>`（`name`/`idNbr` 来自页面参数，用于回填实名信息），调用 `common.goRoutePage` 跳转。失败时无显式处理（errorCallback 为空）。

---

## a/transfer/api/UserSign/GetContract
- **调用文件**：`views/withdraw/confirm/confirm.js`
- **调用方法**：`getContract`
- **所属模块**：提现确认-协议查询
- **触发时机**：进入提现确认页 `onLoad` 时调用（与 `getWithdrawData`、`chenckDisable` 并行）
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `DataSource`(number, 数据来源，固定值 4)
  - `TransferChannel`(number, 提现渠道，固定值 4，表示 YunAccount 云账户)
- **关键字段**：`ContractList`、`ContractList[].ContractType`、`RedirectUrl`、（`ContractType == 1` 跳转 `RedirectUrl`，`ContractType == 2` 弹窗展示）
- **业务用途**：获取 YunAccount 渠道的协议信息。`res.m == 1` 且返回数据非空时取 `ContractList[0]` 写入 `contractData`，驱动协议复选框与「阅读并同意条款」按钮渲染；用户点击协议 `handleClickContract` 时依据 `ContractType` 分支：`1` 调用 `common.goRoutePage(contractData.RedirectUrl, '', true)` 跳转 H5 协议页（外部链接），`2` 设置 `showConfirm: true` 弹窗展示协议内容。失败时无显式处理。

---

## api/Withdrawal/GetTempWithdrawal
- **调用文件**：`views/withdraw/confirm/confirm.js`
- **调用方法**：`getWithdrawData`
- **所属模块**：提现确认-临时提现单详情
- **触发时机**：进入提现确认页 `onLoad` 时调用（与 `getContract`、`chenckDisable` 并行），页面参数 `tempWithdrawalId` 存入 data 后调用
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `TempWithdrawalId`(string, 临时提现单 ID，来自页面参数 `options.id`)
  - `DataSource`(number, 数据来源，固定值 4)
- **关键字段**：`TotalAmount`、`TransferChannels`、`TransferChannels[].TransferChannel`、（`TransferChannel === 4` 表示 YunAccount）
- **业务用途**：获取临时提现单详情用于确认页渲染。`TotalAmount` 通过 `common.priceToYuan` 转元展示；`TransferChannels` 渠道列表非空时默认取首项 `TransferChannels[0]` 写入 `channelData`，并依据 `TransferChannel === 4` 标记 `isYunAccount` 控制是否展示银行卡号 + 身份证号输入框（YunAccount 渠道需要实名信息，其他渠道仅需真实姓名）。失败时无显式处理。

---

## api/Withdrawal/ConfirmWithDrawal
- **调用文件**：`views/withdraw/confirm/confirm.js`
- **调用方法**：`handleConfirm`
- **所属模块**：提现确认-提交提现
- **触发时机**：用户在提现确认页 5 秒倒计时结束后（`isDisabled2` 为 false）点击底部「确定提现」按钮，禁用态解除后调用
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `TempWithdrawalId`(string, 临时提现单 ID)
  - `DataSource`(number, 数据来源，固定值 4)
  - `RealName`(string, 真实姓名)
  - `TransferChannel`(number, 提现渠道，来自 `channelData.TransferChannel`)
  - `ChannelUserId`(string, 渠道用户 ID，YunAccount 渠道为银行卡号，其他渠道为 `_mnp_openid`)
  - `Extends.IDCardNumber`(string, 身份证号，仅 YunAccount 渠道携带)
- **关键字段**：`WithdrawOrderId`、`TempWithdrawalId`
- **业务用途**：提交提现申请。调用前显示 `wx.showLoading` 蒙层「正在申请提现中...」；YunAccount 渠道时本地缓存银行卡号 `common.setCookie('_bankCardNo', bankCardNo)`。成功（`res.m == 1`）时跳转提现结果页 `a/withdraw/<mid>/withdraw/result?withdrawalOrderId=<WithdrawOrderId>&tempWithOrderId=<TempWithdrawalId>`（`redirectTo` 替换当前页）；失败时 `wx.hideLoading` 关闭蒙层并 toast 提示 `err.e`。提交期间禁用按钮（`isDisabled2`、`confirmBtnDisabled`）防重复点击。

---

## api/Withdrawal/GetWithdrawalDetail
- **调用文件**：`views/withdraw/detail/detail.js`、`views/withdraw/result/result.js`
- **调用方法**：`getOrderInfo`（detail 与 result 同名）、`startPolling`（result 内部轮询调用）
- **所属模块**：提现详情-订单详情、提现结果-订单详情与轮询
- **触发时机**：detail 页 `onLoad` 时调用 `getOrderInfo` 加载详情；result 页 `onLoad` 时（携带 `withdrawalOrderId`）调用 `getOrderInfo`；result 页检测到 `WithdrawState === 1`（提现中）时启动 `startPolling`，每 2 秒递归调用本接口；用户点击商家转账领取成功后调用 `getOrderInfo` 刷新状态。
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `WithdrawalOrderId`(string, 提现订单 ID，来自页面参数 `options.withdrawalOrderId`)
- **关键字段**：`Amount`、`Charge`、`ActualAmount`、`CompleteTime`、`FailReason`、`TransferChannelDescription`、`ID`、`WithdrawState`、`IsUseUserConfirmMode`、`CreateTime`、`MchId`、`PackageInfo`
- **业务用途**：获取提现订单详情。detail 页金额通过 `common.priceToYuan` 转元展示（`AmountDes`/`ChargeDes`/`ActualAmountDes`），`CompleteTime` 格式化为 `yyyy-MM-dd HH:mm:ss`，`FailReason`/`TransferChannelDescription`/`ID` 通过 `common.strWrap` 按指定宽度换行；`IsUseUserConfirmMode` 为真且 `WithdrawState === 2`（待领取）时，依据 `CreateTime` 计算 24 小时后的 `endTime`，启动 `startCountdown` 渲染剩余时间倒计时与「去收款」按钮；其他状态隐藏按钮。result 页同样转元展示（仅 `AmountDes`），并依据 `WithdrawState` 分支：`2`（待领取）启动 24 小时倒计时；`1`（提现中）启动 `startPolling` 每 2 秒轮询一次，状态变化时停止轮询，若变为 `2` 则切换到倒计时模式；其他状态隐藏按钮与停止加载态。失败时无显式处理（errorCallback 为空）。

---

## api/Withdrawal/ConfirmReceipt
- **调用文件**：`views/withdraw/detail/detail.js`、`views/withdraw/result/result.js`
- **调用方法**：`confirmReceipt`（detail 与 result 同名）
- **所属模块**：提现详情/结果-商家转账领取确认
- **触发时机**：用户点击「去收款」按钮 `handleMerchantTransfer`，`wx.requestMerchantTransfer` 调起微信商家转账页面成功后调用（detail 页与 result 页行为一致）
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `WithdrawalOrderId`(string, 提现订单 ID)
- **关键字段**：无（仅依赖 `completeCallback` 通知调用完成）
- **业务用途**：通知后端用户已确认领取商家转账。封装为 Promise 返回，调用方在 `wx.requestMerchantTransfer` 的 `success` 回调中 `await this.confirmReceipt()` 后再调用 `getOrderInfo` 刷新订单状态；仅依赖 `completeCallback` 解析 Promise，不区分成功/失败响应。调用前通过 `wx.canIUse('requestMerchantTransfer')` 检测微信版本兼容性，过低时弹窗提示更新；`isConfirm` 标记防重复点击。

---

## api/Withdrawal/GetWithDrawalRecord
- **调用文件**：`views/withdraw/list/list.js`
- **调用方法**：`getOrderList`
- **所属模块**：提现记录-分页列表
- **触发时机**：进入提现记录页 `onLoad` 时调用（`first=true` 首次加载），下拉刷新 `handleRefresh` 与上拉加载 `handleLoadMore` 时复用调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PageIndex`(number, 页码，从 1 开始，每次加载成功后自增)
  - `PageSize`(number, 每页条数，固定 10)
- **关键字段**：`Data`、`Data[].ID`、`ActualAmount`、`TotalAmount`、`CreateTime`、`TempWithOrderId`
- **业务用途**：分页获取用户历史提现记录。每条记录 `ActualAmount` 与 `TotalAmount` 通过 `common.priceToYuan` 转元展示（`ActualAmountDes`/`TotalAmountDes`），`CreateTime` 格式化为 `yyyy-MM-dd HH:mm:ss`，拼接 `DataHref` 跳转链接 `a/withdraw/<mid>/withdraw/detail?mallID=<mid>&withdrawalOrderId=<ID>&tempWithOrderId=<TempWithOrderId>` 驱动列表项点击跳转提现详情页；按 `PageIndex` 拼接已有列表，单页返回 `PageSize` 条时 `PageIndex++` 允许上拉加载更多，否则停止上拉；首次加载无数据时标记 `noData` 展示空态；通过 `pullDownComponent.loadingStatus` 控制下拉组件状态（1 加载中/2 加载完成/0 无数据/-1 加载失败）。

---

## 辅助文件说明
- 本模块无独立的 `components/` 或 `utils/` 子目录，所有工具函数（`priceToYuan`、`dateFormat`、`strWrap`、`signFigures`、`isNullOrEmpty`、`goRoutePage`、`getCookie`、`setCookie`、`showToast`）与组件（`pulldown` 下拉刷新组件）均来自项目级 `utils/common.js`、`utils/util/util.js` 与全局组件。
- 提现模块涉及微信商家转账能力 `wx.requestMerchantTransfer`（detail 页与 result 页复用），调用前需 `wx.canIUse('requestMerchantTransfer')` 检测兼容性，参数 `mchId`、`appId`、`package` 来自后端 `GetWithdrawalDetail` 返回的 `MchId` 与 `PackageInfo` 字段。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | api/transferOrder/GetCurrentAccount | 提现订单选择-金额概览与筛选项 | index/index.js |
| 2 | api/transferOrder/GetTransferOrders | 提现订单选择-分页/全部列表、提现详情-关联订单列表 | index/index.js、detail/detail.js |
| 3 | api/Withdrawal/CreateTempWithdrawal | 提现订单选择-创建临时提现单 | index/index.js |
| 4 | a/transfer/api/UserSign/GetContract | 提现确认-协议查询 | confirm/confirm.js |
| 5 | api/Withdrawal/GetTempWithdrawal | 提现确认-临时提现单详情 | confirm/confirm.js |
| 6 | api/Withdrawal/ConfirmWithDrawal | 提现确认-提交提现 | confirm/confirm.js |
| 7 | api/Withdrawal/GetWithdrawalDetail | 提现详情/结果-订单详情与轮询 | detail/detail.js、result/result.js |
| 8 | api/Withdrawal/ConfirmReceipt | 提现详情/结果-商家转账领取确认 | detail/detail.js、result/result.js |
| 9 | api/Withdrawal/GetWithDrawalRecord | 提现记录-分页列表 | list/list.js |

---

## 关键业务流程串联
### 流程1：提现订单选择到确认提交完整链路
1. 用户进入提现订单选择页 `index/` → `onShow` 并行调用 `transferOrder/GetCurrentAccount`（加载金额概览与筛选项）与 `transferOrder/GetTransferOrders`（依据 `statusKey` 调用 `getList` 一次加载 500 条或 `getPagingList` 分页加载）
2. 用户点击顶部「按场景筛选」或「按提现状态筛选」→ `handleShowDialog` 展示筛选弹窗 → 用户选择项 `handleClickFilterItem` 后重置选中数据并复用调用 `transferOrder/GetTransferOrders`
3. 用户勾选订单 `handleToggleItem` 或全选 `handleToggleSelectAllItem` → `getResult` 累加选中金额（`common.signFigures` 处理精度）与汇总 `transferOrderIds` → 解除底部「下一步」按钮禁用态
4. 用户点击「下一步」→ `gotoConfirmPage` 调用 `Withdrawal/CreateTempWithdrawal` 创建临时提现单 → 跳转提现确认页 `confirm/` 携带 `tempWithdrawalId` 与实名信息
5. 提现确认页 `onLoad` 并行调用 `Withdrawal/GetTempWithdrawal`（加载金额与渠道列表）、`UserSign/GetContract`（YunAccount 渠道时加载协议）、`handleCountDown` 启动 5 秒倒计时
6. YunAccount 渠道时用户输入真实姓名、银行卡号、身份证号 → `chenckDisable` 校验非空 → 用户勾选协议 `toggleActive` → 倒计时结束后按钮文案变为「确定提现」
7. 用户点击「确定提现」→ `handleConfirm` 调用 `Withdrawal/ConfirmWithDrawal` 提交提现 → 成功跳转提现结果页 `result/` 携带 `withdrawalOrderId` 与 `tempWithOrderId`（`redirectTo` 替换当前页）

### 流程2：提现结果与状态轮询链路
1. 用户从提现确认页跳转提现结果页 `result/` → `onLoad` 调用 `Withdrawal/GetWithdrawalDetail` 加载订单详情
2. 接口返回 `WithdrawState === 1`（提现中）→ 启动 `startPolling` 每 2 秒轮询 `Withdrawal/GetWithdrawalDetail`
3. 轮询检测到 `WithdrawState` 状态变化（非 1）→ 停止轮询 → 若变为 `2`（待领取）且 `IsUseUserConfirmMode` 为真，依据 `CreateTime` 计算 24 小时后的 `endTime` 启动 `startCountdown` 倒计时并展示「去收款」按钮
4. 用户点击「去收款」→ `handleMerchantTransfer` 检测微信版本兼容性 → 调用 `wx.requestMerchantTransfer` 调起微信商家转账页面
5. 微信商家转账成功 → `await confirmReceipt()` 调用 `Withdrawal/ConfirmReceipt` 通知后端 → 再次调用 `Withdrawal/GetWithdrawalDetail` 刷新订单状态
6. 倒计时结束（超过 24 小时）→ 隐藏「去收款」按钮，停止倒计时定时器

### 流程3：提现详情与历史记录查看链路
1. 用户从其他入口跳转提现详情页 `detail/` → `onLoad` 并行调用 `transferOrder/GetTransferOrders`（携带 `TempWithOrderId` 加载关联订单分页）与 `Withdrawal/GetWithdrawalDetail`（加载订单详情）
2. 详情接口返回 `IsUseUserConfirmMode` 且 `WithdrawState === 2` → 启动 24 小时倒计时与「去收款」按钮，流程同结果页
3. 用户点击复制提现号 `handleClipboardData` → `wx.setClipboardData` 复制 `ID` 字段
4. 用户从其他入口跳转提现记录页 `list/` → `onLoad` 调用 `Withdrawal/GetWithDrawalRecord` 分页加载历史记录
5. 用户下拉刷新 `handleRefresh` 或上拉加载 `handleLoadMore` → 复用调用 `Withdrawal/GetWithDrawalRecord` 加载下一页
6. 用户点击列表项 → 跳转提现详情页 `detail/` 携带 `withdrawalOrderId` 与 `tempWithOrderId` → 进入流程 3 步骤 1
