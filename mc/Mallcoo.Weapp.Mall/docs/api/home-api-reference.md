# home(首页及相关页面) 接口调用清单

> 本文档整理 `views/home/` 模块的后端接口调用情况。模块下共 5 个页面文件，其中 4 个含接口调用，1 个(`chooseMall`)无后端接口调用。`views/home/index/index.js` 首页自身仅直接调用 1 个接口(`GetMallSidebar`)，其余接口均通过通用装修页框架 `utils/page/initPageData.js`(由 `initPageData.setPage(this)` 挂载)在生命周期链路上触发。下列按接口路径合并去重后列出。

## 模块概览
- `index/index.js`：首页，直接调用 `GetMallSidebar`，并通过框架触发装修页配置、会员卡、活动/优惠/积分/长图等模块加载
- `Shop/FavouriteList.js`：收藏店铺列表，调用 `shop/GetFavouriteList`
- `mall/introduction/index.js`：商场简介，调用 `Mall/Get`
- `mall/about/index.js`：关于商场，调用 `Mall/Get`、`MallCardSetting/GetMallCardSettingAndMallConfig`、`Agreement/GetNewUserAgreementConfig`、`MemberPro/MemberProCheck`、`User/WxMinLoginOff`
- `chooseMall/index.js`：切换商场页面，无后端接口调用，商场列表来自 `getApp().globalData.mallInfoList`

## API 根路径约定
- `getApp().globalData.domain` → 主接口域名，拼接各业务模块接口路径
- `api.ApiRootUrl_Home` → `domain + 'api/home/'`，商场/收藏店铺相关
- `api.ApiRootUrl_User` → `domain + 'api/user/'`，会员卡/协议/用户相关
- `api.ApiRootUrl_LiteApp` → `domain + 'a/liteapp/api/'`，liteapp 通用接口
- `api.ApiRootUrl_Shopping` → `domain + 'api/shopping/'`，电商/分销
- `api.ApiRoutUrl_Msg2` → `domain + 'api/msg2/'`，消息中心 2.0
- 首页装修配置通过 `getData.getPageData` 封装拉取 `a/liteapp/api/lapp/gethomepage`，非直接 invokeAPI

## 页面接口触发说明
`views/home/index/index.js` 的关键方法与框架接口映射：
- `onLoad` → `initUrl()`、`loadPageData(getLeftMenuData)`：加载装修页配置，回调中按模块类型(PageAsse)分发子接口，最后调用 `getLeftMenuData`
- `onShow` → `getUserAndMallCard()`、`renderLoginTemps()`：登录态下拉取会员卡并渲染登录态模块
- `onReachBottom` → `reachBottom()`：上拉触底加载长图等分页内容
- `getLeftMenuData` → 直接 invokeAPI 调用 `GetMallSidebar`

---

## a/liteapp/api/lapp/GetMallSidebar
- **调用文件**：`views/home/index/index.js`
- **调用方法**：`getLeftMenuData`
- **所属模块**：首页侧边栏
- **触发时机**：`onLoad` 中 `loadPageData` 回调完成后调用
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`d`(侧边栏配置数据)
- **业务用途**：获取首页左侧导航菜单数据，目前回调仅 console.log，预留扩展。

---

## a/liteapp/api/lapp/gethomepage
- **调用文件**：`utils/page/getData.js`（由 `views/home/index/index.js` 的 `loadPageData` 触发）
- **调用方法**：`getPageData` → `getPageSource`
- **所属模块**：首页装修配置
- **触发时机**：`onLoad` 调用 `loadPageData()`，框架内调用 `getData.getPageData`
- **请求参数**：
  - `PageType`(int, 页面类型，首页传 1)
  - `Platform`(int, 平台标识，传 11)
  - `AppId`(string, 小程序 AppId)
  - `MallID`(string, 商场ID，框架内追加)
- **关键字段**：`d.Page.GlobalSetting`、`d.Page.DraftID`、`d.Page.PageSettingName`、`d.ExItemList`、`d.Page.BottomMenu`
- **业务用途**：拉取首页装修配置 JSON，解析 GlobalSetting(背景色/背景图/灰白主题)、PageId、PageTitle 及各装修模块(ExItemList)数据，按 PageAsse 类型映射模板并回调渲染。

---

