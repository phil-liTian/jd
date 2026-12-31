# 菜单架构说明

> 本文档是 template-crm 项目的菜单架构基线，描述「菜单外壳来源 + 事件契约 + mp-layout 边界」。
> 文档定位：架构基线（`frontend-architecture.md` §4）管"路由生成方式 + meta 字段规划"，本文档管"菜单外壳从哪来、怎么响应、边界在哪"。两文档互补，菜单相关冲突以本文档为准。
> 标注约定同架构基线：`[基线]` 当前必须遵守；`[延伸]` 后续按需展开；`[不实现]` 当前架构模式下不落地，规划项见 §7 迁移路径。

---

## 0. 设计原则

1. **菜单外壳外包**：本仓库不渲染菜单 UI，由外部 `mp-layout` Web Component 承担侧边栏 / 顶栏 / 菜单项渲染。
2. **文件路由**：路由表由 `unplugin-vue-router` 扫 `src/views/*.vue` 自动生成，与菜单结构解耦。
3. **事件桥接**：`mp-layout` 与 Vue 通过 `document` 自定义事件解耦，不直接 import 对方模块。
4. **单一职责**：本仓库只负责"路由表 + 点击响应 + 菜单数据落 store"，不负责菜单结构下发。
5. **后端驱动菜单结构**：菜单树 100% 后端下发，前端不写死、不配置、不参与菜单项排序。

---

## 1. 角色与边界 `[基线]`

### 1.1 mp-layout（菜单外壳）

- **来源**：`index.html:12` 注入 `<script src="<%= resUrl %>/mp/layout/index.js?v=<%= jsversion %>">`，`resUrl` / `jsversion` 由后端模板变量提供。
- **形态**：Web Component，`App.vue` 用 `<mp-layout :app-id="appId">` 包裹 `<RouterView>`。
- **职责**：
  1. 根据 `app-id` 从后端拉取菜单结构。
  2. 渲染侧边栏 / 顶栏 / 菜单项。
  3. 用户点击菜单项时 `emit` `submenu-click` 事件，`detail` 携带目标 `url`。
  4. 菜单加载完成后 `emit` `menu-loaded` 事件，`detail` 携带完整 `menuList`。

### 1.2 本仓库（路由 + 响应）

- **路由表**：`unplugin-vue-router` 扫 `src/views/*.vue` 自动生成，`src/router/index.ts` 装配。
- **点击响应**：`src/utils/mp-layout.ts` 监听 `submenu-click` → 匹配 `router.getRoutes()` → `router.push`。
- **菜单数据落 store**：监听 `menu-loaded` → `userStore.setMenu(menuList)`。
- **外壳开关**：`App.vue` 根据 `route.meta?.layout !== false` 决定是否用 `<mp-layout>` 包裹。

### 1.3 边界规则

- **禁止**新建 `src/components/layout/` 自渲染菜单（侧边栏 / 顶栏 / 菜单项均由 mp-layout 提供）。
- **禁止**在 `.vue` / `.ts` 文件 `import` mp-layout 内部模块——mp-layout 是 Web Component，只能用 `<mp-layout>` 标签消费。
- **禁止**把菜单结构写死在前端配置（菜单结构 100% 后端下发，见 §0 原则 5）。
- **禁止**业务代码直接监听 `submenu-click` / `menu-loaded` 事件——监听器统一在 `src/utils/mp-layout.ts` 注册（见 §3.3）。

---

## 2. mp-layout 接入 `[基线]`

### 2.1 脚本注入

`index.html:12` 在 `<head>` 注入 mp-layout 脚本，全局 `window` 上挂载 `mp-layout` 自定义元素。

```html
<script src="<%= resUrl %>/mp/layout/index.js?v=<%= jsversion %>"></script>
```

- `resUrl`：静态资源域名，由后端模板变量注入。
- `jsversion`：版本号，用于缓存失效。
- **禁止**把脚本地址硬编码到业务代码，统一走 `index.html` 模板变量。

### 2.2 组件使用

`src/App.vue` 用 `<mp-layout>` 包裹 `<RouterView>`，`withLayout` 由当前路由 `meta.layout` 控制：

```vue
<el-config-provider>
  <mp-layout v-if="withLayout" :app-id="appId">
    <RouterView />
  </mp-layout>
  <RouterView v-else />
</el-config-provider>
```

