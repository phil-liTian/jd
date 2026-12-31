# 通用业务 (views/general) 接口调用清单

> 文档说明：本清单覆盖小程序 `views/general` 目录下所有业务页面的后端接口调用情况，按子模块组织，每条接口信息自包含完整，便于 Dify 切片检索。
> 数据来源：扫描 `views/general/**/*.js`，依据 `common.invokeAPI` / `api.*` 调用模式提取。

## 模块概览
- `dycouponland`（抖店团购券兑换详情）：1 个接口
- `goldLand`（金币乐园授权）：2 个接口
- `jdactivity`（京东联合活动用户信息）：1 个接口
- `liveRoomList`（直播间列表）：2 个接口
- `wxBusinessCircle`（微信商圈授权）：4 个接口
- `wecom/equity`（企微权益领取）：2 个接口
- `wecom/equityresult`（企微权益发放结果）：1 个接口（与 `wecom/equity` 共享 detail 接口）
- `wecom/code`（企微二维码）：无后端接口调用
- `liveRoomReplay`（直播回放播放页）：无后端接口调用
- `comingsoon`（敬请期待占位页）：无后端接口调用
- `byn`（必应鸟插件初始化页）：无后端接口调用
- `byn/byn-webview`（必应鸟 H5 webview 组件）：无后端接口调用

## API 根路径约定
- `ApiRootUrl_LiteApp` → `{domain}a/liteapp/api/`，LiteApp 通用业务（直播、商场信息）
- `ApiRootUrl_Home` → `{domain}api/home/`，商场配置
- `ApiRootUrl_User` → `{domain}api/user/`，用户与会员卡
- `ApiRootUrl_Content` → `{domain}api/content/`，内容推荐位
- `ApiRootUrl_Businesscircle` → `{domain}api/businesscircle/`，微信商圈
- `ApiRoutUrl_Enterprisewx` → `{domain}api/enterprisewx/`，企业微信权益
- 内联拼接：`getApp().globalData.domain + 'api/xxx/...'`，部分页面直接拼接域名

---

## api/dyshop/order/bindUserId
- **调用文件**：`views/general/dycouponland/index.js`
- **调用方法**：`getData(options)`
- **所属模块**：抖店团购券兑换详情
- **触发时机**：`onLoad` 生命周期，携带 `dyoid`、`oid`、`mname`、`uname` 参数进入页面后立即调用
- **请求参数**：
  - `dyOrderId`(Number, 抖店订单 ID，默认 0)
  - `mallId`(String, 商场 ID，取 `globalData.mallId`)
  - `orderId`(Number, 商场侧订单 ID，默认 0)
- **关键字段**：`bizCode`、`data`、`dyOrderId`、`canUseCount`、`dySkuName`、`dySkuId`、`name`、`orderCreateDate`、`endTime`
- **业务用途**：进入页面后通过抖店订单 ID 与商场订单 ID 查询团购券订单详情，将订单基本信息、可用团购数量、SKU 信息、商品名称、起止时间渲染为列表项展示，支持复制 SKU 名称、SKU ID、商品名称。`bizCode==1` 且 `data` 存在时正常渲染，否则 toast 提示请求失败。

---

## api/home/mall/get (LiteAppGetMall)
- **调用文件**：`views/general/goldLand/index.js`
- **调用方法**：`getMallCardSetting()`
- **所属模块**：金币乐园授权
- **触发时机**：`onLoad` 生命周期内自动调用；用户进入金币乐园授权页时获取目标商场信息
- **请求参数**：
  - `ID`(String, 商场 ID，取路由参数 `options.an`)
- **关键字段**：`Name`
- **业务用途**：根据路由传入的 `an`（目标商场 ID）获取商场名称，更新页面 `mallName` 用于授权页标题展示，与 `_gold_auth_{mallId}` cookie 配合判断用户在该商场的金币乐园授权状态。

---

## api/smartvend/userBind/getBindInfo
- **调用文件**：`views/general/goldLand/index.js`
- **调用方法**：`auth()`
- **所属模块**：金币乐园授权
- **触发时机**：用户点击授权按钮触发 `auth` 方法，前置判断未登录跳转登录、已授权跳转目标 URL，未授权时调用本接口完成绑定
- **请求参数**：
  - `dataSource`(String, 固定值 `'11'`，标识数据来源)
  - `mallId`(String, 当前商场 ID，`globalData.mallId`)
  - `targetMallId`(String, 目标商场 ID，即路由参数 `an`)
