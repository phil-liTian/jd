# 内容模块（views/content）接口调用清单

> 文档沉淀范围：`views/content/` 目录下所有业务页面与组件的后端接口调用。
> 仅涵盖 `common.invokeAPI` 等真正发起 HTTP 请求的调用点；图片 URL 拼接（如 `WxMiniAppCode/GetWxaShortCodeV2`）作为辅助说明也一并记录。

## 模块概览
- `rent/`：物品租借业务（含租借首页、租借列表、租借订单列表、支付确认、支付结果、预约结果、租借协议）
- `invitereward/`：邀请有礼业务（含邀新首页、邀请记录、奖励列表、邀新海报）
- `service/`：商场服务设施（含服务设施首页、服务列表、服务详情）
- `components/custom-adver/`：推荐位组件
- `components/mc-countdown/`：倒计时组件，无后端接口调用

## API 根路径约定
- `${getApp().globalData.domain}` → 运行时注入的域名前缀，业务接口统一拼接 `api/` 子路径
- `api/custom/Lease/` → 物品租借业务接口前缀，URL 中 `_type=3` 为小程序端标识
- `api/custom/common/` → 自定义业务通用接口前缀（用户信息查询等）
- `api/invite/` → 邀请有礼业务接口前缀
- `api/content/` → 内容模块接口前缀（推荐位、服务设施）
- `api/content/Common/` → 内容模块通用接口前缀
- `api/content/ServiceModule/` → 服务设施详情接口前缀
- `api/content/Recommend/` → 推荐位接口前缀
- `api/user/mallcardsetting/` → 用户会员卡设置接口前缀（`ApiRootUrl_User`）
- `api/home/Mall/` → 商场基础信息接口前缀（`ApiRootUrl_Home`）
- `a/liteapp/api/WxMiniAppCode/` → 小程序码生成接口前缀（`ApiRootUrl_LiteApp`，URL 拼接非 invokeAPI）

---

## api/custom/Lease/LeaseConfig
- **调用文件**：`views/content/rent/agreement/agreement.js`、`views/content/rent/leaseOrderList/index.js`
- **调用方法**：`agreement#getAgreement`、`leaseOrderList#_getLeaseConfig`
- **所属模块**：物品租借 - 配置
- **触发时机**：协议页 `onLoad` 时拉取协议内容；订单列表页 `onLoad` 拉取租借配置（订单列表页 URL 带 `?_type=3` 标识小程序端）
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - URL query: `_type=3`（订单列表页调用时附加，标识小程序端）
- **关键字段**：`Info`（协议内容）、`ServiceTel`（客服电话）
- **业务用途**：协议页展示租借协议富文本；订单列表页获取客服电话用于「拨打电话」按钮。

---

## api/custom/Lease/LeaseItemsConfig
- **调用文件**：`views/content/rent/lease/index.js`
- **调用方法**：`_getLeaseConfig`
- **所属模块**：物品租借 - 列表页配置
- **触发时机**：租借列表页 `onLoad` 时调用
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - URL query: `_type=3`
- **关键字段**：`BookStatisticsCount`、`LeaseCountLimit`、`IsOnlyReservation`
- **业务用途**：获取当前用户的租借统计与限购规则；若已达上限禁用预约按钮；若仅预约模式（`IsOnlyReservation`）显示「至商场客服台付款」提示。

---

## api/custom/Lease/LeaseItems
- **调用文件**：`views/content/rent/lease/index.js`
- **调用方法**：`_getLeaseList`
- **所属模块**：物品租借 - 列表页
- **触发时机**：租借列表页 `onLoad` 调用；上拉触底 `onReachBottom` 分页加载
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `PageIndex`(Number, 页码，从 1 开始)
  - `PageSize`(Number, 每页 20 条)
  - URL query: `_type=3`
- **关键字段**：列表项 `ID`、`Image`、`Status`
- **业务用途**：分页拉取租借物品列表，展示物品图片与可租状态；支持上拉加载更多。

---

## api/custom/Lease/GetLeaseItemInfo
- **调用文件**：`views/content/rent/leaseOrderList/index.js`、`views/content/rent/payment/index.js`
- **调用方法**：`leaseOrderList#showAppoint`、`payment#showAppoint`
- **所属模块**：物品租借 - 物品详情
- **触发时机**：订单列表页与支付确认页中点击「租借说明」按钮
- **请求参数**：
  - `ID`(Number, 物品 ID)
  - `MallID`(Number, 商场 ID)
