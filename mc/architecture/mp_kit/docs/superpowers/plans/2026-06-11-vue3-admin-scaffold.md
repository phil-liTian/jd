# Vue3 Admin Scaffold Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Generate a complete Vue3 + unplugin-vue-router admin management system scaffold at `/Users/wangtaohua3/D/AI/MP/mp_kit/` with file-system-based routing, RBAC permission control, Element Plus UI, and Pinia state management.

**Architecture:** All routes are auto-generated at build time from `src/pages/` via unplugin-vue-router; runtime permission control is handled through `router.beforeEach` guards + sidebar menu filtering; layout selection is driven by `route.meta.layout` rendered dynamically in `App.vue`.

**Tech Stack:** Vue 3.4, Vite 5, TypeScript 5, unplugin-vue-router 0.13, Vue Router 4.4, Pinia 2.1, Element Plus 2.8, Axios 1.6, unplugin-auto-import, unplugin-vue-components, ESLint, Prettier

---

## File Map

```
mp_kit/
├── .env.development
├── .env.production
├── .eslintrc.js
├── .prettierrc
├── index.html
├── package.json
├── tsconfig.json
├── vite.config.ts
├── src/
│   ├── main.ts
│   ├── App.vue
│   ├── typed-router.d.ts          # auto-generated, add placeholder
│   ├── pages/
│   │   ├── (auth)/
│   │   │   ├── login.vue
│   │   │   └── register.vue
│   │   ├── index.vue              # redirect to /dashboard
│   │   ├── dashboard/
│   │   │   └── index.vue
│   │   ├── users/
│   │   │   ├── index.vue
│   │   │   ├── [userId].vue
│   │   │   └── create.vue
│   │   ├── roles/
│   │   │   └── index.vue
│   │   ├── 403.vue
│   │   └── [...all].vue
│   ├── layouts/
│   │   ├── DefaultLayout.vue
│   │   ├── BlankLayout.vue
│   │   └── components/
│   │       ├── Sidebar.vue
│   │       └── Header.vue
│   ├── components/
│   │   └── common/
│   │       └── SvgIcon.vue
│   ├── store/
│   │   ├── index.ts
│   │   └── modules/
│   │       └── user.ts
│   ├── api/
│   │   ├── request.ts
│   │   └── user.ts
│   ├── utils/
│   │   ├── auth.ts
│   │   ├── permissions.ts
│   │   └── menu.ts
│   ├── types/
│   │   └── global.d.ts
│   └── router/
│       └── index.ts
```

---

### Task 1: Project Init — package.json + Vite config

**Files:**
- Create: `package.json`
- Create: `vite.config.ts`
- Create: `index.html`
- Create: `tsconfig.json`
- Create: `.env.development`
- Create: `.env.production`

- [ ] **Step 1: Create package.json**

```json
{
  "name": "mp-kit",
  "version": "0.0.1",
  "private": true,
  "type": "module",
  "scripts": {
    "dev": "vite",
    "build": "vue-tsc && vite build",
    "type-check": "vue-tsc --noEmit",
    "preview": "vite preview",
    "lint": "eslint . --ext .vue,.ts,.js",
    "format": "prettier --write src/"
  },
  "dependencies": {
    "axios": "^1.6.0",
    "element-plus": "^2.8.0",
    "pinia": "^2.1.0",
    "vue": "^3.4.0",
    "vue-router": "^4.4.0"
  },
  "devDependencies": {
    "@typescript-eslint/eslint-plugin": "^7.0.0",
    "@typescript-eslint/parser": "^7.0.0",
    "@vitejs/plugin-vue": "^5.0.0",
    "eslint": "^8.57.0",
    "eslint-config-prettier": "^9.0.0",
    "eslint-plugin-vue": "^9.0.0",
    "prettier": "^3.0.0",
    "typescript": "^5.0.0",
    "unplugin-auto-import": "^0.18.0",
    "unplugin-vue-components": "^0.27.0",
    "unplugin-vue-router": "^0.13.0",
    "vite": "^5.0.0",
    "vue-tsc": "^2.0.0"
  }
}
```

- [ ] **Step 2: Create vite.config.ts**