- **关键字段**：`m`、`d`、`d.data`、`d.msg`
- **业务用途**：用户主动授权时向 smartvend 服务登记当前商场到目标商场的绑定关系，`m==1` 且 `d.data` 存在时写入 `_gold_auth_{mallId}` cookie 记录已授权状态、切换按钮图片为已授权态；否则 toast 提示 `d.msg`。

---

## api/user/user/GetUserAndMallCard
- **调用文件**：`views/general/jdactivity/index.js`
- **调用方法**：`getUserInfo()`
- **所属模块**：京东联合活动用户信息
- **触发时机**：`onLoad` 生命周期调用；前置 `common.isLogin()` 判断，未登录直接 return
- **请求参数**：
  - `MallId`(String, 商场 ID，`globalData.mallId`)
- **关键字段**：`d`、`Avatar`、`NickName`、`Mobile`、`TotalBonus`、`TotalConsume`、`CardDegreedeBonus`、`IsBindCard`、`IsOpenCard`、`IsThirdCRM`、`SyncState`、`SyncErrCode`
- **业务用途**：进入京东联合活动页时拉取当前用户与会员卡信息，渲染头像、昵称、积分、卡片状态等。若 `Avatar` 为空填充默认头像，若不含 `http` 前缀则调用 `common.formatImgUrl` 格式化。

---

## api/content/Recommend/GetRecommend
- **调用文件**：`views/general/liveRoomList/liveRoomList.js`
- **调用方法**：`getRecommend()`
- **所属模块**：直播间列表
- **触发时机**：`onLoad` 调用一次；下拉刷新 `onPullDownRefresh` 中再次调用；`bannerImgLoad` 图片加载完成后才触发列表拉取
- **请求参数**：
  - `RefID`(String, 推荐位引用 ID，固定 `""`)
  - `MallID`(String, 商场 ID，`globalData.mallId`)
  - `ModuleID`(Number, 模块 ID，固定 `9`)
  - `SubModuleID`(Number, 子模块 ID，固定 `91`)
  - `AppId`(String, 小程序 AppId，`globalData.appId`)
- **关键字段**：`d`、`d.Photo`、`d.ResUrl`
- **业务用途**：拉取直播间列表页顶部推荐位封面图与跳转资源 URL。当 `res.d` 与 `res.d.Photo` 存在时，格式化 460×750 的封面图设置到 `coverImg`，并保存 `resUrl`；若返回无推荐位数据则降级调用 `getList()` 拉取直播列表。

---

## a/liteapp/api/LiveInfo/PageList
- **调用文件**：`views/general/liveRoomList/liveRoomList.js`
- **调用方法**：`getList()`
- **所属模块**：直播间列表
- **触发时机**：`onReachBottom` 上拉触底加载下一页；`getRecommend` 无推荐位时降级调用；`bannerImgLoad` 完成后触发首轮加载
- **请求参数**：
  - `MallID`(String, 商场 ID，`globalData.mallId`)
  - `PageIndex`(Number, 页码，从 1 开始，每次加载完成自增)
  - `PageSize`(Number, 单页条数，默认 `10`)
  - `AppId`(String, 小程序 AppId，`globalData.appId`)
- **关键字段**：`m`、`d`、`d.TotalCount`、`d.Data`、`RoomId`、`StartTime`、`liveUrl`、`Goods`、`Goods.Price`、`LiveSatus`、`LiveReplay`
- **业务用途**：分页拉取直播间列表，处理每条直播间的跳转 URL（拼接 `a/liteapp/{mallId}/live?roomId=`）、开播时间格式化、关联商品价格由分转元并千分位格式化。加载完成后按高度将直播卡片分流到左右两列瀑布流；当 `result.Data.length < pageSize` 时标记 `over` 与 `loadmsg='以上为全部'`。
- **轮询机制**：进入页面后通过 `live-player-plugin` 插件的 `getLiveStatus` 接口（非本接口）每分钟轮询直播状态（101 直播中 / 102 未开始 / 103 已结束 / 104 禁播 / 105 暂停 / 106 异常 / 107 已过期），更新 `LiveSatus` 字段。

---

## api/businesscircle/mppay/GetWxMchInfo
- **调用文件**：`views/general/wxBusinessCircle/wxBusinessCircle.js`
- **调用方法**：`getWxMchInfo(_successCallback, _errorCallback)`
- **所属模块**：微信商圈授权
- **触发时机**：`onLoad` 生命周期内版本检测通过后调用；用于获取商场是否已配置微信商圈商户号
- **请求参数**：
  - `MallId`(String, 商场 ID，`globalData.mallId`)