- **关键字段**：`StockAddressList`、`CardLevelCostList`、`CardTypeID`、`MemberCardConfigList`、`DateLimitType`、`LeaseDateLimit`、`LeaseTimeLimit`、`LeaseTimeLimitEF`
- **业务用途**：拉取租借物品详情，包括库存地址列表、卡等级费用、会员专享配置、最晚归还时间规则等，组装后展示在租借说明弹层中。

---

## api/custom/Lease/GetLeaseItemInfoWithLimit
- **调用文件**：`views/content/rent/lease/index.js`
- **调用方法**：`makeAppoint`
- **所属模块**：物品租借 - 预约前校验
- **触发时机**：用户在租借列表页选中物品后点击「预约」按钮
- **请求参数**：
  - `ID`(Number, 物品 ID)
  - `MallID`(Number, 商场 ID)
- **关键字段**：与 `GetLeaseItemInfo` 类似，但带限额校验
- **业务用途**：在预约前再次拉取物品详情并做库存限额校验，组装弹层展示库存地址选择与归还时间说明；与 `GetLeaseItemInfo` 的区别在于带限额检查逻辑，调用失败会 Toast 提示错误。

---

## api/custom/Lease/BookLease
- **调用文件**：`views/content/rent/lease/index.js`
- **调用方法**：`payMoney`
- **所属模块**：物品租借 - 预约下单
- **触发时机**：用户在弹层中选好领取地点后点击「预约并支付押金」
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `LID`(Number, 物品 ID)
  - `AddressId`(Number, 领取地点 ID)
  - `CallbackUrl`(String, 支付完成回调 URL)
- **关键字段**：`PayOrderID`、`OrderNo`
- **业务用途**：提交租借预约订单；若返回 `PayOrderID` 则调起支付组件，否则跳转到预约结果页；失败时跳转到带错误消息的结果页。

---

## api/custom/Lease/LeaseOrders
- **调用文件**：`views/content/rent/leaseOrderList/index.js`
- **调用方法**：`_getOrderList`
- **所属模块**：物品租借 - 订单列表
- **触发时机**：订单列表页 `onLoad` 调用；取消订单后刷新；上拉触底分页加载
- **请求参数**：
  - `PageIndex`(Number, 页码)
  - `PageSize`(Number, 页大小)
  - `MallID`(Number, 商场 ID)
  - `Status`(Number, 订单状态筛选)
- **关键字段**：列表项 `OrderNo`、`LImage`、`Status`、`UFStatus`、`UFUseBonus`、`UFAmount`、`TotalMoney`
- **业务用途**：分页拉取用户的租借订单列表，组装状态文案、费用明细（积分+金额混合支付展示）；支持上拉加载更多。

---

## api/custom/Lease/GetLeaseOrderStatus
- **调用文件**：`views/content/rent/leaseOrderList/index.js`
- **调用方法**：`orderstatus`
- **所属模块**：物品租借 - 订单状态查询
- **触发时机**：用户点击「归还二维码」弹层后启动定时器轮询（间隔由调用方控制）
- **请求参数**：
  - `OrderNo`(String, 订单号)
  - `MallID`(Number, 商场 ID)
- **关键字段**：`Status`（11 已归还待支付、8/9 待归还等）
- **业务用途**：轮询订单状态，若 `Status == 11` 跳转到支付页；若 `Status == 8 || 9` 显示归还二维码弹层；其他状态则关闭弹层并刷新订单列表。

---

## api/custom/Lease/CancelUFOrder
- **调用文件**：`views/content/rent/leaseOrderList/index.js`
- **调用方法**：`_confirmCancelOrder_u`
- **所属模块**：物品租借 - 取消使用费订单
- **触发时机**：用户在订单列表中点击取消待支付的使用费订单，确认弹窗后调用
- **请求参数**：
  - `OrderNo`(String, 订单号)
  - `MallID`(Number, 商场 ID)
- **关键字段**：无业务字段使用
- **业务用途**：取消待支付的使用费订单（含积分抵扣的订单），成功后重置分页并刷新订单列表。

---

