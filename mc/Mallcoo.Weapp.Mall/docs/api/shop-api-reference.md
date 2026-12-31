# shop(商户) 接口调用清单

> 本文档整理 `views/shop/` 模块下所有页面调用的后端接口，用于接口维护与知识检索。所有接口均通过 `common.invokeAPI` 调用，请求域名通过 `api.ApiRootUrl_Home`、`api.ApiRootUrl_Content`、`api.ApiRootUrl_User`、`api.ApiRootUrl_Gift`、`api.ApiRootUrl_Shopping` 等常量与 `getApp().globalData.domain` 拼接。模块涵盖商户列表（含搜索、楼层/分类/排序筛选）与商户详情（含店铺信息、活动/优惠/团购、积分换礼、推荐位、商品、评论、点赞、收藏、排队、电影院配置等）。

## 模块概览
- `index/`：商户列表页（顶部 Nav 切换楼层/分类/排序、搜索、推荐位、热门品牌墙、上拉加载）（有接口调用）
- `detail/`：商户详情页（头图轮播、商户信息、活动/优惠/团购、积分换礼、推荐位、电商商品、评论、点赞收藏、排队、电影院跳转）（有接口调用）

## API 根路径约定
- `api.ApiRootUrl_Home` → `getApp().globalData.domain + 'api/home/'`，商户主接口前缀，所有 `shop/get`、`Shop/GetPG_ByShop`、`shop/GetList`、`shop/GetListSearch`、`shop/GetBlockAndFloor`、`shop/GetListMallCategory`、`MallConfig/GetByMallID`、`Comment/GetList`、`shop/IsLaud`、`shop/IsCollection`、`shop/LaudInsertAsy`、`shop/Favourite` 均走此前缀（detail 页存为 `$SiteDomain_API`，index 页存为 `$Domain_Home_API`）
- `api.ApiRootUrl_Content` → `getApp().globalData.domain + 'api/content/'`，内容推荐接口前缀（`Recommend/GetRecommend`，detail 页存为 `$SiteDomain_Content_API`）
- `api.ApiRootUrl_User` → `getApp().globalData.domain + 'api/user/'`，用户与会员卡接口前缀（`user/GetMallCard`）
- `api.ApiRootUrl_Gift` → 礼品接口前缀（`GiftManager/GetGiftInfoList`）
- `api.ApiRootUrl_Shopping` → 电商商品接口前缀（`Product/GetList`）
- `$SiteDomain_Cinema_API = getApp().globalData.domain + 'api/cinema/'` → 影院接口前缀（`Cinema/GetCinemaConfig`）
- `getApp().globalData.domain + 'api/catering/Restaurant/GetLineStatusBatch'` → 餐饮排队状态接口（直连 path）
- `getApp().globalData.domain + 'a/vip/API/MemberPlus/Get'` → 付费会员信息接口（直连 path，复用 payvip 模块）
- `getApp().globalData.domain + 'a/home/<mid>/*'`、`a/hui/<mid>/*`、`a/tuan/<mid>/*`、`a/map/<mid>/*`、`a/cinema/<mid>/*`、`a/catering/<mid>/*`、`a/shopping/<mid>/*`、`a/gift/<mid>/*'` → H5 页面路由前缀，用于跳转商户列表/详情、优惠/活动/团购详情、地图、影院、排队、电商商品、积分换礼等页
- `master.build` → 页面构造器封装，注入 `domain`、`mallId`、`pageUrl`、`shareUrl` 等通用能力

---

## api/home/shop/get
- **调用文件**：`views/shop/detail/detail.js`
- **调用方法**：`getShopDetail`
- **所属模块**：商户详情-基础信息
- **触发时机**：进入商户详情页 `onShow` 时调用
- **请求参数**：
  - `ID`(string, 商户ID，来自 `options.id` 存入 `_sid`)
  - `Source`(number, 固定值 1)
  - `MallID`(string, 商场ID)
