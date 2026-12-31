# 用户设置中心与全局侧边栏 设计文档

- 日期：2026-07-03
- 状态：已通过设计评审，待实现
- 范围：前端（mc-frontend）+ 后端（mc-gateway / mc-agent / mc-storage）

## 1. 背景与目标

当前产品无用户头像、无侧边栏，顶部 header 仅有文字用户名 + "退出"按钮。运行时偏好（主题、通知开关）无处存放；Agent 系统提示词、默认模型、温度、最大轮次等全局参数散落在 `application.properties` 与 classpath 文件，无法在线编辑。

目标（参考千问等主流 Agent 产品）：

1. 全局左侧边栏（合并排障页原有会话历史侧边栏），底部左下角头像 → `el-dropdown` 菜单（账号信息 / 设置 / 退出登录）。
2. 设置抽屉（el-drawer + el-tabs），包含五个 Tab：
   - 通用设置：通知开关（一期仅持久化，UI 标注"即将推出"）
   - 账号信息：只读展示 SSO 返回的运营人员信息
   - 主题：浅色/深色切换
   - 系统设置：Agent 系统提示词（Markdown）编辑、默认模型选择、温度/最大轮次/查询超时
3. 新增 `mc_user_preference`（per-operator）与 `mc_system_setting`（全局）两套存储；系统设置改动写 `mc_setting_audit` 审计流水。

## 2. 关键决策汇总

| 决策点 | 结论 |
|---|---|
| 头像菜单位置 | 全局左侧边栏底部（千问风格） |
| 会话历史侧边栏 | 与全局侧边栏合并为单一侧边栏（TroubleshootView 内部 `<aside>` 移除） |
| 通知通道 | 一期只存开关，不建推送通道；UI 标"即将推出" |
| 系统设置内容 | 提示词编辑 + 默认模型 + 温度 + 最大轮次 + 查询超时 |
| 系统设置权限 | 所有运营可改 + 审计留痕（无角色体系） |
| 主题粒度 | 仅浅色/深色 |
| 账号信息 | 只读展示 |
| 提示词覆盖冲突 | `PromptTemplate` 加 `customized` 标志，Initializer 命中 `customized=true` 跳过覆盖 |

## 3. 存储架构

四张集合，职责分离（per-user 与 global 不混集，权限边界天然清晰）：

### 3.1 `mc_user_preference`（新建）

per-operator 偏好，以 `operatorId` 为键。

```java
@Document("mc_user_preference")
public class UserPreference {
    @Id private String id;                 // = operatorId
    @Indexed(unique = true) private String operatorId;
    private String themeMode;              // "light" | "dark"，默认 "light"
    private Boolean notificationEnabled;   // 默认 false（一期无通道，仅存）
    private Instant updatedAt;
}
```

### 3.2 `mc_system_setting`（新建）

全局单文档，`id` 固定为 `"global"`。

```java
@Document("mc_system_setting")
public class SystemSetting {
    @Id private String id;                 // 固定 "global"
    private String defaultModel;           // "providerCode:modelName"，缺失退回 properties
    private Double temperature;            // 可空，空=走供应商默认
    private Integer maxLoopRounds;         // 缺省 8
    private Integer queryTimeoutSec;       // ParallelQueryDispatcher 超时，缺省 30
    private Instant updatedAt;
    private String updatedBy;              // operatorId
}
```

### 3.3 `mc_prompt_template`（复用，扩展）

新增 `customized` 字段：

```java
private Boolean customized;   // 默认 false；UI 编辑保存后置 true
```

### 3.4 `mc_setting_audit`（新建）

系统设置/提示词每次变更写一条，只增不删：

```java
@Document("mc_setting_audit")
public class SettingAudit {
    @Id private String id;
    private String scope;        // "system_setting" | "prompt"
    private String key;          // "defaultModel" / "temperature" / "master_system_default" 等
    private String before;       // JSON 序列化的旧值（截断 4000）
    private String after;        // JSON 序列化的新值（截断 4000）
    private String operatorId;
    private String operatorName;
    private Instant at;
}
```

## 4. 后端改造

### 4.1 SystemSettingService（新建，mc-agent 或 mc-config）

- `get()`：读 `mc_system_setting` id=global，缺字段退回 `@Value`/properties 默认。
- `save(SystemSetting, operatorId, operatorName)`：写库 + 写审计。
- AgentAutoConfiguration 的 `createReActAgent`/`openAiCompatible` 改为从 `SystemSettingService` 取 `defaultModel/temperature/maxLoopRounds`，而非直接 `@Value`。
- `ParallelQueryDispatcher` 的 30s 超时改为从 `SystemSettingService` 取 `queryTimeoutSec`。
- providers（api-key/base-url/模型清单）仍留 `application.properties`，不进 UI（涉密）。

