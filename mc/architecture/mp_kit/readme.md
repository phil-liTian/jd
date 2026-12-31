以下是整合 **unplugin-vue-router** 的 Vue3 后台管理系统脚手架完整规范。与上一版相比，核心变化在于 **路由完全基于文件系统生成，不再需要手动编写路由配置**，同时保持了动态权限菜单、RBAC 权限控制等后台管理系统的核心能力。

---

# Vue3 + unplugin-vue-router 后台管理系统脚手架规范


## 一、技术栈清单

| 类别 | 技术 | 版本要求 |
|------|------|----------|
| 框架 | Vue 3 | ^3.4.0 |
| 构建工具 | Vite | ^5.0.0 |
| 路由 | Vue Router + unplugin-vue-router | vue-router ^4.4.0, unplugin-vue-router ^0.13.0 |
| 状态管理 | Pinia | ^2.1.0 |
| UI 组件库 | Element Plus | ^2.8.0 |
| 语言 | TypeScript | ^5.0.0 |
| HTTP 请求 | Axios | ^1.6.0 |
| 自动导入 | unplugin-auto-import / unplugin-vue-components | 可选 |


## 二、项目目录结构

```
project/
├── .env.development              # 开发环境变量
├── .env.production               # 生产环境变量
├── .eslintrc.js                  # ESLint 配置
├── .prettierrc                   # Prettier 配置
├── index.html
├── package.json
├── tsconfig.json                 # TypeScript 配置（需包含 typed-router.d.ts）
├── vite.config.ts                # Vite 配置
├── src/
│   ├── main.ts                   # 应用入口
│   ├── App.vue                   # 根组件
│   ├── pages/                    # ⭐ 页面组件目录（路由自动生成）
│   │   ├── (auth)/               # 路由组：认证相关（不反映在 URL）
│   │   │   ├── login.vue         # /login
│   │   │   └── register.vue      # /register
│   │   ├── (admin)/              # 路由组：管理后台（统一布局）
│   │   │   └── ...
│   │   ├── dashboard/
│   │   │   └── index.vue         # /dashboard
│   │   ├── users/
│   │   │   ├── index.vue         # /users
│   │   │   ├── [id].vue          # /users/:id
│   │   │   └── create.vue        # /users/create
│   │   ├── roles/
│   │   │   └── index.vue         # /roles
│   │   └── [...all].vue          # 404 兜底路由
│   ├── api/                      # API 请求模块
│   │   ├── request.ts            # Axios 封装（拦截器）
│   │   ├── user.ts               # 用户相关接口
│   │   ├── menu.ts               # 菜单/权限接口
│   │   └── modules/              # 按业务模块拆分
│   ├── layouts/                  # 布局组件（手动定义，非自动路由）
│   │   ├── DefaultLayout.vue     # 默认后台布局（侧边栏+头部）
│   │   ├── BlankLayout.vue       # 空白布局（登录页等）
│   │   └── components/
│   │       ├── Sidebar.vue       # 侧边菜单组件
│   │       └── Header.vue        # 头部导航组件
│   ├── components/               # 公共业务组件
│   │   ├── common/               # 通用组件
│   │   └── business/             # 业务组件
│   ├── store/                    # Pinia 状态管理
│   │   ├── index.ts
│   │   └── modules/
│   │       └── user.ts           # 用户状态（token/权限/用户信息）
│   ├── utils/                    # 工具函数
│   │   ├── auth.ts               # Token 存储
│   │   ├── permissions.ts        # 权限检查
│   │   └── request.ts            # Axios 封装
│   ├── types/                    # TypeScript 类型定义
│   │   └── global.d.ts
│   └── router/                   # 路由配置（仅守卫和扩展）
│       └── index.ts              # 路由实例 + 导航守卫
├── typed-router.d.ts             # ⭐ unplugin-vue-router 自动生成的类型文件
└── README.md
```


