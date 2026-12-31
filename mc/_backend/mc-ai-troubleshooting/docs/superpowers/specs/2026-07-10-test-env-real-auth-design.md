# 测试/开发环境真实鉴权设计

## 背景

当前认证存在两套「默认值旁路」，与生产行为不一致：

| 层级 | 机制 | 问题 |
|---|---|---|
| 后端 test profile | `test.properties` 中 `auth.bypass.enabled=true`，假操作人 `2/user` | 测试部署无需真实 SSO 即可使用系统 |
| 后端 dev profile | `dev.properties` 中 `auth.bypass.enabled=true`，假操作人 `66666/zzw` | 本地后端跳过 `LoginInterceptor` |
| 前端本地开发 | `.env.development` 写死 `VITE_DEV_MP_SESSION`，自动注入 cookie | 免登录，且 session 值可能泄漏进 git |

2026-07-07 `dev-auth-bypass` 设计原意是 **仅 dev profile 旁路**、test/product 为 `false`，但 `test.properties` 实际配成了 `true`。

## 目标

1. **测试部署环境**（`-Ptest` / K8s / `mp-t.mallcoo.cn`）强制 mpuser 真实鉴权，与生产一致
2. **本地开发**（`-Pdev` + `npm run dev`）同样走真实鉴权，关闭后端 bypass
3. **移除** `.env.development` 的 `VITE_DEV_MP_SESSION` 及自动 cookie 注入逻辑
4. **localhost 开发**：开发者 SSO 登录后，通过 DevTools **手动粘贴** `mp_session` 到 localhost Cookies（不写死默认值）

## 非目标

- 不改造 passport / mpuser 服务端
- 不做 hosts + 子域名方案（运维成本高，本期不做）
- 不删除后端 bypass **代码**（`WebAppConfig` / `CurrentUserResolver` 保留，仅 dev/test profile 配 `false`）
- 不改变生产（`product.properties` 已是 `auth.bypass.enabled=false`）

## 约束

- `mp_session` 为 HttpOnly、域 `.mallcoo.cn` 的 cookie；`localhost:5173` 无法通过 SSO 回调自动获得 cookie
- localhost 若仍自动跳 SSO，登录回调后仍无 cookie → **死循环**；必须在 localhost DEV 跳过 SSO 跳转
- 本地后端关闭 bypass 后，需能访问 `mpauth.service-t.mallcoo.cn`（VPN/内网）

## 方案选型

| 方案 | 说明 | 结论 |
|---|---|---|
| A. 纯配置收口 | 关 bypass、删 env，保留 SSO 跳转 | ❌ localhost 死循环 |
| B. 配置 + 本地引导页 | A + localhost 未登录展示手动粘贴指引 | ✅ **采用** |
| C. hosts 子域名 | `local.mp-t.mallcoo.cn → 127.0.0.1` | ❌ 需 passport 白名单 |

---

## 后端变更

### 配置

`dev.properties` 与 `test.properties` 对齐：

```properties
# dev 认证旁路：关闭，走 mpuser 真实鉴权
auth.bypass.enabled=false
dev.user.operator-id=
dev.user.operator-name=
```

`product.properties` 不变（已是 `false`）。

### 运行时行为

- `WebAppConfig`：正常注册 `LoginInterceptor`，拦截 `/**`
- `CurrentUserResolver`：从 `AuthContextUtil.getCurrentUser()` 取真实 `CMSUserDTO`
- `AuthController /api/auth/me`：返回真实用户信息（id/name/realName/mallId/mallIdList/avatar）
- 未登录请求：HTTP 200 + `{m:1001|1002,e:"..."}`

### 构建验证

```bash
mvn clean package -pl mc-gateway -am -Ptest -DskipTests
unzip -p mc-gateway/target/mc-gateway-1.0.0-SNAPSHOT.jar BOOT-INF/classes/application.properties | grep auth.bypass
# 期望：mallcoo.auth.bypass.enabled=false
```

dev profile 同样验证。

---

## 前端变更

### 删除项

| 文件 | 操作 |
|---|---|
| `mc-frontend/.env.development` | 删除 `VITE_DEV_MP_SESSION` 行（保留 `VITE_LOGIN`） |
| `mc-frontend/src/dev/devMpSessionCookie.ts` | 删除整个文件 |
| `mc-frontend/src/main.ts` | 删除 `import('./dev/devMpSessionCookie')` 动态加载 |
| `mc-frontend/src/vite-env.d.ts` | 删除 `VITE_DEV_MP_SESSION` 类型声明 |

### auth.ts 改造

`handleAuthFailure()` 增加 localhost 判断：

```typescript
function isLocalDev(): boolean {
  return import.meta.env.DEV
    && (location.hostname === 'localhost' || location.hostname === '127.0.0.1')
}

function handleAuthFailure() {
  currentUser.value = null
  localStorage.removeItem(USER_KEY)
  if (isLocalDev()) return  // localhost DEV：不跳 SSO，由 DevAuthGuide 接管
  redirectToSso()
}
```

