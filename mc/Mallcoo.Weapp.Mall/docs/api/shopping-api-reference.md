# 商城模块（views/shopping）接口调用清单

> 本文档沉淀 `views/shopping` 目录下各业务页面与组件调用的后端接口清单。每个接口独立成段，便于 Dify 切片检索。

## 模块概览
商城模块共 12 个子模块：
- `index/` 商城首页：首页焦点图、品牌推荐、分类导航、秒杀Tab、拼团入口、商城名称
- `home/` 简版首页：搜索默认文案、商场配置
- `product/categorylist/` 分类页：商品分类导航、底部菜单
- `product/list/` 商品列表：分类商品列表、商户信息
- `product/search/` 搜索页：搜索焦点图、智能搜索、商品搜索
- `product/shoplist/` 商户列表：商户列表展示
- `product/detail/` 商品详情：商品详情、促销、评论、SKU、加购、分销绑定、领券
- `product/commentlist/` 评论列表：商品评论列表
- `product/commentadd/` 评价提交：订单商品评价、内容安全校验
- `searchresult/` 搜索结果：商品+商户搜索结果
- `shareproductlist/` 共享商品：现库存商品列表（含定位筛选）
- `chosen/list/` 精选列表：精选分类商品
- `shopqulification/` 资质页：商场/商户资质
- `pinTuan/` 拼团：拼团活动列表、活动详情商品列表
- `strike/` 秒杀：秒杀场次列表、活动商品列表
- `order/confirm/` 订单确认：订单初始化、促销价计算、自提时间、提交订单
- `order/list/` 订单列表：我的订单、确认收货、取消订单、提货核销码
- `order/detail/` 订单详情：订单详情、确认收货、取消、再买一次
- `order/applyrefund/` 申请退款：退款原因、退款金额、提交申请
- `order/applyrefunddetail/` 退款详情：退款详情、快递公司、用户发货、撤销退款
- `order/logistics/` 物流轨迹：快递跟踪
- `order/payresult/` 支付结果：支付结果、推荐内容
- `invoicedetail/` 发票详情：订单发票详情
- `address/` 收货地址：地址列表、新增/修改/删除、地址解析、区划
- `user/shoppingcart/` 购物车：购物车列表、改数量/规格、删除、清空失效
- `user/disIncome/` 分销收益：分销佣金明细
- `components/` 组件：地址选择器、发票、拼团、积分抵扣、卡密、海报等子组件

前 26 个为页面级模块，`components/` 下的 9 个组件也涉及接口调用。

## API 根路径约定
- `ApiRootUrl_Shopping` → `{domain}api/shopping/`，商城业务主力根路径
- `ApiRootUrl_User` → `{domain}api/user/`，用户/会员卡相关
- `ApiRootUrl_Home` → `{domain}api/home/`，商场信息、区划全量
- `ApiRootUrl_LiteApp` → `{domain}a/liteapp/api/`，轻应用能力（直播、内容安全、小程序短码）
- `ApiRootUrl_Content` → `{domain}api/content/`，内容推荐
- URL 通用追加 `_mid=` + 商场 ID 作为 query 参数；部分接口用 `mid=` 或 `MallID` 字段在 body 中传

---

## Config/GetMallConfigByMallID
- **调用文件**：`views/shopping/home/index.js`、`views/shopping/index/index.js`、`views/shopping/product/categorylist/index.js`、`views/shopping/product/list/list.js`、`views/shopping/product/search/index.js`、`views/shopping/product/shoplist/list.js`、`views/shopping/order/list/index.js`、`views/shopping/user/shoppingcart/index.js`、`views/shopping/product/detail/detail.js`
- **调用方法**：`getSeachConfig`、`getMallConfig`
- **所属模块**：首页/商品列表/搜索/订单列表/购物车/商品详情
- **触发时机**：页面 `onLoad` 时调用，用于获取商场配置（搜索默认文案、客服状态、购物车引导链接、公告文案等）
- **请求参数**：URL Query `_mid`(number, 商场 ID)，detail.js 追加 `_sid`(商户 ID)
- **关键字段**：`SearchDefault`、`CustServiceStatus`、`CartGuideLink`、`NoticeText`
- **业务用途**：设置搜索框 placeholder、客服入口可见性、购物车空态跳转链接、商品详情页顶部公告跑马灯

---

## Config/GetMallCustomName
- **调用文件**：`views/shopping/index/index.js`、`views/shopping/product/detail/detail.js`、`views/shopping/components/mc-postershow/mc-postershow.js`
- **调用方法**：`getMallCustomName`
- **所属模块**：首页/商品详情/海报组件
- **触发时机**：页面初始化或生成海报时调用，获取商场自定义商城名称
- **请求参数**：URL Query `_mid`(number, 商场 ID)
- **关键字段**：返回字符串为商城名称
- **业务用途**：设置导航栏标题、海报商城标题，空时降级为「到家电商」

---

## Config/Mall/Qualify
- **调用文件**：`views/shopping/shopqulification/index.js`
- **调用方法**：`getdata`
- **所属模块**：商场资质
- **触发时机**：页面 `onLoad` 后调用，无 shopid 时拉取商场资质
- **请求参数**：`MallID`(number, 商场 ID)
- **关键字段**：`Desc`(资质描述 HTML)
- **业务用途**：渲染商场资质富文本页面

---

## Config/Shop/Qualify
- **调用文件**：`views/shopping/shopqulification/index.js`
- **调用方法**：`getdata`
- **所属模块**：商户资质
- **触发时机**：页面 `onLoad` 后调用，URL 带 shopid 时拉取商户资质
- **请求参数**：`MallID`(number, 商场 ID)、`shopId`(number, 商户 ID)
- **关键字段**：`Desc`(资质描述 HTML)
- **业务用途**：渲染商户资质富文本页面

---

## Template/GetFocusPhoto
- **调用文件**：`views/shopping/index/index.js`、`views/shopping/product/search/index.js`
- **调用方法**：`getswiperList`、`getRecomendData`
- **所属模块**：首页/搜索页
- **触发时机**：页面 `onLoad` 时调用，拉取顶部焦点图轮播
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`ftype`(number, 1 首页、3 搜索页)
- **关键字段**：`PhotoInfoList[].Photo`、`TargetPageType`（1 商品列表、2 商品详情）、`CategoryID`、`ActivityID`、`Name`、`Url`
- **业务用途**：渲染顶部轮播图，根据 `TargetPageType` 拼接跳转链接

---

## shop/getshowshopList
- **调用文件**：`views/shopping/index/index.js`、`views/shopping/product/shoplist/list.js`
- **调用方法**：`getdtoList`、`getShops`
- **所属模块**：首页/商户列表
- **触发时机**：首页 `onLoad` 拉品牌推荐（ps=8）；商户列表页 `onLoad` 及上拉加载更多
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`pi`(number, 页码)、`ps`(number, 每页数量)、`shopName`(string, 搜索关键字)
- **关键字段**：`ShowShopConfigModelList[].ShopID`、`ShopName`、`ShopLogo`、`LinkType`（1 外卖跳转）、`ShowShopTitle`、`ShowShopCount`、`IsShowShopList`
- **业务用途**：渲染首页品牌推荐横栏与商户列表页；外卖商户跳转到外卖平台

---

## Chosen/GetList
- **调用文件**：`views/shopping/index/index.js`、`views/shopping/chosen/list/list.js`
- **调用方法**：`getCategory`、`getShops`
- **所属模块**：首页/精选列表
- **触发时机**：首页 `onLoad` 拉分类与精选商品；精选列表页 `onLoad` 按 `cid` 拉对应分类商品
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`cid`(number, 精选分类 ID, 0 表示全部)
- **关键字段**：`ChosenCategoryList`（顶部分类）、`ProductCategoryList`（精选商品分组）、`ProductCategoryList[].DisplayType`（1 矩阵、2 平铺）、`ProductList`、`Photo_Decorate`
- **业务用途**：渲染首页分类导航与精选商品矩阵/平铺样式；点击跳转商品详情或外部链接

---

## lapp/gethomepage
- **调用文件**：`views/shopping/product/categorylist/index.js`
- **调用方法**：`getBottomMenu`
- **所属模块**：分类页底部菜单
- **触发时机**：分类页 `onLoad` 时调用，拉取底部 Tab 菜单配置
- **请求参数**：`MallID`(number, 商场 ID)、`PageType`(number, 固定 5)、`Platform`(number, 固定 0)
- **关键字段**：返回 JSON 字符串需 `JSON.parse`，`Page.BottomMenu.ItemList[].Name`、`Url`
- **业务用途**：渲染分类页底部 5 个 Tab（首页/分类/购物车/我的订单/个人中心）；失败时降级为默认 Tab

---

## Category/GetParentCategoryList
- **调用文件**：`views/shopping/product/categorylist/index.js`
- **调用方法**：`getCategory`
- **所属模块**：商品分类
- **触发时机**：分类页 `onLoad` 时调用，拉取一级分类列表
- **请求参数**：URL Query `_mid`(number, 商场 ID)
- **关键字段**：`ID`、`Name`、`Picture`、`SysfunctionResUrl`
- **业务用途**：渲染分类页左侧一级分类导航，默认选中第一个并加载右侧二级分类

---

## Category/GetChildrenCategoryList
- **调用文件**：`views/shopping/product/categorylist/index.js`、`views/shopping/product/list/list.js`
- **调用方法**：`getcategoryData`、`getCategory`
- **所属模块**：商品分类/商品列表
- **触发时机**：点击一级分类切换右侧二级分类；商品列表页 `onLoad` 带 parentID 时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`parentID`(number, 一级分类 ID)
- **关键字段**：`ID`、`Name`、`Picture`、`SysfunctionResUrl`
- **业务用途**：渲染二级分类网格；商品列表页用于切换分类 Tab 后加载商品

---

## Product/GetProductList
- **调用文件**：`views/shopping/product/list/list.js`
- **调用方法**：`getShops`
- **所属模块**：商品列表
- **触发时机**：商品列表页 `onLoad`、切换分类、滚动上拉加载更多时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`categoryId`(number, 分类 ID)、`typeId`(number, 排序类型)、`pi`(number, 页码)、`ps`(number, 每页数量)、`pNameLike`(string, 搜索关键字)、`_sid`(number, 商户 ID)；body `refids`(array)、`refType`(number)、`includeCommon`(boolean)
- **关键字段**：`ProducList[].ID`、`PhotoDefault`、`ShopID`、`PromotionTypeList`
- **业务用途**：渲染商品瀑布流列表；支持商户维度与分类维度筛选

