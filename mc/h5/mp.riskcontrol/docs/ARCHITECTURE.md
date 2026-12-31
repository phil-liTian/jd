# Architecture — 风控中心

> Last regenerated: 2026-07-08
> Source analysis: [`package.json`](package.json), [`vite.config.ts`](vite.config.ts), [`src/main.ts`](src/main.ts), [`src/router/`](src/router/)

## 1 Overview

商城风控管理中心前端，Vue 3 微前端子应用（Module Federation consumer），嵌入宿主应用 `remoteApp`（basic 应用，`/a/basic/`）。支持运营层（appId=4）和项目层（appId=5）两级权限。所有 HTTP 调用通过宿主提供的 `defHttp`，拦截器在宿主应用中配置，本地无 axios 实例。

> Sources: [`src/main.ts:1-41`](src/main.ts), [`src/apis/index.ts:1-3`](src/apis/index.ts), [`vite.config.ts`](vite.config.ts)

## 2 System Architecture

### 2.1 Package Dependency Graph

```mermaid
graph TD
    subgraph "Layer 4 — Entry"
        MAIN[main.ts]
    end
    subgraph "Layer 3 — Views"
        VIEWS[views/]
    end
    subgraph "Layer 3 — Infrastructure"
        ROUTER[router/]
        COMPONENTS[components/]
        LAYOUT[layout/]
    end
    subgraph "Layer 2 — State"
        STORE[store/]
    end
    subgraph "Layer 1 — Utilities & APIs"
        UTILS[utils/]
        APIS[apis/]
    end
    subgraph "Layer 0 — Foundation"
        TYPES[types/]
        CONSTANT[constant/]
    end

    MAIN --> VIEWS
    MAIN --> ROUTER
    MAIN --> STORE
    VIEWS --> APIS
    VIEWS --> STORE
    VIEWS --> UTILS
    VIEWS --> COMPONENTS
    ROUTER --> STORE
    ROUTER --> UTILS
    ROUTER --> LAYOUT
    STORE --> APIS
    UTILS --> STORE
    UTILS --> APIS
    APIS --> TYPES
    LAYOUT --> STORE
    LAYOUT --> CONSTANT

    style TYPES fill:#e8f5e9
    style CONSTANT fill:#e8f5e9
    style UTILS fill:#e3f2fd
    style APIS fill:#e3f2fd
    style STORE fill:#fff3e0
    style ROUTER fill:#f3e5f5
    style COMPONENTS fill:#f3e5f5
    style LAYOUT fill:#f3e5f5
    style VIEWS fill:#fce4ec
    style MAIN fill:#fce4ec
```

> Sources: import analysis of [`src/main.ts`](src/main.ts), [`src/router/routes/modules/rules.ts`](src/router/routes/modules/rules.ts), [`src/store/modules/user.ts`](src/store/modules/user.ts), [`src/apis/risk/index.ts`](src/apis/risk/index.ts)

### 2.2 Layer Hierarchy

| Layer | Packages | Can Import | Cannot Import |
|-------|----------|------------|---------------|
| L0 | `types/`, `constant/` | stdlib only | any internal package |
| L1 | `utils/`, `apis/` | L0 | L2, L3, L4 |
| L2 | `store/` | L0, L1 | L3, L4 |
| L3 | `router/`, `components/`, `layout/` | L0, L1, L2 | L4 |
| L4 | `views/`, `main.ts` | L0, L1, L2, L3 | — |

依赖图经验证为**无环图**，无循环依赖。

> Sources: [`src/main.ts:1-41`](src/main.ts), [`src/store/modules/user.ts:1-6`](src/store/modules/user.ts), [`src/router/routes/guard/permission.ts:1-7`](src/router/routes/guard/permission.ts)

### 2.3 Bootstrap Flow

```
main.ts
  ├── createApp(App.vue)
  ├── ElementPlus (zh-cn locale)
  ├── setupPinia(app)           → 初始化 Pinia [store/index.ts]
  ├── setupRouter(app)          → 创建 Vue Router [router/index.ts:6-10]
  ├── setupRouterGuard(router)  → 注册路由守卫 [router/routes/guard/permission.ts:28-124]
  ├── inputDirective             → 注册 v-input 指令 [utils/directives/input/install.ts]
  ├── menuLoaded.ts (side-effect) → 监听宿主菜单事件 [utils/menuLoaded.ts:41-71]
  └── app.mount('#app')
```