## api/custom/Lease/cancelOrder
- **调用文件**：`views/content/rent/leaseOrderList/index.js`
- **调用方法**：`_confirmCancelOrder`
- **所属模块**：物品租借 - 取消订单
- **触发时机**：用户在订单列表中点击取消普通租借订单，确认弹窗后调用
- **请求参数**：
  - `OrderNo`(String, 订单号)
  - `MallID`(Number, 商场 ID)
- **关键字段**：无业务字段使用
- **业务用途**：取消普通租借订单（无使用费抵扣的订单），成功后重置分页并刷新订单列表。

---

## api/custom/Lease/GetPayLeaseItemInfo
- **调用文件**：`views/content/rent/payment/index.js`
- **调用方法**：`_getLeaseDetail`
- **所属模块**：物品租借 - 支付确认页
- **触发时机**：支付确认页 `onLoad` 与 `onShow` 时调用
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `OrderNo`(String, 订单号)
- **关键字段**：`UFStatus`、`PayOrderID`、`LImage`、`UseTime`、`UseMoney`、`TotalMoney`、`TotleBonus`、`BonusExchange`、`IsOpenBonusExchange`、`Status`
- **业务用途**：拉取待支付订单详情；若 `UFStatus == 5` 且有 `PayOrderID` 直接跳转支付页；若有 `UFStatus > 0` 强制跳回订单列表；否则展示订单详情并计算积分抵扣金额。

---

## api/custom/Lease/PayUseFee
- **调用文件**：`views/content/rent/payment/index.js`
- **调用方法**：`goPay`
- **所属模块**：物品租借 - 支付使用费
- **触发时机**：用户在支付确认页点击「确认支付」按钮
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `OrderNo`(String, 订单号)
  - `UseMoney`(Number, 使用费金额)
  - `OverMoney`(Number, 超时费金额)
  - `UseBonus`(Number, 使用积分)
  - `AddressId`(Number, 领取地点 ID)
  - `LID`(Number, 物品 ID)
  - `CallbackUrl`(String, 支付回调 URL)
  - `Count`(Number, 物品数量)
- **关键字段**：`PayOrderID`、`PaySuccess`、`OrderNo`
- **业务用途**：提交使用费支付订单；若返回 `PayOrderID` 跳转到支付页；若 `PaySuccess == 1` 直接跳转支付结果页。

---

## api/custom/Lease/LeaseResult
- **调用文件**：`views/content/rent/payresult/index.js`、`views/content/rent/ReserveResult/index.js`、`views/content/rent/PaymentResult/index.js`
- **调用方法**：`getLeaseOrderDetail`
- **所属模块**：物品租借 - 结果页
- **触发时机**：支付结果页、预约结果页、支付完成页 `onLoad` 时调用
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `OrderNo`(String, 订单号)
- **关键字段**：`Status`、`TakeTime`、`ServiceTel`
- **业务用途**：拉取订单结果详情；`payresult` 中 `Status == 7` 启动倒计时；`ReserveResult` 中 `Status == 6` 启动预约倒计时，其他状态跳回订单列表；`PaymentResult` 仅展示订单信息。

---

## api/user/mallcardsetting/GetForMember
- **调用文件**：`views/content/rent/index/index.js`
- **调用方法**：`_gotoOBCsync`
- **所属模块**：物品租借 - 首页开卡校验
- **触发时机**：用户在租借首页勾选协议后点击「去租借」按钮
- **请求参数**：
  - `MallID`(Number, 商场 ID)
- **关键字段**：`SyncState`（0 不存在、1 处理中、2 成功、3 失败）
- **业务用途**：查询用户会员卡异步开卡状态；`SyncState == 2` 已开卡跳转租借列表页；其他状态跳转到开卡页（OBC），开卡完成后回到租借首页。

---

## api/content/Recommend/GetRecommend
- **调用文件**：`views/content/rent/payresult/index.js`、`views/content/rent/PaymentResult/index.js`、`views/content/components/custom-adver/index.js`
- **调用方法**：`payresult#getRecommend`、`PaymentResult#getRecommend`、`custom-adver#_getRecommend`
- **所属模块**：推荐位 - 通用
- **触发时机**：支付结果页 `onShow` 时拉取；推荐位组件 `ready` 后拉取
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `ModuleID`(Number, 模块 ID，固定 10)
  - `SubModuleID`(Number, 子模块 ID，固定 101)
  - `AppId`(String, 小程序 appId)
  - URL query: `_type=3`（`custom-adver` 调用时附加）
