---
name: wxa-skills-generate
description: 分析小程序项目源代码（含压缩/混淆），识别核心业务步骤，提取网络接口与 JSAPI 调用，生成符合 wx.modelContext 规范的技能分包（含原子接口 + 原子组件），并完成 app.json / project.config.json 配置集成。在以下场景触发：把小程序页面能力改造为 Agent 原子接口、生成 skills/ 分包代码、从源项目派生 MCP 工具、小程序接入 Agent 能力的代码生成。仅负责静态生成，生成完成后必须交棒 wxa-skills-validate 做校验。
metadata:
  author: Tencent
  version: '0.1.8'
---

# wxa-skill-generate

从小程序源码生成符合 `wx.modelContext` 规范的技能分包（skills/）：**分析源码 → 识别业务 → 提取接口与 JSAPI → 设计原子接口 → 生成代码 → 集成配置 → 交棒校验**。

## 职责边界

- ✅ 本 skill 做：源码分析、原子接口设计、代码生成、`app.json` / `project.config.json` 集成
- ❌ 本 skill 不做：静态校验、真机执行、渲染验证（这些全部由 `wxa-skills-validate` 负责）
- 📦 交付：`skills/{skill-name}/`（含 `mcp.json`、`SKILL.md`、`index.js`、`apis/*`、`utils/*`、`components/*`）+ 配置文件更新

## 依赖

- **可读的源码目录**（仅给 appid / URL / 截图 → 触发阻断）
- 本 skill **不执行**代码，只生成代码；不需要 Node/CLI 等运行时

## 术语约定

- **原子接口**：对外暴露给 Agent 的可调用能力，对应 `skills/{skill}/apis/{name}.js`
- **原子组件**：用于渲染原子接口返回数据的 UI，对应 `skills/{skill}/components/{name}/`
- **压缩代码**：单行超 500 字符、变量名单字符的产物（含混淆）

## 参考资料索引

| 文件 | 用途 | 加载时机 |
|------|------|---------|
| `references/ANALYSIS_PATTERNS.md` | 业务流程识别、接口调用、JSAPI 匹配的正则模式 | 阶段 1/2/3 扫描源码时 |
| `references/CODE_TEMPLATES.md` | `index.js` / `utils/util.js` / `apis/*.js` / `mcp.json` / `SKILL.md` / 配置的代码模板 | 阶段 5 代码生成 |
| `references/COMPONENT_TEMPLATES.md` | 原子组件模板（列表/详情/状态） | 阶段 5 组件生成 |
| `references/ATOMIC_COMPONENT_DESIGN.md` | 原子组件**设计规范**（尺寸档位 / 主题 / 边距 / 字体 / 布局 / 操作区） | 阶段 5 组件生成（强制前置，优先级最高） |
| `references/ATOMIC_COMPONENT_CSS.md` | 原子组件 WXSS **实现规范**（容器约束、单位换算、省略规范、禁用清单） | 阶段 5 样式编写 |
| `references/STYLE_MIGRATION.md` | 源样式提取 + 字段映射的完整工作流 | 阶段 5 组件生成前（强制前置） |

---

## 硬性约束

### A. 独立分包禁止项（必须改写）

| 禁止项 | 正确做法 |
|--------|---------|
| `getApp()` | 分包内自行管理状态（模块变量 / `wx.storage`） |
| `require('../../xxx')` 引用主包/兄弟分包 / `import ... from '@/'` | 把依赖**完整拷贝**到当前分包：单 skill 私有放 `{skill}/utils/`，多 skill 复用放 `skills/_shared/` |
| 依赖主包 `wx.cloud.init()` | `utils/util.js` 中 `ensureCloudInit()` 自行初始化 |
| 依赖主包 `app.js` 初始化 storage | `utils/util.js` 中 `ensureStorageInit()` 自行初始化 |
| 从 `getApp().globalData` 读配置 | `baseUrl` / `env` 硬编码在分包 `utils/util.js` |
| 依赖主包登录态 | 每次执行接口前 `ensureLogin()` 主动走一遍登录流程 |
| 使用主包注册的全局组件 | 在分包 JSON 中重新声明 `usingComponents` |

### B. 直接终止生成的阻断规则

出现以下任一情况，立即终止生成并告知用户：

| 阻断情况 | 检测时机 | 告知文案 |
|---------|---------|---------|
| 依赖小程序插件（`plugin://` / `requirePlugin` / `app.json` 的 `plugins`） | 阶段 1/3 | "该功能依赖小程序插件，当前暂不支持自动生成，需手动接入" |
| 用户声明的能力在源码中找不到任何对应接口或页面 | 阶段 3 | "未能在源码中定位到 `<能力名>`，无法生成，请确认能力名称或补充源码" |
| 未提供可读的源码目录（只给 appid / URL / 截图） | 阶段 1 前 | "请提供小程序完整源码目录，当前无法基于非源码资产生成" |
| 所有候选实现都依赖非白名单 JSAPI 且无替代方案 | 阶段 3 | "该能力依赖非白名单 JSAPI（如 `<api>`），无法自动生成" |
| `app.json` 缺 `"lazyCodeLoading": "requiredComponents"` 配置 | 阶段 1 | "项目 `app.json` 顶层缺少 `\"lazyCodeLoading\": \"requiredComponents\"`，否则独立分包内的原子接口被 Agent 路由调用时无法正确加载执行。请在 `app.json` 顶层添加该字段后重新触发生成" |

### C. wx API 白名单（完整清单，每次生成必须对照）

> 以下清单在阶段 1 鉴权扫描、阶段 3 JSAPI 提取、阶段 5 代码生成时**必须逐项比对**。源码用到清单之外的 JSAPI → 按"不可迁移 JSAPI"处理。