## api/user/user/GetUserAndMallCard
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `getUserAndMallCard` 触发）
- **调用方法**：`getUserAndMallCard`
- **所属模块**：会员卡
- **触发时机**：`onShow`/`loadPageData` 回调中，用户已登录则调用
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`d.Avatar`、`d.NickName`、`d.Bonus`、`d.Gender`、`d.CardNo`、`d.CardPhoto`、`d.QrCode`、`d.BarCode`、`d.SyncErrCode`、`d.IsNotFillFieldForReCreateMallCard`、`d.SyncState`
- **业务用途**：获取当前用户信息与会员卡数据，写入 memberCenter(PageAsse=19)、userinfo、usercard 组件，生成二维码/条形码图片 URL，设置开卡失败状态与重新开卡标识。

---

## api/user/MallCard/Get
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `getMallCard` 触发）
- **调用方法**：`getMallCard`、`getMallCardNew`
- **所属模块**：会员卡码
- **触发时机**：用户点击展示二维码/条形码时调用，若 `RefreshTime > 0` 则按间隔定时刷新
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`d.BarCode`、`d.QrCode`、`d.VerificationCode`、`d.RefreshTime`
- **业务用途**：获取会员卡条形码/二维码原始值与刷新时间，拼接图片 URL 写入 memberCenter 或 codeJson 弹窗，按 RefreshTime 启动定时刷新。

---

## api/user/user/GetMallCard
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `refreshMember` 触发）
- **调用方法**：`refreshMember`
- **所属模块**：会员卡刷新
- **触发时机**：用户在首页触发"刷新会员卡"操作时调用，10 秒内只允许一次
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `ISRealBonus`(bool, 是否获取实时积分)
- **关键字段**：`d.CardTitle`、`d.Bonus`
- **业务用途**：刷新会员卡标题与积分，更新 PageAsse=101/102 模块的 UserInfo，并联动调用 `getUserAndMallCard(true)` 刷新完整会员信息。

---

## api/user/MallCard/ReCreateMallcard
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `reCreateMallcard` 触发）
- **调用方法**：`reCreateMallcard`
- **所属模块**：重新开卡
- **触发时机**：开卡异常后用户触发重新开卡流程时调用
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `GiftPackageType`(int, 礼包类型，传 1)
- **关键字段**：响应仅 console.log，无关键字段消费
- **业务用途**：触发后端重新创建会员卡任务，用于开卡失败后的恢复流程。

---

## api/hui/Promotion/GetList
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 装修模块 PageAsse=15 触发）
- **调用方法**：`getActivityList`
- **所属模块**：活动模块
- **触发时机**：首页装修配置中含活动模块(PageAsse=15)时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Type`(int, 类型，活动传 1)
  - `shopID`(null, 店铺ID)
  - `CategoryID`(int, 分类ID，传 -1)
  - `pageIndex`(int, 页码，传 1)
  - `pageSize`(int, 每页数量，取模块 ExhibitNum 或默认 2)
  - `orderField`(int, 排序字段，传 6)
  - `timeType`(int, 时间类型，传 0)
  - `isNeedSign`(null, 是否需要签到)
  - `dataType`(int, 数据类型，传 0)
- **关键字段**：`d.PromotionModelList`、`ID`、`Version`、`HeadImage`、`StartTime`、`EndTime`、`Avatars`
- **业务用途**：加载首页活动模块列表，按 Version 拼接活动详情链接(V2 走 detailV2)，格式化头图与时间区间，写入 PageAsse=15 模块的 activityList。

---

## api/hui/Promotion/GetList?_type=3
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 装修模块 PageAsse=16 触发）
- **调用方法**：`getPromotionList`
- **所属模块**：优惠模块
- **触发时机**：首页装修配置中含优惠模块(PageAsse=16)时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Type`(int, 类型，优惠传 2)
  - `pageIndex`(int, 页码，传 1)
  - `pageSize`(int, 每页数量，取模块 ExhibitNum 或默认 3)
  - `dataType`(int, 数据类型，传 0)
  - `orderField`(int, 排序字段，传 6)
  - `shopID`(null, 店铺ID)
  - `CategoryID`(int, 分类ID，传 -1)
  - `timeType`(int, 时间类型，传 0)
  - `isNeedSign`(null, 是否需要签到)
- **关键字段**：`d.PromotionModelList`、`ID`、`PhotoSmall`、`Photo`、`StartTime`、`EndTime`
- **业务用途**：加载首页优惠模块列表，拼接优惠详情链接，格式化主图(优先 PhotoSmall)与时间区间，写入 PageAsse=16 模块的 promotionList。

