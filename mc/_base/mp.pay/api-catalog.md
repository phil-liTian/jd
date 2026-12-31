# API 接口目录

统计 `public/assets/scripts/` 下所有接口调用，按响应数据结构分类。

**响应格式说明：**
- `res.Code` 型：顶层直接返回 `{ Code, Data, Message }` 或 `{ Code, ... }`
- `res.d.Code` 型：嵌套在 `d` 字段下 `{ d: { Code, Data, Message } }`
- `res.m` 型：使用 `res.m`（magic/status码）+ `res.d.*` 子字段（项目内最常见模式）
- 其他：自定义结构

---

## 一、res.Code 型接口

顶层直接包含 `Code`、`Data`、`Message` 字段。

| 所在文件 | 接口地址 | 请求方式 | Content-Type | 响应字段 |
|---|---|---|---|---|
| accountconfig/shopaccountlist.js | `/PayAccount/GetShopChannelBaseConfig` | POST | application/json;charset=UTF-8 | res.Code==1, res.Data |
| accountconfig/shopaccountlist.js | `/PayAccount/DoEditShopChannelBaseConfig` | POST | application/json;charset=UTF-8 | res.Code==1 |
| accountconfig/shopaccountlist.js | `/PayAccount/GetHeLiMchNums` | POST | 默认 | res.Code==1, res.Data |
| accountconfig/shopaccountlist.js | `/PayAccount/GetShopOverseaBusinessInfo` | POST | application/json;charset=UTF-8 | res.Code==1, res.Data |
| accountconfig/shopaccountlist.js | `/PayAccount/DoSaveShopOverseaBusinessInfo` | POST | application/json;charset=UTF-8 | res.Code==1 |
| accountconfig/shopaccountlist.js | `/PayAccount/GetPaymentAccounts` | POST | application/json;charset=UTF-8 | res.Code==1, res.Data |
| accountconfig/shopapplymentorderlist.js | `/PayAccount/GetApplyMentOrderResult` | POST | 默认 | res.Code==1, res.Data |
| accountconfig/shopcircleaccountedit.js | `/PayAccount/GetWxMediaId` | POST | 默认 | res.Code==1, res.MediaId |
| accountconfig/shopwxcircleapplyorderlist.js | `/PayAccount/GeAccountVerifyDetail` | POST | 默认 | res.Code==1, res.Data |
| paychannel/list.js | `/api/PayChannelApi/GetChannelInfoList` | POST | 默认 | res.Code==1, res.Data.* |
| paychannel/urlroute.js | `/api/PayChannelApi/SaveUrlRoute` | POST | 默认 | res.Code==1, res.Message |
| platformaccountconfig/accountadd.js | `/PlatformAccount/DoAccountEdit` | POST | 默认 | res.Code==1, res.Message |
| platformaccountconfig/accountlist.js | `/PlatformAccount/Remove` | POST | 默认 | res.Code!=1, res.err |
| paymentorders/list.js | `/api/PaymentOrderApi/GetOrderStatisticsAmount` | POST | application/json;charset=UTF-8 | res.Code==1, res.Data.Amount |
| refundorder/list.js | `/api/PaymentOrderApi/GetRefundOrderStatisticsAmount` | POST | application/json;charset=UTF-8 | res.Code==1, res.Data.Amount |
| refundorder/list.js | `/RefundOrder/RertySubsidyReturn` | POST | application/json;charset=UTF-8 | res.Code==1 |

---

## 二、res.d.Code / res.d.Data / res.d.Message 型接口

响应结构为 `{ d: { Code, Data, Message } }`。