#### C.1 接口侧白名单（`apis/**/*.js` 及其引用的 `utils/**/*.js` 可用）

| 分类 | 接口 |
|------|------|
| Agent | `wx.modelContext.registerAPI('name', handler)` |
| 登录 | `wx.login`、`wx.checkSession` |
| 网络 | `wx.request`、`wx.onNetworkWeakChange` / `onNetworkStatusChange` / `offNetworkWeakChange` / `offNetworkStatusChange` / `getNetworkType` / `getLocalIPAddress` |
| 云开发 | `wx.cloud.init`、`wx.cloud.callFunction`、`wx.cloud.database` |
| 位置 | `wx.getLocation`、`wx.getFuzzyLocation`、`wx.openLocation`、`wx.chooseLocation` |
| 加密 | `wx.getUserCryptoManager` |
| 系统 | `wx.getDeviceInfo`、`wx.getAppBaseInfo` |
| 数据缓存 | `wx.getStorage` / `setStorage` / `batchGetStorage` / `batchSetStorage` / `getStorageInfo` / `removeStorage` / `clearStorage` / `setStorageSync` / `getStorageSync` |
| 分享 | `wx.shareAppMessage` |
| 手机号 | `wx.getPhoneNumber`、`wx.getRealtimePhoneNumber` |
| 图片视频 | `wx.chooseMedia`、`wx.chooseMessageFile` |
| 人脸核身 | `wx.startFacialRecognitionVerify`、`wx.startFacialRecognitionVerifyAndUploadVideo` |
| 微信支付 | `wx.requestPayment`、`wx.requestVirtualPayment`、`wx.verifyPaymentPassword`、`wx.openBusinessView`（`businessType=wxpayPapayIndex`） |
| 微信支付分 | `wx.openBusinessView`（`businessType=wxpayScoreUse` / `wxpayScoreEnable`） |
| 城市服务 | `wx.openBusinessView`（`businessType=wxCityWxpayAuth`） |
| 订阅消息 | `wx.requestSubscribeMessage` |
| 授权 | `wx.authorize` |
| 设备 | `wx.makePhoneCall`、`wx.scanCode` |
| 地址 | `wx.chooseAddress` |
| 设置 | `wx.openSetting`、`wx.getSetting` |
| WiFi | `wx.startWifi` / `stopWifi` / `setWifiList` / `getWifiList` / `getConnectedWifi` / `connectWifi`、`wx.onWifiConnected` / `onWifiConnectedWithPartialInfo` / `onGetWifiList`（含对应 `off*`） |
| 蓝牙（通用） | `wx.openBluetoothAdapter` / `closeBluetoothAdapter` / `getBluetoothAdapterState`、`wx.startBluetoothDevicesDiscovery` / `stopBluetoothDevicesDiscovery`、`wx.getBluetoothDevices` / `getConnectedBluetoothDevices`、`wx.makeBluetoothPair` / `isBluetoothDevicePaired`、`wx.onBluetoothDeviceFound` / `onBluetoothAdapterStateChange`（含对应 `off*`） |
| 蓝牙（BLE 中心） | `wx.createBLEConnection` / `closeBLEConnection`、`wx.getBLEDeviceServices` / `getBLEDeviceCharacteristics` / `getBLEDeviceRSSI`、`wx.readBLECharacteristicValue` / `writeBLECharacteristicValue` / `notifyBLECharacteristicValueChange`、`wx.getBLEMTU` / `setBLEMTU`、`wx.onBLEMTUChange` / `onBLEConnectionStateChange` / `onBLECharacteristicValueChange`（含对应 `off*`） |
| 蓝牙（BLE 外围） | `wx.createBLEPeripheralServer`、`wx.onBLEPeripheralConnectionStateChanged`（含对应 `off*`）、`BLEPeripheralServer.*`（`addService` / `removeService` / `startAdvertising` / `stopAdvertising` / `writeCharacteristicValue` / `close` 及 `on/offCharacteristicReadRequest` / `Subscribed` / `Unsubscribed` / `WriteRequest`） |
| WebSocket | `wx.connectSocket` / `closeSocket` / `sendSocketMessage`、`wx.onSocketOpen` / `onSocketMessage` / `onSocketError` / `onSocketClose`、`SocketTask.*`（`send` / `close` / `on{Open,Message,Error,Close}`） |
| mDNS | `wx.startLocalServiceDiscovery` / `stopLocalServiceDiscovery`、`wx.onLocalServiceFound` / `onLocalServiceLost` / `onLocalServiceResolveFail` / `onLocalServiceDiscoveryStop`（含对应 `off*`） |
| 传感器 | `wx.startAccelerometer` / `stopAccelerometer` + `on/offAccelerometerChange`、`wx.startCompass` / `stopCompass` + `on/offCompassChange`、`wx.startDeviceMotionListening` / `stopDeviceMotionListening` + `on/offDeviceMotionChange`、`wx.startGyroscope` / `stopGyroscope` + `on/offGyroscopeChange` |
| TCP | `wx.createTCPSocket`、`TCPSocket.*`（`connect` / `write` / `close` / `bindWifi` / `on{Connect,Message,Error,Close,BindWifi}` 及对应 `off*`） |
| UDP | `wx.createUDPSocket`、`UDPSocket.*`（`bind` / `connect` / `send` / `write` / `close` / `setTTL` / `on{Listening,Message,Error,Close}` 及对应 `off*`） |

#### C.2 组件侧白名单（仅 `components/**/*.js` 可用）

