# Design Document

## 1. 技术栈与约束

| 项 | 取值 |
|----|------|
| 配置体系 | **componentsconfig**（`/api/customv3` 组件定义 + 页面编排） |
| C 端读取 | `POST api/customv3/pageRender/get`，一次请求拿整页 |
| 页面 key | `hklandhomeconfig`（格式须匹配 `^[a-z][a-z0-9_]{1,31}$`） |
| 组件定义 | `type=2` 定制组件，**`supportMallIds` 必填** |
| 组件注册 | `mp-mcp customComponent`（`usedForType = 1`） |
| 模板映射 | `custom/香港置地V2/extra/page/templateMapping_c.js` |
| 商场简称 | `wbc`（待确认，见 requirements 待确认事项 #1） |
| 组件前缀 | `wbc`（标签名）/ `mc-` 复用公共组件 |
| 主题色 | `$theme-color: #d9bc89`（已存在于 `extra/_variables.scss`） |
| 图片组件 | 统一用 `mc-image`，禁止原生 `<image>` |
| 样式 | `.scss`，禁止 `.wxss` |

**参考实现**：颐堤港 `feature/yitiport-home-anim` 分支
- 读取通道 `custom/颐堤港/extra/apis/homeV2Config.js`
- 组件目录 `custom/颐堤港/extra/components/homeV2/`（9 个组件 + `scrollAnimBehavior.js`）

> **注意区分两套并列体系**：旧的 `getConfig` + 单 key 平铺（master 分支 `mc-custom-banner` 用的 `ydgCustomComponentConfig`）属于 `config-driven-component`；本需求用的是 componentsconfig（每组件独立定义 + 页面编排 + 发布）。两者非新旧替代，但**不可混用**。

---

## 2. 整体架构

```
┌─────────────────────────────────────────────────────────┐
│ 管理后台 custom.mp.mallcoo.cn  (/api/customv3)           │
│                                                          │
│  组件定义 PageComponent ×9（全局资产，schema）             │
│   COMP_xxx 香港置地-小程序-首页-Banner组件                 │
│   COMP_xxx 香港置地-小程序-首页-固底组件                   │
│   …                                                      │
│                    ↓ 被页面引用                           │
│  页面定义 CustomPageDef (mallId=?, key=hklandhomeconfig)  │
│   ├─ components[]   草稿：componentNo + sort + 配置值      │
│   └─ 线上快照        publish 时拷贝，C 端只读这份           │
├─────────────────────────────────────────────────────────┤
│ 小程序 custom/香港置地V2                                  │
│  views/home/index_c/          首页四件套                  │
│  extra/apis/homeConfig.js     pageRender/get + Promise缓存│
│  extra/components/homeV2/     9 个定制组件                │
│  extra/template/wbc*CCode.wxml                           │
│  extra/page/templateMapping_c.js                         │
└─────────────────────────────────────────────────────────┘
```

**数据流**：后台填值 → `publish` 写线上快照 → 小程序 `pageRender/get` 一次拉取整页 → 按 `componentName` 建 map → 各组件取自己的 `configItemValues` → 渲染。

**两条通道并用，职责不同 —— 不要以为是二选一**

| 通道 | 接口 | 决定什么 | 对应产物 |
|------|------|---------|---------|
| 页面装修 | `a/liteapp/api/lapp/gethomepage`（平台 `getData.js` 自动调用） | 组件**是否出现、顺序如何** | `templateMapping_c.js` + `extra/template/*CCode.wxml` |
| 组件配置 | `api/customv3/pageRender/get`（本项目 `homeConfig.js` 主动调用） | 组件**渲染什么内容** | `configItemValues` |

`getData.js` 用 `templateMaping[i].key === json[i].Name` 匹配定制组件，命中后拼 `value + 'CCode'` 作为模板名塞进 `pageJson`，首页 `index.wxml` 再循环渲染。**配置值不走这条通道**，所以组件必须自己请求 `pageRender/get`。

> 这是颐堤港 `feature/yitiport-home-anim` 的既定做法：`index.wxml` import 了全部 CCode 模板，同时 `homeV2Config.js` 独立请求配置。两者缺一不可 —— 少了映射组件不显示，少了配置组件显示空白。

**并发控制**：模块级 `configPromise` 缓存，9 个组件 `attached` 时共享同一次请求；失败时置 `null` 允许下次重试。**不依赖 `isSavePromise`**（那是旧 `getConfig` 通道的机制）。

---

## 3. 组件清单与命名

| # | 组件 | 组件定义 `name` / templateMapping `key` | `value`（标签名） | configItems | 数据来源 |
|---|------|----------------------|------------------|-----------|---------|
| 1 | Banner | `香港置地-小程序-首页-Banner组件` | `wbcHomeBanner` | §4.1 | 配置中心 |
| 2 | 固底组件 | `香港置地-小程序-首页-固底组件` | `wbcHomeTabbar` | §4.2 | 配置中心 |
| 3 | 用户信息组件 | `香港置地-小程序-首页-用户信息组件` | `wbcHomeUserInfo` | 空 | 会员接口 |
| 4 | 快捷功能 | `香港置地-小程序-首页-快捷功能组件` | `wbcHomeQuickEntry` | 空 | 身份接口 |
| 5 | 近期热门 | `香港置地-小程序-首页-近期热门组件` | `wbcHomeHotContent` | 空 | 内容管理 |
| 6 | 新店推荐 | `香港置地-小程序-首页-新店推荐组件` | `wbcHomeNewStore` | §4.3 | 配置中心 + 商户 |
| 7 | 精彩西岸 | `香港置地-小程序-首页-精彩西岸组件` | `wbcHomeWestBund` | §4.4 | 配置中心 + 文章 |
| 8 | 探索更多 | `香港置地-小程序-首页-探索更多组件` | `wbcHomeExplore` | §4.5 | 配置中心 |
| 9 | 关注更多 | `香港置地-小程序-首页-关注更多组件` | `wbcHomeFollow` | §4.6 | 配置中心 |

**命名约定**
- 组件目录：`extra/components/homeV2/wbc-home-banner/`（kebab-case，统一收在 `homeV2/` 下）
- 模板文件：`extra/template/wbcHomeBannerCCode.wxml`，`<template name="wbcHomeBannerCCode">`
- `templateMapping_c.js` 的 `value` **不带 `CCode`**（`getData.js` 会自行拼接）
- **组件定义名（`name`）即 C 端取配置的键**，必须与 `templateMapping_c.js` 的 `key`、`HOME_V2_KEYS` 三处完全一致

> 组件 2「固底组件」与组件 1 共用同一份活动模式配置。componentsconfig 下各组件的 `configItemValues` 相互独立，**无法跨组件共享配置块**，因此活动模式的开关与时间配置项在两个组件定义中各配一份，由运营分别填写；C 端判定逻辑抽到 `extraUtils/activityMode.js` 共享，保证算法一致。
>
> 备选方案：固底组件不配活动项，改由 Banner 组件通过页面级事件广播活动态。但组件间通信会引入时序耦合，**不采用**。

---

## 4. 组件定义与配置项 Schema

> **原则**：B 端不做任何定制开发，只用现有后台的 22 种既有控件。PRD 的双栏布局、状态标记、置灰只读、`已失效` 红标等交互一律不实现，详见 requirements.md「核心约束」。

### 4.0 组件定义元信息（9 个组件共用模板）

```javascript
{
  name: '香港置地-小程序-首页-Banner组件',   // 与 templateMapping key 一致
  type: 2,                                  // 定制组件
  supportMallIds: [<香港置地V2 mallId>],     // 必填！留空则任何商场都取不到
  previewImg: 'sp_mall/80/e6/jb/a7-25d7-4900-9e7f-dba97e118d63.png',  // 短路径，不含域名，见 §4.9
  description: '首页 Banner，支持活动模式按时间自动切换',
  layout: {
    positionMode: 'flow',
    colSpan: 24,
    defaultPosition: { mode: 'flow', x: 0, y: 0, w: 12, h: 0 },
  },
  configItems: [ /* 见下 */ ],
}
```