## 三、核心配置

### 3.1 vite.config.ts

⚠️ **关键顺序**：`VueRouter()` 插件必须在 `Vue()` 之前注册。

```typescript
// vite.config.ts
import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import VueRouter from 'unplugin-vue-router/vite'
import { resolve } from 'path'

export default defineConfig({
  plugins: [
    // ⚠️ VueRouter 必须在 vue() 之前
    VueRouter({
      // 路由页面目录（默认 src/pages）
      routesFolder: 'src/pages',
      // 生成 TypeScript 类型文件
      dts: 'src/typed-router.d.ts',
      // 懒加载模式（默认 async，推荐保持）
      importMode: 'async',
      // 扩展路由（用于添加动态权限路由或全局守卫配置）
      extendRoute(route) {
        // 为所有路由添加默认 meta，或为特定路由配置
        if (!route.meta) route.meta = {}
        // 示例：为所有 admin 路由组下的页面添加 requiresAuth
        if (route.path.startsWith('/admin')) {
          route.meta.requiresAuth = true
        }
      },
    }),
    vue(),
    // 可选：自动导入 API
    // AutoImport({ imports: ['vue', 'vue-router', 'pinia'] }),
    // Components({ dts: true }),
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

### 3.2 tsconfig.json 配置

需要在 `include` 或 `types` 中包含自动生成的路由类型文件：

```json
{
  "compilerOptions": {
    "types": ["vite/client", "element-plus/global"]
  },
  "include": ["src/**/*.ts", "src/**/*.d.ts", "src/**/*.vue", "typed-router.d.ts"],
  "exclude": ["node_modules", "dist"]
}
```

### 3.3 路由入口（router/index.ts）

⚠️ **不再手动编写 routes 数组**，而是直接导入 unplugin-vue-router 自动生成的路由：

```typescript
// src/router/index.ts
import { createRouter, createWebHistory } from 'vue-router'
import { routes } from 'vue-router/auto-routes'  // ⭐ 从虚拟模块导入自动生成的路由
import { useUserStore } from '@/store/modules/user'
import { ElMessage } from 'element-plus'
import DefaultLayout from '@/layouts/DefaultLayout.vue'

// 静态/常量路由（无需权限，如 login、404 等）
// 注意：这些路由仍由 unplugin-vue-router 在 pages 目录下生成，无需额外配置
// 这里只是获取自动生成的 routes 数组

// 如果需要添加不在 pages 目录下的路由（如自定义 403 页面），可手动合并
const customRoutes = [
  {
    path: '/403',
    name: 'Forbidden',
    component: () => import('@/pages/403.vue'),
    meta: { title: '无权限访问', hidden: true },
  },
]

// 创建路由实例
const router = createRouter({
  history: createWebHistory(),
  routes: [...routes, ...customRoutes],
})

// 定义白名单路由（无需登录）
const whiteList = ['/login', '/register', '/403']

// 全局前置守卫
router.beforeEach(async (to, from, next) => {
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

  if (hasToken) {
    if (!userStore.userInfo) {
      try {
        await userStore.getUserInfo()
        await userStore.generateMenuTree()
        next({ ...to, replace: true })
      } catch (error) {
        userStore.logout()
        next(`/login?redirect=${to.path}`)
      }
    } else {
      // 权限检查（基于 meta 中定义的权限标识）
      const requiredPermission = to.meta.permission as string
      if (requiredPermission && !userStore.hasPermission(requiredPermission)) {
        ElMessage.warning('无权访问该页面')
        next('/403')
      } else {
        next()
      }
    }
  } else {
    next(`/login?redirect=${to.path}`)
  }
})

export default router
```

### 3.4 布局处理：使用 `<route>` 块指定布局

由于 unplugin-vue-router 不支持在文件系统层面直接指定 layout，可以通过 `<route>` 自定义块在页面组件中声明：

```vue
<!-- src/pages/dashboard/index.vue -->
<template>
  <div>仪表盘内容</div>
