# promotion(优惠) 接口调用清单

> 本文档整理 `views/promotion/` 模块下所有页面调用的后端接口，用于接口维护与知识检索。所有接口均通过 `common.invokeAPI` 调用，请求域名通过 `api.ApiRootUrl_Hui_Promotion`（指向 huiapi 子域）、`api.ApiRootUrl_Content`、`api.ApiRootUrl_Cougethub`、`api.ApiRootUrl_LiteApp` 等常量拼接。模块涵盖优惠列表、优惠详情、券领取与领取记录等业务。

## 模块概览
- `index/`：优惠/活动主页（顶部 banner、分类入口、当前与往期优惠列表、活动日历入口）（有接口调用）
- `list/`：优惠列表页（分类筛选、排序、当前与往期优惠分页）（有接口调用）
- `detail/`：优惠详情页（详情展示、券列表、单券/全部领取、领取状态轮询、分享海报）（有接口调用）
- `couponRecords/`：领取记录页（领券中心或优惠领取记录分页、Tab 切换状态筛选）（有接口调用）

## API 根路径约定
- `api.ApiRootUrl_Hui_Promotion` → `https://huiapi${env}.${first_domain}/Promotion/`，promotion 模块主接口前缀，所有 `GetListIndex`、`GetProIndexList`、`Get`、`GetDiscountList`、`GetNoLoginDiscountList`、`ReceiveCoupon`、`GetUserReceiveStatus`、`GetList`、`GetCategoryListAll`、`GetUserReveiveRecordList` 接口均走此前缀
- `api.ApiRootUrl_Content` → `getApp().globalData.domain + 'api/content/'`，内容推荐接口前缀（`Recommend/GetRecommend`）
- `api.ApiRootUrl_Cougethub` → `getApp().globalData.domain + 'api/cougethub/'`，领券中心订单接口前缀（`order/getList`）
- `api.ApiRootUrl_LiteApp` → `getApp().globalData.domain + 'a/liteapp/api/'`，轻应用接口前缀（用于拼接 `WxMiniAppCode/GetWxaShortCodeV2` 生成小程序码）
- `self.domain + 'a/coupon/api/CouponRule/GetRuleByPutIDs'` → 券规则接口，用于查询券的适用商户与类型描述
- `self.domain + 'a/hui/<mid>/*'` → H5 页面路由前缀，用于跳转优惠列表/详情/领取记录/活动日历等页
- `master.build` → 页面构造器封装，注入 `domain`、`mallId`、`pageUrl`、`shareUrl` 等通用能力

---

## api/content/Recommend/GetRecommend
- **调用文件**：`views/promotion/index/index.js`
- **调用方法**：`getRecommend`
- **所属模块**：优惠主页-推荐位
- **触发时机**：进入优惠主页 `onShow` 时，若页面类型 `t == 2`（优惠类型）则调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ModuleID`(number, 固定值 7)
  - `moduleName`(string, 固定值 `'优惠'`)
  - `subModuleName`(string, 固定值 `'优惠列表'`)
  - `hasPrivateModule`(boolean, 固定 true)
  - `RefID`(string, 固定空字符串)
  - `SubModuleID`(number, 固定值 71)
  - `photoWidth`(number, 固定 750)
  - `photoHeight`(number, 固定 200)
  - `AppId`(string, 小程序 AppID)
- **关键字段**：`Photo`、`ResUrl`
- **业务用途**：获取优惠主页顶部推荐位图片与跳转链接，格式化图片为 750x200 CDN 完整地址，`ResUrl` 为空时置空字符串，渲染于页面顶部 banner。

---

## Promotion/GetListIndex
- **调用文件**：`views/promotion/index/index.js`
- **调用方法**：`getInitData`
- **所属模块**：优惠主页-初始化数据
- **触发时机**：进入优惠主页 `onShow` 时调用（在 `getRecommend` 之后）
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Type`(number, 页面类型，1 活动/2 优惠，来自 `options.t`)
- **关键字段**：`Photo`、`Title`、`FirstCategoryList`、`IsHasIcon`、`IsLookBackShow`、`CalendarBgImg`
- **业务用途**：获取优惠主页初始化数据，含顶部 banner 图（格式化 750x340）、页面标题（缺省按 `Type` 取「活动列表」或「优惠列表」）、一级分类列表（含图标与跳转链接，跳转 `a/hui/<mid>/promotion/list?cateID=...&t=...`）、是否展示往期数据 `IsLookBackShow`、活动日历背景图。依据 `IsHasIcon` 选择分类展示样式（`chart_ex` 图文类或 `grid_ex` 表格类），分类数超过阈值时插入「更多」项。完成后调用 `getCurrentData` 加载当前优惠列表。