- `withLayout = route.meta?.layout !== false`：默认走 mp-layout 外壳。
- `meta.layout = false`：关闭外壳，裸渲染 `<RouterView>`（用于登录页 / 空白页等不需要菜单的页面）。
- `appId` 来自 `userStore.getAppId`，默认 `'5'`，生产环境由 `userStore.setAppId` 覆盖。

### 2.3 类型声明

`src/env.d.ts` 已声明 `mp-layout` Web Component：

```ts
declare module '@vue/runtime-dom' {
  interface IntrinsicElementAttributes {
    'mp-layout': { 'app-id'?: string; 'menu-identify'?: string };
  }
}
```

- 支持的 props：`app-id`（应用 ID）、`menu-identify`（当前页面对应的菜单 URL）。动态详情页通过路由 `meta.menuIdentify` 传入父级列表 URL，确保直接刷新时仍能恢复菜单外壳。
- 新增 mp-layout props 需在此扩展类型声明，并在本文档 §2.3 登记。

---

## 3. 事件契约 `[基线]`

### 3.1 submenu-click（mp-layout → Vue）

- **触发时机**：用户点击 mp-layout 渲染的菜单项。
- **detail 结构**：`{ url: string }`，`url` 为目标路径，可含 query string。
- **处理链路**（`src/utils/mp-layout.ts:13-35`）：
  1. `getAllRoutePaths()` 从 `router.getRoutes()` 取所有路由 `{ path, meta }`。
  2. 遍历匹配：`url.includes(item.path)`，取**第一个**匹配项。
  3. 解析 `url` 中 `?` 后的查询串为 `router` `query` 对象。
  4. `router.push({ path: item.path, query })`。
- **匹配失败**：`url` 不匹配任何路由时静默跳过，不报错。
- **约束**：`url` 匹配规则为 `includes`，要求路由 `path` 不能是其他路由 `path` 的子串，避免误匹配。

### 3.2 menu-loaded（mp-layout → Vue）

- **触发时机**：mp-layout 拉取菜单数据完成后。
- **detail 结构**：`{ menuList: unknown[] }`。
- **处理链路**（`src/utils/mp-layout.ts:38-45`）：
  1. 校验 `menuList` 非空。
  2. `userStore.setMenu(menuList)`。
- `[延伸]` 当前 `menuList` 仅存储未消费，后续可用于：
  - 权限校验：守卫中比对当前路由是否在 `menuList` 内。
  - 面包屑：根据 `menuList` 反查当前页面的菜单路径。
  - `menuList` DTO 类型待 mp-layout 侧契约稳定后在 `src/types/menu.ts` 补全。

### 3.3 契约约束

- **事件名固定**：`submenu-click` / `menu-loaded`，不允许在业务代码中自定义同类事件。
- **detail 字段固定**：`url` / `menuList`，新增字段需走 mp-layout 侧协商，并在本文档 §3.1 / §3.2 登记。
- **监听器集中**：所有 `submenu-click` / `menu-loaded` 监听器统一在 `src/utils/mp-layout.ts` 注册，**禁止**散落到 `.vue` 组件或其他 `.ts` 文件。
- **事件流向单向**：当前 mp-layout → Vue 单向，Vue 不向 mp-layout `dispatch` 事件；若需反向通信（如 Vue 主动刷新菜单），走 mp-layout 暴露的 API（待补，`[延伸]`）。

---

## 4. 路由表生成 `[基线]`

本节仅补菜单相关约束，路由生成完整规则见架构基线 §4.1。

### 4.1 definePage 字段约束

- **必填**：
  - `name`：全局唯一，用于路由匹配与 `router.push({ name })`。
  - `meta.title`：页面标题，已用于 `document.title`。
- **可选**：
  - `meta.layout = false`：关闭 mp-layout 外壳（见 §2.2）。
  - `meta.menuIdentify`：仅用于不在后端菜单中的动态详情页，值为对应父菜单 URL。
- **`[不实现]`**：
  - `meta.menuVisible` / `menuIcon` / `menuOrder` —— 菜单结构后端下发，前端 meta 不影响菜单展示。
  - `meta.hidden` —— 同上，菜单隐藏由后端 appId 配置决定。

### 4.2 页面与菜单的关系

