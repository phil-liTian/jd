# 测试/开发环境真实鉴权 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 关闭 dev/test 后端认证旁路与前端 `VITE_DEV_MP_SESSION` 自动注入，测试部署与本地开发均走 mpuser 真实鉴权；localhost 未登录时展示 DevAuthGuide 手动粘贴 cookie 引导页。

**Architecture:** 后端仅改 `dev.properties` / `test.properties` 将 `auth.bypass.enabled` 置 `false`（代码不动）。前端删除 cookie 自动注入链路，抽取 `utils/devEnv.ts` 判断 localhost DEV，`auth.handleAuthFailure` 在 localhost 跳过 SSO 跳转，`App.vue` 条件渲染 `DevAuthGuide`（`defineAsyncComponent` + `import.meta.env.DEV` 确保 staging 产物不含该组件）。

**Tech Stack:** Spring Boot 3.3.5 + Maven profile 资源过滤、Vue 3 + Vite 8 + Pinia + Element Plus。

**Spec:** `docs/superpowers/specs/2026-07-10-test-env-real-auth-design.md`

**关于测试:** 本任务为配置收口 + 前端鉴权 UX，无可单测的纯函数套件。验证方式为：Maven 构建后检查 jar 内 `auth.bypass.enabled=false`、前端 `vue-tsc` + `build:test` 产物字符串扫描、localhost 手动 E2E。

---

## 文件结构

| 文件 | 责任 | 操作 |
|---|---|---|
| `mc-gateway/src/main/prop/dev.properties` | dev 构建配置 | `auth.bypass.enabled=false`，清空假操作人 |
| `mc-gateway/src/main/prop/test.properties` | test 构建配置 | 同上 |
| `mc-frontend/.env.development` | 本地 Vite env | 删除 `VITE_DEV_MP_SESSION` |
| `mc-frontend/src/dev/devMpSessionCookie.ts` | 自动 cookie 注入 | 删除 |
| `mc-frontend/src/main.ts` | 入口 | 删除 dynamic import |
| `mc-frontend/src/vite-env.d.ts` | 类型声明 | 删除 `VITE_DEV_MP_SESSION` |
| `mc-frontend/src/utils/devEnv.ts` | localhost DEV 判断 | 新建 |
| `mc-frontend/src/stores/auth.ts` | 鉴权 store | localhost 跳过 SSO |
| `mc-frontend/src/components/DevAuthGuide.vue` | 本地登录引导 | 新建 |
| `mc-frontend/src/App.vue` | 根布局 | 条件渲染引导页 |
| `mc-frontend/src/router.ts` | 路由守卫 | localhost 未登录放行 |
| `docs/部署配置.md` | 部署文档 | 更新 §3.2 认证说明 |
| `docs/前端设计.md` | 前端文档 | 删除 VITE_DEV_MP_SESSION 描述 |

---

### Task 1: 关闭 dev profile 认证旁路

**Files:**
- Modify: `mc-gateway/src/main/prop/dev.properties`

- [ ] **Step 1: 将旁路段改为 false**

将文件末尾 `# ==================== dev 认证旁路 ====================` 段替换为：

```properties
# ==================== dev 认证旁路 ====================
# 关闭旁路，走 mpuser 真实鉴权（与 test/product 一致）
auth.bypass.enabled=false
dev.user.operator-id=
dev.user.operator-name=
```

- [ ] **Step 2: 构建并验证 dev profile**

Run:

```bash
mvn clean package -pl mc-gateway -am -Pdev -DskipTests
```

Windows PowerShell 验证（解压 jar 内 application.properties）：

```powershell
cd mc-gateway/target
jar xf mc-gateway-1.0.0-SNAPSHOT.jar BOOT-INF/classes/application.properties
Select-String -Path BOOT-INF/classes/application.properties -Pattern "auth.bypass"
Remove-Item -Recurse -Force BOOT-INF, META-INF -ErrorAction SilentlyContinue
```

Expected 输出包含：

```
mallcoo.auth.bypass.enabled=false
mallcoo.auth.bypass.operator-id=
mallcoo.auth.bypass.operator-name=
```

不应出现 `@auth.bypass.enabled@` 占位符。

- [ ] **Step 3: Commit**