```typescript
import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import VueRouter from 'unplugin-vue-router/vite'
import AutoImport from 'unplugin-auto-import/vite'
import Components from 'unplugin-vue-components/vite'
import { ElementPlusResolver } from 'unplugin-vue-components/resolvers'
import { resolve } from 'path'

export default defineConfig({
  plugins: [
    VueRouter({
      routesFolder: 'src/pages',
      dts: 'src/typed-router.d.ts',
      importMode: 'async',
      extendRoute(route) {
        if (!route.meta) route.meta = {}
        if (route.path !== '/login' && route.path !== '/register') {
          route.meta.requiresAuth = true
        }
      },
    }),
    vue(),
    AutoImport({
      imports: ['vue', 'vue-router', 'pinia'],
      resolvers: [ElementPlusResolver()],
      dts: 'src/auto-imports.d.ts',
    }),
    Components({
      resolvers: [ElementPlusResolver()],
      dts: 'src/components.d.ts',
    }),
  ],
  resolve: {
    alias: {
      '@': resolve(__dirname, 'src'),
    },
  },
  server: {
    proxy: {
      '/api': {
        target: 'http://localhost:3000',
        changeOrigin: true,
      },
    },
  },
})
```

- [ ] **Step 3: Create index.html**

```html
<!DOCTYPE html>
<html lang="zh-CN">
  <head>
    <meta charset="UTF-8" />
    <link rel="icon" type="image/svg+xml" href="/vite.svg" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>后台管理系统</title>
  </head>
  <body>
    <div id="app"></div>
    <script type="module" src="/src/main.ts"></script>
  </body>
</html>
```

- [ ] **Step 4: Create tsconfig.json**

```json
{
  "compilerOptions": {
    "target": "ES2020",
    "useDefineForClassFields": true,
    "lib": ["ES2020", "DOM", "DOM.Iterable"],
    "module": "ESNext",
    "skipLibCheck": true,
    "moduleResolution": "bundler",
    "allowImportingTsExtensions": true,
    "resolveJsonModule": true,
    "isolatedModules": true,
    "noEmit": true,
    "jsx": "preserve",
    "strict": true,
    "noUnusedLocals": false,
    "noUnusedParameters": false,
    "noFallthroughCasesInSwitch": true,
    "types": ["vite/client", "element-plus/global"],
    "paths": {
      "@/*": ["./src/*"]
    }
  },
  "include": ["src/**/*.ts", "src/**/*.d.ts", "src/**/*.vue", "src/typed-router.d.ts"],
  "exclude": ["node_modules", "dist"]
}
```

- [ ] **Step 5: Create .env.development**

```
VITE_API_BASE_URL=/api
VITE_APP_TITLE=后台管理系统
```

- [ ] **Step 6: Create .env.production**

```
VITE_API_BASE_URL=https://api.example.com
VITE_APP_TITLE=后台管理系统
```

- [ ] **Step 7: Create .eslintrc.js**

```javascript
module.exports = {
  root: true,
  env: { browser: true, es2020: true },
  extends: [
    'eslint:recommended',
    'plugin:@typescript-eslint/recommended',
    'plugin:vue/vue3-recommended',
    'prettier',
  ],
  parser: 'vue-eslint-parser',
  parserOptions: { parser: '@typescript-eslint/parser' },
  rules: {
    'vue/multi-word-component-names': 'off',
    '@typescript-eslint/no-explicit-any': 'warn',
  },
}
```

- [ ] **Step 8: Create .prettierrc**

```json
{
  "semi": false,
  "singleQuote": true,
  "trailingComma": "es5",
  "printWidth": 100,
  "tabWidth": 2
}
```

- [ ] **Step 9: Commit**

```bash
git init
git add package.json vite.config.ts index.html tsconfig.json .env.development .env.production .eslintrc.js .prettierrc
git commit -m "chore: initialize project config files"
```

---

### Task 2: TypeScript Types + Utilities

**Files:**
- Create: `src/types/global.d.ts`
- Create: `src/utils/auth.ts`
- Create: `src/utils/permissions.ts`
- Create: `src/utils/menu.ts`

- [ ] **Step 1: Create src/types/global.d.ts**

```typescript
export {}

declare global {
  interface UserInfo {
    id: number
    username: string
    nickname: string
    avatar?: string
    roles: string[]
    permissions: string[]
  }

  interface MenuItem {
    path: string
    name: string
    meta: {
      title: string
      icon?: string
      permission?: string
      hidden?: boolean
    }
    children?: MenuItem[]
  }

  interface LoginForm {
    username: string
    password: string
  }

  interface LoginResult {
    token: string
    userInfo: UserInfo
  }
}
```

