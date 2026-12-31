# index(自定义装修首页) 接口调用清单

> 本文档整理 `views/index/` 模块的后端接口调用情况。`views/index/index.js` 页面自身不直接调用任何接口，全部数据加载委托给通用装修页框架 `utils/page/initPageData.js`（通过 `initPageData.setPage(this)` 挂载方法）。下列接口为该页面生命周期链路上由框架触发的核心接口。

## 模块概览
- `index.js`：自定义装修首页页面文件，无直接接口调用，页面数据加载、会员卡、模块渲染均由 `initPageData.js` 框架承载

## API 根路径约定
- `getApp().globalData.domain` → 主接口域名，拼接各业务模块接口路径
- `api.ApiRootUrl_Shopping` → 电商/分销相关接口前缀
- 页面数据(装修配置)通过 `getData.getPageData` 封装拉取，非直接 invokeAPI

## 页面接口触发说明
`index.js` 的关键方法与框架接口映射：
- `onLoad` → `loadPageData()`：加载装修页配置数据并按模块类型(PageAsse)分发子接口
- `onShow`/`loadPageData` 回调 → `getUserAndMallCard()`：登录态下拉取用户与会员卡信息
- `onShow`/回调 → `renderLoginTemps()`：渲染登录态模块
- `onReachBottom` → `reachBottom()`：上拉触底加载长图等分页内容

---

## api/user/user/GetUserAndMallCard
- **调用文件**：`utils/page/initPageData.js`（由 `views/index/index.js` 的 `getUserAndMallCard` 触发）
- **调用方法**：`getUserAndMallCard`
- **所属模块**：会员卡
- **触发时机**：首页加载后及 onShow 时，用户已登录则调用
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：用户信息、会员卡信息(卡号、条形码、二维码等)
- **业务用途**：获取当前用户信息与会员卡数据，用于首页会员卡区域展示（卡号、条形码、二维码、卡标题）。

---

## api/hui/Promotion/GetList
- **调用文件**：`utils/page/initPageData.js`（由 `views/index/index.js` 装修模块 PageAsse=16 触发）
- **调用方法**：`getPromotionList`
- **所属模块**：优惠模块
- **触发时机**：首页装修配置中含优惠模块(PageAsse=16)时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - 分页参数(PageIndex/PageSize)
- **关键字段**：优惠活动列表
- **业务用途**：加载首页优惠模块的活动列表并渲染。

---

## api/gift/giftmanager/GetGiftInfoList
- **调用文件**：`utils/page/initPageData.js`（由 `views/index/index.js` 装修模块 PageAsse=17 触发）
- **调用方法**：`getGiftInfo`
- **所属模块**：积分/礼品模块
- **触发时机**：首页装修配置中含积分模块(PageAsse=17)时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - 分页参数
- **关键字段**：礼品信息列表
- **业务用途**：加载首页积分/礼品兑换模块列表并渲染。

---

## api/goldpark/Member/GetNewTip
- **调用文件**：`utils/page/initPageData.js`（由 `views/index/index.js` 渲染登录态模块时触发）
- **调用方法**：`getNewTip`
- **所属模块**：金币乐园提示
- **触发时机**：首页含 PageAsse=2 模块且已登录时调用
- **请求参数**：
  - `MallId`(string, 商场ID)
- **关键字段**：`d`(新提示标识)
- **业务用途**：获取金币乐园相关的新消息提示红点状态，写入对应装修模块的 showtipnew 字段。

---

## 辅助文件说明
- **`views/index/index.js`**：自定义装修首页页面文件，仅定义 data 与生命周期钩子，所有数据加载与接口调用均委托 `utils/page/initPageData.js` 框架层。关键方法：`onLoad`(初始化并 loadPageData)、`onShow`(刷新会员卡)、`onReachBottom`(触底加载)、`onShareAppMessage`(分享)。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 触发来源 |
| --- | --- | --- | --- |
| 1 | api/user/user/GetUserAndMallCard | 会员卡 | index.js getUserAndMallCard → initPageData |
| 2 | api/hui/Promotion/GetList | 优惠模块 | 装修模块 PageAsse=16 → initPageData |
| 3 | api/gift/giftmanager/GetGiftInfoList | 积分/礼品模块 | 装修模块 PageAsse=17 → initPageData |
| 4 | api/goldpark/Member/GetNewTip | 金币乐园提示 | 登录态模块 PageAsse=2 → initPageData |

> 说明：`initPageData.js` 作为通用框架还封装了活动列表、长图、优惠券数、分销汇总、会员等级、开卡等更多接口，供多个装修页共享；本清单仅列出首页(`views/index/`)生命周期直接触发的核心接口。完整框架接口以 `utils/page/initPageData.js` 为准。

---

## 关键业务流程串联
### 首页加载流程
1. `onLoad` 设置 loadPageData(含 PageID) 并调用 `loadPageData()`
2. 框架 `getData.getPageData` 拉取装修配置，回调中按模块类型(PageAsse)分发子接口
3. 已登录则 `getUserAndMallCard` 拉取会员卡、`renderLoginTemps` 渲染登录态模块
4. 遍历装修模块：优惠(16)→GetList、积分(17)→GetGiftInfoList、活动(15)、长图(20)等
5. 含金币乐园模块(2)时 `getNewTip` 拉取红点提示
6. `onReachBottom` 触发 `reachBottom` 加载长图分页内容