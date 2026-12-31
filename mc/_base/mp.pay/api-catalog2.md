# API 接口目录

统计 `public/assets/scripts/` 下所有接口调用，按响应数据结构分类。

**前端响应格式说明：**
- `res.Code` 型：顶层直接返回 `{ Code, Data, Message }` 或 `{ Code, ... }`
- `res.d.Code` 型：嵌套在 `d` 字段下 `{ d: { Code, Data, Message } }`
- `res.m` 型：使用 `res.m`（magic/status码）+ `res.d.*` 子字段（项目内最常见模式）
- 其他：自定义结构

---

## 后端全局约定

| 约定项 | 说明 |
|--------|------|
| **统一响应格式** | 所有 mp-host 接口经 `ResponseControllerAdvice` 透传（Controller 已返回 `ResultVO<T>`），最终 JSON 为 `{ m: <状态码>, d: <业务数据>, e: <错误信息> }`，`m=1` 成功 |
| **`@RequestBody` 接口** | 必须发送 `Content-Type: application/json`，否则 HTTP **415** |
| **无 `@RequestBody` 接口** | 绑定 form 参数或 URL query；发送 JSON body 时参数**不会从 body 读取**（Spring MVC 不解析 JSON body，参数为 null）|
| **`/api/` 前缀接口** | 路由至 **api-host**（端口 18502），响应格式为 `{ Code, Data, Message }` |

**图例：**
- `json必须` = 后端有 `@RequestBody`，前端须发 `application/json`
- `form即可` = 后端无 `@RequestBody`，接受 form-urlencoded / query params
- `api-host` = 路由至 api-host，Content-Type 规则不同
- ⚠️ = 前端发 json、后端无 `@RequestBody`（参数实际不绑定）
- 🚨 = 前端发 form、后端有 `@RequestBody`（HTTP 415）
- **CT已修复** = 已修复 Content-Type 不匹配问题
- **格式已修复** = 已修复响应格式读取错误（res.Code/res.d.Code → res.m）
- **解构已修复** = api-host 接口已改用解构取值（`{ Code, Data, Message } = res` 或 `= res.d`）
- **-** = 无需修复

---

## 一、res.Code 型接口

顶层直接包含 `Code`、`Data`、`Message` 字段。

> ⚠️ **注**：mp-host 接口实际均返回 `{m,d,e}`，前端读 `res.Code` 字段存在结构不匹配风险；
> `/api/` 前缀接口属于 api-host，响应确为 `{Code,Data,Message}`，**不需修复**。