- [ ] **Step 2: Create src/utils/auth.ts**

```typescript
const TOKEN_KEY = 'mp_kit_token'

export function getToken(): string | null {
  return localStorage.getItem(TOKEN_KEY)
}

export function setToken(token: string): void {
  localStorage.setItem(TOKEN_KEY, token)
}

export function removeToken(): void {
  localStorage.removeItem(TOKEN_KEY)
}
```

- [ ] **Step 3: Create src/utils/permissions.ts**

```typescript
export function hasPermission(userPermissions: string[], required: string): boolean {
  return userPermissions.includes(required)
}

export function hasRole(userRoles: string[], role: string): boolean {
  return userRoles.includes(role)
}
```

- [ ] **Step 4: Create src/utils/menu.ts**

```typescript
import type { RouteRecordRaw } from 'vue-router'

export function generateMenuTree(routes: RouteRecordRaw[], permissions: string[]): MenuItem[] {
  const hasPermission = (route: RouteRecordRaw): boolean => {
    const required = route.meta?.permission as string | undefined
    if (!required) return true
    return permissions.includes(required)
  }

  const filterRoutes = (routeList: RouteRecordRaw[]): MenuItem[] => {
    return routeList
      .filter(route => !route.meta?.hidden && route.meta?.title && hasPermission(route))
      .map(route => ({
        path: route.path,
        name: route.name as string,
        meta: {
          title: route.meta?.title as string,
          icon: route.meta?.icon as string | undefined,
          permission: route.meta?.permission as string | undefined,
          hidden: route.meta?.hidden as boolean | undefined,
        },
        children: route.children ? filterRoutes(route.children) : undefined,
      }))
      .filter(menu => !menu.children || menu.children.length > 0)
  }

  return filterRoutes(routes)
}
```

- [ ] **Step 5: Commit**

```bash
git add src/types/ src/utils/
git commit -m "feat: add global types and utility functions"
```

---

### Task 3: API Layer — request.ts + user.ts

**Files:**
- Create: `src/api/request.ts`
- Create: `src/api/user.ts`

- [ ] **Step 1: Create src/api/request.ts**

```typescript
import axios, { type AxiosInstance, type AxiosRequestConfig, type AxiosResponse } from 'axios'
import { ElMessage } from 'element-plus'
import { getToken, removeToken } from '@/utils/auth'

const request: AxiosInstance = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL as string,
  timeout: 15000,
})

request.interceptors.request.use((config) => {
  const token = getToken()
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

request.interceptors.response.use(
  (response: AxiosResponse) => response.data,
  (error) => {
    if (error.response?.status === 401) {
      removeToken()
      window.location.href = '/login'
    } else {
      ElMessage.error(error.response?.data?.message || '请求失败')
    }
    return Promise.reject(error)
  }
)

export default request
```

- [ ] **Step 2: Create src/api/user.ts**

```typescript
import request from './request'

export function loginApi(data: LoginForm): Promise<LoginResult> {
  return request.post('/user/login', data)
}

export function getUserInfoApi(): Promise<UserInfo> {
  return request.get('/user/info')
}

export function logoutApi(): Promise<void> {
  return request.post('/user/logout')
}
```

- [ ] **Step 3: Commit**

```bash
git add src/api/
git commit -m "feat: add axios request wrapper and user API"
```

---

### Task 4: Pinia Store

**Files:**
- Create: `src/store/index.ts`
- Create: `src/store/modules/user.ts`

- [ ] **Step 1: Create src/store/modules/user.ts**

```typescript
import { defineStore } from 'pinia'
import { loginApi, getUserInfoApi, logoutApi } from '@/api/user'
import { getToken, setToken, removeToken } from '@/utils/auth'

interface UserState {
  token: string | null
  userInfo: UserInfo | null
  permissions: string[]
}

export const useUserStore = defineStore('user', {
  state: (): UserState => ({
    token: getToken(),
    userInfo: null,
    permissions: [],
  }),

  getters: {
    isLoggedIn: (state) => !!state.token,
  },

  actions: {
    async login(loginForm: LoginForm): Promise<void> {
      const res = await loginApi(loginForm)
      this.token = res.token
      setToken(res.token)
      this.userInfo = res.userInfo
      this.permissions = res.userInfo.permissions || []
    },

    async fetchUserInfo(): Promise<void> {
      const res = await getUserInfoApi()
      this.userInfo = res
      this.permissions = res.permissions || []
    },

    hasPermission(permission: string): boolean {
      if (this.userInfo?.roles?.includes('admin')) return true
      return this.permissions.includes(permission)
    },

    async logout(): Promise<void> {
      try {
        await logoutApi()
      } finally {
        this.token = null
        this.userInfo = null
        this.permissions = []
        removeToken()
      }
    },
  },
})
```