</template>

<route lang="json5">
{
  meta: {
    title: '仪表盘',
    icon: 'dashboard',
    requiresAuth: true,
    layout: 'default'  // 指定使用 DefaultLayout
  }
}
</route>
```

然后在 `App.vue` 中根据 meta 动态渲染布局：

```vue
<!-- src/App.vue -->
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
  const layout = route.meta.layout as string
  if (layout === 'default') return DefaultLayout
  return BlankLayout
})
</script>
```

### 3.5 侧边菜单组件（基于路由元信息自动生成）

由于 unplugin-vue-router 自动生成的路由已经包含了完整的路径和元信息，侧边菜单可以直接从路由中解析生成，无需手动维护菜单配置：

```vue
<!-- src/layouts/components/Sidebar.vue -->
<template>
  <el-menu :default-active="activeMenu" :collapse="isCollapse" router>
    <template v-for="item in menuList" :key="item.path">
      <el-sub-menu v-if="item.children?.length" :index="item.path">
        <template #title>
          <el-icon><component :is="item.meta?.icon" /></el-icon>
          <span>{{ item.meta?.title }}</span>
        </template>
        <sidebar-item v-for="child in item.children" :key="child.path" :item="child" />
      </el-sub-menu>
      <el-menu-item v-else :index="item.path">
        <el-icon><component :is="item.meta?.icon" /></el-icon>
        <template #title>{{ item.meta?.title }}</template>
      </el-menu-item>
    </template>
  </el-menu>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { routes } from 'vue-router/auto-routes'

const route = useRoute()
const activeMenu = computed(() => route.path)

// 从路由中过滤出需要显示在菜单中的路由（hidden: false 或未设置 hidden）
const menuList = computed(() => {
  return routes.filter(r => !r.meta?.hidden && r.meta?.title)
})
</script>
```


## 四、文件系统路由命名规范

unplugin-vue-router 根据 `src/pages` 目录下的文件结构自动生成路由，核心映射规则如下：

### 4.1 基础路由映射

| 文件路径 | 生成的路由路径 | 路由名称 |
|----------|----------------|----------|
| `src/pages/index.vue` | `/` | `/` |
| `src/pages/about.vue` | `/about` | `/about` |
| `src/pages/users/index.vue` | `/users` | `/users` |
| `src/pages/users/profile.vue` | `/users/profile` | `/users/profile` |

### 4.2 动态路由

使用 `[param]` 方括号语法定义动态参数：

| 文件路径 | 生成的路由路径 | 说明 |
|----------|----------------|------|
| `src/pages/users/[id].vue` | `/users/:id` | 动态参数 id |
| `src/pages/users/[userId]/posts/[postId].vue` | `/users/:userId/posts/:postId` | 多级动态参数 |
| `src/pages/[[lang]]/about.vue` | `/:lang?/about` | 可选参数（双括号） |

### 4.3 嵌套路由

通过目录嵌套实现嵌套路由：

| 文件结构 | 生成的路由 | 说明 |
|----------|------------|------|
| `src/pages/users/index.vue` | `/users` | 父级用户列表 |
| `src/pages/users/[id].vue` | `/users/:id` | 子级用户详情 |
| `src/pages/users/[id]/settings.vue` | `/users/:id/settings` | 更深层嵌套 |

### 4.4 路由组（Route Groups）

使用 `(groupName)` 语法创建逻辑分组，**该分组名称不会出现在最终的路由 URL 中**：

```
src/pages/
├── (auth)/           # 认证相关路由组（不反映在 URL）
│   ├── login.vue     # → /login
│   └── register.vue  # → /register
├── (admin)/          # 管理后台路由组
│   ├── users/
│   │   └── index.vue # → /users
│   └── settings.vue  # → /settings
```

**用途**：为同一组的路由统一配置布局、权限或 meta 信息。

### 4.5 404 兜底路由

```
src/pages/[...all].vue   # → /:all(.*)*  匹配所有未定义路径
```

### 4.6 命名规范总结

| 规范项 | 要求 | 示例 |
|--------|------|------|
| 文件名格式 | kebab-case | `user-profile.vue` |
| 动态参数命名 | 有意义的名词 | `[userId].vue` 而非 `[id].vue` |
| 路由组命名 | 括号包裹的 camelCase | `(admin)`、`(userCenter)` |
| 索引页命名 | 统一使用 `index.vue` | `users/index.vue` |


## 五、路由元信息定义（两种方式）

### 5.1 使用 `<route>` 自定义块（推荐）

在页面组件中添加 `<route>` 块定义元信息：

```vue
<!-- src/pages/users/index.vue -->
<template>
  <div>用户管理</div>