- **关键字段**：`ShopType`、`ShopMode`、`Photo`、`Photos`、`IsSupportCarousel`、`CarouselFrequency`、`Logo`、`SPhoto`、`Name`、`OpStatus`、`AddressExt`、`BusinessHours`、`Desc`、`TelphoneList`、`Tag`、`PerCost`、`FloorID`、`HasMap`、`HasQueue`、`HasGift`、`PromotionInfo`、`IsComment`
- **业务用途**：获取商户详情完整数据。`ShopType == 3`（影院）时调用 `Cinema/GetCinemaConfig` 查询是否开通影院购票；`ShopMode == 2`（虚拟商户）时隐藏地址；格式化头图 750x562、Logo 160x160、分享图 300x240，`IsSupportCarousel` 时格式化轮播图列表；`Desc` 富文本通过 `formatRichText` 格式化；`OpStatus` 非「营业中」时显示状态标签；电话列表拼接为可拨打字符串；标签拆分为 tagList 并拼接跳转链接 `a/home/<mid>/shop/list?key=<tag>`；构造地图跳转 `a/map/<mid>/shop/p0#p=p1&mode=shop&fid=<floorID>&searchType=3&searchVal=<sid>`；`HasQueue` 时调用 `Restaurant/GetLineStatusBatch`，`HasGift` 时调用 `GiftManager/GetGiftInfoList`。

---

## api/cinema/Cinema/GetCinemaConfig
- **调用文件**：`views/shop/detail/detail.js`
- **调用方法**：`GetCinemaConfig`
- **所属模块**：商户详情-影院配置
- **触发时机**：`getShopDetail` 返回 `ShopType == 3`（影院）时调用
- **请求参数**：
  - `ShopID`(string, 商户ID)
  - `MallID`(string, 商场ID)
- **关键字段**：`ShopID`、`ShopName`、`CinemaID`、`MallName`、`Position`
- **业务用途**：查询影院是否开通小程序购票。`res.m == 1` 时标记 `canBuy: true` 并拼接影院选座跳转链接 `a/cinema/<mid>/home/selectMovie?SID=<ShopID>&SName=<ShopName>&CID=<CinemaID>&MName=<MallName>&isComment=<IsComment>&Address=<Position>&floorID=<floorID>&hasMap=<hasMap>`，用户点击「看电影」入口时跳转。失败时仅 console 打印不 toast。

---