**易错点**
- `type=2` 定制组件若 `supportMallIds` 留空，后台筛选条件 `type==1 OR supportMallIds含该商场` 两边都不满足 → 搭建页显示「定义缺失」
- 组件 `create` **创建即启用**，无 `status` 字段
- `update` **整体覆盖** configItems，漏传的配置项会被删除 → **一个组件一个脚本**
- `configItems` 嵌套深度实践 **≤3**（上限 10，超深后台表单难用）
- `key` 上线后不可改，改了页面实例旧值变成 schema 外冗余值，C 端静默读空
- `previewImg` **9 个组件全部必填**（含无配置项的三个），运营在搭建页靠它辨认组件

### 4.1 Banner 组件 — `configItems`

深度 3（`normalBanner` → `bannerList` → 子项）。

```javascript
[
  { id: 1, key: 'activityEnabled', name: '活动模式', type: 'switch',
    defaultValue: false,
    description: '开启后按「活动展示时间」自动生效；关闭或到期自动恢复非活动模式展示' },

  { id: 2, key: 'normalBanner', name: '非活动模式配置', type: 'group', children: [
    { id: 21, key: 'bannerList', name: 'Banner位图片', type: 'list', required: true,
      description: '1080×1920px，≤5MB，png/jpg/jpeg/gif；最多5张图片+1个视频，视频默认设为首页',
      children: [
        { id: 211, key: 'media', name: '图片/视频', type: 'media', required: true,
          imageCheck: { width: 1080, height: 1920 },
          ext: { defaultMediaType: 'image' } },
        { id: 212, key: 'isCover', name: '设为首页', type: 'switch', defaultValue: false },
        { id: 213, key: 'sort', name: '排序', type: 'number',
          description: '数字越小越靠前', ext: { min: 0, step: 1, precision: 0 } },
        { id: 214, key: 'link', name: '跳转链接', type: 'link',
          description: '留空则该张不可点击' },
      ] },
    { id: 22, key: 'interval', name: '轮播间隔(秒)', type: 'number',
      defaultValue: 5, description: '0 表示不自动轮播',
      ext: { min: 0, max: 60, step: 1, precision: 0 } },
    { id: 23, key: 'displayPosition', name: '展示位置', type: 'radio-group',
      defaultValue: 'top',
      options: [
        { value: 'top',  name: '首屏顶部' },
        { value: 'full', name: '首屏全屏' },
      ] },
  ] },

  { id: 3, key: 'activityBanner', name: '活动模式配置', type: 'group', children: [
    { id: 31, key: 'bannerList', name: '活动Banner', type: 'list',
      description: '规则同非活动模式Banner位图片',
      children: [ /* 同 normalBanner.bannerList.children，id 另编 */ ] },
    { id: 32, key: 'interval', name: '轮播间隔(秒)', type: 'number', defaultValue: 5 },
    { id: 33, key: 'startTime', name: '展示开始时间', type: 'datetime' },
    { id: 34, key: 'endTime',   name: '展示结束时间', type: 'datetime' },
  ] },
]
```

> `media` 返回 `{mediaType, url}`，`mediaType` 为 `"image"` / `"video"`。**必须按 `mediaType` 分支渲染，不要靠 url 后缀猜。**
>
> **待确认**：`displayPosition` 两种取值的实际高度设计稿未标注。当前实现按 `full = 100vh`、`top = 按 1080×1920 比例（padding-top 177.78%）` 处理。设计稿 Banner 自身是 393×852（≈ iPhone 14 Pro 全屏），更接近 `full`，但 schema 默认值是 `top` —— 需找设计确认默认值是否应改为 `full`。

### 4.2 固底组件 — `configItems`

```javascript
[
  /* ── Tab 项（固定 4 项：左2 + 中间凸起 + 右2）── */
  { id: 1, key: 'tabList', name: 'Tab 项', type: 'list', required: true,
    description: '固定 4 项，按排序对应「左1 / 左2 / 右1 / 右2」；数量不等于 4 时 C 端整体回退默认导航',
    children: [
      { id: 11, key: 'text', name: 'Tab 文案', type: 'input', required: true,
        description: '建议 2-4 个字，超过 4 字会挤压相邻 Tab' },
      { id: 12, key: 'icon', name: 'Tab 图标', type: 'image', required: true,
        description: '建议 56×56px，≤200KB，透明底 png；选中态不换图标，仅文案变色',
        imageCheck: { width: 56, height: 56 } },
      { id: 13, key: 'link', name: '跳转链接', type: 'link',
        description: '留空则该 Tab 展示但不可点击' },
      { id: 14, key: 'sort', name: '排序', type: 'number',
        description: '数字越小越靠左；1-2 排在中间按钮左侧，3-4 排在右侧' },
    ] },

  /* ── 中间凸起按钮 ── */
  { id: 2, key: 'centerIcon', name: '中间按钮图标（常态）', type: 'image',
    description: '建议200×200px，≤800KB，透明底圆形图标；未配置时用系统默认',
    imageCheck: { width: 200, height: 200 } },
  { id: 3, key: 'centerLink', name: '中间按钮跳转', type: 'link',
    description: '留空则中间按钮不可点击' },

  /* ── 活动模式（与 Banner 组件保持一致）── */
  { id: 4, key: 'activityEnabled', name: '活动模式', type: 'switch',
    defaultValue: false,
    description: '须与 Banner 组件的活动模式保持一致' },
  { id: 5, key: 'activityIcon', name: '中间按钮图标（活动态）', type: 'image',
    description: '建议200×200px，≤800KB，建议透明底圆形图标；活动期间替换常态图标',
    imageCheck: { width: 200, height: 200 } },
  { id: 6, key: 'startTime', name: '展示开始时间', type: 'datetime' },
  { id: 7, key: 'endTime',   name: '展示结束时间', type: 'datetime' },
]
```

**中间按钮图标三级回退**

```
活动模式生效 且 activityIcon 已配  →  activityIcon
否则 centerIcon 已配              →  centerIcon
否则                              →  TAB_BAR_DEFAULT.centerIcon（代码内置）
```

**Tab 数量校验：要么全量生效，要么整体回退**

```javascript
const raw = toArray(cfg.tabList)
const tabs = raw.length === 4
  ? raw.slice().sort((a, b) => (a.sort ?? 0) - (b.sort ?? 0))
  : TAB_BAR_DEFAULT.tabs      // 数量不对就整体回退，不做部分渲染
```

> 不做「补齐到 4 个」或「截断到 4 个」的容错 —— 固底是全局导航，**半套配置比没配置更危险**：运营填了 3 项时截断渲染会让用户永久丢失一个入口且无人察觉，而整体回退至少还是一套可用的导航。
>
> Tab 数量固定 4 是**布局约束**，不是业务约束：中间凸起按钮占据第 3 个槽位，两侧各 2 个。改数量要同时改 §4.9.1 的 x 槽位，不能只改配置。

> `link` 可能为 `null` —— 取 `.Url` 前必须判空，空链接的 Tab 照常渲染但 `catchtap` 不绑定跳转。

**风险：固底配置挂在首页页面下**

`pageRender/get` 按 `key` 取整页配置，固底组件的配置随**首页**页面返回。其他页面要复用这套固底时，需要单独请求首页的 `key`，或把固底提升为页面无关的全局配置 —— 当前方案只覆盖首页，跨页复用待 Requirement 补充。

### 4.3 新店推荐 — `configItems`

```javascript
[
  { id: 1, key: 'cardList', name: '商户卡片', type: 'list', required: true,
    description: '商户失效的卡片 C 端不展示',
    children: [
      { id: 11, key: 'image', name: '商户图片', type: 'image', required: true,
        description: '建议竖版 600×800px（3:4），≤4M，仅支持 png/jpg/jpeg',
        imageCheck: { width: 600, height: 800 } },
      { id: 12, key: 'shop', name: '商户', type: 'select-shop', required: true,
        multiple: false,
        description: '从商户列表中选择，配置后自动关联商户详情页' },
      { id: 13, key: 'title', name: '卡片主标题', type: 'input',
        description: '留空则 C 端自动取商户名称' },
      { id: 14, key: 'subTitle', name: '卡片副标题', type: 'richtext',
        description: '支持换行展示，建议每行不超过 20 个字符；留空则取商户简介' },
      { id: 15, key: 'sort', name: '排序', type: 'number',
        description: '数字越小越靠前' },
    ] },
]
```

> `select-shop` 缺省**多选**，返回 `number[]`；此处显式 `multiple: false` 存单个数字 ID。
> **只存 ID，不存商户名** → C 端需据 ID 调商户接口查详情，用于主/副标题兜底与失效过滤。
> 读取侧仍要兼容数组形态（旧值或后台改配）：`const shopId = Array.isArray(v) ? v[0] : v`。