---

## api/gift/giftmanager/GetGiftInfoList
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 装修模块 PageAsse=17 触发）
- **调用方法**：`getGiftInfo`
- **所属模块**：积分/礼品模块
- **触发时机**：首页装修配置中含积分模块(PageAsse=17)时调用
- **请求参数**：
  - `mid`(string, 商场ID)
  - `pi`(int, 页码，传 1)
  - `ps`(int, 每页数量，取模块 ExhibitNum 或默认 3)
  - `cid`(int, 分类ID，传 0)
  - `bs`(string, 搜索关键字，传空)
- **关键字段**：`p`、`tn`、`iht`、`n`、`b`、`sc`、`id`、`PayType`、`PayMoney`、`OnlineTime`、`ExchangeStartTime`
- **业务用途**：加载首页积分兑换礼品列表，格式化礼品图片(有头图用 tn)、价格、库存，拼接礼品详情链接，判断是否未开始(IsBegin)，写入 PageAsse=17 模块的 giftList。

---

## api/content/article/GetList?_type=3
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 装修模块 PageAsse=20 触发）
- **调用方法**：`getLongImgData`、`reachBottom`
- **所属模块**：长图模块
- **触发时机**：首页装修配置中含长图模块(PageAsse=20)时初次加载，及 `onReachBottom` 触底时分页加载
- **请求参数**：
  - `mallid`(string, 商场ID)
  - `pi`(int, 页码，从 1 开始，触底时递增)
  - `ps`(int, 每页数量，传 10)
  - `cid`(int, 分类ID，取 longImgData.CategoryID)
  - `scid`(int, 子分类ID，取 longImgData.SubCategoryID)
- **关键字段**：`d.l`(文章列表)、长度判断是否到底
- **业务用途**：分页加载首页长图模块的文章列表，按图片宽高计算左右两列布局，触底加载至不足 10 条时停止。

---

## api/goldpark/Member/GetNewTip
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 渲染登录态模块时触发）
- **调用方法**：`getNewTip`
- **所属模块**：金币乐园提示
- **触发时机**：首页含 PageAsse=2 模块且已登录时，由 `renderLoginTemps` 触发
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`d`(新提示标识)
- **业务用途**：获取金币乐园相关的新消息提示红点状态，写入 PageAsse=2 模块的 showtipnew 字段。

---

## api/goldpark/Member/SetNewTip
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `setNewTip` 触发）
- **调用方法**：`setNewTip`
- **所属模块**：金币乐园提示
- **触发时机**：用户点击 PageAsse=2 模块且 showtipnew 为 true 时调用
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：无(回调为空)
- **业务用途**：标记金币乐园新提示已读，清掉红点。

---

## api/user/Coupon/GetMyCouponCount
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `getMyCouponCount` 触发）
- **调用方法**：`getMyCouponCount`
- **所属模块**：我的券包
- **触发时机**：首页含 PageAsse=19 或 PageAsse=2 模块且已登录时，由 `renderLoginTemps` 触发，hasReqCoupon 防重
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `SearchType`(int, 搜索类型，传 1)
- **关键字段**：`d`(可用券数量)
- **业务用途**：获取用户可用券数量，写入 memberCenter(PageAsse=19) 的 quanNum 与 PageAsse=2 的 CouponCount 字段。

---

## api/businesscircle/OfflineAccount/QueryUserAuthStatus
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `getQueryUserAuthStatus` 触发）
- **调用方法**：`getQueryUserAuthStatus`
- **所属模块**：商圈支付即积分
- **触发时机**：首页含 PageAsse=19 或 PageAsse=115 模块且已登录时，由 `renderLoginTemps` 触发
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `AppID`(string, 小程序 AppId)
  - `ChannelUserId`(string, 小程序 OpenID)
  - `OffLinePayChannel`(int, 离线支付渠道，传 2)
- **关键字段**：`d.AuthorizeState`
- **业务用途**：查询用户是否开通支付即积分授权，AuthorizeState=2 视为已授权，写入 PageAsse=19/115 的 IsAuthorized 字段，并联动调用 `getQueryUserPointCommitStatus` 与 `getWxMchInfo`。

---

