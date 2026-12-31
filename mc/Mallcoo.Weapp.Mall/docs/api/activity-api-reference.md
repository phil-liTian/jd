# 活动模块（views/activity）接口调用清单

> 本文档沉淀 `views/activity` 目录下各业务页面调用的后端接口清单。每个接口独立成段，便于 Dify 切片检索。

## 模块概览
活动模块共 9 个子模块：
- `detail/` 活动详情：展示活动详情、报名条件、扣减信息、卡等级优惠、提交报名
- `list/` 活动列表：展示活动分类、筛选、排序、有效活动与往期回顾列表
- `join/` 场次选择：多场次活动的日期与场次选择、库存校验
- `joininfor/` 报名信息：报名信息填写、确认、提交、结果展示
- `record/` 报名记录：我的报名记录、详情、取消退款、发票、支付结果
- `polymerize/` 聚合页：团购/活动/优惠三类市场聚合展示
- `calendar/` 日历组件：报名场次日期选择日历（无接口调用）
- `components/mc-count/` 数量组件：报名数量加减组件（无接口调用）
- `utils/site.js` Cookie 常量：定义活动模块使用的 Cookie Key（无接口调用）

前 6 个子模块调用后端接口，后 3 个为纯前端辅助文件。

## API 根路径约定
- `ApiRootUrl_Hui_Activity` → `https://huiapi{env}.{first_domain}/Activity/`，用于活动相关接口
- `ApiRootUrl_Hui_Promotion` → `https://huiapi{env}.{first_domain}/Promotion/`，用于活动列表分类
- `ApiRootUrl_Hui_Common` → `https://huiapi{env}.{first_domain}/Common/`，用于公共能力（验证码等）
- `ApiRootUrl_User` → `{domain}api/user/`，用于用户/会员卡
- `{domain}api/assistantcard/Market/`，用于聚合页市场能力

---

## Activity/GetActivityInfoV2
- **调用文件**：`views/activity/detail/detail.js`
- **调用方法**：`getActivityInfo`
- **所属模块**：活动详情
- **触发时机**：页面 `onShow` 时调用，用于拉取活动详情
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `PromotionID`(number, 活动 ID)
  - `UserToken`(string, 用户鉴权 token)
  - `Version`(number, 固定 2)
- **关键字段**：`IsNeedSignUp`、`IsAudit`、`IsDeductionBonus`、`IsNeedFee`、`IsMultiSession`、`IsWriteRI`、`AnotherStatus`、`IsOpenMemberPrice`、`MemberPriceList`、`MemberTypeID`、`DeductionBonus`、`PayAmount`
- **业务用途**：渲染活动头部、报名说明、报名按钮状态；初始化卡等级优惠（`initMemberPrice`）；处理分享数据；构造海报数据

---

## MallCard/Get
- **调用文件**：`views/activity/detail/detail.js`
- **调用方法**：`signUp`
- **所属模块**：活动详情
- **触发时机**：用户点击「立即报名」且活动有会员等级限制（`IsNeedCardType`）时调用
- **请求参数**：
  - `MallID`(number, 商场 ID)
- **业务用途**：获取用户会员卡 `CardTypeID`，校验是否满足活动会员卡等级要求（`MallCardTypeIDList`）。校验通过后进入 `checkOnlyScore` 流程

---

## Activity/SignUp
- **调用文件**：`views/activity/detail/detail.js`（方法 `SignPost`）、`views/activity/joininfor/infoconfirm.js`（方法 `signPost`）
- **所属模块**：活动详情/报名信息
- **触发时机**：详情页无报名信息且无金额支付时直接提交报名；infoconfirm 页面无 `SignInfo` 缓存时直接报名
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `PromotionID`(number, 活动 ID)
  - `PromotionName`(string, 活动名称)
  - `PromotionStartTime`(string, 活动开始时间)
  - `SessionID`(number, 单场次 ID, infoconfirm 用)
  - `MemberLevelCardTypeID`(number, 当前会员卡类型 ID, 详情页无 DisabledReason 时传)
  - `AuthApplyId`(string, 订阅消息返回的业务 ID)
  - `InputCode`(string, 防刷验证码输入值, IsShowAntiBrushing 时)
  - `ImageKeyword`(string, 验证码图片关键字)
  - `MemberID`(number, 选中的卡等级优惠 ID, IsOpenMemberPrice 时)