> Sources: [`src/main.ts:17-40`](src/main.ts), [`src/router/index.ts:6-14`](src/router/index.ts), [`src/store/index.ts`](src/store/index.ts)

## 3 Route System

### 3.1 Auto-Discovery

路由通过 `import.meta.glob` 自动发现，无需手动注册：

```
views/
  strategy/list/
    page.ts    → { title, appId, permission }
    index.vue  → 页面组件
```

- 路由 path 由文件路径推导：`views/strategy/list` → `/strategy/list`
- 非 DEV 模式下排除 `demo` 路由

> Sources: [`src/router/routes/modules/rules.ts:7-37`](src/router/routes/modules/rules.ts)

### 3.2 Route Guard Flow

```
router.beforeEach
  ├── 无 mp_session cookie
  │     └── 跳转 {VITE_APP_LOCAL}/a/passport/login?callbackUrl=...
  │
  ├── 有 token，未加载菜单
  │     ├── POST /api/pmsn/frame/get/menu2       → userStore.menus
  │     ├── POST /api/pmsn/account/get/curr       → userStore.userInfo
  │     ├── POST /api/pmsn/frame/user/get/permission → userStore.permissions
  │     └── POST /api/pmsn/frame/get/basic        → userStore.basicInfo
  │
  └── 有 token，菜单已加载
        └── checkPermission(route.meta.permission)
              ├── 通过 → next()
              └── 失败 → ElMessage.error('无访问权限'), 阻止导航
```

> Sources: [`src/router/routes/guard/permission.ts:28-124`](src/router/routes/guard/permission.ts), [`src/utils/auth.ts:1-16`](src/utils/auth.ts), [`src/utils/checkPermission.ts:1-22`](src/utils/checkPermission.ts)

### 3.3 appId Level Resolution

| appId | 层级 | 触发条件 |
|-------|------|----------|
| `g_appId` (15) | 集团层 | `mgroupID > 0` |
| `appId` (5) | 项目层 | `mallID > 0` |
| `op_appId` (4) | 运营层 | 默认（无 mallID 无 mgroupID） |

> Sources: [`src/router/routes/guard/permission.ts:50-64`](src/router/routes/guard/permission.ts)

## 4 Data Flow

### 4.1 Strategy List Page Load

```
用户访问 /strategy/list?mallID=xxx
  → 路由守卫: 权限校验 [permission.ts:28-124]
  → views/strategy/list/index.vue onMounted()
  → getStrategyListApi(params) → defHttp.post('/api/risk/strategy/list', data)
  → 响应 { bizCode: 1, data: { data: [...], totalCount: N } }
  → tableData 渲染 el-table
  → Pagination 组件触发分页 → doPagination() → 重新请求
```

> Sources: [`src/apis/risk/index.ts:8-13`](src/apis/risk/index.ts), [`src/components/Pagination/index.vue`](src/components/Pagination/index.vue)

### 4.2 Strategy Edit/Save

```
用户访问 /strategy/edit?strategyId=xxx
  → onMounted: 获取指标树 (getMetricListApi → transformMetricData)
  → 若有 strategyId: 获取详情 (getStrategyDetailApi → 解析 groupConfig JSON)
  → 用户编辑表单 + 规则组 (AND/OR 逻辑树)
  → handleSave(): 表单校验 → buildSubmitData() 序列化 → doStrategyCreateApi / doStrategyUpdateApi
  → 成功 → ElMessage.success → router.push('/strategy/list')
```

> Sources: [`src/apis/risk/index.ts:16-37`](src/apis/risk/index.ts), [`src/utils/metricDataTransform.ts`](src/utils/metricDataTransform.ts)

### 4.3 Disposition Event + Black/White List