- [ ] **Step 2: Create src/store/index.ts**

```typescript
import { createPinia } from 'pinia'

export const pinia = createPinia()

export { useUserStore } from './modules/user'
```

- [ ] **Step 3: Commit**

```bash
git add src/store/
git commit -m "feat: add Pinia user store with login/logout/permission"
```

---

### Task 5: Router — guards + instance

**Files:**
- Create: `src/router/index.ts`

- [ ] **Step 1: Create src/router/index.ts**

```typescript
import { createRouter, createWebHistory } from 'vue-router'
import { routes } from 'vue-router/auto-routes'
import { useUserStore } from '@/store/modules/user'
import { ElMessage } from 'element-plus'

const customRoutes = [
  {
    path: '/403',
    name: 'Forbidden',
    component: () => import('@/pages/403.vue'),
    meta: { title: '无权限访问', hidden: true, requiresAuth: false },
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes: [...routes, ...customRoutes],
})

const whiteList = ['/login', '/register', '/403']

router.beforeEach(async (to, _from, next) => {
  const userStore = useUserStore()
  const hasToken = !!userStore.token

  if (whiteList.includes(to.path)) {
    if (hasToken && to.path === '/login') {
      next('/')
    } else {
      next()
    }
    return
  }

  if (!hasToken) {
    next(`/login?redirect=${to.path}`)
    return
  }

  if (!userStore.userInfo) {
    try {
      await userStore.fetchUserInfo()
      next({ ...to, replace: true })
    } catch {
      userStore.logout()
      next(`/login?redirect=${to.path}`)
    }
    return
  }

  const requiredPermission = to.meta?.permission as string | undefined
  if (requiredPermission && !userStore.hasPermission(requiredPermission)) {
    ElMessage.warning('无权访问该页面')
    next('/403')
    return
  }

  next()
})

export default router
```

- [ ] **Step 2: Commit**

```bash
git add src/router/
git commit -m "feat: add router with auth guard and permission check"
```

---

### Task 6: Layout Components

**Files:**
- Create: `src/layouts/components/Header.vue`
- Create: `src/layouts/components/Sidebar.vue`
- Create: `src/layouts/DefaultLayout.vue`
- Create: `src/layouts/BlankLayout.vue`

- [ ] **Step 1: Create src/layouts/components/Header.vue**

```vue
<template>
  <el-header class="layout-header">
    <div class="header-left">
      <el-icon class="collapse-btn" @click="emit('toggle-collapse')">
        <Fold v-if="!collapsed" />
        <Expand v-else />
      </el-icon>
    </div>
    <div class="header-right">
      <el-dropdown @command="handleCommand">
        <span class="user-info">
          <el-avatar :size="32" :src="userStore.userInfo?.avatar" />
          <span class="username">{{ userStore.userInfo?.nickname || userStore.userInfo?.username }}</span>
          <el-icon><ArrowDown /></el-icon>
        </span>
        <template #dropdown>
          <el-dropdown-menu>
            <el-dropdown-item command="logout">退出登录</el-dropdown-item>
          </el-dropdown-menu>
        </template>
      </el-dropdown>
    </div>
  </el-header>
</template>

<script setup lang="ts">
import { ArrowDown, Fold, Expand } from '@element-plus/icons-vue'
import { useUserStore } from '@/store/modules/user'
import { useRouter } from 'vue-router'

const props = defineProps<{ collapsed: boolean }>()
const emit = defineEmits<{ 'toggle-collapse': [] }>()
const userStore = useUserStore()
const router = useRouter()

async function handleCommand(command: string) {
  if (command === 'logout') {
    await userStore.logout()
    router.push('/login')
  }
}
</script>

<style scoped>
.layout-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  background: #fff;
  border-bottom: 1px solid #e4e7ed;
  padding: 0 16px;
}
.collapse-btn {
  font-size: 20px;
  cursor: pointer;
}
.header-right {
  display: flex;
  align-items: center;
}
.user-info {
  display: flex;
  align-items: center;
  gap: 8px;
  cursor: pointer;
}
.username {
  font-size: 14px;
}
</style>
```

