# promotion 模块：老项目（微信原生）领先于新项目（uni-app）的功能/逻辑清单

> 一句话总览：新项目基本迁移了 index / list / detail / couponRecords 四个页面的主干流程，但**普遍丢失了埋点统计、全局组件（悬浮导航/弹窗广告）、活动标签（ActLabels）展示**，且 **detail 的「领取结果异步轮询」和 couponRecords 的「领取状态筛选 Tab」两大核心业务逻辑被整体删除**，属于功能性缺失而非样式差异。

## 文件映射

| 功能 | 老项目（weapp） | 新项目（uni-app） |
|------|----------------|-------------------|
| 优惠首页 | `views/promotion/index/index.js` `.wxml` | `promotion/index.vue` |
| 优惠列表 | `views/promotion/list/list.js` `.wxml` | `promotion/list.vue` |
| 优惠详情 | `views/promotion/detail/detail.js` `.wxml` | `promotion/detail.vue` |
| 领取记录 | `views/promotion/couponRecords/couponRecords.js` `.wxml` | `promotion/couponRecords.vue` |

页面数量一致，无整页缺失。以下为逐页「老项目领先点」。

---

## 一、detail 优惠详情（缺失最严重）

### 1.1 【核心】领取结果异步轮询 getUserReceiveStatus 整体丢失
- 老项目：领券成功后（`detail.js:507-519`）弹出「正在提交请求…」，随后 `setTimeout` 调用 `getUserReceiveStatus`（`detail.js:559-653`）轮询后端真实发放结果，最多重试 3 次（2s/3s 间隔），并按 `ReceiveStatus` 区分 5 种终态：领取成功 / 领取失败 / 部分领取成功 / 领取中(继续轮询) / 领取超时，每种状态对应不同图标、文案、提示。
- 新项目：`detail.vue:620-624` 领券成功后仅设 `isReceiveSuccess=true` 显示「已领取」，**完全没有轮询、没有 GetUserReceiveStatus 调用、没有中间/失败/超时/部分成功状态**。
- 影响：优惠券多为异步发放，新版把「提交成功」当成「领取成功」，用户无法看到真实发放结果与失败原因，属于业务准确性缺陷。

### 1.2 领取错误码 507（等级卡限制）专用提示丢失
- 老项目：`lead` 的 errorCallback 中 `res.m==507` 时（`detail.js:542-547`）弹出专用 `mc-confirm`（`detail.wxml:75-80`「领取权益限制 / 以下等级卡可领取」+ `errorwords`）。
- 新项目：`detail.vue:630-636` 只有通用失败分支，未识别 507，也没有对应的「领取权益限制」弹窗。
- 影响：等级卡不满足时用户看不到「哪些等级卡可领」的引导。

### 1.3 领取结果弹窗的状态化按钮/文案退化
- 老项目：`mc-alert`（`detail.wxml:60-72`）按 `receiveStatus` 动态切换图片、成功/失败样式、按钮文案「查看券包 / 查看领取记录」，`closeReceivePop`/`confirmCallBack` 依据 `$confirmType` 分别跳转登录 URL 或券包。
- 新项目：`detail.vue:53-70` 仅成功/失败两态，按钮固定「查看领取记录 / 确定」，`closeReceivePop`（`detail.vue:714-716`）只关闭弹窗不做跳转分流。

### 1.4 顶图 ActLabels 活动标签丢失
- 老项目：`detail.wxml:12-14` 顶图上渲染 `detailData.ActLabels` 标签。
- 新项目：`detail.vue:6-8` 顶图无任何 ActLabels 标签渲染。

### 1.5 分享按钮的条件显示 & IsSupportAppletShare 丢失
- 老项目：分享按钮 `wx:if="{{!detailData.NotShowInList && detailData.IsSupportAppletShare}}"`（`detail.wxml:22`），并按 `IsSupportAppletShare` 调 `showShareMenu/hideShareMenu`（`detail.js:149`）。
- 新项目：`detail.vue:15-20` 分享入口无条件展示；`detail.vue:270-274` 仅按 `NotShowInList` 隐藏菜单，丢弃了 `IsSupportAppletShare` 判断。

### 1.6 统计埋点与全局组件丢失
- 老项目 `detail.wxml:59` 有 `<mc-statistics title signid curentpage hasRef>`；`detail.wxml:81` 有 `<mc-floatnavi-global locateid="3">`。
- 新项目 detail.vue 两者均无。
- 附注：老版 Status==3 已领张数用字段 `UserGetCount`（`detail.js:240`），新版改用 `UserReceiveCount`（`detail.vue:367`）——若接口字段未同步，会导致「已领 N 张」显示为空。

---

## 二、couponRecords 领取记录

### 2.1 【核心】领取状态筛选 Tab（全部/领取成功/领取中/领取失败）整体丢失
- 老项目：`couponRecords.js:24-38` 定义 `navList` 四个 Tab，`checkednav`（`:88-105`）切换 `searchType` 并作为 `SearchType` 传入 `GetUserReveiveRecordList`（`:122`），`.wxml:5-7` 渲染顶部 Tab 栏。
- 新项目：`couponRecords.vue` 中促销记录路径（非 couponCenter）**没有任何状态筛选 Tab**，`getList` 的 passData 只传 `PromotionID=''`（`:212-213`），**不再传 `SearchType`**。新增的 tabs 只服务于支付宝券（couponCenter），与老版促销记录筛选无关。
- 影响：用户无法按「成功/领取中/失败」筛选领取记录，只能看全部列表。

