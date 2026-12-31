# activity 模块：老项目领先 / 新项目缺失清单

> 对比对象
> - 老项目（微信原生）：`Mallcoo.Weapp.Mall/views/activity`
> - 新项目（uni-app）：`uni-mall-cli/src/v/marketing/activity`
>
> 说明：仅列「老项目有、新项目缺失或实现不完整」的方向；新项目额外新增/优化的点（图片 `_raw` 高清、DataSource 走 store 等）已忽略。

## 优先级要点汇总

| # | 页面 | 领先点 | 影响 | 优先级 |
|---|------|--------|------|--------|
| 1 | polymerize | 整个「团购+活动+优惠」三合一聚合落地页缺失 | 整块营销落地页丢失 | 高 |
| 2 | detail | 会员卡等级优惠价（MemberPrice）整套缺失 | 会员价不显示、下单不传参、按原价计费 | 高 |
| 3 | detail | 防刷图形验证码（AntiBrushing）整套缺失 | 开启防刷的活动无校验、332 不处理 | 高 |
| 4 | detail | 订阅消息（1000/1001/1002）+ authApplyId 全链路缺失 | 收不到活动订阅通知 | 高 |
| 5 | detail | 首屏视频播放（VideoUrl）缺失 | 视频活动首屏只显示封面 | 高 |
| 6 | detail | 「报名开始提醒 / 活动开始提醒」两按钮及接口缺失 | 无法设置提醒 | 高 |
| 7 | record/detail | 「小计 / 优惠券优惠 / 合计」明细缺失 | 用券订单金额展示错误/不透明 | 高 |
| 8 | record/detail | 退款审核驳回后无法重新申请退款（被拦截） | 业务能力丢失 | 高 |
| 9 | join/signup | 优惠券/折扣（mc-discount）+ 报名各类限制校验缺失 | 报名优惠不可用、可超额选择 | 高 |
| 10 | list | scroll-view→view、windowHeight 未计算、下拉刷新重复数据 | 布局/滚动/刷新缺陷 | 高 |
| 11 | join/joininfor | infoconfirm / infoend 页无对应；积分不足失败态丢失 | 结果页失败分支缺失 | 中高 |
| 12 | record/invoice | 开票列表 `SearchType` 由 2 改成 0 | 拉取可开票订单集合可能错误 | 中高 |
| 13 | detail/list | 活动标签 ActLabels、活动地址 ActAddress 展示缺失 | 标签/地点不显示 | 中 |
| 14 | 全模块 | 埋点 mc-statistics / tapProxy、mc-floatnavi-global、跨商场 mallId 切换缺失 | 统计与全局入口缺失 | 中 |
| 15 | detail/mc-count | throttle 防连点失效、mc-count `cancel` 事件缺失 | 重复提交、减到最小值不通知父组件 | 中 |

---

## 一、polymerize（活动促销聚合页）— 整页缺失

新项目全库检索 `polymerize`、`declareHasMarket`、`getMarketList` 均无命中，`list.vue` 是「活动列表」页（分类树+筛选，对应老 activity/list），不能替代 polymerize。

老项目 `activity/polymerize/index.js` + `index.wxml` 实现：
- **三合一聚合入口**：顶部 tab 团购(type3)/活动(type1)/优惠(type2)（`index.js:15-31`）。
- **动态 tab 探测**：`onLoad` 调 `declareHasMarket`（`index.js:97-153`，`api/assistantcard/Market/declareHasMarket`），按商场/店铺能力删 tab（`deleteTab` `index.js:91-95`），按剩余 tab 数计算背景样式 only/left_w/right_w/center（`index.js:119-135`），全无数据显示「敬请期待」（`index.wxml:70-73`）。
- **列表加载**：`getMarketList`（`index.js:155-210`，pageSize=100），按 type 分别 `formatImgUrl(...750,340)`、拼「共 N 个活动/优惠」文案；团购算 `pay=金额+积分`（`index.js:186-195`），按 tuanType 显示「拼团/秒杀」角标（`index.wxml:37-38`）。
- **交互/边界**：`shopid` 按店铺过滤；`showMore` 条数>10 显示「查看更多」并按 type 跳转 hui/promotion/list 或 tuan（`checkMore` `index.js:212-224`）；按 statusBarHeight/windowHeight 计算导航与分页高度；活动/优惠卡片「即将开始/进行中」角标与「立即参与/立即领取」；分享好友/朋友圈（`index.js:250-262`）。