- **关键字段**：`SignResult`、`OrderID`、`SessionID`、`PayUrl`、`IsNeedPayAmount`、`IsNeedDeduBonus`、`IsNeedFee`
- **业务用途**：报名成功后根据是否需支付跳转到支付流程或报名成功页；处理 329（未绑手机）、403（非会员）、332（验证码失败）等错误码

---

## Activity/SignStartRemind
- **调用文件**：`views/activity/detail/detail.js`
- **调用方法**：`signRemind`
- **所属模块**：活动详情
- **触发时机**：活动状态为「报名即将开始」时，用户点击「报名开始提醒」并完成订阅消息授权（msgkey=1000）后调用
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `PromotionID`(number, 活动 ID)
  - `AuthApplyId`(string, 订阅消息业务 ID)
- **业务用途**：报名开始时给用户发送提醒，调用后刷新详情

---

## Activity/ActivityStartRemind
- **调用文件**：`views/activity/detail/detail.js`
- **调用方法**：`startRemind`
- **所属模块**：活动详情
- **触发时机**：用户点击「活动开始提醒」并完成订阅消息授权（msgkey=1001）后调用
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `PromotionID`(number, 活动 ID)
  - `AuthApplyId`(string, 订阅消息业务 ID)
- **业务用途**：活动开始时给用户发送提醒，调用后刷新详情

---

## Common/RefreshVCode
- **调用文件**：`views/activity/detail/detail.js`、`views/activity/joininfor/index.js`
- **调用方法**：`refreshCaptch`
- **所属模块**：活动详情/报名信息
- **触发时机**：用户点击验证码图片刷新图形验证码；joininfor 页面 `onShow` 二次进入或报名失败时刷新
- **请求参数**：
  - `MallID`(number, 商场 ID)
- **关键字段**：`CodeImage`(验证码图片 URL)、`ImageKeyword`(验证码关键字)
- **业务用途**：刷新防刷验证码图片与关键字

---

## Promotion/GetCategoryListAll
- **调用文件**：`views/activity/list/index.js`
- **调用方法**：`getInitData`
- **所属模块**：活动列表
- **触发时机**：页面 `onLoad` 时调用，用于初始化分类导航数据
- **请求参数**：URL Query `type=1&mallID={mallId}`，无 body
- **关键字段**：`ParentID`、`IsLookBackShow`、`ID`、`Name`、`TypeIcon`、`Rank`
- **业务用途**：构建顶部「全部活动」筛选弹窗的一级/二级分类；判断是否展示往期回顾列表（`IsLookBackShow`）

---

## Promotion/GetList
- **调用文件**：`views/activity/list/index.js`
- **调用方法**：`getActivList`、`getActivOldList`
- **所属模块**：活动列表
- **触发时机**：首次加载、切换分类/筛选/排序、上拉加载更多时调用。`dataType=0` 拉有效期活动，`dataType=1` 拉往期回顾
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `Type`(number, 固定 1)
  - `shopID`(null, 活动列表不传)
  - `CategoryID`(number, 一级分类 ID)
  - `SubCategoryID`(number, 二级分类 ID)
  - `pageIndex`(number, 页码)
  - `pageSize`(number, 每页数量)
  - `orderField`(number, 排序字段：1 默认、2 开始时间升、3 开始时间降、4 结束时间升、5 结束时间降)
  - `timeType`(number, 时间筛选：0 全部、1 今天、2 明天、3 后天、4 本周六、5 本周日、6 自定义日期)
  - `isNeedSign`(boolean, 是否需要报名筛选)
  - `dataType`(number, 0 有效期活动、1 往期回顾)
  - `StartDate`(string, timeType=6 时自定义开始时间)
  - `EndDate`(string, timeType=6 时自定义结束时间)
- **关键字段**：`PromotionDisplayStyle`（1 方格、2 大图、3、4、5、6）、`PromotionModelList`、`CalendarBgImg`
- **业务用途**：根据 `PromotionDisplayStyle` 决定图片裁剪尺寸与列表样式；往期回顾数据进入 `activOldListJson`

---

## Activity/GetSimpleChoiseSessionList
- **调用文件**：`views/activity/join/join.js`
- **调用方法**：`getChoiceList`
- **所属模块**：场次选择
- **触发时机**：页面 `onLoad` 时调用，用于拉取多场次活动的日期与场次列表
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `PromotionID`(number, 活动 ID)
  - `Version`(number, 固定 2)
  - `MemberLevelCardTypeID`(number, 卡等级优惠 ID, URL 带 memberId 时传)