### 新增 DevAuthGuide 组件

**路径**：`mc-frontend/src/components/DevAuthGuide.vue`

**触发条件**（`App.vue` 渲染逻辑，同时满足）：
- `import.meta.env.DEV === true`
- `location.hostname` 为 `localhost` 或 `127.0.0.1`
- `!auth.isLoggedIn()` 且 `!auth.backendError`

**展示内容**（有序步骤）：
1. 浏览器打开 `https://mp-t.mallcoo.cn`，完成 passport 登录
2. DevTools → Application → Cookies → 复制 `mp_session` 值
3. 回到 `http://localhost:5173`，在同域名下新增 Cookie：`mp_session`（Path=`/`，不设 Domain）
4. 点击「刷新重试」或 F5

**组件约束**：
- 纯展示 + `location.reload()`，不读剪贴板、不写 cookie
- 仅 DEV 模式引用（`import.meta.env.DEV` 编译期 tree-shake，staging/production 无此组件）

**过期 cookie 提示**：若已粘贴仍鉴权失败，文案提示「cookie 可能已过期，请重新从 mp-t 复制」。

### App.vue 渲染优先级

```
backendError          → 「后端服务不可用」卡片
DEV + localhost + 未登录 → DevAuthGuide
其他未登录（mp-t/生产）  → router 守卫已跳 SSO，router-view 不渲染
已登录                → router-view 正常
```

### 路由守卫

`router.ts` `beforeEach` 调整：

```typescript
await auth.init()
if (auth.isLoggedIn()) return true
if (auth.backendError) return true
// localhost DEV 未登录：放行，App.vue 渲染 DevAuthGuide
if (import.meta.env.DEV && isLocalhost()) return true
return false  // 非 localhost：handleAuthFailure 已跳 SSO
```

`isLocalhost()` 与 `auth.ts` 内判断保持一致（可抽到 `utils/devEnv.ts` 复用）。

---

## 鉴权流程

### 测试部署（mp-t.mallcoo.cn）

```
访问页面 → auth.init() → GET /auth/me
  ├─ 200 → 正常使用（cookie 域 .mallcoo.cn 自动携带）
  └─ 1001/1002 → redirectToSso() → passport 登录 → 回调 → 正常使用
```

### 本地开发（localhost:5173）

```
访问页面 → auth.init() → GET /auth/me
  ├─ 200 → 正常使用
  ├─ 网络错误 → backendError 提示
  └─ 1001/1002 → 不跳 SSO → DevAuthGuide
       → 开发者手动粘贴 mp_session → 刷新 → auth.init() → 200
```

---

## 不变项

- `.env.staging` / `.env.production`：仅 `VITE_LOGIN`，无 session 写死
- `build:test` / `build:product` 产物不含 `DevAuthGuide` 逻辑（DEV 编译期剔除）
- axios `withCredentials: true` 不变
- 响应拦截器 1001/1002 处理不变（localhost 时 `handleAuthFailure` 不跳转）
- `AGENTS.md` 提交红线：`dev.properties` 仍不进 git（已有规则）

---

## 文档更新

| 文档 | 变更 |
|---|---|
| `docs/部署配置.md` §3.2 | 删除 `VITE_DEV_MP_SESSION` 说明；补充 localhost 手动 cookie 四步 |
| `CLAUDE.md` Authentication Flow | 同步：dev 不再写死 mp_session；localhost 手动粘贴 |
| `docs/前端设计.md` | 删除 VITE_DEV_MP_SESSION 相关描述 |

---

## 验证清单

| # | 场景 | 期望 |
|---|---|---|
| 1 | `-Ptest` 构建 jar | `mallcoo.auth.bypass.enabled=false` |
| 2 | `-Pdev` 构建 jar | `mallcoo.auth.bypass.enabled=false` |
| 3 | 测试域未登录访问 | 跳 `passport.mp-t.mallcoo.cn`，登录后正常 |
| 4 | localhost 无 cookie | 显示 DevAuthGuide，不跳 SSO |
| 5 | localhost 粘贴有效 cookie | `/auth/me` 返回真实用户，正常使用 |
| 6 | localhost 8080 未启动 | 显示「后端服务不可用」，非引导页 |
| 7 | `build:test` 产物 | 无 `VITE_DEV_MP_SESSION`、无 DevAuthGuide 字符串 |

---

## 风险与缓解

| 风险 | 缓解 |
|---|---|
| 本地无法连 mpauth | 文档说明需 VPN；`backendError` 与鉴权失败 UI 分离 |
| 开发者不熟悉手动粘 cookie | DevAuthGuide 分步图文指引 |
| test.properties 被误改回 bypass | 构建验证脚本 / CI 检查 jar 内 bypass=false |
| cookie 过期频繁重粘 | 引导页提示过期重粘；mp_session 有效期通常 24h+ |