## api/businesscircle/OfflineAccount/QueryUserPointCommitStatus
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `getQueryUserPointCommitStatus` 触发）
- **调用方法**：`getQueryUserPointCommitStatus`
- **所属模块**：商圈积分补录
- **触发时机**：`getQueryUserAuthStatus` 回调中 AuthorizeState=2 时调用
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `AppID`(string, 小程序 AppId)
  - `ChannelUserId`(string, 小程序 OpenID)
  - `OffLinePayChannel`(int, 离线支付渠道，传 5)
- **关键字段**：`d.IsHasPendingPoint`
- **业务用途**：查询用户是否有待补录积分，写入 PageAsse=19/115 的 IsHasPendingPoint 字段。

---

## api/businesscircle/mppay/GetWxMchInfo
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `getWxMchInfo` 触发）
- **调用方法**：`getWxMchInfo`
- **所属模块**：商圈商户号
- **触发时机**：`getQueryUserAuthStatus` 调用后联动触发
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`d.MchId`
- **业务用途**：获取微信商圈商户号，写入 PageAsse=19/115 的 wxmchid 字段，用于跳转商圈积分插件。

---

## api/user/WeixinMember/GetOpenCardStatus
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `getIsMember` 触发）
- **调用方法**：`getIsMember`
- **所属模块**：微信会员卡开卡状态
- **触发时机**：首页含 PageAsse=115 模块且已登录时，由 `renderLoginTemps` 触发
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `OpenID`(string, 用户 OpenID)
  - `UID`(string, 用户 UID)
- **关键字段**：`d.IsISVMemberNormal`
- **业务用途**：查询微信侧会员卡开卡状态，写入 PageAsse=115 的 IsISVMemberNormal 字段，决定是否拉起微信开卡组件。

---

## api/user/WeixinMember/GetConfig
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `getWxMemberConfig` 触发）
- **调用方法**：`getWxMemberConfig`
- **所属模块**：微信会员卡配置
- **触发时机**：首页含 PageAsse=115 模块且已登录时，由 `renderLoginTemps` 触发
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`d.MemberCardTemplateID`
- **业务用途**：获取微信会员卡模板 ID，写入 PageAsse=115 的 MemberCardTemplateID 字段，用于拉起微信开卡组件。

---

## api/user/user/GetNoticeFavoriteAndCheckinCount
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `getNoticeFavoriteAndCheckinCount` 触发）
- **调用方法**：`getNoticeFavoriteAndCheckinCount`
- **所属模块**：消息/关注/签到统计
- **触发时机**：首页含 PageAsse=101 模块且已登录时，由 `renderLoginTemps` 触发
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`d.IsOpenCheckin`、未读消息数、关注品牌数、签到次数
- **业务用途**：获取未读消息数、关注品牌数、签到次数及是否开启签到，写入 PageAsse=101 模块的 NoticeInfo 字段与全局 isOpenCheckIn。

---

## api/msg2/notifyMessage/getUnReadMessageCount
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `getUnreadMsg` 触发）
- **调用方法**：`getUnreadMsg`
- **所属模块**：消息中心 2.0
- **触发时机**：首页含 PageAsse=101 模块且已登录时，由 `renderLoginTemps` 触发
- **请求参数**：
  - `mallId`(string, 商场ID)
- **关键字段**：`d.count`
- **业务用途**：获取消息中心 2.0 未读消息数，写入 PageAsse=101 模块的 UnReadNoticeCount 字段。

---

## api/user/user/GetMemberGradeSetting
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `getMemberGradeSetting` 触发）
- **调用方法**：`getMemberGradeSetting`
- **所属模块**：会员升降级规则
- **触发时机**：首页含 PageAsse=102 模块且已登录时，由 `renderLoginTemps` 触发
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`d.IsCardAutoUpgrade`、`d.StrategyType`、`d.StrategyURL`
- **业务用途**：获取会员卡升降级规则，按 StrategyType 决定跳转链接(1 跳内置攻略页，2 跳自定义 URL)，写入 PageAsse=102 模块的 IsCardAutoUpgrade 与 radiersUrl。

---

## api/user/user/GetUserGiftPackage(GiftPackageType=1)
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `getUserGiftPackage` 触发）
- **调用方法**：`getUserGiftPackage`
- **所属模块**：新人礼包
- **触发时机**：首页含 PageAsse=102 模块且已登录时，由 `renderLoginTemps` 触发
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `GiftPackageType`(int, 礼包类型，传 1)
- **关键字段**：`d[].IsGet`、`d[].GiftPackageRefID`、`d[].GiftPackageID`
- **业务用途**：获取新人礼包列表，未领取的拼接活动详情链接，写入 PageAsse=102 模块的 giftList 字段。