```bash
git add mc-gateway/src/main/prop/dev.properties
git commit -m "feat(config): dev profile 关闭认证旁路，走真实 mpuser 鉴权"
```

---

### Task 2: 关闭 test profile 认证旁路

**Files:**
- Modify: `mc-gateway/src/main/prop/test.properties`

- [ ] **Step 1: 将旁路段改为 false**

将文件末尾 `# ==================== dev 认证旁路 ====================` 段替换为：

```properties
# ==================== dev 认证旁路 ====================
# 测试环境关闭旁路，LoginInterceptor 正常注册走 mpuser 鉴权
auth.bypass.enabled=false
dev.user.operator-id=
dev.user.operator-name=
```

- [ ] **Step 2: 构建并验证 test profile**

Run:

```bash
mvn clean package -pl mc-gateway -am -Ptest -DskipTests
```

同上 PowerShell 解压验证：

```powershell
cd mc-gateway/target
jar xf mc-gateway-1.0.0-SNAPSHOT.jar BOOT-INF/classes/application.properties
Select-String -Path BOOT-INF/classes/application.properties -Pattern "auth.bypass"
Remove-Item -Recurse -Force BOOT-INF, META-INF -ErrorAction SilentlyContinue
```

Expected: 三行均为 `false` / 空，无占位符残留。

- [ ] **Step 3: Commit**

```bash
git add mc-gateway/src/main/prop/test.properties
git commit -m "feat(config): test profile 关闭认证旁路，强制 SSO 登录"
```

---

### Task 3: 删除前端 VITE_DEV_MP_SESSION 自动注入

**Files:**
- Modify: `mc-frontend/.env.development`
- Delete: `mc-frontend/src/dev/devMpSessionCookie.ts`
- Modify: `mc-frontend/src/main.ts`
- Modify: `mc-frontend/src/vite-env.d.ts`

- [ ] **Step 1: 精简 .env.development**

`mc-frontend/.env.development` 全文替换为：

```properties
# 开发环境：指向测试 passport
VITE_LOGIN=https://passport.mp-t.mallcoo.cn
```

- [ ] **Step 2: 删除 devMpSessionCookie.ts**

```bash
git rm mc-frontend/src/dev/devMpSessionCookie.ts
```

若 `mc-frontend/src/dev/` 目录为空，可保留空目录或删除目录（可选）。

- [ ] **Step 3: 清理 main.ts**

`mc-frontend/src/main.ts` 删除第 12–15 行（dynamic import 块），保留其余不变：

```typescript
import { createApp } from 'vue'
import { createPinia } from 'pinia'
import ElementPlus from 'element-plus'
import 'element-plus/dist/index.css'
import 'element-plus/theme-chalk/dark/css-vars.css'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
import App from './App.vue'
import router from './router'
import { useThemeStore } from './stores/theme'
import './style.css'

const app = createApp(App)
app.use(createPinia())
app.use(router)
app.use(ElementPlus)

// 主题初始化：必须在 pinia 安装后、mount 前调用，从 localStorage 即时应用，避免闪烁
useThemeStore().initFromLocal()

for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}

app.mount('#app')
```

- [ ] **Step 4: 清理 vite-env.d.ts**

`mc-frontend/src/vite-env.d.ts` 全文替换为：

```typescript
/// <reference types="vite/client" />

interface ImportMetaEnv {
  /** MP SSO 登录地址（按环境区分 passport.mp.mallcoo.cn / passport.mp-t.mallcoo.cn） */
  readonly VITE_LOGIN: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
```

- [ ] **Step 5: 类型检查**

Run:

```bash
cd mc-frontend && npm run build
```

Expected: `vue-tsc` 与 `vite build` 均通过，无 `VITE_DEV_MP_SESSION` 相关报错。

- [ ] **Step 6: Commit**

```bash
git add mc-frontend/.env.development mc-frontend/src/main.ts mc-frontend/src/vite-env.d.ts
git commit -m "refactor(frontend): 移除 VITE_DEV_MP_SESSION 自动 cookie 注入"
```

---

### Task 4: 新增 devEnv 工具函数

**Files:**
- Create: `mc-frontend/src/utils/devEnv.ts`