- **关键字段**：`Photo`、`ResUrl`
- **业务用途**：拉取指定模块的推荐位图片与跳转 URL，展示在结果页底部或自定义广告位组件中。

---

## api/invite/invite/AuthApply
- **调用文件**：`views/content/invitereward/index/index.js`、`views/content/invitereward/inviterecord/index.js`、`views/content/invitereward/rewardlist/index.js`
- **调用方法**：`AuthApply`
- **所属模块**：邀请有礼 - 订阅消息授权
- **触发时机**：用户点击分享按钮触发 `sharepop` 时先调用 `AuthApply`，由 `requestSubscribeMessageByMsgkey(900)` 弹出订阅授权后调用本接口
- **请求参数**：
  - `ActivityID`(Number, 邀新活动 ID)
  - `AuthApplyId`(String, 订阅消息授权 templateId)
  - `MallID`(Number, 商场 ID)
- **关键字段**：无业务字段使用
- **业务用途**：将订阅消息授权结果同步到后端，便于邀新奖励兑换时通过订阅消息通知用户。

---

## api/invite/Invite/GetInvitingActivityByOnLine
- **调用文件**：`views/content/invitereward/index/index.js`、`views/content/invitereward/poster/index.js`
- **调用方法**：`getInvitingActivity`
- **所属模块**：邀请有礼 - 活动配置（在线）
- **触发时机**：邀新首页 `onLoad` 时调用；海报页 `onShow` 时通过 `Promise.all` 调用
- **请求参数**：
  - `MallID`(Number, 商场 ID)
- **关键字段**：`ID`、`ActivityType`、`StartTime`、`EndTime`、`Photo`、`InviteRewardRuleList`、`ShareContent`、`FriendShareContent`、`ItSelf`
- **业务用途**：拉取当前在线邀新活动配置；首页据此组装活动状态（未开始/进行中/已结束）、奖励规则轮播、分享海报；海报页据此组装落地页配置与分享路径。

---

## api/invite/Invite/GetInvitingActivity
- **调用文件**：`views/content/invitereward/inviterecord/index.js`、`views/content/invitereward/rewardlist/index.js`
- **调用方法**：`getInvitingActivity`
- **所属模块**：邀请有礼 - 活动配置
- **触发时机**：邀请记录页 `onLoad` 时调用；奖励列表页 `onLoad` 时调用；分享前若 `inviteData` 为空则再次调用
- **请求参数**：
  - `MallID`(Number, 商场 ID)
- **关键字段**：`ID`、`ActivityType`、`ItSelf`、`ShareContent`
- **业务用途**：拉取邀新活动基础配置，用于组装分享路径与小程序码（与 `GetInvitingActivityByOnLine` 区别在于此接口不返回 `FriendShareContent` 等落地页配置）。

---

## api/invite/Invite/GetInvitedHistory
- **调用文件**：`views/content/invitereward/inviterecord/index.js`
- **调用方法**：`getInvitedHistory`
- **所属模块**：邀请有礼 - 邀请记录
- **触发时机**：邀请记录页 `onLoad` 时调用；上拉触底 `loadMore` 分页加载
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `UID`(String, 用户 UID)
  - `pageIndex`(Number, 页码)
  - `pageSize`(Number, 每页 10 条)
- **关键字段**：`InviteCount`、`RewardCount`、`LimitCount`、`List`（含 `RewardStatus`、`InviteIndex`）
- **业务用途**：分页拉取已邀请好友列表，组装邀请序号与奖励状态；根据 `RewardCount` 与 `LimitCount` 判断是否达奖励上限，影响 UI 序号展示逻辑。

---

## api/invite/Invite/GetBeInviteRewardRecord
- **调用文件**：`views/content/invitereward/rewardlist/index.js`
- **调用方法**：`getBeInviteRewardRecord`
- **所属模块**：邀请有礼 - 被邀奖励记录
- **触发时机**：奖励列表页 `onLoad` 且 `typeIndex == '1'` 时调用；切换到「被邀请」tab 时调用；上拉加载更多
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `UID`(String, 用户 UID)
  - `pageIndex`(Number, 页码)
  - `pageSize`(Number, 每页 10 条)
  - `Type`(Number, 奖励类型筛选，可空)