---

## api/user/user/GetUserGiftPackage(GiftPackageType=2)
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `getUserGiftPackageForMemerInfo` 触发）
- **调用方法**：`getUserGiftPackageForMemerInfo`
- **所属模块**：完善资料礼包
- **触发时机**：首页含 PageAsse=102 模块且已登录时，由 `renderLoginTemps` 触发
- **请求参数**：
  - `MallId`(string, 商场ID)
  - `GiftPackageType`(int, 礼包类型，传 2)
- **关键字段**：`d[].IsGet`、`d[].GiftPackageRefID`、`d[].GiftPackageID`
- **业务用途**：获取完善个人资料礼包列表，未领取的拼接活动详情链接，写入 PageAsse=102 模块的 giftMemerberList 字段。

---

## a/vip/API/MemberPlus/Get
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `getMemberPlus` 触发）
- **调用方法**：`getMemberPlus`
- **所属模块**：付费会员
- **触发时机**：首页含 PageAsse=103 模块且已登录时，由 `renderLoginTemps` 触发
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`d.Icon`、`d.DescUrl`、`d.MemberPlusStatus`
- **业务用途**：获取付费会员信息，格式化图标与跳转链接，写入 PageAsse=103 模块的 MemberPlusInfo，并联动更新 PageAsse=101 的 SeniorMember 跳转链接。

---

## api/shopping/Distribution/Summary
- **调用文件**：`utils/page/initPageData.js`（由 `views/home/index/index.js` 的 `getDistribtutionSummary` 触发）
- **调用方法**：`getDistribtutionSummary`
- **所属模块**：电商分销
- **触发时机**：首页含 PageAsse=108 模块且已登录时，由 `renderLoginTemps` 触发
- **请求参数**：
  - `MallId`(string, 商场ID)
  - URL query `_mid`(string, 商场ID)
- **关键字段**：`d`(分销汇总数据)
- **业务用途**：获取电商分销汇总数据，拼接提现/分销收益/订单列表跳转链接，写入 PageAsse=108 模块的 distributionData 字段。

---

## api/home/shop/GetFavouriteList
- **调用文件**：`views/home/Shop/FavouriteList.js`
- **调用方法**：`getList`
- **所属模块**：收藏店铺
- **触发时机**：`onShow` 初始化后调用，`onReachBottom` 触底加载更多，`handleRefresh` 下拉刷新
- **请求参数**：
  - `mallid`(string, 商场ID)
  - `pageIndex`(int, 页码，从 1 开始，每次成功后递增)
  - `pageSize`(int, 每页数量，默认 10)
- **关键字段**：`d.HasMap`、`d.ShopList[].ID`、`ShopList[].Logo`、`ShopList[].SubCommercialTypeName`、`ShopList[].AddressExt`、`ShopList[].HasGroupon`、`ShopList[].HasActivity`、`ShopList[].HasPromotion`、`ShopList[].ShopMode`、`ShopList[].FloorID`
- **业务用途**：分页加载用户收藏的店铺列表，格式化店铺标签(团购/活动/优惠)、Logo、业态、地址，按 HasMap 与 ShopMode 决定是否展示地图入口，拼接店铺详情与地图跳转链接，写入 list 数据驱动渲染。

---

## api/home/Mall/Get
- **调用文件**：`views/home/mall/introduction/index.js`、`views/home/mall/about/index.js`
- **调用方法**：`getdata`(两个文件同名方法)
- **所属模块**：商场信息
- **触发时机**：两个页面的 `onLoad` 中调用
- **请求参数**：
  - `ID`(string, 商场ID)
- **关键字段**：`d.Logo`、`d.Telphone`、`d.Desc`
- **业务用途**：获取商场基本信息(Logo、电话、简介等)。introduction 页面用于渲染商场简介与电话弹窗；about 页面额外格式化 Logo 尺寸、拼接反馈页链接，写入 pageData。

---

## api/user/MallCardSetting/GetMallCardSettingAndMallConfig
- **调用文件**：`views/home/mall/about/index.js`
- **调用方法**：`getMallConfig`
- **所属模块**：商场配置
- **触发时机**：`onLoad` 中调用
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`d.IsUserAccountLogout`
- **业务用途**：获取商场会员卡设置与配置，判断是否允许用户账号注销，写入 isUserAccountLogout 字段控制注销按钮显示。