| 所在文件 | 接口地址 | 请求方式 | 前端CT | 前端期望响应 | 后端CT要求 | 后端实际 `d` 字段 | CT是否修复 | 格式是否修复 | 解构已修复 |
|---|---|---|---|---|---|---|---|---|---|
| accountconfig/shopaccountlist.js | `/PayAccount/GetShopChannelBaseConfig` | POST | application/json;charset=UTF-8 | res.Code==1, res.Data | ⚠️ `form即可` | `d:{shopId,channelConfigs:[]}` | - | 已修复→res.m | - |
| accountconfig/shopaccountlist.js | `/PayAccount/DoEditShopChannelBaseConfig` | POST | application/json;charset=UTF-8 | res.Code==1 | `json必须` | `d:{message}` | - | 已修复→res.m | - |
| accountconfig/shopaccountlist.js | `/PayAccount/GetHeLiMchNums` | POST | 默认 | res.Code==1, res.Data | `form即可` | `d:{mchNums:[]}` | - | 已修复→res.m | - |
| accountconfig/shopaccountlist.js | `/PayAccount/GetShopOverseaBusinessInfo` | POST | application/json;charset=UTF-8 | res.Code==1, res.Data | ⚠️ `form即可` | `d:{businessInfo 对象}` | - | 已修复→res.m | - |
| accountconfig/shopaccountlist.js | `/PayAccount/DoSaveShopOverseaBusinessInfo` | POST | application/json;charset=UTF-8 | res.Code==1 | `json必须` | `d:{message}` | - | 已修复→res.m | - |
| accountconfig/shopaccountlist.js | `/PayAccount/GetPaymentAccounts` | POST | application/json;charset=UTF-8 | res.Code==1, res.Data | ⚠️ `form即可` | `d:[{paymentAccount}]` | - | 已修复→res.m | - |
| accountconfig/shopapplymentorderlist.js | `/PayAccount/GetApplyMentOrderResult` | POST | application/json;charset=UTF-8 | res.Code==1, res.Data | `json必须` | `d:{orderResult 对象}` | - | 已修复→res.m | - |
| accountconfig/shopcircleaccountedit.js | `/PayAccount/GetWxMediaId` | POST | 默认 | res.Code==1, res.MediaId | `json必须` | `d:{mediaId}` | - | 已修复(之前已用res.m) | - |
| accountconfig/shopwxcircleapplyorderlist.js | `/PayAccount/GeAccountVerifyDetail` | POST | 默认 | res.Code==1, res.Data | `form即可` | `d:{verifyDetail 对象}` | - | 已修复→res.m | - |
| paychannel/list.js | `/api/PayChannelApi/GetChannelInfoList` | POST | 默认 | res.Code==1, res.Data.* | `api-host` | `{Code:1, Data:{channelList:[]}}` | - | - | **已修复→{Code,Data,Message}=res** |
| paychannel/urlroute.js | `/api/PayChannelApi/SaveUrlRoute` | POST | 默认 | res.Code==1, res.Message | `api-host` | `{Code:1, Message}` | - | - | **已修复→{Code,Message}=res** |
| platformaccountconfig/accountadd.js | `/PlatformAccount/DoAccountEdit` | POST | application/json;charset=UTF-8 | res.Code==1, res.Message | `json必须` | `d:{message/null}` | 已修复(已有json CT) | 待确认后端实际字段 | - |
| platformaccountconfig/accountlist.js | `/PlatformAccount/Remove` | POST | 默认 | res.Code!=1, res.err | `form即可` | `d:null`（`m=1` 成功，`e` 含错误） | - | 已修复→res.m | - |
| paymentorders/list.js | `/api/PaymentOrderApi/GetOrderStatisticsAmount` | POST | application/json; charset=utf-8 | res.Code==1, res.Data.Amount | `api-host` | `{Code:1, Data:{Amount}}` | - | - | **已修复→{Code,Data}=res** |
| refundorder/list.js | `/api/PaymentOrderApi/GetRefundOrderStatisticsAmount` | POST | application/json;charset=UTF-8 | res.Code==1, res.Data.Amount | `api-host` | `{Code:1, Data:{Amount}}` | - | - | **已修复→{Code,Data}=res** |
| refundorder/list.js | `/RefundOrder/RertySubsidyReturn` | POST | application/json;charset=UTF-8 | res.Code==1 | `form即可` | `d:null` | - | 已修复→res.m | - |

---

## 二、res.d.Code / res.d.Data / res.d.Message 型接口

响应结构为 `{ d: { Code, Data, Message } }`。

> ⚠️ **注**：mp-host 接口实际均返回 `{m,d,e}`，前端读 `res.d.Code` 路径与后端 `m` 字段不匹配。