</template>

<route lang="yaml">
meta:
  title: 用户管理
  icon: user
  permission: user:list
  requiresAuth: true
</route>
```

支持格式：`json`、`json5`（支持注释）、`yaml`、`yml`。

### 5.2 使用 `definePage` 宏（TypeScript 风格）

在 `<script>` 中使用 `definePage` 宏定义路由元信息：

```vue
<script setup lang="ts">
definePage({
  meta: {
    title: '用户详情',
    permission: 'user:detail',
    requiresAuth: true,
  },
})

// 组件逻辑...
</script>
```

### 5.3 通过 vite.config.ts 中的 `extendRoute` 批量扩展

在配置中批量添加或修改路由元信息：

```typescript
// vite.config.ts
VueRouter({
  extendRoute(route) {
    // 为所有路由添加 requiresAuth，login 除外
    if (route.path !== '/login') {
      route.meta = { ...route.meta, requiresAuth: true }
    }
    // 为 users 目录下的路由添加 permission
    if (route.path.startsWith('/users')) {
      route.meta = { ...route.meta, permission: 'user:access' }
    }
  },
})
```


## 六、动态权限路由（核心架构）

### 6.1 核心设计思路

传统 Vue Router 方案需要手动调用 `router.addRoute()` 添加动态路由。而 **unplugin-vue-router 在构建时就生成完整的 routes 数组**，因此权限控制的实现方式有所不同：

| 功能 | unplugin-vue-router 方案 | 实现方式 |
|------|--------------------------|----------|
| 基础路由 | 构建时自动生成 | 基于 `src/pages` 目录 |
| 权限过滤 | 运行时过滤 | 在侧边菜单组件中根据权限过滤 |
| 路由守卫 | 运行时拦截 | `router.beforeEach` 中检查权限 |
| 动态路由添加 | 构建时即包含所有可能路由 | 通过 permission 字段控制可见性 |

### 6.2 权限控制实现方案

#### Step 1: 在页面组件中声明所需权限

```vue
<!-- src/pages/users/index.vue -->
<route lang="yaml">
meta:
  title: 用户管理
  permission: user:list          # ⭐ 该页面需要的权限标识
</route>
```

#### Step 2: 获取用户权限

```typescript
// src/store/modules/user.ts
import { defineStore } from 'pinia'
import { getUserInfoApi, loginApi } from '@/api/user'
import { setToken, removeToken } from '@/utils/auth'
import type { RouteRecordRaw } from 'vue-router'
import { routes } from 'vue-router/auto-routes'

interface UserState {
  token: string | null
  userInfo: UserInfo | null
  permissions: string[]  // 用户拥有的权限标识列表
}