---

## Product/GetList
- **调用文件**：`views/shopping/product/search/index.js`
- **调用方法**：`suggestJS`
- **所属模块**：商品搜索
- **触发时机**：用户在搜索页输入关键字时调用（旧版搜索建议）
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`categoryId`(number, 固定 -1)、`typeId`(number, 固定 1)、`pi`(number, 固定 1)、`ps`(number, 固定 100)、`pNameLike`(string, 关键字)、`_sid`(number, 商户 ID)
- **关键字段**：`ProducList[].ID`、`PhotoDefault`、`ShopID`
- **业务用途**：渲染搜索建议下拉列表，点击跳转商品详情

---

## Product/Search
- **调用文件**：`views/shopping/searchresult/list.js`
- **调用方法**：`getShops`
- **所属模块**：搜索结果
- **触发时机**：搜索结果页 `onLoad` 及上拉加载更多时调用
- **请求参数**：`MallID`(number, 商场 ID)、`PageIndex`(number, 页码)、`PageSize`(number, 每页数量)、`KeyWord`(string, 关键字)、`SortType`(number, 排序类型)、`sourceType`(number, 搜索来源)
- **关键字段**：`Products[].ID`、`PhotoDefault`、`ShopID`、`Shops[].ID`、`ShopName`、`Logo`、`Products`
- **业务用途**：渲染商品+商户混合搜索结果，商户卡片下展示该商户的命中商品

---

## SmartSearch/SmartSearch
- **调用文件**：`views/shopping/product/search/index.js`
- **调用方法**：`smartSearch`
- **所属模块**：智能搜索
- **触发时机**：用户在搜索页输入关键字时实时调用（防抖由组件控制）
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`categoryId`(number, 固定 -1)、`pi`(number, 固定 1)、`ps`(number, 固定 100)、`pNameLike`(string, 关键字)、`sourceType`(number, 搜索来源)、`_sid`(number, 商户 ID)
- **关键字段**：`SearchList[].SearchResultType`（1 商品、2 商户）、`ID`、`Name`
- **业务用途**：渲染智能搜索下拉建议，商品跳详情、商户跳商户商品列表

---

## product/xkcun/getlist
- **调用文件**：`views/shopping/shareproductlist/list.js`
- **调用方法**：`getShops`
- **所属模块**：共享商品列表
- **触发时机**：共享商品列表页 `onLoad` 及上拉加载更多时调用
- **请求参数**：`MallId`(number, 商场 ID)、`SortType`(number, 排序)、`PageIndex`(number, 页码)、`PageSize`(number, 每页数量)、`refids`(array)、`PrceId`(number, 省 ID)、`CityId`(number, 市 ID)、`AreaId`(number, 区 ID)、`includeCommon`(boolean)
- **关键字段**：`ID`、`PhotoDefault`、`ShopID`
- **业务用途**：渲染按地区筛选的现库存共享商品列表

---

## product/xkcun/getsuitshops
- **调用文件**：`views/shopping/components/mc-fitshop/mc-fitshop.js`
- **调用方法**：`getData`
- **所属模块**：适用门店组件
- **触发时机**：商品详情页用户点击「适用门店」时由父组件传入定位数据后调用
- **请求参数**：`productId`(number, 商品 ID)、`Lng`(number, 经度)、`Lat`(number, 纬度)
- **关键字段**：`SuitShops[].ShopPhoto`、`Name`、`Address`、`Distance`、`Lat`、`Lng`、`Telphone`、`Count`
- **业务用途**：渲染商品适用门店弹层，支持点击拨号与导航

---

## product/get/detail
- **调用文件**：`views/shopping/product/detail/detail.js`、`views/shopping/user/shoppingcart/index.js`
- **调用方法**：`getDetailAsyn`、`getdetail`
- **所属模块**：商品详情/购物车
- **触发时机**：商品详情页 `onLoad` 拉主数据；购物车切换规格时按 ProductID 拉详情
- **请求参数**：`id`(number, 商品 ID)、`mallId`(number, 商场 ID)、`supportSeckill`(boolean, 是否带秒杀)、`supportGA`(boolean, 是否带拼团)、`Version`(number, 固定 2)、`seckillID`(number, 秒杀场次 ID)、`gaID`(number, 拼团活动 ID)
- **关键字段**：`ProductName`、`PhotoDefault`、`SkuList`、`PropertyValueList`、`ShopID`、`MarketPrice`、`SeckillID`、`GroupActivityID`、`HasSeckillPreview`、`OnGroupingType`、`GroupSTime`
- **业务用途**：渲染商品详情主图、价格、SKU 选择器、促销标签；购物车用于切换规格后更新库存与限购

---

## product/get/promotion
- **调用文件**：`views/shopping/product/detail/detail.js`
- **调用方法**：`getDetailPromotionList`
- **所属模块**：商品详情
- **触发时机**：商品详情页 `getdetail` 流程中先于 `getDetailAsyn` 调用
- **请求参数**：`MallID`(number, 商场 ID)、`ProductID`(number, 商品 ID)、`Version`(number, 固定 2)
- **关键字段**：`PromotionTypeList[].PromotionType`、`Title`、`Desc`
- **业务用途**：渲染商品详情页优惠活动勋章与活动说明区

---

## product/share
- **调用文件**：`views/shopping/product/detail/detailExtend.js`
- **调用方法**：`shareBtnClickEvent`
- **所属模块**：商品详情分享埋点
- **触发时机**：用户点击分享按钮时调用
- **请求参数**：`MallId`(number)、`ShopId`(number)、`ProductId`(number)、`PropertyValueIds`(string)、`ShareSource`(number)
- **业务用途**：分销分享点击行为埋点统计

---

## product/browse
- **调用文件**：`views/shopping/product/detail/detailExtend.js`
- **调用方法**：`shareURLBrowseEvent`
- **所属模块**：商品详情分享浏览埋点
- **触发时机**：通过分享链接进入商品详情页且 `ShareSource` 不为 0 时调用
- **请求参数**：`MallId`(number)、`ShopId`(number)、`ProductId`(number)、`PropertyValueIds`(string)、`ShareSource`(number)、`ShareUserNo`(string)
- **业务用途**：分销链接浏览行为埋点统计

---

## Order/DisPermanentBinding
- **调用文件**：`views/shopping/product/detail/detail.js`
- **调用方法**：`bindDisUser`
- **所属模块**：商品详情分销绑定
- **触发时机**：通过分销链接进入详情页且用户已登录时调用
- **请求参数**：`MallID`(number, 商场 ID)、`DistributerNo`(string, 分销人 NO)
- **业务用途**：将当前用户与分销人永久绑定，后续成交归属该分销人

---

## Distribution/StartDisShare
- **调用文件**：`views/shopping/product/detail/detail.js`
- **调用方法**：`getUserDisNo`
- **所属模块**：商品详情分销
- **触发时机**：商品详情页 `onLoad` 时若用户已登录则调用
- **请求参数**：无 body
- **关键字段**：`DistributerNo`(分销人 NO)
- **业务用途**：获取当前用户的分销 NO，用于生成分销分享链接

---

## userinfo/GetUserNo
- **调用文件**：`views/shopping/product/detail/detail.js`
- **调用方法**：`getShareUID`
- **所属模块**：商品详情分享
- **触发时机**：商品详情页加载时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)
- **关键字段**：`CustomNo`(用户自定义分享 NO)
- **业务用途**：获取用户分享 NO 用于生成分享小程序码

---

## Order/OrderPreCheck
- **调用文件**：`views/shopping/product/detail/detail.js`
- **调用方法**：`getShoppingCanBuy`
- **所属模块**：商品详情购买校验
- **触发时机**：进入详情页或点击立即购买/加购物车前调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`productId`(number, 商品 ID)、`skuid`(string, 选中 SKU ID 集合)
- **关键字段**：`IsSucess`、`message`、`mtitle`、`needopencard`
- **业务用途**：校验会员限购、需开卡等购买资格；`needopencard` 时跳开卡页，`IsSucess=false` 时弹确认框

---

## Userinfo/AddShoppingCart
- **调用文件**：`views/shopping/product/detail/detail.js`
- **调用方法**：`gotoCart`（加入购物车分支）
- **所属模块**：商品详情加购
- **触发时机**：用户在 SKU 弹层选择规格后点击「加入购物车」
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`sid`(number, 商户 ID)、`productId`(number)、`propertyValueIds`(string)、`quantity`(number)、`backupfield1`(string, 分销 NO)、`backupfield2`(string, 直播间 ID)、`seckillid`(number, 秒杀场次)、`distributerNo`(string)、`daid`(number, 分销活动 ID)、`channelCode`(string)
- **关键字段**：返回 `m` 为 1 表示成功
- **业务用途**：加入购物车成功后更新角标数量；320 错误码跳登录

---

## Userinfo/AddShoppingCartBatch
- **调用文件**：`views/shopping/order/detail/index.js`、`views/shopping/order/list/index.js`
- **调用方法**：`buyAgain`
- **所属模块**：订单详情/订单列表再买一次
- **触发时机**：用户点击「再次购买」时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`sid`(number, 商户 ID)、`itemsStr`(string, JSON 数组：`propertyValueIds`、`productId`、`quantity`)
- **关键字段**：`m` 为 1 表示成功；`m=50004` 表示会员卡等级限制
- **业务用途**：将订单商品批量加入购物车后跳转购物车页；外卖订单跳外卖平台

---

## Promotion/GetReceiveCouponList
- **调用文件**：`views/shopping/product/detail/detail.js`、`views/shopping/user/shoppingcart/index.js`
- **调用方法**：`getShopCoupon`
- **所属模块**：商品详情/购物车
- **触发时机**：商品详情页加载商户券；购物车切换商户时拉该商户可领券
- **请求参数**：`shopIds`(array, 商户 ID 数组)、`productIds`(array, 商品 ID 数组, 详情页用)
- **关键字段**：`[].RightsID`、`Title`、`Price`、`Desc`
- **业务用途**：渲染商户可领优惠券列表

---