- **关键字段**：列表项 `Type`、`RewardBonus`、`RewardTime`、`EnableTime`、`ExpiredTime`
- **业务用途**：分页拉取当前用户作为被邀请人获得的奖励记录，按类型（积分/券/抽奖/团购/满赠）展示不同图标与名称。

---

## api/invite/Invite/GetRewardRecord
- **调用文件**：`views/content/invitereward/rewardlist/index.js`
- **调用方法**：`getRewardRecord`
- **所属模块**：邀请有礼 - 邀请奖励记录
- **触发时机**：奖励列表页 `onLoad` 默认调用；切换到「邀请」tab 时调用；上拉加载更多
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `UID`(String, 用户 UID)
  - `pageIndex`(Number, 页码)
  - `pageSize`(Number, 每页 10 条)
  - `Type`(Number, 奖励类型筛选，可空)
- **关键字段**：列表项 `Type`、`RewardBonus`、`RewardTime`、`EnableTime`、`ExpiredTime`
- **业务用途**：分页拉取当前用户作为邀请人获得的奖励记录，与 `GetBeInviteRewardRecord` 结构一致，仅业务身份不同。

---

## api/invite/invite/WeChatInviteSuccess
- **调用文件**：`views/content/invitereward/poster/index.js`
- **调用方法**：`isAddedQw`
- **所属模块**：邀请有礼 - 企微添加状态
- **触发时机**：海报页 `onShow` 中，若 `utype == 2`（企微配置）且用户已登录时调用
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `InvitedUID`(String, 邀请人 UID)
- **关键字段**：`m`（成功为 1，失败时 `m == 999` 表示未加企微）
- **业务用途**：查询当前用户是否已添加邀请人的企微；已添加则跳转到奖励列表页，未添加则弹出企微二维码引导添加。

---

## api/invite/invite/GetActivityAndInvitedUser
- **调用文件**：`views/content/invitereward/poster/index.js`
- **调用方法**：`getInvitedUser`
- **所属模块**：邀请有礼 - 邀请人信息
- **触发时机**：海报页 `onShow` 时通过 `Promise.all` 调用
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `InvitedUID`(String, 邀请人 UID)
- **关键字段**：`Avatar`、`BusinessConfigId`
- **业务用途**：拉取邀请人信息与活动配置类型；`BusinessConfigId != 0` 表示企微配置（`utype = 2`），需走企微添加流程；否则为普通邀新（`utype = 1`）。

---

## api/custom/common/GetUserAndMallCard
- **调用文件**：`views/content/invitereward/index/index.js`、`views/content/invitereward/poster/index.js`
- **调用方法**：`getUserAndMallCard`
- **所属模块**：邀请有礼 - 用户会员卡状态
- **触发时机**：邀新首页 `onLoad` 时调用；海报页 `onShow` 中若已登录则调用
- **请求参数**：
  - `MallID`(Number, 商场 ID)
- **关键字段**：`TotalBonus`、`CardNo`
- **业务用途**：查询用户会员卡信息；首页据此判断是否已开卡（`isMember`），未开卡则隐藏分享菜单并跳转开卡页；海报页据此切换落地页文案（已开卡显示「立即邀新得奖励」）。

---

## api/home/Mall/Get
- **调用文件**：`views/content/invitereward/poster/index.js`
- **调用方法**：`getMallLogo`
- **所属模块**：邀请有礼 - 商场信息
- **触发时机**：海报页 `onShow` 时通过 `Promise.all` 调用
- **请求参数**：
  - `ID`(Number, 商场 ID)
- **关键字段**：`Name`
- **业务用途**：拉取商场名称，展示在邀新海报落地页中。

---

## a/liteapp/api/WxMiniAppCode/GetWxaShortCodeV2（URL 拼接，非 invokeAPI）
- **调用文件**：`views/content/invitereward/index/index.js`、`views/content/invitereward/inviterecord/index.js`、`views/content/invitereward/rewardlist/index.js`
- **调用方法**：海报数据组装时拼接
- **所属模块**：邀请有礼 - 小程序码生成
- **触发时机**：拉取活动配置成功后，组装 `posterdata.miniQrcode` 时拼接
- **请求参数**（URL query）：
  - `appId`(String, 小程序 appId)
  - `path`(String, 编码后的小程序内部路径，如 `/{mallId}/ivt/pst?uid={uid}&type={type}&ItSelf={itself}`)
  - `mallId`(Number, 商场 ID)