- [ ] **Step 2: Create src/layouts/components/Sidebar.vue**

```vue
<template>
  <el-aside :width="collapsed ? '64px' : '220px'" class="layout-aside">
    <div class="logo">
      <span v-if="!collapsed" class="logo-text">管理系统</span>
    </div>
    <el-scrollbar>
      <el-menu
        :default-active="activeMenu"
        :collapse="collapsed"
        :collapse-transition="false"
        router
        background-color="#304156"
        text-color="#bfcbd9"
        active-text-color="#409eff"
      >
        <template v-for="item in menuList" :key="item.path">
          <el-sub-menu v-if="item.children && item.children.length" :index="item.path">
            <template #title>
              <el-icon v-if="item.meta.icon"><component :is="item.meta.icon" /></el-icon>
              <span>{{ item.meta.title }}</span>
            </template>
            <el-menu-item v-for="child in item.children" :key="child.path" :index="child.path">
              <el-icon v-if="child.meta.icon"><component :is="child.meta.icon" /></el-icon>
              <template #title>{{ child.meta.title }}</template>
            </el-menu-item>
          </el-sub-menu>
          <el-menu-item v-else :index="item.path">
            <el-icon v-if="item.meta.icon"><component :is="item.meta.icon" /></el-icon>
            <template #title>{{ item.meta.title }}</template>
          </el-menu-item>
        </template>
      </el-menu>
    </el-scrollbar>
  </el-aside>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { routes } from 'vue-router/auto-routes'
import { useUserStore } from '@/store/modules/user'
import { generateMenuTree } from '@/utils/menu'

defineProps<{ collapsed: boolean }>()

const route = useRoute()
const userStore = useUserStore()

const activeMenu = computed(() => route.path)

const menuList = computed(() =>
  generateMenuTree(routes as any, userStore.permissions)
)
</script>

<style scoped>
.layout-aside {
  background-color: #304156;
  transition: width 0.28s;
  overflow: hidden;
}
.logo {
  height: 60px;
  display: flex;
  align-items: center;
  justify-content: center;
  background-color: #263445;
}
.logo-text {
  color: #fff;
  font-size: 18px;
  font-weight: bold;
}
</style>
```

- [ ] **Step 3: Create src/layouts/DefaultLayout.vue**

```vue
<template>
  <el-container class="layout-container">
    <Sidebar :collapsed="collapsed" />
    <el-container>
      <Header :collapsed="collapsed" @toggle-collapse="collapsed = !collapsed" />
      <el-main>
        <slot />
      </el-main>
    </el-container>
  </el-container>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import Sidebar from './components/Sidebar.vue'
import Header from './components/Header.vue'

const collapsed = ref(false)
</script>

<style scoped>
.layout-container {
  height: 100vh;
}
</style>
```

- [ ] **Step 4: Create src/layouts/BlankLayout.vue**

```vue
<template>
  <slot />
</template>
```

- [ ] **Step 5: Commit**

```bash
git add src/layouts/
git commit -m "feat: add default and blank layouts with sidebar and header"
```

---

### Task 7: App Entry — main.ts + App.vue

**Files:**
- Create: `src/main.ts`
- Create: `src/App.vue`

- [ ] **Step 1: Create src/main.ts**

```typescript
import { createApp } from 'vue'
import ElementPlus from 'element-plus'
import 'element-plus/dist/index.css'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
import App from './App.vue'
import router from './router'
import { pinia } from './store'

const app = createApp(App)

for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}

app.use(pinia)
app.use(router)
app.use(ElementPlus)
app.mount('#app')
```

- [ ] **Step 2: Create src/App.vue**

```vue
<template>
  <component :is="layoutComponent">
    <RouterView />
  </component>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import BlankLayout from '@/layouts/BlankLayout.vue'

const route = useRoute()

const layoutComponent = computed(() => {
  const layout = route.meta?.layout as string | undefined
  if (layout === 'blank' || !route.meta?.requiresAuth) return BlankLayout
  return DefaultLayout
})
</script>

<style>
* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}
body {
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif;
}
</style>
```

- [ ] **Step 3: Commit**

```bash
git add src/main.ts src/App.vue
git commit -m "feat: add app entry point and dynamic layout wrapper"
```