- [ ] **Step 1: 创建 devEnv.ts**

```typescript
/** 当前页面是否在 localhost / 127.0.0.1 */
export function isLocalhost(): boolean {
  const host = location.hostname
  return host === 'localhost' || host === '127.0.0.1'
}

/** Vite DEV 模式 + localhost（本地 npm run dev） */
export function isLocalDev(): boolean {
  return import.meta.env.DEV && isLocalhost()
}
```

- [ ] **Step 2: Commit**

```bash
git add mc-frontend/src/utils/devEnv.ts
git commit -m "feat(frontend): add devEnv utils for localhost DEV detection"
```

---

### Task 5: auth store localhost 跳过 SSO 跳转

**Files:**
- Modify: `mc-frontend/src/stores/auth.ts`

- [ ] **Step 1: 改造 handleAuthFailure**

在 `mc-frontend/src/stores/auth.ts` 顶部 `import` 区追加：

```typescript
import { isLocalDev } from '../utils/devEnv'
```

将 `handleAuthFailure` 函数（约第 89–94 行）替换为：

```typescript
  /** 鉴权失败：清用户；localhost DEV 不跳 SSO（由 DevAuthGuide 引导手动粘 cookie） */
  function handleAuthFailure() {
    currentUser.value = null
    localStorage.removeItem(USER_KEY)
    if (isLocalDev()) return
    redirectToSso()
  }
```

将 `doInit` 内 catch 块注释（约第 64 行）更新为：

```typescript
      // 鉴权失败（1001/1002）：响应拦截器已调 handleAuthFailure（localhost 不跳 SSO）
```

- [ ] **Step 2: 类型检查**

Run:

```bash
cd mc-frontend && npx vue-tsc -b --noEmit
```

Expected: PASS

- [ ] **Step 3: Commit**

```bash
git add mc-frontend/src/stores/auth.ts
git commit -m "feat(frontend): localhost DEV 鉴权失败不跳 SSO"
```

---

### Task 6: 新增 DevAuthGuide 组件

**Files:**
- Create: `mc-frontend/src/components/DevAuthGuide.vue`

- [ ] **Step 1: 创建 DevAuthGuide.vue**

```vue
<script setup lang="ts">
import { computed } from 'vue'

/** 已手动粘贴 mp_session 但仍未登录 → 提示可能过期 */
const hasMpSessionCookie = computed(() =>
  document.cookie.split(';').some(c => c.trim().startsWith('mp_session='))
)

function reload() {
  location.reload()
}
</script>

<template>
  <div class="dev-auth-guide">
    <div class="guide-card">
      <h2 class="guide-title">本地开发登录</h2>
      <p class="guide-desc">
        localhost 无法自动获得 <code>.mallcoo.cn</code> 域的 SSO cookie，请按以下步骤手动配置：
      </p>
      <ol class="guide-steps">
        <li>
          浏览器打开
          <a href="https://mp-t.mallcoo.cn" target="_blank" rel="noopener">https://mp-t.mallcoo.cn</a>
          ，完成 passport 登录
        </li>
        <li>DevTools → Application → Cookies → 复制 <code>mp_session</code> 的值</li>
        <li>
          回到本页（<code>{{ location.origin }}</code>），在同域名 Cookies 下新增：
          <code>mp_session</code>（Path=<code>/</code>，不设 Domain）
        </li>
        <li>点击下方按钮刷新，或按 F5</li>
      </ol>
      <p v-if="hasMpSessionCookie" class="guide-warn">
        检测到已设置 mp_session 但仍未登录，cookie 可能已过期，请从 mp-t 重新复制。
      </p>
      <el-button type="primary" @click="reload">刷新重试</el-button>
    </div>
  </div>
</template>

<style scoped>
.dev-auth-guide {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 24px;
}
.guide-card {
  max-width: 560px;
  padding: 32px 40px;
  background: var(--el-bg-color);
  border: 1px solid var(--el-border-color);
  border-radius: 10px;
}
.guide-title {
  font-size: 18px;
  font-weight: 600;
  color: var(--el-text-color-primary);
  margin: 0 0 12px;
}
.guide-desc {
  font-size: 14px;
  color: var(--el-text-color-regular);
  margin: 0 0 16px;
  line-height: 1.6;
}
.guide-steps {
  margin: 0 0 20px;
  padding-left: 20px;
  font-size: 14px;
  color: var(--el-text-color-regular);
  line-height: 1.8;
}
.guide-steps a {
  color: #1d4ed8;
}
.guide-warn {
  font-size: 13px;
  color: #b45309;
  margin: 0 0 16px;
  padding: 8px 12px;
  background: #fffbeb;
  border-radius: 6px;
  border: 1px solid #fde68a;
}
.guide-card code {
  font-size: 12px;
  padding: 1px 4px;
  background: var(--el-fill-color-light);
  border-radius: 4px;
}
</style>
```