## Promotion/UserGetCoupon
- **调用文件**：`views/shopping/product/detail/detail.js`、`views/shopping/user/shoppingcart/index.js`
- **调用方法**：`userGetCoupon`（节流包装）
- **所属模块**：商品详情/购物车领券
- **触发时机**：用户点击「立即领取」按钮
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`id`(number, 优惠券 ID)、`openid`(string, 小程序 OpenID)
- **关键字段**：`m` 为 1 表示成功
- **业务用途**：领取优惠券后刷新可领券列表

---

## Comment/GetList
- **调用文件**：`views/shopping/product/detail/detail.js`、`views/shopping/product/commentlist/index.js`
- **调用方法**：`getCommentList`
- **所属模块**：商品详情/评论列表
- **触发时机**：商品详情页配置未隐藏评论时调用；评论列表页 `onLoad` 及上拉加载
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`productID`(number, 商品 ID)、`pi`(number, 页码)、`ps`(number, 每页数量, 固定 10)、`shopID`(number, 商户 ID)
- **关键字段**：`[].NickName`、`Avatar`、`CommentTime`、`Content`、`Score`、`PhotoList[].Url`
- **业务用途**：渲染商品评论列表，头像/昵称脱敏处理

---

## Comment/AddProductComment
- **调用文件**：`views/shopping/product/commentadd/index.js`
- **调用方法**：`addComment`
- **所属模块**：评价提交
- **触发时机**：用户填写评价并通过内容安全校验后提交
- **请求参数**：`CommentList`(array, 每项含 `Score`、`Content`、`MallID`、`ShopID`、`OrderID`、`OrderDetailID`、`OrderNo`、`RefID`、`RefName`、`CommitType`(固定 1)、`PhotoList[].Url`)
- **关键字段**：`m` 为 1 表示成功
- **业务用途**：提交商品评价成功后跳订单列表

---

## SecCheck/MsgSecCheck
- **调用文件**：`views/shopping/product/commentadd/index.js`
- **调用方法**：`msgSecChack`
- **所属模块**：评价内容安全
- **触发时机**：提交评价前对每条评价内容并发调用
- **请求参数**：`MallID`(number, 商场 ID)、`MsgContent`(string, 评价内容)
- **关键字段**：`m` 为 1 表示通过
- **业务用途**：微信内容安全校验，全部通过后才提交评价

---

## Order/GetDetail
- **调用文件**：`views/shopping/order/detail/index.js`、`views/shopping/product/commentadd/index.js`
- **调用方法**：`getdata`
- **所属模块**：订单详情/评价页
- **触发时机**：订单详情页 `onShow` 调用；评价页 `onLoad` 拉可评价商品
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`orderId`(number)、`orderTradeId`(number)、`orderTradeNo`(string)
- **关键字段**：`[0].ShopID`、`OrderStatus`、`OrderType`（2 拼团、3 外卖）、`OrderDetailSModelList[].ProductPhoto`、`IsAllowReturn`、`ReturnOrderStatus`、`GroupOrderDetail`、`PayRemainTime`、`ReceiptRemainTime`
- **业务用途**：渲染订单详情、订单状态倒计时、退款按钮文案；评价页提取可评价商品列表

---

## Order/GetOrderDetailById
- **调用文件**：`views/shopping/order/applyrefund/index.js`
- **调用方法**：`getdata`
- **所属模块**：申请退款
- **触发时机**：申请退款页 `onLoad` 时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`orderDetailId`(number, 订单明细 ID)
- **关键字段**：`ProductPhoto`、`SalePrice`、`Points`、`MaxRefundQuantity`、`CanRefundSingle`、`PointsCashTips`
- **业务用途**：渲染退款商品信息与可退数量上限

---

## Order/GetApplyReason
- **调用文件**：`views/shopping/order/applyrefund/index.js`
- **调用方法**：`getRefundReason`
- **所属模块**：申请退款
- **触发时机**：申请退款页 `onLoad` 时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`orderDetailId`(number, 订单明细 ID)
- **关键字段**：`ApplyReasonList[].ApplyReasonId`、`ReasonName`
- **业务用途**：渲染退款原因下拉选择

---

## Order/GetReturnPrice
- **调用文件**：`views/shopping/order/applyrefund/index.js`
- **调用方法**：`calculate`
- **所属模块**：申请退款
- **触发时机**：用户加减退款数量时调用
- **请求参数**：`MallId`(number, 商场 ID)、`OrderID`(number)、`OrderDetailId`(number)、`BackQty`(number, 退款数量)
- **关键字段**：`ReturnPrice`、`ReturnPoints`
- **业务用途**：实时计算退款金额与退还积分

---

## Order/ApplyReturnOrder
- **调用文件**：`views/shopping/order/applyrefund/index.js`
- **调用方法**：`submit`
- **所属模块**：申请退款
- **触发时机**：用户点击「提交」按钮，先获取订阅消息授权（msgkey=404）后调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`orderDetailId`(number)、`orderId`(number)、`backQuantity`(number)、`returnNote`(string, 备注)、`returnReason`(string)、`returnReasonId`(number)、`toShoppingCart`(boolean, 是否退回购物车)、`msgAuthApplyId`(string, 订阅消息业务 ID)
- **关键字段**：`d.ID`(退款单 ID)
- **业务用途**：提交退款申请后跳转退款详情页

---

## Order/GetApplyReturnOrderDetail
- **调用文件**：`views/shopping/order/applyrefunddetail/index.js`
- **调用方法**：`getdata`
- **所属模块**：退款详情
- **触发时机**：退款详情页 `onLoad` 调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`orderId`(number)、`returnOrderId`(number)
- **关键字段**：`ReturnOrderStatus`（1 待审核、2 驳回、3 通过、8 已发货等）、`ReturnAmount`、`ReturnBonus`、`ReturnReason`、`RejectReason`、`AutoRejectTime`、`UserDeliveryTime`、`ReturnedTime`、`OrderNo`、`ShopName`
- **业务用途**：渲染退款进度条、退款金额、驳回原因、用户发货入口

---

## Order/CheckOrderForReturn
- **调用文件**：`views/shopping/order/applyrefunddetail/index.js`、`views/shopping/order/detail/index.js`
- **调用方法**：`gotoPageApply`
- **所属模块**：退款资格校验
- **触发时机**：用户点击「申请售后/申请退款」且订单状态为已收货（OrderStatus=8）时调用
- **请求参数**：`orderId`(number)、`orderDetailId`(number)
- **关键字段**：`IsAllowReturn`(boolean)、`Msg`(不允许原因)
- **业务用途**：超过 15 天的订单拦截退款申请；不允许时 Toast 提示，允许时跳退款页

---

## Order/UserDelivered
- **调用文件**：`views/shopping/order/applyrefunddetail/index.js`
- **调用方法**：`hideRefuseConModal`（confirmType=2 分支）
- **所属模块**：退款详情
- **触发时机**：用户填写快递单号后点击确认
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`eCompany`(number, 快递公司 ID)、`returnOrderId`(number)、`eNumber`(string, 快递单号)
- **业务用途**：提交用户发货信息后刷新退款详情

---

## Order/CancelReturnOrder
- **调用文件**：`views/shopping/order/applyrefunddetail/index.js`
- **调用方法**：`hideRefuseConModal`（confirmType=1 分支）
- **所属模块**：退款详情
- **触发时机**：用户点击「撤销退款申请」
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`returnOrderId`(number)
- **业务用途**：撤销退款申请后刷新详情

---

## Express/GetCompanys
- **调用文件**：`views/shopping/order/applyrefunddetail/index.js`
- **调用方法**：`getexpressdata`
- **所属模块**：退款详情
- **触发时机**：退款详情页 `onLoad` 时调用，准备快递公司列表
- **请求参数**：URL Query `_mid`(number, 商场 ID)
- **关键字段**：`[].ID`、`Name`
- **业务用途**：渲染用户发货时的快递公司选择

---

## Express/GetExpressFollowByExpressNumber_New
- **调用文件**：`views/shopping/order/logistics/index.js`
- **调用方法**：`getData`
- **所属模块**：物流轨迹
- **触发时机**：物流轨迹页 `onLoad` 及切换快递公司时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`orderId`(number)、`returnOrderId`(number)、`expressId`(number, 选中的快递 ID, 0 表示默认)
- **关键字段**：`ExpressInfoList[].ID`、`Name`、`ExpressFollowList[].FollowTime`、`ExpressContext`、`IsSign`
- **业务用途**：渲染快递公司 Tab 与物流轨迹时间线，联系电话自动转换为可点击链接

---

## Express/ExpressParser
- **调用文件**：`views/shopping/address/add/index.js`
- **调用方法**：`handleCopyData`
- **所属模块**：地址新增
- **触发时机**：用户点击「粘贴地址」读取剪贴板后调用
- **请求参数**：`MallID`(number, 商场 ID)、`Address`(string, 剪贴板文本)
- **关键字段**：`Name`、`Phone`、`Address`、`Province.ID`、`City.ID`、`Area.ID`、`Town.ID`
- **业务用途**：智能解析剪贴板地址文本，自动填充收货人、电话、省市区

---

## Region/GetListV2
- **调用文件**：`views/shopping/address/add/index.js`
- **调用方法**：`getRegionData`
- **所属模块**：地址新增
- **触发时机**：地址页首次需要区划数据时调用，结果缓存在模块变量
- **请求参数**：无 body
- **关键字段**：`[{code, name, sub:[...]}]` 多级嵌套
- **业务用途**：根据名称匹配区划 code（微信地址、剪贴板解析地址的省市名转 code）

---

## Region/GetChildren
- **调用文件**：`views/shopping/components/mc-address-picker/mc-address-picker.js`
- **调用方法**：`getRegionData`、`getFinishResult`
- **所属模块**：地址选择器组件
- **触发时机**：地址选择器每层级展开时按 parentID 拉取下级
- **请求参数**：URL Query `parentID`(number, 父级 ID)、`type`(number, 固定 1)
- **关键字段**：`r[].ID`、`Name`、`Depth`、`ZipCode`
- **业务用途**：渲染省/市/区/街道四级联动选择器，街道层级追加「暂不选择」选项

---