**影响**：失去三合一营销聚合落地页，以及动态收起空 tab、团购价/积分/拼团秒杀角标、聚合分享一整套逻辑。

> 附：`template/activListItemCCode.wxml`（活动列表项模板，6 种 PromotionDisplayStyle，含报名余量/头像/名额不限，`:5-127`）无独立对应文件，是否已内联进新版 `list.vue` 需另核对。
> 附：`calendar` **不是缺失** —— 老 `calendar/index.js` 是开源日历控件 wx_calendar（非页面），新项目已逐行移植为 `calendar.js`，仅去掉 `tapDayItem`/`jumpToToday` 里的 `pages.submitfuc()` 回调（`calendar.js:412-435,639-657`）。

## 二、detail（活动详情）— 回归最集中

老：`activity/detail/detail.js` + `detail.wxml`；新：`activity/detail.vue` + `components/MediaPreviewer.vue`。

### 整块功能缺失
1. **首屏视频播放**：老 `detail.wxml:10-11` 有 `VideoUrl` 判断渲染 `<video>`；新 `detail.vue:6-8` 只有 `<image>`，无视频分支。
2. **活动标签 ActLabels**：老 `detail.wxml:12-14` 循环渲染 `.tags`；新无。
3. **活动地址 ActAddress**：老 `detail.wxml:33-37` 有地址行；新 `detail.vue:22-42` 只有时间/卡类型/名额，缺地址。
4. **会员卡等级优惠价（MemberPrice）整套**：老 `detail.js` `initMemberPrice`(674-702)、`toggleMemberPriceList/closeMemberPriceList/selectMemberPrice/openMemberCard`(705-751)、`getActivityInfo`(326-333) 用选中卡 `DeductionBonus` 覆盖价格、`SignPost` 带 `memberId/MemberLevelCardTypeID/MemberID`(759-761,791-805)、WXML `93-162` 整套 UI；新 `detail.vue` 无任何 memberPrice 字段与传参。
5. **防刷验证码（AntiBrushing）**：老有 `captchTextarea/captchkeyConfirm/captchkeyCancel/refreshCaptch`(636-671)、`SignPost` 带 `InputCode/ImageKeyword`、错误码 `332` 处理(899,910-921)、WXML modal(168-173)；新全无，errorCallback 无 332 分支。
6. **订阅消息（msgkey 1000/1001/1002）+ authApplyId 全链路**：老 `subscribeMessageConfig`(47-60)、`subscribeSignUpMessage`(1050-1064)、`subscribeSignMessage`(1066-1069)、`subscribeActivityStartMessage`(1070-1073)；新报名直接 `signUp()`，全链路不带 authApplyId。
7. **「报名开始提醒 / 活动开始提醒」**：老 AnotherStatus=1 按 `IsShowSignRemindBtn` 设文案(261-262)，`signRemind`→`SignStartRemind`(1075-1090)、`IsShowActivityRemindBtn` 渲染「活动开始提醒」按钮→`ActivityStartRemind`(1091-1106)；新写死「报名即将开始」恒 disabled，switch 无对应 case，无提醒按钮与接口。
8. **海报分享面板 + 分享回流**：老 `shareThis/closepal`(1169-1179)、`mc-share` 海报(176)、`onShareTimeline` 带 id/changeMid/pageUrl(1193-1200)；新 `onShareTimeline`(1042-1047) 调不存在的 `this.closepal()` 会报错且 query 为空。
9. **埋点 mc-statistics / tapProxy**：老 WXML `177` mc-statistics、报名按钮 `tapProxy data-eventarg="ActivityDetailClickSignNow"`(92)；新直接 `@tap="startTap"`，无埋点。
10. **悬浮导航 mc-floatnavi-global**：老 WXML `206` `locateid="4"`；新无。
11. **跨商场 mallId 切换**：老 `onLoad`(76-80) `options.mallId` 不同则 `switchMall`；新只取 `options.id`。