export const useUserStore = defineStore('user', {
  state: (): UserState => ({
    token: null,
    userInfo: null,
    permissions: [],
  }),
  actions: {
    async login(loginForm: { username: string; password: string }) {
      const res = await loginApi(loginForm)
      this.token = res.token
      setToken(res.token)
      await this.getUserInfo()
    },
    async getUserInfo() {
      const res = await getUserInfoApi()
      this.userInfo = res
      // 从后端获取用户权限标识数组，如 ['user:list', 'user:add', 'role:list']
      this.permissions = res.permissions || []
    },
    hasPermission(permission: string): boolean {
      // 超级管理员拥有所有权限（可根据业务调整）
      if (this.userInfo?.roles?.includes('admin')) return true
      return this.permissions.includes(permission)
    },
    logout() {
      this.token = null
      this.userInfo = null
      this.permissions = []
      removeToken()
    },
  },
})
```

#### Step 3: 侧边菜单根据权限过滤

```typescript
// src/layouts/components/Sidebar.vue
import { useUserStore } from '@/store/modules/user'

const userStore = useUserStore()

const menuList = computed(() => {
  return routes.filter(route => {
    // 隐藏不需要显示的路由
    if (route.meta?.hidden) return false
    // 权限过滤
    const requiredPermission = route.meta?.permission as string
    if (requiredPermission && !userStore.hasPermission(requiredPermission)) {
      return false
    }
    return true
  })
})
```

#### Step 4: 路由守卫权限拦截

```typescript
// src/router/index.ts
router.beforeEach(async (to, from, next) => {
  const userStore = useUserStore()
  const hasToken = !!userStore.token

  if (!hasToken && to.path !== '/login') {
    next(`/login?redirect=${to.path}`)
    return
  }

  if (hasToken) {
    // 确保用户信息已加载
    if (!userStore.userInfo) {
      await userStore.getUserInfo()
    }
    // 检查页面权限
    const requiredPermission = to.meta.permission as string
    if (requiredPermission && !userStore.hasPermission(requiredPermission)) {
      next('/403')
    } else {
      next()
    }
  } else {
    next('/login')
  }
})
```

### 6.3 菜单树构建

由于 unplugin-vue-router 已自动生成完整路由树，**菜单生成逻辑大幅简化**：

```typescript
// src/utils/menu.ts
import { routes } from 'vue-router/auto-routes'
import type { RouteRecordRaw } from 'vue-router'

export interface MenuItem {
  path: string
  name: string
  meta: {
    title: string
    icon?: string
    permission?: string
  }
  children?: MenuItem[]
}

// 从路由中生成菜单树（可根据权限过滤）
export function generateMenuTree(permissions: string[] = []): MenuItem[] {
  const hasPermission = (route: RouteRecordRaw) => {
    const required = route.meta?.permission as string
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
          icon: route.meta?.icon as string,
          permission: route.meta?.permission as string,
        },
        children: route.children ? filterRoutes(route.children) : undefined,
      }))
      .filter(menu => !menu.children || menu.children.length > 0)
  }

  return filterRoutes(routes)
}
```


## 七、环境变量与 API 封装

### 7.1 环境变量

```bash
# .env.development
VITE_API_BASE_URL = '/api'
VITE_APP_TITLE = '后台管理系统'
```

### 7.2 Axios 封装（utils/request.ts）

```typescript
import axios, { AxiosInstance } from 'axios'
import { ElMessage } from 'element-plus'
import { useUserStore } from '@/store/modules/user'

const request: AxiosInstance = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  timeout: 15000,
})

request.interceptors.request.use((config) => {
  const userStore = useUserStore()
  if (userStore.token) {
    config.headers.Authorization = `Bearer ${userStore.token}`
  }
  return config
})

request.interceptors.response.use(
  (response) => response.data,
  (error) => {
    if (error.response?.status === 401) {
      const userStore = useUserStore()
      userStore.logout()
      window.location.href = '/login'
    } else {
      ElMessage.error(error.response?.data?.message || '请求失败')
    }
    return Promise.reject(error)
  }
)