- [ ] **Step 2: Commit**

```bash
git add mc-frontend/src/components/DevAuthGuide.vue
git commit -m "feat(frontend): add DevAuthGuide for localhost manual cookie setup"
```

---

### Task 7: App.vue 与 router 接入引导页

**Files:**
- Modify: `mc-frontend/src/App.vue`
- Modify: `mc-frontend/src/router.ts`

- [ ] **Step 1: 改造 App.vue script**

在 `mc-frontend/src/App.vue` `<script setup>` 中：

追加 import：

```typescript
import { defineAsyncComponent } from 'vue'
import { isLocalDev } from './utils/devEnv'

const DevAuthGuide = import.meta.env.DEV
  ? defineAsyncComponent(() => import('./components/DevAuthGuide.vue'))
  : null
```

追加 computed（放在 `isFullscreen` 之后）：

```typescript
const showDevAuthGuide = computed(
  () => isLocalDev() && !auth.isLoggedIn() && !auth.backendError
)
```

- [ ] **Step 2: 改造 App.vue template**

将 `<main>` 内内容从：

```vue
      <div v-if="auth.backendError" class="backend-down">
        ...
      </div>
      <router-view v-else />
```

改为：

```vue
      <div v-if="auth.backendError" class="backend-down">
        <div class="backend-down-card">
          <div class="backend-down-title">后端服务不可用</div>
          <div class="backend-down-desc">无法连接后端接口，请确认后端已启动（默认 8080）后刷新页面。</div>
        </div>
      </div>
      <component :is="DevAuthGuide" v-else-if="showDevAuthGuide" />
      <router-view v-else />
```

- [ ] **Step 3: 改造 router.ts**

`mc-frontend/src/router.ts` 全文替换为：

```typescript
import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from './stores/auth'
import { isLocalDev } from './utils/devEnv'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', redirect: '/troubleshoot' },
    { path: '/troubleshoot', component: () => import('./views/TroubleshootView.vue') },
    { path: '/config', component: () => import('./views/ConfigView.vue') },
    { path: '/plugins', component: () => import('./views/PluginView.vue') },
    { path: '/records', component: () => import('./views/RecordsView.vue') },
    { path: '/faults', component: () => import('./views/FaultsView.vue') },
    { path: '/audit', component: () => import('./views/AuditView.vue') },
    { path: '/replay', component: () => import('./views/ReplayView.vue') },
  ]
})

router.beforeEach(async () => {
  const auth = useAuthStore()
  await auth.init()
  if (auth.isLoggedIn()) return true
  if (auth.backendError) return true
  // localhost DEV 未登录：放行，App.vue 渲染 DevAuthGuide
  if (isLocalDev()) return true
  // 非 localhost：handleAuthFailure 已跳 SSO
  return false
})

export default router
```

- [ ] **Step 4: 类型检查**

Run:

```bash
cd mc-frontend && npx vue-tsc -b --noEmit
```

Expected: PASS

- [ ] **Step 5: Commit**

```bash
git add mc-frontend/src/App.vue mc-frontend/src/router.ts
git commit -m "feat(frontend): wire DevAuthGuide into App and router guard"
```

---

### Task 8: 更新文档

**Files:**
- Modify: `docs/部署配置.md`
- Modify: `docs/前端设计.md`

- [ ] **Step 1: 更新 docs/部署配置.md §3.2**

将第 81–82 行：