- **关键字段**：`ChoiceSessionDateList`、`ChoiceSessionModelList`、`IsAudit`、`IsWriteRI`、`PayType`、`PayBonus`、`PayAmount`、`IsOpenSingCountLimit`、`PersionSignQuantity`、`PersionSessionSignQuantity`、`IsSignCycleLimit`、`CycleLimitType`、`CycleSessionLimitCount`、`CyclePersionRemaining`、`DayCycleSessionLimit`、`DayCyclePersionLimit`、`IsUserSignLimit`、`SignLimitCount`、`SignSessionIdList`
- **业务用途**：初始化日历的可选日期、场次选择列表、报名次数上限提示

---

## Activity/GetSimpleChoiseSessionListByDate
- **调用文件**：`views/activity/join/join.js`
- **调用方法**：`dataChoiceTap`
- **所属模块**：场次选择
- **触发时机**：用户点击日期切换场次时调用；已请求过的日期会缓存到 `this.allSessionDate`，避免重复请求
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `PromotionID`(number, 活动 ID)
  - `SessionDate`(string, 日期)
- **关键字段**：`SessionID`、`SessionStartTime`、`SessionEndTime`、`StoreCount`、`StoreRemaindCount`、`UserSignStatus`、`AuditStatus`
- **业务用途**：按日期加载该日期下的场次列表，进入 `sessionData` 渲染

---

## Activity/CheckSession
- **调用文件**：`views/activity/join/join.js`
- **调用方法**：`checkCount`
- **所属模块**：场次选择
- **触发时机**：用户点击「下一步」时调用，校验所选场次库存是否充足
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `PromotionID`(number, 活动 ID)
  - `SessionIdList`(array, 选中 SessionID 去重后的数组)
- **关键字段**：`SessionID`、`StoreCount`
- **业务用途**：库存不足弹 Toast 提示并刷新场次数据；库存充足时把选中场次写入 Cookie（`activity_session_list`）并跳转到 `signupV2` 报名信息填写页

---

## Activity/ActivityInfoConfirm
- **调用文件**：`views/activity/joininfor/index.js`（V2 新版，方法 `getActivityInfoConfirm`）、`views/activity/joininfor/infoconfirm.js`（旧版，方法 `getActivityInfoConfirm`）
- **所属模块**：报名信息
- **触发时机**：页面 `onLoad` 时调用，用于拉取报名确认信息（含支付方式、实名信息、场次确认信息）
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `PromotionID`(number, 活动 ID)
  - `Version`(number, V2 传 1, 旧版不传)
  - `SessionID`(number, 单场次时传)
  - `ChoiseSessionList`(string, 多场次时从 Cookie 读取的 JSON 字符串)
  - `MemberLevelCardTypeID`(number, 卡等级优惠 ID, URL 带 memberId 时传)
- **关键字段**：`PayType`（0 免费、1 积分、2 金额、3 混合）、`DeductionBonus`、`PayAmount`、`SessionStartTime`、`SessionEndTime`、`EnterStartTime`、`EnterEndTime`、`SessionType`（3 表示跨天场次）、`RealNameList`、`SessionComfirmList`、`CodeImage`、`ImageKeyword`、`IsShowAntiBrushing`、`PromotionName`
- **业务用途**：渲染场次时间、入场时间、支付信息；构造实名认证列表；初始化支付组件数据

---

## Activity/GetSignUpInfo
- **调用文件**：`views/activity/joininfor/index.js`
- **调用方法**：`getSignUpInfo`
- **所属模块**：报名信息
- **触发时机**：`onLoad` 时若 `isWriteRI == 'true'` 调用，拉取报名需填写的自定义字段
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `PromotionID`(number, 活动 ID)
- **关键字段**：`SignInfoList[].Type`（1 文本、2 文本域、4 单选、5 多选、6 日期、7 下拉、8 地区、9 数字、10 图片、14 多选、17 视频）、`IsMust`、`Desc`、`MaxLength`、`MinLength`、`OptionsRelationsCModel`
- **业务用途**：渲染动态报名字段表单，提交时通过 `getReturnString` 序列化为 `SignUpInfo`

---