| 所在文件 | 接口地址 | 请求方式 | 前端CT | 前端期望响应 | 后端CT要求 | 后端实际 `d` 字段 | CT是否修复 | 格式是否修复 | 解构已修复 |
|---|---|---|---|---|---|---|---|---|---|
| accountconfig/paysortlist.js | `/PaySort/UpdateSort` | POST | application/json | res.d.Code, res.d.Data, res.d.Message | `json必须` | `d:null` | - | 已修复→res.m | - |
| accountconfig/rulelist.js | `/RouteRule/Remove/{id}` | POST | 默认 | res.d.Code, res.d.Data, res.d.Message | `form即可` | `d:null` | - | 已修复→res.m | - |
| accountconfig/serviceaccountadd.js | `/ServiceAccount/Add/` | POST | 🚨默认→已改json | res.d.Code, res.d.Data, res.d.Message | `json必须` | `d:null` | 已修复→json | 已修复→res.m | - |
| accountconfig/servicelist.js | `/ServiceAccount/Remove` | POST | 默认 | res.d.Code, res.d.Data, res.d.Message | `form即可` | `d:null` | - | 已修复→res.m | - |
| accountconfig/shopaccountlist.js | `/PayAccount/GetPayAccountChannelInfos` | POST | 默认 | res.d.Code, res.d.Data, res.d.Message | `form即可` | `d:{channelInfos:[]}` | - | 已修复→res.m | - |
| goodstag/add.js | `/GoodsTag/DoEdit` | POST | application/json | res.d.Code, res.d.Data, res.d.Message | `json必须` | `d:{goodsTagId, result}` | - | 已修复→res.m | - |
| importpaydata/list.js | `/ImportPayData/CreateTask` | POST | application/json;charset=UTF-8 | res.d.Code, res.d.Data, res.d.Message | `json必须` | `d:null` | - | 已修复→res.m | - |
| paychannel/params.js | `/api/PayChannelApi/SaveChannelParams` | POST | 默认 | res.d.Code, res.d.Data, res.d.Message | `api-host` | `{Code:1, Message}` | - | - | **已修复→{Code,Message}=res.d** |
| paychannel/params.js | `/api/PayChannelApi/GetChannelParams` | POST | 默认 | res.d.Code, res.d.Data, res.d.Message | `api-host` | `{Code:1, Data:{params}}` | - | - | **已修复→{Code,Data}=res.d** |
| platformaccountconfig/accountlist.js | `/PlatformAccount/DoBindAppIdConfigEdit` | POST | 默认 | res.d.Code, res.d.Data, res.d.Message | `json必须` | `d:{result}` | - | 已修复→res.m | - |
| sharing/orderlist.js | `/ShareOrder/ManualRetryShare` | POST | application/json;charset=UTF-8 | res.d.Code, res.d.Data, res.d.Message | ⚠️ `form即可` | `d:null` | - | 已修复→res.m | - |
| sharing/orderlist.js | `/ShareOrder/GetOrderList` | POST | application/json;charset=UTF-8 | res.d.Code, res.d.Data, res.d.Message | ⚠️ `form即可` | `d:{OrderList:[],TotalCount,PageSize}` | - | 已修复→res.m | - |
| shopaccountconfig/accountlist.js | `/PayAccount/CheckSetPlatFormAccount` | POST | 默认 | res.d.Code, res.d.Data, res.d.Message | `form即可` | `d:{isSet,platformAccount}` | - | 已修复→res.m | - |
| subsidy/list.js | `/SubsidyOrder/RetrySubsidy` | POST | application/json;charset=UTF-8 | res.d.Code, res.d.Data, res.d.Message | `json必须` | `d:null` | - | 已修复→res.m | - |
| subsidy/list.js | `/SubsidyOrder/GetCashPoolMoney` | GET | 默认 | res.d.Code, res.d.Data, res.d.Message | `form即可` | `d:[{poolMoney 对象}]` | - | 已修复→res.m | - |
| subsidy/list.js | `/SubsidyOrder/GetOrderList` | POST | application/json;charset=UTF-8 | res.d.Code, res.d.Data, res.d.Message | `json必须` | `d:{OrderList:[],TotalCount,PageSize,TotalMoney}` | - | 已修复→res.m | - |
| subsidy/list.js | `/SubsidyOrder/GetSubsidyStatisticsAmountMoney` | POST | application/json;charset=UTF-8 | res.d.Code, res.d.Data, res.d.Message | `json必须` | `d:{totalMoney,subsidyMoney,...}` | - | 已修复→res.m | - |
| fundoversea/list.js | `/api/FundOverseaApi/GetList` | POST | application/json;charset=UTF-8 | res.d.Code, res.d.Data | `api-host` | `{Code:1, Data:{List:[],...}}` | - | - | **已修复→{Code,Data,Message}=res.d** |

---

## 三、res.m 型接口（项目主流模式）

响应结构为 `{ m: <状态码>, d: { ... }, e: <错误> }`，`m===1` 或 `m==1` 表示成功。

> mp-host 接口实际返回格式与此节**完全一致**。