---

## Promotion/GetProIndexList
- **调用文件**：`views/promotion/index/index.js`
- **调用方法**：`getCurrentData`、`getLastData`
- **所属模块**：优惠主页-当前列表、优惠主页-往期列表
- **触发时机**：主页 `getInitData` 成功后调用 `getCurrentData`；上拉加载 `loadMore` 时复用；当前列表加载完毕且 `hasShowLastData` 为真时调用 `getLastData` 加载往期；用户选择日历日期 `getSelectData` 后重置列表并复用调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Type`(number, 页面类型，1 活动/2 优惠)
  - `pageIndex`(number, 页码)
  - `pageSize`(number, 每页条数，固定 10)
  - `dataType`(number, 0 当前数据/1 往期数据)
  - `orderField`(number, 排序字段，当前列表固定 1，往期列表固定 5)
  - `timeType`(number, 可选，时间类型，6 表示按日期范围筛选)
  - `StartDate`(string, 可选，筛选开始日期，仅 `timeType == 6` 时携带)
  - `EndDate`(string, 可选，筛选结束日期，仅 `timeType == 6` 时携带)
- **关键字段**：`PromotionModelList`、`PromotionDisplayStyle`、`PromotionModelList[].ID`、`Photo`、`Status`、`StartTime`、`EndTime`、`Avatars`、`Version`
- **业务用途**：分页获取优惠/活动列表。依据 `dataType` 区分当前（0）与往期（1）数据，依据 `PromotionDisplayStyle`（1-6）选择列表样式类名与图片尺寸（活动列表 176x175、优惠列表 750x340 或 370x230），格式化每条记录的跳转链接（活动跳 `activity/detail` 或 `activity/detailV2`，优惠跳 `promotion/detail`）、状态标签（进行中/即将开始/已结束）、活动时间区间、参与用户头像列表。单页不足 `pageSize` 时标记 `hasCurrentData=false` 停止当前列表上拉，若 `hasShowLastData` 为真则继续加载往期数据；往期列表加载完毕时显示「以上为全部」。

---

## Promotion/Get
- **调用文件**：`views/promotion/detail/detail.js`
- **调用方法**：`innitGetDetail`
- **所属模块**：优惠详情-基础信息
- **触发时机**：进入优惠详情页 `onShow` 时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PromotionID`(string, 优惠ID，来自 `options.id`)
  - `UserToken`(string, 用户 token，来自 `common.getCookie(siteCommon.Cookie_TokenName)`)
- **关键字段**：`Status`、`Name`、`Photo`、`IsSupportAppletShare`、`MemberLimit`、`IsBindMobile`、`IsIncludeVipCard`、`VipCardName`、`IsNeedCardType`、`IsAllCardType`、`MallCardTypeName`、`CouponSysType`、`appletShareTitle`、`appletShareImg`
- **业务用途**：获取优惠详情。依据 `Status`（1 进行中/2 未开始/3 已结束）设置按钮文案（领取全部优惠/优惠未开始/优惠过期）与禁用状态；依据 `MemberLimit.IsGetLimit` 拼接领取条件描述（绑定手机号、付费会员、会员等级限制）；格式化封面图 710x340；依据 `IsSupportAppletShare` 显示/隐藏小程序分享菜单；构造海报分享数据（含小程序码 URL `WxMiniAppCode/GetWxaShortCodeV2`）。完成后调用 `innitGetDiscountList` 加载券列表。失败时弹窗提示 `res.e` 并 `navigateBack`。

---