## api/catering/Restaurant/GetLineStatusBatch
- **调用文件**：`views/shop/detail/detail.js`
- **调用方法**：`getLineList`
- **所属模块**：商户详情-排队状态
- **触发时机**：`getShopDetail` 返回 `HasQueue` 为真时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ShopIDList`(array, 商户ID 列表，元素来自当前商户 `shopDetailData.ID`)
- **关键字段**：`IsQueue`、`ShopQueueStatusList`、`ShopQueueStatusList[].ShopID`、`ShopQueueStatus`、`SeatModelList`、`QueueUnit`
- **业务用途**：批量查询商户排队状态。`IsQueue` 为真且 `ShopQueueStatusList` 中匹配当前 `ShopID` 时，依据 `ShopQueueStatus`（0 正在排队/1 需现场取号/2 当前不需排队/3 休息中/4 暂停取号/5 暂停取号）渲染状态文案与是否可在线取号；`ShopQueueStatus == 0` 时遍历 `SeatModelList` 累加 `WaitNum` 拼接排队人数文案，并拼接在线排队跳转链接 `a/catering/<mid>/food/lineup?sid=<ShopID>`。结果写回 `shopDetailData.shopQueueStatusList`。

---

## api/home/Shop/GetPG_ByShop
- **调用文件**：`views/shop/detail/detail.js`
- **调用方法**：`promotionList`
- **所属模块**：商户详情-活动/优惠/团购
- **触发时机**：商户详情页 `onShow` 时调用（在 `getShopDetail` 之后）；「查看更多/收起」`findMore`/`shou` 时复用调用
- **请求参数**：
  - `ID`(string, 商户ID)
  - `MallID`(string, 商场ID)
- **关键字段**：`PModelList`、`AModelList`、`GModelList`、`GModelList[].ID`、`Photo`、`Price`、`GroupPrice`、`GroupPayAmount`、`GroupPayScore`、`TuanPayAmount`、`TuanPayScore`、`Type`、`IsCompatFullScore`、`IsAllowScoreDeduct`、`IsAllowDynamicDeduct`、`MemberCardDiscountParams`
- **业务用途**：获取商户关联的优惠、活动、团购列表。`PModelList`（优惠）格式化图片 120x120 并拼接 `a/hui/<mid>/promotion/detail?id=<ID>`；`AModelList`（活动）格式化图片 710x360 并拼接 `a/hui/<mid>/Activity/detailV2?id=<ID>`；`GModelList`（团购）格式化图片 120x120 并拼接 `a/tuan/<mid>/tuan/detail?tid=<ID>`，依据 `IsCompatFullScore`/`IsAllowScoreDeduct`/`IsAllowDynamicDeduct`/`Type == 2`（拼团）等字段计算展示价 `showPrice` 与组合支付文案 `payment`（金额+积分）。若存在团购数据且用户已登录，调用 `getMallCard` 获取会员卡后调用 `getMemberPlus` 应用会员折扣。

---

## api/user/user/GetMallCard
- **调用文件**：`views/shop/detail/detail.js`
- **调用方法**：`getMallCard`
- **所属模块**：商户详情-会员卡
- **触发时机**：`promotionList` 返回团购数据且用户已登录时调用（在 `getMemberPlus` 之前）
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`CardTypeID`、`CardTitle`
- **业务用途**：获取当前用户在商场的会员卡信息。`CardTypeID` 与 `CardTitle` 写入 `userInfo`，作为后续 `getMemberPlus` 中匹配团购会员折扣的依据（`ele.IsOpen = ele.Id == userInfo.cardTypeID`）。失败时仅 console 不 toast。

---

## a/vip/API/MemberPlus/Get
- **调用文件**：`views/shop/detail/detail.js`
- **调用方法**：`getMemberPlus`
- **所属模块**：商户详情-付费会员折扣
- **触发时机**：`getMallCard` 成功后调用
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`MemberPlusStatus`、`CardLevelID`、`MemberCardDiscountParams`、`PaidMemberCardDiscount`、`MallCardDiscount`、`IsOpenMemberLevelDiscount`
- **业务用途**：获取付费会员信息以应用团购会员折扣。`MemberPlusStatus == 2`（生效中）且 `PaidMemberCardDiscount.length > 0` 时标记 `userInfo.isMemberPlus = true`；遍历团购项的 `MemberCardDiscountParams`，合并 `PaidMemberCardDiscount`（标记 `IsVipCard: true` 并拼接下单跳转 `a/vip/<mid>/order/confirm?paymemberID=<Id>`）与 `MallCardDiscount`（标记 `IsVipCard: false`）为 `discountData`；依据 `cardTypeID`/`CardLevelID` 匹配当前选中折扣项 `nowSelectDiscountData`，覆盖团购 `showPrice` 或 `payment` 文案（金额+积分组合支付）。

---

## a/gift/GiftManager/GetGiftInfoList
- **调用文件**：`views/shop/detail/detail.js`
- **调用方法**：`getgift`
- **所属模块**：商户详情-积分换礼
- **触发时机**：`getShopDetail` 返回 `HasGift` 为真时调用
- **请求参数**：
  - `ShopId`(string, 商户ID)
  - `ps`(number, 每页条数，固定 200)
  - `mid`(string, 商场ID)
- **关键字段**：`id`、`p`、`b`、`IsVipPrice`、`DiscountBonus`、`DiscountPayMoney`、`PayMoney`、`MarketPrice`
- **业务用途**：获取商户关联的积分换礼商品列表。每项格式化图片 120x120，依据 `IsVipPrice` 选择 `DiscountBonus`/`b` 作为原始积分、`DiscountPayMoney`/`PayMoney` 作为支付金额，调用 `numSeparateFormat` 千分位格式化，拼接积分换礼详情跳转链接 `a/gift/<mid>/detail?gid=<id>`。返回空或长度 0 时不渲染。

---

## api/content/Recommend/GetRecommend
- **调用文件**：`views/shop/detail/detail.js`、`views/shop/index/index.js`
- **调用方法**：`recommend`（detail）、`getRecommend`（index）
- **所属模块**：商户详情-推荐位、商户列表-推荐位
- **触发时机**：detail 页 `onShow` 时调用；index 页 `onLoad` 时与 `getSortData` 并行调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ModuleID`(number, 模块ID，detail 固定 1 商户，index 固定 1 商场)
  - `SubModuleID`(number, 子模块ID，detail 固定 11 商户详情，index 固定 12 商户列表)
  - `RefID`(string, 关联ID，detail 为商户ID `_sid`，index 为空字符串)
  - `photoWidth`(number, 图片宽度，detail 710，index 750)
  - `photoHeight`(number, 图片高度，detail 360，index 200)
  - `AppId`(string, 小程序 AppID)