## Region/GetLocation
- **调用文件**：`views/shopping/components/mc-letters/mc-letters.js`
- **调用方法**：`getLocationletters`
- **所属模块**：城市字母选择组件
- **触发时机**：用户授权定位后调用
- **请求参数**：`Lat`(number, 纬度)、`Ing`(number, 经度, 字段名拼写为 Ing)
- **关键字段**：`Prce`、`City`、`Area`、`PrceId`、`CityId`、`AreaId`、`all`(是否全国)
- **业务用途**：定位当前城市并回调给父组件

---

## Region/GetListByInitial
- **调用文件**：`views/shopping/components/mc-letters/mc-letters.js`
- **调用方法**：`getData`
- **所属模块**：城市字母选择组件
- **触发时机**：城市选择弹层展开时调用
- **请求参数**：无 body
- **关键字段**：`[].Initial`、`Regions[].Prce`、`City`、`Area`、`PrceId`、`CityId`、`AreaId`
- **业务用途**：渲染按首字母分组的城市列表

---

## Region/Search
- **调用文件**：`views/shopping/components/mc-letters/mc-letters.js`
- **调用方法**：`smartSearch`
- **所属模块**：城市字母选择组件
- **触发时机**：用户在城市选择器搜索框输入关键字
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`Keyword`(string, 关键字)
- **关键字段**：`[].Prce`、`City`、`Area`、`PrceId`、`CityId`、`AreaId`
- **业务用途**：渲染城市搜索结果，高亮匹配字符

---

## UserInfo/GetUserAddressList
- **调用文件**：`views/shopping/address/manage/index.js`
- **调用方法**：`getdata`
- **所属模块**：地址管理
- **触发时机**：地址列表页 `onShow` 时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)
- **关键字段**：`GetUserAddressList[].ID`、`UserName`、`Mobile`、`Province`、`City`、`District`、`Town`、`Address`、`IsFrequent`、`IsValid`
- **业务用途**：渲染地址列表，手机号脱敏，支持左滑删除与设默认

---

## UserInfo/AddAddress
- **调用文件**：`views/shopping/address/add/index.js`
- **调用方法**：`saveaddress`（新增分支）
- **所属模块**：地址新增
- **触发时机**：用户填写完地址点击保存且 addrId=0 时调用
- **请求参数**：`mallId`(number)、`id`(number, 固定 0)、`userName`(string)、`mobile`(string)、`zipcode`(string)、`provinceId`(number)、`cityId`(number)、`districtId`(number)、`townId`(number)、`address`(string, 详细地址)、`isFrequent`(boolean)
- **关键字段**：`d`(返回新增地址 ID)
- **业务用途**：新增地址后回调父页面 `newAddressData` 并返回

---

## UserInfo/UpdateAddress
- **调用文件**：`views/shopping/address/add/index.js`
- **调用方法**：`saveaddress`（修改分支）
- **所属模块**：地址修改
- **触发时机**：用户修改地址点击保存且 addrId>0 时调用
- **请求参数**：`id`(number, 地址 ID)、`userName`(string)、`mobile`(string)、`zipcode`(string)、`provinceId`(number)、`cityId`(number)、`districtId`(number)、`townId`(number)、`address`(string)、`isFrequent`(boolean)、`mallId`(number)
- **业务用途**：修改地址后回调父页面并返回上一页

---

## UserInfo/GetByUidAndId
- **调用文件**：`views/shopping/address/add/index.js`
- **调用方法**：`getdata`
- **所属模块**：地址编辑
- **触发时机**：地址新增/编辑页 `onLoad` 带 addrId 时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`addrId`(number, 地址 ID)
- **关键字段**：`addr.UserName`、`Mobile`、`Address`、`ZipCode`、`ProvinceID`、`CityID`、`DistrictID`、`TownID`、`Province`、`City`、`District`、`Town`、`IsFrequent`
- **业务用途**：回填编辑地址表单

---

## UserInfo/SetDefault
- **调用文件**：`views/shopping/address/manage/index.js`
- **调用方法**：`setdefault`
- **所属模块**：地址管理
- **触发时机**：用户点击「设为默认地址」
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`addrId`(number, 地址 ID)
- **业务用途**：设置默认地址并刷新列表选中态

---

## userinfo/DeleteById
- **调用文件**：`views/shopping/address/add/index.js`、`views/shopping/address/manage/index.js`
- **调用方法**：`hideRefuseConModal`
- **所属模块**：地址删除
- **触发时机**：用户在地址列表或编辑页确认删除时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`addrId`(number, 地址 ID)
- **业务用途**：删除地址后刷新列表；若删除的是当前选中地址则清除 Cookie

---

## UserInfo/GetUserInvoice
- **调用文件**：`views/shopping/components/mc-invoice/mc-invoice.js`
- **调用方法**：`getInvoiceData`
- **所属模块**：发票组件
- **触发时机**：发票弹层打开时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)
- **关键字段**：`InvoiceType`（1 个人、2 单位）、`TitleType`（1 个人、2 单位）、`Title`、`TaxNO`、`Email`、`CompanyMobile`、`AddrId`、`CompanyAddress`
- **业务用途**：回填发票抬头信息，区分个人/单位切换 UI

---

## UserInfo/SaveInvoice
- **调用文件**：`views/shopping/components/mc-invoice/mc-invoice.js`
- **调用方法**：`saveInvoiceClick`
- **所属模块**：发票组件
- **触发时机**：用户填写发票信息点击保存
- **请求参数**：`TitleType`(number, 1 个人 2 单位)、`InvoiceType`(number, 1 普通 2 增值税)、`Title`(string)、`TaxNO`(string)、`Email`(string)、`CompanyMobile`(string)、`orderid`(number)、`BCOrderTradeId`(number)、`AddrId`(number) 等
- **关键字段**：`d.ID`(发票 ID)
- **业务用途**：保存发票抬头并触发 `invoiceID` 事件回传父页面

---

## order/GetOrderInvoice
- **调用文件**：`views/shopping/invoicedetail/invoicedetail.js`
- **调用方法**：`getinvoicedata`
- **所属模块**：发票详情
- **触发时机**：发票详情页 `onLoad` 时调用
- **请求参数**：`OrderID`(number, 订单 ID)、`MallID`(number, 商场 ID)
- **关键字段**：`Amount`、`InvoiceType`、`InvoiceConent`、`InvoiceTitle`、`TaxNo`、`CompanyAddress`、`CompanyMobile`、`ApplyTime`、`OrderStatus`、`OrderNo`、`OrderTime`、`Products[].Photo`、`InvoiceStatus`（1 申请中、10 成功、20 失败）、`InvoiceFailMsg`、`SupportVATInvoice`、`VATInvoiceTips`
- **业务用途**：渲染发票详情页头部信息、商品列表、底部订单信息与开票状态文案

---

## order/OrderConfirm
- **调用文件**：`views/shopping/order/confirm/index.js`
- **调用方法**：`getdata`（confirmType≠1 分支）
- **所属模块**：订单确认
- **触发时机**：确认订单页 `onLoad` 时调用
- **请求参数**：URL Query `_mid`、`propertyValueIds`、`productId`、`quantity`、`addrId`、`backupfield1`(分销)、`backupfield2`(直播间)、`supportSeckill=true`、`shoppingCartIdsStr`
- **关键字段**：`judge.isOneExistsLogistics`、`addr`(默认地址)、`ol`(商品行)、`config.SupportInvoice`、`showType`（30 外卖、40 充值）、`rechargeMobile`、`promotionTips`
- **业务用途**：初始化确认订单页商品、地址、配送方式、发票开关、积分抵扣等

---

## Group/GroupOrderConfirm
- **调用文件**：`views/shopping/order/confirm/index.js`
- **调用方法**：`getdata`（confirmType=1 分支）
- **所属模块**：拼团订单确认
- **触发时机**：拼团确认订单页 `onLoad` 时调用
- **请求参数**：URL Query `_mid`、`propertyValueIds`、`productId`、`quantity`、`addrId`；body `gaID`(number, 拼团活动 ID)、`gLadderID`(number, 阶梯 ID)、`gOrderID`(number, 团 ID)
- **关键字段**：同 `order/OrderConfirm`
- **业务用途**：初始化拼团确认订单页，含拼团阶梯价与开团/参团信息

---

## order/OrderSubmit
- **调用文件**：`views/shopping/order/confirm/index.js`
- **调用方法**：`submitOrder`（confirmType≠1 分支）
- **所属模块**：订单提交
- **触发时机**：用户点击「去支付」按钮
- **请求参数**：`shoppingCartIds`(string)、`dataSource`(number, 固定 11)、`guid`(string)、`itemsStr`(string)、`addrId`(number)、`identityName`(string, 清关姓名)、`identityNo`(string, 清关身份证)、`promotionData`(string, JSON)、`msgAuthApplyId`(string)、`RechargeMobile`(string)、`AgreementType`(number)、`DeliveryInfo`(string)、`useBonus`(number)、`userInvoiceId`(number)、`RechargeList`(array)、`GdtVid`(string, 腾讯广告)
- **关键字段**：`PayType`、`OrderPayStatus`、`PayOrderID`、`OrderTradeNo`
- **业务用途**：提交订单成功后跳支付；`m=3/800` 库存不足回首页；`m=320` 跳登录

---

## Group/GroupSubmit
- **调用文件**：`views/shopping/order/confirm/index.js`
- **调用方法**：`submitOrder`（confirmType=1 分支）
- **所属模块**：拼团订单提交
- **触发时机**：拼团确认页点击「去支付」
- **请求参数**：在 `order/OrderSubmit` 基础上追加 `gaID`、`gOrderID`、`gLadderID`
- **关键字段**：`PayType`、`OrderPayStatus`、`PayOrderID`、`OrderTradeNo`
- **业务用途**：提交拼团订单并跳支付；`m=-1` 新会员活动专享未开卡时弹确认框

---

## Order/GetPromotionPriceWithTips
- **调用文件**：`views/shopping/order/confirm/index.js`、`views/shopping/components/mc-pointsForCash/index.js`
- **调用方法**：`getpromotiondata`、`getPointforCrash`
- **所属模块**：订单确认/积分抵扣组件
- **触发时机**：确认订单页初始化、用户切换积分抵扣金额、选择优惠券时调用
- **请求参数**：`ExtendIn`(string, JSON)、`Vcodes`(array, 券码)、`DiscountList`(string, JSON)、`addrId`(number)、`type`(number, 0 默认 1 用户输入)、`UseBonus`(number, 使用积分)
- **关键字段**：`Promotions[].PromotionType`（100 秒杀、900 积分抵扣）、`PromotionPrice`、`PromotionPoints`、`UnUsedTips`、`Tips`、`OrderConfirmDeliverList`
- **业务用途**：重算订单优惠金额、配送方式；积分抵扣组件展示推荐积分与不可用提示