- 页面是否出现在菜单里取决于**后端 appId 配置**，与前端路由表无直接绑定。
- 新增页面后：路由表自动生成 → 用户通过菜单点击或直链 URL 访问。
- 后端需在 appId 对应的菜单结构里配置该页面的 URL，否则不在菜单展示但仍可直链访问。

### 4.3 definePage 示例

```vue
<script setup lang="ts">
  definePage({
    name: 'CouponVerifyList',
    meta: {
      title: '券核销列表',
    },
  });
</script>
```

关闭外壳的页面（如登录页）：

```vue
<script setup lang="ts">
  definePage({
    name: 'Login',
    meta: {
      title: '登录',
      layout: false,
    },
  });
</script>
```

---

## 5. 状态 `[基线]`

`src/store/modules/user.ts` 存储菜单相关状态：

| 字段       | 类型        | 默认值 | 用途                               |
| ---------- | ----------- | ------ | ---------------------------------- |
| `appId`    | `string`    | `'5'`  | 当前应用 ID，传给 mp-layout 拉菜单 |
| `menuList` | `unknown[]` | `[]`   | mp-layout 下发的菜单数据           |

- `setMenu(menuList)`：写入 `menuList`，由 `menu-loaded` 事件触发。
- `setAppId(appId)`：覆盖默认 `appId`，应在应用启动期调用（如 `bootstrap` 阶段读 URL 参数或后端配置）。
- `getAppId` / `getMenuList`：getter，供组件 / 守卫读取。
- `[延伸]` `menuList` 类型当前为 `unknown[]`，待 mp-layout 契约稳定后补 DTO 类型到 `src/types/menu.ts`，并把 `unknown[]` 收窄为 `MenuItem[]`。
- **约束**：菜单状态只进 `userStore`，不散落到业务域 store；`menuList` 不做持久化（每次进入应用由 mp-layout 重新下发）。

---

## 6. 与架构基线 §4 的差异 `[基线]`

| 架构基线 §4 条目                    | 当前状态        | 说明                                                            |
| ----------------------------------- | --------------- | --------------------------------------------------------------- |
| §4.1 文件路由                       | `[基线]` 已落地 | `unplugin-vue-router` 扫 `src/views`                            |
| §4.1 静态路由扩展点                 | `[基线]` 已建   | `src/router/routes/index.ts` 空数组                             |
| §4.1 `routes/modules/*.ts` 手写模式 | `[基线]` 已废弃 | 不再使用                                                        |
| §4.2 `meta.title`                   | `[基线]` 已落地 | `definePage` 必填                                               |
| §4.2 `meta.layout`                  | `[基线]` 已落地 | 实际类型为 `false`（关闭 mp-layout），非架构基线描述的 `string` |
| §4.2 `meta.public` / `requiresAuth` | `[延伸]` 未落地 | 守卫未实现登录校验                                              |
| §4.2 `meta.hidden`                  | `[不实现]`      | mp-layout 模式下菜单隐藏由后端 appId 配置决定                   |
| §4.2 `meta.permission`              | `[延伸]` 未落地 | 按钮级权限待业务驱动                                            |
| §4.2 `meta.keepAlive`               | `[延伸]` 未落地 | —                                                               |
| §4.2 `meta.menuVisible`             | `[不实现]`      | 菜单结构后端下发，前端 meta 不影响展示                          |
| §4.3 守卫登录校验                   | `[延伸]` 未落地 | `guard/index.ts` 仅设 `document.title`                          |
| §4.3 守卫权限校验                   | `[延伸]` 未落地 | —                                                               |
| §4.3 守卫进度条                     | `[延伸]` 未落地 | —                                                               |
| §4.4 动态路由 `routes-dynamic`      | `[不实现]`      | mp-layout 已承担动态菜单，本仓库不再 `addRoute`                 |

> 说明：架构基线 §4.2 列出的 `menuVisible` / `hidden` 等字段在当前 mp-layout 外包模式下**不生效**。若 AI 生成代码时声明这些字段，不影响菜单展示，属于无效代码，review 会打回。

---

## 7. 迁移路径 `[延伸]`

若未来切换到"前端自渲染菜单"模式（如 mp-layout 下线、改用 `element-plus` `el-menu` 自建布局），按以下步骤迁移：