- **关键字段**：`Photo`、`ResUrl`、`ShowType`、`ResUrlModelList`、`WechatAdID`、`WechatAdType`
- **业务用途**：获取商户详情/列表页推荐位图片与跳转链接。detail 页格式化图片 710x360，`ShowType` 为多图时遍历 `ResUrlModelList` 格式化 280x280；index 页格式化图片 750x200，`ResUrl` 为空时置空字符串。返回数据渲染于页面顶部 banner 位。

---

## api/shopping/Product/GetList
- **调用文件**：`views/shop/detail/detail.js`
- **调用方法**：`getShops`
- **所属模块**：商户详情-电商商品
- **触发时机**：商户详情页 `onShow` 时调用（在 `getShopDetail`、`promotionList`、`recommend`、`commentList`、`laudCount`、`favourite` 之后）
- **请求参数**：
  - `_mid`(string, 商场ID，作为 URL query 参数)
  - `categoryId`(string, 分类ID，固定空字符串)
  - `typeId`(number, 固定值 401)
  - `pi`(number, 页码，固定 1)
  - `ps`(number, 每页条数，固定 10)
  - `_sid`(string, 商户ID，作为 URL query 参数)
- **关键字段**：`ProducList`、`ProducList[].ID`、`PhotoDefault`、`ShopID`
- **业务用途**：查询商户关联的电商商品列表。`res.m == 1` 且 `ProducList` 非空时标记 `isHaveShops: true`，仅取前 2 项格式化图片 330x330（剔除 `i1.mallcoo.cn/` 前缀）并拼接商品详情跳转链接 `a/shopping/<mid>/product/detail?id=<ID>&sid=<ShopID>`，渲染于商户详情页底部商品推荐区。失败时无显式处理。

---

## api/home/Comment/GetList
- **调用文件**：`views/shop/detail/detail.js`
- **调用方法**：`commentList`
- **所属模块**：商户详情-评论列表
- **触发时机**：商户详情页 `onShow` 时调用
- **请求参数**：
  - `RID`(string, 商户ID)
  - `MallID`(string, 商场ID)
  - `CommentType`(number, 固定值 1)
- **关键字段**：`List`、`List[].UserAvatar`、`CommentTime`、`ReplyContent`、`Photo`
- **业务用途**：获取商户评论列表。每条评论格式化用户头像（空时回退默认头像 100x100），`CommentTime` 通过 `dateSlotFromat` 格式化，`ReplyContent` 为空时置空字符串，`Photo` 按逗号拆分为图片数组并格式化为 CDN 完整地址；拼接评论列表 H5 跳转 `a/home/<mid>/Comment/List?rid=<sid>` 与添加评论 H5 跳转 `a/home/<mid>/Comment/Add?rid=<sid>`。失败时仅 console 不 toast。

---

## api/home/shop/IsLaud
- **调用文件**：`views/shop/detail/detail.js`
- **调用方法**：`laudCount`
- **所属模块**：商户详情-点赞数
- **触发时机**：商户详情页 `onShow` 时，若用户已登录（`common.isLogin()`）则调用
- **请求参数**：
  - `RID`(string, 商户ID)
  - `MID`(string, 商场ID)
  - `Type`(number, 固定值 1)
- **关键字段**：`IsLaud`、`LaudCount`
- **业务用途**：查询当前用户是否已点赞该商户与总点赞数。`IsLaud` 为真时设置点赞高亮 class `Siconv2-assist cur`；`LaudCount` 大于 0 且小于 1000 时直接展示，大于等于 1000 时展示 `999+`。结果写入 `laudCount` 与 `laudClass`。

---

## api/home/shop/IsCollection
- **调用文件**：`views/shop/detail/detail.js`
- **调用方法**：`favourite`
- **所属模块**：商户详情-收藏状态
- **触发时机**：商户详情页 `onShow` 时，若用户已登录则调用
- **请求参数**：
  - `RID`(string, 商户ID)
  - `MID`(string, 商场ID)
  - `Type`(number, 固定值 3)