---

## Order/GetPromotionPriceForGroup
- **调用文件**：`views/shopping/order/confirm/index.js`、`views/shopping/components/mc-pointsForCash/index.js`
- **调用方法**：`getpromotiondata`、`getPointforCrash`
- **所属模块**：拼团订单确认/积分抵扣组件
- **触发时机**：拼团确认订单页初始化或拼团商品切换积分时调用
- **请求参数**：在 `Order/GetPromotionPriceWithTips` 基础上追加 `gaID`、`gOrderID`、`gLadderID`
- **关键字段**：同 `Order/GetPromotionPriceWithTips`
- **业务用途**：拼团订单的优惠金额重算

---

## UserInfo/GetCustomClearanceInfoByUid
- **调用文件**：`views/shopping/order/confirm/index.js`
- **调用方法**：`setCustomClear`
- **所属模块**：订单确认
- **触发时机**：确认订单页判断商品需要清关信息时调用
- **请求参数**：无 body
- **关键字段**：`IdentityName`、`IdentityNo`
- **业务用途**：自动回填用户上次填写的清关身份信息

---

## Product/GetPickUpTimeList
- **调用文件**：`views/shopping/order/confirm/index.js`
- **调用方法**：`sendPickupTimes`
- **所属模块**：订单确认自提
- **触发时机**：用户选择商户自提配送方式时调用
- **请求参数**：`MallID`(number, 商场 ID)、`ProductID`(number, 商品 ID)
- **关键字段**：`[].DateDesc`、`Items[].Desc`
- **业务用途**：渲染商品维度的自提时间选择列表

---

## takeout/product/GetPickUpTimeList
- **调用文件**：`views/shopping/order/confirm/index.js`
- **调用方法**：`sendShopPickupTimes`
- **所属模块**：订单确认外卖自提
- **触发时机**：外卖商品选择商户自提时调用
- **请求参数**：`MallID`(number, 商场 ID)、`shopId`(number, 商户 ID)、`TransportForm`(number, 配送方式)
- **关键字段**：`[].DateDesc`、`Items[].Desc`
- **业务用途**：渲染外卖商户维度的自提时间选择列表

---

## order/GetList
- **调用文件**：`views/shopping/order/list/index.js`
- **调用方法**：`getList`
- **所属模块**：订单列表
- **触发时机**：订单列表页 `onLoad`、切换 Tab、上拉加载更多时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`pi`(number, 页码)、`ps`(number, 每页数量)、`orderType`(number, 订单状态筛选)
- **关键字段**：`[].ServerTime`、`OrderType`、`OrderStatus`、`ID`、`OrderTradeNo`、`OrderDetailSModelList`、`PayRemainTime`、`couponlength`
- **业务用途**：渲染订单列表，按 ServerTime 计算本地时间差用于待支付倒计时

---

## Order/GetOrderVercode
- **调用文件**：`views/shopping/order/detail/index.js`、`views/shopping/order/list/index.js`
- **调用方法**：`showcodeToast`
- **所属模块**：订单详情/列表核销码
- **触发时机**：用户点击核销码按钮
- **请求参数**：`OrderId`(number, 订单 ID)、`MallId`(number, 商场 ID)
- **关键字段**：`[].Code`、`Status`（1 已核销、2 已退款）、`StartTime`、`EndTime`、`Photo`
- **业务用途**：渲染提货核销码弹层，生成条形码与二维码图片 URL

---

## Coupon/GetCoupon
- **调用文件**：`views/shopping/order/detail/index.js`、`views/shopping/order/list/index.js`
- **调用方法**：`pickUpCode`
- **所属模块**：订单详情/列表提货券
- **触发时机**：用户点击提货券按钮
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`oid`(number, 订单 ID)
- **关键字段**：`Coupon.VCode`
- **业务用途**：渲染提货券二维码弹层

---

## Order/ConfirmReceive
- **调用文件**：`views/shopping/order/detail/index.js`、`views/shopping/order/list/index.js`
- **调用方法**：`hideRefuseConModal`（confirmType=2 分支）、`countdown`（自动收货）
- **所属模块**：订单详情/列表
- **触发时机**：用户点击「确认收货」；倒计时结束自动确认收货
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`orderId`(number, 订单 ID 或 orderTradeId)
- **业务用途**：确认收货后刷新列表/详情

---

## Order/CancelOrder
- **调用文件**：`views/shopping/order/detail/index.js`、`views/shopping/order/list/index.js`
- **调用方法**：`hideRefuseConModal`（confirmType=1 分支）
- **所属模块**：订单详情/列表
- **触发时机**：用户点击「取消订单」
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`orderTradeId`(number, 交易订单 ID)
- **业务用途**：取消订单后返回上一页或刷新列表

---

## Order/GetPayResult
- **调用文件**：`views/shopping/order/payresult/result.js`
- **调用方法**：`getdata`
- **所属模块**：支付结果
- **触发时机**：支付结果页 `onLoad` 时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`tradeNo`(string, 订单交易号)
- **关键字段**：`PayOrderState`（3 成功）、`OrderType`（1 普通、2 拼团）、`JoinType`（1 开团、2 参团）、`GroupOrderDetail.RemainCount`、`GProductDetail`、`OrderTradeNo`
- **业务用途**：根据支付状态渲染「支付成功/失败/拼单成功」文案与跳转按钮；拼团订单拉服务器时间启动倒计时

---

## content/Recommend/GetRecommend
- **调用文件**：`views/shopping/order/payresult/result.js`
- **调用方法**：`getRecommend`
- **所属模块**：支付结果推荐
- **触发时机**：支付结果页 `onLoad` 时调用
- **请求参数**：`MallID`(number, 商场 ID)、`ModuleID`(number, 固定 3)、`SubModuleID`(number, 固定 32)、`AppId`(string)
- **关键字段**：`Photo`、`ResUrl`
- **业务用途**：渲染支付结果页底部推荐位图片

---

## seckill/getservertime
- **调用文件**：`views/shopping/index/index.js`、`views/shopping/product/detail/detail.js`、`views/shopping/order/confirm/index.js`、`views/shopping/order/payresult/result.js`、`views/shopping/user/shoppingcart/index.js`、`views/shopping/pinTuan/pinTuanProductList/pinTuanProductList.js`、`views/shopping/pinTuan/pinTuanActiveList/pinTuanActiveList.js`、`views/shopping/strike/grouplist/index.js`、`views/shopping/strike/shoplist/index.js`、`views/shopping/components/mc-pinTuan/mc-pinTuan.js`
- **调用方法**：`getServerTime`、`getServerTime1`
- **所属模块**：首页/商品详情/订单确认/支付结果/购物车/拼团/秒杀
- **触发时机**：需要本地时间校准启动倒计时的场景（秒杀、拼团、待支付、自动收货等）
- **请求参数**：无 body
- **关键字段**：`d`(服务器时间字符串)
- **业务用途**：计算本地与服务器时间差 `timeDiff`，用于秒杀/拼团/待支付倒计时显示

---

## seckill/GetPeriodList
- **调用文件**：`views/shopping/index/index.js`、`views/shopping/strike/grouplist/index.js`
- **调用方法**：`getPeriodList`
- **所属模块**：首页秒杀/秒杀列表
- **触发时机**：首页秒杀模块加载；秒杀列表页 `onLoad` 时调用
- **请求参数**：URL Query `mid`(number, 商场 ID)、`activityDate`(string, 当天日期)
- **关键字段**：`[].period`、`startTime`、`endTime`
- **业务用途**：渲染秒杀场次 Tab（抢购中/即将开始/已结束/预告）

---

## Seckill/GetIndex
- **调用文件**：`views/shopping/index/index.js`
- **调用方法**：`getCustomeSkillList`
- **所属模块**：首页秒杀
- **触发时机**：首页秒杀模块加载时调用
- **请求参数**：URL Query `mid`(number, 商场 ID)、`ps`(number, 固定 7)
- **关键字段**：`IsDisplayIndex`、`Activities[].Id`、`Name`
- **业务用途**：判断秒杀是否在首页展示；渲染秒杀活动 Tab，超过 6 个展示「查看更多」

---

## Seckill/GetActiviy
- **调用文件**：`views/shopping/index/index.js`、`views/shopping/strike/shoplist/index.js`
- **调用方法**：`getSkillItem`、`getList`（skillType=2 分支）
- **所属模块**：首页秒杀/秒杀商品列表
- **触发时机**：首页秒杀 Tab 切换；秒杀商品列表页 skillType=2 时调用
- **请求参数**：URL Query `mid`(number, 商场 ID)、`seckillId`(number, 秒杀活动 ID)、`pi`(number, 页码)、`ps`(number, 每页数量)
- **关键字段**：`Products[].ProductID`、`PhotoDefault`、`SeckillID`、`PropertyValueIds`、`TimeType`
- **业务用途**：渲染秒杀活动商品列表与倒计时

---

## Seckill/GetActiviyList
- **调用文件**：`views/shopping/strike/grouplist/index.js`
- **调用方法**：`getListCustome`、`getList`（type=2 分支）
- **所属模块**：秒杀列表
- **触发时机**：秒杀列表页 skillType=2 时加载与翻页
- **请求参数**：URL Query `mid`(number, 商场 ID)、`pi`(number, 页码)、`ps`(number, 固定 10)
- **关键字段**：`[].ActivityTime`、`TimeType`、`Products`
- **业务用途**：渲染秒杀活动列表（按活动时间分组）

---

## seckill/GetList
- **调用文件**：`views/shopping/strike/grouplist/index.js`
- **调用方法**：`getListPre`、`getList`（type=1 分支）
- **所属模块**：秒杀列表
- **触发时机**：秒杀列表页 skillType=1 时加载与翻页
- **请求参数**：URL Query `mid`(number, 商场 ID)、`beginDate`(string)、`endDate`(string)、`pi`(number, 页码)、`ps`(number, 固定 10)、`period`(number, 场次)
- **关键字段**：`[].Products[].ProductID`、`SeckillID`、`PropertyValueIds`、`PhotoDefault`
- **业务用途**：渲染秒杀预告与按场次商品列表