- **关键字段**：返回小程序码图片 URL
- **业务用途**：生成邀新海报中的小程序码图片 URL，用户扫码后跳转到邀新落地页；非 invokeAPI 调用，作为 `<image src>` 直接渲染。

---

## api/content/ServiceModule/GetDetail
- **调用文件**：`views/content/service/detail/index.js`
- **调用方法**：`getdata`
- **所属模块**：服务设施 - 详情
- **触发时机**：服务详情页 `onLoad` 时从 `options.id` 取出服务 ID 后调用
- **请求参数**：
  - `id`(Number, 服务设施 ID)
- **关键字段**：`DetailImage`、`RelatedServiceType`、`RelatedServiceContent`、`ServiceLineList`（含 `CallNum`）
- **业务用途**：拉取服务设施详情，包括详情图、关联服务内容（图或文字）、客服电话列表；组装电话号码字符串用于拨号弹层。

---

## api/content/ServiceModule/getlist
- **调用文件**：`views/content/service/list/index.js`
- **调用方法**：`getdata`
- **所属模块**：服务设施 - 列表
- **触发时机**：服务列表页 `onShow` 时调用
- **请求参数**：
  - `mallid`(Number, 商场 ID)
- **关键字段**：列表项 `ID`、`Title`、`TitleImage`
- **业务用途**：拉取商场服务设施列表，组装缩略图与跳转详情页 URL，展示在服务列表页。

---

## api/content/Common/GetMallServiceModules
- **调用文件**：`views/content/service/index/index.js`
- **调用方法**：`getList`
- **所属模块**：服务设施 - 业态分类
- **触发时机**：服务设施首页 `onShow` 时调用
- **请求参数**：
  - `MallID`(Number, 商场 ID)
- **关键字段**：列表项 `ItemID`、`Icon`
- **业务用途**：拉取商场服务设施业态分类列表（如洗手间、母婴室、客服台等），展示在左侧导航；默认选中第一个或 URL 参数指定的业态。

---

## api/content/Common/GetMallModuleItem
- **调用文件**：`views/content/service/index/index.js`
- **调用方法**：`gotoDetail`
- **所属模块**：服务设施 - 业态详情
- **触发时机**：服务设施首页 `getList` 拉取业态列表后默认调用第一个；用户点击左侧业态项时调用
- **请求参数**：
  - `MallID`(Number, 商场 ID)
  - `ItemID`(Number, 业态 ID)
- **关键字段**：`BlockModels`（含 `FloorItems`）、`LocationItems`（含 `FloorID`、`BlockID`、`ShopID`、`Facility`、`IsHasLocationInfo`）、`ServiceLineItems`、`IsUseFloor`、`IsUseBlock`、`Photo`、`Icon`、`RelatedServiceType`、`RelatedServiceContent`
- **业务用途**：拉取指定业态下的楼层、街区、设施位置详情；组装电话号码字符串、地图跳转 URL；根据 `IsUseFloor`/`IsUseBlock` 决定楼层与街区的展示逻辑。

---

