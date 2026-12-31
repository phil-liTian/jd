# 优惠券模块（views/coupon）接口调用清单

> 本文档沉淀 `views/coupon` 目录下各业务页面调用的后端接口清单。每个接口独立成段，便于 Dify 切片检索。

## 模块概览
优惠券模块共 3 个子目录：
- `mycoupon/` 我的优惠券：包含 7 个页面（券列表、详情、领取、转赠、历史券、小票券领取、批量领取结果）
- `utils/` 工具：`CUtil.js`（券相关常量与工具方法）、`rpx2px.js`（单位换算），无后端接口调用
- `certificationKit/` 电子印章 SDK：第三方压缩版 `ckit-min.js`、`echoss-lite-min.js`、`template-min.js`，无业务接口调用

7 个 mycoupon 页面均调用后端接口。

## API 根路径约定
- `CUtil.apiDomain` → `{domain}a/coupon/API`，优惠券主域名，用于券详情、核销、转赠、商户查询等
- `CUtil.apicatDomain` → `{domain}a/catcoupon/API`，分类券域名，用于批量领取前校验与结果查询
- `CUtil.mDomain` → `{domain}a/coupon`，券页面路径，亦用于「最近获取的券规则列表」接口
- `CUtil.siteDomain_Content_API` → `api/content/`，推荐位域名
- `CUtil.echossApi` → `{domain}api/echoss`，电子印章配置接口
- `{domain}api/home/` → 小票二维码详情查询
- `{domain}api/couponcodeexport/` → 券码兑换（手动添加券）

---

## donation/getByNo
- **调用文件**：`views/coupon/mycoupon/couponReceive.js`
- **调用方法**：`donationGet`
- **所属模块**：券转赠领取页
- **触发时机**：`onLoad` 页面加载时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `DonationNo`(string, 转赠编号，从页面参数 donationno 获取)
- **关键字段**：`MallLogo`、`BestowLogo`、`DonationCouponInfo`、`DonationCouponInfo.Type`
- **业务用途**：获取券转赠详情，处理转赠人 logo、受赠人 logo 与券信息（券类型、商户 logo、右侧描述），用于页面渲染。

---

## donation/Receive
- **调用文件**：`views/coupon/mycoupon/couponReceive.js`
- **调用方法**：`receive`
- **所属模块**：券转赠领取页
- **触发时机**：`donationReceive` 用户点击领取按钮且已登录时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `DonationNo`(string, 转赠编号)
- **关键字段**：`m`（业务状态码）
- **业务用途**：领取转赠券。成功后 Toast 提示并跳转到我的优惠券首页；失败时根据 `m` 码（7507 已被领取、7508 数据处理中、7509 不支持转赠、7510 转赠次数上限、616 已使用、617 已过期、7004 状态异常）展示对应错误弹窗。

---

## mycoupon/GetDetailByID
- **调用文件**：`views/coupon/mycoupon/details.js`
- **调用方法**：`getDetail`、`GetItem`
- **所属模块**：券详情页
- **触发时机**：`getDetail` 在 `onShow`、`_pullRefresh`、核销成功回调、电子印章使用成功回调、绑定手机号关闭回调中触发；`GetItem` 由 `openGetTimer` 启动的 1 秒定时器轮询调用
- **请求参数**：
  - `CouponID`(string, 券ID)
  - `UserID`(string, 用户ID)
  - `MallID`(string, 商场ID)
  - `DataType`(int, 数据来源标识，options.dataType 存在时传 1)
- **关键字段**：`ShowType`、`VCode`、`SplitVCode`、`TypeID`、`PlatformType`、`UseState`、`State`、`ServerTime`、`EnableTime`、`PartTimeList`、`DPTList`、`PartTime`、`Verification`、`MallLogo`、`imgUrl`、`IsPwdForVerify`、`IsUseDist`、`IsAllApplyBusiness`、`ApplyChannelList`、`Remark1`、`Remark2`、`Desc`、`UseDesc`、`ConsumerHotline`、`EntranceVoucherInfo`、`Name`
- **业务用途**：获取券详情。处理券码图片（二维码/条形码）、券类型图标、可用时间段、商户 logo、备用字段、电子印章适用性、距离限制核销等。`getDetail` 用于初始化与刷新；`GetItem` 用于轮询券状态变化（使用状态、生效时间、可用时段），状态变化时刷新页面并通知上一页。