| 分类 | 接口 |
|------|------|
| Agent（模型上下文） | `wx.modelContext.getContext(this)` → `ctx.on(NotificationType.Input, cb)`（监听原子接口入参）、`ctx.on(NotificationType.Result, cb)`（监听原子接口返回）、`ctx.sendFollowUpMessage({ content })`（上行文本/`api/call`） |
| Agent（视图上下文） | `wx.modelContext.getViewContext(this)` → `viewCtx.getDimensions()`（获取卡片尺寸）、`viewCtx.on(NotificationType.Overflow, cb)`（监听溢出裁剪） |
| 界面 | `wx.previewMedia` |
| 网络请求 | `wx.request`（需在 `mcp.json` 声明 `network` 能力，见 C.3） |
| 系统 | `wx.getDeviceInfo`、`wx.getAppBaseInfo` |

**组件侧禁用**：`wx.cloud.*` / storage / 位置 / 登录 / 支付 / 其它任何 C.1 业务接口。组件只能收数据（接口返回的 `structuredContent` / `_meta`）、做预览、读系统信息、发声明过能力的网络请求。组件与接口处于不同 JS 上下文，**全局变量不共享**。在 `methods` / tap handler / 异步回调里主动调 `sendFollowUpMessage` / `getDimensions` 时必须现取 `wx.modelContext.getContext(this)` / `getViewContext(this)`，不要通过 `this._modelCtx` 等缓存引用调（详见 `references/COMPONENT_TEMPLATES.md`）。

#### C.3 组件配置（关联页面 + 网络能力）

每个带 `_meta.ui.componentPath` 的接口，对应组件必须在 `mcp.json` 顶层 `components[]` 中声明一条记录，**`path` 必须与该接口的 `_meta.ui.componentPath` 字符串完全相等**（含末尾 `/index`，严格相等比对）；**`relatedPage` 为必填**（关联小程序页面 path，用于卡片右上角"进入小程序"入口），必须是项目 `app.json.pages[]` 中真实存在的页面，业务上无对应页面时**兜底用 `app.json.pages[0]`（首页）**。网络能力（`permissions.scope.network`）按需声明。

```json
{
  "components": [
    {
      "path": "components/order-list/index",
      "relatedPage": "pages/order/list"
    },
    {
      "path": "components/weather-card/index",
      "relatedPage": "pages/weather/index",
      "permissions": { "scope.network": { "desc": "声明使用场景" } }
    }
  ]
}
```

运行时若需要给关联页面附加 query 参数，在组件 `created` 里现取 viewCtx 调 `setRelatedPage`：

```js
const viewCtx = wx.modelContext.getViewContext(this)
modelCtx.on(NotificationType.Result, (data) => {
  const sc = data.result && data.result.structuredContent
  if (sc && sc.orderId) viewCtx.setRelatedPage({ query: `orderId=${sc.orderId}` })
})
```

该约束会被静态规则强制校验。

#### C.4 不可迁移 JSAPI（接口与组件均禁用）

| 不可用 API | 替代策略 |
|-----------|---------|
| `wx.showToast` / `hideToast` / `showModal` / `showLoading` / `hideLoading` / `showActionSheet` | 结果通过 `content` / `structuredContent` 回馈，Agent 无 loading/modal 概念 |
| `wx.pageScrollTo` | 组件容器不支持滚动 |
| `wx.createAnimation` | 用 CSS `transition/animation`（限 opacity/transform） |
| `wx.navigateTo` / `redirectTo` / `switchTab` / `reLaunch` / `navigateBack` | 删除，Agent 不在页面栈内导航 |
| `wx.chooseImage`（老） | 改用 `wx.chooseMedia` |
| `wx.chooseVideo`（老） | 改用 `wx.chooseMedia` |
| `wx.previewImage`（老） | 组件侧改用 `wx.previewMedia` |
| `wx.setClipboardData` / `getClipboardData` | 跳过 |
| `wx.saveImageToPhotosAlbum` | 跳过 |
| `wx.createSelectorQuery` / `createCanvasContext` | 不适合原子接口 |
| `wx.getUserInfo` / `getUserProfile` | 改用登录 + 后端资料接口 |

#### C.5 `button` 的 `open-type` 改写

组件内 `button` 禁用 `open-type`（`share` / `getPhoneNumber` / `getRealtimePhoneNumber`）→ 去掉 `open-type`，改 `bindtap`，在 tap handler 内调对应白名单 JSAPI（`wx.shareAppMessage` / `wx.getPhoneNumber` / `wx.getRealtimePhoneNumber`）。

#### C.6 判定规则

1. 能力**仅能**通过不可迁移 JSAPI 实现（如"扫码核验"且源码无网络 API 替代）→ 触发阻断规则 B
2. 能力核心逻辑可用网络请求实现 → 生成纯网络请求版本，丢掉不可迁移的 JSAPI 调用
3. 老接口有白名单内新接口替代（`chooseImage` → `chooseMedia`、`previewImage` → `previewMedia`）→ 自动替换

### D. 原子组件约束

- 仅支持 `tap` 事件，不支持其它交互事件
- **支持的内置组件**：`view`（支持 `hover-class`）、`text`（不支持 `user-select`）、`image`（仅网络地址）、`map`、`button`（**不含 `open-type`**）、`canvas`
- **不支持的内置组件**：`swiper` / `swiper-item` / `scroll-view` / `input` / `textarea` / `picker` / `picker-view` / `checkbox` / `radio` / `form` / `label` / `slider` / `switch` / `editor` / `rich-text` / `icon` / `progress` / `navigator` / `web-view` / `movable-area` / `movable-view` / `root-portal` / `match-media` 等
- `button` 若源代码使用了 `open-type` 属性 → 按 C.5 改写为 `bindtap` + 白名单 JSAPI
- 渲染容器：宽度随屏幕，最小高度宽高比 4:1，最大高度宽高比 1:1，**超出裁剪、不支持滚动**
- **每个可交互元素必须绑 `bindtap`，tap handler 上行一条 `content` 数组消息**。合法形态有两种：① 单 `text`（自然语言 followUp，仅当无法映射到原子接口时使用）；② `text` + `api/call` 组合（推荐，结构化 toolCall）—— `content: [{ type: 'text', text }, { type: 'api/call', data: { name, arguments } }]`。`text` 是用户视角的简短中文、`name` 必须是当前 skill `mcp.json.apis[].name` 已声明的接口，`arguments` 字段名与该接口 `inputSchema.properties` 对齐、值从 `e.currentTarget.dataset` / `this.data` 提取。**禁止单独发 `api/call`**（缺用户上下文）、禁止占位值、禁止上行不存在的 `name`、禁止在组件里直接调用业务 API。详细协议、模板、样例与自检见 `references/COMPONENT_TEMPLATES.md` 的"上行消息"节。
- 不支持打开小程序接口，不可声明为虚拟组件
- 组件和接口处于不同 JS 上下文，全局变量不共享