| 所在文件 | 接口地址 | 请求方式 | 前端CT | 前端期望响应 | 后端CT要求 | 后端实际 `d` 字段 | CT是否修复 | 格式是否修复 |
|---|---|---|---|---|---|---|---|---|
| accountconfig/accountadd.js | `/ServiceAccount/ServiceAccountSelect` | POST | 默认 | res.d.List, res.d.SelectId | `form即可` | `d:{List:[],SelectId}` | - | - |
| accountconfig/accountadd.js | `/PayAccount/AuthorizeState` | GET | 默认 | res.m==1, res.d.Message | `form即可` | `d:{Message,authorizeUrl}` | - | - |
| accountconfig/accountadd.js | `/PayAccount/AliMinAuthorizeState` | GET | 默认 | res.m==1, res.IsAuthorized | `form即可` | `d:{isAuthorized,appId}` | - | - |
| accountconfig/accountadd.js | `/PayAccount/ValidateAccountId` | GET | 默认 | res.m==1, res.d.Exist, res.d.AccountId | `form即可` | `d:{Exist,AccountId}` | - | - |
| accountconfig/accountadd.js | `/PayAccount/GetAliMinAppIds` | POST | 默认 | res.m===1, res.d.AppIds | `form即可` | `d:{AppIds:[]}` | - | - |
| accountconfig/accountadd.js | `/api/PayChannelApi/GetChannelCertList` | POST | 默认 | res.m==1, res.d.Data.ChannelCertlist | `api-host` | `{m:1, d:{Data:{ChannelCertlist:[]}}}` | - | - |
| accountconfig/accountadd.js | `/PayAccount/Add` | POST | application/json | res.m==1, res.Message | `json必须` | `d:null`（`e` 含错误信息） | - | - |
| accountconfig/accountadd.js | `/PayAccount/SpecialChannels` | POST | 默认 | res.m===1, res.d (数组) | `form即可` | `d:[channelType整数列表]` | - | - |
| accountconfig/accountadd.js | `/PayAccount/GetRouteParamerList` | POST | 默认 | res.m===1, res.d.Paramers, res.d.RuleId | `form即可` | `d:{Paramers:[],RuleId}` | - | - |
| accountconfig/accountconfiglist.js | `/MallAppConfig/ListView` | POST | application/json | res.m===1, res.d.List, res.d.PageSize, res.d.TotalCount | `json必须` | `d:{List:[],PageSize,TotalCount}` | - | - |
| accountconfig/accountconfiglist.js | `/MallAppConfig/Remove` | POST | application/json | res.m==1, res.e | `form即可` | `d:null`（失败时 `e` 有错误） | - | - |
| accountconfig/accountlist.js | `/PayAccount/ListView` | POST | application/json;charset=UTF-8 | res.d.List, res.d.PageSize, res.d.Total | `json必须` | `d:{List:[],PageSize,Total,PageIndex}` | - | - |
| accountconfig/accountlist.js | `/PayAccount/Remove` | POST | 默认 | res.m!=0, res.d | `form即可` | `d:null` | - | - |
| accountconfig/mallappconfigadd.js | `/MallAppConfig/Add` | POST | application/json | res.m==1, res.e | `json必须` | `d:null`（失败时 `e` 有错误） | - | - |
| accountconfig/mallappconfigadd.js | `/MallAppConfig/AccountSelect` | POST | 默认 | res.m===1, res.d.Name, res.d.Accounts | `form即可` | `d:{Name,Accounts:[]}` | - | - |
| accountconfig/mallappconfigadd.js | `/MallAppConfig/GetAccountType` | GET | 默认 | res.m==1, res.d (列表) | `form即可` | `d:[{type,name}]` | - | - |
| accountconfig/mallappconfigadd.js | `/MallAppConfig/SelectChannels` | POST | 默认 | res.m===1, res.d.List | `form即可` | `d:{List:[]}` | - | - |
| accountconfig/paysortlist.js | `/PaySort/ListView` | POST | 默认 | res.m===1, res.d.PaySortModel.GroupSorts | `form即可` | `d:{PaySortModel:{GroupSorts:[]}}` | - | - |
| accountconfig/ruleadd.js | `/RouteRule/Add` | POST | 默认 | res.m===1, res.e | `json必须` | `d:null`（失败时 `e` 有错误） | - | - |
| accountconfig/rulelist.js | `/RouteRule/ListView` | POST | 默认 | res.m===1, res.d.List, res.d.TotalCount | `form即可` | `d:{List:[],TotalCount}` | - | - |
| accountconfig/servicelist.js | `/ServiceAccount/ListView` | POST | 默认 | res.m===1, res.d.List, res.d.TotalCount | `form即可` | `d:{List:[],TotalCount}` | - | - |
| accountconfig/shopaccountedit.js | `/PayAccount/DoEditShop` | POST | application/json | res.d.success, res.d.err | `form即可` | `d:{success,err}` | - | - |
| accountconfig/shopaccountedit.js | `/PayAccount/GetImgWxMediaId` | POST | application/json | res.m==1, res.d.MediaId | `json必须` | `d:{MediaId}` | - | - |
| accountconfig/shopaccountlist.js | `/PayAccount/ShopListView` | POST | application/json;charset=UTF-8 | res.d.List, res.d.PageIndex, res.d.PageSize, res.d.Total | `json必须` | `d:{List:[],PageIndex,PageSize,Total}` | - | - |
| accountconfig/shopaccountlist.js | `/PayAccount/DoChangeBusinessStatus` | POST | application/json;charset=UTF-8 | res.d.success, res.d.err | `json必须` | `d:{success,err}` | - | - |
| accountconfig/shopaccountlist.js | `/PayAccount/CheckApplyPayAccount` | POST | application/json;charset=UTF-8 | res.m==1, res.d (数组) | `json必须` | `d:[{checkResult}]` | - | - |
| accountconfig/shopaccountlist.js | `/PayAccount/BindShareProfitReceiver` | POST | application/json;charset=UTF-8 | res.success, res.err | `json必须` | `d:{success,err}` | - | - |
| accountconfig/shopaccountlist.js | `/PayAccount/DoResetApplyMent` | POST | application/json;charset=UTF-8 | res.d.success, res.d.mess | `json必须` | `d:{mess}` | - | - |
| accountconfig/shopaccountlist.js | `/PayAccount/GetMallShopChannelConfig` | POST | 默认 | res.m==1, res.d | `form即可` | `d:{channelConfig 对象}` | - | - |
| accountconfig/shopaccountlist.js | `/PayAccount/DoShopMallChannelConfig` | POST | application/json;charset=UTF-8 | res.d.Success, res.d.Message | `json必须` | `d:{Success,Message}` | - | - |
| accountconfig/shopapplymentorderlist.js | `/PayAccount/ShopApplyMentOrdersView` | POST | application/json | res.d.List, res.d.PageIndex, res.d.PageSize, res.d.Total | `json必须` | `d:{List:[],PageIndex,PageSize,Total}` | - | - |
| accountconfig/shopapplymentorderlist.js | `/PayAccount/ApplyMentOrdersExport` | POST | application/json | res.d.mess | `json必须` | `d:{mess}` | - | - |
| accountconfig/shopapplymentorderlist.js | `/PayAccount/UpdateShopStateTask` | POST | 默认 | res.m==1, res.d.mess | `form即可` | `d:{mess}` | - | - |
| accountconfig/shopcircleaccountedit.js | `/PayAccount/DoEditCircleShop` | POST | application/json | res.d.success, res.err | `form即可` | `d:{success,err}` | - | - |
| accountconfig/shopjdaapplymentorderlist.js | `/PayAccount/ShopJdaApplyMentOrdersView` | POST | application/json | res.d.List, res.d.PageIndex, res.d.PageSize, res.d.Total | `json必须` | `d:{List:[],PageIndex,PageSize,Total}` | - | - |
| accountconfig/shopjdaapplymentorderlist.js | `/PayAccount/AddChannelMerchantStateRenewTask` | POST | application/json | res.m==1, res.d.mess | `json必须` | `d:{mess}` | - | - |
| accountconfig/shopwxcircleapplyorderlist.js | `/PayAccount/ShopCircleApplyMentOrdersView` | POST | application/json | res.d.List, res.d.PageIndex, res.d.PageSize, res.d.Total | `json必须` | `d:{List:[],PageIndex,PageSize,Total}` | - | - |
| accountconfig/shopwxcircleapplyorderlist.js | `/PayAccount/ApplyMentOrdersExport` | POST | application/json | res.d.mess | `json必须` | `d:{mess}` | - | - |
| accountconfig/shopwxcircleapplyorderlist.js | `/PayAccount/UpdateShopStateTask` | POST | 默认 | res.m==1, res.d.mess | `form即可` | `d:{mess}` | - | - |
| app.js | `/Service/GetPinYin` | POST | 默认 | res.d (拼音字符串) | `form即可` | `d:"拼音字符串"` | - | - |
| appaccount/appaccountedit.js | `/AppAccount/PostAppAccountEdit` | POST | application/json | res.m==1, res.Message | `json必须` | `d:null` | - | - |
| appaccount/appaccountlist.js | `/AppAccount/ListView` | POST | application/json | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount}` | - | - |
| appaccount/appaccountlist.js | `/AppAccount/Delete` | POST | application/json | res.m==1, res.d.Code, res.d.Message | `form即可` | `d:null` | - | - |
| contact/list.js | `/Contact/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.ContactList, res.d.NotifyConList | `json必须` | `d:{ContactList:[],NotifyConList:[]}` | - | - |
| exporttask/list.js | `/ExportTask/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount}` | - | - |
| goodstag/list.js | `/GoodsTag/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.GoodsTagList, res.d.TotalCount | `json必须` | `d:{GoodsTagList:[],TotalCount}` | - | - |
| importpaydata/list.js | `/ImportPayData/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List | `form即可` | `d:{List:[]}` | - | - |
| mallaccount/mallaccountedit.js | `/MallAccount/PostMallAccountEdit` | POST | application/json | res.m==1, res.e | `json必须` | `d:null`（失败时 `e` 有错误） | - | - |
| mallaccount/mallaccountlist.js | `/MallAccount/ListView` | POST | application/json | res.m===1, res.d.List, res.d.PageSize, res.d.TotalCount | `json必须` | `d:{List:[],PageSize,TotalCount}` | - | - |
| mallaccount/mallaccountlist.js | `/MallAccount/Delete` | POST | application/json | res.m==1, res.d.Message | `form即可` | `d:null` | - | - |
| mallappaccount/mallappaccountedit.js | `/MallAppAccount/PostMallAppAccountEdit` | POST | application/json | res.m==1, res.e | `json必须` | `d:null`（失败时 `e` 有错误） | - | - |
| mallappaccount/mallappaccountlist.js | `/MallAppAccount/ListView` | POST | application/json | res.m===1, res.d.List, res.d.PageSize, res.d.TotalCount | `json必须` | `d:{List:[],PageSize,TotalCount}` | - | - |
| mallappaccount/mallappaccountlist.js | `/MallAppAccount/Delete` | POST | application/json | res.m==1, res.Message | `form即可` | `d:null` | - | - |
| mallpaychannel/mallchannellist.js | `/MallPayChannel/ListView` | POST | application/json | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount}` | - | - |
| mallpaychannel/mallchannellist.js | `/MallPayChannel/DeleteMallChannel` | POST | application/json | res.m==1, res.d.Message, res.e | `form即可` | `d:null` | - | - |
| mallspecialchannel/add.js | `/MallSpecialChannel/Add` | POST | application/json | res.m==1, res.e | `json必须` | `d:null` | - | - |
| mallspecialchannel/mallspeciallist.js | `/MallSpecialChannel/ListView` | POST | application/json | res.m===1, res.d.List, res.d.TotalCount | `form即可` | `d:{List:[],TotalCount}` | - | - |
| mallspecialchannel/mallspeciallist.js | `/MallSpecialChannel/Remove` | POST | application/json | res.m==1, res.e | `form即可` | `d:null` | - | - |
| manualrefund/list.js | `/ManualRefund/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount}` | - | - |
| manualrefund/list.js | `/ManualRefund/ProcessManualRefund` | POST | application/json;charset=UTF-8 | res.m===1, res.e | `json必须` | `d:null` | - | - |
| manualrefund/list.js | `/ManualRefund/ReRefund` | POST | application/json;charset=UTF-8 | res.m===1, res.e | `json必须` | `d:"result 字符串"` | - | - |
| manualrefundflow/list.js | `/ManualRefundFlow/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount}` | - | - |
| manualrefundtask/list.js | `/ManualRefund/TaskListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount}` | - | - |
| offline/orderlist.js | `/PosOrder/OrderListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount}` | - | - |
| offline/orderlist.js | `/PosOrder/Check/{id}` | GET | 默认 | res.m===1, res.d.Entity | `form即可` | `d:{Entity:{订单详情字段}}` | - | - |
| offline/refundlist.js | `/PosOrder/RefundListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount}` | - | - |
| oplog/oploglist.js | `/OPLog/ListView` | POST | application/json | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount}` | - | - |
| paychannel/addchannelinfo.js (via formutil) | — | POST | application/json | res.m==1, res.e | `json必须` | `d:null` | - | - |
| paymentorders/combineorderlist.js | `/PaymentOrders/CombineOrderListView` | POST | application/json; charset=utf-8 | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount}` | - | - |
| paymentorders/list.js | `/PaymentOrders/ListView` | POST | application/json; charset=utf-8 | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount,PayChannelName}` | - | - |
| paymentorders/list.js | `/PaymentOrders/Check` | POST | 默认 | res.d.Entity, res.d.PayChannelName | `form即可` | `d:{Entity:{订单详情},PayChannelName}` | - | - |
| permission.js | `/api/pmsn/frame/user/get/permission` | POST | application/json | res.m===1, res.d (权限数组) | `api-host`（权限服务） | `{m:1, d:[权限列表]}` | - | - |
| platformaccountconfig/accountlist.js | `/PlatformAccount/ListView` | POST | application/json | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount}` | - | - |
| platformaccountconfig/accountlist.js | `/PlatformAccount/AppIdConfigListView` | POST | 默认 | res.m===1, res.d.AppIdConfigInfo, res.d.MallList | `form即可` | `d:{AppIdConfigInfo:{},MallList:[]}` | - | - |
| refundflow/list.js | `/RefundFlow/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount}` | - | - |
| refundorder/list.js | `/RefundOrder/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount}` | - | - |
| refundorder/list.js | `/RefundOrder/Check` | GET | 默认 | res.m===1, res.d.Entity, res.d.PayChannelName | `form即可` | `d:{Entity:{退款详情},PayChannelName}` | - | - |
| sharereturnorder/list.js | `/ShareReturnOrder/GetReturnOrderList` | POST | application/json;charset=UTF-8 | res.d.Data.OrderList | ⚠️ `form即可` | `d:{OrderList:[],TotalCount}` | - | - |
| shopaccountconfig/accountadd.js | `/ShopPayAccount/DoAddApplyMentInfo` | POST | application/json;charset=UTF-8 | res.d.Success, res.d.Err | `json必须` | `d:{Success,Err}` | 已修复(已有json CT) | - |
| shopaccountconfig/accountadd.js | `/PayAccount/GetImgWxMediaId` | POST | application/json | res.m==1, res.d.MediaId | `json必须` | `d:{MediaId}` | - | - |
| shopaccountconfig/orderlist.js | `/ShopPayAccount/ApplyMentOrderListView` | POST | application/json | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount}` | - | - |
| shopaccountconfig/orderlist.js | `/PayAccount/GetApplyMentOrderResult` | POST | application/json;charset=UTF-8 | res.m==1, res.d | `json必须` | `d:{orderResult 对象}` | 已修复(已有json CT) | - |
| tradeflow/list.js | `/TradeFlow/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount}` | - | - |
| transactionflow/list.js | `/TransactionFlow/ListView` | POST | application/json;charset=UTF-8 | res.m===1, res.d.List, res.d.TotalCount | `json必须` | `d:{List:[],TotalCount}` | - | - |