| 所在文件 | 接口地址 | 请求方式 | Content-Type | 响应字段 |
|---|---|---|---|---|
| accountconfig/paysortlist.js | `/PaySort/UpdateSort` | POST | application/json | res.d.Code, res.d.Data, res.d.Message |
| accountconfig/rulelist.js | `/RouteRule/Remove/{id}` | POST | 默认 | res.d.Code, res.d.Data, res.d.Message |
| accountconfig/serviceaccountadd.js | `/ServiceAccount/Add/` | POST | 默认 | res.d.Code, res.d.Data, res.d.Message |
| accountconfig/servicelist.js | `/ServiceAccount/Remove` | POST | 默认 | res.d.Code, res.d.Data, res.d.Message |
| accountconfig/shopaccountlist.js | `/PayAccount/GetPayAccountChannelInfos` | POST | 默认 | res.d.Code, res.d.Data, res.d.Message |
| goodstag/add.js | `/GoodsTag/DoEdit` | POST | application/json | res.d.Code, res.d.Data, res.d.Message |
| importpaydata/list.js | `/ImportPayData/CreateTask` | POST | application/json;charset=UTF-8 | res.d.Code, res.d.Data, res.d.Message |
| paychannel/params.js | `/api/PayChannelApi/SaveChannelParams` | POST | 默认 | res.d.Code, res.d.Data, res.d.Message |
| paychannel/params.js | `/api/PayChannelApi/GetChannelParams` | POST | 默认 | res.d.Code, res.d.Data, res.d.Message |
| platformaccountconfig/accountlist.js | `/PlatformAccount/DoBindAppIdConfigEdit` | POST | 默认 | res.d.Code, res.d.Data, res.d.Message |
| sharing/orderlist.js | `/ShareOrder/ManualRetryShare` | POST | application/json;charset=UTF-8 | res.d.Code, res.d.Data, res.d.Message |
| sharing/orderlist.js | `/ShareOrder/GetOrderList` | POST | application/json;charset=UTF-8 | res.d.Code, res.d.Data, res.d.Message |
| shopaccountconfig/accountlist.js | `/PayAccount/CheckSetPlatFormAccount` | POST | 默认 | res.d.Code, res.d.Data, res.d.Message |
| subsidy/list.js | `/SubsidyOrder/RetrySubsidy` | POST | application/json;charset=UTF-8 | res.d.Code, res.d.Data, res.d.Message |
| subsidy/list.js | `/SubsidyOrder/GetCashPoolMoney` | GET | 默认 | res.d.Code, res.d.Data, res.d.Message |
| subsidy/list.js | `/SubsidyOrder/GetOrderList` | POST | application/json;charset=UTF-8 | res.d.Code, res.d.Data, res.d.Message |
| subsidy/list.js | `/SubsidyOrder/GetSubsidyStatisticsAmountMoney` | POST | application/json;charset=UTF-8 | res.d.Code, res.d.Data, res.d.Message |
| fundoversea/list.js | `/api/FundOverseaApi/GetList` | POST | application/json;charset=UTF-8 | res.d.Code, res.d.Data (注：字段名与 res.m 混用) |

---

## 三、res.m 型接口（项目主流模式）

响应结构为 `{ m: <状态码>, d: { ... }, e: <错误> }`，`m===1` 或 `m==1` 表示成功。