## 辅助文件说明
- **`components/mc-countdown/`**：倒计时组件，纯前端逻辑（`setTimeout` 递减），无后端接口调用。
- **`components/custom-adver/`**：推荐位组件，调用 `Recommend/GetRecommend`。
- **`rent/leaseOrderList/index.js`** 中的 `gotoPayRent`、`gotoPayPage`、`showQrcode`：仅做 URL 跳转，无接口调用。
- **`rent/index/index.js`** 中的 `goRent`、`goReturn`：仅做开卡校验与页面跳转，无直接接口调用（`_gotoOBCsync` 已在接口清单中）。
- **`invitereward/poster/index.js`** 中的 `checkIfClearCacheNeeded`、`clearCache`：本地缓存逻辑，无接口调用。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
|------|---------|------|---------|
| 1 | api/custom/Lease/LeaseConfig | 物品租借 - 配置 | rent/agreement/agreement.js、rent/leaseOrderList/index.js |
| 2 | api/custom/Lease/LeaseItemsConfig | 物品租借 - 列表配置 | rent/lease/index.js |
| 3 | api/custom/Lease/LeaseItems | 物品租借 - 列表 | rent/lease/index.js |
| 4 | api/custom/Lease/GetLeaseItemInfo | 物品租借 - 物品详情 | rent/leaseOrderList/index.js、rent/payment/index.js |
| 5 | api/custom/Lease/GetLeaseItemInfoWithLimit | 物品租借 - 预约校验 | rent/lease/index.js |
| 6 | api/custom/Lease/BookLease | 物品租借 - 预约下单 | rent/lease/index.js |
| 7 | api/custom/Lease/LeaseOrders | 物品租借 - 订单列表 | rent/leaseOrderList/index.js |
| 8 | api/custom/Lease/GetLeaseOrderStatus | 物品租借 - 订单状态 | rent/leaseOrderList/index.js |
| 9 | api/custom/Lease/CancelUFOrder | 物品租借 - 取消使用费订单 | rent/leaseOrderList/index.js |
| 10 | api/custom/Lease/cancelOrder | 物品租借 - 取消订单 | rent/leaseOrderList/index.js |
| 11 | api/custom/Lease/GetPayLeaseItemInfo | 物品租借 - 支付确认 | rent/payment/index.js |
| 12 | api/custom/Lease/PayUseFee | 物品租借 - 支付使用费 | rent/payment/index.js |
| 13 | api/custom/Lease/LeaseResult | 物品租借 - 结果页 | rent/payresult/index.js、rent/ReserveResult/index.js、rent/PaymentResult/index.js |
| 14 | api/user/mallcardsetting/GetForMember | 物品租借 - 开卡校验 | rent/index/index.js |
| 15 | api/content/Recommend/GetRecommend | 推荐位 | rent/payresult/index.js、rent/PaymentResult/index.js、components/custom-adver/index.js |
| 16 | api/invite/invite/AuthApply | 邀新 - 订阅授权 | invitereward/index/index.js、invitereward/inviterecord/index.js、invitereward/rewardlist/index.js |
| 17 | api/invite/Invite/GetInvitingActivityByOnLine | 邀新 - 活动配置（在线） | invitereward/index/index.js、invitereward/poster/index.js |
| 18 | api/invite/Invite/GetInvitingActivity | 邀新 - 活动配置 | invitereward/inviterecord/index.js、invitereward/rewardlist/index.js |
| 19 | api/invite/Invite/GetInvitedHistory | 邀新 - 邀请记录 | invitereward/inviterecord/index.js |
| 20 | api/invite/Invite/GetBeInviteRewardRecord | 邀新 - 被邀奖励 | invitereward/rewardlist/index.js |
| 21 | api/invite/Invite/GetRewardRecord | 邀新 - 邀请奖励 | invitereward/rewardlist/index.js |
| 22 | api/invite/invite/WeChatInviteSuccess | 邀新 - 企微添加状态 | invitereward/poster/index.js |
| 23 | api/invite/invite/GetActivityAndInvitedUser | 邀新 - 邀请人信息 | invitereward/poster/index.js |
| 24 | api/custom/common/GetUserAndMallCard | 邀新 - 用户会员卡 | invitereward/index/index.js、invitereward/poster/index.js |
| 25 | api/home/Mall/Get | 邀新 - 商场信息 | invitereward/poster/index.js |
| 26 | a/liteapp/api/WxMiniAppCode/GetWxaShortCodeV2 | 邀新 - 小程序码（URL） | invitereward/index/index.js、invitereward/inviterecord/index.js、invitereward/rewardlist/index.js |
| 27 | api/content/ServiceModule/GetDetail | 服务设施 - 详情 | service/detail/index.js |
| 28 | api/content/ServiceModule/getlist | 服务设施 - 列表 | service/list/index.js |
| 29 | api/content/Common/GetMallServiceModules | 服务设施 - 业态分类 | service/index/index.js |
| 30 | api/content/Common/GetMallModuleItem | 服务设施 - 业态详情 | service/index/index.js |

---

## 关键业务流程串联