## Promotion/GetDiscountList
- **调用文件**：`views/promotion/detail/detail.js`
- **调用方法**：`innitGetDiscountList`
- **所属模块**：优惠详情-券列表（已登录）
- **触发时机**：详情页 `innitGetDetail` 成功后调用；领取券成功后刷新列表时复用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PromotionID`(string, 优惠ID)
- **关键字段**：`ID`、`Name`、`Type`、`CouponSysType`、`Status`、`UserGetCount`
- **业务用途**：已登录用户查询优惠下的券列表。每条券依据 `Status`（-1 已过期/0 已领光/1 已达上限/2 未领取/3 未领完/4 今日领完）设置按钮文案与禁用状态，依据 `CouponSysType`（2 集团券）与 `Type` 选择券类型简称（代/折/兑/惠/停/入），收集所有可领取券（`Status == 2 || 3`）的 ID 与名称拼接为 `isAdd`/`isAddName` 供「全部领取」使用。无数据时隐藏领取按钮。

---

## Promotion/GetNoLoginDiscountList
- **调用文件**：`views/promotion/detail/detail.js`
- **调用方法**：`innitGetDiscountList`
- **所属模块**：优惠详情-券列表（未登录）
- **触发时机**：详情页 `innitGetDetail` 成功后调用（仅当用户未登录、`UserToken` cookie 为空时走本接口，与 `GetDiscountList` 互斥分支）
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PromotionID`(string, 优惠ID)
- **关键字段**：`ID`、`Name`、`Type`、`CouponSysType`、`Status`
- **业务用途**：未登录用户查询优惠下的券列表，与 `GetDiscountList` 字段与渲染逻辑一致，仅 URL 不同以支持未登录访问。具体渲染分支参见 `Promotion/GetDiscountList` 条目。

> 注：`innitGetDiscountList` 中通过 `common.isNullOrEmpty(common.getCookie(siteCommon.Cookie_TokenName))` 判断登录态，已登录走 `GetDiscountList`，未登录走 `GetNoLoginDiscountList`。

---

## a/coupon/api/CouponRule/GetRuleByPutIDs
- **调用文件**：`views/promotion/detail/detail.js`
- **调用方法**：`GetRuleByPutIDs`
- **所属模块**：优惠详情-券规则
- **触发时机**：详情页券列表渲染完成后调用（由 `customQuanData` 组件内部触发，传入当前展示的券列表）
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PICMIDList`(array, 券投放 ID 列表，来自券列表项的 `ID` 字段)
- **关键字段**：`PICMID`、`JoinShopList`、`TypeDesc`、`Type`、`LogoList`
- **业务用途**：依据券投放 ID 列表查询每张券的适用商户列表、类型描述与商户 Logo 列表。`Type == 5` 时使用默认 logo，其他类型格式化 LogoList 为 72x72 CDN 完整地址，不足 3 张时补默认 logo。返回后通过 `wx.createSelectorQuery` 计算商户列表的展示行数，超出部分以「···」折叠。失败时仅回退到原始券列表不展示商户信息。

---

## Promotion/ReceiveCoupon
- **调用文件**：`views/promotion/detail/detail.js`
- **调用方法**：`lead`（由 `clickReceive` 单券领取与 `clickReceiveAll` 全部领取触发）
- **所属模块**：优惠详情-领取券
- **触发时机**：用户在详情页点击单张券「立即领取」（`Status == 2 || 3`）或点击「领取全部优惠」按钮，通过登录校验与防重复提交后调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PromotionID`(string, 优惠ID)
  - `RefIDList`(string, 券 ID 列表，单券领取为单个 ID，全部领取为 `isAdd` 拼接的逗号分隔字符串)
  - `PromotionName`(string, 优惠名称，单券为该券名称，全部领取为 `isAddName` 拼接)
  - `GiftPackageID`(string, 礼包 ID，来自 `that.giftPackageID`，H5 无此参数)
- **关键字段**：`BussinessID`、`ReceiveOrderID`、`ErrName`
- **业务用途**：提交券领取请求。成功（`res.m == 1`）时展示「正在提交请求」弹窗，2 秒后调用 `GetUserReceiveStatus` 轮询领取状态；失败时展示「领取失败」弹窗与 `ErrName`。失败错误码分支：`329` 跳绑定手机号页，`403` 跳开卡页，`507` 展示「以下等级卡可领取」弹窗与可领取等级文案，其他展示「领取失败」弹窗与 `err.e`。处理期间禁用按钮防重复点击。