---

## 执行清单（复制后勾选）

```
阶段 0 — 业务需求澄清（强制前置）
- [ ] 判定用户场景是否明确（两项判定）
- [ ] 不明确 → 最小扫描 + 引导澄清 + 等待确认
- [ ] 产出"目标业务场景 + 期望原子能力"清单

阶段 1 — 项目扫描
- [ ] 提取 app.json / app.js / project.config.json 关键字段
- [ ] 产出云开发标记 + 云环境 ID + appid + 插件使用情况
- [ ] 产出鉴权迁移清单（token key / header 方式 / 登录流程）
- [ ] 产出 storage 初始化清单

阶段 2 — 业务功能识别（用户已明确时跳过）
- [ ] 产出结构化功能清单 JSON
- [ ] 用户二次确认

阶段 3 — 接口与 JSAPI 提取 + 可行性校验
- [ ] 每个能力对应的接口/JSAPI 清单
- [ ] 完整依赖链路
- [ ] 鉴权依赖确认
- [ ] 可行性三级评定（高/中/无置信）

阶段 4 — 原子接口设计
- [ ] 原子接口清单（含 name / description / inputSchema / outputSchema / _meta.ui.componentPath）
- [ ] API 依赖图
- [ ] storage key 清单

阶段 5 — 代码生成
- [ ] 每个原子组件符合 `ATOMIC_COMPONENT_DESIGN.md`（尺寸档位 / 背景 / 边距 / 字号 + 透明度 / 布局 / 操作区）
- [ ] 每个原子组件走完 STYLE_MIGRATION.md 的 7 步
- [ ] 每个组件内的可交互元素都绑了 bindtap，tap handler 优先上行 `{ content: [{ type: 'text', text }, { type: 'api/call', data: { name, arguments } }] }` 组合，text 是用户视角的简短中文、`name` 在 mcp.json 中存在、`arguments` 与 inputSchema 对齐；无法映射到原子接口时可退回单 `text` 形态
- [ ] skills/{skill-name}/ 目录完整（mcp.json / SKILL.md / index.js / apis/* / utils/* / components/*）

阶段 6 — 配置集成
- [ ] app.json 加 agent.skills + subPackages
- [ ] project.config.json 的 packOptions.include 加 skills

收尾 — 交棒给 wxa-skills-validate
- [ ] 明确告知用户："请使用 wxa-skills-validate 做校验"
- [ ] 提示 skills 路径与 project-path
```

---

## 跨阶段跳转规则

| 场景 | 流向 |
|------|------|
| 正常主干 | 0 → 1 → (2) → 3 → 4 → 5 → 6 → 交棒 `wxa-skills-validate` |
| 用户已明确能力 | 跳过 2，0 → 1 → 3 |
| validator 反馈 T1~T6 / A/B/C/D 类错误 | 回本 skill 阶段 5 改代码 |
| validator 反馈 T7/T8（接口划分 / 依赖链路） | 回本 skill 阶段 4 重设计 |
| 任一阶段触发阻断规则 B | 立即终止，输出阻断原因 |

**核心原则**：

1. 业务场景不明确时，**必须先澄清后生成**，严禁跳过阶段 0
2. 每个阶段必须完整产出"产出物清单"中的全部项才能跳转
3. 本 skill **只生成代码**，所有校验由 `wxa-skills-validate` 负责

### 增量与重入

工作区已存在 `skills/` 产物时：

| 用户意图 | 入口阶段 | 说明 |
|---------|---------|------|
| 新增一个原子能力 | 阶段 0（轻量）→ 阶段 3 | 先澄清新能力，扫描接口并入增量清单 |
| 修改已有原子接口的行为 | 阶段 4 | 更新接口清单 → 5 → 6 → 交棒 |
| 修改组件样式/模板 | 阶段 5 | 仅改 `components/{x}/`，重新走 5 → 6 → 交棒 |
| validator T1~T6 / A/B/C/D 反馈 | 阶段 5 | 按报告定位文件，改完交棒 |
| validator T7/T8 反馈 | 阶段 4 | 重设计后 5 → 6 → 交棒 |
| 仅做验证 | **不进入本 skill**，直接给 `wxa-skills-validate` | — |

> 重入时已生成且未触及的文件保持不变，只更新受影响的文件。

---

## 阶段 0 — 业务需求澄清（强制前置）

**契约**：

| 项 | 内容 |
|---|------|
| 入口条件 | 用户发起生成请求（任何请求都必须从本阶段开始） |
| 产出物 | 判定结果 + 必要时的澄清清单 |
| 下一步 | "明确"或澄清确认完毕 → 阶段 1 |

**判定规则**（必须同时满足 2 项才算"明确"）：

| # | 判定项 | 示例 |
|---|--------|------|
| ① | 指明**具体业务名词** | "商品检索""订单管理""地址管理""签到"；非"核心功能""主要能力" |
| ② | 可推断**至少 2-3 个原子能力的粒度** | "检索商品 + 展示列表 + 查看详情"；非"业务相关" |