---

## seckill/GetProductListBySeckillID
- **调用文件**：`views/shopping/strike/shoplist/index.js`
- **调用方法**：`getList`（skillType=1 分支）
- **所属模块**：秒杀商品列表
- **触发时机**：秒杀商品列表页 skillType=1 时加载与翻页
- **请求参数**：URL Query `mid`(number, 商场 ID)、`seckillID`(number)、`pi`(number)、`ps`(number, 固定 10)
- **关键字段**：`Products`、`Name`、`Period`、`ActivityDate`
- **业务用途**：渲染秒杀商品列表与场次信息

---

## seckill/index
- **调用文件**：`views/shopping/index/index.js`
- **调用方法**：`getPreGoodsList`、`getAllPeriodList`
- **所属模块**：首页秒杀预告
- **触发时机**：首页秒杀模块加载拉预告；切换秒杀场次 Tab 时调用
- **请求参数**：URL Query `mid`(number, 商场 ID)、`beginDate`(string)、`endDate`(string)、`period`(number, 场次, 非预告时传)
- **关键字段**：`d2.IsDisplayIndex`、`d[].ProductID`、`SeckillID`、`PropertyValueIds`
- **业务用途**：判断是否有秒杀预告；渲染选中场次的商品列表

---

## Group/Index
- **调用文件**：`views/shopping/index/index.js`
- **调用方法**：`getPinTuanList`
- **所属模块**：首页拼团
- **触发时机**：首页 `onLoad` 时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`maxSize`(number, 固定 6)
- **关键字段**：`Title`、`SubTitle`、`GroupItems[].ProductID`、`GAID`、`PropertyValueIds`、`PhotoDefault`、`JoinCount`
- **业务用途**：渲染首页拼团区块（最多 6 个商品）

---

## Group/GetList
- **调用文件**：`views/shopping/pinTuan/pinTuanActiveList/pinTuanActiveList.js`
- **调用方法**：`getPinTuanAcitveList`（pageType≠1 分支）
- **所属模块**：拼团活动列表
- **触发时机**：拼团活动列表页 `onLoad` 及上拉加载
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`pageSize`(number, 固定 6)、`pi`(number, 页码)、`ps`(number, 固定 10)
- **关键字段**：`DAList`/`GroupItems[].ProductID`、`GAID`、`PropertyValueIds`、`PhotoDefault`、`JoinCount`
- **业务用途**：渲染拼团活动列表

---

## Group/GetGAByID
- **调用文件**：`views/shopping/pinTuan/pinTuanProductList/pinTuanProductList.js`
- **调用方法**：`getPinTuanAcitveList`（pageType≠1 分支）
- **所属模块**：拼团活动详情商品列表
- **触发时机**：拼团活动详情页 `onLoad` 及上拉加载
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`pi`(number)、`ps`(number)、`id`(number, 拼团活动 ID `gaid`)
- **关键字段**：`GA.GroupItems`
- **业务用途**：渲染拼团活动下的商品列表

---

## Group/GroupOrderSummary
- **调用文件**：`views/shopping/components/mc-pinTuan/mc-pinTuan.js`
- **调用方法**：`getPinTuanOrderSummary`
- **所属模块**：拼团组件
- **触发时机**：拼团商品详情打开规格弹层后延迟 3 秒调用
- **请求参数**：URL Query `pid`(number, 商品 ID)、`propertyValueIds`(string)、`_mid`(number, 商场 ID)
- **关键字段**：`TotalJoined`、`GAID`、`GroupLadderList[].GLadderID`、`JoinCount`
- **业务用途**：渲染「X 人正在拼单」弹层，选中人数最多的阶梯

---

## Group/GroupOrderListByLadder
- **调用文件**：`views/shopping/components/mc-pinTuan/mc-pinTuan.js`
- **调用方法**：`getLadderOrderList`
- **所属模块**：拼团组件
- **触发时机**：`GroupOrderSummary` 返回后按选中阶梯调用
- **请求参数**：URL Query `pid`(number)、`propertyValueIds`(string)、`_mid`(number)、`gaID`(number)、`gaLadderID`(number)、`pi`(固定 1)、`ps`(固定 10)、`uid`(number)
- **关键字段**：`GroupOrders[].LeaderAvatar`、`LeaderName`、`RemainCount`、`EndTime`
- **业务用途**：渲染可参团列表，点击参团进入规格弹层

---

## Group/GroupOrderDetail
- **调用文件**：`views/shopping/components/mc-pinTuan/mc-pinTuan.js`
- **调用方法**：`getPinOrderInfor`
- **所属模块**：拼团组件
- **触发时机**：用户从分享链接进入带 gorderid 的拼团详情时调用
- **请求参数**：URL Query `gOrderID`(number)、`_mid`(number)、`uid`(number)
- **关键字段**：`groupOrderDetail.LeaderAvatar`、`LeaderName`、`JoinList`、`RemainCount`、`EndTime`
- **业务用途**：渲染拼单详情弹层（含团长、参团人、剩余名额、倒计时）

---

## Group/GroupJoinStyles
- **调用文件**：`views/shopping/components/mc-pinTuan/mc-pinTuan.js`
- **调用方法**：`getPinOrderDetail`
- **所属模块**：拼团组件
- **触发时机**：用户点击「开团/参团」打开规格弹层时调用
- **请求参数**：URL Query `pid`(number)、`_mid`(number)、`uid`(number)、`gorderID`(number, 0 开团)、`gaID`(number)
- **关键字段**：`GroupJoinStyleList`、`PropertyValueList`、`pintype`（1 参团）
- **业务用途**：渲染拼团 SKU 规格选择器；`m=5003` 时跳开卡页

---

## Distribution/GetList
- **调用文件**：`views/shopping/pinTuan/pinTuanActiveList/pinTuanActiveList.js`
- **调用方法**：`getPinTuanAcitveList`（pageType=1 分支）
- **所属模块**：分销活动列表
- **触发时机**：分销活动列表页 `onLoad` 及上拉加载
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`pageSize`(固定 6)、`pi`(number)、`ps`(固定 10)
- **关键字段**：`DAList[].DAID`、`DisItems[].ProductID`、`PhotoUrl`、`PropertyValueIds`
- **业务用途**：渲染分销活动列表

---

## Distribution/GetDAByID
- **调用文件**：`views/shopping/pinTuan/pinTuanProductList/pinTuanProductList.js`
- **调用方法**：`getPinTuanAcitveList`（pageType=1 分支）
- **所属模块**：分销活动详情商品列表
- **触发时机**：分销活动详情页 `onLoad` 及上拉加载
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`pi`(number)、`ps`(number)、`id`(number, 分销活动 ID)
- **关键字段**：`DA.DisItems`
- **业务用途**：渲染分销活动下的商品列表

---

## Distribution/DOrderDetailList
- **调用文件**：`views/shopping/user/disIncome/disIncome.js`
- **调用方法**：`getList`
- **所属模块**：分销收益
- **触发时机**：分销收益页 `onLoad` 及切换年月时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`pi`(number)、`ps`(number)、`year`(number)、`month`(number)
- **关键字段**：`DisOrderDetails[].OrderNo`、`Amount`、`CreateTime`、`PeriodTotalIncome`、`TotalIncome`
- **业务用途**：渲染分销佣金明细列表与本月/累计收益

---

## UserInfo/GetListShoppingCart
- **调用文件**：`views/shopping/user/shoppingcart/index.js`
- **调用方法**：`getShopList`
- **所属模块**：购物车
- **触发时机**：购物车页 `onShow`、改数量/规格、删除后刷新时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`supportSeckill=true`
- **关键字段**：`ShoppingCartList[].ID`、`ProductID`、`Photo`、`Price`、`Bonus`、`Quantity`、`StoreCount`、`QtyLimit`、`IsInSeckill`、`OnSaleStatus`、`Status`、`CloseType`、`CheckBonus`
- **业务用途**：渲染购物车商户分组列表，计算总价/总积分/失效商品数量

---

## UserInfo/UpdateQuantityShoppingCart
- **调用文件**：`views/shopping/user/shoppingcart/index.js`
- **调用方法**：`callbackA` → `changeQty`
- **所属模块**：购物车
- **触发时机**：用户点击加减按钮修改商品数量
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`id`(number, 购物车项 ID)、`quantity`(number, 新数量)
- **业务用途**：更新购物车数量并本地同步总价

---

## UserInfo/UpdateSku
- **调用文件**：`views/shopping/user/shoppingcart/index.js`
- **调用方法**：`skuConfirm`
- **所属模块**：购物车
- **触发时机**：用户在购物车切换商品规格后确认
- **请求参数**：URL Query `_mid`(number)、`productID`(number)、`shopID`(number)、`id`(number, 购物车项 ID)、`propertyvalueIds`(string)、`quantity`(number)
- **业务用途**：更新购物车项规格；同规格自动合并

---

## UserInfo/deleteShoppingCart
- **调用文件**：`views/shopping/user/shoppingcart/index.js`
- **调用方法**：`hideRefuseConModal`（删除分支）
- **所属模块**：购物车
- **触发时机**：用户选择商品后点击删除
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`ids`(string, 逗号分隔的购物车项 ID)
- **业务用途**：删除选中购物车项并刷新列表

---

## UserInfo/OneClearFail
- **调用文件**：`views/shopping/user/shoppingcart/index.js`
- **调用方法**：`hideRefuseConModal`（deletedType=2 分支）
- **所属模块**：购物车
- **触发时机**：用户点击「一键清理失效商品」
- **请求参数**：URL Query `_mid`(number, 商场 ID)
- **业务用途**：清空购物车中下架/无库存/关闭的商品

---

## UserInfo/GetShoppingCartCount
- **调用文件**：`views/shopping/product/detail/detail.js`
- **调用方法**：`getShopcartCount`
- **所属模块**：商品详情
- **触发时机**：商品详情页 `onShow` 时调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)
- **关键字段**：`d`(购物车数量)
- **业务用途**：更新详情页购物车角标

---

## UserInfo/GetUserAndBonus
- **调用文件**：`views/shopping/user/shoppingcart/index.js`
- **调用方法**：`getUserbonus`
- **所属模块**：购物车
- **触发时机**：购物车页判断已登录后调用
- **请求参数**：URL Query `_mid`(number, 商场 ID)
- **关键字段**：`Bonus`(用户积分)
- **业务用途**：展示用户当前积分，判断积分是否足够购买