---

## Promotion/GetUserReceiveStatus
- **调用文件**：`views/promotion/detail/detail.js`
- **调用方法**：`getUserReceiveStatus`
- **所属模块**：优惠详情-领取状态轮询
- **触发时机**：`ReceiveCoupon` 成功后延迟 2 秒调用；本接口返回 `ReceiveStatus == 4`（处理中）时延迟 3 秒递归调用继续轮询，最多重试 3 次
- **请求参数**：
  - `ReceiveOrderID`(string, 领取订单ID，来自 `ReceiveCoupon` 返回的 `res.d.ReceiveOrderID`)
  - `BussinessID`(string, 业务ID，来自 `ReceiveCoupon` 返回的 `res.d.BussinessID`)
- **关键字段**：`ReceiveStatus`
- **业务用途**：轮询券领取结果。依据 `ReceiveStatus`（1 全部成功/2 失败/3 部分成功/4 处理中）分支渲染弹窗文案与图标；`ReceiveStatus == 4` 且重试次数 `numbers < 3` 时递归调用，达到 3 次时展示「领取超时」弹窗并停止轮询；页面 `seekEnd` 标记为真时停止轮询（用户关闭弹窗后不再查询）。

---

## Promotion/GetList
- **调用文件**：`views/promotion/list/list.js`
- **调用方法**：`getCurrentData`、`getLastData`
- **所属模块**：优惠列表-当前列表、优惠列表-往期列表
- **触发时机**：进入优惠列表页 `onShow` 调用 `getCurrentData`；上拉加载 `loadMore` 时复用；当前列表加载完毕且 `hasShowLastData` 为真时调用 `getLastData` 加载往期；用户切换分类或排序后重置列表并复用调用
- **请求参数**：
  - `MallID`(string, 商场ID，来自 `options.mallId`)
  - `Type`(number, 固定值 2，优惠类型)
  - `pageIndex`(number, 页码)
  - `pageSize`(number, 每页条数，固定 10)
  - `dataType`(number, 0 当前数据/1 往期数据)
  - `orderField`(number, 排序字段，1 默认/2 开始时间升序/3 开始时间降序/4 结束时间升序/5 结束时间降序)
  - `shopID`(null, 商户ID，固定 null)
  - `CategoryID`(number, 一级分类ID，来自 `options.cateID` 或筛选)
  - `SubCategoryID`(number, 二级分类ID，来自 `options.subCateID` 或筛选)
  - `timeType`(number, 固定 0)
  - `isNeedSign`(null, 是否需要报名，固定 null)
- **关键字段**：`PromotionModelList`、`PromotionDisplayStyle`、`PromotionModelList[].ID`、`Photo`、`Status`、`StartTime`、`EndTime`
- **业务用途**：分页获取优惠列表。依据 `dataType` 区分当前（0）与往期（1）数据，依据 `PromotionDisplayStyle` 选择列表样式类名与图片尺寸，格式化每条记录的跳转链接（`promotion/detail?id=<ID>`）、状态标签、活动时间区间。单页不足 `pageSize` 时标记 `hasCurrentData=false` 停止当前列表上拉，若 `hasShowLastData` 为真则继续加载往期数据；往期列表加载完毕时显示「以上为全部」或空态。

> 注：调用处 URL 拼接为 `api.ApiRootUrl_Hui_Promotion + 'GetList?_type=3'`，`_type=3` 为查询参数，与 mallcoopay 等模块的 `_type=3` 约定一致。

---

## Promotion/GetCategoryListAll
- **调用文件**：`views/promotion/list/list.js`
- **调用方法**：`innitCateData`
- **所属模块**：优惠列表-分类数据
- **触发时机**：进入优惠列表页 `onShow` 时调用（在 `getCurrentData` 之前）
- **请求参数**：
  - `mallID`(string, 商场ID，作为 URL query 参数 `?mallID=<mid>&type=<t>`)
  - `type`(number, 页面类型，1 活动/2 优惠，作为 URL query 参数)
  - 请求 body 为空对象 `{}`