---

### Task 8: Page Components — Auth Pages

**Files:**
- Create: `src/pages/(auth)/login.vue`
- Create: `src/pages/(auth)/register.vue`

- [ ] **Step 1: Create src/pages/(auth)/login.vue**

```vue
<template>
  <div class="login-container">
    <el-card class="login-card">
      <h2 class="login-title">后台管理系统</h2>
      <el-form
        ref="formRef"
        :model="form"
        :rules="rules"
        label-width="0"
        @keyup.enter="handleLogin"
      >
        <el-form-item prop="username">
          <el-input
            v-model="form.username"
            placeholder="用户名"
            :prefix-icon="User"
            size="large"
          />
        </el-form-item>
        <el-form-item prop="password">
          <el-input
            v-model="form.password"
            type="password"
            placeholder="密码"
            :prefix-icon="Lock"
            show-password
            size="large"
          />
        </el-form-item>
        <el-form-item>
          <el-button
            type="primary"
            size="large"
            :loading="loading"
            class="login-btn"
            @click="handleLogin"
          >
            登录
          </el-button>
        </el-form-item>
      </el-form>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { User, Lock } from '@element-plus/icons-vue'
import type { FormInstance, FormRules } from 'element-plus'
import { useUserStore } from '@/store/modules/user'

const router = useRouter()
const route = useRoute()
const userStore = useUserStore()

const formRef = ref<FormInstance>()
const loading = ref(false)
const form = reactive<LoginForm>({ username: '', password: '' })

const rules: FormRules = {
  username: [{ required: true, message: '请输入用户名', trigger: 'blur' }],
  password: [{ required: true, message: '请输入密码', trigger: 'blur' }],
}

async function handleLogin() {
  await formRef.value?.validate(async (valid) => {
    if (!valid) return
    loading.value = true
    try {
      await userStore.login(form)
      const redirect = (route.query.redirect as string) || '/'
      router.push(redirect)
    } finally {
      loading.value = false
    }
  })
}
</script>

<route lang="json5">
{
  meta: {
    title: '登录',
    layout: 'blank',
    requiresAuth: false
  }
}
</route>

<style scoped>
.login-container {
  height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}
.login-card {
  width: 400px;
}
.login-title {
  text-align: center;
  margin-bottom: 24px;
  color: #303133;
}
.login-btn {
  width: 100%;
}
</style>
```

- [ ] **Step 2: Create src/pages/(auth)/register.vue**

```vue
<template>
  <div class="register-container">
    <el-card class="register-card">
      <h2 class="register-title">注册账号</h2>
      <el-form ref="formRef" :model="form" :rules="rules" label-width="0">
        <el-form-item prop="username">
          <el-input v-model="form.username" placeholder="用户名" size="large" />
        </el-form-item>
        <el-form-item prop="password">
          <el-input v-model="form.password" type="password" placeholder="密码" show-password size="large" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" size="large" class="register-btn" @click="handleRegister">
            注册
          </el-button>
        </el-form-item>
        <el-form-item>
          <el-link href="/login" type="primary">已有账号？去登录</el-link>
        </el-form-item>
      </el-form>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import type { FormInstance, FormRules } from 'element-plus'

const formRef = ref<FormInstance>()
const form = reactive({ username: '', password: '' })

const rules: FormRules = {
  username: [{ required: true, message: '请输入用户名', trigger: 'blur' }],
  password: [{ required: true, min: 6, message: '密码至少6位', trigger: 'blur' }],
}

async function handleRegister() {
  await formRef.value?.validate((valid) => {
    if (!valid) return
    // TODO: call register API
  })
}
</script>

<route lang="json5">
{
  meta: {
    title: '注册',
    layout: 'blank',
    requiresAuth: false
  }
}
</route>

<style scoped>
.register-container {
  height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}
.register-card {
  width: 400px;
}
.register-title {
  text-align: center;
  margin-bottom: 24px;
}
.register-btn {
  width: 100%;
}
</style>
```

- [ ] **Step 3: Commit**

```bash
git add src/pages/
git commit -m "feat: add login and register pages"
```

---

### Task 9: Page Components — Admin Pages

**Files:**
- Create: `src/pages/index.vue`
- Create: `src/pages/dashboard/index.vue`
- Create: `src/pages/users/index.vue`
- Create: `src/pages/users/[userId].vue`
- Create: `src/pages/users/create.vue`
- Create: `src/pages/roles/index.vue`
- Create: `src/pages/403.vue`
- Create: `src/pages/[...all].vue`