```
用户浏览 /dispositionResult/list
  → getDispositionResultListApi(params) → 列表 + 汇总统计
  → 点击风险评分 → checkUserBlackWhiteList({projectId, mobile})
  → 命中黑名单(blackWhite=1) 或 白名单(blackWhite=2) → RiskScoreDetailDialog
  → 未命中 → StrategyRiskScoreDetail (项目/平台风险评分明细)
  → 加入黑/白名单 → addwhiteList/addblackList (CRM 风格响应格式)
```

> Sources: [`src/apis/risk/index.ts:142-197`](src/apis/risk/index.ts), [`src/apis/userriskcontrol/index.ts`](src/apis/userriskcontrol/index.ts)

## 5 API Layer

### 5.1 HTTP Client

HTTP 客户端 `defHttp` 来自宿主应用，通过 Module Federation 导入：

```typescript
// src/apis/index.ts:1-3
import { defHttp } from 'remoteApp/JDHttp';
export { defHttp };
```

本地无 axios 实例，所有拦截器（请求/响应）在宿主应用中配置。

> Sources: [`src/apis/index.ts:1-3`](src/apis/index.ts), [`src/types/remoteApp.d.ts`](src/types/remoteApp.d.ts)

### 5.2 Response Formats

**标准格式**（大部分 API）：
```typescript
{ bizCode: 1, bizMsg?: string, data: any }
// 成功判断: bizCode === 1
```

**CRM 风格**（userriskcontrol 模块，`isTransformResponse: false`）：
```typescript
{ m: 1, d: { bizCode: 1, msg: string, data: any }, e: string }
// 成功判断: m === 1 && d.bizCode === 1
```

> Sources: [`src/apis/risk/index.ts`](src/apis/risk/index.ts), [`src/apis/userriskcontrol/index.ts`](src/apis/userriskcontrol/index.ts), [`src/apis/risk/index.ts:252-262`](src/apis/risk/index.ts) (isTransformResponse: false example)

### 5.3 API Modules

| Module | File | Base Path | Key Endpoints |
|--------|------|-----------|---------------|
| risk | [`src/apis/risk/index.ts`](src/apis/risk/index.ts) | `/api/risk` | strategy (CRUD + enable/disable), externalCallRule, dispositionResult, operationLog, metric, projectConfig |
| userriskcontrol | [`src/apis/userriskcontrol/index.ts`](src/apis/userriskcontrol/index.ts) | `/api/userriskcontrol` | blackList, whiteList, intercept |
| auth | [`src/apis/user/auth.ts`](src/apis/user/auth.ts) | `/api/pmsn` | permission, userInfo, menu, basic |

## 6 State Management

### 6.1 User Store

核心 store，管理认证、权限、菜单状态：

| State | Type | Purpose |
|-------|------|---------|
| `permissions` | `Array<{SiteId, ID, Name}>` | 当前用户权限列表，过滤 siteId ∈ [135, 62, 118] |
| `menus` | `Record<number, IMenuItem[]>` | 按 appId 缓存的菜单数据 |
| `appId` | `number` | 当前层级（默认 5=项目层） |
| `opUserName` | `string` | 运营层策略操作账号（默认 'mc_lijun'） |

> Sources: [`src/store/modules/user.ts:40-71`](src/store/modules/user.ts), [`src/store/modules/user.ts:130-143`](src/store/modules/user.ts)

### 6.2 Permission Model

```typescript
// src/utils/checkPermission.ts:3-22
// 支持 AND/OR 操作符:
//   AND: permissions.every(p => iPermissions.includes(p))
//   OR:  permissions.some(p => iPermissions.includes(p))
```

权限点定义在 [`src/utils/permission_config.ts`](src/utils/permission_config.ts)（OperationPermission 14 个，ProjectPermission 22 个）。

> Sources: [`src/utils/checkPermission.ts:1-22`](src/utils/checkPermission.ts), [`src/utils/permission_config.ts:1-68`](src/utils/permission_config.ts)

## 7 Micro-Frontend Integration