---

## api/user/Agreement/GetNewUserAgreementConfig
- **调用文件**：`views/home/mall/about/index.js`
- **调用方法**：`getAgreement`
- **所属模块**：用户协议
- **触发时机**：`onLoad` 中调用
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`d.IsOpenUserAgreement`、`d.Type`、`d.UserAgreement`(ID/AgreementShowType/AgreementName/PrivacyAgreementName/AgreementDiyContent)、`d.CustomUserAgreementList`
- **业务用途**：获取用户协议配置，按 AgreementShowType(0 标准/1 自定义内容/2 自定义列表)组装协议列表，写入 userAgreementList 用于 about 页协议入口渲染。

---

## a/liteapp/api/MemberPro/MemberProCheck
- **调用文件**：`views/home/mall/about/index.js`
- **调用方法**：`getpaymemberdata`
- **所属模块**：付费会员协议
- **触发时机**：`onLoad` 中调用
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`d.ShowAgreement`、`d.Name`
- **业务用途**：检查是否需要展示付费会员开通协议，ShowAgreement 为 true 时显示协议入口，Name 非空则拼接协议名称。

---

## a/liteapp/api/User/WxMinLoginOff
- **调用文件**：`views/home/mall/about/index.js`
- **调用方法**：`confirmdele`
- **所属模块**：账号注销
- **触发时机**：用户在注销确认弹窗中倒计时结束后点击确认时调用
- **请求参数**：
  - `UserID`(string, 用户 UID)
  - `OpenID`(string, 小程序 AppId)
  - `MiniOpenID`(string, 小程序 OpenID)
  - `MallID`(string, 商场ID)
- **关键字段**：`m`(操作结果标识，1 为成功)
- **业务用途**：提交小程序账号注销申请，成功后清除 Token/UID/OpenID/Mobile/UnionID 等 Cookie，写入用户签到状态为 0，并 reLaunch 跳转至用户中心页。

---

## 辅助文件说明
- **`views/home/chooseMall/index.js`**：切换商场页面，无后端接口调用。商场列表数据来自 `getApp().globalData.mallInfoList`，按用户地理位置(`common.getLocation`)计算距离排序后展示。关键方法：`onShow`(获取定位后调用 `getCategory` 排序商场列表)、`checkmenu`(切换城市分类)、`suggestJS`(本地搜索过滤)、`changeMall`(切换商场并 reLaunch 回首页)。
- **`views/home/index/index.js`**：首页页面文件，自身仅直接调用 `GetMallSidebar`，其余接口均由 `initPageData.setPage(this)` 挂载的框架方法触发。关键生命周期：`onLoad`(初始化并 loadPageData)、`onShow`(刷新会员卡与登录态模块)、`onReachBottom`(触底加载长图)、`onShareAppMessage`(分享)。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | a/liteapp/api/lapp/GetMallSidebar | 首页侧边栏 | home/index/index.js |
| 2 | a/liteapp/api/lapp/gethomepage | 首页装修配置 | home/index/index.js → getData.js |
| 3 | api/user/user/GetUserAndMallCard | 会员卡 | home/index/index.js → initPageData.js |
| 4 | api/user/MallCard/Get | 会员卡码 | home/index/index.js → initPageData.js |
| 5 | api/user/user/GetMallCard | 会员卡刷新 | home/index/index.js → initPageData.js |
| 6 | api/user/MallCard/ReCreateMallcard | 重新开卡 | home/index/index.js → initPageData.js |
| 7 | api/hui/Promotion/GetList | 活动模块 | home/index/index.js → initPageData.js |
| 8 | api/hui/Promotion/GetList?_type=3 | 优惠模块 | home/index/index.js → initPageData.js |
| 9 | api/gift/giftmanager/GetGiftInfoList | 积分/礼品模块 | home/index/index.js → initPageData.js |
| 10 | api/content/article/GetList?_type=3 | 长图模块 | home/index/index.js → initPageData.js |
| 11 | api/goldpark/Member/GetNewTip | 金币乐园提示 | home/index/index.js → initPageData.js |
| 12 | api/goldpark/Member/SetNewTip | 金币乐园提示已读 | home/index/index.js → initPageData.js |
| 13 | api/user/Coupon/GetMyCouponCount | 我的券包 | home/index/index.js → initPageData.js |
| 14 | api/businesscircle/OfflineAccount/QueryUserAuthStatus | 商圈支付即积分 | home/index/index.js → initPageData.js |
| 15 | api/businesscircle/OfflineAccount/QueryUserPointCommitStatus | 商圈积分补录 | home/index/index.js → initPageData.js |
| 16 | api/businesscircle/mppay/GetWxMchInfo | 商圈商户号 | home/index/index.js → initPageData.js |
| 17 | api/user/WeixinMember/GetOpenCardStatus | 微信会员卡开卡状态 | home/index/index.js → initPageData.js |
| 18 | api/user/WeixinMember/GetConfig | 微信会员卡配置 | home/index/index.js → initPageData.js |
| 19 | api/user/user/GetNoticeFavoriteAndCheckinCount | 消息/关注/签到统计 | home/index/index.js → initPageData.js |
| 20 | api/msg2/notifyMessage/getUnReadMessageCount | 消息中心 2.0 | home/index/index.js → initPageData.js |
| 21 | api/user/user/GetMemberGradeSetting | 会员升降级规则 | home/index/index.js → initPageData.js |
| 22 | api/user/user/GetUserGiftPackage(GiftPackageType=1) | 新人礼包 | home/index/index.js → initPageData.js |
| 23 | api/user/user/GetUserGiftPackage(GiftPackageType=2) | 完善资料礼包 | home/index/index.js → initPageData.js |
| 24 | a/vip/API/MemberPlus/Get | 付费会员 | home/index/index.js → initPageData.js |
| 25 | api/shopping/Distribution/Summary | 电商分销 | home/index/index.js → initPageData.js |
| 26 | api/home/shop/GetFavouriteList | 收藏店铺 | home/Shop/FavouriteList.js |
| 27 | api/home/Mall/Get | 商场信息 | home/mall/introduction/index.js、home/mall/about/index.js |
| 28 | api/user/MallCardSetting/GetMallCardSettingAndMallConfig | 商场配置 | home/mall/about/index.js |
| 29 | api/user/Agreement/GetNewUserAgreementConfig | 用户协议 | home/mall/about/index.js |
| 30 | a/liteapp/api/MemberPro/MemberProCheck | 付费会员协议 | home/mall/about/index.js |
| 31 | a/liteapp/api/User/WxMinLoginOff | 账号注销 | home/mall/about/index.js |