- **关键字段**：`d`、`d.MchId`
- **业务用途**：拉取当前商场绑定的微信商圈商户号 `MchId`，写入 `data.wxMchId`。成功回调后继续执行 `applyWxBusinessCircle` 流程；失败时弹窗提示「未配置商圈商户号」并退出页面或返回首页。

---

## api/user/user/GetMallCardInfo
- **调用文件**：`views/general/wxBusinessCircle/wxBusinessCircle.js`
- **调用方法**：`checkUserMallCard(_successCallback, _errorCallback)`
- **所属模块**：微信商圈授权
- **触发时机**：`applyWxBusinessCircle` 流程中前置调用；判断用户是否已登录后调用，未登录跳转登录页
- **请求参数**：
  - `MallID`(String, 商场 ID，`globalData.mallId`)
- **关键字段**：`m`、`d`
- **业务用途**：校验当前用户是否已开卡成为会员。`successCallback` 表示已开卡，继续执行 `signOfflineUserAuth`；`errorCallback` 中 `res.m == 403` 跳转开卡页面 `gotoOBC`，其他错误 toast 提示。

---

## api/businesscircle/OfflineAccount/SignOfflineUserAuth
- **调用文件**：`views/general/wxBusinessCircle/wxBusinessCircle.js`
- **调用方法**：`signOfflineUserAuth(_successCallback, _errorCallback)`
- **所属模块**：微信商圈授权
- **触发时机**：`checkUserMallCard` 成功回调后调用；用户已开卡后向微信商圈登记线下支付授权
- **请求参数**：
  - `MallID`(String, 商场 ID，`globalData.mallId`)
  - `OffLinePayChannel`(Number, 固定 `2`，标识线下支付渠道)
  - `OpenId`(String, 用户小程序 OpenID，从 cookie `Cookie_MiniProgramOpenIDName` 读取)
  - `AppId`(String, 小程序 AppId，`globalData.appId`)
- **关键字段**：`m`、`d`
- **业务用途**：将用户小程序 OpenID 与商场商圈商户号绑定，登记线下支付授权关系，为后续调用微信商圈插件做准备。成功后继续调用 `getOpenCardStatus` 查询微信会员卡开通状态。

---

## api/user/WeixinMember/GetOpenCardStatus
- **调用文件**：`views/general/wxBusinessCircle/wxBusinessCircle.js`
- **调用方法**：`getOpenCardStatus(_successCallback, _errorCallback)`
- **所属模块**：微信商圈授权
- **触发时机**：`signOfflineUserAuth` 成功回调后调用；用于查询微信侧会员卡开通状态
- **请求参数**：
  - `MallId`(String, 商场 ID，`globalData.mallId`)
  - `OpenID`(String, 用户小程序 OpenID，cookie `Cookie_MiniProgramOpenIDName`)
  - `UID`(String, 用户 UID，`common.getUid()`)
- **关键字段**：`m`、`d`、`d.IsISVMemberNormal`
- **业务用途**：查询用户在微信侧的会员卡开通状态。`m==1 && d` 时调用成功回调，根据 `d.IsISVMemberNormal` 计算 `memberStatus`（1 表示正常会员），随后通过 `live-player-plugin` 插件获取地理位置并跳转 `plugin://businessCirclePlugin/index`，参数包含 `openid`、`mch_id`、`member_status`。

---

## api/enterprisewx/equity/detail
- **调用文件**：`views/general/wecom/equity/equity.js`、`views/general/wecom/equityresult/equityresult.js`
- **调用方法**：`getDetail()`（两文件同名方法）
- **所属模块**：企微权益领取、企微权益发放结果
- **触发时机**：`wecom/equity` 在 `onLoad` 中携带 `sendJobId` 进入页面后立即调用；`wecom/equityresult` 在 `onLoad` 中且 `options.status == 1`（发放成功）时调用
- **请求参数**：
  - `id`(Number, 企微权益发放任务 ID，即路由参数 `sendJobId`)
