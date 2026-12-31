# 开发提示词：将 cdp/mp.msg 合并进 mall 版 mp.msg 项目

## 一、背景与目标
- **主项目（保留）**：`/Users/daiqi/Desktop/projects/mp.msg`（mall 版，独立部署，`publicPath: /a/msg2/`）。
- **待合并项目**：`/Users/daiqi/Desktop/projects/cdp/mp.msg`（cdp 版，原为 micro-app 微前端子应用）。
- **最终形态**：单一 mall 项目同时承载 mall 页面与 cdp 页面。页面内容完全相同，仅路由前缀、依赖组件、请求头、层级参数不同。**合并后不再使用微前端**（micro-app / 基座全部移除）。

## 二、总体策略
两套页面代码几乎一致，差异只在「路由前缀」「引用的组件包」「请求头」「层级参数」。因此**不复制整套 views**，而是：
1. cdp 页面路由挂载到 `/a/msg2/cdp/` 前缀下，后续子路径与 mall 保持一致。
2. cdp 页面复用 mall 现有 views，但引用 cdp 专用组件版本（避免与 mall 组件冲突）。
3. 若同一 view 需同时服务 mall 与 cdp 且组件引用不同，采用「按路由/环境区分组件来源」的方案（见第五节）。

## 三、依赖调整（package.json）
在 mall 项目 `mp.msg/package.json` 的 dependencies 中：
- **保留不变**：`"mp.msg": "^1.5.4"`（mall 页面继续使用）、`"@mcmidend/mp-msg"`、`mp.layout` 现有版本、mall 现用 `mp.sys`。
- **新增 cdp 专用组件**（与现有名称不冲突）：
  - `"mp.msg.cdp": "1.6.2"` —— cdp 页面使用的 msg 组件。
  - `"@mcmidend/mp-msgsend": "^3.0.1-cdp01"` —— cdp 消息发送组件。
  - `"mp.sys.cdp": "1.1.4-cdp2.3"` —— cdp 页面使用的 sys 组件。
- **移除**：`@micro-zoe/micro-app`（合并后不需要微前端）。
- 安装后执行 `npm install` 校验。

## 四、路由改造
### 4.1 新增 cdp 路由模块
- 复制 cdp 的 `router/modules/*.js`（auth/configure/aioutcall/custom）为 mall 项目的 cdp 路由模块，**路径前缀统一改为 `/a/msg2/cdp/...`**。
  - 例：cdp 的 `/customgroup/list` → `/a/msg2/cdp/customgroup/list`；`/configure/...` → `/a/msg2/cdp/configure/...`。
- 建议命名：`router/modules/cdp/configure.js`、`cdp/custom.js` 等，或在文件内加 cdp 前缀，**route name 需与 mall 版区分**（如加 `Cdp` 前缀），避免 name 重复冲突。
- 在 `router/index.js` 的 `constantRoutes` 中追加 cdp 路由，并保留 mall 原有路由；同时保留 mall 的根路由 `/a/msg2`（cdp 版 router 里的 `base: /a/console/msg-cdp/` 要删除）。

### 4.2 路由参数兼容（mallID / projectID）
- mall 项目层级由 URL query `mallID` 控制；cdp 页面可能传 `mallID` 或 `projectID`，**需兼容两者**。
- 在 `src/permission.js` 的 `router.beforeEach` 中：
  - 读取 `to.query.mallID` 与 `to.query.projectID`，取任一存在者作为层级 id。
  - cdp 路由（`to.path` 以 `/a/msg2/cdp/` 开头，或通过 `to.meta.cdp: true` 标记）走 cdp 分支。
  - 将 `projectID` 传入需要的 store/接口逻辑。
- 建议给 cdp 路由 meta 增加 `cdp: true` 标记，便于全局判断当前是否 cdp 页面。

## 五、组件引用改造（核心冲突点）
mall 与 cdp 页面对应的 view 引用不同组件包：

| 用途 | mall 页面引用 | cdp 页面应引用 |
|------|--------------|----------------|
| msg 组件 | `@mcmidend/mp-msg`、`@mcmidend/mp-msg/src/...` | `mp.msg.cdp`、`mp.msg.cdp/src/...` |
| msgsend 组件 | `@mcmidend/mp-msgsend` | `@mcmidend/mp-msgsend`（cdp 版，同名不同版本，由 package.json 版本决定） |
| sys 组件 | mall 现用 `mp.sys` | `mp.sys.cdp` |

> 注意：cdp 原项目里引用的是 `mp.msg`（无 @mcmidend 前缀），合并后 cdp 页面须改为引用 `mp.msg.cdp`；涉及文件（参考 cdp 源）：`views/configure/massdetail.vue`、`configure/add.vue`、`custom/customTpl.vue`、`custom/customMomentTpl.vue`、`configure/msgsenddetails.vue` 等。