任一不满足 → 进入下方澄清流程。

### 不明确时的引导流程

1. **最小扫描**：只读 `app.json` 的 `tabBar.list`、`pages`（一级路径）、`subPackages.root`。**禁止**读 JS/WXML/WXSS，禁止做依赖分析。
2. **归纳候选**：基于路径关键词（见 `references/ANALYSIS_PATTERNS.md` 页面功能识别表）归纳 3~6 个候选场景。
3. **向用户提问**（一次问完，别反复打断）：
   - 希望把哪些业务场景做成 Agent 技能？
   - 每个场景希望暴露给 Agent 的原子能力大致是什么？
   - 是否涉及登录态、支付、位置、云开发等敏感能力？
4. **等用户回复后**才能进入阶段 1。严禁在用户确认前扫描源码或生成代码。

**澄清输出清单模板**：

```
目标业务场景：
  - 场景 A：<名称> → 期望原子能力：<能力 1>、<能力 2>
  - 场景 B：<名称> → 期望原子能力：<能力 3>

技术约束：
  - 是否涉及支付/登录/位置：是/否
  - 是否使用云开发：待阶段 1 扫描确认
```

---

## 阶段 1 — 项目扫描

**契约**：

| 项 | 内容 |
|---|------|
| 入口条件 | 阶段 0 产出明确的业务场景与原子能力清单 |
| 产出物 | ① 配置字段（`appid` / `pages` / `subPackages` / `tabBar` / `agent` / `packOptions`）；② 云开发标记 + 云环境 ID；③ 插件使用情况；④ 鉴权迁移清单；⑤ storage 初始化清单 |
| 下一步 | 用户已明确所有原子能力 → 阶段 3；否则 → 阶段 2 |
| 阻断条件 | 未提供源码目录 / 目标能力依赖插件 → 阻断规则 B |

### 1.1 配置扫描

读取 `app.json`、`app.js`、`project.config.json`，提取：

- `pages`、`subPackages`、`tabBar`、已有 `agent` 配置、`appid`、`packOptions`
- **`lazyCodeLoading`（必检）**：若 `app.json` 顶层缺 `"lazyCodeLoading": "requiredComponents"` → 立即触发**阻断规则 B**（独立分包代码默认不会随主包预加载，缺该配置会导致原子接口被 Agent 调用时加载失败）。告知用户在 `app.json` 顶层补该字段后重新触发生成；不要试图"代为补全"或"忽略继续"。
- 是否使用云开发（检查 `wx.cloud` 调用或 `cloudfunctions` 目录）
- `wx.cloud.init({ env: 'xxx' })` 中的云环境 ID → 写入分包 `utils/util.js` 的 `ensureCloudInit()`
- 云开发项目：扫描 `cloudfunctionRoot` 下每个云函数的 `index.js`，分析输入参数和输出结构

### 1.2 鉴权逻辑扫描（必做）

**扫描范围**：`app.js`、主包 request 封装（`utils/request.js` / `utils/http.js` / `utils/api.js`）、登录相关文件。

**提取项**：

| 提取项 | 搜索关键词 |
|--------|-----------|
| token/session 存取 key | `getStorageSync`/`setStorageSync` + `token`/`session`/`openid`/`cookie` |
| 请求 header 鉴权方式 | `header`、`Authorization`、`Bearer`、自定义字段 |
| 登录入口 | `wx.login`、`wx.checkSession` |
| 换 token 接口 | `wx.login` 后紧跟的 `wx.request` / 云函数调用 |

**迁移策略**（形成**鉴权迁移清单**，阶段 5 写入 `utils/util.js`）：

1. **分包自包含完整登录能力**：不假设主包已登录，不依赖 storage 中可能存在的 token
2. 每次执行原子接口前通过 `ensureLogin()` 主动走登录流程
3. token 保存在**模块级变量**（分包内存）复用；进程重启时重新登录
4. 无鉴权 / 公开接口 → 跳过，`request` 不附加鉴权 header

> ⚠️ **token 不写 storage**：分包与主包完全隔离，storage 中的登录态不可靠。

### 1.3 主包 storage 初始化扫描（必做）

**扫描范围**：`app.js` 及主包所有 `.js`，搜索 `wx.setStorageSync` / `wx.getStorageSync` / `wx.clearStorage*`。

**提取项**：`key` / `defaultValue` / `initCondition`（是否有 `if (!wx.getStorageSync('key'))` 之类判断）/ `sourceFile`。

**迁移策略**：

1. 主包中 `wx.setStorageSync` 初始化的 key/value → 分包 `utils/util.js` 的 `ensureStorageInit()` 按原样重建
2. `getApp().globalData` 运行时缓存 → 用模块级变量维护或按需写入 storage
3. 主包 `onLaunch` 中异步获取配置后写 storage → 分包首次调用对应接口时自行发起同样的请求并缓存

扫描结果形成 **storage 初始化清单**，阶段 4 写入 skill 自身的 `SKILL.md`。

### 1.4 压缩代码处理

**识别**：单行超 500 字符；单字符或双字符变量名（`a`、`b`、`_t`）；缺少注释、空行。

**处理**（按优先级）：

1. **优先询问用户**是否有未压缩的源码
2. 若无 → **尝试格式化**（prettier 风格）后再做接口/JSAPI 提取
3. 格式化后仍无法提取足够信息（关键字段全为 `a.b.c.d`）→ 触发阻断规则 B

> ⚠️ 不要盲目对压缩代码做字符串解码或变量名猜测，猜测生成的代码会在 `wxa-skills-validate` 大量失败。

### 1.5 插件检测