---

## user/GetUserAndMallCard
- **调用文件**：`views/shopping/product/detail/detail.js`、`views/shopping/user/shoppingcart/index.js`、`views/shopping/components/mc-postershow/mc-postershow.js`
- **调用方法**：`getUserInfo`、`getUserAndMallCard`
- **所属模块**：商品详情/购物车/海报组件
- **触发时机**：详情页海报生成；购物车页 `onShow` 校验会员卡同步状态
- **请求参数**：`MallId`(number, 商场 ID)
- **关键字段**：`Avatar`、`NickName`、`SyncState`（2 已同步）
- **业务用途**：海报渲染用户头像昵称；购物车判断 `SyncState!=2` 时跳转开卡页

---

## shop/GetShop
- **调用文件**：`views/shopping/product/detail/detail.js`、`views/shopping/product/list/list.js`、`views/shopping/order/applyrefunddetail/index.js`、`views/shopping/order/detail/index.js`、`views/shopping/components/mc-postershow/mc-postershow.js`
- **调用方法**：`getShop`
- **所属模块**：商品详情/商品列表/退款详情/订单详情/海报组件
- **触发时机**：商品详情页加载；商品列表页带 shopID 时；退款详情页获取商户电话；订单详情获取商户信息；海报生成
- **请求参数**：URL Query `_mid`(number, 商场 ID)、`sid`(number, 商户 ID)
- **关键字段**：`Name`、`Logo`、`ShopFloorList[].FloorName`、`DoorNo`、`Telphone`、`OpenShopService`、`ServiceTel`、`ServicePhoto`、`ServiceTitle`、`QyWxKfUrl`、`CloseType`
- **业务用途**：渲染商户信息卡片、楼层位置、客服联系方式（电话/企微）

---

## Mall/Get
- **调用文件**：`views/shopping/product/detail/detail.js`、`views/shopping/components/mc-postershow/mc-postershow.js`
- **调用方法**：`getMallLogo`
- **所属模块**：商品详情/海报组件
- **触发时机**：详情页 `onLoad`；海报生成前
- **请求参数**：`ID`(number, 商场 ID)
- **关键字段**：`Logo`(商场 Logo URL)
- **业务用途**：渲染商场 Logo（详情页顶部、海报元素）

---

## LiveInfo/GoodsIsLive
- **调用文件**：`views/shopping/product/detail/detail.js`
- **调用方法**：`getLiveInfo`
- **所属模块**：商品详情直播
- **触发时机**：商品详情页 `onLoad` 时调用
- **请求参数**：`MallID`(number)、`AppId`(string)、`SystemId`(number, 固定 14)、`GoodsId`(number, 商品 ID)
- **关键字段**：`IsLive`(是否在直播)、`RoomId`(直播间 ID)
- **业务用途**：展示直播标识并支持跳转直播间

---

## WxMiniAppCode/GetWxaShortCodeV2
- **调用文件**：`views/shopping/product/detail/detail.js`、`views/shopping/order/detail/index.js`、`views/shopping/order/list/index.js`、`views/shopping/order/payresult/result.js`
- **调用方法**：URL 拼接生成小程序短码
- **所属模块**：商品详情/订单详情/订单列表/支付结果
- **触发时机**：生成分享海报、分享小程序码时
- **请求参数**：URL Query `appId`(string, 小程序 AppId)、`path`(string, 编码后的小程序路径)、`mallId`(number, 商场 ID)
- **关键字段**：返回短码 URL
- **业务用途**：生成可下载的小程序码图片用于分享海报

---

## UserInfo/ProductSaleRemind
- **调用文件**：`views/shopping/product/detail/detail.js`
- **调用方法**：`submitNew`（未开启分支）
- **所属模块**：商品详情开售提醒
- **触发时机**：用户点击「开启开售提醒」并完成订阅消息授权（msgkey=405）
- **请求参数**：URL Query `_mid`(number)、`productId`(number)、`msgAuthApplyId`(string)
- **业务用途**：开启预售商品开售提醒

---

## UserInfo/ProductSaleRemindCancel
- **调用文件**：`views/shopping/product/detail/detail.js`
- **调用方法**：`submitNew`（已开启分支）
- **所属模块**：商品详情开售提醒
- **触发时机**：用户点击「关闭开售提醒」
- **请求参数**：URL Query `_mid`(number)、`productId`(number)
- **业务用途**：关闭预售商品开售提醒

---

## ProductTemplate/GetProductTplData
- **调用文件**：`views/shopping/components/mc-orderRecharge/index.js`
- **调用方法**：`getData`
- **所属模块**：充值商品组件
- **触发时机**：用户选择充值面额后调用
- **请求参数**：`MallID`(number, 商场 ID)、`ProductID`(number, 商品 ID)
- **关键字段**：`GameTplPreviewList[].ChargeGame`、`GameList.ChargeRegion[].Name`、`ChargeServer[].Name`、`Inputs[].Id`、`Name`
- **业务用途**：渲染充值商品的多级下拉（游戏/区/服）与动态输入项

---

## fulu/get/order/cardlist
- **调用文件**：`views/shopping/components/mc-rechargeCardInfo/index.js`
- **调用方法**：`getCardInfo`
- **所属模块**：卡密组件
- **触发时机**：用户点击查看卡密按钮
- **请求参数**：`MallID`(number, 商场 ID)、`OrderID`(number, 订单 ID)
- **关键字段**：`[].CardType`（1 图片卡密）、`CardNumber`、`CardPwd`
- **业务用途**：渲染卡密列表，图片卡密自动转为图片 URL

---

