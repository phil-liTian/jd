# JD Menu 微前端菜单组件

## 📖 概述

JD Menu 是一个基于 Vue 3 + Element Plus 构建的微前端菜单组件，专为通过 Module Federation (MF) 方式集成到其他项目中而设计。该组件提供了完整的权限控制、菜单配置和主题定制功能，可以轻松集成到任何支持微前端架构的项目中。

## ✨ 主要特性

- 🔗 **微前端支持** - 通过 Module Federation 暴露组件，支持跨项目复用
- 🔐 **权限点控制** - 完整的基于权限点的菜单显示控制
- ⚙️ **灵活配置** - 支持在宿主项目中动态配置菜单结构
- 🎨 **主题定制** - 支持自定义样式和主题配置
- 📱 **响应式设计** - 支持菜单折叠和移动端适配
- 🚀 **高性能** - 优化的渲染性能和内存使用

## 🏗️ 微前端架构

### Module Federation 配置

本组件通过 Module Federation 暴露，宿主项目可以通过以下方式引用：

#### 1. 在宿主项目的 `vite.config.js` 中配置

```javascript
import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import federation from '@phil/vite-plugin-federation'

export default defineConfig({
  plugins: [
    vue(),
    federation({
      name: 'host-app',
      remotes: {
        'jd-menu': 'http://localhost:3001/assets/remoteEntry.js', // 菜单组件服务地址
      }
    })
  ]
})
```

#### 2. 在组件提供方的 `vite.config.js` 中暴露组件

```javascript
import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import federation from '@phil/vite-plugin-federation'

export default defineConfig({
  plugins: [
    vue(),
    federation({
      name: 'jd-menu',
      filename: 'remoteEntry.js',
      exposes: {
        './NavigationMenu': './src/components/jd-menu/NavigationMenu.vue',
        './useMenuState': './src/components/jd-menu/hooks/useMenuState.ts',
        './types': './src/components/jd-menu/types/menu-config.ts'
      }
    })
  ]
})
```

## 🚀 快速集成

### 1. 安装依赖

在宿主项目中安装必要的依赖：

```bash
npm install vue@^3.0.0 element-plus@^2.0.0
# 或
pnpm add vue@^3.0.0 element-plus@^2.0.0
```

### 2. 引入组件

```vue
<template>
  <div class="app-layout">
    <!-- 菜单区域 -->
    <div class="sidebar" :class="{ 'sidebar--collapsed': isCollapsed }">
      <NavigationMenu
        :menu-config="menuConfig"
        :auth-adapter="authAdapter"
        :router-adapter="routerAdapter"
        :collapsed="isCollapsed"
        @menu-select="handleMenuSelect"
        @toggle="handleToggle"
      />
    </div>
    
    <!-- 主内容区域 -->
    <div class="main-content">
      <router-view />
    </div>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue'
// 从微前端模块导入组件
import NavigationMenu from 'jd-menu/NavigationMenu'

const isCollapsed = ref(false)

// 菜单配置
const menuConfig = reactive({
  menuItems: [
    {
      index: '/dashboard',
      title: '仪表盘',
      icon: 'Dashboard',
      permission: 'dashboard.view' // 权限点
    },
    {
      index: '/system',
      title: '系统管理',
      icon: 'Setting',
      permission: 'system.access',
      children: [
        {
          index: '/system/users',
          title: '用户管理',
          permission: 'user.manage'
        },
        {
          index: '/system/roles',
          title: '角色管理',
          permission: 'role.manage'
        }
      ]
    }
  ]
})

// 权限适配器 - 根据实际项目权限系统实现
const authAdapter = {
  isLoggedIn: () => {
    return !!localStorage.getItem('token')
  },
  
  hasPermission: (permission) => {
    // 从用户权限列表中检查是否拥有指定权限
    const userPermissions = getUserPermissions()
    return userPermissions.includes(permission)
  },
  
  hasAnyRole: (roles) => {
    const userRoles = getUserRoles()
    return roles.some(role => userRoles.includes(role))
  }
}

// 路由适配器 - 根据宿主项目路由系统实现
const routerAdapter = {
  push: (path) => {
    // 使用宿主项目的路由跳转方式
    router.push(path)
  },
  
  getCurrentPath: () => {
    return router.currentRoute.value.path
  }
}

const handleMenuSelect = (menuItem) => {
  console.log('菜单选择:', menuItem)
}

const handleToggle = () => {
  isCollapsed.value = !isCollapsed.value
}

// 获取用户权限列表（示例）
function getUserPermissions() {
  // 从 API 或本地存储获取用户权限
  return JSON.parse(localStorage.getItem('userPermissions') || '[]')
}

function getUserRoles() {
  // 从 API 或本地存储获取用户角色
  return JSON.parse(localStorage.getItem('userRoles') || '[]')
}
</script>

<style scoped>
.app-layout {
  display: flex;
  height: 100vh;
}

.sidebar {
  width: 250px;
  transition: width 0.3s ease;
  border-right: 1px solid #e4e7ed;
}

.sidebar--collapsed {
  width: 64px;
}

.main-content {
  flex: 1;
  overflow: hidden;
}
</style>
```