- [ ] **Step 1: Create src/pages/index.vue** (redirect to dashboard)

```vue
<script setup lang="ts">
import { useRouter } from 'vue-router'
const router = useRouter()
router.replace('/dashboard')
</script>
```

- [ ] **Step 2: Create src/pages/dashboard/index.vue**

```vue
<template>
  <div class="dashboard-page">
    <h1>仪表盘</h1>
    <el-row :gutter="20" class="stat-row">
      <el-col :span="6" v-for="stat in stats" :key="stat.label">
        <el-card shadow="hover">
          <div class="stat-card">
            <div class="stat-value">{{ stat.value }}</div>
            <div class="stat-label">{{ stat.label }}</div>
          </div>
        </el-card>
      </el-col>
    </el-row>
  </div>
</template>

<script setup lang="ts">
const stats = [
  { label: '用户总数', value: '1,234' },
  { label: '今日活跃', value: '56' },
  { label: '角色数量', value: '8' },
  { label: '权限项目', value: '42' },
]
</script>

<route lang="json5">
{
  meta: {
    title: '仪表盘',
    icon: 'Odometer',
    requiresAuth: true
  }
}
</route>

<style scoped>
.dashboard-page {
  padding: 20px;
}
.stat-row {
  margin-top: 20px;
}
.stat-card {
  text-align: center;
}
.stat-value {
  font-size: 28px;
  font-weight: bold;
  color: #409eff;
}
.stat-label {
  margin-top: 8px;
  color: #909399;
}
</style>
```

- [ ] **Step 3: Create src/pages/users/index.vue**

```vue
<template>
  <div class="page-container">
    <div class="page-header">
      <h2>用户管理</h2>
      <el-button type="primary" @click="$router.push('/users/create')">新增用户</el-button>
    </div>
    <el-table :data="tableData" stripe border style="width: 100%">
      <el-table-column prop="id" label="ID" width="80" />
      <el-table-column prop="username" label="用户名" />
      <el-table-column prop="nickname" label="昵称" />
      <el-table-column prop="roles" label="角色" />
      <el-table-column label="操作" width="180">
        <template #default="{ row }">
          <el-button size="small" @click="$router.push(`/users/${row.id}`)">查看</el-button>
          <el-button size="small" type="danger" @click="handleDelete(row.id)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'

const tableData = ref([
  { id: 1, username: 'admin', nickname: '超级管理员', roles: 'admin' },
  { id: 2, username: 'user1', nickname: '普通用户', roles: 'user' },
])

async function handleDelete(id: number) {
  await ElMessageBox.confirm('确认删除该用户吗？', '提示', { type: 'warning' })
  ElMessage.success(`删除用户 ${id} 成功（模拟）`)
}
</script>

<route lang="json5">
{
  meta: {
    title: '用户管理',
    icon: 'User',
    permission: 'user:list',
    requiresAuth: true
  }
}
</route>

<style scoped>
.page-container {
  padding: 20px;
}
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}
</style>
```

- [ ] **Step 4: Create src/pages/users/[userId].vue**

```vue
<template>
  <div class="page-container">
    <el-page-header @back="$router.back()" title="返回" content="用户详情" />
    <el-descriptions :column="2" border class="detail-card">
      <el-descriptions-item label="用户ID">{{ userId }}</el-descriptions-item>
      <el-descriptions-item label="用户名">admin</el-descriptions-item>
      <el-descriptions-item label="昵称">超级管理员</el-descriptions-item>
      <el-descriptions-item label="角色">admin</el-descriptions-item>
    </el-descriptions>
  </div>
</template>

<script setup lang="ts">
import { useRoute } from 'vue-router'

const route = useRoute()
const userId = route.params.userId
</script>

<route lang="json5">
{
  meta: {
    title: '用户详情',
    permission: 'user:detail',
    requiresAuth: true,
    hidden: true
  }
}
</route>

<style scoped>
.page-container {
  padding: 20px;
}
.detail-card {
  margin-top: 20px;
}
</style>
```

- [ ] **Step 5: Create src/pages/users/create.vue**