### 4.2 PromptTemplateInitializer 改造

`PromptTemplate` 加 `customized` 字段后，Initializer 逻辑：

- 文档不存在 → 从 classpath `prompts/master_system_prompt.txt` 灌入，`customized=false`。
- 文档存在且 `customized=false` → 仍按 classpath 覆盖（让代码升级时新提示词能下发，直到有人手动改）。
- 文档存在且 `customized=true` → **跳过**，保留运行时编辑。

符合 K8s 原则：Mongo 是运行时真相源，classpath 仅作首装种子与重置锚点。

### 4.3 REST API

```
# 用户偏好（本人，按 operatorId 隔离）
GET   /api/user/preferences          → UserPreference（缺失返回默认 light/false，不自动建文档）
PUT   /api/user/preferences          → 更新 themeMode/notificationEnabled

# 账号信息（复用）
GET   /api/auth/me                   → 已有

# 系统设置（全局，审计）
GET   /api/system/settings           → SystemSetting + 可选模型清单（providers[].models）
PUT   /api/system/settings           → 更新 defaultModel/temperature/maxLoopRounds/queryTimeoutSec
GET   /api/system/prompt             → { content, customized }
PUT   /api/system/prompt             → 更新 content（置 customized=true）
POST  /api/system/prompt/reset       → customized=false + 重灌 classpath
```

- `PUT` 接口经 `CurrentUserResolver` 取 `operatorId/operatorName`，写 `mc_setting_audit`，返回新值。
- `GET /api/system/settings` 的可选模型清单从 `ModelProviderProperties` 构造 `{code, name, models[]}` 列表，供前端下拉。
- 系统设置 PUT 做字段级 before/after 对比，仅变更字段写审计。

## 5. 前端改造

### 5.1 布局重构

`App.vue` 改为左 sidebar + 右 main 的 flex 布局，取消 `isFullscreen` 跳过 header 逻辑（所有页面共享 sidebar）。

```
App.vue
└─ AppSidebar.vue（新建）
     ├─ 顶部：logo + 导航（排障问答/历史记录/故障库/配置管理/插件管理/审计日志）
     ├─ 中部：会话历史列表（从 TroubleshootView 迁入；/troubleshoot 下高亮，其他页折叠）
     └─ 底部：UserAvatar.vue
            └─ el-dropdown（头像 + 姓名 ▾）
                 ├─ 账号信息（开设置抽屉"账号信息" Tab）
                 ├─ 设置（开设置抽屉"通用设置" Tab）
                 └─ 退出登录（原 handleLogout）
```

### 5.2 TroubleshootView 改造

移除自身 `<aside class="sidebar">`（现 555-646 行）及会话历史相关状态/方法，迁入 `AppSidebar`。TroubleshootView 只保留右侧聊天区与 SSE 逻辑。会话历史的状态（`activeHistId`、`loadingId` 竞态保护、`restore()`/`openHist()`）抽到 `composables/useChatSessions.ts`，由 `AppSidebar` 消费，保持竞态保护逻辑不变。

### 5.3 SettingsDrawer.vue（新建）

`el-drawer`（右侧，~640px，参考 ConfigView.vue 的 drawer+tabs 用法）+ `el-tabs`：

| Tab | 内容 |
|---|---|
| 通用设置 | 通知开关 `el-switch`（开关启用、持久化到 user_preference；旁边标注"推送通道即将推出"） |
| 账号信息 | 只读展示 `/auth/me`：头像、姓名、realName、id、绑定商场列表 |
| 主题 | 浅色/深色 `el-radio`，切换即时生效（调 `stores/theme.ts`） |
| 系统设置 | ① 提示词 Markdown 编辑器（`<el-input type="textarea">` + marked 预览切换）<br>② 默认模型 `el-select`（选项来自 `GET /api/system/settings` 的 providers）<br>③ 温度 `el-slider`（0-2，步进 0.1，可清空）<br>④ 最大轮次 `el-input-number`<br>⑤ 查询超时 `el-input-number`<br>底部"保存"统一提交 `PUT /api/system/settings`；提示词单独"保存提示词"/"恢复默认" |

### 5.4 stores/theme.ts（新建）