### 2.2 「领取中」页脚提示丢失
- 老项目：`.wxml:38` 当 `currentTab==2`（领取中）时显示「最终领取结果以系统实际发放结果为准」。
- 新项目：`couponRecords.vue:76-78` 页脚只有「查看券包」按钮，无该提示（因 Tab 已被删）。

### 2.3 统计埋点丢失
- 老项目 `.wxml:45` `<mc-statistics curentpage="wsk_home/promotion/couponRecords">`；新项目无。

---

## 三、index 优惠首页

### 3.1 ActLabels 活动标签整体丢失
- 老项目：`index.wxml` 在 listStyleType==1（`:56-58`）、type4（`:77-79`）、其他模板（`:112-119` 含 `tags`/`tags nor`）多处渲染 `item.ActLabels`。
- 新项目：`index.vue` 三个模板分支（`:41-116`）**全部删除了 ActLabels 标签渲染**。

### 3.2 点击埋点 tapProxy 丢失
- 老项目：分类项与列表项用 `bindtap="tapProxy" data-eventarg="HuiClickHui/HuiClickHuiGroup/ActivityClickActivity" data-iconname`（`index.wxml:32,46,72,110,141,167`）上报点击事件。
- 新项目：`index.vue` 统一改为 `@tap="gotoPage"`（`:29,43,66,101,125,148`），**丢失了 eventarg/iconname 点击埋点**。

### 3.3 mc-statistics / mc-popad / mc-floatnavi-global 三个全局组件丢失
- 老项目 `index.wxml:195-198`：`mc-statistics`（页面 PV 埋点）、`mc-popad`（type==1 活动页弹窗广告）、`mc-floatnavi-global`（悬浮导航，locateid 按 type 取 4/3）。
- 新项目 index.vue：三者均无（`locateid` 逻辑也一并删除）。

### 3.4 推荐位 mc-featured 微信广告参数丢失
- 老项目：`index.wxml:40` 传 `WechatAdType`、`wechatAdID`、`imgName`。
- 新项目：`index.vue:37` 仅传 `linkUrl/customStyle/imgUrl`，丢失微信广告类型/ID/名称，影响广告点击上报。

### 3.5 日历「取消/清空日期」边界处理丢失
- 老项目：`getSelectData`（`index.js:516-530`）对 `e.detail.date` 为空做判断——空则 `timeType:0`、清空起止日期（相当于取消筛选恢复全部）；`mc-calendar` 还绑定了 `bindcancel="resetBoxStatus"`（`index.wxml:197`）。
- 新项目：`getSelectData`（`index.vue:638-648`）未判断日期是否为空，恒设 `timeType=6` 并拼 `00:00:00/23:59:59`；`mc-calendar` 只绑 `@select` 无 cancel（`index.vue:170`）。
- 影响：用户取消/清空日历选择后无法恢复到「全部」列表。

### 3.6 下拉刷新容器差异
- 老项目：内层 `scroll-view` 带 `refresher-enabled / refresher-triggered / bindrefresherrefresh="onRefresh"` + `triggred` 状态（`index.wxml:8`），刷新时重置并重新 `getInitData`。
- 新项目：改为普通 `<view scroll-y>`（`index.vue:5`，非 scroll-view），下拉刷新依赖页面级 `onPullDownRefresh`，且刷新时只 `getCurrentData` 未重新 `getInitData`（不刷新头图/分类/推荐位）。

---

## 四、list 优惠列表

### 4.1 ActLabels 活动标签整体丢失
- 老项目：`list.wxml` 在 listStyleType==1（`:100-102`）与其他模板（`:117-125` 含 `tags top`/`tags nor`）渲染 `item.ActLabels`。
- 新项目：`list.vue`（`:64-102`）两个分支均无 ActLabels 渲染。

### 4.2 mc-statistics / mc-floatnavi-global 丢失
- 老项目 `list.wxml:198-199`：`<mc-statistics curentpage="wsk_home/promotion/list|promotion">`、`<mc-floatnavi-global locateid="3">`。
- 新项目 list.vue 两者均无。

### 4.3 遮罩 catchtouchmove 处理不完整
- 老项目：分类/排序弹层与遮罩用 `catchtouchmove="true"` 阻止穿透滚动（`list.wxml:24,30,40,55`）。
- 新项目：改用 `@touchmove.stop.prevent="preventTouchMove"`（`list.vue:19,25,35,50`），但组件内**未定义 `preventTouchMove` 方法**，阻止穿透依赖 `.stop.prevent` 修饰符，方法缺失存在隐患。

### 4.4 innitCateData 分支残留 setData
- 老项目 `list.js:449-452` else 分支为空 setData（原生合法）。
- 新项目 `list.vue:592-594` else 分支保留 `that.setData({})`，uni-app Vue 组件无 `setData`，若命中该分支会报错（cateData 已有数据时）。

---

## 汇总（老项目领先点，共 16 条）

严重（业务逻辑/数据准确性）：
- detail 领取结果异步轮询（1.1）
- detail 507 等级卡限制提示（1.2）
- couponRecords 领取状态筛选 Tab + SearchType（2.1）

普遍性缺失（多页共性）：
- ActLabels 活动标签展示（detail/index/list 三页全丢：1.4 / 3.1 / 4.1）
- 埋点统计 mc-statistics + tapProxy 点击埋点（1.6 / 2.3 / 3.2 / 3.3 / 4.2）
- 全局组件 mc-floatnavi-global 悬浮导航、mc-popad 弹窗广告（1.6 / 3.3 / 4.2）

其他细节：分享按钮条件显示（1.5）、领取弹窗状态化（1.3）、推荐位广告参数（3.4）、日历取消/清空处理（3.5）、下拉刷新范围（3.6）、遮罩穿透与 setData 残留（4.3 / 4.4）。