---

## 四、辅助/下拉数据接口（select2 / 非标准响应）

| 所在文件 | 接口地址 | 请求方式 | 前端CT | 前端期望响应 | 后端CT要求 | 后端实际 `d` 字段 | CT是否修复 | 格式是否修复 | 解构已修复 |
|---|---|---|---|---|---|---|---|---|
| contact/edit.js | `/Service/GetMallList` | POST | 默认 | res.d.malls (select2 results) | `form即可` | `d:{Malls:[{id,name}]}` | - | - |
| mallaccount/mallaccountlist.js | `/Service/GetMallList` | POST | 默认 | res.d.Malls | `form即可` | `d:{Malls:[{id,name}]}` | - | - |
| mallappaccount/mallappaccountlist.js | `/Service/GetMallList` | POST | 默认 | res.d.Malls | `form即可` | `d:{Malls:[{id,name}]}` | - | - |
| mallappaccount/mallappaccountedit.js | `/Service/GetMallList` | POST | 默认 | res.d.Malls | `form即可` | `d:{Malls:[{id,name}]}` | - | - |
| mallaccount/mallaccountedit.js | `/Service/GetMallList` | POST | 默认 | res.d.Malls | `form即可` | `d:{Malls:[{id,name}]}` | - | - |
| mallpaychannel/addmallchannel.js | `/MallPayChannel/ReNameChannels` | POST | 默认 | res.m==1, res.d.Data | `form即可` | `d:[{channelName 重命名列表}]` | - | - |
| paychannel/urlroute.js | `/api/PayChannelApi/GetUrlRoute` | POST | 默认 | res.Data (直接) | `api-host` | `{Code:1, Data:{urlRouteInfo}}` | - | - | **已修复→{Code,Data,Message}=res.d** |
| accountconfig/shopaccountedit.js | `/service/GetRegions` | POST | application/json | res.d (数组) | ⚠️ `form即可` | `d:[{regionId,regionName}]` | - | - |
| accountconfig/shopaccountedit.js | `/service/GetChildRegion` | POST | application/json | res.d (数组) | ⚠️ `form即可` | `d:[{regionId,regionName}]` | - | - |