export default request
```


## 八、TypeScript 类型安全

unplugin-vue-router 会自动生成类型文件 `typed-router.d.ts`，提供类型安全的路由导航：

```typescript
// 自动生成以下核心类型：
// - RouteRecordRaw：路由记录类型
// - RouteParams：路由参数类型集合
// - RouteNames：路由名称字面量类型
// - RouterTyped：增强的路由实例类型
```

**使用示例**：

```vue
<script setup lang="ts">
import { useRouter } from 'vue-router'
import type { RouteNames } from '@/typed-router'  // 自动生成的类型

const router = useRouter()

// ✅ 类型安全的跳转，路由名称会被自动提示和校验
router.push({ name: '/users/[id]', params: { id: '123' } })

// ❌ 编译时类型错误：参数名称不匹配
// router.push({ name: '/users/[id]', params: { userId: '123' } })
</script>
```


## 九、代码规范

### 9.1 ESLint + Prettier 基础配置

```javascript
// .eslintrc.js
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

```json
// .prettierrc
{
  "semi": false,
  "singleQuote": true,
  "trailingComma": "es5",
  "printWidth": 100,
  "tabWidth": 2
}
```

### 9.2 命名规范

| 规范项 | 要求 | 示例 |
|--------|------|------|
| 页面组件文件 | kebab-case | `user-profile.vue` |
| 布局组件文件 | PascalCase + Layout 后缀 | `DefaultLayout.vue` |
| 公共组件文件 | PascalCase | `DataTable.vue` |
| 工具函数 | camelCase | `formatDate.ts` |
| 常量 | UPPER_SNAKE_CASE | `API_BASE_URL` |
| TypeScript 接口 | PascalCase + I 前缀可选 | `IUserInfo` 或 `UserInfo` |
| API 函数 | camelCase + Api 后缀 | `getUserInfoApi` |

### 9.3 文件命名特殊规则

| 类型 | 命名规则 | 示例 |
|------|----------|------|
| 动态路由文件 | `[paramName].vue` | `[userId].vue` |
| 可选动态路由 | `[[paramName]].vue` | `[[lang]].vue` |
| 404 路由 | `[...path].vue` | `[...all].vue` |
| 路由组目录 | `(groupName)/` | `(auth)/`、`(admin)/` |

### 9.4 Git 提交规范

使用 Conventional Commits 规范：

```bash
feat: 新增功能
fix: 修复 bug
docs: 文档更新
style: 代码格式调整
refactor: 重构
perf: 性能优化
test: 测试相关
chore: 构建/工具变动
```


## 十、开发命令

```bash
# 安装依赖
npm install

# 启动开发服务器（首次运行会生成 typed-router.d.ts）
npm run dev

# 类型检查
npm run type-check

# 构建生产版本
npm run build

# 预览生产构建
npm run preview

# 代码格式化
npm run format

# 代码检查
npm run lint
```


## 十一、注意事项

1. **插件顺序**：`VueRouter()` 插件必须在 `Vue()` 插件之前配置，否则路由生成可能异常。

2. **TypeScript 类型**：首次运行 `npm run dev` 后会自动生成 `typed-router.d.ts` 文件，需确保 `tsconfig.json` 中包含该文件。

3. **动态权限路由**：所有路由都在构建时生成，权限控制通过 `router.beforeEach` 守卫 + 菜单过滤实现。如需完全的后端动态路由（菜单由后端实时下发），可在 `extendRoute` 或构建时根据后端返回的菜单配置动态生成路由。

4. **布局约定**：unplugin-vue-router 不内置 layout 支持，需要通过 `<route>` 块的 meta 信息 + `App.vue` 动态渲染组件实现。

5. **HMR 支持**：插件默认支持热更新，添加或删除页面文件时，路由会自动更新，无需重启开发服务器。

6. **数据加载器（Data Loaders）**：如需路由级别的数据预取，可参考 unplugin-vue-router 的 Data Loaders 功能，在页面组件中导出 `defineLoader`。


## 十二、总结

本规范提供了基于 **unplugin-vue-router** 的 Vue3 后台管理系统完整架构：