---

## CouponCheck/CheckUseDist
- **调用文件**：`views/coupon/mycoupon/details.js`
- **调用方法**：`limitUseByLocationCheck`
- **所属模块**：券详情页
- **触发时机**：`getDetail` 返回 `IsUseDist=true` 时调用 `limitUseByLocation`，获取定位成功后调用此接口
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Loc`(object, 定位信息)
    - `Longitude`(number, 经度)
    - `Latitude`(number, 纬度)
  - `CouponIDList`(array, 券ID列表)
- **关键字段**：`CheckUseDistList[0].CheckOK`
- **业务用途**：基于用户地理位置校验券是否可在当前距离核销。`CheckOK=true` 显示「距离校验通过」、`false` 显示「距离校验不通过」蒙层；未授权定位或定位失败时显示「未授权获取地理位置」蒙层。

---

## mycoupon/GetShopByCouponID
- **调用文件**：`views/coupon/mycoupon/details.js`
- **调用方法**：`GetShop`
- **所属模块**：券详情页
- **触发时机**：`getDetail` 返回 `Verification=2或3` 时调用
- **请求参数**：
  - `couponID`(string, 券ID，URL Query 传参)
  - `MallID`(string, 商场ID，URL Query 传参)
  - `DataType`(int, URL Query 传参，存在 dataType 时为 1)
- **关键字段**：`MallID`、`ShopList`、`ShopList.ShopID`、`ShopList.ShopName`、`ShopList.Logo`
- **业务用途**：根据券 ID 查询适用商户列表。处理商户分组（按商场分组、首项默认展开）、商户 logo、商户列表展开/收起按钮的显示逻辑。无商户数据时使用默认 logo。

---

## mycoupon/PasswordVerification
- **调用文件**：`views/coupon/mycoupon/details.js`
- **调用方法**：`PwdForVerify`
- **所属模块**：券详情页
- **触发时机**：用户输入口令并点击核销确认按钮时调用
- **请求参数**：
  - `vcode`(string, 券码，去除空白字符)
  - `pwd`(string, 用户输入的核销口令)
  - `mallID`(string, 商场ID)
  - `ChangeChannel`(int, 数据来源，固定 3 微信)
- **关键字段**：`m`（业务状态码）
- **业务用途**：口令核销券。成功时显示「核销成功」蒙层并刷新券详情；失败时根据 `m` 码（29 未登录跳转登录、634 口令核销功能已关闭、其他业务错误）展示失败原因蒙层。

---

## Mall/GetHasPasswordForVerify
- **调用文件**：`views/coupon/mycoupon/details.js`
- **调用方法**：`GetMallHasPasswordForVerify`
- **所属模块**：券详情页
- **触发时机**：`getDetail` 返回 `IsPwdForVerify=true` 且券为待使用状态时调用
- **请求参数**：
  - `mallID`(string, 商场ID，URL Query 传参)
- **关键字段**：`d`（bool，是否启用口令核销）
- **业务用途**：查询商场是否启用口令核销功能。若商场关闭则强制 `IsPwdForVerify=false`，避免显示口令核销按钮。

---

## mycoupon/CheckMobileAuth
- **调用文件**：`views/coupon/mycoupon/details.js`
- **调用方法**：`CheckMobileAuth`
- **所属模块**：券详情页
- **触发时机**：`getDetail` 返回券为待使用状态时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`d`（bool，是否已绑定手机号）
- **业务用途**：校验用户是否已通过手机号验证。`true` 设置 `IsAuth=2`，若券支持电子印章且为待使用状态则初始化电子印章；`false` 设置 `IsAuth=1`，点击核销时跳转绑定手机号页面。

---

## Echoss/EchossConfig/v1/GetMallEchossConfig
- **调用文件**：`views/coupon/mycoupon/details.js`
- **调用方法**：`initCkit`
- **所属模块**：券详情页
- **触发时机**：`CheckMobileAuth` 返回已绑定手机号、券 `isEchoss=true` 且为待使用状态时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`IsOpen`、`LicenseID`
- **业务用途**：查询商场电子印章配置。`IsOpen=true` 且 `LicenseID` 存在时调用 `callCkitPage` 启动电子印章认证页；否则将券的 `isEchoss` 置为 false。请求方法为 GET，且不携带请求头（`noHeader: true`）。

---

## mycoupon/ElectronicSealUse
- **调用文件**：`views/coupon/mycoupon/details.js`
- **调用方法**：`electronicSealUse`
- **所属模块**：券详情页
- **触发时机**：电子印章认证成功回调 `template.certSuccess` 中传递 token 后调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `LicenseID`(string, 电子印章许可证ID)
  - `Token`(string, 认证 token)
  - `UserID`(string, 用户ID)
  - `Service`(string, 服务类型，固定 '101')
  - `ServiceNode`(string, 服务节点，固定 '1001')
  - `IsAllSuccess`(bool, 固定 true)
  - `DataSource`(int, 数据来源，固定 3 微信)
  - `UseInfoList`(array, 使用信息列表)
    - `VCode`(string, 券码，去除空白字符)
- **关键字段**：`m`（业务状态码）
- **业务用途**：电子印章核销券。成功时显示「核销成功」蒙层并刷新券详情；失败时显示失败原因蒙层，支持二次印章。

---

## donation/create
- **调用文件**：`views/coupon/mycoupon/details.js`
- **调用方法**：`donationCreate`
- **所属模块**：券详情页
- **触发时机**：用户点击「复制链接」或「发送给朋友」且 `donationNo` 为空时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `CouponID`(string, 券ID)
- **关键字段**：`DonationNo`
- **业务用途**：创建券转赠链接。成功后生成转赠 URL 与小程序内跳转路径，触发回调（复制链接或显示分享面板）并通知上一页刷新。

---

## MyCoupon/CheckRecieveALLCatCoupon
- **调用文件**：`views/coupon/mycoupon/getCouponList.js`
- **调用方法**：`handleReceiveAll`
- **所属模块**：批量领券页
- **触发时机**：用户点击「全部领取」按钮时调用（500ms 节流）
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ID`(string, 批次ID，从页面参数 id 获取)
  - `GUID`(string, 批次GUID，从页面参数 guid 获取)