| 所在文件 | 接口地址 | 请求方式 | Content-Type | 主要响应字段 |
|---|---|---|---|---|
| accountconfig/accountadd.js | `/ServiceAccount/ServiceAccountSelect` | POST | 默认 | res.d.List, res.d.SelectId |
| accountconfig/accountadd.js | `/PayAccount/AuthorizeState` | GET | 默认 | res.m==1, res.d.Message |
| accountconfig/accountadd.js | `/PayAccount/AliMinAuthorizeState` | GET | 默认 | res.m==1, res.IsAuthorized |
| accountconfig/accountadd.js | `/PayAccount/ValidateAccountId` | GET | 默认 | res.m==1, res.d.Exist, res.d.AccountId |
| accountconfig/accountadd.js | `/PayAccount/GetAliMinAppIds` | POST | 默认 | res.m===1, res.d.AppIds |
| accountconfig/accountadd.js | `/api/PayChannelApi/GetChannelCertList` | POST | 默认 | res.m==1, res.d.Data.ChannelCertlist |
| accountconfig/accountadd.js | `/PayAccount/Add` | POST | application/json | res.m==1, res.Message |
| accountconfig/accountadd.js | `/PayAccount/SpecialChannels` | POST | 默认 | res.m===1, res.d (数组) |
| accountconfig/accountadd.js | `/PayAccount/GetRouteParamerList` | POST | 默认 | res.m===1, res.d.Paramers, res.d.RuleId |
| accountconfig/accountconfiglist.js | `/MallAppConfig/ListView` | POST | application/json | res.m===1, res.d.List, res.d.PageSize, res.d.TotalCount |
| accountconfig/accountconfiglist.js | `/MallAppConfig/Remove` | POST | application/json | res.m==1, res.e |
| accountconfig/accountlist.js | `/PayAccount/ListView` | POST | application/json;charset=UTF-8 | res.d.List, res.d.PageSize, res.d.Total |
| accountconfig/accountlist.js | `/PayAccount/Remove` | POST | 默认 | res.m!=0, res.d |
| accountconfig/mallappconfigadd.js | `/MallAppConfig/Add` | POST | application/json | res.m==1, res.e |
| accountconfig/mallappconfigadd.js | `/MallAppConfig/AccountSelect` | POST | 默认 | res.m===1, res.d.Name, res.d.Accounts |
| accountconfig/mallappconfigadd.js | `/MallAppConfig/GetAccountType` | GET | 默认 | res.m==1, res.d (列表) |
| accountconfig/mallappconfigadd.js | `/MallAppConfig/SelectChannels` | POST | 默认 | res.m===1, res.d.List |
| accountconfig/paysortlist.js | `/PaySort/ListView` | POST | 默认 | res.m===1, res.d.PaySortModel.GroupSorts |
| accountconfig/ruleadd.js | `/RouteRule/Add` | POST | 默认 | res.m===1, res.e |
| accountconfig/rulelist.js | `/RouteRule/ListView` | POST | 默认 | res.m===1, res.d.List, res.d.TotalCount |
| accountconfig/servicelist.js | `/ServiceAccount/ListView` | POST | 默认 | res.m===1, res.d.List, res.d.TotalCount |
| accountconfig/shopaccountedit.js | `/PayAccount/DoEditShop` | POST | application/json | res.d.success, res.d.err |
| accountconfig/shopaccountedit.js | `/PayAccount/GetImgWxMediaId` | POST | application/json | res.m==1, res.d.MediaId |
| accountconfig/shopaccountlist.js | `/PayAccount/ShopListView` | POST | application/json;charset=UTF-8 | res.d.List, res.d.PageIndex, res.d.PageSize, res.d.Total |
| accountconfig/shopaccountlist.js | `/PayAccount/DoChangeBusinessStatus` | POST | application/json;charset=UTF-8 | res.d.success, res.d.err |
| accountconfig/shopaccountlist.js | `/PayAccount/CheckApplyPayAccount` | POST | application/json;charset=UTF-8 | res.m==1, res.d (数组) |
| accountconfig/shopaccountlist.js | `/PayAccount/BindShareProfitReceiver` | POST | application/json;charset=UTF-8 | res.success, res.err |
| accountconfig/shopaccountlist.js | `/PayAccount/DoResetApplyMent` | POST | application/json;charset=UTF-8 | res.d.success, res.d.mess |
| accountconfig/shopaccountlist.js | `/PayAccount/GetMallShopChannelConfig` | POST | 默认 | res.m==1, res.d |
| accountconfig/shopaccountlist.js | `/PayAccount/DoShopMallChannelConfig` | POST | application/json;charset=UTF-8 | res.d.Success, res.d.Message |
| accountconfig/shopapplymentorderlist.js | `/PayAccount/ShopApplyMentOrdersView` | POST | application/json | res.d.List, res.d.PageIndex, res.d.PageSize, res.d.Total |
| accountconfig/shopapplymentorderlist.js | `/PayAccount/ApplyMentOrdersExport` | POST | application/json | res.d.mess |
| accountconfig/shopapplymentorderlist.js | `/PayAccount/UpdateShopStateTask` | POST | 默认 | res.m==1, res.d.mess |
| accountconfig/shopcircleaccountedit.js | `/PayAccount/DoEditCircleShop` | POST | application/json | res.d.success, res.err |
| accountconfig/shopjdaapplymentorderlist.js | `/PayAccount/ShopJdaApplyMentOrdersView` | POST | application/json | res.d.List, res.d.PageIndex, res.d.PageSize, res.d.Total |
| accountconfig/shopjdaapplymentorderlist.js | `/PayAccount/AddChannelMerchantStateRenewTask` | POST | application/json | res.m==1, res.d.mess |
| accountconfig/shopwxcircleapplyorderlist.js | `/PayAccount/ShopCircleApplyMentOrdersView` | POST | application/json | res.d.List, res.d.PageIndex, res.d.PageSize, res.d.Total |
| accountconfig/shopwxcircleapplyorderlist.js | `/PayAccount/ApplyMentOrdersExport` | POST | application/json | res.d.mess |
| accountconfig/shopwxcircleapplyorderlist.js | `/PayAccount/UpdateShopStateTask` | POST | 默认 | res.m==1, res.d.mess |
| app.js | `/Service/GetPinYin` | POST | 默认 | res.d (拼音字符串) |
| appaccount/appaccountedit.js | `/AppAccount/PostAppAccountEdit` | POST | application/json | res.m==1, res.Message |
| appaccount/appaccountlist.js | `/AppAccount/ListView` | POST | application/json | res.m===1, res.d.List, res.d.TotalCount |
| appaccount/appaccountlist.js | `/AppAccount/Delete` | POST | application/json | res.m==1, res.d.Code, res.d.Message |
| contact/list.js | `/Contact/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.ContactList, res.d.NotifyConList |
| exporttask/list.js | `/ExportTask/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount |
| goodstag/list.js | `/GoodsTag/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.GoodsTagList, res.d.TotalCount |
| importpaydata/list.js | `/ImportPayData/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List |
| mallaccount/mallaccountedit.js | `/MallAccount/PostMallAccountEdit` | POST | application/json | res.m==1, res.e |
| mallaccount/mallaccountlist.js | `/MallAccount/ListView` | POST | application/json | res.m===1, res.d.List, res.d.PageSize, res.d.TotalCount |
| mallaccount/mallaccountlist.js | `/MallAccount/Delete` | POST | application/json | res.m==1, res.d.Message |
| mallappaccount/mallappaccountedit.js | `/MallAppAccount/PostMallAppAccountEdit` | POST | application/json | res.m==1, res.e |
| mallappaccount/mallappaccountlist.js | `/MallAppAccount/ListView` | POST | application/json | res.m===1, res.d.List, res.d.PageSize, res.d.TotalCount |
| mallappaccount/mallappaccountlist.js | `/MallAppAccount/Delete` | POST | application/json | res.m==1, res.Message |
| mallpaychannel/mallchannellist.js | `/MallPayChannel/ListView` | POST | application/json | res.m===1, res.d.List, res.d.TotalCount |
| mallpaychannel/mallchannellist.js | `/MallPayChannel/DeleteMallChannel` | POST | application/json | res.m==1, res.d.Message, res.e |
| mallspecialchannel/add.js | `/MallSpecialChannel/Add` | POST | application/json | res.m==1, res.e |
| mallspecialchannel/mallspeciallist.js | `/MallSpecialChannel/ListView` | POST | application/json | res.m===1, res.d.List, res.d.TotalCount |
| mallspecialchannel/mallspeciallist.js | `/MallSpecialChannel/Remove` | POST | application/json | res.m==1, res.e |
| manualrefund/list.js | `/ManualRefund/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount |
| manualrefund/list.js | `/ManualRefund/ProcessManualRefund` | POST | application/json;charset=UTF-8 | res.m===1, res.e |
| manualrefund/list.js | `/ManualRefund/ReRefund` | POST | application/json;charset=UTF-8 | res.m===1, res.e |
| manualrefundflow/list.js | `/ManualRefundFlow/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount |
| manualrefundtask/list.js | `/ManualRefund/TaskListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount |
| offline/orderlist.js | `/PosOrder/OrderListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount |
| offline/orderlist.js | `/PosOrder/Check/{id}` | GET | 默认 | res.m===1, res.d.Entity |
| offline/refundlist.js | `/PosOrder/RefundListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount |
| oplog/oploglist.js | `/OPLog/ListView` | POST | application/json | res.m===1, res.d.List, res.d.TotalCount |
| paychannel/addchannelinfo.js (via formutil) | — | POST | application/json | res.m==1, res.e |
| paymentorders/combineorderlist.js | `/PaymentOrders/CombineOrderListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount |
| paymentorders/list.js | `/PaymentOrders/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount |
| paymentorders/list.js | `/PaymentOrders/Check` | POST | 默认 | res.d.Entity, res.d.PayChannelName |
| permission.js | `/api/pmsn/frame/user/get/permission` | POST | application/json | res.m===1, res.d (权限数组) |
| platformaccountconfig/accountlist.js | `/PlatformAccount/ListView` | POST | application/json | res.m===1, res.d.List, res.d.TotalCount |
| platformaccountconfig/accountlist.js | `/PlatformAccount/AppIdConfigListView` | POST | 默认 | res.m===1, res.d.AppIdConfigInfo, res.d.MallList |
| refundflow/list.js | `/RefundFlow/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount |
| refundorder/list.js | `/RefundOrder/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount |
| refundorder/list.js | `/RefundOrder/Check` | GET | 默认 | res.m===1, res.d.Entity, res.d.PayChannelName |
| sharereturnorder/list.js | `/ShareReturnOrder/GetReturnOrderList` | POST | application/json;charset=UTF-8 | res.d.Data.OrderList |
| shopaccountconfig/accountadd.js | `/ShopPayAccount/DoAddApplyMentInfo` | POST | 默认 | res.d.Success, res.d.Err |
| shopaccountconfig/accountadd.js | `/PayAccount/GetImgWxMediaId` | POST | application/json | res.m==1, res.d.MediaId |
| shopaccountconfig/orderlist.js | `/ShopPayAccount/ApplyMentOrderListView` | POST | application/json | res.m===1, res.d.List, res.d.TotalCount |
| shopaccountconfig/orderlist.js | `/PayAccount/GetApplyMentOrderResult` | POST | 默认 | res.m==1, res.d |
| tradeflow/list.js | `/TradeFlow/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount |
| transactionflow/list.js | `/TransactionFlow/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount |

---

## 四、辅助/下拉数据接口（select2 / 非标准响应）

| 所在文件 | 接口地址 | 请求方式 | Content-Type | 响应字段 |
|---|---|---|---|---|
| contact/edit.js | `/Service/GetMallList` | POST | 默认 | res.d.malls (select2 results) |
| mallaccount/mallaccountlist.js | `/Service/GetMallList` | POST | 默认 | res.d.Malls |
| mallappaccount/mallappaccountlist.js | `/Service/GetMallList` | POST | 默认 | res.d.Malls |
| mallappaccount/mallappaccountedit.js | `/Service/GetMallList` | POST | 默认 | res.d.Malls |
| mallaccount/mallaccountedit.js | `/Service/GetMallList` | POST | 默认 | res.d.Malls |
| mallpaychannel/addmallchannel.js | `/MallPayChannel/ReNameChannels` | POST | 默认 | res.m==1, res.d.Data |
| paychannel/urlroute.js | `/api/PayChannelApi/GetUrlRoute` | POST | 默认 | res.Data (直接) |
| accountconfig/shopaccountedit.js | `/service/GetRegions` | POST | application/json | res.d (数组) |
| accountconfig/shopaccountedit.js | `/service/GetChildRegion` | POST | application/json | res.d (数组) |

---

## 五、导出类接口（通常只取 mess 字段）

| 所在文件 | 接口地址 | 请求方式 | Content-Type | 响应字段 |
|---|---|---|---|---|
| fundoversea/list.js | `/FundOversea/FundOverseaOrdersExport` | POST | application/json;charset=UTF-8 | res.d.mess |
| manualrefund/list.js | `/ManualRefund/ManualRefundOrderExport` | POST | application/json;charset=UTF-8 | res.d.mess |
| manualrefundflow/list.js | `/ManualRefundFlow/ManualRefundFlowExport` | POST | application/json;charset=UTF-8 | res.mess |
| offline/orderlist.js | `/PosOrder/OrderExport` | POST | application/json | res.mess |
| offline/refundlist.js | `/PosOrder/RefundExport` | POST | 默认 | res.mess |
| paymentorders/combineorderlist.js | `/PaymentOrders/CombineOrderExport` | POST | application/json;charset=UTF-8 | res.d.mess |
| paymentorders/list.js | `/PaymentOrders/PayMentOrdersExport` | POST | application/json;charset=UTF-8 | res.d.mess |
| refundflow/list.js | `/RefundFlow/RefundFlowExport` | POST | application/json;charset=UTF-8 | res.d.mess |
| refundorder/list.js | `/RefundOrder/RefundOrdersExport` | POST | application/json;charset=UTF-8 | res.d.mess |
| sharereturnorder/list.js | `/ShareReturnOrder/ReturnOrdersExport` | POST | application/json;charset=UTF-8 | res.d.mess |
| sharing/orderlist.js | `/ShareOrder/ShareOrdersExport` | POST | application/json;charset=UTF-8 | res.d.mess |
| sharing/returnorderlist.js | `/ShareReturnOrder/ReturnOrdersExport` | POST | 默认 | res.d.mess |
| subsidy/list.js | `/SubsidyOrder/SubsidyOrdersExport` | POST | application/json;charset=UTF-8 | res.d.mess |
| tradeflow/list.js | `/TradeFlow/TradeFlowExport` | POST | application/json;charset=UTF-8 | res.d.mess |
| transactionflow/list.js | `/TransactionFlow/Export` | POST | application/json;charset=UTF-8 | res.d.mess |

---

## 统计汇总

| 响应模式 | 接口数量 | 说明 |
|---|---|---|
| `res.Code` 型 | 16 | 顶层 Code/Data/Message，部分旧接口或 API 层接口 |
| `res.d.Code` 型 | 18 | 嵌套在 d 下的 Code/Data/Message |
| `res.m` 型（主流） | ~80 | 项目主流模式，m===1 成功，d 包含业务数据 |
| 辅助/下拉 | 9 | select2、地区联动等 |
| 导出类 | 15 | 仅取 mess 字段（导出任务URL） |
| **合计** | **~138** | |

### Content-Type 分布

| Content-Type | 使用场景 |
|---|---|
| `application/json` / `application/json;charset=UTF-8` | 列表查询、增删改等主要业务接口 |
| 默认（`application/x-www-form-urlencoded`） | 简单参数传递、select2、GET请求 |
| `application/json;charset=UTF-8` | paymentorders 模块（空格写法） |

### 请求方式分布

| 方法 | 数量 | 说明 |
|---|---|---|
| POST | ~130 | 绝大多数接口 |
| GET | ~8 | 授权状态查询、详情check、补贴资金池等 |