扫描 `app.json` 的 `plugins` 字段、页面/组件 JSON 的 `usingComponents` 中的 `plugin://` 引用。若目标能力依赖插件 → 阻断规则 B。

---

## 阶段 2 — 业务功能识别（用户已明确时跳过）

**契约**：

| 项 | 内容 |
|---|------|
| 入口条件 | 阶段 1 完成 **且** 用户仅给源码未明确原子能力 |
| 产出物 | 结构化功能清单（JSON）**且已获得用户二次确认** |
| 下一步 | 用户确认 → 阶段 3 |
| 阻断条件 | 用户始终无法确认 → 停留本阶段 |

**动作**：

1. 针对阶段 0 选定的候选场景对应页面，按 `references/ANALYSIS_PATTERNS.md` 的模式分析页面用途、交互事件、数据流向
2. 从用户视角识别功能点（每个功能 = 一个原子接口）
3. 分析数据依赖（A 的返回值被 B 使用）

**产出物 JSON**（字段统一 camelCase）：

```json
[
  {
    "functionName": "检索商品",
    "pages": ["pages/items/list", "pages/search/index"],
    "sourceApis": ["GET /api/items/search"],
    "suggestedAtomicInterfaces": ["searchItems"],
    "needsComponent": true
  }
]
```

**必须将清单发给用户二次确认**才能进入阶段 3。

---

## 阶段 3 — 接口与 JSAPI 提取

**契约**：

| 项 | 内容 |
|---|------|
| 入口条件 | 已有用户确认的目标原子能力清单 |
| 产出物 | 每个能力的接口/JSAPI 清单 + 完整依赖链路 + 可行性校验结果 |
| 下一步 | 所有能力均找到对应实现 → 阶段 4 |
| 阻断条件 | 任一能力找不到对应实现 / 依赖链路含插件 → 阻断规则 B |

详细匹配模式见 `references/ANALYSIS_PATTERNS.md`。

### 3.1 提取范围

仅针对**用户已确认的目标能力**对应的页面/模块，搜索：

- 网络调用：`wx.request`、`wx.cloud.callFunction`、`wx.cloud.database`、`wx.cloud.callContainer`
- 白名单内 JSAPI（见本文件"硬性约束 C"节）

### 3.2 依赖追踪

对相关页面/模块所有 `require` / `import` 做递归追踪，识别完整依赖链路（工具函数、常量、请求封装等）。阶段 5 将这些依赖**完整内联拷贝**到分包 `utils/util.js`（或按职责拆分为 `utils/request.js` 等），**不要放到 `apis/` 下**。

### 3.3 鉴权依赖确认（必做）

结合阶段 1 的**鉴权迁移清单**，对每个目标接口确认：

1. 是否需要登录态（检查源码 `wx.request` 是否携带鉴权参数）
2. token 来源（storage 直读 / 需先登录）
3. 登录方式（`wx.login` + 换 token 接口 / 其他）

结果标注在接口清单中，阶段 5 代码生成时必须按此清单实现 `ensureLogin()`。

### 3.4 插件依赖阻断

依赖链路中发现 `requirePlugin` / `require('../plugin/')` / `plugin://` → 阻断规则 B。

### 3.5 可行性三级校验（必做）

| 级别 | 识别特征 | 处理 |
|------|---------|------|
| ✅ **高置信** | 唯一接口/云函数，参数、返回、路径清晰 | 直接采用，进阶段 4 |
| ⚠️ **中置信** | 多个候选 / 参数含义模糊 / 依赖非白名单 JSAPI 需替代 | 列候选 + 差异 + **询问用户**后再进阶段 4 |
| ❌ **无置信** | 遍历全部涉及页面仍找不到任何实现 | 阻断规则 B |

> **中置信不等于阻断**：只要有候选就询问，不可直接终止。只有候选完全为空才阻断。

**中置信询问模板**：

```
以下原子能力在源码中存在多个候选实现，请确认选择：

能力：<能力名>
候选 1：<接口路径/云函数名> — 参数 <x>、返回 <y>（来自 pages/xxx.js 第 N 行）
候选 2：<接口路径/云函数名> — 参数 <x>、返回 <y>（来自 pages/yyy.js 第 M 行）

请回复序号（如"1"）或说明选择理由。
```

---

## 阶段 4 — 原子接口设计

**契约**：

| 项 | 内容 |
|---|------|
| 入口条件 | 阶段 3 产出接口/JSAPI 清单与依赖链路 |
| 产出物 | ① 原子接口清单；② API 依赖图；③ storage key 清单 |
| 下一步 | 三份产出物齐全 → 阶段 5 |

### 4.1 技能划分原则

- **优先按业务域聚合**：同业务域（商品/订单/地址）的原子接口放在同一 skill
- **共享 storage 上下文的原子接口必须在同一 skill 内**
- **数量约束**：每 skill 3-8 个原子接口，超过再按子业务拆分

### 4.2 每个原子接口的字段

| 字段 | 说明 |
|------|------|
| `name` | 驼峰标识符，全局唯一 |
| `description` | 完整描述行为（含内部串联操作），帮 Agent 判断何时调用 |
| `inputSchema` | 仅 Agent 需从用户获取的参数（无参时 `{"type":"object","properties":{}}`） |
| `outputSchema` | 返回 `structuredContent` 对应的 schema |
| `_meta.ui.componentPath` | **可选**，格式 `components/xxx/index`（相对 skill 目录）。无需展示 UI 的接口（如纯操作型、中间态数据）可省略；若声明，则对应组件目录必须 4 文件齐全 |

### 4.3 原子接口按需关联原子组件

`mcp.json` 中 `apis[]` 每一项**按需**声明 `_meta.ui.componentPath`：需要展示结果 UI（列表/详情/状态卡片等）时声明，纯操作型或中间态数据接口可省略。**一旦声明，对应组件目录必须存在且 4 文件齐全（`.js`/`.json`/`.wxml`/`.wxss`）**，由 `wxa-skills-validate` 的 V012 校验。