### 4.4 精彩西岸 — `configItems`

深度 3（`cardList` → `cardConfig` → 子项）。

```javascript
[
  { id: 1, key: 'cardList', name: '内容卡片', type: 'list', required: true,
    children: [
      { id: 11, key: 'cardConfig', name: '卡片配置', type: 'group', children: [
        { id: 111, key: 'image', name: '卡片图片', type: 'image', required: true,
          description: '建议方形 400×400px（1:1），≤2M，仅支持 png/jpg/jpeg',
          imageCheck: { width: 400, height: 400 } },
        { id: 112, key: 'isExternal', name: '是否外部链接', type: 'switch',
          defaultValue: false },
        { id: 113, key: 'contentUrl', name: '内容链接', type: 'link', required: true,
          description: '开启「外部链接」后按外链处理；支持小程序跳转' },
        { id: 114, key: 'title', name: '卡片主标题', type: 'input',
          description: '为空则不显示' },
        { id: 115, key: 'subTitle', name: '卡片副标题', type: 'richtext',
          description: '支持换行，建议每行不超过 20 个字符；为空则不显示' },
      ] },
      { id: 12, key: 'listConfig', name: '列表配置', type: 'group', children: [
        { id: 121, key: 'image', name: '列表图', type: 'image', required: true,
          description: '建议竖版长图 600×800px（3:4），≤4M，仅支持 png/jpg/jpeg',
          imageCheck: { width: 600, height: 800 } },
        { id: 122, key: 'summary', name: '内容简介', type: 'richtext',
          description: '支持换行，建议每行不超过 20 个字符' },
      ] },
      { id: 13, key: 'sort', name: '排序', type: 'number',
        description: '数字越小越靠前' },
    ] },
]
```

> PRD 的「卡片配置 / 列表配置」分段标题用 `group` 嵌套实现层级，后台递归渲染即可，无需定制分栏 UI。

### 4.5 探索更多 — `configItems`

```javascript
[
  { id: 1, key: 'office', name: '办公商务合作', type: 'group', children: [
    { id: 11, key: 'image',    name: '图片',   type: 'image', required: true },
    { id: 12, key: 'title',    name: '标题',   type: 'input' },
    { id: 13, key: 'subTitle', name: '副标题', type: 'input' },
  ] },
  { id: 2, key: 'apartment', name: '服务公寓预约', type: 'group', children: [
    { id: 21, key: 'image',    name: '图片',   type: 'image', required: true },
    { id: 22, key: 'title',    name: '标题',   type: 'input' },
    { id: 23, key: 'subTitle', name: '副标题', type: 'input' },
  ] },
]
```

> 跳转链接为固定目标（办公楼简介页 / 公寓项目页），不开放配置项，统一写在 `homeConstants.js` 的 `EXPLORE_LINKS` 中（见 §5）。

### 4.6 关注更多 — `configItems`

```javascript
[
  { id: 1, key: 'qrcode', name: '公众号二维码', type: 'image',
    description: '弹框内展示的公众号二维码图片；留空则该入口不展示' },
]
```

> 跳转「西岸中环汇」小程序的 appId / path 统一写在 `homeConstants.js` 的 `FOLLOW_MINI_APP` 中（见 §5）。

### 4.7 纯接口驱动的三个组件

用户信息、快捷功能、近期热门**不配 configItems**（`configItems: []`），数据全部来自业务接口。

**这三个组件同样要走完整流程，不能跳过**：

| 步骤 | 说明 |
|------|------|
| 建组件定义 | `configItems: []`，但 `name` / `type: 2` / `supportMallIds` / `previewImg` / `description` 一个都不能少 |
| 挂到 `hklandhomeconfig` | 与另外 6 个一起按设计稿顺序 `add-component`，`values` 传 `{}` |
| `publish` | 一并发布 |

理由：
- `pageRender/get` 只返回**已挂载且已发布**的组件，漏挂则 C 端 `config[HOME_KEYS.userInfo]` 为 `undefined`，组件静默不渲染 → 首页缺块
- 页面编排是唯一的「首页模块顺序」事实来源，三个组件缺席会让运营在搭建页看到的顺序与真机不一致
- 运营需要能单独停用某个模块（如灰度期下掉近期热门），只有挂上去才有这个开关

后台表单对 `configItems: []` 的组件只渲染标题卡片，无输入项 —— 这正是预期效果：**可排序、可启停、不可填值**。

#### 4.7.1 快捷功能 — 设计稿入口清单（实测）

登录态 `22727:83729`（`快捷入口`，353×168）下挂 **13 个入口实例**，按 x 坐标分 8 个槽位，**同槽位多个实例是按身份切换的叠放图层**（不是同时展示）：

| 槽位 x | 入口 | 节点 |
|--------|------|------|
| 0 | 访客登记 | `22727:83731` |
| 110 | 自助积分 | `22727:83732` |
| 220 | 领券中心 / 停车缴费 | `22727:83733` / `22727:83734` |
| 332 | 清扫服务 / 班车服务 / 积分换礼 | `22727:83735` / `83736` / `83737` |
| 442 | 会员权益 | `22727:83738` |
| 552 | 商户列表 | `22727:83739` |
| 662 | 通行权限 / 在线管家 / 行程规划 | `22727:83740` / `83741` / `83743` |
| 882 | 设施预约 | `22727:83742` |

**布局实测**
- 外层容器 `22727:83730`，764×146；单元 102 宽（停车缴费 104）、高 146，间距 8
- 容器 764 > 可视宽 353 → **确认需要横向滑动**；x=882 的设施预约已超出 764，印证「不同身份入口总数不同」
- icon 区 44×44，文字区 80×46
- 分页指示器 `22727:83744`，353×2，贴底（y=166），滑块 `22727:83745` 46×2

> 13 项是**入口池**，不是单一身份的展示集。槽位叠放说明设计稿用图层切换表达身份差异，但**每种身份具体显示哪几项、顺序如何，稿中未单独出画板** —— 仍属 requirements 待确认 #6。
>
> 其中 `访客登记`/`清扫服务`/`班车服务`/`通行权限`/`设施预约`/`在线管家` 是办公/公寓身份专属，pre-signing 态只出现前述 7 项中的子集。实现时先按 `business` / `guest` 两态落地，办公/公寓态待设计补稿。

#### 4.7.2 近期热门 — 卡片规格与文案截断规则（实测）

**布局**（登录态节点 `2602:78106`，372×849；其中瀑布流 `2602:78107` 372×793、查看更多 `2602:78128` 353×48 @y=801）

| 元素 | 尺寸 | 说明 |
|------|------|------|
| 标题行 | 372×36 | 含分类 TAB |
| 瀑布流容器 | 353×677 | 双列 |
| 左列 / 右列 | 各 172 宽，列间距 9 | — |
| 活动卡片 | 172×248 | — |
| CTA 卡片 | 172×165 | 固定 2 张 |
| 卡片纵向间距 | 8 | — |
| 「查看更多」按钮 | 353×48，圆角 99 | `2602:78128` |

> 登录态 849 高比 pre-signing 态 789 高出 60px —— 多出的是**分类 TAB 行**（登录后按身份显示业态分类）。

**文案截断规则**（来自标注节点 `5297:95853`，**后端不截断，C 端自行处理**）

| 字段 | 字号 | 规则 |
|------|------|------|
| 标题 | 20px | 最多 2 排；每排最多 7 字；第 2 排超 7 字时**第 7 字替换为 `...`** |
| 内容概要 | 14px | 最多 2 排；第 1 排最多 10 字；第 2 排最多 7 字，超出时第 7 字替换为 `...` |

> 注意是「**第 7 个字变成 `...`**」，即截到 6 字后接省略号，不是在第 7 字后追加 —— 总长仍为 7 个字符位。

**活动标签**（节点 `5297:95855`，功能预留，当前不外显）

- 视觉：全圆角（cornerRadius 26），背景 `#000000` 40% 透明，文字 12px regular / 行高 18px，内边距 `3px 16px`
- 字数：最多 6 字
- 状态：系统底层保留二级标签（宠物/艺术/美食/运动）的分类与筛选能力，**冷启动期前台不展示**，避免空状态或单项孤立标签；后续活动量起来后由后台配置直接启用