### 业务分支/判断差异
12. `IsSupportAppletShare` 控制系统分享菜单：老 `detail.js:133` `showShareMenu/hideShareMenu`；新无。
13. `IsHideFeeTip` 隐藏费用提示：老 `detail.js:300`；新未处理，仍强制显示「免费参与」。
14. `IsIncludeVipCard` 报名条件文案：老 `174-197` 设 `p_ConditionInfo` 展示「限+VipCardName」；新 `330-354` 未设区块显示开关，仅限 VIP 卡的活动报名条件可能不展示。
15. `DeductionBonus` 判断：老 `522-541` 有 `needDeductionBonus>0` 前置判断且支持会员价；新 `678-679` 无 `>0` 前置、不支持会员价。
16. m=1 但 `res.d` 为空的失败提示：老 `880-882` `ShowFail`；新缺该分支。
17. 报名要求 DeductionBonus 明细：老 WXML `72-80` 逐段 text 展示；新 `64-72` 注释掉改为字符串拼接，依赖初始值 `block`（老为 `display`），拼接条件敏感。

### MediaPreviewer 组件问题（非老项目领先，但新组件不可用）
- `detail.vue` 未 import/使用该组件（孤立）；组件内用 `document.getElementsByTagName('video')` 小程序端不可用；模板缺 image 分支；触摸滑动未绑定。

## 三、list（活动列表）

老：`activity/list/index.*`；新：`activity/list.vue`。共 13 条，重点：
1. **外层 `scroll-view`→普通 `view`**：老 `index.wxml:11` 固定高度 scroll-view 带 `refresher`/`bindscrolltolower`；新 `list.vue:5` `<view scroll-y>`，`scroll-y` 对 view 无效，自定义下拉刷新与触底加载丢失，改依赖页面级钩子。
2. **`windowHeight`/`navigationBarHeight` 未计算**：老 `index.js:14,117-123` 计算；新 `data()` 未定义但模板 `4-5` 引用 → `padding-top:undefinedpx`、`height:undefinedpx`，内容可能被顶部遮挡。**确定缺陷**。
3. **下拉刷新逻辑有 bug**：老 `onRefresh`(999-1013) 重置两个列表并同时刷新分类与列表；新 `onPullDownRefresh`(1242-1252) 把 `activOldListJson` 清空写了两遍、漏清 `activityListJson`（下拉后主列表数据叠加重复），且未调 `getInitData()`（分类不刷新）。**确定缺陷**。
4. `triggred` 刷新状态整个丢失。
5. 分类点击埋点 `tapProxy + data-eventarg="ActivityClickActivityGroup"` 丢失（`index.wxml:35,45` → `list.vue:28,38`）。
6. `mc-statistics`(index.wxml:118)、`mc-floatnavi-global`(120)、`mc-head` 的 `backdelta/homeurl`(9) 缺失。
7. 往期回顾 `Sicon-review` 图标丢失（`index.wxml:103-104`）。
8. `getSelectData` 缺「取消/清空日期」分支：老 `967-983` 三元判空、`timeType=6:0`；新 `1254-1263` 恒 `timeType=6`，取消选择时用空日期查询。
9. `onShareAppMessage` 退化：老 `987-993` 返回 title/path；新 `500-502` 返回未定义的 `shareData`。
10. 「报名-全部」`UpdateIsNeedSign` 由 `null` 改成 `'all'`（`720-726`→`1027-1033`），可能传出非预期参数。
11. 各请求缺 try/catch 兜底，reject 时无 toast、loading/triggred 不复位。

## 四、join / joininfor（报名相关）

页面对应：`join.vue`←`join/join.*`；`signup.vue`←`joininfor/index.*`；**`joininfor/infoconfirm.*`（单场次确认页）无对应文件；`joininfor/infoend.*`（独立结果页）功能部分并入 signup 弹窗，失败态未承接**。