```vue
<template>
  <div class="page-container">
    <el-page-header @back="$router.back()" title="返回" content="新增用户" />
    <el-form ref="formRef" :model="form" :rules="rules" label-width="100px" class="create-form">
      <el-form-item label="用户名" prop="username">
        <el-input v-model="form.username" />
      </el-form-item>
      <el-form-item label="密码" prop="password">
        <el-input v-model="form.password" type="password" show-password />
      </el-form-item>
      <el-form-item label="昵称" prop="nickname">
        <el-input v-model="form.nickname" />
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="handleSubmit">提交</el-button>
        <el-button @click="$router.back()">取消</el-button>
      </el-form-item>
    </el-form>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'

const router = useRouter()
const formRef = ref<FormInstance>()
const form = reactive({ username: '', password: '', nickname: '' })

const rules: FormRules = {
  username: [{ required: true, message: '请输入用户名', trigger: 'blur' }],
  password: [{ required: true, min: 6, message: '密码至少6位', trigger: 'blur' }],
}

async function handleSubmit() {
  await formRef.value?.validate((valid) => {
    if (!valid) return
    ElMessage.success('创建用户成功（模拟）')
    router.push('/users')
  })
}
</script>

<route lang="json5">
{
  meta: {
    title: '新增用户',
    permission: 'user:add',
    requiresAuth: true,
    hidden: true
  }
}
</route>

<style scoped>
.page-container {
  padding: 20px;
}
.create-form {
  max-width: 500px;
  margin-top: 20px;
}
</style>
```

- [ ] **Step 6: Create src/pages/roles/index.vue**

```vue
<template>
  <div class="page-container">
    <h2>角色管理</h2>
    <el-table :data="roles" stripe border style="width: 100%; margin-top: 16px">
      <el-table-column prop="id" label="ID" width="80" />
      <el-table-column prop="name" label="角色名称" />
      <el-table-column prop="code" label="角色标识" />
      <el-table-column prop="description" label="描述" />
    </el-table>
  </div>
</template>

<script setup lang="ts">
const roles = [
  { id: 1, name: '超级管理员', code: 'admin', description: '拥有所有权限' },
  { id: 2, name: '普通用户', code: 'user', description: '基础查看权限' },
]
</script>

<route lang="json5">
{
  meta: {
    title: '角色管理',
    icon: 'Avatar',
    permission: 'role:list',
    requiresAuth: true
  }
}
</route>

<style scoped>
.page-container {
  padding: 20px;
}
</style>
```

- [ ] **Step 7: Create src/pages/403.vue**

```vue
<template>
  <el-result icon="warning" title="403" sub-title="抱歉，您没有权限访问该页面">
    <template #extra>
      <el-button type="primary" @click="$router.push('/')">回到首页</el-button>
    </template>
  </el-result>
</template>

<route lang="json5">
{
  meta: {
    title: '无权限',
    layout: 'blank',
    requiresAuth: false,
    hidden: true
  }
}
</route>
```

- [ ] **Step 8: Create src/pages/[...all].vue**

```vue
<template>
  <el-result icon="404" title="404" sub-title="抱歉，您访问的页面不存在">
    <template #extra>
      <el-button type="primary" @click="$router.push('/')">回到首页</el-button>
    </template>
  </el-result>
</template>

<route lang="json5">
{
  meta: {
    title: '页面不存在',
    layout: 'blank',
    requiresAuth: false,
    hidden: true
  }
}
</route>
```

- [ ] **Step 9: Commit**

```bash
git add src/pages/
git commit -m "feat: add all admin and error page components"
```

---

### Task 10: Install dependencies and verify build

**Files:** none (verification only)

- [ ] **Step 1: Install dependencies**

```bash
cd /Users/wangtaohua3/D/AI/MP/mp_kit
npm install
```

Expected: dependencies installed with no errors, `node_modules/` created.

- [ ] **Step 2: Run type check**

```bash
npm run type-check
```

Expected: no TypeScript errors (or only minor `any` warnings from auto-generated files).

Note: `src/typed-router.d.ts` is auto-generated on first `npm run dev` — type-check may warn about it until then.

- [ ] **Step 3: Run dev server**

```bash
npm run dev
```

Expected: Vite starts, outputs a local URL (e.g. `http://localhost:5173`), generates `src/typed-router.d.ts` automatically.

- [ ] **Step 4: Verify login page loads at http://localhost:5173/login**

Open browser, confirm login form renders, no console errors.

- [ ] **Step 5: Final commit**

```bash
git add .
git commit -m "chore: add generated type files and lock file"
```