**变体节点表**（联调自测对照用，不导出为 previewImg）

| 维度 | CASE | 节点 |
|------|------|------|
| 身份态 | 未登录 / 商业 | `3563:40534` |
| 身份态 | 商业 + 办公 | `3563:40600` |
| 身份态 | 商业 + 公寓 | `3563:40665` |
| 身份态 | 商业 + 办公 + 公寓 | `3563:40729` |
| 活动量 | 1 个活动 + 2 个 CTA | `3563:40795` |
| 活动量 | 2 个活动 + 2 个 CTA | `3012:152673` |
| 活动量 | 3 个活动 + 2 个 CTA | `3012:152759` |
| 活动量 | 4 个以上 + 2 个 CTA | `3012:158765` |
| 交互 | 「查看更多」展开态 | `15316:97574`（393×1145，含「收起」） |


### 4.8 配置项总览

| 组件 | configItems | 页面编排 | previewImg |
|------|------------|---------|-----------|
| Banner | §4.1 | 必挂 | 必填 |
| 固底组件 | §4.2 | 必挂 | 必填 |
| 用户信息 | `[]` | **必挂** | 必填 |
| 快捷功能 | `[]` | **必挂** | 必填 |
| 近期热门 | `[]` | **必挂** | 必填 |
| 新店推荐 | §4.3 | 必挂 | 必填 |
| 精彩西岸 | §4.4 | 必挂 | 必填 |
| 探索更多 | §4.5 | 必挂 | 必填 |
| 关注更多 | §4.6 | 必挂 | 必填 |

### 4.9 组件示例截图（`previewImg`）

**用途**：后台搭建页的组件选择列表按 `previewImg` 展示缩略图，运营靠它判断「这块是什么」。无配置项的三个组件没有表单可看，**截图是它们在后台的唯一辨识依据**，更不能省。

**来源**：Figma `[Tech Team] WBC Mini Programme IA & UXUI 20260513` → `IA and UI` 页面（页面节点 `2002:12373`）→ `首页` SECTION（`2596:73957`）。

**统一取登录态画板 `2602:78063`（`01 homepage login`，393×3585）**

> 同名画板在文件里有 6 份，多数是各 Flow SECTION 里的流程副本。认准 `2602:78063` —— 它与 pre-signing 态 `2602:78712` 并排直挂在 `首页` SECTION 下（两者 y 均为 858），是首页主稿。
>
> **不要用 `20908:49582`**：那份在「加载动画 / 图片加载失败」演示区，是 pre-signing 的副本，用户信息与快捷功能未分离、且不含固底。

**节点与裁剪区间**（Y 为画板内坐标，393 基准）

| 组件 | 节点 ID | 自身尺寸 | 裁剪区间（393 稿） | **裁剪区间（750 宽图，直接用）** |
|------|---------|---------|-----------------|------------------------------|
| Banner | `2602:78074` | 393×852 | 0 → 876 | **0 → 1672** |
| 用户信息 | `22727:83479` | 353×124 | 876 → 1048 | **1672 → 2000** |
| 快捷功能 | `2602:78096` | 354×228 | 1048 → 1324 | **2000 → 2527** |
| 近期热门 | `2602:78106` | 372×849 | 1324 → 2221 | **2527 → 4239** |
| 新店推荐 | `2602:78129` | 532×258 | 2221 → 2527 | **4239 → 4823** |
| 精彩西岸 | `2602:78140` | 532×258 | 2527 → 2833 | **4823 → 5406** |
| 探索更多 | `2602:78151` | 353×258 | 2833 → 3139 | **5406 → 5990** |
| 关注更多 | `2602:78156` | 353×257 | 3139 → 3449 | **5990 → 6582** |
| 固底组件 | `2602:78073` | 353×90 | 3476 → 3585 | **6634 → 6842** |

缩放后整图为 **750×6842**，右侧列可直接作为 PIL `crop` 的上下边界。

**裁剪区间按「到下一模块起始 Y」取**，预览图自带真实模块间距，后台排列时不重复叠加 —— 详见 `.joycode/memory/预览图裁剪方案.md`。

> 实测**模块间距统一 48px**，仅 Banner 下方为 24px。
> 关注更多裁到 3449（ICP 备案行起始）而非 3476，避免把页脚文字框进去。
> 固底无「下一模块」，裁到画板底 3585（下留 19px）。

**操作方式**

```python
# 1. Figma 导出整张画板（不要逐节点导出，否则拿不到模块间距）
#    figma_mcp_go__save_screenshots(items=[{nodeId: "2602:78063", ...}], scale=2)
#    → 786×7170

# 2. 缩放到 750 宽 + 按上表右列裁剪
from PIL import Image
img = Image.open("home-login.png").resize((750, 6842), Image.LANCZOS)

CROPS = {
    "home-banner":      (0,    1672),
    "home-userinfo":    (1672, 2000),
    "home-quick-entry": (2000, 2527),
    "home-hot-content": (2527, 4239),
    "home-new-store":   (4239, 4823),
    "home-west-bund":   (4823, 5406),
    "home-explore":     (5406, 5990),
    "home-follow":      (5990, 6582),
    "home-tabbar":      (6634, 6842),
}
for name, (top, bottom) in CROPS.items():
    img.crop((0, top, 750, bottom)).save(f"temp/preview/{name}.png")
```

> 快捷功能取外层 `2602:78096`（含标题行）而非 `22727:83729`（仅入口条 353×168），保证预览图里有「快捷功能」标题，运营才认得出。
>
> 固底区间从 6634 起（跳过 ICP 备案行 6582–6634），避免页脚文字混进组件预览。

**规格**

| 项 | 要求 |
|----|------|
| 格式 | PNG |
| 宽度 | 750px（1px = 1rpx），高度 = 上表裁剪区间 × 1.9084 |
| 体积 | ≤ 300KB，超了先压缩 |
| 内容 | 该组件自身区域 + 到下一模块的间距，不带手机壳状态栏 |
| 状态 | **统一取登录态**（画板 `2602:78063`），不要混用 pre-signing |
| 活动模式组件 | 截**非活动模式**的常态效果（Banner、固底） |
| 背景 | 沿用设计稿页面底色 `#fbf5ee`，不要透明底 |

**上传**：用 **mp-mcp 上传接口**，不要手动传 CDN、不要自己拼域名。

**URL 格式**：`previewImg` 存**短路径**，保留 `sp_mall/` 前缀，**不含域名**：

```
✅ sp_mall/80/e6/jb/a7-25d7-4900-9e7f-dba97e118d63.png
❌ https://i1.mallcoo.cn/sp_mall/80e6jba7-25d7-....png
❌ 80/e6/jb/a7-25d7-....png          （漏了 sp_mall/ 前缀）
```

转换规则与 Python 函数见 `.joycode/memory/图片短路径格式.md`。C 端 `mc-image` → `formatImgUrl()` 原生解析短路径，按环境自动拼 `i1-t`（test）/ `i1`（prod），**C 端无需额外处理**。

本地副本放 `custom/香港置地V2/temp/preview/`，便于脚本重跑时核对，**不进构建产物**。

> 域名写死进配置会导致测试环境图片指向生产 CDN，**换环境必翻车** —— 这是短路径格式的主要动机，不是风格偏好。
>
> `component_update` 传 `previewImg` 时**必须同时传完整 configItems**，否则配置项会被清空。
>
> 后台不做 URL 校验 —— 填错时搭建页显示裂图但不报错。建完组件用 `component.py detail` 把 9 条 `previewImg` 逐个核对。

#### 4.9.1 固底导航 — 结构实测

> 之前判定「pre-signing 主稿未画固底」是**错的** —— 那是演示区副本的情况。登录态主稿 `2602:78063` 含完整固底。

**节点** `2602:78073`（`Component 86`，353×90 @20,3476）

| 元素 | 尺寸 / 位置 | 说明 |
|------|------------|------|
| 导航条 `I2602:78073;3:12141` | 353×68，圆角 999，左右 padding 12，白底 | 胶囊形，不是通栏 |
| 背板 `I2602:78073;3:12140` | 353×90 | 白色 Union，为凸起按钮留出上方空间 |
| Tab 单元 | 67.25×68，icon 28×28，文字 12px Noto Serif SC | 共 4 个 |
| 中间凸起 `I2602:78073;3:12149` | 60×106 @146,**-19** | **上凸 19px 溢出导航条**；内含 53×53 圆形 + 白色 logo |