### join.vue 缺失
1. **会员卡等级报名（memberId/MemberLevelCardTypeID）整链路缺失**（`join.js:52,124-126,858-860`）。
2. **报名次数限制提示 signTips + UI 缺失**（`join.js:198-214`、`join.wxml:34-37`）。
3. **周期/单日限制校验大面积缺失**：`IsSignCycleLimit` 周期上限(482-502)、`DayCycleSessionLimit`/`DayCyclePersionLimit`(515-526)、`StoreRemaindCount` 动态重算(552-555,598-609)、`SignLimitCount==1` 总量提示(569-574)，新 `sessionChoice`(545-610) 全无。
4. **「已报满」IsFullySession 处理缺失**（老 `473-476` + `wxml:41,48-49`）。
5. mc-count 取消回调 `cancelCallback` 缺失（`wxml:58`+`629-653`），且 min 由 0 改成 1。
6. `nextTap` 周期剩余人次校验缺失（老 `703-707`）。
7. `authApplyId` 透传缺失（`51,853,861`）。
8. 库存二次校验由专用 `CheckSession` 降级为复用 `GetChoiseSessionList`，且提交列表不去重。

### signup.vue 缺失
9. **多场次「活动明细」整块缺失**（老 `index.wxml:19-36`+`index.js:235-250,289-293`）。
10. **优惠券/折扣 mc-discount 整块缺失**：老 `index.wxml:249-264`+`296-307`，`SignUp` 带 `RightsList`(940)；新无 mc-discount，postData 不含 RightsList。
11. **payType 2/3 且「无需实付」(IsNeedPayAmount=false) 分支缺失**：老 `995-1017` 先判无需实付走成功文案；新 `1208-1214` 无条件走支付，可能用空 PayUrl 拉起支付。
12. 防刷验证码触发条件由 `IsShowAntiBrushing` 改为 URL 参数 `showBrushing`，且丢失 m==332 失败处理。
13. onShow 重刷验证码/从响应初始化验证码缺失。
14. `getKey` 未处理视频类型(Type 17)（老 `1284`）。

## 五、record（报名记录）

老：`activity/record/*`；新：`activity/record/{index,detail,invoice,result}.vue`。

### detail（回归最集中）
1. **「小计 / 优惠券优惠(-￥BenefitAmout) / 合计」整块缺失**：老 `detail.js:205-225` 计算 `subtotal/total`，`detail.wxml:131-142` 渲染；新仍是旧式「支付{积分}/支付金额」，无优惠抵扣与合计。
2. **「审核驳回原因 AuditRefundRemark」行缺失**（老 `detail.wxml:105-108`）。
3. **退款驳回后「重新提交退款」被禁用**：老 orderStatus==10 允许再次退款(`169-173,325-333`)；新 `refund()`(521-524) 加 `if(OrderStatus==10) return` 拦截。
4. 免费活动缺 `IsHideFeeTip` 判断（老 `detail.wxml:14`）。
5. 「查看付款明细」缺 `ActualPayAmount>0` 条件（老 `162-164`）。
6. 活动场次名称字段缺失：老渲染 `item.name`/`SessionName`（`wxml:60,64`+`js:196`）；新只渲染时间。
7. 文案差异：退款提示「场次结束前」vs「活动开始前」；orderStatus==3 退款弹窗新版误写「确定要取消退款申请吗？」。

### index / invoice / result
- index：OrderStatus==4 文案由「已取消」改为「报名失败」（`wxml:44-46`→`vue:47-49`），与 tab/detail 不一致。
- **invoice：列表接口 `SearchType` 由 2(老 `invoice.js:60`) 改为 0(新 `invoice.vue:161`)**，拉取可开票订单集合可能错误，需重点核实。
- result：基本完整，仅 `manualTap` 去掉已注释的空分支，无影响。

## 六、mc-count 组件（activity/components/mc-count）

1. **throttle 防连点失效**：老 `mc-count.js:98,107` 组件定义时创建一次节流函数；新 `mc-count.vue:131-148` 每次点击 `this.$common.throttle(()=>{},500)()` 现建现调，节流形同虚设 → 快速连点连续触发 `updateVal`/`callback`。
2. **`cancel` 事件缺失**：老 `mc-count.js:115-117` 减到 `input==min` 时 `triggerEvent('cancel')`；新 `btnMinus`(140-148) 无 emit，父级「减到最小值移除项」逻辑永不触发。
3. 输入框 tap 拦截从 input 上移到最外层 view（`wxml:4`→`vue:2`），基本等价。