- **关键字段**：`d.bizCode`、`d.data`、`equityType`、`receiveNumRestriction`、`isMaxReceiveNum`、`maxReceiveNum`、`isMaxReceiveNumOfDay`、`maxReceiveNumOfDay`、`receiveScopeRestriction`、`isReceiveOfCustomerTags`、`receiveOfCustomerTags`、`isReceiveOfCorpUsers`、`receiveOfCorpUsers`、`isReceiveOfCorpChats`、`receiveOfCorpChats`、`isMemberCardType`、`memberCardType`、`isMcMemberPlus`、`lotteryInfo.url`
- **业务用途**：根据 `sendJobId` 拉取企微权益发放任务的详情，包括权益类型（1 券、2 积分、3 抽奖游戏）、领取数量与范围限制规则。`wecom/equity` 据此拼装 `inviteLimitDesc` 限制文案（每人限领 X 张、每人每天限领 X 张、客户标签/客户联系人/客户群/会员卡类型/付费会员等限制）展示给用户；`wecom/equityresult` 在发放成功后根据 `equityType` 决定结果页按钮跳转目标（券包 / 会员中心 / 游戏 URL）。

---

## api/enterprisewx/equity/save
- **调用文件**：`views/general/wecom/equity/equity.js`
- **调用方法**：`sendData()`
- **所属模块**：企微权益领取
- **触发时机**：用户点击领取按钮触发 `sendData`；前置判断未登录弹窗引导登录、`isSubmit` 防重复提交
- **请求参数**：
  - `miniOpenId`(String, 用户小程序 OpenID，cookie `Cookie_MiniProgramOpenIDName`)
  - `equitySendJobId`(Number, 权益发放任务 ID，`this.data.sendJobId`)
  - `mallId`(String, 商场 ID，`globalData.mallId`)
  - `unionId`(String, 优先传入，从 cookie `Cookie_MiniProgramUnionIDName` 读取)
  - `appId`(String, 当无 unionId 时传入，`globalData.appId`)
  - `code`(String, 当无 unionId 时通过 `wx.login` 获取的临时 code)
- **关键字段**：`d.bizCode`、`d.msg`、`e`
- **业务用途**：用户确认领取企微权益时提交保存请求。`bizCode == 1` 表示发放成功，跳转结果页 `wecom/equityresult?status=1`；否则跳转结果页 `status=0` 并携带错误 message。失败时统一 toast 提示「权益发放失败」并解除 `isSubmit` 防抖锁。

---

## 辅助文件说明
- **`views/general/comingsoon/comingsoon.js`**：敬请期待占位页，仅含生命周期空函数，无后端接口调用。
- **`views/general/liveRoomReplay/liveRoomReplay.js`**：直播回放视频播放页，从路由参数解析 `&` 分隔的多个视频 URL，本地控制视频索引与播放结束跳下一个，无后端接口调用。关键行为：`onLoad` 解析 `options.url`（双重 decodeURIComponent），`handleVideoPlay` 切换 `data.index` 与 `data.url`，`handlePlayEnd` 在最后一个视频时提示「已播放结束」。
- **`views/general/byn/byn.js`**：必应鸟插件初始化页，`onLoad` 内调用 `requirePlugin.async('bynPlugin')` 完成插件初始化（appKey、appSecret、openid、outUid 等参数），随后 `wx.redirectTo` 跳转目标 URL，无后端接口调用。
- **`views/general/byn/byn-webview/byn-webview.js`**：必应鸟 H5 webview 包装组件，监听 web-view `onError` 事件，当错误信息包含 `not in domain list` 时记录不支持访问的 URL 并提供复制功能，无后端接口调用。
- **`views/general/wecom/code/code.js`**：企微二维码展示页，`onLoad` 内根据 `qrCodeType`（1 客户经理、2 客户群）设置标题，调用 `mcQyCode` 组件的 `init` 方法传入 `qrCodeId`、`qrCodeType`、`codeTitle`、`codeDesc`，无后端接口调用。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | `api/dyshop/order/bindUserId` | 抖店团购券兑换详情 | `dycouponland/index.js` |
| 2 | `api/home/mall/get` | 金币乐园授权 | `goldLand/index.js` |
| 3 | `api/smartvend/userBind/getBindInfo` | 金币乐园授权 | `goldLand/index.js` |
| 4 | `api/user/user/GetUserAndMallCard` | 京东联合活动用户信息 | `jdactivity/index.js` |
| 5 | `api/content/Recommend/GetRecommend` | 直播间列表 | `liveRoomList/liveRoomList.js` |
| 6 | `a/liteapp/api/LiveInfo/PageList` | 直播间列表 | `liveRoomList/liveRoomList.js` |
| 7 | `api/businesscircle/mppay/GetWxMchInfo` | 微信商圈授权 | `wxBusinessCircle/wxBusinessCircle.js` |
| 8 | `api/user/user/GetMallCardInfo` | 微信商圈授权 | `wxBusinessCircle/wxBusinessCircle.js` |
| 9 | `api/businesscircle/OfflineAccount/SignOfflineUserAuth` | 微信商圈授权 | `wxBusinessCircle/wxBusinessCircle.js` |
| 10 | `api/user/WeixinMember/GetOpenCardStatus` | 微信商圈授权 | `wxBusinessCircle/wxBusinessCircle.js` |
| 11 | `api/enterprisewx/equity/detail` | 企微权益领取 / 发放结果 | `wecom/equity/equity.js`、`wecom/equityresult/equityresult.js` |
| 12 | `api/enterprisewx/equity/save` | 企微权益领取 | `wecom/equity/equity.js` |