**Tab 排布**（x 为导航条内坐标）

| x | Tab | 态 |
|---|-----|---|
| 12 | 西岸此刻 | **激活**（文字 `#000` 实色） |
| 80 | 地图 | 未激活（`#000` 50%） |
| 146 | *（中间凸起圆按钮）* | 无文字标签，Text 为空格占位 |
| 208 | 活动 | 未激活 |
| 274 | 服务 | 未激活 |

实现要点：
- 中间按钮 `y=-19` 的上凸是**绝对定位溢出**，父容器不能 `overflow: hidden`
- 中间按钮内的 logo 是 `BOOLEAN_OPERATION`（布尔运算图形），导出时需转 SVG 或 PNG，不能当字体图标处理
- 激活态仅靠文字颜色区分（实色 vs 50% 透明），**icon 本身不换图**

### 4.8 排序字段说明

每个 `list` 项统一追加 `sort`（`number`），C 端按升序排列。

> `number` 类型 **0 是有效值**，归一时用 `Number(x) || 0` 会把 `0` 和空值都变成 0（此处语义恰好一致，可接受）；但对 `interval` 这类「0 = 不自动轮播」的字段，**必须用 `x == null ? 默认值 : Number(x)`**，不能用 `||`。

WHEN 确认后台 `list` 控件原生支持拖拽排序（requirements 待确认 #8）THEN 可移除 `sort` 字段，直接使用数组顺序。

---

## 5. 写死信息统一收口（`homeConstants.js`）

**原则**：凡是「不开放给运营配置、但 C 端要用」的信息，一律集中在 `custom/香港置地V2/extra/config/homeConstants.js`，**组件内禁止出现任何字面量**（URL、appId、路径、等级文案、分类 ID、默认值）。

理由：这批信息分散在 9 个组件里时，改一个跳转目标要翻遍组件目录；收口后改配置只动一个文件，且能被脚本/审查统一扫描。

### 5.1 收口清单

| 常量 | 内容 | 消费方 |
|------|------|--------|
| `PAGE_KEY` | `hklandhomeconfig` | `homeConfig.js` |
| `HOME_KEYS` | 9 个组件定义名 | 全部组件 |
| `TAB_BAR_DEFAULT` | 固底默认导航（配置缺失/数量≠4 时的兜底） | 固底组件 |
| `EXPLORE_LINKS` | 办公商务、服务公寓固定跳转目标 | 探索更多 |
| `FOLLOW_MINI_APP` | 西岸中环汇小程序 appId / path | 关注更多 |
| `QUICK_ENTRY` | 身份键 → 快捷功能入口清单（含顺序） | 快捷功能 |
| `MEMBER_LEVELS` | 等级码 → 尚/臻/誉/瑞/缙/隽 | 用户信息 |
| `HOT_TABS` | 身份键 → 近期热门 TAB 与业态分类 ID | 近期热门 |
| `ROUTES` | 内部页面路径（积分明细、认证页、商户列表、精彩西岸列表） | 多个组件 |
| `DEFAULTS` | 轮播间隔等读取侧默认值 | 多个组件 |

### 5.2 文件骨架

```javascript
/* 首页写死信息统一出口。
 * 规则：组件内禁止内联 URL / appId / 路径 / 文案常量，一律从这里 import。 */

/* ───── 配置中心 ───── */
export const PAGE_KEY = 'hklandhomeconfig'

export const HOME_KEYS = {
  banner:     '香港置地-小程序-首页-Banner组件',
  tabBar:     '香港置地-小程序-首页-固底组件',
  userInfo:   '香港置地-小程序-首页-用户信息组件',
  quickEntry: '香港置地-小程序-首页-快捷功能组件',
  hotContent: '香港置地-小程序-首页-近期热门组件',
  newStore:   '香港置地-小程序-首页-新店推荐组件',
  westBund:   '香港置地-小程序-首页-精彩西岸组件',
  explore:    '香港置地-小程序-首页-探索更多组件',
  follow:     '香港置地-小程序-首页-关注更多组件',
}

/* ───── 内部路由（统一走这里，禁止组件内写路径字面量）───── */
export const ROUTES = {
  home:          '/views/home/index_c/index',
  pointDetail:   '',   // TODO 积分明细页
  certification: '',   // TODO 身份认证页
  shopList:      '',   // TODO 商户列表页
  westBundList:  '/views/westBund/list/index',
  officeIntro:   '',   // TODO 办公楼简介页
  apartment:     '',   // TODO 服务公寓项目页
}

/* ───── 固底默认导航（§4.2 的兜底，仅在配置缺失或数量≠4 时生效）───── */
export const TAB_BAR_DEFAULT = {
  // 按设计稿 2602:78073 实测：左2 + 中间凸起 + 右2
  tabs: [
    { sort: 1, text: '西岸此刻', icon: '', link: ROUTES.home },
    { sort: 2, text: '地图',     icon: '', link: '' },   // TODO 地图页路径
    { sort: 3, text: '活动',     icon: '', link: '' },   // TODO 活动列表页路径
    { sort: 4, text: '服务',     icon: '', link: '' },   // TODO 服务页路径
  ],
  centerIcon: '',   // TODO 默认圆形 logo（设计稿为 53×53 白色 BOOLEAN_OPERATION，需导出 PNG/SVG）
  centerLink: '',
}

/* ───── 探索更多固定跳转（§4.5）───── */
export const EXPLORE_LINKS = {
  office:    ROUTES.officeIntro,
  apartment: ROUTES.apartment,
}

/* ───── 关注更多：西岸中环汇小程序（§4.6）───── */
export const FOLLOW_MINI_APP = {
  appId: '',   // TODO 待提供
  path:  '',
}

/* ───── 会员等级映射（§12）───── */
export const MEMBER_LEVELS = {
  // TODO 待确认接口等级字段取值
  // 1: { name: '尚', color: '#d9bc89' },
}

/* ───── 快捷功能入口表：身份键 → 入口清单（顺序即展示顺序）───── */
export const QUICK_ENTRY = {
  guest:            [],   // TODO 商业入口集
  business:         [],
  office:           [],
  apartment:        [],
  office_apartment: [],
}

/* ───── 近期热门 TAB：身份键 → TAB 列表 ───── */
export const HOT_TABS = {
  guest:            [],
  business:         [],
  office:           [{ key: 'all', name: '所有' }, { key: 'office', name: '办公' }],
  apartment:        [{ key: 'all', name: '所有' }, { key: 'apartment', name: '公寓' }],
  office_apartment: [
    { key: 'all', name: '所有' },
    { key: 'apartment', name: '公寓' },
    { key: 'office', name: '办公' },
  ],
}

/* ───── 读取侧默认值（B 端 defaultValue 对 C 端无效，默认值一律在此）───── */
export const DEFAULTS = {
  bannerInterval: 5,       // 秒，0 表示不自动轮播
  displayPosition: 'top',
}
```

### 5.3 约定

- `homeConfig.js` 不再自建 `HOME_KEYS`，改为 `import { PAGE_KEY, HOME_KEYS } from '../config/homeConstants'` 并 re-export，保持调用方写法不变
- 待确认项先写空值 + `TODO` 注释，**不要用假数据占位**，避免误当成已确认内容带上线
- 文件超过 300 行后按组件拆到 `extra/config/home/` 目录，但**对外出口仍只有 `homeConstants.js`**（内部 re-export），调用方 import 路径不变
- 审查手段：`grep -rn "https\?://\|wx[0-9a-f]\{16\}\|/views/" extra/components/homeV2/` 应无命中（图片 URL 来自配置除外）

---

## 6. 活动模式判定（共享逻辑）

新增 `custom/香港置地V2/extra/extraUtils/activityMode.js`：

```javascript
/* 时间字符串 → 时间戳。datetime 类型返回 "2024-06-01 10:00:00"，
 * iOS 不认 "-" 分隔，必须替换为 "/" */
export function toTimestamp (str) {
  if (!str) return 0
  const t = new Date(String(str).replace(/-/g, '/')).getTime()
  return isNaN(t) ? 0 : t
}

/* 判定活动模式是否生效：开关开启 且 当前时间落在展示时间区间内
 * 入参为组件自己的 configItemValues 中活动相关字段所在对象
 */
export function isActivityActive (act) {
  if (!act || !act.activityEnabled) return false
  const now = Date.now()
  const start = toTimestamp(act.startTime)
  const end = toTimestamp(act.endTime)
  if (start && now < start) return false
  if (end && now > end) return false
  return true
}
```