- **关键字段**：`CodeType`、`CodeMsg`
- **业务用途**：校验批量领券前置条件。根据 `CodeType`（1 正常跳转、2/3 会员限制需开卡、4 提示、5 领取其他）展示对应弹窗或跳转到批量领券结果页。

---

## mycoupon/ReceiveCouponList
- **调用文件**：`views/coupon/mycoupon/getCouponList.js`
- **调用方法**：`getListData`
- **所属模块**：批量领券页
- **触发时机**：`onShow` 页面显示时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ID`(string, 批次ID)
  - `GUID`(string, 批次GUID)
- **关键字段**：`RefCouponRecordList`、`RefCouponRecordList.PICMID`、`RefCouponRecordList.PutCount`、`RefCouponRecordList.WXReceiveStateDesc`、`RefCouponRecordList.IsReceivedSuccess`
- **业务用途**：查询当前批次可领取的券列表。按 `PICMID` 去重并累加 `PutCount`，组装券组件数据用于 UI 展示。无数据时显示「优惠券已被领取」提示。

---

## Recommend/GetRecommend
- **调用文件**：`views/coupon/mycoupon/getCouponListResult.js`
- **调用方法**：`recommend`
- **所属模块**：批量领券结果页
- **触发时机**：`getListData` 成功返回后调用
- **请求参数**：
  - `RefID`(string, 关联ID，即批次ID)
  - `MallID`(string, 商场ID)
  - `ModuleID`(int, 固定 4)
  - `SubModuleID`(int, 固定 41)
  - `AppId`(string, 小程序AppId)
- **关键字段**：`Photo`、`ResUrl`
- **业务用途**：查询领券结果页底部推荐位广告素材。返回数据后格式化图片并展示，点击跳转 `ResUrl`。

---

## MyCoupon/GetUserForOpen
- **调用文件**：`views/coupon/mycoupon/getCouponListResult.js`
- **调用方法**：`getUserForOpen`
- **所属模块**：批量领券结果页
- **触发时机**：`onShow` 已登录时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`CardNo`、`NickName`、`Mobile`、`UID`
- **业务用途**：获取当前用户的会员卡信息（卡号、昵称、手机号、UID），用于后续 `ReceiveAllCouponResult` 接口入参。失败时显示「暂无数据」与错误信息。

---

## MyCoupon/ReceiveAllCouponResult
- **调用文件**：`views/coupon/mycoupon/getCouponListResult.js`
- **调用方法**：`getListData`
- **所属模块**：批量领券结果页
- **触发时机**：`getUserForOpen` 成功返回后调用
- **请求参数**：
  - `CardNumber`(string, 会员卡号)
  - `NickName`(string, 会员昵称)
  - `PhoneNumber`(string, 会员手机号)
  - `GUID`(string, 批次GUID)
  - `ID`(string, 批次ID)
  - `MallID`(string, 商场ID)
  - `UserID`(string, 用户UID)
- **关键字段**：`SuccessList`、`FaileList`、`Type`、`DescID`、`LogoList`
- **业务用途**：执行批量领券并返回成功/失败列表。对成功/失败列表分别处理券类型图标、状态文案、商户 logo，分别渲染到「领取成功」与「领取失败」区域。失败时根据 `m` 码（3/613 服务器错误、669 已被领取、625 已发完）展示对应提示。

---

## mycoupon/GetAboutToExpireCoupon
- **调用文件**：`views/coupon/mycoupon/index.js`
- **调用方法**：`GetAboutToExpireCoupon`
- **所属模块**：我的券首页
- **触发时机**：`Controllers` 中券类型为「所有券」(type=0) 且状态为「可用券」(UseState=1) 时调用
- **请求参数**：
  - `PageSize`(int, 固定 999)
  - `PageType`(int, 固定 2)
  - `PageIndex`(int, 固定 1)
  - `MallID`(string, 商场ID)
  - `Keyword`(string, 搜索关键字)
- **关键字段**：`CouponID`、`Type`、`PlatformType`、`LogoList`、`ReduceMoney`、`DiscountAmount`、`InsteadMoney`、`InsteadTime`、`Verification`、`JoinShopList`
- **业务用途**：查询即将过期的可用券列表，置顶展示在可用券列表前。处理券类型图标、商户 logo、右侧描述（代金/折扣/停车金额），标记 `toExpire=true` 后追加到可用券列表，并继续调用 `GetAboutCoupon` 拉取非即将过期券。

---

## mycoupon/GetAboutCoupon
- **调用文件**：`views/coupon/mycoupon/index.js`
- **调用方法**：`GetNotAboutToExpireCoupon`
- **所属模块**：我的券首页
- **触发时机**：`GetAboutToExpireCoupon` 成功回调后调用；或在 `Controllers` 中分页加载可用券时调用
- **请求参数**：
  - `PageType`(int, 固定 2)
  - `PageIndex`(int, 当前页码)
  - `PageSize`(int, 每页数量，默认 10)
  - `MallID`(string, 商场ID)
  - `Keyword`(string, 搜索关键字)
- **关键字段**：`CouponID`、`Type`、`PlatformType`、`LogoList`、`ReduceMoney`、`DiscountAmount`、`InsteadMoney`、`InsteadTime`、`Verification`、`JoinShopList`
- **业务用途**：分页查询非即将过期的可用券列表，与即将过期券合并展示。处理逻辑同 `GetAboutToExpireCoupon`，并维护分页游标 `minID`、`pageIndex`，判断是否结束上拉加载。

---

## mycoupon/GetHistoryCoupon
- **调用文件**：`views/coupon/mycoupon/index.js`、`views/coupon/mycoupon/longAgo.js`
- **调用方法**：`GetHistoryCoupon`
- **所属模块**：我的券首页、历史券页
- **触发时机**：`index.js` 在 `Controllers` 中券类型为「所有券」(type=0) 且状态为「历史券」(UseState=3) 时调用，及分页加载历史券时；`longAgo.js` 在 `Controllers` 中分页加载历史券时调用
- **请求参数**：
  - `PageSize`(int, 每页数量，默认 10)
  - `PageType`(int, 固定 2)
  - `PageIndex`(int, 当前页码，`index.js` 为递增分页，`longAgo.js` 固定为 1)
  - `CouponTypeList`(array, 券类型过滤，type>0 时传 [type])
  - `MallID`(string, 商场ID)
  - `Keyword`(string, 搜索关键字，仅 `index.js` 传)
  - `SearchType`(int, 查询类型，`longAgo.js` 固定 4)
- **关键字段**：`CouponID`、`Type`、`PlatformType`、`LogoList`
- **业务用途**：分页查询历史券列表。处理券类型图标、商户 logo，维护分页游标 `minID`、`pageIndex`，判断是否结束上拉加载。`longAgo.js` 为历史券的早期实现，参数与 `index.js` 略有差异。

---

## mycoupon/GetCouponByType
- **调用文件**：`views/coupon/mycoupon/index.js`、`views/coupon/mycoupon/longAgo.js`
- **调用方法**：`GetCouponByType`
- **所属模块**：我的券首页、历史券页
- **触发时机**：`Controllers` 中券类型不为「所有券」(type>0) 时调用，及分页加载分类券时
- **请求参数**：
  - `PageType`(int, 固定 2)
  - `PageIndex`(int, 当前页码，`index.js` 为递增分页，`longAgo.js` 固定为 1)
  - `PageSize`(int, 每页数量，默认 10)
  - `CouponTypeList`(array, 券类型过滤，传 [type])
  - `SearchType`(int, 查询类型，`index.js` 为 UseState 即 1 可用或 3 历史，`longAgo.js` 固定 4)
  - `MallID`(string, 商场ID)
  - `Keyword`(string, 搜索关键字，仅 `index.js` 传)
- **关键字段**：`CouponID`、`Type`、`PlatformType`、`LogoList`、`ReduceMoney`、`DiscountAmount`、`InsteadMoney`、`InsteadTime`、`Verification`、`JoinShopList`
- **业务用途**：按券类型分页查询可用/历史券列表。`index.js` 根据 `UseState` 分别填充 `cuponbagList`（可用）或 `cuponbagListHis`（历史）；`longAgo.js` 仅填充 `cuponbagListHis`。处理逻辑同 `GetHistoryCoupon` 并额外计算右侧描述。

---

## api/couponcodeexport/codeexchange/exchange
- **调用文件**：`views/coupon/mycoupon/index.js`
- **调用方法**：`handleConfirmAdd`
- **所属模块**：我的券首页
- **触发时机**：用户在「添加券」弹窗中输入券码并点击「确认添加」时调用
- **请求参数**：
  - `Code`(string, 券码，去除「-」字符后的值)
  - `MallID`(string, 商场ID)
- **关键字段**：`bizCode`、`msg`、`data.couponRuleDetailDto`、`data.couponRuleDetailDto.CouponId`、`data.couponRuleDetailDto.Type`、`data.couponRuleDetailDto.PlatformType`
- **业务用途**：通过券码兑换券并加入用户卡包。`bizCode=1` 表示成功，将返回的券规则详情字段首字母转大写后处理券类型图标、商户 logo、右侧描述，标记 `isNew=true` 后置顶到可用券列表；失败时在弹窗中展示 `msg` 错误文案。

---

## api/MyCoupon/GetMyCouponLatestRuleList
- **调用文件**：`views/coupon/mycoupon/index.js`
- **调用方法**：`getCurrentCoupon`
- **所属模块**：我的券首页
- **触发时机**：`onShow` 页面显示时调用
- **请求参数**：
  - `mallID`(string, 商场ID)
  - `userId`(string, 用户ID，传空字符串)
  - `platformTypeList`(array, 平台类型列表，传空数组)
- **关键字段**：`Name`
- **业务用途**：获取最近可领取的券规则列表，用于展示「最新获取的券」区域。当券名称超过 20 字符时截断并追加「...」。

---

## api/home/SmallTicketQrCode/GetInfoByID
- **调用文件**：`views/coupon/mycoupon/ticketReceive.js`
- **调用方法**：`getDetail`
- **所属模块**：小票券领取页
- **触发时机**：`onShow` 页面显示时调用
- **请求参数**：
  - `ID`(string, 小票券ID，从页面参数 id 获取)
- **关键字段**：`Desc`、`UseDesc`、`Verification`、`ID`
- **业务用途**：根据 ID 查询小票二维码券详情，处理描述富文本与使用说明。若 `Verification=3` 则继续调用 `GetShop` 查询适用商户。失败时根据 `m` 码（0 数据不存在、638 已领取过）展示对应错误弹窗。

---

## mycoupon/GetShopByCVRID
- **调用文件**：`views/coupon/mycoupon/ticketReceive.js`
- **调用方法**：`GetShop`
- **所属模块**：小票券领取页
- **触发时机**：`getDetail` 返回 `Verification=3` 时调用
- **请求参数**：
  - `cvrID`(string, 小票券ID，URL Query 传参)
- **关键字段**：`MallID`、`ShopList`、`ShopList.ShopID`、`ShopList.ShopName`
- **业务用途**：根据小票券 ID 查询适用商户列表。处理商户分组（按商场分组、首项默认展开）与商户列表展开/收起按钮的显示逻辑。

---

## MyCoupon/GetCoupon
- **调用文件**：`views/coupon/mycoupon/ticketReceive.js`
- **调用方法**：`handleReceive`
- **所属模块**：小票券领取页
- **触发时机**：用户点击「立即领取」按钮时调用
- **请求参数**：
  - `ID`(string, 小票券ID)
  - `sendType`(string, 发放类型，从页面参数 type 获取)
  - `MallID`(string, 商场ID)
- **关键字段**：`d`（领取成功后的券ID）
- **业务用途**：领取小票券。成功后 Toast 提示并跳转到券详情页；失败时根据 `m` 码（636 今日已达上限、637 累计已达上限、638 已无库存）展示对应错误弹窗。

---

## 辅助文件说明
- **`views/coupon/utils/CUtil.js`**：券模块常量与工具方法。定义 `apiDomain`、`apicatDomain`、`mDomain`、`echossApi` 等域名常量；提供券类型图标映射 `GetCouponTypeIcon`、券类型名称 `GetCouponTypeName`、券领取结果文案 `GetCouponResult`、商户 logo 处理 `GetLogo`、右侧描述 `GetRightDesc`、备用字段 `GetRemarkList`、可用时间段 `GetUseTimeObj`、时间区间判断 `isTimeInRange` 等。无后端接口调用。
- **`views/coupon/utils/rpx2px.js`**：小程序 rpx 单位转 px 单位的工具，无后端接口调用。
- **`views/coupon/certificationKit/ckit-min.js`**、**`echoss-lite-min.js`**、**`template-min.js`**：第三方电子印章 SDK 压缩版，由 `details.js` 引入用于电子印章认证流程，无业务接口调用（接口由页面通过 `echossApi` 调用）。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
|------|---------|------|---------|
| 1 | donation/getByNo | 券转赠领取 | couponReceive.js |
| 2 | donation/Receive | 券转赠领取 | couponReceive.js |
| 3 | mycoupon/GetDetailByID | 券详情 | details.js |
| 4 | CouponCheck/CheckUseDist | 券详情 | details.js |
| 5 | mycoupon/GetShopByCouponID | 券详情 | details.js |
| 6 | mycoupon/PasswordVerification | 券详情 | details.js |
| 7 | Mall/GetHasPasswordForVerify | 券详情 | details.js |
| 8 | mycoupon/CheckMobileAuth | 券详情 | details.js |
| 9 | Echoss/EchossConfig/v1/GetMallEchossConfig | 券详情 | details.js |
| 10 | mycoupon/ElectronicSealUse | 券详情 | details.js |
| 11 | donation/create | 券详情 | details.js |
| 12 | MyCoupon/CheckRecieveALLCatCoupon | 批量领券 | getCouponList.js |
| 13 | mycoupon/ReceiveCouponList | 批量领券 | getCouponList.js |
| 14 | Recommend/GetRecommend | 批量领券结果 | getCouponListResult.js |
| 15 | MyCoupon/GetUserForOpen | 批量领券结果 | getCouponListResult.js |
| 16 | MyCoupon/ReceiveAllCouponResult | 批量领券结果 | getCouponListResult.js |
| 17 | mycoupon/GetAboutToExpireCoupon | 我的券首页 | index.js |
| 18 | mycoupon/GetAboutCoupon | 我的券首页 | index.js |
| 19 | mycoupon/GetHistoryCoupon | 我的券首页/历史券 | index.js、longAgo.js |
| 20 | mycoupon/GetCouponByType | 我的券首页/历史券 | index.js、longAgo.js |
| 21 | api/couponcodeexport/codeexchange/exchange | 我的券首页 | index.js |
| 22 | api/MyCoupon/GetMyCouponLatestRuleList | 我的券首页 | index.js |
| 23 | api/home/SmallTicketQrCode/GetInfoByID | 小票券领取 | ticketReceive.js |
| 24 | mycoupon/GetShopByCVRID | 小票券领取 | ticketReceive.js |
| 25 | MyCoupon/GetCoupon | 小票券领取 | ticketReceive.js |

---

## 关键业务流程串联
### 流程1：券转赠领取
1. 用户从分享链接进入 `couponReceive` 页面，`onLoad` 调用 `donation/getByNo` 拉取转赠详情
2. 用户点击领取按钮，未登录则跳转授权页，已登录则调用 `donation/Receive`
3. 领取成功跳转我的券首页；失败根据错误码展示对应弹窗

### 流程2：券详情查看与核销
1. 用户从券列表进入 `details` 页面，`onShow` 调用 `mycoupon/GetDetailByID` 拉取券详情
2. 券为待使用状态时启动 1 秒定时器轮询 `GetDetailByID`，并并行调用 `mycoupon/CheckMobileAuth` 校验手机号
3. 券 `IsPwdForVerify=true` 时调用 `Mall/GetHasPasswordForVerify` 查询商场口令核销开关
4. 券 `IsUseDist=true` 时获取定位后调用 `CouponCheck/CheckUseDist` 校验距离
5. 券 `Verification=2或3` 时调用 `mycoupon/GetShopByCouponID` 查询适用商户
6. 用户点击核销按钮：若券支持电子印章且手机号已验证，调用 `Echoss/EchossConfig/v1/GetMallEchossConfig` 拉取电子印章配置，启动电子印章认证页
7. 电子印章认证成功后调用 `mycoupon/ElectronicSealUse` 完成核销；若使用口令核销，调用 `mycoupon/PasswordVerification` 完成核销
8. 核销成功后刷新券详情并通知上一页刷新

### 流程3：券转赠分享
1. 用户在券详情页点击「发送给朋友」或「复制链接」
2. 若 `donationNo` 为空，调用 `donation/create` 创建转赠链接
3. 创建成功后复制链接到剪贴板或显示分享面板，触发 `onShareAppMessage` 分享

### 流程4：批量领券
1. 用户进入 `getCouponList` 页面，`onShow` 调用 `mycoupon/ReceiveCouponList` 拉取可领券列表
2. 用户点击「全部领取」调用 `MyCoupon/CheckRecieveALLCatCoupon` 校验前置条件
3. 校验通过跳转到 `getCouponListResult` 页面，`onShow` 已登录则调用 `MyCoupon/GetUserForOpen` 获取会员卡信息
4. 获取会员卡信息后调用 `MyCoupon/ReceiveAllCouponResult` 执行批量领券，渲染成功/失败列表
5. 领券成功后调用 `Recommend/GetRecommend` 拉取底部推荐位

### 流程5：我的券列表浏览
1. 用户进入 `index` 页面，`onShow` 调用 `api/MyCoupon/GetMyCouponLatestRuleList` 拉取最新可领券规则
2. `Controllers` 根据券类型与状态分发：所有券+可用 → `GetAboutToExpireCoupon` 后接 `GetAboutCoupon`；所有券+历史 → `GetHistoryCoupon`；分类券 → `GetCouponByType`
3. 用户切换 Tab 或券类型时重新触发 `Controllers`
4. 用户点击「添加券」输入券码，调用 `api/couponcodeexport/codeexchange/exchange` 兑换并置顶到可用券列表

### 流程6：小票券领取
1. 用户进入 `ticketReceive` 页面，`onShow` 调用 `api/home/SmallTicketQrCode/GetInfoByID` 拉取小票券详情
2. `Verification=3` 时调用 `mycoupon/GetShopByCVRID` 查询适用商户
3. 用户点击「立即领取」调用 `MyCoupon/GetCoupon`，成功后跳转券详情页