- **关键字段**：`d`(boolean, true 已收藏/false 未收藏)
- **业务用途**：查询当前用户是否已收藏该商户。`res.d` 为 true 时设置收藏高亮 class `Siconv2-store cur` 与 `isCancel: true`（下次点击将取消收藏）；false 时 `isCancel: false`（下次点击将收藏）。结果驱动收藏按钮的样式与点击行为。

---

## api/home/shop/LaudInsertAsy
- **调用文件**：`views/shop/detail/detail.js`
- **调用方法**：`toLaud`
- **所属模块**：商户详情-点赞
- **触发时机**：用户点击点赞按钮 `toLaud`，未登录时跳登录页，已登录时调用
- **请求参数**：
  - `RID`(string, 商户ID)
  - `MID`(string, 商场ID)
  - `Type`(number, 固定值 1)
- **关键字段**：`d`(number, 点赞后的总点赞数)
- **业务用途**：提交点赞请求。成功时设置点赞高亮 class `Siconv2-assist cur`，依据返回点赞数更新 `laudCount`（<1000 直接展示，≥1000 展示 `999+`）。失败时仅 console 不 toast。

---

## api/home/shop/Favourite
- **调用文件**：`views/shop/detail/detail.js`
- **调用方法**：`collection`
- **所属模块**：商户详情-收藏/取消收藏
- **触发时机**：用户点击收藏按钮 `collection`，未登录时跳登录页，已登录时调用
- **请求参数**：
  - `RID`(string, 商户ID)
  - `MID`(string, 商场ID)
  - `Type`(number, 固定值 3)
  - `IsCancel`(boolean, 是否取消收藏，来自 `that.data.isCancel`)
- **关键字段**：`d`(boolean, true 收藏成功/false 取消收藏)
- **业务用途**：提交收藏或取消收藏请求。成功时依据 `res.d` 切换收藏高亮 class 与 `isCancel` 状态：true 时 `Siconv2-store cur` 与 `isCancel: true`，false 时清空 class 与 `isCancel: false`。失败时仅 console 不 toast。

---

## api/home/shop/GetList
- **调用文件**：`views/shop/index/index.js`
- **调用方法**：`getData`
- **所属模块**：商户列表-分页列表
- **触发时机**：进入商户列表页 `onLoad` 时由 `getSortData` 成功回调触发；上拉加载 `loadMore` 时复用；切换楼层/分类/排序后重置列表并复用调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `BlockID`(string, 街区ID，默认 null)
  - `FloorID`(string, 楼层ID，默认 null)
  - `CategoryID`(number, 业态分类ID，默认 0)
  - `Key`(string, 搜索关键字，默认空)
  - `OrderField`(number, 排序字段，默认 1)
  - `pageIndex`(number, 页码)
  - `pageSize`(number, 每页条数，默认 10，由 `MallConfig/GetByMallID` 返回的 `ShopListDisplayType` 决定是否调整为 28)
- **关键字段**：`HasMap`、`ShopList`、`ShopList[].ID`、`FloorID`、`ShopMode`、`Logo`、`PromotionInfo`、`ResvDes`
- **业务用途**：分页获取商户列表。`HasMap` 为真时显示地图入口并为每条记录拼接地图跳转 `a/map/<mid>/shop/p0#p=p1&mode=shop&fid=<FloorID>&searchType=3&searchVal=<ID>`；`ShopMode == 2`（虚拟商户）时隐藏地址图标；格式化 Logo 160x160（空时回退默认图）；`PromotionInfo`/`ResvDes` 按 `<br />` 拆分为数组；拼接商户详情跳转 `a/home/<mid>/shop/detail?id=<ID>`。单页不足 `pageSize` 时标记 `loading: false` 展示「以上为全部」；返回空时展示空态。

---