1. 新建 `src/components/layout/` 承担菜单渲染（如布局根组件 + `SideMenu.vue`）。
2. `menu-loaded` 事件改为消费 `menuList` 渲染 `el-menu`，不再仅落 store。
3. 启用 `meta.menuVisible` / `menuIcon` / `menuOrder`，并在 `src/env.d.ts` 扩展 `RouteMeta`。
4. 删除 `index.html` 的 `mp/layout/index.js` 脚本注入。
5. `App.vue` 移除 `<mp-layout>` 包裹，改用自建布局组件。
6. `src/utils/mp-layout.ts` 重写为消费 `menuList` 的菜单逻辑，或整体废弃。
7. 本文档 §1 / §2 / §3 重写，架构基线 §4.2 中 `menuVisible` / `menuIcon` 等规划项转为 `[基线]`，§4.4 `routes-dynamic` 视情况启用。
8. 迁移完成后在本节追加迁移完成日期与 PR 链接，并把原 §1-§3 内容归档到 §7 附录。

> 迁移为重大架构变更，需走专项 PR 评审，不接受"顺手改"。

---

## 8. AI 使用规则 `[基线]`

1. **新增页面**：`definePage` 必填 `name` + `meta.title`，动态详情页按需声明父菜单 `meta.menuIdentify`；**无需**声明 `menuVisible` / `menuIcon` / `menuOrder` / `hidden`。
2. **关闭外壳页**：`definePage` 声明 `meta.layout = false`（如登录页、空白页）。
3. **改动菜单响应**：改 `src/utils/mp-layout.ts`，不散落到组件。
4. **改动菜单状态**：改 `src/store/modules/user.ts`，不新建业务域菜单 store。
5. **新增菜单相关 meta 字段**：先在 `src/env.d.ts` 扩展 `RouteMeta`，再在本文档 §4.1 登记，最后评估是否需要 mp-layout 侧配合。
6. **新增 mp-layout props**：先在 `src/env.d.ts` 扩展 `IntrinsicElementAttributes['mp-layout']`，再在本文档 §2.3 登记。
7. **禁止**：新建 `src/components/layout/` 自渲染菜单（见 §1.3）。
8. **禁止**：业务代码直接监听 `submenu-click` / `menu-loaded`（见 §3.3）。

---

## 9. 验证方式

- **mp-layout 注入**：`index.html` 必须存在 `mp/layout/index.js` 的 `<script>` 标签，PR 中移除该行需走 §7 迁移评审。
- **事件契约**：`src/utils/mp-layout.ts` 必须监听 `submenu-click` / `menu-loaded`，事件名与 detail 字段与 §3.1 / §3.2 一致。
- **路由表**：`typed-router.d.ts` 自动生成，新增页面后 `pnpm dev` 会自动刷新；`pnpm build` 走 `vue-tsc -b`，路由类型缺失会构建失败。
- **appId**：`userStore.getAppId` 默认值 `'5'`，生产环境通过 `setAppId` 覆盖；未覆盖时 mp-layout 会拉 appId=5 的菜单，需确认与后端配置一致。
- **definePage 字段**：review 时核对新增页面的 `definePage` 是否仅声明 `name` + `meta.title`（+ 按需 `meta.layout = false`），不声明 `menuVisible` / `menuIcon` 等无效字段。

---

## 10. 变更约束

- 本文档变更需在 PR 中说明动机与影响面，不接受"顺手改一下"（同架构基线 §12）。
- mp-layout 事件契约变更（事件名 / detail 字段）需**同步 mp-layout 侧**，单方面改前端会导致菜单点击或数据下发失效。
- §6 差异表条目状态变更时，必须**同步更新架构基线 §4** 对应条目标注，保持两文档一致。
- 新增 `[基线]` 条目需配套可验证检查方式（见 §9）。
- `[延伸]` 转 `[基线]` 时必须在同一次变更中给出落地参照（文件路径、代码示例）。

---

## 附录：与架构基线 §4 的关系

| 维度     | 架构基线 §4                  | 本文档                                          |
| -------- | ---------------------------- | ----------------------------------------------- |
| 管什么   | 路由生成方式 + meta 字段规划 | 菜单外壳来源 + 事件契约 + mp-layout 边界        |
| 适用场景 | 新增页面 / 改动路由 / 改守卫 | 改动菜单响应 / 改 mp-layout 接入 / 评估菜单字段 |
| 冲突时   | —                            | **菜单相关以本文档为准**                        |
| 交叉点   | §4.2 meta 字段               | §6 差异表（条目状态同步）                       |
