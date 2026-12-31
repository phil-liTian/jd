# 代码生成模板

> 第五阶段使用。包含 `utils/util.js` / 原子接口 / `index.js` / `mcp.json` / `SKILL.md` 的代码模板，以及 `app.json` / `project.config.json` 配置片段。

> ⚠️ **独立运行原则**：所有代码运行在独立分包 `skills/` 中，与主包 JS 环境完全隔离。不得出现 `getApp()`、跨包 `require/import`。工具函数、配置、初始化逻辑必须自包含在技能目录内。
>
> ⚠️ **目录分层原则**：工具函数统一放在 `utils/` 目录下，与 `apis/` **同级**；`apis/` 目录只存放**在 `mcp.json` 中注册的原子接口**，不要混入工具函数，以保持接口与工具层的清晰边界。
>
> ⚠️ **日志必写原则**：原子接口和原子组件在关键节点（入口/入参/请求前后/出口/catch；组件的 created/setData/attached）打 `[agent]` 前缀的 `console.info` 日志，这是真机验证失败时唯一的排查依据。

## 目录

- [一、utils/util.js 工具函数](#一utilsutiljs-工具函数)
  - [1.1 必选：返回值工厂](#11-必选返回值工厂每个-skill-都需要)
  - [1.2 按需：云开发初始化](#12-按需云开发初始化使用-wxcloud-时才需要)
  - [1.3 按需：主包 storage 初始化迁移](#13-按需主包-storage-初始化迁移仅当主包-appjs-有写-storage-默认值时才需要)
  - [1.4 按需：HTTP 请求](#14-按需http-请求使用-wxrequest-时才需要)
  - [1.4.1 按需：登录鉴权](#141-按需登录鉴权接口需要登录态时才需要)
  - [1.5 按需：JSAPI 封装](#15-按需jsapi-封装仅白名单内)
  - [1.6 按需：接口间数据传递](#16-按需接口间数据传递)
- [二、原子接口模板](#二原子接口模板)
- [三、index.js 注册模板](#三indexjs-注册模板)
- [四、mcp.json 模板](#四mcpjson-模板)
- [五、SKILL.md 模板](#五skillmd-模板)
- [六、app.json + project.config.json 配置](#六appjson--projectconfigjson-配置)

---

## 一、utils/util.js 工具函数

`utils/util.js` 是分包的工具层，位于 `utils/` 目录下，与 `apis/` 同级。按实际需要**按需组合**以下能力块，只保留真正用到的部分。**不要把所有块都写进来**。

> 若工具函数较多，可以在 `utils/` 下再拆分文件（如 `utils/request.js`、`utils/login.js`），但**禁止把这些工具函数放到 `apis/` 下**——`apis/` 只能放 `mcp.json` 注册的原子接口。

### 1.1 必选：返回值工厂（每个 skill 都需要）

```javascript
// utils/util.js — 始终包含
function errorResult(msg) {
  return { isError: true, content: [{ type: 'text', text: msg }] }
}

function successResult(msg, structuredContent) {
  const result = { isError: false, content: [{ type: 'text', text: msg }] }
  if (structuredContent !== undefined) result.structuredContent = structuredContent
  return result
}

module.exports = { errorResult, successResult /* 按需追加其它导出 */ }
```

### 1.2 按需：云开发初始化（使用 `wx.cloud.*` 时才需要）

```javascript
let _cloudInited = false
function ensureCloudInit() {
  if (_cloudInited) return
  wx.cloud.init({ env: '{从 app.js 提取的实际 env ID}', traceUser: true })
  _cloudInited = true
}
```

### 1.3 按需：主包 storage 初始化迁移（仅当主包 app.js 有写 storage 默认值时才需要）

若主包 `app.js` 中存在 `wx.setStorageSync('key', defaultValue)` 初始化语句，需在分包内迁移，否则跳过此块：

```javascript
let _storageInited = false
function ensureStorageInit() {
  if (_storageInited) return
  // 从主包 app.js 扫描到的 setStorageSync 语句，按原样迁移到此处
  _storageInited = true
}
```

### 1.4 按需：HTTP 请求（使用 `wx.request` 时才需要）

鉴权方式**完全以主包 request 封装为准**——有些项目用 header token、有些用 cookie、有些用签名、有些无鉴权——生成时读主包 `utils/request.js` 确认后再写，不要套固定模式。

token 由 `ensureLogin()` 获取后保存在**模块级变量**中，`request` 函数从该变量读取附加到 header，不从 storage 读取。

```javascript
const BASE_URL = '{从主包提取的 baseUrl}'
let _token = ''  // 模块级变量，由 ensureLogin() 写入

function request(options) {
  return new Promise((resolve, reject) => {
    wx.request({
      ...options,
      url: options.url.startsWith('http') ? options.url : BASE_URL + options.url,
      header: Object.assign(
        { '{鉴权 header 字段名}': _token },  // 按主包实际方式替换
        options.header
      ),
      success(res) {
        res.statusCode >= 200 && res.statusCode < 300
          ? resolve(res.data)
          : reject(new Error(`HTTP ${res.statusCode}`))
      },
      fail: reject
    })
  })
}
```

### 1.4.1 按需：登录鉴权（接口需要登录态时才需要）

> **何时需要**：若主包中该业务接口的 `wx.request` 携带了 token / session / cookie 等鉴权信息，则分包必须实现 `ensureLogin()`，并在每个需要鉴权的原子接口入口处 `await ensureLogin()`。

**实现规则**（完全以主包登录逻辑为准，不要套固定写法）：

- 分包**不依赖 storage 中的登录态**，每次冷启动都重新走一遍登录流程
- 登录流程与主包完全相同（`wx.login` 换 token），从主包源码中提取接口路径、参数、返回字段后在分包内还原
- 登录成功后将 token 保存到**模块级变量**（如 `let _token = ''`），供同一进程内的后续请求复用；不写 storage
- 需防并发重复登录（多个接口同时调用 `ensureLogin` 时只发起一次登录请求）
- 关键节点打 `[agent]` 前缀日志

> **使用方式**：在需要鉴权的原子接口文件入口处 `await ensureLogin()` 后再发起业务请求。

### 1.5 按需：JSAPI 封装（仅白名单内）

按实际接口自行封装，参考主包实现。常见示例：`wx.getLocation` / `wx.getFuzzyLocation` / `wx.openLocation` / `wx.chooseLocation` / `wx.requestPayment` / `wx.requestVirtualPayment` / `wx.openBusinessView`（仅 `wxpayScoreUse`/`wxpayScoreEnable`）/ `wx.login` / `wx.checkSession` / `wx.authorize` / `wx.shareAppMessage` / `wx.getPhoneNumber` / `wx.getRealtimePhoneNumber` / `wx.chooseMedia` / `wx.chooseMessageFile` / `wx.startFacialRecognitionVerify` / `wx.requestSubscribeMessage` / `wx.cloud.database`。完整白名单见 `SKILL.md` 的"硬性约束 C"节。不要模板化复制——形式由主包实现决定。

### 1.6 按需：接口间数据传递

接口间数据传递有两种方式，**由业务逻辑决定用哪种，不要默认引入 storage 传递**：

- **直接通过 `inputSchema` 参数传递**：下游接口在 `mcp.json` 的 `inputSchema` 中声明所需字段，由 Agent 从上游 `structuredContent` 里提取后传入，分包内无需写任何 storage 代码——这是优先选项。
- **通过 `wx.setStorageSync` 传递**：仅当下游接口无法在 `inputSchema` 中描述依赖（例如需要静默传递大量中间态）时使用。key 命名格式 `skills_{skillName}_{dataName}`。

```javascript
// 仅在确认需要 storage 传递时才加入 utils/util.js
function setStepContext(key, value) { wx.setStorageSync(key, value) }
function getStepContext(key, defaultValue) { return wx.getStorageSync(key) || defaultValue }
function removeStepContext(key) { wx.removeStorageSync(key) }
```

---

## 二、原子接口模板

每个原子接口文件遵循以下骨架，内部逻辑完全由主包对应业务决定，不要套固定范式。

```javascript
// apis/{apiName}.js
const { errorResult, successResult } = require('../utils/util')
// 按需追加其它 utils 导入，如 require('../utils/request')

async function {apiName}(params = {}) {
  console.info('[agent] {apiName} 入口, params=', JSON.stringify(params))
  try {
    // 1. 参数校验（仅校验真正必须的字段）
    // 2. 执行业务逻辑（网络请求 / JSAPI / storage 读写，完全对照主包）
    // 3. 整理返回值，返回 successResult
    return successResult('描述结果的一句话', { /* structuredContent */ })
  } catch (err) {
    console.error('[agent] {apiName} 出错:', err.message)
    return errorResult(`操作失败: ${err.message}`)
  }
}

module.exports = {apiName}
```

> **生成原则**：
> - 业务逻辑完全以主包为准，不要根据模板臆造字段名、接口路径或 storage key。
> - 只校验真正影响业务的必填参数，不要过度防御。
> - 有需要传递数据给下游的，先考虑 `outputSchema` + Agent 传参；确实需要 storage 传递时再用。

---

## 三、index.js 注册模板

```javascript
// skills/{skillName}/index.js

// 按 mcp.json 中 apis[].name 一一注册，三者必须完全一致：
// require 导入名 = registerAPI 第一参数 = mcp.json name
const {apiName1} = require('./apis/{apiName1}')
const {apiName2} = require('./apis/{apiName2}')

wx.modelContext.registerAPI('{apiName1}', {apiName1})
wx.modelContext.registerAPI('{apiName2}', {apiName2})
```

---

## 四、mcp.json 模板

```json
{
  "apis": [
    {
      "name": "{apiName}",
      "description": "{完整描述接口行为，含内部操作与前置依赖}",
      "_meta": { "ui": { "componentPath": "components/{componentName}/index" } },
      "inputSchema": {
        "$schema": "http://json-schema.org/draft-07/schema#",
        "type": "object",
        "properties": {
          "{param}": { "type": "string", "description": "{参数含义}" }
        },
        "required": ["{param}"],
        "additionalProperties": false
      },
      "outputSchema": {
        "$schema": "http://json-schema.org/draft-07/schema#",
        "type": "object",
        "properties": {},
        "additionalProperties": false
      }
    }
  ]
}
```

> `components[]` 段（含 `relatedPage` / 网络能力）见 `SKILL.md` C.3；`components[].path` 必须与对应接口的 `_meta.ui.componentPath` 字符串完全相等。

---

## 五、SKILL.md 模板

```markdown
# {技能名称}

## 功能概述
{1-2 句话描述覆盖的业务场景}

## 原子接口说明
### {apiName}
{描述该接口做了什么，内部串联了哪些操作，前置依赖是什么}

## storage key 清单（仅当接口间通过 storage 传递数据时才需要此节）
| Key | 写入方 | 读取方 | 数据结构 |
|-----|--------|--------|---------|
| `skills_{skillName}_{dataName}` | `apiA` | `apiB` | `{ ... }` |
```

---

## 六、app.json + project.config.json 配置

```json
{
  "lazyCodeLoading": "requiredComponents",
  "agent": {
    "skills": [{ "name": "...", "description": "...", "path": "skills/..." }]
  },
  "subPackages": [{
    "root": "skills",
    "independent": true,
    "pages": []
  }]
}
```

> ⚠️ **`lazyCodeLoading` 由开发者在使用 skill 前自行添加，generate 不要写入此字段**（只用于展示完整目标形态）。阶段 1 扫描时若 `app.json` 顶层缺该字段，按阻断规则 B 终止流程并提示用户去补；不要"代为补全"或"忽略继续"。本次 generate 的写入范围只有 `agent` 和 `subPackages` 两块。

> **多 skill 共用一个独立分包**：`subPackages` 里 `root: "skills"` 指**外层目录**，多个 skill（`skills/foo/`、`skills/bar/`）整体作为**同一个**独立分包。新增 skill 时只在 `agent.skills[]` 数组里追加一项 `{ name, description, path: "skills/<新>" }`，**不要**为每个 skill 再加一条 `subPackages` 条目。

`project.config.json` 确保 `packOptions.include` 含 `{ "type": "folder", "value": "skills" }`。