## Activity/ActivitySignUpWithSignInfo
- **调用文件**：`views/activity/joininfor/index.js`（方法 `submitSignUp`）、`views/activity/joininfor/infoconfirm.js`（方法 `signPostWithInfo`）
- **所属模块**：报名信息
- **触发时机**：`isWriteRI == 'true'` 且报名信息校验通过时调用，提交带报名字段的报名
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `PromotionID`(number, 活动 ID)
  - `PromotionName`(string, 活动名称)
  - `PromotionStartTime`(string, 活动开始时间)
  - `RightsList`(array, 优惠权益列表, V2 用)
  - `ChoiseSessionList`(string, 多场次传 Cookie 中的选中列表) 或 `SessionID`(number, 单场次传)
  - `RealNameList`(string, 实名信息 JSON, V2 用)
  - `AuthApplyId`(string, 订阅消息业务 ID)
  - `InputCode`(string, 防刷验证码)
  - `ImageKeyword`(string, 验证码关键字)
  - `SignUpInfo`(string, 报名字段 JSON, getReturnString 序列化结果)
  - `MemberLevelCardTypeID`(number, 卡等级优惠 ID)
- **关键字段**：`SignResult`、`OrderID`、`SessionID`、`PayUrl`、`IsNeedPayAmount`
- **业务用途**：报名成功后根据 `PayType` 与 `IsNeedPayAmount` 跳转支付或成功页

---

## Activity/GetActivityInfo
- **调用文件**：`views/activity/joininfor/infoend.js`（方法 `getActivityInfo`）、`views/activity/record/result.js`（方法 `getActivityInfo`）
- **所属模块**：报名信息/支付结果
- **触发时机**：报名结果页 `onLoad` 时调用渲染结果文案；支付成功后调用渲染支付成功后的结果文案
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `PromotionID`(number, 活动 ID)
  - `UserToken`(string, 用户鉴权 token)
  - `Version`(number, result.js 传 2, infoend.js 不传)
- **关键字段**：`IsDeductionBonus`、`IsNeedFee`、`IsAudit`
- **业务用途**：根据支付方式与是否审核，组合「提交成功 / 报名失败 / 请耐心等待审核结果 / 报名成功」等结果文案

---

## Activity/GetSignListV2
- **调用文件**：`views/activity/record/index.js`
- **调用方法**：`getSignList`
- **所属模块**：报名记录
- **触发时机**：页面 `onLoad`、切换 Tab、上拉加载更多时调用
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `SearchType`(number, 0 全部、1 待审核、2 已报名、3 已取消、4 待支付)
  - `PageIndex`(number, 页码)
  - `PageSize`(number, 每页数量)
  - `Version`(number, 固定 1)
- **关键字段**：`SignList[].CurrentTime`、`ExpireTime`、`OperationTime`、`Version`、`OrderID`、`SessionID`、`PromotionID`、`OrderStatus`、`IsSupportBilling`
- **业务用途**：渲染我的活动报名记录列表；倒计时待支付订单；区分 V2 跳 `SignUpDetail`、V1 跳 `Detail`

---

## Activity/GetActivitySignDetail
- **调用文件**：`views/activity/record/detail.js`
- **调用方法**：`getActivitySignDetail`
- **所属模块**：报名记录
- **触发时机**：页面 `onLoad`、取消/退款后、倒计时结束时刷新调用
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `PromotionID`(number, 活动 ID)
  - `SessionID`(number, 场次 ID)
  - `OrderID`(number, 订单 ID)
  - `Version`(number, 固定 1)
- **关键字段**：`OrderStatus`（1 待审核、2 待支付、3 已支付、4 已退款、5 退款失败、6 订单关闭、7 已退还、8 退还中、9 已退还、10 退款审核驳回、11 退款审核中）、`PayType`、`Bonus`、`Amount`、`BenefitAmout`、`CodeUrl`、`SessionComfirmList`、`OrderExpireTime`、`CurrentTime`、`PayUrl`、`OrderNo`
- **业务用途**：渲染报名订单详情、券码、入场时间、订单金额；构造支付/退款按钮文案

---

## Activity/CancelOrder
- **调用文件**：`views/activity/record/detail.js`
- **调用方法**：`cancelOrder`
- **所属模块**：报名记录
- **触发时机**：用户点击取消报名（待支付或免费活动）
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `ActivityID`(number, 活动 ID, 即 PromotionID)
  - `OrderID`(number, 订单 ID)
  - `CancelType`(number, 1 已支付订单取消、2 待支付订单取消)
- **业务用途**：取消订单后刷新详情，隐藏取消按钮