- ✅ **文件系统路由**：基于 `src/pages` 目录自动生成路由，无需手动维护路由配置
- ✅ **TypeScript 类型安全**：自动生成 `typed-router.d.ts`，编译时校验路由参数
- ✅ **路由元信息定义**：支持 `<route>` 块和 `definePage` 宏两种方式
- ✅ **动态权限控制**：运行时通过导航守卫 + 菜单过滤实现 RBAC 权限控制
- ✅ **代码规范**：ESLint + Prettier + Conventional Commits 统一代码风格
- ✅ **Axios 封装**：请求/响应拦截器统一处理 Token 和错误
- ✅ **Pinia 状态管理**：用户状态集中管理
- ✅ **常量与枚举管理**：统一放在 `src/constants/`，按类型分文件，禁止硬编码状态值

可直接将此规范交付给 AI，生成完整的脚手架项目代码。


---

## 十三、常量与枚举管理规范

所有常量、枚举统一放在 **`src/constants/`** 目录下，禁止在业务代码中直接硬编码数字或字符串状态值。

### 13.1 目录结构

```
src/constants/
├── index.ts       # 统一导出（export * from './enums' 等）
├── enums.ts       # 业务枚举（与后端约定的状态值）
├── system.ts      # 系统配置常量（TOKEN_KEY、PAGE_SIZE 等）
├── http.ts        # HTTP 状态码、业务错误码
├── regexp.ts      # 正则表达式常量
└── options.ts     # 下拉选项 / 映射表（供 el-select 使用）
```

### 13.2 类型区分与命名规范

| 常量类型 | 存放位置 | 命名规范 | 示例 |
|---------|---------|---------|------|
| **枚举**（后端返回或前端状态） | `enums.ts` | PascalCase 枚举名，枚举值 UPPER_SNAKE_CASE | `export enum UserStatus { Active = 1 }` |
| **系统配置**（不变的值） | `system.ts` | UPPER_SNAKE_CASE | `export const TOKEN_KEY = 'access_token'` |
| **选项映射**（下拉框/单选框） | `options.ts` | PascalCase + Options | `export const GenderOptions = [{ label: '男', value: 1 }]` |
| **正则表达式** | `regexp.ts` | UPPER_SNAKE_CASE + _REGEXP | `export const EMAIL_REGEXP = /^[^\s@]+@.../` |
| **HTTP 相关** | `http.ts` | UPPER_SNAKE_CASE | `export const HTTP_STATUS = { UNAUTHORIZED: 401 }` |

### 13.3 枚举定义两种方式

```typescript
// constants/enums.ts

// ✅ 方式一：TypeScript 原生 enum（适合需要反向映射的场景）
export enum UserStatus {
  Disabled = 0,
  Active = 1,
}

// ✅ 方式二：as const 对象（推荐，类型推导更精确，无反向映射开销）
export const OrderStatus = {
  Pending: 0,
  Paid: 1,
  Shipped: 2,
  Completed: 3,
} as const

export type OrderStatusType = (typeof OrderStatus)[keyof typeof OrderStatus]
```

### 13.4 使用方式

```typescript
// 方式一：按需导入单个文件
import { UserStatus, OrderStatus } from '@/constants/enums'
import { TOKEN_KEY, PAGE_SIZE } from '@/constants/system'

// 方式二：通过 index.ts 统一导入（推荐）
import { UserStatus, TOKEN_KEY, EMAIL_REGEXP, GenderOptions } from '@/constants'
```

### 13.5 为什么不放在 `utils/` 或 `types/`？

- `utils/` 放置**函数**工具，常量不是函数
- `types/` 放置 TypeScript 类型定义（`interface`、`type`），枚举既是值也是类型，更适合 `constants/` 管理
- 如果常量非常多，可以按业务模块拆分：`constants/user.ts`、`constants/order.ts`