- 状态：`mode: 'light' | 'dark'`。
- `apply(mode)`：`document.documentElement.classList.toggle('dark', mode==='dark')` + 写 `localStorage('mc_theme')`。
- 初始化：先读 `localStorage` 即时 apply（避免闪烁），登录后从 `/api/user/preferences` 校准并覆盖 localStorage。
- `toggle()`：切换并 `PUT /api/user/preferences`。

### 5.5 深色样式适配

- `main.ts` 引入 `element-plus/theme-chalk/dark/css-vars.css`。
- `App.vue` 及各 view 现有硬编码色值（`#fff/#f6f8fa/#1f2328` 等）改为 CSS 变量（`var(--el-bg-color)`/`var(--el-bg-color-page)`/`var(--el-text-color-primary)` 等），确保深色下协调。

### 5.6 前端 api 封装（api/index.ts 增补）

```ts
fetchUserPreferences / updateUserPreferences
fetchSystemSettings  / updateSystemSettings
fetchSystemPrompt    / updateSystemPrompt / resetSystemPrompt
```

## 6. 数据流

### 6.1 主题切换

`用户切深色 → theme.toggle() → apply('dark') 即时切 DOM → PUT /api/user/preferences → 后端写 mc_user_preference → 前端确认`。离线/后端不可用时仍以 localStorage 生效。

### 6.2 系统设置变更

`用户改温度+轮次 → 保存 → PUT /api/system/settings → SystemSettingService.save() 写 mc_system_setting + 写 mc_setting_audit → 返回新值 → 下次 createReActAgent 即生效（无需重启）`。

### 6.3 提示词变更

`用户编辑 content → 保存提示词 → PUT /api/system/prompt → 写 mc_prompt_template(customized=true) + 审计 → 下次 Agent 调用 PromptMiddleware.onSystemPrompt 即取新值`。`恢复默认 → POST /reset → customized=false + 重灌 classpath → 下次调用回退默认`。

## 7. 错误处理

- `GET /api/user/preferences` 缺文档：返回默认 `{themeMode:'light', notificationEnabled:false}`，不自动建文档（首次 PUT 时 upsert）。
- `GET /api/system/settings` 缺文档：返回 properties 默认值 + providers 模型清单。
- `PUT` 接口参数校验失败：400 + 错误信息。
- 提示词保存失败：前端 `el-message` 提示，不更新本地编辑器内容。
- 系统设置保存失败：前端回滚表单到旧值。
- 主题切换后端写失败：前端已 apply，提示"已切换，偏好同步失败，下次登录重试"，不回滚 DOM（用户体验优先）。

## 8. 测试

### 8.1 后端

- `SystemSettingService`：缺省回退 properties、读写、字段级 before/after diff。
- `PromptTemplateInitializer`：`customized=true` 跳过覆盖、`false` 覆盖、文档不存在灌入。
- API 集成测：偏好按 operatorId 隔离（A 改不影响 B）、系统设置 PUT 写审计、prompt reset 恢复 classpath、未登录 401。

### 8.2 前端

- `theme.toggle()` 切 `html.dark` + localStorage 持久化 + API 同步。
- `AppSidebar` 在各路由下导航高亮、会话历史仅在 troubleshoot 相关路由展示。
- `SettingsDrawer` 各 Tab 表单提交、提示词保存/恢复默认、模型下拉选项来源。
- `TroubleshootView` 移除 sidebar 后聊天区全宽布局正常、SSE 流式不受影响。

## 9. 不在本次范围

- 真实通知推送通道（用户级长连 SSE + `mc_notification` 表 + 推送服务）——后续单独立项。
- 主题色预设/自定义主色——仅浅色/深色。
- 账号信息可编辑字段——只读。
- per-user 默认模型覆盖——默认模型是全局设置。
- 角色权限体系——系统设置所有人可改，仅靠审计留痕。

## 10. 风险与对策

| 风险 | 对策 |
|---|---|
| TroubleshootView 会话历史迁移引入回归 | 抽 `useChatSessions.ts` composable 保持 `loadingId` 竞态保护逻辑不变；迁移后手测排障全流程 |
| 提示词被误改成空/乱内容影响所有排障 | 保存前校验非空 + 长度下限；提供"恢复默认"；审计可追溯 |
| 深色样式遗漏硬编码色值 | grep `#` 色值逐一改 CSS 变量；切换模式逐页核对 |
| `mc_system_setting` 与 properties 默认值漂移 | `SystemSettingService.get()` 始终以 properties 为兜底，Mongo 仅覆盖非空字段 |