按返回值类型选组件模板（见 `references/COMPONENT_TEMPLATES.md`）：

| 返回值类型 | 推荐组件模板 |
|-----------|-------------|
| 列表、卡片、商品、订单项 | 通用列表组件 |
| 详情、单对象（商品/订单/会员卡片） | 详情卡片组件 |
| 购物车、带数量/总价的列表 | 购物车组件 |
| 下单成功、支付结果、操作确认 | 状态结果组件 |
| 纯成功/失败确认 | 状态结果组件（简化版） |
| 单值（orderId）/ 中间数据 | 可不配组件；若希望给用户展示"操作已完成"的收束反馈，则用状态结果组件 |

### 4.4 产出物

**① 原子接口清单**（JSON，camelCase）：

```json
[
  {
    "skill": "business",
    "name": "searchItems",
    "title": "检索商品",
    "description": "根据关键词检索商品，返回商品列表",
    "inputSchema": { "type": "object", "properties": {} },
    "outputSchema": { "type": "object", "properties": { "items": { "type": "array" } } },
    "_meta": { "ui": { "componentPath": "components/item-list/index" } }
  }
]
```

**② API 依赖图**（上下文通过 storage 传递时必备）：

```
searchProducts ──(storage: skills_shopping_lastSearchResult)──▶ addToCart
              └─(storage: skills_shopping_lastSearchResult)──▶ getProductDetail
```

**③ storage key 清单**：

| Key | 写入方 | 读取方 | 数据结构 |
|-----|--------|--------|---------|
| `skills_shopping_lastSearchResult` | `searchProducts` | `addToCart` / `getProductDetail` | `{ products: [...] }` |

Storage key 命名统一使用 `skills_{skillName}_{dataName}`。

---

## 阶段 5 — 代码生成

**契约**：

| 项 | 内容 |
|---|------|
| 入口条件 | 阶段 4 三份产出物齐全 |
| 产出物 | 完整的 `skills/{skill-name}/`（`mcp.json` / `SKILL.md` / `index.js` / `apis/*` / `utils/*` / `components/*`） |
| 下一步 | 代码生成完成 → 阶段 6 |
| 阻断条件 | 产出物缺失 → 停留本阶段补齐 |

代码模板见 `references/CODE_TEMPLATES.md`、组件模板见 `references/COMPONENT_TEMPLATES.md`、**设计规范见 `references/ATOMIC_COMPONENT_DESIGN.md`（最高优先级）**、CSS 实现规范见 `references/ATOMIC_COMPONENT_CSS.md`。

### 5.0.0 原子组件设计规范（强制前置，最高优先级）

⚠️ **写任何组件 WXML/WXSS 前，必须先读完 `references/ATOMIC_COMPONENT_DESIGN.md` 并按其约束设计**；与其它参考文件冲突时以该文件为准。六章涵盖：① 尺寸档位（5 档宽高比 + 圆角 4px）、② 背景（**按 §2.1 流程从主包 `app.json`/`app.wxss` 等位置提取主题色**，浅色 + 暗黑两套都要从主包抽，并在 wxss 顶部注释写出"色源 = …"链路；仅当主包全部 6 步都查不到时才允许走 §2.3 兜底）、③ 边距（屏幕 16 / 卡片 12 / 元素 8·16）、④ 字体（17/15/12 三档 + 同一基色 0.9/0.45/0.3 透明度分层，不用色相分主次）、⑤ 布局（仅上下/左右，禁横滚、禁 >2 列网格）、⑥ 操作区（≤3 控件、主动作 ≤1、动宾文案、主按钮居右）。每章末尾的硬规则必须逐条对照。

### 5.0 原子组件样式必须参考源项目视觉（强制前置）

⚠️ **写任何组件 WXML/WXSS 前，必须先完成源样式提取 + 字段映射**。完整 7 步工作流见 **`references/STYLE_MIGRATION.md`**，每个组件都要走一遍。

**优先级关系**：源项目视觉（`STYLE_MIGRATION.md`）提供**品牌主色、图片/字段映射、视觉语义**；设计规范（`ATOMIC_COMPONENT_DESIGN.md`）提供**尺寸、圆角、字号、边距、主题、操作区结构**。两者冲突时（例如源项目用 16px 字号 / 8px 圆角），**以设计规范为准**，仅迁移源项目的品牌色与字段映射结果。

**快速自检**：若生成的组件 wxss 主色是 `#07c160` 或 `#ff4d4f` 且源页面未使用，或 wxml 出现 `item.imageUrl` 但源 API 返回字段是 `cover`/`pic`/`thumb` — 视为"照抄模板"，必须回 `STYLE_MIGRATION.md` 重做。

### 5.0.1 组件交互行为（强制前置）

⚠️ **组件是 Agent 的"回合出口"，不是"页面入口"**。每个原子组件都要同时考虑"展示什么"和"用户下一步会做什么"：

1. 根据 `mcp.json.apis[].description` 与 API 依赖图，列出用户在当前组件上**可能发起的下一步**（如：查看某条记录的详情、选择某个对象、确认/取消操作、换一批、付款…），并把每个下一步映射到 `mcp.json.apis[].name` 中**已存在**的某个原子接口；当前 skill 里不存在该下一跳接口时，去掉这个按钮，而不是上行不存在的 `name`
2. 为每个映射好的下一步，在 WXML 里给出**可点击的承载元素**（`bindtap` + `hover-class`），并把关键实体通过 `data-*` 绑上去
3. 每个 tap handler 优先使用形态 2（`text` + `api/call` 组合）：
   ```js
   // 使用点必须现取 ctx；不要用 this._modelCtx 之类的缓存引用调方法
   wx.modelContext.getContext(this).sendFollowUpMessage({
     content: [
       { type: 'text', text: '<用户视角的简短中文，例如：选择拿铁>' },
       { type: 'api/call', data: { name: '<mcp.json 已声明的 api name>', arguments: { /* 对齐该接口 inputSchema */ } } },
     ],
   })
   ```
   只有当点击动作无法映射到原子接口时才退回形态 1（单 `text`）。每次上行 `api/call` 前打一行 `[agent] {componentName} send api/call name=... args=...` console.info