---

## 五、导出类接口（通常只取 mess 字段）

| 所在文件 | 接口地址 | 请求方式 | 前端CT | 前端期望响应 | 后端CT要求 | 后端实际 `d` 字段 | CT是否修复 | 格式是否修复 |
|---|---|---|---|---|---|---|---|---|
| fundoversea/list.js | `/FundOversea/FundOverseaOrdersExport` | POST | application/json;charset=UTF-8 | res.d.mess | `json必须` | `d:{mess}` （导出任务URL） | - | - |
| manualrefund/list.js | `/ManualRefund/ManualRefundOrderExport` | POST | application/json;charset=UTF-8 | res.d.mess | `json必须` | `d:{mess}` | - | - |
| manualrefundflow/list.js | `/ManualRefundFlow/ManualRefundFlowExport` | POST | application/json;charset=UTF-8 | res.d.mess | `json必须` | `d:{mess}` | - | - |
| offline/orderlist.js | `/PosOrder/OrderExport` | POST | application/json | res.d.mess | `json必须` | `d:{mess}` | - | - |
| offline/refundlist.js | `/PosOrder/RefundExport` | POST | 默认 | res.d.mess | `json必须` | `d:{mess}` | - | - |
| paymentorders/combineorderlist.js | `/PaymentOrders/CombineOrderExport` | POST | application/json; charset=utf-8 | res.d.mess | `json必须` | `d:{mess}` | - | - |
| paymentorders/list.js | `/PaymentOrders/PayMentOrdersExport` | POST | application/json; charset=utf-8 | res.d.mess | `json必须` | `d:{mess}` | - | - |
| refundflow/list.js | `/RefundFlow/RefundFlowExport` | POST | application/json;charset=UTF-8 | res.d.mess | `json必须` | `d:{mess}` | - | - |
| refundorder/list.js | `/RefundOrder/RefundOrdersExport` | POST | application/json;charset=UTF-8 | res.d.mess | `json必须` | `d:{mess}` | - | - |
| sharereturnorder/list.js | `/ShareReturnOrder/ReturnOrdersExport` | POST | application/json;charset=UTF-8 | res.d.mess | ⚠️ `form即可` | `d:{mess}` | - | - |
| sharing/orderlist.js | `/ShareOrder/ShareOrdersExport` | POST | application/json;charset=UTF-8 | res.d.mess | ⚠️ `form即可` | `d:{mess}` | - | - |
| sharing/returnorderlist.js | `/ShareReturnOrder/ReturnOrdersExport` | POST | 默认 | res.d.mess | `form即可` | `d:{mess}` | - | - |
| subsidy/list.js | `/SubsidyOrder/SubsidyOrdersExport` | POST | application/json;charset=UTF-8 | res.d.mess | `json必须` | `d:{mess}` | - | - |
| tradeflow/list.js | `/TradeFlow/TradeFlowExport` | POST | application/json;charset=UTF-8 | res.d.mess | `json必须` | `d:{mess}` | - | - |
| transactionflow/list.js | `/TransactionFlow/Export` | POST | application/json;charset=UTF-8 | res.d.mess | `json必须` | `d:{mess}` | - | - |