**两个组件的调用差异**（configItemValues 结构不同）

```javascript
// Banner 组件：开关在顶层，时间在 activityBanner 组内
const c = config[HOME_KEYS.banner] || {}
const active = isActivityActive({
  activityEnabled: c.activityEnabled,
  startTime: (c.activityBanner || {}).startTime,
  endTime: (c.activityBanner || {}).endTime,
})
const group = active ? (c.activityBanner || {}) : (c.normalBanner || {})

// 固底组件：开关与时间都在顶层
const c = config[HOME_KEYS.tabBar] || {}
const active = isActivityActive(c)
```

- 未填开始/结束时间视为不限制
- 两个组件的活动配置**各自独立填写**（componentsconfig 下配置块不跨组件共享），运营须保证两处一致；C 端判定算法统一走 `isActivityActive`

**判定结果对照**

| `activityEnabled` | 当前时间 | Banner 取值 | 固底图标 |
|-------------------|---------|------------|---------|
| `false` | — | `normalBanner.bannerList` | 系统默认 |
| `true` | 未到 `startTime` | `normalBanner.bannerList` | 系统默认 |
| `true` | 区间内 | `activityBanner.bannerList` | `activityIcon`（未配置则默认） |
| `true` | 已过 `endTime` | `normalBanner.bannerList` | 系统默认 |

---

## 6. 配置读取通道

新增 `custom/香港置地V2/extra/apis/homeConfig.js`，对齐颐堤港 `homeV2Config.js`：

```javascript
import instance from './instance'

const PAGE_KEY = 'hklandhomeconfig'

/* 后端组件定义名 — 与 templateMapping_c.js 的 key 一致 */
export const HOME_KEYS = {
  banner:     '香港置地-小程序-首页-Banner组件',
  tabBar:     '香港置地-小程序-首页-固底组件',
  userInfo:   '香港置地-小程序-首页-用户信息组件',
  quickEntry: '香港置地-小程序-首页-快捷功能组件',
  hotContent: '香港置地-小程序-首页-近期热门组件',
  newStore:   '香港置地-小程序-首页-新店推荐组件',
  westBund:   '香港置地-小程序-首页-精彩西岸组件',
  explore:    '香港置地-小程序-首页-探索更多组件',
  follow:     '香港置地-小程序-首页-关注更多组件',
}

let configPromise = null

/* 一次请求拿整页，9 个组件共享 */
export function getHomeConfig () {
  if (configPromise) return configPromise
  configPromise = instance('api/customv3/pageRender/get', { key: PAGE_KEY }, true, {
    method: 'POST',
    noShowLoading: true,
  })
    .then(res => {
      const data = (res && res.d && res.d.data) || res || {}
      const map = {}
      ;(data.components || []).forEach(c => {
        if (c.componentName) map[c.componentName] = c.configItemValues || {}
      })
      return map
    })
    .catch(err => {
      console.warn('[homeConfig] 配置读取失败', err)
      configPromise = null      // 允许下次重试
      return {}
    })
  return configPromise
}

/* 页面卸载后重新进入时清缓存 */
export function clearHomeConfig () { configPromise = null }
```

**要点**
- `pageRender/get` **免登录**，走 POST
- 响应双层：`res.d.data.components[]`，每项含 `componentName` / `componentNo` / `configItemValues` / `sort`
- 失败时 `configPromise = null` 并返回 `{}`，各组件读到空配置后静默不渲染
- **不要**用 `isSavePromise`（那是旧 `getConfig` 通道的机制），模块级 Promise 缓存已足够

---

## 7. 用户身份服务（统一 Promise）

本节定义一个统一出口 `getUserIdentity()`，所有需要身份的组件（快捷功能、近期热门、用户信息）**只认这一个方法**，禁止各自去调身份接口。

### 7.1 三个身份维度的数据来源

| 维度 | 来源 | 说明 |
|------|------|------|
| `isLogin`（商业身份） | `common.isLogin()` — 定义在 `Mall/utils/common.js:105`（转发 `netUtil.isLogin`），定制代码里按 `require('../../utils/common.js')` 引用 | **同步**方法，内部为 `!!getCookie('_token')`，不发请求。**已登录即商业身份成立** |
| `hasOffice`（办公身份） | **C-16** 本人当前办公身份<br>`POST {customV3BaseUrl}/zhongHuan/officeIdentity/getCurrent` | 取 `d.data.authenticated` |
| `hasApartment`（公寓身份） | **C-21** 本人当前公寓身份<br>`POST {customV3BaseUrl}/zhongHuan/apartmentResident/getIdentity` | 取 `d.data.verified` |

> 接口编号与字段定义以《西岸中环前后端联调接口总文档.md》C-16 / C-21 两节为准。
> `customV3BaseUrl` 取自 `extra/apis/apiConfig.js`，当前为 `api/customv3`，对应文档中的 `{{C_BASE}}`。

**调用约束（来自文档 3.1 / 3.4）**
- C-15 至 C-22 **强制会员登录态**。因此 `common.isLogin()` 为 false 时**直接短路返回 `guest`，不发这两个请求**。
- 入参只有 `mallId`（JSON **整数**，小驼峰）。`instance` 会自动注入，但必须显式传 `mallIdKey: 'mallId'` —— 公共的 `customV3Options` 用的是 `MallID`（大驼峰），**套用会导致后端收不到 mallId**。
- 成功判定必须三者同时满足：`m === 1 && d && d.bizCode === 1`。不能只看 HTTP 200 或 `m === 1`。
- 两个接口都是**只读**：不会触发认证、不打标签、不改绑定；可安全重复调用。
- 两个身份互相独立，并行请求，**单个失败只降级它自己那一个维度**，不影响另一维度与 `isLogin`。

**C-16 返回形态**

```json
{ "m":1, "e":"", "d": { "bizCode":1, "msg":"",
  "data": { "authenticated": true, "employeeId": "YD10001", "name": "员工甲" } } }
```
未认证时 `{"authenticated":false,"employeeId":null,"name":null}`。员工被删除/禁用、或当前手机号不再对应原认证关系，都会返回未认证。

**C-21 返回形态**

```json
{ "m":1, "e":"", "d": { "bizCode":1, "msg":"",
  "data": { "verified": true, "relations": [
    { "residentId":"123456789012345678", "apartmentId":"987654321012345678",
      "apartmentName":"西岸中环服务公寓", "roomNumber":"1201",
      "residentType":"owner", "arrivalDate":"2026-10-01", "departureDate":"2026-12-31" } ] } } }
```
未认证或已失效时 `{"verified":false,"relations":[]}`。`relations` 可能**多条**，需要展示时全部展示，不能只取第一条；`residentId` / `apartmentId` 是 18 位字符串，**禁止转成 Number**。首页组件只用到 `verified`，`relations` 原样透传备用。

### 7.2 实现

新增 `custom/香港置地V2/extra/apis/userIdentity.js`：