### 实现方案（二选一，推荐方案 A）
- **方案 A（推荐）：cdp 页面独立目录**。在 `src/views/cdp/` 下放置 cdp 专用页面（可从 cdp 项目复制对应 view），内部改为引用 `mp.msg.cdp`、`mp.sys.cdp`、cdp 版 `@mcmidend/mp-msgsend`，请求走 cdp 请求实例。cdp 路由指向 `@/views/cdp/...`。mall views 完全不动，隔离清晰、风险最低。
- **方案 B：同一 view 内动态区分**。在页面中根据当前路由是否为 cdp（`this.$route.meta.cdp` 或路径判断）动态决定组件来源。因 import 是静态的，实现较复杂（需条件注册 component / 动态 import），仅在强制单份代码时采用。

## 六、请求头改造（Project-Type: cdp）
- cdp 页面调用的接口请求头需追加 `"Project-Type": "cdp"`，参考实现：[`request_fn.js`](components/mp.msg/src/utils/request_fn.js:9)。
- 实施建议：
  - cdp 页面使用**独立的 axios 实例**（在 `src/utils/` 下新增 `request_cdp.js`），默认 headers 含 `{ "Content-Type": "application/json", "Project-Type": "cdp" }`，其余拦截器逻辑与 mall 现有 request 保持一致。
  - mall 页面继续用现有 request 实例，**不加** `Project-Type`。
  - cdp 组件（`mp.msg.cdp` 等）内部若自带请求实例并已带该头，则页面无需额外处理；否则在页面/接口层注入。

## 七、移除微前端相关（全部清理）
以 cdp 项目为参照，合并进 mall 时**不要引入**以下 cdp 特有的微前端代码：
- `src/main.js`：不引入 `@micro-zoe/micro-app`，不使用 `window.mount/unmount`、`dataListener`、`__MICRO_APP_ENVIRONMENT__`。mall 现有 main.js 的直接挂载方式保持不变。
- `src/permission.js`：删除 `to.query.redirecturl` 基座重定向、`afterEach` 中 `window.microApp?.dispatch(...)`（updateRoute）等基座通信逻辑。
- `src/layout/index.vue`：cdp 版是纯 `<router-view>`（依赖基座布局）。合并后 cdp 页面须使用 mall 的 `LayComponent` 布局（`menuidentify` 按需设置），不能是裸 router-view。
- 删除 cdp 的 `router` `base: /a/console/msg-cdp/`、`vue.config.js` 里的 CORS headers 等基座相关配置。
- 不合并 cdp 的 `public/web.config`（除非部署需要），`publicPath` 统一用 mall 的 `/a/msg2/`。

## 八、样式与其他
- cdp 独有的 `src/styles/element-ui.scss`（el 组件皮肤覆盖）：确认是否为 cdp 页面必需。若必需，评估其对 mall 页面的全局影响——建议改为 scoped 或限定在 cdp 页面容器 class 下引入，避免污染 mall 页面样式。
- `.env` 差异：mall 版变量更全（含 `@pic`、options 等），保持 mall 现有环境变量；cdp 精简变量按需补充。

## 九、验收清单
1. `npm install` 成功，`mp.msg.cdp@1.6.2`、`mp.sys.cdp@1.1.4-cdp2.3`、`@mcmidend/mp-msgsend@^3.0.1-cdp01` 安装到位；`@micro-zoe/micro-app` 已移除。
2. mall 原有页面（`/a/msg2/...`）功能、组件、样式、请求均无变化。
3. cdp 页面（`/a/msg2/cdp/...`）可正常访问，使用 cdp 版组件，接口请求头含 `Project-Type: cdp`。
4. 路由参数 `mallID` 与 `projectID` 均可正确驱动 cdp 页面层级。
5. 全局搜索无 `micro-app` / `microApp` / `__MICRO_APP` / `redirecturl`(基座) / `base: /a/console/msg-cdp` 残留。
6. cdp 与 mall 路由 name 无重复冲突。

## 十、执行顺序建议
1. 改 `package.json` 依赖并 `npm install`。
2. 新增 cdp 请求实例 `utils/request_cdp.js`。
3. 建立 cdp 页面目录 `views/cdp/`（方案 A），改组件引用与请求实例。
4. 新增cdp 路由模块（前缀 `/a/msg2/cdp/`、name 加 Cdp 前缀、meta.cdp=true），挂到 `router/index.js`。
5. 改 `permission.js` 兼容 `projectID`、区分 cdp 分支。
6. 处理样式隔离。
7. 全量自检微前端残留 + 按验收清单联调。