- **关键字段**：`ID`、`Name`、`ParentID`、`TypeIcon`、`Rank`、`IsLookBackShow`
- **业务用途**：获取优惠列表页的全部分类数据。返回列表按 `ParentID` 拆分为一级分类（`ParentID == -1`）与二级分类（其他），二级分类首项插入「全部」项（`ID: -1`）。格式化分类图标，依据 `options.cateID` 匹配默认选中项，渲染顶部分类导航与分类弹窗。

> 注：本接口参数以 URL query 形式传递（`?mallID=<mid>&type=<t>`），与其他接口的 body 传参方式不同。

---

## Promotion/GetUserReveiveRecordList
- **调用文件**：`views/promotion/couponRecords/couponRecords.js`
- **调用方法**：`getList`
- **所属模块**：领取记录-优惠领取记录
- **触发时机**：进入领取记录页 `onShow` 时调用（`first=true` 首次加载），上拉加载 `loadMore` 时复用（`first=false`），切换 Tab 时重置列表后调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PageIndex`(number, 页码)
  - `PageSize`(number, 每页条数，固定 10)
  - `PromotionID`(string, 固定空字符串)
  - `SearchType`(number, 状态筛选，0 全部/1 领取成功/2 领取失败/3 领取中，来自当前 Tab)
- **关键字段**：`UserReceiveList`、`UserReceiveList[].Photo`、`ReceiveTime`、`ReceiveStatus`、`PromotionName`、`CVRName`、`ErrMess`
- **业务用途**：分页获取用户优惠领取记录。返回 `UserReceiveList` 数组按 `PageIndex` 拼接已有列表，每条记录格式化图片 80x80、时间「yyyy-MM-dd HH:mm:ss」，依据 `ReceiveStatus`（1/2 领取中/3 成功/4/5 失败）设置状态文案与样式类名，`ErrMess` 为空时回退「领取超时」。单页不足 `PageSize` 或返回空时标记 `_loadlist=false` 停止上拉，首次加载无数据显示空态，非首次显示「- 以上为全部 -」。

---

## api/cougethub/order/getList
- **调用文件**：`views/promotion/couponRecords/couponRecords.js`
- **调用方法**：`getList`
- **所属模块**：领取记录-领券中心订单
- **触发时机**：进入领取记录页 `onShow` 时调用（仅当 `pageType == 'couponCenter'` 时走本接口，与 `Promotion/GetUserReveiveRecordList` 互斥分支），上拉加载与 Tab 切换时复用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PageIndex`(number, 页码)
  - `PageSize`(number, 每页条数，固定 10)
- **关键字段**：`data.orderList`、`orderList[].Photo`、`receiveTime`、`orderSendStatus`、`cvrName`、`cvrTypeName`、`note`、`joinShopList`、`mallLogo`
- **业务用途**：分页获取领券中心的订单记录。返回 `res.d.data.orderList` 数组按 `PageIndex` 拼接已有列表，每条记录格式化图片 80x80、时间「yyyy-MM-dd HH:mm:ss」，依据 `orderSendStatus`（1 领取中/2 成功/3 失败）设置状态文案与样式类名，失败时同步将 `ReceiveStatus` 置为 4，`note` 为空时回退「领取超时」，格式化适用商户 logo 列表（无商户时回退商场 logo）。单页不足 `PageSize` 或返回空时停止上拉并显示空态或「- 以上为全部 -」。

> 注：`couponRecords` 页通过 `pageType == 'couponCenter'` 区分两种数据源，领券中心走 `api/cougethub/order/getList`，普通优惠领取记录走 `Promotion/GetUserReveiveRecordList`，两者字段名与状态码不同，页面内通过 `pageType` 分支处理字段映射。

---