---

## 关键业务流程串联

### 流程1：抖店团购券兑换详情
1. 用户从抖店跳转携带 `dyoid`、`oid`、`mname`、`uname` 进入 `dycouponland`
2. `onLoad` 调用 `getData` → `api/dyshop/order/bindUserId`
3. 返回 `bizCode==1` 时渲染订单/SKU 列表，否则 toast 失败

### 流程2：金币乐园跨商场授权
1. 路由参数 `an`（目标商场 ID）、`redirectUrl` 进入 `goldLand`
2. `onLoad` 调用 `getMallCardSetting` → `api/home/mall/get` 拉取目标商场名称
3. 检查 `_gold_auth_{mallId}` cookie 是否等于当前 token，已授权直接 `goRoutePage(redirectUrl)`
4. 用户点击授权按钮 `auth`，未登录跳转登录页，已授权跳转目标 URL，未授权调用 `api/smartvend/userBind/getBindInfo`
5. 成功时写入 `_gold_auth_{mallId}` cookie，切换按钮图片为已授权态

### 流程3：微信商圈授权进入插件
1. `onLoad` 检测 SDK 版本 ≥ `1.9.6`，调用 `getWxMchInfo` → `api/businesscircle/mppay/GetWxMchInfo`
2. 失败弹窗「未配置商圈商户号」并返回
3. 成功后调用 `applyWxBusinessCircle`，前置 `isLogin` 与 `wxminiOpenid` 校验
4. 调用 `checkUserMallCard` → `api/user/user/GetMallCardInfo` 校验开卡状态；`403` 跳转 `obc` 开卡流程
5. 已开卡调用 `signOfflineUserAuth` → `api/businesscircle/OfflineAccount/SignOfflineUserAuth`
6. 成功调用 `getOpenCardStatus` → `api/user/WeixinMember/GetOpenCardStatus` 查询微信会员卡
7. 根据 `IsISVMemberNormal` 计算 `memberStatus`，调用 `live-player-plugin` 获取地理位置
8. 跳转 `plugin://businessCirclePlugin/index?openid=&mch_id=&member_status=`

### 流程4：直播间列表加载与轮询
1. `onLoad` 调用 `getRecommend` → `api/content/Recommend/GetRecommend` 拉取推荐位封面
2. 推荐位有数据时设置 `coverImg` 与 `resUrl`，无数据时降级调用 `getList`
3. `bannerImgLoad` 图片加载完成后触发 `getList` → `a/liteapp/api/LiveInfo/PageList` 拉取第一页
4. 列表数据处理：拼接 `liveUrl`、格式化 `StartTime`、商品价格分转元并千分位格式化
5. 按 `itemHeight` 分流左右两列瀑布流，禁播状态（104）排除展示
6. `onReachBottom` 上拉加载下一页，`PageIndex` 自增直到 `Data.length < PageSize` 标记 `over`
7. 进入页面后定时器每分钟通过 `live-player-plugin` 的 `getLiveStatus` 轮询所有直播间状态
8. `onPullDownRefresh` 下拉刷新重置分页与列表，重新调用 `getRecommend`

### 流程5：企微权益领取与结果回显
1. 用户从企微链接携带 `sendJobId` 进入 `wecom/equity`
2. `onLoad` 调用 `getDetail` → `api/enterprisewx/equity/detail` 拉取权益详情
3. 根据 `equityType` 设置单位（1 张、2 积分、3 次），拼装 `inviteLimitDesc` 限制文案展示
4. 用户点击领取 `sendData`，未登录弹窗引导登录
5. 优先使用 `unionId`，否则 `wx.login` 取 `code`，调用 `api/enterprisewx/equity/save`
6. `bizCode==1` 跳转 `wecom/equityresult?status=1`，否则 `status=0` 携带错误 message
7. 结果页 `onLoad` 中 `status==1` 时再次调用 `api/enterprisewx/equity/detail`
8. 根据 `equityType` 决定结果页按钮跳转：1 → 券包、2 → 会员中心、3 → 游戏 URL