```javascript
const common = require('../../utils/common.js')
const instance = require('./instance')
const { customV3BaseUrl } = require('./apiConfig')

const URI_OFFICE_IDENTITY = `${customV3BaseUrl}/zhongHuan/officeIdentity/getCurrent`
const URI_APARTMENT_IDENTITY = `${customV3BaseUrl}/zhongHuan/apartmentResident/getIdentity`

/* 身份接口统一请求配置：
 * mallIdKey 必须是小驼峰 mallId（勿用 customV3Options 的 MallID）
 * 静默请求，失败不弹 Toast、不转圈 */
const IDENTITY_OPTIONS = {
  mallIdKey: 'mallId',
  noShowLoading: true,
  noShowError: true,
}

/* 统一取 d.data，不满足 m===1 && d.bizCode===1 时返回 null */
function pickData (res) {
  const d = res && res.d
  if (!res || res.m !== 1 || !d || d.bizCode !== 1) return null
  return d.data || null
}

/* C-16 办公身份；失败 / 未认证一律按无办公身份 */
function fetchOffice () {
  return instance(URI_OFFICE_IDENTITY, {}, true, IDENTITY_OPTIONS)
    .then(function (res) {
      const data = pickData(res)
      if (!data) {
        console.warn('[userIdentity] C-16 办公身份返回异常', res)
        return { hasOffice: false }
      }
      return { hasOffice: !!data.authenticated }
    })
    .catch(function (err) {
      console.warn('[userIdentity] C-16 办公身份读取失败', err)
      return { hasOffice: false }
    })
}

/* C-21 公寓身份；失败 / 未认证一律按无公寓身份 */
function fetchApartment () {
  return instance(URI_APARTMENT_IDENTITY, {}, true, IDENTITY_OPTIONS)
    .then(function (res) {
      const data = pickData(res)
      if (!data) {
        console.warn('[userIdentity] C-21 公寓身份返回异常', res)
        return { hasApartment: false, relations: [] }
      }
      return {
        hasApartment: !!data.verified,
        // 多条入住关系全部保留；ID 为字符串，不做数值转换
        relations: data.relations || [],
      }
    })
    .catch(function (err) {
      console.warn('[userIdentity] C-21 公寓身份读取失败', err)
      return { hasApartment: false, relations: [] }
    })
}

/* 聚合三个维度：未登录直接短路，已登录并行拉办公 + 公寓 */
function fetchIdentity () {
  // common.isLogin() 同步读 _token cookie，已登录即商业身份成立
  if (!common.isLogin()) {
    return Promise.resolve({ isLogin: false, hasOffice: false, hasApartment: false, relations: [] })
  }
  return Promise.all([fetchOffice(), fetchApartment()]).then(function (arr) {
    return {
      isLogin: true,
      hasOffice: arr[0].hasOffice,
      hasApartment: arr[1].hasApartment,
      relations: arr[1].relations,
    }
  })
}

/* ───────────────── 以下为稳定层，接口变动时无需改动 ───────────────── */

let identityPromise = null

/* 统一出口：多个组件 attached 时共享同一次请求 */
function getUserIdentity () {
  if (identityPromise) return identityPromise
  identityPromise = fetchIdentity()
    .then(normalize)
    .catch(function (err) {
      // fetchOffice / fetchApartment 已各自兜底，走到这里属于兜底的兜底
      console.warn('[userIdentity] 身份读取失败，降级为仅商业身份', err)
      identityPromise = null        // 允许下次重试
      // 注意：登录态是同步可得的，不能因为接口挂了就把已登录用户降成游客
      return normalize({ isLogin: common.isLogin() })
    })
  return identityPromise
}

/* 登录态变化（登录 / 退出 / 刚完成办公或公寓认证）后必须调用，否则拿到的是旧身份 */
function clearUserIdentity () { identityPromise = null }

/* 归一 + 派生，保证调用方拿到的结构恒定 */
function normalize (raw) {
  const r = raw || {}
  const isLogin = !!r.isLogin
  // 未登录一律视为无办公/公寓身份，避免脏数据漏出办公专属入口
  const hasOffice = isLogin && !!r.hasOffice
  const hasApartment = isLogin && !!r.hasApartment
  return {
    isLogin,
    hasOffice,
    hasApartment,
    // C-21 的入住关系原样透传，首页组件用不到，详情页可直接取用
    relations: hasApartment ? (r.relations || []) : [],
    key: identityKey(isLogin, hasOffice, hasApartment),
  }
}

/* 身份组合键 —— 快捷功能入口表与近期热门 TAB 都按它取值 */
function identityKey (isLogin, hasOffice, hasApartment) {
  if (!isLogin) return 'guest'
  if (hasOffice && hasApartment) return 'office_apartment'
  if (hasOffice) return 'office'
  if (hasApartment) return 'apartment'
  return 'business'
}

module.exports = { getUserIdentity, clearUserIdentity }
```

### 7.3 身份键与消费规则

**五种身份键**（`guest` 与 `business` 在所有规则下表现一致，但保留区分，便于后续差异化）

| `key` | 含义 | 快捷功能 | 近期热门 TAB |
|-------|------|---------|-------------|
| `guest` | 未登录 | 商业入口集 | 不展示 TAB，只取商业数据 |
| `business` | 已登录，仅商业 | 商业入口集 | 不展示 TAB |
| `office` | 商业 + 办公 | 办公入口集 | 所有 / 办公 |
| `apartment` | 商业 + 公寓 | 公寓入口集 | 所有 / 公寓 |
| `office_apartment` | 商业 + 办公 + 公寓 | 全量入口集 | 所有 / 公寓 / 办公 |

**约定**
- 身份只在 `getUserIdentity()` 一处获取，**禁止组件自行调用 C-16 / C-21 或自己读 cookie**
- 未登录时**不发身份请求**，直接 `guest`；C-16 / C-21 没有登录态会失败，发了也是白发
- 两个接口失败均**静默降级**为「无该身份」，**不弹 Toast、不转圈**（`noShowError` + `noShowLoading`）
- 业务判断一律用 `hasOffice` / `hasApartment` / `key`，**不要在组件里重新拼身份组合**
- 用户登录、退出、或刚完成办公/公寓认证后，必须调 `clearUserIdentity()` 再重新获取
- **不要用 S-03 `/zhongHuan/identity/getStatus`**：那是 service 内部服务入口（按会员查两种认证状态），不对小程序开放；C 端只能用 C-16 + C-21

**本地联调切身份**：直接在 `fetchIdentity()` 开头 `return Promise.resolve({ isLogin:true, hasOffice:true, hasApartment:false })` 临时短路即可，提测前删掉。

---

## 8. 组件实现骨架

以 Banner 为例，`extra/components/homeV2/wbc-home-banner/index.js`：

```javascript
import commonBehavior from '../../commonBehavior'
import { getHomeConfig, HOME_KEYS } from '../../../apis/homeConfig'
import { extractLinkUrl } from '../../../extraUtils/customComponentConfig'
import { isActivityActive } from '../../../extraUtils/activityMode'

Component({
  behaviors: [commonBehavior],
  data: {
    show: false,
    list: [],
    current: 0,
    interval: 5000,
    displayPosition: 'top',
  },
  lifetimes: {
    attached () {
      getHomeConfig()
        .then(config => {
          const c = config[HOME_KEYS.banner] || {}
          const active = isActivityActive({
            activityEnabled: c.activityEnabled,
            startTime: (c.activityBanner || {}).startTime,
            endTime: (c.activityBanner || {}).endTime,
          })
          const group = active ? (c.activityBanner || {}) : (c.normalBanner || {})
          const list = this.normalizeList(group.bannerList)
          if (!list.length) return        // 空配置：不渲染、不占位

          // interval 为 0 表示不自动轮播，不能用 || 兜底
          const sec = group.interval == null ? 5 : Number(group.interval)
          this.setData({
            show: true,
            list,
            interval: sec * 1000,
            displayPosition: group.displayPosition || 'top',
          })
        })
        .catch(err => console.warn('[wbc-home-banner] 渲染失败', err))
    },
  },
  methods: {
    /* 过滤无素材项 → 按 sort 升序 → 「设为首页」项置顶 */
    normalizeList (list) {
      return (Array.isArray(list) ? list : [])
        .map((item, idx) => ({
          src: (item.media && item.media.url) || '',
          isVideo: !!(item.media && item.media.mediaType === 'video'),
          url: extractLinkUrl(item.link),
          isCover: !!item.isCover,
          sort: Number(item.sort) || 0,
          idx,
        }))
        .filter(item => item.src)
        .sort((a, b) =>
          (b.isCover - a.isCover) || (a.sort - b.sort) || (a.idx - b.idx))
    },
    onSwiperChange (e) { this.setData({ current: e.detail.current }) },
    onBannerTap (e) { /* 有 url 才跳转 */ },
  },
})
```

**要点**
- 读取配置必须在 `lifetimes.attached()`，**不要**用 `ready()` / `onLoad()`
- 失败一律 `console.warn` 静默降级，禁止 Toast
- `media` 按 `mediaType` 分支渲染 `mc-image` / `<video>`，**不要靠 url 后缀猜**
- `link` 可能为 `null`，统一走 `extractLinkUrl` 判空
- `required` / `defaultValue` 对 C 端无效，**所有默认值写在读取侧**
- 不再需要 `position` 属性 —— componentsconfig 下每个组件实例的配置由 `componentName` 直接定位

### 8.1 `POSITION_MAP` 补充

需新建 `custom/香港置地V2/extra/extraUtils/customComponentConfig.js`（可直接复制颐堤港版本），`POSITION_MAP` 至少包含：