---

## 关键业务流程串联
### 首页加载流程
1. `onLoad` 设置 `loadPageData`(PageType=1, Platform=11, AppId) 并调用 `loadPageData(getLeftMenuData)`
2. 框架 `getData.getPageData` 拉取装修配置 `lapp/gethomepage`，回调中按模块类型(PageAsse)分发子接口
3. 已登录则 `getUserAndMallCard` 拉取会员卡、`renderLoginTemps` 渲染登录态模块
4. 遍历装修模块：活动(15)→Promotion/GetList(Type=1)、优惠(16)→Promotion/GetList?_type=3(Type=2)、积分(17)→GetGiftInfoList、长图(20)→article/GetList
5. `renderLoginTemps` 按模块类型触发：memberCenter(19/2)→GetMyCouponCount+QueryUserAuthStatus、商圈(115)→GetOpenCardStatus+GetConfig、消息(101)→GetNoticeFavoriteAndCheckinCount+getUnReadMessageCount、礼包(102)→GetMemberGradeSetting+GetUserGiftPackage×2、付费会员(103)→MemberPlus/Get、分销(108)→Distribution/Summary、金币乐园(2)→GetNewTip
6. `getLeftMenuData` 调用 `GetMallSidebar` 拉取侧边栏(预留)
7. `onReachBottom` 触发 `reachBottom` 加载长图分页内容

### 商场简介/关于流程
1. `onLoad` 调用 `getdata` 拉取 `Mall/Get` 商场基本信息
2. about 页额外调用 `getMallConfig`(商场配置)、`getAgreement`(用户协议)、`getpaymemberdata`(付费会员协议)
3. 用户在 about 页点击注销 → `deletap` 弹出倒计时确认 → `confirmdele` 调用 `WxMinLoginOff` 注销账号 → 清除 Cookie 并跳转用户中心

### 收藏店铺列表流程
1. `onShow` 初始化 list 与分页参数，调用 `getList` 拉取第一页
2. `onReachBottom` 触底加载下一页，pageIndex 递增
3. `handleRefresh` 下拉刷新重置 list 与 pageIndex 后重新拉取