## 辅助文件说明
- 本模块无独立的 `components/` 或 `utils/` 子目录，所有工具函数（`formatImgUrl`、`dateFormat`、`formatRichText`、`isNullOrEmpty` 等）与组件（`customQuanData`、`canlender`、`popPay` 等）均来自项目级 `utils/common.js`、`utils/app/master.js` 与全局组件。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | api/content/Recommend/GetRecommend | 优惠主页-推荐位 | index/index.js |
| 2 | Promotion/GetListIndex | 优惠主页-初始化 | index/index.js |
| 3 | Promotion/GetProIndexList | 优惠主页-当前/往期列表 | index/index.js |
| 4 | Promotion/Get | 优惠详情-基础信息 | detail/detail.js |
| 5 | Promotion/GetDiscountList | 优惠详情-券列表（已登录） | detail/detail.js |
| 6 | Promotion/GetNoLoginDiscountList | 优惠详情-券列表（未登录） | detail/detail.js |
| 7 | a/coupon/api/CouponRule/GetRuleByPutIDs | 优惠详情-券规则 | detail/detail.js |
| 8 | Promotion/ReceiveCoupon | 优惠详情-领取券 | detail/detail.js |
| 9 | Promotion/GetUserReceiveStatus | 优惠详情-领取状态轮询 | detail/detail.js |
| 10 | Promotion/GetList | 优惠列表-当前/往期列表 | list/list.js |
| 11 | Promotion/GetCategoryListAll | 优惠列表-分类数据 | list/list.js |
| 12 | Promotion/GetUserReveiveRecordList | 领取记录-优惠领取记录 | couponRecords/couponRecords.js |
| 13 | api/cougethub/order/getList | 领取记录-领券中心订单 | couponRecords/couponRecords.js |

---

## 关键业务流程串联
### 流程1：优惠浏览完整链路
1. 用户进入优惠主页 `index/` → `onShow` 调用 `Recommend/GetRecommend`（仅优惠类型）加载顶部推荐位 → 调用 `Promotion/GetListIndex` 加载 banner、分类、是否展示往期
2. 主页 `getInitData` 成功后调用 `Promotion/GetProIndexList`（`dataType=0`）加载当前优惠列表
3. 用户点击分类项 → 跳转优惠列表页 `list/` → `onShow` 调用 `Promotion/GetCategoryListAll` 加载全部分类 → 调用 `Promotion/GetList`（`dataType=0`）加载当前列表
4. 用户在列表页切换一级/二级分类或排序 → 重置列表后复用调用 `Promotion/GetList`
5. 当前列表加载完毕（单页不足 `pageSize`）且 `hasShowLastData` 为真 → 调用 `Promotion/GetList`（`dataType=1`）加载往期列表
6. 用户点击列表项 → 跳转优惠详情页 `detail/` → `onShow` 调用 `Promotion/Get` 加载详情 → 调用 `Promotion/GetDiscountList` 或 `GetNoLoginDiscountList` 加载券列表 → 调用 `a/coupon/api/CouponRule/GetRuleByPutIDs` 加载券规则与适用商户

### 流程2：券领取与状态轮询链路
1. 用户在详情页点击单张券「立即领取」→ 调用 `Promotion/ReceiveCoupon`（`RefIDList` 为单个 ID）
2. 或用户点击「领取全部优惠」→ 调用 `Promotion/ReceiveCoupon`（`RefIDList` 为 `isAdd` 拼接的逗号分隔字符串）
3. 领取成功（`res.m == 1`）→ 展示「正在提交请求」弹窗 → 2 秒后调用 `Promotion/GetUserReceiveStatus` 轮询领取状态
4. `GetUserReceiveStatus` 返回 `ReceiveStatus == 4`（处理中）→ 3 秒后递归调用，最多重试 3 次
5. 返回 `ReceiveStatus` 为 1/2/3 时展示对应弹窗（成功/失败/部分成功），重试 3 次仍处理中则展示「领取超时」
6. 用户关闭弹窗 → `seekEnd` 标记为真停止轮询 → 依据 `confirmType` 跳转券列表或登录页
7. 领取失败错误码分支：`329` 跳绑定手机号页、`403` 跳开卡页、`507` 展示可领取等级弹窗、其他展示「领取失败」弹窗

### 流程3：领取记录查看链路
1. 用户从主页或详情页点击「领取记录」入口 → 跳转领取记录页 `couponRecords/` → `onShow` 依据 `pageType` 调用 `Promotion/GetUserReveiveRecordList` 或 `api/cougethub/order/getList`
2. 用户切换 Tab（全部/领取成功/领取中/领取失败）→ 重置列表后复用调用接口（`SearchType` 参数变化）
3. 上拉加载 `loadMore` → 复用调用接口加载下一页
4. 单页不足 `PageSize` 或返回空 → 标记 `_loadlist=false` 停止上拉，显示「- 以上为全部 -」或空态