```javascript
const POSITION_MAP = {
  'views/home/index_c/index': 'home',
}
```

---

## 8. 目录结构（新增文件）

```
custom/香港置地V2/
├── config/
│   ├── route.js                      # 新增精彩西岸列表页路由
│   └── bin.js                        # 需 copy('views/home')
├── extra/
│   ├── _variables.scss               # $theme-color: #d9bc89
│   ├── apis/
│   │   ├── instance.js
│   │   └── homeConfig.js             # pageRender/get + HOME_KEYS + Promise缓存
│   ├── extraUtils/
│   │   ├── customComponentConfig.js  # extractLinkUrl / 图片归一
│   │   └── activityMode.js           # toTimestamp / isActivityActive
│   ├── page/
│   │   └── templateMapping_c.js      # 9 条映射
│   ├── template/
│   │   ├── wbcHomeBannerCCode.wxml
│   │   ├── wbcHomeTabbarCCode.wxml
│   │   ├── wbcHomeUserInfoCCode.wxml
│   │   ├── wbcHomeQuickEntryCCode.wxml
│   │   ├── wbcHomeHotContentCCode.wxml
│   │   ├── wbcHomeNewStoreCCode.wxml
│   │   ├── wbcHomeWestBundCCode.wxml
│   │   ├── wbcHomeExploreCCode.wxml
│   │   └── wbcHomeFollowCCode.wxml
│   └── components/
│       ├── mc-image/                 # 复用
│       ├── commonBehavior.js
│       └── homeV2/                   # 首页组件统一收在此目录
│           ├── wbc-home-banner/      # 四件套 × 9
│           ├── wbc-home-tabbar/
│           ├── wbc-home-userinfo/
│           ├── wbc-home-quick-entry/
│           ├── wbc-home-hot-content/
│           ├── wbc-home-new-store/
│           ├── wbc-home-west-bund/
│           ├── wbc-home-explore/
│           └── wbc-home-follow/
├── views/
│   ├── home/index_c/                 # index.{js,json,wxml,scss} + templateList.wxml
│   └── westBund/list/                # 精彩西岸列表页
└── temp/
    ├── init-banner-component.py      # 一个组件一个脚本 × 9
    ├── init-tabbar-component.py
    └── ...
```

---

## 9. 配置脚本策略

**一个组件 = 一个脚本**：`temp/init-{组件简名}-component.py`，模板来源 `.joycode/skills/visual-config-admin/scripts/create-component-template.py`。

> 组件 `/update` 对 `configItems` **整体覆盖**，多个脚本写同一组件会互相清掉对方的配置项。

**执行链路**

```bash
cd .joycode/skills/visual-config-admin/scripts
CK="--env test --cookie-file ~/.mc_cookie_test"

python3 verify.py $CK ping                                  # 连通 + 登录态

# 1) 建 9 个组件定义（各自独立脚本，记下 componentNo）
cd custom/香港置地V2/temp
python3 init-banner-component.py --env test \
    --cookie-file ~/.mc_cookie_test --dry-run               # 先预演
python3 init-banner-component.py --env test --cookie-file ~/.mc_cookie_test

# 2) 建页面壳
python3 page.py $CK create --mall-id <MALL_ID> \
    --key hklandhomeconfig --name 香港置地首页

# 3) 按设计稿顺序挂 9 个实例
python3 page.py $CK add-component --mall-id <MALL_ID> --key hklandhomeconfig \
    --component-no COMP_xxx --values values/banner.json --sort 0 --w 12

# 4) 体检 → 发布
python3 verify.py $CK check-page --mall-id <MALL_ID> --key hklandhomeconfig
python3 page.py $CK publish --mall-id <MALL_ID> --key hklandhomeconfig --yes

# 5) 用 C 端接口确认真实返回（免登录）
python3 page.py render --mall-id <MALL_ID> --key hklandhomeconfig
```

**迁生产**

```bash
python3 migrate.py export-components $CK --nos COMP_a,COMP_b,... --out /tmp/pkg.json
python3 migrate.py inspect --file /tmp/pkg.json
python3 migrate.py import-components --env prod \
    --cookie-file ~/.mc_cookie_prod --file /tmp/pkg.json --keep-mall --dry-run
```

> **`--keep-mall` 必须带**。省略会清空 `supportMallIds`，对 `type=2` 定制组件而言不是「全商场可用」而是**任何商场都取不到**，搭建页会标「定义缺失」。

---

## 9. 非配置化组件的数据依赖

| 组件 | 依赖 | 说明 |
|------|------|------|
| 用户信息组件 | 会员信息接口、积分接口、身份认证状态接口 | 需确认等级字段到「尚/臻/誉/瑞/缙/隽」的映射 |
| 快捷功能 | 用户物业身份接口 | 身份组合 → 入口清单映射表写死在组件内 |
| 近期热门 | 内容管理列表接口（按一级分类）| 依赖内容管理「支持内部跳转链接」改造 |
| 新店推荐 | 商户列表接口 | 用于校验 `shopId` 有效性，失效卡片 C 端过滤 |
| 精彩西岸 | 文章管理接口 | 列表页数据与首页卡片共用同一份配置 |

---

## 10. 降级与容错

| 场景 | 处理 |
|------|------|
| `pageRender/get` 请求失败 | `console.warn` + 返回 `{}` + 清 `configPromise` 允许重试；各组件不渲染，首页其余部分正常 |
| 页面未发布 / 已停用 | 接口 404 → 同上，9 个组件全部不渲染（**空白首页，须在联调期确认已 publish**）|
| 组件未挂到页面 | `config[HOME_KEYS.x]` 为 `undefined` → `show = false`，不占位 |
| 配置块为空 | 同上 |
| 列表项缺必填素材 | 过滤该项，其余正常渲染 |
| 商户 / 文章数据失效 | C 端过滤该卡片 |
| 图片加载失败 | 由 `mc-image` 内部兜底 |
| 活动模式时间格式异常 | `toTimestamp` 返回 0，视为不限制 |
| `select-shop` 返回数组而非单值 | `Array.isArray(v) ? v[0] : v` 归一 |

**禁止**：配置读取失败弹 Toast 或任何用户可感知报错。

---

## 11. 风险

| 风险 | 影响 | 应对 |
|------|------|------|
| mallId 未确认 | 组件定义 `supportMallIds` 与页面创建都无法执行 | 开工前先确认（待确认 #1 #2）|
| **`type=2` 定制组件漏配 `supportMallIds`** | 搭建页显示「定义缺失」，页面搭不起来 | 9 个脚本模板里把 `supportMallIds` 设为必填变量，建完用 `component.py detail` 复核 |
| **忘记 `publish`** | 改完草稿验收线上，C 端一直是旧内容或 404 | 每次改完跑 `verify.py check-page`，再 `publish`；用 `page.py render` 验收 |
| **迁生产漏 `--keep-mall`** | `supportMallIds` 被清空 → 定制组件任何商场都取不到 | 迁移命令固定带 `--keep-mall`，导入后 `verify.py check-mall` 复核 |
| 组件定义名三处不一致 | C 端读到 `undefined`，静默空白 | `HOME_KEYS` / `templateMapping_c.js` 的 `key` / 后台组件 `name` 三处对齐，做一次交叉核对 |
| 内容管理内链改造未排期 | 近期热门跳转无法落地 | 一期可先只渲染不跳转，预留字段 |
| 「首屏全屏」视觉未明确 | Banner 布局返工 | 先实现「首屏顶部」，全屏态待设计稿确认 |
| Banner 视频 + 轮播混排 | swiper 内 video 的自动播放/静音策略在 iOS 有差异 | 真机验证，必要时视频单独首帧占位 |
| 活动模式配置分散在两个组件 | 运营两处填写不一致 → Banner 切了图标没切 | 两处 `description` 写明「须与另一组件保持一致」；验收时四态回归 |
| `list` 是否支持拖拽排序未定 | 多一个 `sort` 冗余字段 | 确认后可移除 `sort`，成本低 |
| B 端无「已失效」提示 | 运营配了失效商户而不自知 | C 端静默过滤；在 `description` 写明「商户失效时 C 端不展示」 |
| 组件被页面引用后删不掉 | 想重建组件定义时受阻 | 先从页面移除实例并**重新发布**，再删组件；单组件页面走「停用页面」 |