### 流程 1：物品租借 - 预约下单
1. 用户进入 `rent/index` 租借首页，勾选协议后点击「去租借」
2. 调用 `mallcardsetting/GetForMember` 校验开卡状态，已开卡跳转 `rent/lease`
3. `rent/lease` `onLoad` 调用 `LeaseItemsConfig` 拉取限购配置，调用 `LeaseItems` 拉取物品列表
4. 用户选中物品后点击「预约」→ 调用 `GetLeaseItemInfoWithLimit` 拉取详情与库存
5. 选好领取地点后点击「预约并支付押金」→ 调用 `BookLease` 下单
6. 返回 `PayOrderID` 则调起支付组件，否则跳转 `ReserveResult` 预约结果页
7. `ReserveResult` `onLoad` 调用 `LeaseResult` 拉取订单状态，`Status == 6` 启动倒计时

### 流程 2：物品租借 - 归还支付使用费
1. 用户在 `rent/leaseOrderList` 订单列表中看到「待归还」订单
2. 点击「归还二维码」→ 定时器轮询 `GetLeaseOrderStatus`
3. `Status == 11`（已归还待支付）跳转 `rent/payment` 支付确认页
4. `rent/payment` `onLoad` 调用 `GetPayLeaseItemInfo` 拉取订单详情与积分抵扣信息
5. 用户切换积分抵扣开关或滑动调整积分 → `handlePrice` 本地计算金额
6. 点击「确认支付」→ 调用 `PayUseFee` 提交支付订单
7. 返回 `PayOrderID` 跳转支付页；支付完成后跳转 `rent/payresult` 结果页
8. `rent/payresult` `onLoad` 调用 `LeaseResult` 拉取结果，`Status == 7` 启动提货倒计时
9. `onShow` 调用 `Recommend/GetRecommend` 拉取底部推荐位

### 流程 3：物品租借 - 取消订单
1. 用户在订单列表点击「取消订单」→ 弹窗确认
2. 根据订单类型调用 `CancelUFOrder`（含使用费）或 `cancelOrder`（普通订单）
3. 成功后重置分页，调用 `LeaseOrders` 刷新列表

### 流程 4：邀请有礼 - 邀请人流程
1. 用户进入 `invitereward/index` 邀新首页
2. `onLoad` 调用 `GetInvitingActivityByOnLine` 拉取活动配置，调用 `GetUserAndMallCard` 判断会员状态
3. 已开卡用户点击「分享」→ `AuthApply` 弹订阅授权后调用 `invite/AuthApply` 同步后端
4. 用户分享小程序卡片到微信好友 → 被邀请人打开 `invitereward/poster` 海报页
5. 海报页 `onShow` 通过 `Promise.all` 调用 `GetActivityAndInvitedUser`（邀请人信息）、`GetInvitingActivityByOnLine`（落地页配置）、`Mall/Get`（商场名称）
6. 已登录用户调用 `GetUserAndMallCard` 判断是否会员，切换落地页文案
7. 若 `utype == 2`（企微配置）调用 `WeChatInviteSuccess` 查询是否已加企微，未加则弹出企微二维码

### 流程 5：邀请有礼 - 奖励记录
1. 用户从邀新首页点击「邀请记录」→ `invitereward/inviterecord`
2. `onLoad` 调用 `GetInvitedHistory` 分页拉取已邀请好友，调用 `GetInvitingActivity` 拉取活动配置用于分享
3. 用户点击「奖励记录」→ `invitereward/rewardlist`
4. `onLoad` 默认调用 `GetRewardRecord`（邀请奖励）；切换到「被邀请」tab 调用 `GetBeInviteRewardRecord`
5. 上拉触底分页加载更多
6. 点击奖励项跳转到对应业务页（积分明细/抽奖/券/团购/满赠）

### 流程 6：服务设施查询
1. 用户进入 `service/index` 服务设施首页
2. `onShow` 调用 `Common/GetMallServiceModules` 拉取业态分类列表
3. 默认选中第一个业态，调用 `Common/GetMallModuleItem` 拉取业态详情
4. 用户点击左侧业态项 → 再次调用 `GetMallModuleItem` 切换详情
5. 用户点击街区/楼层 → 本地过滤数据展示
6. 用户点击「查看地图」→ 跳转到地图页（URL 拼接，无接口调用）
7. 用户从其他入口（如消费助手推送的公共设施卡片）进入 `service/detail` 详情页
8. `onLoad` 调用 `ServiceModule/GetDetail` 拉取详情
9. 用户点击「拨打电话」→ 弹窗展示 `ServiceLineList` 中的电话号码
