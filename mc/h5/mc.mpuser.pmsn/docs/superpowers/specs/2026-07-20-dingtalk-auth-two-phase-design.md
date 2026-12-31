# 钉钉免登两段式改造设计

- 日期：2026-07-20
- 涉及文件：`src/views/dingtalk/auth.vue`（唯一）
- 路由：`/dingtalauth?corpid=...`（已在 `src/permission.js` 白名单，无需 token 即可访问）

## 1. 背景与目标

当前 [auth.vue](src/views/dingtalk/auth.vue) 的免登流程只在「钉钉 webview 内」工作：读 `corpId` → `dd.ready` → `dd.requestAuthCode` 拿 `code` → `window.location.href` 跳转后端登录接口 `/api/passport/app/authcheck/senghuodingding?code=...&corpId=...`，由后端写 cookie 并重定向。

问题：后端登录跳转链在钉钉 webview 内执行时表现不稳定（webview 对 cookie/重定向链的处理与系统浏览器有差异）。

目标：把后端登录跳转放到**外部系统浏览器**里执行。整体改为两段式流程，`code` 作为连接两段的桥梁：

- **阶段一（钉钉 webview 内）**：`requestAuthCode` 拿到 `code` → 用 `dd.openLink` 以「当前页 URL + code」打开外部浏览器。
- **阶段二（外部浏览器，非钉钉）**：从 URL 读 `code` 和 `corpId` → 跳转后端登录接口（与现在 `realLogin` 一致）。

## 2. 环境检测方案

采用 **UA 分流 + 阶段一内部 dd.ready 兜底** 的两层设计：

```js
const isDingTalk = /DingTalk/i.test(navigator.userAgent);
```

- **UA 判断**：钉钉客户端（手机版与 PC 版）webview 的 UA 一定包含 `DingTalk`；而 `dd.openLink` 打开的外部系统浏览器 UA 绝不包含 `DingTalk`。这正好是「阶段一 / 阶段二」的分界线。同步执行、无回调、无超时、不会卡死。
- **阶段一内部**：进入钉钉分支后，调 `requestAuthCode` 前仍 `await dd.ready`，并用 `dd.error` 兜底报错，确保 jsapi 就绪。
- 两层各司其职：UA 决定走哪条路；`dd.ready` 确保钉钉这条路 jsapi 就绪。

不采用「纯 dd.ready/dd.error + 超时」方案的原因：在真正的非钉钉浏览器里 `dd.ready` 可能永不触发、`dd.error` 也未必可靠触发，需要超时兜底且仍不保险；UA 同步判断规避了这一问题。

## 3. 流程设计

### 入口 `login()`

1. 解析 URL：`corpId` = `corpid` 参数，`code` = `code` 参数。
2. `if (isDingTalk)` → 走阶段一 `loginInDingTalk(corpId)`。
3. `else` → 走阶段二 `loginInExternalBrowser(code, corpId)`。

### 阶段一 `loginInDingTalk(corpId)`

1. 校验：`corpId` 缺失 → `error = "缺少企业ID(corpId)"`，`loading = false`，return。
2. `await dd.ready`（保留现有 try-catch 包装）；`dd.error` → `error = "钉钉初始化失败，请确保在钉钉环境中打开"`，`loading = false`，return。
3. `dd.requestAuthCode({ corpId, clientId: "dingfju0pcpjcuxyof6y", onSuccess, onFail })` → 拿到 `code`；`onFail` → `error = "获取授权码失败"`，`loading = false`，return。
4. 构造 `openUrl`：以 `window.location.href` 为基础，追加 `code` 参数（`corpId` 已在 URL 中，自动保留）。用 `URL`/`URLSearchParams` 处理，避免重复参数与转义问题。
5. `dd.openLink({ url: openUrl, success() {}, fail() {}, complete() {} })`。
   - `success` / `complete`：保持 loading 态（页面即将被外部浏览器接管，无需切到成功态）。
   - `fail`：`error = "打开外部浏览器失败"`，`loading = false`。

### 阶段二 `loginInExternalBrowser(code, corpId)`

1. 校验：`code` 缺失 → `error = "缺少授权码(code)"`，`loading = false`，return。
2. 校验：`corpId` 缺失 → `error = "缺少企业ID(corpId)"`，`loading = false`，return。
3. `window.location.href = /api/passport/app/authcheck/senghuodingding?code=${encodeURIComponent(code)}&corpId=${encodeURIComponent(corpId)}`（与现有 `realLogin` 一致，仅补 `encodeURIComponent`）。

### 其它

- `retry()` 保持不变（重置 `loading`/`error`，500ms 后重调 `login()`）。
- 模板（loading / error+重试 / success）保持不变。
- 成功「登录成功」分支当前实际不可达（阶段二先 `window.location.href` 跳转），不在本次范围内，保持原样。
- `clientId = "dingfju0pcpjcuxyof6y"` 保持硬编码。

## 4. 错误处理

| 场景 | 处理 |
|---|---|
| 钉钉内但 `corpId` 缺失 | `error = "缺少企业ID(corpId)"`，显示重试 |
| 钉钉内 `dd.error` 触发 | `error = "钉钉初始化失败，请确保在钉钉环境中打开"`，显示重试 |
| 钉钉内 `requestAuthCode` onFail | `error = "获取授权码失败"`，显示重试 |
| 钉钉内 `dd.openLink` fail | `error = "打开外部浏览器失败"`，显示重试 |
| 外部浏览器但 `code` 缺失 | `error = "缺少授权码(code)"`，显示重试 |
| 外部浏览器但 `corpId` 缺失 | `error = "缺少企业ID(corpId)"`，显示重试 |

所有错误统一走 `this.error = msg; this.loading = false;`，模板已有重试按钮。

## 5. 不在本次范围

- 修正路由路径 typo `/dingtalauth`（缺 'k'）—— 涉及 router、permission 白名单、外部链接，影响面大，单独处理。
- 成功态文案与可达性优化。
- 后端接口逻辑、cookie 写入策略。

## 6. 测试要点

- 钉钉内访问 `/dingtalauth?corpid=dingxxx`：应调 `requestAuthCode` 拿 code 后 `openLink` 打开 `...&code=...` 的外部浏览器。
- 外部浏览器访问 `/dingtalauth?corpid=dingxxx&code=abc`：应直接跳转后端登录接口。
- 外部浏览器访问 `/dingtalauth?corpid=dingxxx`（无 code）：显示「缺少授权码(code)」+ 重试。
- 钉钉内访问 `/dingtalauth`（无 corpid）：显示「缺少企业ID(corpId)」+ 重试。
- `code` / `corpId` 含特殊字符：经 `encodeURIComponent` 正确拼入 URL。