```markdown
- 开发环境 mp_session：`.env.development` 写 `VITE_DEV_MP_SESSION=<值>`，模块加载时写入 cookie，Vite proxy 透传给 8080 的 `LoginInterceptor`（仅 DEV 构建生效）
- 访问地址：**http://localhost:5173**
```

替换为：

```markdown
- 本地开发鉴权：dev/test 后端均走 mpuser 真实鉴权（`auth.bypass.enabled=false`），不再写死 `mp_session`
- localhost 无法自动获得 `.mallcoo.cn` SSO cookie，需：
  1. 在 `https://mp-t.mallcoo.cn` 完成 passport 登录
  2. DevTools 复制 `mp_session` cookie 值
  3. 粘贴到 `http://localhost:5173` 的 Cookies（Path=`/`，不设 Domain）
  4. 刷新页面
- 未配置 cookie 时前端显示 **DevAuthGuide** 引导页（不跳 SSO，避免死循环）
- 访问地址：**http://localhost:5173/a/troubleshooting/**
- 本地后端需能访问 `mpauth.service-t.mallcoo.cn`（VPN/内网）
```

- [ ] **Step 2: 更新 docs/前端设计.md**

删除或替换含 `VITE_DEV_MP_SESSION` 的条目（约第 41 行），改为：

```markdown
- 本地开发（localhost）：不走 `VITE_DEV_MP_SESSION` 写死 cookie；未登录时展示 `DevAuthGuide` 引导手动粘贴 `mp_session`；测试/生产域走 passport SSO 自动跳转
```

- [ ] **Step 3: Commit**

```bash
git add docs/部署配置.md docs/前端设计.md
git commit -m "docs: update local dev auth guide, remove VITE_DEV_MP_SESSION"
```

---

### Task 9: 端到端验证

**Files:** 无（仅验证）

- [ ] **Step 1: 前端 staging 构建产物扫描**

Run:

```bash
cd mc-frontend && npm run build:test
```

Windows PowerShell 扫描（不应命中）：

```powershell
Select-String -Path dist/assets/*.js -Pattern "VITE_DEV_MP_SESSION|DevAuthGuide|本地开发登录" -SimpleMatch
```

Expected: 无匹配（`DevAuthGuide` 经 `import.meta.env.DEV` 条件加载，staging 构建应被 tree-shake）。

- [ ] **Step 2: localhost 无 cookie 行为**

前置：后端 `-Pdev` 启动且能连 mpauth；前端 `npm run dev`；清除 localhost 的 `mp_session` cookie。

1. 访问 `http://localhost:5173/a/troubleshooting/`
2. Expected: 显示 DevAuthGuide，**不**跳转到 passport
3. Expected: 地址栏仍为 localhost

- [ ] **Step 3: localhost 粘贴有效 cookie**

1. 在 mp-t 登录后复制 `mp_session` 到 localhost Cookies
2. 点击「刷新重试」
3. Expected: `/api/auth/me` 返回真实用户，进入排障页

- [ ] **Step 4: localhost 后端未启动**

1. 停止 8080 后端，刷新 localhost
2. Expected: 显示「后端服务不可用」，**非** DevAuthGuide

- [ ] **Step 5: 记录验证结果（可选 commit）**

若一切通过，无需额外 commit；若有修复，按 Task 分别 commit。

---

## Spec 覆盖自检

| Spec 要求 | 对应 Task |
|---|---|
| test.properties bypass=false | Task 2 |
| dev.properties bypass=false | Task 1 |
| 删除 VITE_DEV_MP_SESSION 及注入 | Task 3 |
| auth.ts localhost 跳过 SSO | Task 5 |
| DevAuthGuide 组件 | Task 6 |
| App.vue 渲染优先级 | Task 7 |
| router 守卫 localhost 放行 | Task 7 |
| utils/devEnv.ts 复用 | Task 4 |
| 文档更新 | Task 8 |
| 验证清单 1–7 | Task 1/2/9 |

## 执行选项

Plan complete and saved to `docs/superpowers/plans/2026-07-10-test-env-real-auth.md`.

**1. Subagent-Driven（推荐）** — 每个 Task 派发独立 subagent，任务间 review，迭代快

**2. Inline Execution** — 本会话按 Task 顺序直接实现，checkpoint 处暂停确认

你想用哪种方式执行？