---

## 统计汇总

| 响应模式 | 接口数量 | 说明 |
|---|---|---|
| `res.Code` 型 | 16 | 顶层 Code/Data/Message，api-host 返回此格式，mp-host 实际返回 `{m,d,e}` |
| `res.d.Code` 型 | 18 | 嵌套在 d 下的 Code/Data/Message，mp-host 实际返回 `{m,d,e}` |
| `res.m` 型（主流） | ~80 | 项目主流模式，与后端 `{m,d,e}` 完全对应 |
| 辅助/下拉 | 9 | select2、地区联动等 |
| 导出类 | 15 | 仅取 mess 字段（导出任务URL） |
| **合计** | **~138** | |

### Content-Type 分布

| Content-Type | 使用场景 |
|---|---|
| `application/json` / `application/json;charset=UTF-8` | 列表查询、增删改等主要业务接口 |
| 默认（`application/x-www-form-urlencoded`） | 简单参数传递、select2、GET请求 |
| `application/json; charset=utf-8` | paymentorders 模块（空格写法） |

### 请求方式分布

| 方法 | 数量 | 说明 |
|---|---|---|
| POST | ~130 | 绝大多数接口 |
| GET | ~8 | 授权状态查询、详情check、补贴资金池等 |

---

## 前后端 Content-Type 不匹配汇总（修复后状态）