## api/home/shop/GetListSearch
- **调用文件**：`views/shop/index/index.js`
- **调用方法**：`suggestJS`
- **所属模块**：商户列表-搜索联想
- **触发时机**：用户在搜索框输入文字 `inputSearch` 时触发（去抖由调用方控制）
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Key`(string, 关键字，去空格)
  - `pageIndex`(number, 固定 1)
  - `pageSize`(number, 固定 10)
- **关键字段**：`ID`、`BlockName`、`FloorName`、`DoorNo`
- **业务用途**：搜索联想查询。返回结果每条拼接地址（街区+楼层+门牌号）与商户详情跳转链接 `a/home/<mid>/shop/detail?id=<ID>`，写入 `searchListData` 渲染搜索结果下拉；结果为空时清空 `searchListData`。失败时仅 console 不 toast。

---

## api/home/shop/GetBlockAndFloor
- **调用文件**：`views/shop/index/index.js`
- **调用方法**：`getFloorData`
- **所属模块**：商户列表-楼层街区
- **触发时机**：用户点击顶部 Nav「楼层」按钮 `getFloorData` 时调用（仅首次加载，已加载则直接展示弹窗）
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`BlockList`、`FloorList`、`AllBFloorList`、`BlockList[].ID`、`Name`、`FloorList`
- **业务用途**：获取商场街区与楼层结构。有街区数据时构造左侧街区列表（含「全部」默认项）与右侧楼层列表（按选中街区切换），无街区有楼层时构造单列楼层列表，无街区无楼层时仅展示「全部」默认项。结果写入 `firColData`/`secColData`/`onlyFloorData`，驱动楼层弹窗渲染。用户选择楼层后重置列表并调用 `getData`。

---

## api/home/shop/GetListMallCategory
- **调用文件**：`views/shop/index/index.js`
- **调用方法**：`getCateData`
- **所属模块**：商户列表-分类数据
- **触发时机**：用户点击顶部 Nav「分类」按钮 `getCateData` 时调用（仅首次加载，已加载则直接展示弹窗）；或 `getSortData` 检测到 `categoryID != 0` 时带回调复用调用以预加载指定分类
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`Icon`、`List`、`List[].Code`、`Name`、`Icon`
- **业务用途**：获取商场商户分类列表。返回 `List` 每项格式化图标 64x64，首项插入「全部」默认项（`Code: 0`），依据 `categoryID` 标记当前选中项。结果写入 `cateData` 驱动分类弹窗渲染。用户选择分类后重置列表并调用 `getData`。

---

## api/home/MallConfig/GetByMallID
- **调用文件**：`views/shop/index/index.js`
- **调用方法**：`getSortData`
- **所属模块**：商户列表-排序配置
- **触发时机**：进入商户列表页 `onLoad` 时调用（与 `getRecommend` 并行）
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`ShopCollateList`、`ShopCollateList[].ShopSort`、`Name`、`ShopConfigExt`、`ShopConfigExt.IsBranWallEnable`、`BranWallPhoto`、`RecommendShopList`、`ShopListDisplayType`
- **业务用途**：获取商场商户排序配置与品牌墙配置。`ShopCollateList` 标记当前选中排序项写入 `sortData` 驱动排序弹窗；`ShopConfigExt.IsBranWallEnable` 为真时格式化品牌墙图片与推荐商户列表写入 `hotitemObj`；`ShopListDisplayType == 1` 时 `pageSize` 设为 10 否则 28 写入 `shopListDisplayType`。完成后依据 `categoryID` 决定调用 `getData`（无分类）或 `getCateData`（有分类，回调中调用 `filterCatekey`）。

---

## 辅助文件说明
- 本模块无独立的 `components/` 或 `utils/` 子目录，所有工具函数（`formatImgUrl`、`formatRichText`、`dateSlotFromat`、`numSeparateFormat`、`isNullOrEmpty`、`isLogin`、`goAuthPage`、`goRoutePage`、`imgPreview`）与组件均来自项目级 `utils/common.js`、`utils/app/master.js` 与全局组件。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | api/home/shop/get | 商户详情-基础信息 | detail/detail.js |
| 2 | api/cinema/Cinema/GetCinemaConfig | 商户详情-影院配置 | detail/detail.js |
| 3 | api/catering/Restaurant/GetLineStatusBatch | 商户详情-排队状态 | detail/detail.js |
| 4 | api/home/Shop/GetPG_ByShop | 商户详情-活动/优惠/团购 | detail/detail.js |
| 5 | api/user/user/GetMallCard | 商户详情-会员卡 | detail/detail.js |
| 6 | a/vip/API/MemberPlus/Get | 商户详情-付费会员折扣 | detail/detail.js |
| 7 | a/gift/GiftManager/GetGiftInfoList | 商户详情-积分换礼 | detail/detail.js |
| 8 | api/content/Recommend/GetRecommend | 商户详情/列表-推荐位 | detail/detail.js、index/index.js |
| 9 | api/shopping/Product/GetList | 商户详情-电商商品 | detail/detail.js |
| 10 | api/home/Comment/GetList | 商户详情-评论列表 | detail/detail.js |
| 11 | api/home/shop/IsLaud | 商户详情-点赞数 | detail/detail.js |
| 12 | api/home/shop/IsCollection | 商户详情-收藏状态 | detail/detail.js |
| 13 | api/home/shop/LaudInsertAsy | 商户详情-点赞 | detail/detail.js |
| 14 | api/home/shop/Favourite | 商户详情-收藏/取消收藏 | detail/detail.js |
| 15 | api/home/shop/GetList | 商户列表-分页列表 | index/index.js |
| 16 | api/home/shop/GetListSearch | 商户列表-搜索联想 | index/index.js |
| 17 | api/home/shop/GetBlockAndFloor | 商户列表-楼层街区 | index/index.js |
| 18 | api/home/shop/GetListMallCategory | 商户列表-分类数据 | index/index.js |
| 19 | api/home/MallConfig/GetByMallID | 商户列表-排序配置 | index/index.js |

---

## 关键业务流程串联
### 流程1：商户列表浏览完整链路
1. 用户进入商户列表页 `index/` → `onLoad` 并行调用 `MallConfig/GetByMallID`（加载排序与品牌墙配置）与 `Recommend/GetRecommend`（加载顶部推荐位）
2. `MallConfig/GetByMallID` 成功后依据 `categoryID` 决定调用 `shop/GetList`（无分类）或先调用 `shop/GetListMallCategory` 再 `filterCatekey`（有分类）
3. `shop/GetList` 返回商户列表 → 格式化 Logo、地址、活动信息 → 渲染列表 → 单页不足 `pageSize` 标记结束上拉
4. 用户点击顶部 Nav「楼层」→ 调用 `shop/GetBlockAndFloor` 加载街区楼层结构 → 选择楼层后重置 `floorID` 并调用 `shop/GetList`
5. 用户点击顶部 Nav「分类」→ 调用 `shop/GetListMallCategory` 加载分类 → 选择分类后重置 `categoryID` 并调用 `shop/GetList`
6. 用户点击顶部 Nav「排序」→ 选择排序项后重置 `orderField` 并调用 `shop/GetList`
7. 用户在搜索框输入关键字 → 调用 `shop/GetListSearch` 联想 → 点击搜索结果跳转商户详情页
8. 上拉触底 `loadMore` → 复用调用 `shop/GetList` 加载下一页

### 流程2：商户详情浏览完整链路
1. 用户从列表或搜索点击商户 → 进入商户详情页 `detail/` → `onShow` 调用 `shop/get` 加载商户基础信息
2. `shop/get` 返回后依据字段分支：`ShopType == 3` 调用 `Cinema/GetCinemaConfig` 查询影院购票；`HasQueue` 调用 `Restaurant/GetLineStatusBatch` 加载排队状态；`HasGift` 调用 `GiftManager/GetGiftInfoList` 加载积分换礼
3. 并行调用 `Shop/GetPG_ByShop` 加载活动/优惠/团购列表、`Recommend/GetRecommend` 加载推荐位、`Comment/GetList` 加载评论列表、`Product/GetList` 加载电商商品
4. 用户已登录时额外调用 `shop/IsLaud` 查询点赞状态与 `shop/IsCollection` 查询收藏状态
5. `Shop/GetPG_ByShop` 返回团购数据且用户已登录 → 调用 `user/GetMallCard` 获取会员卡 → 调用 `a/vip/API/MemberPlus/Get` 获取付费会员折扣 → 应用团购会员折扣价

### 流程3：商户互动（点赞/收藏）链路
1. 用户在商户详情页点击点赞按钮 `toLaud` → 未登录跳登录页，已登录调用 `shop/LaudInsertAsy`
2. `shop/LaudInsertAsy` 成功 → 设置点赞高亮 class 与更新点赞数文案
3. 用户点击收藏按钮 `collection` → 未登录跳登录页，已登录调用 `shop/Favourite`（依据 `isCancel` 决定收藏或取消）
4. `shop/Favourite` 成功 → 切换收藏高亮 class 与 `isCancel` 状态（下次点击反向操作）