4. **禁止做**：组件内直接调业务接口、单独发 `api/call` 不带前导 `text`（缺用户上下文）、`arguments` 用占位值、`name` 不在 `mcp.json` 中、只展示不响应的"死"按钮、在 handler 里用 `this._modelCtx.sendFollowUpMessage(...)` 这种缓存引用调方法（应现取 `wx.modelContext.getContext(this)`）

详细协议、模板、WXML/JS 样例与质量自检见 **`references/COMPONENT_TEMPLATES.md`** 的"上行消息"节。

### 5.1 目录结构

```
{项目根目录}/
├── app.json                              # 含 agent.skills 注册
└── skills/                               # 独立分包（多 skill 共用）
    ├── _shared/                          # 可选：≥2 个 skill 共用的工具函数才放这里
    │   └── *.js
    └── {skill-name}/
        ├── mcp.json                      # 原子接口 Schema 定义
        ├── SKILL.md                      # skill 说明文档
        ├── index.js                      # 接口注册入口
        ├── apis/                         # 每个原子接口一个文件（仅放 mcp.json 注册的接口）
        ├── utils/                        # skill 私有工具函数（ensureCloudInit/ensureLogin/request 等）
        └── components/{component-name}/  # index.js/json/wxml/wxss
```

> **目录分层**：`apis/` 仅放注册接口；私有工具放 `{skill}/utils/`，多 skill 复用放 `skills/_shared/`，跨 skill **禁止**直接 `require('../../{otherSkill}/...')`。`_shared/` 不在 `mcp.json` 注册、不调 `wx.modelContext.registerAPI`。

### 5.2 mcp.json 字段规范

顶层：`{ "apis": [ <原子接口定义>, ... ] }`。每项必含 `name` / `description` / `inputSchema` / `outputSchema` / `_meta.ui.componentPath`。完整字段与示例见 `references/CODE_TEMPLATES.md` 第四节。

`mcp.json` 还可包含 `components` 数组，用于声明组件的网络能力（见本文件"硬性约束 C.3"节）。

### 5.3 技能自身的 SKILL.md

每个 `skills/{skill-name}/` 目录下必须提供一份**技能说明文档**（文件名**严格全大写** `SKILL.md`，Markdown 格式；不要用 `skill.md` / `Skill.md`，CI / Linux 严格区分大小写）：业务场景、原子接口清单、前置条件、storage key 清单。

> 这份文件与**当前正在读的生成流程规范**同名但用途不同：前者是技能自身的说明书，后者是生成流程规范。

### 5.4 返回值格式

| 属性 | 必填 | 说明 |
|------|------|------|
| `isError` | 否（默认 false） | 是否执行出错 |
| `content` | ✅ | 返回给 LLM 的文本，`[{ type: 'text', text: '...' }]` |
| `structuredContent` | 否 | 返回给 LLM 的结构化数据（对应 `outputSchema`） |
| `_meta` | 否 | 对 LLM 不可见，可携带元数据传递给 UI 组件 |

### 5.5 日志规范（必须遵循）

原子接口和原子组件在**关键节点**必须打 `console.info` 日志，统一前缀 `[agent]`：

| 位置 | 必打节点 |
|------|---------|
| 原子接口 | 入口、入参、请求前后、出口、catch |
| 原子组件 | `created` / `attached`、收到 Result、`setData`、`NotificationType.Overflow` 事件（**必监听并打印**，用于校验是否裁剪） |

真机验证失败时若看不到关键节点日志 → 直接回阶段 5 补齐后重跑。**日志不打够等于没日志**。

---

## 阶段 6 — 配置集成

**契约**：

| 项 | 内容 |
|---|------|
| 入口条件 | 阶段 5 生成完整 `skills/{skill-name}/` |
| 产出物 | `app.json` 含 `agent.skills` + `subPackages`；`project.config.json` 的 `packOptions.include` 含 `skills` |
| 下一步 | 两份配置均已更新 → 交棒 `wxa-skills-validate` |
| 阻断条件 | 未更新配置直接交棒 → 必定失败，停留本阶段 |

配置格式见 `references/CODE_TEMPLATES.md` 第六节。关键要点：

- `agent.skills[].path` 指向 `skills/{skill-name}` 目录
- `subPackages` 中 `skills` 整体作为 `independent: true` 的独立分包；**多 skill 共用同一个分包**——新增 skill 只在 `agent.skills[]` 里追加，**不要**为每个 skill 加一条 `subPackages` 条目
- `project.config.json` 的 `packOptions.include` 需含 `{ "type": "folder", "value": "skills" }`

---

## 收尾 — 交棒给 wxa-skills-validate（强制）

阶段 6 完成后，**必须**在回复中明确告知用户：

```
代码生成与配置集成已完成。下一步请使用 `wxa-skills-validate` skill 对产物进行校验与真机验证：

- skills 路径：<abs-path>/skills
- project-path：<abs-path>（含 project.config.json 的 appid 为 <appid>）

wxa-skills-validate 会依次执行：静态校验 → cli agent tool execute → cli agent render → 交付文档。
```

**交棒步骤不可省略**。仅输出代码不算完成，必须在对话中显式提示用户切换到校验 skill。