## 🔐 权限点配置

### 权限点设计原则

权限点采用分层设计，建议使用以下命名规范：

```
模块.操作
例如：
- user.view     (用户查看)
- user.create   (用户创建)  
- user.edit     (用户编辑)
- user.delete   (用户删除)
- system.config (系统配置)
```

### 菜单权限配置示例

```javascript
const menuConfig = {
  menuItems: [
    {
      index: '/dashboard',
      title: '仪表盘',
      icon: 'Dashboard',
      permission: 'dashboard.view'
    },
    {
      index: '/users',
      title: '用户管理',
      icon: 'User',
      permission: 'user.access', // 父级权限点
      children: [
        {
          index: '/users/list',
          title: '用户列表',
          permission: 'user.view'
        },
        {
          index: '/users/create',
          title: '新增用户',
          permission: 'user.create'
        },
        {
          index: '/users/roles',
          title: '角色分配',
          permission: 'user.role.assign'
        }
      ]
    },
    {
      index: '/system',
      title: '系统设置',
      icon: 'Setting',
      roles: ['admin', 'super-admin'], // 基于角色的权限控制
      children: [
        {
          index: '/system/config',
          title: '系统配置',
          permission: 'system.config'
        }
      ]
    }
  ]
}
```

## ⚙️ 宿主项目配置

### 1. 权限系统集成

在宿主项目中实现权限适配器：

```javascript
// auth-adapter.js
export const createAuthAdapter = (authService) => {
  return {
    isLoggedIn: () => {
      return authService.isAuthenticated()
    },
    
    hasPermission: (permission) => {
      const userPermissions = authService.getUserPermissions()
      return userPermissions.includes(permission)
    },
    
    hasAnyRole: (roles) => {
      const userRoles = authService.getUserRoles()
      return roles.some(role => userRoles.includes(role))
    },
    
    getCurrentUser: () => {
      return authService.getCurrentUser()
    }
  }
}
```

### 2. 菜单配置管理

建议在宿主项目中创建菜单配置管理器：

```javascript
// menu-config-manager.js
export class MenuConfigManager {
  constructor(apiService) {
    this.apiService = apiService
    this.menuConfig = { menuItems: [] }
  }
  
  async loadMenuConfig() {
    try {
      const response = await this.apiService.get('/api/menu-config')
      this.menuConfig = response.data
      return this.menuConfig
    } catch (error) {
      console.error('加载菜单配置失败:', error)
      return this.getDefaultMenuConfig()
    }
  }
  
  getDefaultMenuConfig() {
    return {
      menuItems: [
        {
          index: '/dashboard',
          title: '仪表盘',
          icon: 'Dashboard'
        }
      ]
    }
  }
  
  updateMenuItem(path, updates) {
    // 更新菜单项配置
    const findAndUpdate = (items) => {
      for (let item of items) {
        if (item.index === path) {
          Object.assign(item, updates)
          return true
        }
        if (item.children && findAndUpdate(item.children)) {
          return true
        }
      }
      return false
    }
    
    findAndUpdate(this.menuConfig.menuItems)
  }
}
```

### 3. 使用配置管理器

```vue
<script setup>
import { ref, onMounted } from 'vue'
import NavigationMenu from 'jd-menu/NavigationMenu'
import { MenuConfigManager } from './menu-config-manager'
import { createAuthAdapter } from './auth-adapter'

const menuConfig = ref({ menuItems: [] })
const menuManager = new MenuConfigManager(apiService)
const authAdapter = createAuthAdapter(authService)

onMounted(async () => {
  // 加载菜单配置
  const config = await menuManager.loadMenuConfig()
  menuConfig.value = config
})
</script>
```

## 🎨 主题定制

### CSS 变量定制

组件支持通过 CSS 变量进行主题定制：