## 辅助文件说明
- **`components/mc-address-picker/mc-address-picker.js`**：省/市/区/街道四级联动地址选择器，调用 `Region/GetChildren`。关键方法：`getRegionData`、`getFinishResult`、`initAddressData`
- **`components/mc-fitshop/mc-fitshop.js`**：适用门店弹层组件，调用 `product/xkcun/getsuitshops`。关键方法：`getData`、`getLocationfitshop`
- **`components/mc-invoice/mc-invoice.js`**：发票抬头编辑组件，调用 `UserInfo/GetUserInvoice`、`UserInfo/SaveInvoice`。关键方法：`getInvoiceData`、`saveInvoiceClick`
- **`components/mc-letters/mc-letters.js`**：城市字母选择与搜索组件，调用 `Region/GetLocation`、`Region/GetListByInitial`、`Region/Search`。关键方法：`getLocationletters`、`getData`、`smartSearch`
- **`components/mc-orderRecharge/index.js`**：充值商品组件，调用 `ProductTemplate/GetProductTplData`。关键方法：`getData`、`confirmMultiDropdownPicker`
- **`components/mc-pinTuan/mc-pinTuan.js`**：拼团规格与参团弹层组件，调用 `Group/GroupOrderSummary`、`Group/GroupOrderListByLadder`、`Group/GroupOrderDetail`、`Group/GroupJoinStyles`、`seckill/getservertime`。关键方法：`getPinTuanOrderSummary`、`getLadderOrderList`、`getPinOrderInfor`、`getPinOrderDetail`
- **`components/mc-pointsForCash/index.js`**：积分抵扣弹层组件，调用 `Order/GetPromotionPriceWithTips`、`Order/GetPromotionPriceForGroup`。关键方法：`getPointforCrash`
- **`components/mc-postershow/mc-postershow.js`**：分享海报组件，调用 `Mall/Get`、`shop/GetShop`、`user/GetUserAndMallCard`、`Config/GetMallCustomName`。关键方法：`getMallLogo`、`getShop`、`getUserInfo`、`getMallCustomName`
- **`components/mc-rechargeCardInfo/index.js`**：卡密查看组件，调用 `fulu/get/order/cardlist`。关键方法：`getCardInfo`
- **`components/mc-showImage/mc-showImage.js`**、**`components/mc-telalert/mc-telalert.js`**：纯展示组件，无后端接口调用
- **`product/detail/detailExtend.js`**：分享埋点工具，导出 `shareBtnClickEvent`、`shareURLBrowseEvent`，分别调用 `product/share`、`product/browse`

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | Config/GetMallConfigByMallID | 首页/列表/搜索/订单/购物车/详情 | home/index.js, index/index.js, product/categorylist, product/list, product/search, product/shoplist, order/list, user/shoppingcart, product/detail |
| 2 | Config/GetMallCustomName | 首页/详情/海报 | index/index.js, product/detail, mc-postershow |
| 3 | Config/Mall/Qualify | 商场资质 | shopqulification |
| 4 | Config/Shop/Qualify | 商户资质 | shopqulification |
| 5 | Template/GetFocusPhoto | 首页/搜索 | index/index.js, product/search |
| 6 | shop/getshowshopList | 首页/商户列表 | index/index.js, product/shoplist |
| 7 | Chosen/GetList | 首页/精选 | index/index.js, chosen/list |
| 8 | lapp/gethomepage | 分类底部菜单 | product/categorylist |
| 9 | Category/GetParentCategoryList | 分类 | product/categorylist |
| 10 | Category/GetChildrenCategoryList | 分类/列表 | product/categorylist, product/list |
| 11 | Product/GetProductList | 商品列表 | product/list |
| 12 | Product/GetList | 搜索建议 | product/search |
| 13 | Product/Search | 搜索结果 | searchresult/list |
| 14 | SmartSearch/SmartSearch | 智能搜索 | product/search |
| 15 | product/xkcun/getlist | 共享商品 | shareproductlist |
| 16 | product/xkcun/getsuitshops | 适用门店 | mc-fitshop |
| 17 | product/get/detail | 商品详情/购物车 | product/detail, user/shoppingcart |
| 18 | product/get/promotion | 商品促销 | product/detail |
| 19 | product/share | 分享埋点 | detailExtend |
| 20 | product/browse | 浏览埋点 | detailExtend |
| 21 | Order/DisPermanentBinding | 分销绑定 | product/detail |
| 22 | Distribution/StartDisShare | 启动分销 | product/detail |
| 23 | userinfo/GetUserNo | 分享 NO | product/detail |
| 24 | Order/OrderPreCheck | 购买校验 | product/detail |
| 25 | Userinfo/AddShoppingCart | 加入购物车 | product/detail |
| 26 | Userinfo/AddShoppingCartBatch | 批量加购 | order/detail, order/list |
| 27 | Promotion/GetReceiveCouponList | 可领券 | product/detail, user/shoppingcart |
| 28 | Promotion/UserGetCoupon | 领券 | product/detail, user/shoppingcart |
| 29 | Comment/GetList | 评论列表 | product/detail, product/commentlist |
| 30 | Comment/AddProductComment | 添加评论 | product/commentadd |
| 31 | SecCheck/MsgSecCheck | 内容安全 | product/commentadd |
| 32 | Order/GetDetail | 订单详情/评价 | order/detail, product/commentadd |
| 33 | Order/GetOrderDetailById | 退款商品 | order/applyrefund |
| 34 | Order/GetApplyReason | 退款原因 | order/applyrefund |
| 35 | Order/GetReturnPrice | 退款金额 | order/applyrefund |
| 36 | Order/ApplyReturnOrder | 申请退款 | order/applyrefund |
| 37 | Order/GetApplyReturnOrderDetail | 退款详情 | order/applyrefunddetail |
| 38 | Order/CheckOrderForReturn | 退款校验 | order/applyrefunddetail, order/detail |
| 39 | Order/UserDelivered | 用户发货 | order/applyrefunddetail |
| 40 | Order/CancelReturnOrder | 撤销退款 | order/applyrefunddetail |
| 41 | Express/GetCompanys | 快递公司 | order/applyrefunddetail |
| 42 | Express/GetExpressFollowByExpressNumber_New | 物流轨迹 | order/logistics |
| 43 | Express/ExpressParser | 地址解析 | address/add |
| 44 | Region/GetListV2 | 区划全量 | address/add |
| 45 | Region/GetChildren | 下级区划 | mc-address-picker |
| 46 | Region/GetLocation | 定位城市 | mc-letters |
| 47 | Region/GetListByInitial | 字母城市 | mc-letters |
| 48 | Region/Search | 城市搜索 | mc-letters |
| 49 | UserInfo/GetUserAddressList | 地址列表 | address/manage |
| 50 | UserInfo/AddAddress | 新增地址 | address/add |
| 51 | UserInfo/UpdateAddress | 修改地址 | address/add |
| 52 | UserInfo/GetByUidAndId | 单条地址 | address/add |
| 53 | UserInfo/SetDefault | 默认地址 | address/manage |
| 54 | userinfo/DeleteById | 删除地址 | address/add, address/manage |
| 55 | UserInfo/GetUserInvoice | 发票抬头 | mc-invoice |
| 56 | UserInfo/SaveInvoice | 保存发票 | mc-invoice |
| 57 | order/GetOrderInvoice | 订单发票 | invoicedetail |
| 58 | order/OrderConfirm | 订单确认 | order/confirm |
| 59 | Group/GroupOrderConfirm | 拼团确认 | order/confirm |
| 60 | order/OrderSubmit | 提交订单 | order/confirm |
| 61 | Group/GroupSubmit | 提交拼团 | order/confirm |
| 62 | Order/GetPromotionPriceWithTips | 促销价 | order/confirm, mc-pointsForCash |
| 63 | Order/GetPromotionPriceForGroup | 拼团促销价 | order/confirm, mc-pointsForCash |
| 64 | UserInfo/GetCustomClearanceInfoByUid | 清关信息 | order/confirm |
| 65 | Product/GetPickUpTimeList | 商品自提时间 | order/confirm |
| 66 | takeout/product/GetPickUpTimeList | 商户自提时间 | order/confirm |
| 67 | order/GetList | 订单列表 | order/list |
| 68 | Order/GetOrderVercode | 核销码 | order/detail, order/list |
| 69 | Coupon/GetCoupon | 提货券 | order/detail, order/list |
| 70 | Order/ConfirmReceive | 确认收货 | order/detail, order/list |
| 71 | Order/CancelOrder | 取消订单 | order/detail, order/list |
| 72 | Order/GetPayResult | 支付结果 | order/payresult |
| 73 | content/Recommend/GetRecommend | 推荐内容 | order/payresult |
| 74 | seckill/getservertime | 服务器时间 | index, product/detail, order/confirm, payresult, shoppingcart, pinTuan/*, strike/*, mc-pinTuan |
| 75 | seckill/GetPeriodList | 秒杀场次 | index, strike/grouplist |
| 76 | Seckill/GetIndex | 秒杀首页 | index |
| 77 | Seckill/GetActiviy | 秒杀活动 | index, strike/shoplist |
| 78 | Seckill/GetActiviyList | 秒杀活动列表 | strike/grouplist |
| 79 | seckill/GetList | 秒杀商品列表 | strike/grouplist |
| 80 | seckill/GetProductListBySeckillID | 按场次商品 | strike/shoplist |
| 81 | seckill/index | 秒杀预告 | index |
| 82 | Group/Index | 拼团首页 | index |
| 83 | Group/GetList | 拼团列表 | pinTuan/pinTuanActiveList |
| 84 | Group/GetGAByID | 拼团详情商品 | pinTuan/pinTuanProductList |
| 85 | Group/GroupOrderSummary | 拼单汇总 | mc-pinTuan |
| 86 | Group/GroupOrderListByLadder | 阶梯拼单 | mc-pinTuan |
| 87 | Group/GroupOrderDetail | 拼单详情 | mc-pinTuan |
| 88 | Group/GroupJoinStyles | 拼单规格 | mc-pinTuan |
| 89 | Distribution/GetList | 分销列表 | pinTuan/pinTuanActiveList |
| 90 | Distribution/GetDAByID | 分销详情商品 | pinTuan/pinTuanProductList |
| 91 | Distribution/DOrderDetailList | 分销收益 | user/disIncome |
| 92 | UserInfo/GetListShoppingCart | 购物车列表 | user/shoppingcart |
| 93 | UserInfo/UpdateQuantityShoppingCart | 改数量 | user/shoppingcart |
| 94 | UserInfo/UpdateSku | 改规格 | user/shoppingcart |
| 95 | UserInfo/deleteShoppingCart | 删除购物车 | user/shoppingcart |
| 96 | UserInfo/OneClearFail | 清空失效 | user/shoppingcart |
| 97 | UserInfo/GetShoppingCartCount | 购物车角标 | product/detail |
| 98 | UserInfo/GetUserAndBonus | 用户积分 | user/shoppingcart |
| 99 | user/GetUserAndMallCard | 用户会员卡 | product/detail, user/shoppingcart, mc-postershow |
| 100 | shop/GetShop | 商户信息 | product/detail, product/list, order/applyrefunddetail, order/detail, mc-postershow |
| 101 | Mall/Get | 商场信息 | product/detail, mc-postershow |
| 102 | LiveInfo/GoodsIsLive | 直播状态 | product/detail |
| 103 | WxMiniAppCode/GetWxaShortCodeV2 | 小程序短码 | product/detail, order/detail, order/list, order/payresult |
| 104 | UserInfo/ProductSaleRemind | 开售提醒开启 | product/detail |
| 105 | UserInfo/ProductSaleRemindCancel | 开售提醒关闭 | product/detail |
| 106 | ProductTemplate/GetProductTplData | 充值模板 | mc-orderRecharge |
| 107 | fulu/get/order/cardlist | 卡密列表 | mc-rechargeCardInfo |

---

## 关键业务流程串联
### 普通商品下单全流程
1. 商品详情 `product/get/detail` + `product/get/promotion` + `Comment/GetList` + `shop/GetShop`
2. 购买校验 `Order/OrderPreCheck` 判断限购/开卡
3. 加入购物车 `Userinfo/AddShoppingCart` 或直接购买跳确认页
4. 确认订单 `order/OrderConfirm` 初始化 → 选地址/自提/发票
5. 优惠重算 `Order/GetPromotionPriceWithTips`（含积分抵扣、券）
6. 提交订单 `order/OrderSubmit` → 跳支付
7. 支付结果 `Order/GetPayResult` + 推荐 `content/Recommend/GetRecommend`
8. 订单详情 `Order/GetDetail` → 确认收货 `Order/ConfirmReceive` 或取消 `Order/CancelOrder`
9. 售后退款 `Order/GetApplyReason` → `Order/GetReturnPrice` → `Order/ApplyReturnOrder` → `Order/GetApplyReturnOrderDetail` → 填物流 `Express/GetCompanys` + `Order/UserDelivered`
10. 物流轨迹 `Express/GetExpressFollowByExpressNumber_New`

### 秒杀活动流程
1. 首页 `Seckill/GetIndex` 判断展示 → `seckill/GetPeriodList` 拉场次
2. 校时 `seckill/getservertime` 启动倒计时
3. 商品列表 `seckill/GetList` 或 `Seckill/GetActiviy`
4. 进入详情复用普通流程，URL 带 `seckillID` 下单时 `Order/OrderSubmit` 透传

### 拼团流程
1. 首页 `Group/Index` → 列表 `Group/GetList` → 详情商品 `Group/GetGAByID`
2. 拼单信息 `Group/GroupOrderSummary` → `Group/GroupOrderListByLadder` 选团
3. 规格弹层 `Group/GroupJoinStyles`
4. 确认订单 `Group/GroupOrderConfirm` + `Order/GetPromotionPriceForGroup`
5. 提交 `Group/GroupSubmit` → 支付 `Order/GetPayResult`
6. 分享拉新 `WxMiniAppCode/GetWxaShortCodeV2` 生成小程序码

### 分销流程
1. 分销链接进入 `Order/DisPermanentBinding` 永久绑定
2. `Distribution/StartDisShare` 获取分销 NO
3. 分销活动列表 `Distribution/GetList` → 详情 `Distribution/GetDAByID`
4. 分销收益 `Distribution/DOrderDetailList`

### 收货地址流程
1. 列表 `UserInfo/GetUserAddressList`
2. 新增/编辑 `UserInfo/AddAddress` 或 `UserInfo/UpdateAddress`
3. 粘贴解析 `Express/ExpressParser` + 区划 `Region/GetListV2` 或 `Region/GetChildren`
4. 设默认 `UserInfo/SetDefault`、删除 `userinfo/DeleteById`

### 发票流程
1. 发票组件 `UserInfo/GetUserInvoice` 回填
2. 保存 `UserInfo/SaveInvoice` 触发 invoiceID 回传
3. 详情查看 `order/GetOrderInvoice`