---

## Activity/RefundOrder
- **调用文件**：`views/activity/record/detail.js`
- **调用方法**：`refundOrder`
- **所属模块**：报名记录
- **触发时机**：用户确认申请退款或撤销退款申请
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `ActivityID`(number, 活动 ID)
  - `OrderID`(number, 订单 ID)
  - `IsCancelRefund`(boolean, `OrderStatus==11` 时传 true, 撤销退款申请)
- **业务用途**：提交退款申请或撤销申请，刷新详情

---

## Activity/GetBillingOrderList
- **调用文件**：`views/activity/record/invoice.js`
- **调用方法**：`getList`
- **所属模块**：报名记录
- **触发时机**：发票列表页 `onLoad`、上拉加载更多
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `SearchType`(number, 固定 2)
  - `PageID`(number, 页码, 首次为 0, 由接口返回下一页 ID)
  - `PageSize`(number, 每页数量)
- **关键字段**：`BillingList[].OrderID`、`PayAmount`、`OperationTime`、`Photo`、`IsSupportBilling`、`PageID`
- **业务用途**：渲染可开票订单列表，计算选中订单金额合计

---

## Activity/DoBilling
- **调用文件**：`views/activity/record/invoice.js`
- **调用方法**：`doBilling`
- **所属模块**：报名记录
- **触发时机**：用户选中订单后点击「开票」按钮
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `OrderIDList`(array, 选中订单 ID 数组)
- **关键字段**：`ReturnUrl`
- **业务用途**：调用开票后跳转到开票详情页（`redirectTo`）

---

## Activity/GetOrderPayState
- **调用文件**：`views/activity/record/result.js`
- **调用方法**：`getOrderPayState`
- **所属模块**：报名记录
- **触发时机**：支付结果页 `onLoad` 时调用，查询订单支付状态
- **请求参数**：
  - `OrderNo`(string, 订单号)
- **关键字段**：`PayState`（1 支付成功、2 待支付、3 支付超时）、`PromotionID`、`OrderID`、`SessionID`
- **业务用途**：根据支付状态展示「支付成功 / 待支付 / 支付超时」文案与跳转按钮

---

## api/assistantcard/Market/declareHasMarket
- **调用文件**：`views/activity/polymerize/index.js`
- **调用方法**：`declareHasMarket`
- **所属模块**：聚合页
- **触发时机**：页面 `onLoad` 时调用，查询当前店铺是否有团购/活动/优惠
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `shopIdList`(array, URL 参数 shopid 转数组, 无则空数组)
- **关键字段**：`bizCode`（1 成功）、`data.hasTuan`、`data.hasActivity`、`data.hasPromotion`
- **业务用途**：根据返回结果裁剪顶部 Tab（团购/活动/优惠），并设置 Tab 宽度样式（only/left_w/right_w/center/right）

---

## api/assistantcard/Market/getMarketList
- **调用文件**：`views/activity/polymerize/index.js`
- **调用方法**：`getMarketList`
- **所属模块**：聚合页
- **触发时机**：`declareHasMarket` 完成后默认拉第一个 Tab 数据；用户切换 Tab 时调用
- **请求参数**：
  - `MallID`(number, 商场 ID)
  - `shopIdList`(array, 店铺 ID 数组)
  - `marketType`(number, 1 活动、2 优惠、3 团购)
  - `pageIndex`(number, 固定 1)
  - `pageSize`(number, 固定 100)
- **关键字段**：`bizCode`、`data.data`（列表）、`data.totalCount`
- **业务用途**：根据 `marketType` 渲染活动/优惠/团购列表；超过 10 条显示「查看更多」入口，跳转到对应的完整列表页

---