| Aspect | Detail |
|--------|--------|
| 方案 | Module Federation（@originjs/vite-plugin-federation 1.4） |
| 角色 | Consumer only（不对外暴露模块） |
| 宿主 | `remoteApp`（basic 应用，remoteEntry 路径因环境而异） |
| HTTP | `defHttp` 来自宿主，本地无 axios 实例 |
| 布局 | `mp-layout` 自定义元素，宿主提供 header/sidebar/menu |
| 共享 | `vue` (^3.0.0), `element-plus` (^2.0.0) 与宿主共享 |
| 菜单 | 宿主派发 `submenu-click` 事件 → `menuLoaded.ts` 监听 → `router.push()` |

> Sources: [`vite.config.ts`](vite.config.ts), [`build/plugins/federation.ts`](build/plugins/federation.ts), [`src/layout/index.vue:1-9`](src/layout/index.vue), [`src/utils/menuLoaded.ts:41-71`](src/utils/menuLoaded.ts)

## 8 Configuration

### 8.1 Runtime Config

配置优先级：`window.MallcooAPi`（运行时注入） > `import.meta.env`（构建时）。

```typescript
// src/utils/config.ts:49-58
for (const key in config) {
  if (window?.MallcooAPi && Object.keys(window.MallcooAPi).length > 0) {
    config[key] = window.MallcooAPi[`VITE_APP_${key}`] || '';
  } else {
    config[key] = import.meta.env[`VITE_APP_${key}`] || '';
  }
}
```

> Sources: [`src/utils/config.ts:1-70`](src/utils/config.ts)

### 8.2 Backend Services

| Service | Env Var | Dev/Test | Production |
|---------|---------|----------|------------|
| 主 API | `VITE_APP_LOCAL` | mp-t.mallcoo.cn | mp.mallcoo.cn |
| 静态资源 | `VITE_APP_MPRES` | mpres-t.mallcoo.net | mpres.mallcoo.net |
| SSO | `VITE_APP_LOGOUT_URL` | passport.mp-t.mallcoo.cn | passport.mp.mallcoo.cn |
| 权限管理 | `VITE_APP_PASSWORD_URL` | pmsn.mp-t.mallcoo.cn | pmsn.mp.mallcoo.cn |
| 图片 CDN | `VITE_APP_PIC` | i1-t.mallcoo.cn | i1.mallcoo.cn |
| BI 分析 | `VITE_APP_BI_URL` | bi.mp-t.mallcoo.cn | bi.mp.mallcoo.cn |
| 用户服务 | `VITE_APP_USER` | user.mp-t.mallcoo.cn | user.mp.mallcoo.cn |

> Sources: [`.env.development`](.env.development), [`.env.production`](.env.production), [`src/utils/config.ts:6-25`](src/utils/config.ts)

## 9 Known Issues

| # | Severity | Issue | Location |
|---|----------|-------|----------|
| 1 | medium | 重复 Router 实例（创建了第二个未使用的 Router） | [`src/router/routes/index.ts:36-41`](src/router/routes/index.ts) |
| 2 | medium | API 响应格式不一致（标准 vs CRM 双格式） | [`src/apis/userriskcontrol/index.ts`](src/apis/userriskcontrol/index.ts), [`src/apis/risk/index.ts:252-262`](src/apis/risk/index.ts) |
| 3 | low | appStore 定义但未使用 | [`src/store/modules/app.ts`](src/store/modules/app.ts) |
| 4 | low | 错误提示不一致（部分 ElMessage.error，部分只 console.error） | [`src/views/strategy/list/index.vue`](src/views/strategy/list/index.vue), [`src/views/externalCallRule/index.vue`](src/views/externalCallRule/index.vue) |
| 5 | low | 部分视图使用 legacy `getCurrentInstance().proxy` 模式 | [`src/views/accessList/index.vue`](src/views/accessList/index.vue), [`src/views/disposalMethodManage/list/index.vue`](src/views/disposalMethodManage/list/index.vue) |

## See Also

- [2.1 策略编排](src/views/strategy/) — 策略管理模块
- [2.3 处置事件](src/views/dispositionResult/) — 处置事件明细模块
- [3.2 权限系统](src/utils/permission_config.ts) — 权限点定义
- [Development Setup](docs/DEVELOPMENT.md) — 开发环境搭建
- [Code Quality](docs/QUALITY.md) — 代码规范