| 级别 | 接口 | 问题描述 | 状态 |
|---|---|---|---|
| ✅ 已修复 | `/ServiceAccount/Add/` | 前端发 form-urlencoded，后端 `@RequestBody` 必须 json | 已改为 json + JSON.stringify |
| ⚠️ 参数不绑定 | `/ShareOrder/GetOrderList` | 前端发 json，后端无 `@RequestBody` | 未修复（后端适配或后端加@RequestBody） |
| ⚠️ 参数不绑定 | `/ShareReturnOrder/GetReturnOrderList` | 前端发 json，后端无 `@RequestBody` | 未修复 |
| ⚠️ 参数不绑定 | `/ShareOrder/ManualRetryShare` | 前端发 json，后端无 `@RequestBody` | 未修复 |
| ⚠️ 参数不绑定 | `/ShareReturnOrder/ReturnOrdersExport`（sharing/orderlist.js） | 前端发 json，后端无 `@RequestBody` | 未修复 |
| ⚠️ 参数不绑定 | `/PayAccount/GetShopChannelBaseConfig` | 前端发 json，后端无 `@RequestBody` | 未修复 |
| ⚠️ 参数不绑定 | `/PayAccount/GetShopOverseaBusinessInfo` | 前端发 json，后端无 `@RequestBody` | 未修复 |
| ⚠️ 参数不绑定 | `/PayAccount/GetPaymentAccounts` | 前端发 json，后端无 `@RequestBody` | 未修复 |
| ⚠️ 参数不绑定 | `/service/GetRegions` | 前端发 json，后端无 `@RequestBody` | 未修复 |
| ⚠️ 参数不绑定 | `/service/GetChildRegion` | 前端发 json，后端无 `@RequestBody` | 未修复 |