## 辅助文件说明
- **`calendar/index.js`**：日历组件，提供日期选择、周/月视图切换、待办标记、可选日期范围控制，无后端接口调用。关键导出：`initCalendar`、`getSelectedDay`、`setTodoLabels`、`disableDay`、`switchView`、`enableArea`、`enableDays`
- **`components/mc-count/mc-count.js`**：报名数量加减组件，支持 min/max/grade/notEnough 配置，无后端接口调用。关键事件：`callback`（数量变化）、`cancel`（数量减到 min 时触发）
- **`utils/site.js`**：定义活动模块使用的 Cookie Key 常量，导出 `Cookie_ActivitySessionList = 'activity_session_list'`，用于多场次报名时存储选中场次列表

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | Activity/GetActivityInfoV2 | 活动详情 | detail/detail.js |
| 2 | MallCard/Get | 活动详情 | detail/detail.js |
| 3 | Activity/SignUp | 活动详情/报名信息 | detail/detail.js, joininfor/infoconfirm.js |
| 4 | Activity/SignStartRemind | 活动详情 | detail/detail.js |
| 5 | Activity/ActivityStartRemind | 活动详情 | detail/detail.js |
| 6 | Common/RefreshVCode | 活动详情/报名信息 | detail/detail.js, joininfor/index.js |
| 7 | Promotion/GetCategoryListAll | 活动列表 | list/index.js |
| 8 | Promotion/GetList | 活动列表 | list/index.js |
| 9 | Activity/GetSimpleChoiseSessionList | 场次选择 | join/join.js |
| 10 | Activity/GetSimpleChoiseSessionListByDate | 场次选择 | join/join.js |
| 11 | Activity/CheckSession | 场次选择 | join/join.js |
| 12 | Activity/ActivityInfoConfirm | 报名信息 | joininfor/index.js, joininfor/infoconfirm.js |
| 13 | Activity/GetSignUpInfo | 报名信息 | joininfor/index.js |
| 14 | Activity/ActivitySignUpWithSignInfo | 报名信息 | joininfor/index.js, joininfor/infoconfirm.js |
| 15 | Activity/GetActivityInfo | 报名信息/支付结果 | joininfor/infoend.js, record/result.js |
| 16 | Activity/GetSignListV2 | 报名记录 | record/index.js |
| 17 | Activity/GetActivitySignDetail | 报名记录 | record/detail.js |
| 18 | Activity/CancelOrder | 报名记录 | record/detail.js |
| 19 | Activity/RefundOrder | 报名记录 | record/detail.js |
| 20 | Activity/GetBillingOrderList | 报名记录 | record/invoice.js |
| 21 | Activity/DoBilling | 报名记录 | record/invoice.js |
| 22 | Activity/GetOrderPayState | 报名记录 | record/result.js |
| 23 | api/assistantcard/Market/declareHasMarket | 聚合页 | polymerize/index.js |
| 24 | api/assistantcard/Market/getMarketList | 聚合页 | polymerize/index.js |

---

## 关键业务流程串联
### 报名主流程（多场次 + 报名信息 + 支付）

1. 活动详情 `detail/detail.js` 调 `GetActivityInfoV2` 渲染详情
2. 用户点击报名，调 `MallCard/Get` 校验会员卡等级
3. `DeductionBonus` 校验积分是否足够 → 多场次跳转 `DateChoice`
4. 场次选择 `join/join.js` 调 `GetSimpleChoiseSessionList` 拉场次
5. `GetSimpleChoiseSessionListByDate` 切换日期
6. `CheckSession` 校验库存 → 写入 Cookie `activity_session_list` 跳 `signupV2`
7. 报名信息填写 `joininfor/index.js` 调 `ActivityInfoConfirm` 拉确认信息
8. `GetSignUpInfo` 拉自定义字段 → 用户填写后 `submitSignUp` 调 `ActivitySignUpWithSignInfo` 提交
9. 支付结果 `record/result.js` 调 `GetOrderPayState` 查询支付状态
10. `GetActivityInfo` 渲染结果文案
11. 订单详情 `record/detail.js` 调 `GetActivitySignDetail` 渲染详情
12. `RefundOrder` / `CancelOrder` 处理取消退款

### 报名主流程（单场次 + 无报名信息）

1. 活动详情 `GetActivityInfoV2` 渲染
2. 用户点击报名，校验通过后直接 `SignPost` 调 `Activity/SignUp`
3. 报名成功，根据 `IsNeedFee` 跳支付或成功页

### 列表浏览流程

1. 活动列表 `list/index.js` 调 `GetCategoryListAll` 拉分类
2. `GetList` 拉有效期列表 → 滚动到底继续拉
3. 拉完有效期再拉往期回顾（`dataType=1`）
4. 聚合页 `polymerize/index.js` 调 `declareHasMarket` 检查 Tab 可见性
5. `getMarketList` 拉对应 Tab 数据

### 发票流程

1. 发票列表 `record/invoice.js` 调 `GetBillingOrderList` 拉可开票订单
2. 选中订单后调 `DoBilling`
3. 跳转开票详情页 `ReturnUrl`