```css
:root {
  /* 菜单背景色 */
  --jd-menu-bg-color: #304156;
  
  /* 菜单文字颜色 */
  --jd-menu-text-color: #bfcbd9;
  
  /* 菜单激活状态颜色 */
  --jd-menu-active-color: #409eff;
  
  /* 菜单悬停背景色 */
  --jd-menu-hover-bg-color: #263445;
  
  /* 菜单边框颜色 */
  --jd-menu-border-color: #4a5f7a;
  
  /* 菜单折叠宽度 */
  --jd-menu-collapsed-width: 64px;
  
  /* 菜单展开宽度 */
  --jd-menu-expanded-width: 250px;
}
```

### 动态主题切换

```javascript
// theme-manager.js
export const applyTheme = (theme) => {
  const root = document.documentElement
  
  const themes = {
    light: {
      '--jd-menu-bg-color': '#ffffff',
      '--jd-menu-text-color': '#303133',
      '--jd-menu-active-color': '#409eff',
      '--jd-menu-hover-bg-color': '#f5f7fa'
    },
    dark: {
      '--jd-menu-bg-color': '#304156',
      '--jd-menu-text-color': '#bfcbd9',
      '--jd-menu-active-color': '#409eff',
      '--jd-menu-hover-bg-color': '#263445'
    }
  }
  
  const themeVars = themes[theme]
  if (themeVars) {
    Object.entries(themeVars).forEach(([key, value]) => {
      root.style.setProperty(key, value)
    })
  }
}
```

## 📋 API 接口规范

### 菜单配置接口

```typescript
// 获取菜单配置
GET /api/menu-config
Response: {
  code: number
  data: {
    menuItems: MenuItem[]
  }
  message: string
}

// 更新菜单配置
POST /api/menu-config
Request: {
  menuItems: MenuItem[]
}
```

### 权限验证接口

```typescript
// 获取用户权限
GET /api/user/permissions
Response: {
  code: number
  data: {
    permissions: string[]
    roles: string[]
  }
}

// 验证权限
POST /api/auth/check-permission
Request: {
  permission: string
}
Response: {
  code: number
  data: {
    hasPermission: boolean
  }
}
```

## 🔧 高级配置

### 使用 Composable

组件提供了 [`useMenuState`](hooks/useMenuState.ts:13) Composable：

```javascript
import { useMenuState } from 'jd-menu/useMenuState'

const {
  menuConfig,
  collapsed,
  updateMenuConfig,
  toggleCollapse,
  currentMenuItems,
  visibleMenuItems
} = useMenuState(initialConfig)

// 动态更新菜单配置
updateMenuConfig({
  menuItems: [
    // 新的菜单配置
  ]
})

// 切换折叠状态
toggleCollapse()
```

### 菜单项动态加载

```javascript
const loadDynamicMenus = async () => {
  try {
    // 根据用户权限动态加载菜单
    const userPermissions = await authService.getUserPermissions()
    const menuResponse = await apiService.get('/api/dynamic-menus', {
      params: { permissions: userPermissions }
    })
    
    // 更新菜单配置
    menuConfig.value = menuResponse.data
  } catch (error) {
    console.error('加载动态菜单失败:', error)
  }
}
```

## 🚨 常见问题

### Q: 如何在微前端环境中处理样式冲突？

A: 建议使用以下方案：
1. 组件内部使用 scoped 样式
2. 通过 CSS 变量进行主题定制
3. 避免使用全局样式选择器

### Q: 权限验证失败怎么办？

A: 检查以下几点：
1. 确保 `authAdapter` 正确实现了所有必需方法
2. 验证权限点配置是否正确
3. 检查用户权限数据是否正确获取

### Q: 菜单不显示怎么办？

A: 请检查：
1. 菜单配置数据格式是否正确
2. 权限验证是否通过
3. 组件是否正确引入和注册

### Q: 如何处理路由跳转？

A: 在 `routerAdapter` 中实现宿主项目的路由逻辑：
```javascript
const routerAdapter = {
  push: (path) => {
    // 使用宿主项目的路由方式
    window.location.href = path // 或使用 router.push(path)
  }
}
```

## 📦 部署说明

### 1. 组件服务部署

```bash
# 构建组件
npm run build

# 启动组件服务
npm run serve
```

### 2. 宿主项目配置

确保在宿主项目中正确配置 Module Federation 的 remote 地址：

```javascript
remotes: {
  'jd-menu': 'https://menu-service.example.com/assets/remoteEntry.js'
}
```

### 3. 版本管理

建议使用语义化版本管理，并在部署时确保版本兼容性。
