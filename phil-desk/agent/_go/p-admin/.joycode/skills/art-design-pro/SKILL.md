---
name: art-design-pro
description: |
  基于 React + TypeScript + Ant Design + Tailwind CSS 的现代化后台管理系统 Layout 布局模板。适用于以下场景：
  - 创建新的 React 后台管理前端项目
  - 搭建电商系统、管理系统等业务后台前端
  - 需要经典后台布局（侧边栏 + 顶栏 + 内容区）
  - 需要侧边栏菜单折叠/展开功能
  - 需要多标签页（Tabs）导航
  - 需要面包屑导航
  - 需要亮色/暗色/自动主题切换
  - 需要响应式布局适配
  
  当用户提到：React后台管理、Ant Design后台模板、art-design-pro、后台Layout布局、侧边栏菜单、顶栏、标签页导航、面包屑、主题切换时使用此技能。
metadata:
  short-description: 基于 React + Ant Design + Tailwind CSS 的后台管理系统 Layout 布局模板
---

# Art Design Pro 后台管理系统 Layout 布局

## 项目概述

本技能基于 art-design-pro 项目模板，提供标准化的 React 后台管理 Layout 布局解决方案。参考 Vue3 版本的完整实现，适配 React 技术栈。

## 核心技术栈

- React 19.x (Hooks + TypeScript)
- TypeScript 5.6.x
- Vite 7.x (构建工具)
- Ant Design 5.x (UI 组件库)
- Tailwind CSS 4.x (原子化 CSS)
- Zustand 5.x (状态管理)
- React Router 7.x (路由管理)
- @ant-design/icons (图标库)

## 代码规范工具链

- ESLint 9.x + TypeScript ESLint
- Prettier 3.x (代码格式化)
- Husky 9.x (Git Hooks)
- lint-staged 15.x (暂存文件检查)

## Layout 布局架构

### 整体结构

```
┌────────────────────────────────────────────────────────────────┐
│                         顶栏 HeaderBar                         │
│ [Logo] [折叠] [面包屑]                    [搜索] [全屏] [通知] [用户] │
├──────────┬─────────────────────────────────────────────────────┤
│          │                   标签页 WorkTab                     │
│  侧边栏   ├─────────────────────────────────────────────────────┤
│ Sidebar  │                                                     │
│          │                      内容区                          │
│  [菜单]   │                     Content                        │
│          │                                                     │
│          │                                                     │
└──────────┴─────────────────────────────────────────────────────┘
```

### 布局组件目录结构

```
src/
├── layouts/
│   ├── index.tsx                         # Layout 导出入口
│   ├── BasicLayout/
│   │   ├── index.tsx                     # 主布局组件
│   │   ├── index.module.scss              # 布局样式
│   │   └── useLayout.ts                  # 布局状态 Hook
│   └── components/
│       ├── Header/
│       │   ├── index.tsx                 # 顶栏组件
│       │   ├── Header.module.scss        # 顶栏样式
│       │   ├── Logo.tsx                  # Logo 组件
│       │   ├── Breadcrumb.tsx            # 面包屑导航
│       │   ├── TabsNav.tsx               # 标签页导航
│       │   ├── GlobalSearch.tsx          # 全局搜索
│       │   ├── Notice.tsx                # 通知中心
│       │   ├── Fullscreen.tsx            # 全屏切换
│       │   ├── Language.tsx             # 语言切换
│       │   ├── ThemeToggle.tsx           # 主题切换
│       │   └── UserMenu.tsx             # 用户菜单
│       ├── Sidebar/
│       │   ├── index.tsx                 # 侧边栏组件
│       │   ├── Sidebar.module.scss       # 侧边栏样式
│       │   ├── Menu.tsx                 # 菜单组件
│       │   ├── MenuItem.tsx             # 菜单项组件
│       │   └── SubMenu.tsx             # 子菜单组件
│       ├── Tabs/
│       │   ├── index.tsx                # 标签页组件
│       │   ├── Tabs.module.scss         # 标签页样式
│       │   └── useTabs.ts              # 标签页逻辑
│       └── SettingsPanel/
│           ├── index.tsx                 # 设置面板
│           └── SettingsPanel.module.scss # 设置面板样式
├── store/
│   ├── index.ts                         # Store 导出入口
│   ├── modules/
│   │   ├── layout.ts                   # 布局状态
│   │   ├── tabs.ts                    # 标签页状态
│   │   ├── menu.ts                     # 菜单状态
│   │   └── user.ts                     # 用户状态
├── types/
│   ├── layout.ts                       # 布局类型定义
│   ├── menu.ts                        # 菜单类型定义
│   └── tabs.ts                        # 标签页类型定义
├── config/
│   └── app.ts                         # 应用配置
├── hooks/
│   ├── useLayout.ts                    # 布局相关 Hook
│   ├── useTheme.ts                     # 主题管理 Hook
│   └── useTabs.ts                     # 标签页 Hook
├── App.tsx                             # 根组件
└── main.tsx                            # 入口文件
```

## 快速开始

### 1. 初始化项目

```bash
# 使用 pnpm
pnpm create vite my-admin-app --template react-ts
cd my-admin-app
pnpm install
```

### 2. 安装依赖

```bash
# 核心依赖
pnpm add react react-dom react-router-dom
pnpm add antd @ant-design/icons
pnpm add zustand
pnpm add tailwindcss @tailwindcss/vite

# 开发依赖
pnpm add -D typescript vite @vitejs/plugin-react
pnpm add -D eslint prettier husky lint-staged
pnpm add -D sass
```

### 3. 配置 Vite

```typescript
// vite.config.ts
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'
import AutoImport from 'unplugin-auto-import/vite'

export default defineConfig({
  plugins: [
    react(),
    tailwindcss(),
    AutoImport({
      imports: ['react', 'react-router-dom', 'zustand'],
    }),
  ],
  resolve: {
    alias: {
      '@': path.resolve(__dirname, './src')
    }
  }
})
```

## 核心类型定义

### 布局类型

```typescript
// types/layout.ts

/** 菜单布局类型 */
export enum MenuTypeEnum {
  LEFT = 'left',           // 左侧菜单
  TOP = 'top',             // 顶部菜单
  TOP_LEFT = 'top-left',   // 顶部左侧混合菜单
  DUAL = 'dual'            // 双列菜单
}

/** 主题类型 */
export enum ThemeTypeEnum {
  LIGHT = 'light',
  DARK = 'dark',
  AUTO = 'auto'
}

/** 标签页样式 */
export enum TabStyleEnum {
  DEFAULT = 'tab-default',
  CARD = 'tab-card',
  GOOGLE = 'tab-google'
}

/** 容器宽度 */
export enum ContainerWidthEnum {
  FULL = 'full',
  BOXED = 'boxed'
}

/** 布局状态接口 */
export interface LayoutState {
  // 菜单设置
  menuType: MenuTypeEnum
  menuOpenWidth: number
  menuOpen: boolean
  dualMenuShowText: boolean

  // 主题设置
  themeType: ThemeTypeEnum
  themeMode: ThemeTypeEnum
  themeColor: string

  // 界面显示
  showMenuButton: boolean
  showBreadcrumb: boolean
  showWorkTab: boolean
  showGlobalSearch: boolean
  showFullscreen: boolean
  showLanguage: boolean
  showNotification: boolean
  showSettings: boolean

  // 样式设置
  tabStyle: TabStyleEnum
  pageTransition: string
  customRadius: string
  containerWidth: ContainerWidthEnum
  boxBorderMode: boolean

  // 功能设置
  uniqueOpened: boolean
  watermarkVisible: boolean
  colorWeak: boolean
}

/** 菜单主题配置 */
export interface MenuTheme {
  theme: string
  background: string
  textColor: string
  activeTextColor: string
  hoverBackground: string
  iconColor: string
  systemNameColor: string
}
```

### 菜单类型

```typescript
// types/menu.ts

/** 菜单项接口 */
export interface MenuItem {
  path: string
  name: string
  title: string
  icon?: string
  component?: string
  redirect?: string
  meta?: MenuMeta
  children?: MenuItem[]
}

/** 菜单元信息 */
export interface MenuMeta {
  title: string
  icon?: string
  isHide?: boolean
  isFirstLevel?: boolean
  isIframe?: boolean
  link?: string
  activePath?: string
  showBadge?: boolean
  showTextBadge?: string
  keepAlive?: boolean
}
```

### 标签页类型

```typescript
// types/tabs.ts

/** 标签页接口 */
export interface Tab {
  path: string
  name: string
  title: string
  icon?: string
  query?: Record<string, string>
  params?: Record<string, string>
  fixedTab?: boolean
  keepAlive?: boolean
  customTitle?: string
}

/** 标签页状态 */
export interface TabsState {
  tabs: Tab[]
  activeTab: string
  current: Partial<Tab>
  keepAliveExclude: string[]
}
```

## 状态管理

### Layout 布局状态 Store

```typescript
// store/modules/layout.ts
import { create } from 'zustand'
import { persist } from 'zustand/middleware'
import type { LayoutState, MenuTypeEnum, ThemeTypeEnum, TabStyleEnum } from '@/types/layout'

interface LayoutStore extends LayoutState {
  // Actions
  setMenuType: (type: MenuTypeEnum) => void
  setMenuOpenWidth: (width: number) => void
  setMenuOpen: (open: boolean) => void
  toggleMenuOpen: () => void
  setTheme: (theme: ThemeTypeEnum) => void
  setThemeColor: (color: string) => void
  setTabStyle: (style: TabStyleEnum) => void
  setPageTransition: (transition: string) => void
  setCustomRadius: (radius: string) => void
  toggleUniqueOpened: () => void
  toggleWatermark: () => void
}

export const useLayoutStore = create<LayoutStore>()(
  persist(
    (set) => ({
      // 默认配置
      menuType: 'left' as MenuTypeEnum,
      menuOpenWidth: 240,
      menuOpen: true,
      dualMenuShowText: false,
      themeType: 'light' as ThemeTypeEnum,
      themeMode: 'side' as ThemeTypeEnum,
      themeColor: '#1677ff',
      showMenuButton: true,
      showBreadcrumb: true,
      showWorkTab: true,
      showGlobalSearch: true,
      showFullscreen: true,
      showLanguage: true,
      showNotification: true,
      showSettings: true,
      tabStyle: 'tab-default' as TabStyleEnum,
      pageTransition: 'fade',
      customRadius: '0.5',
      containerWidth: 'full',
      boxBorderMode: true,
      uniqueOpened: false,
      watermarkVisible: false,
      colorWeak: false,

      // Actions
      setMenuType: (type) => set({ menuType: type }),
      setMenuOpenWidth: (width) => set({ menuOpenWidth: width }),
      setMenuOpen: (open) => set({ menuOpen: open }),
      toggleMenuOpen: () => set((state) => ({ menuOpen: !state.menuOpen })),
      setTheme: (theme) => set({ themeType: theme }),
      setThemeColor: (color) => set({ themeColor: color }),
      setTabStyle: (style) => set({ tabStyle: style }),
      setPageTransition: (transition) => set({ pageTransition: transition }),
      setCustomRadius: (radius) => set({ customRadius: radius }),
      toggleUniqueOpened: () => set((state) => ({ uniqueOpened: !state.uniqueOpened })),
      toggleWatermark: () => set((state) => ({ watermarkVisible: !state.watermarkVisible })),
    }),
    {
      name: 'layout-storage',
    }
  )
)
```

### Tabs 标签页状态 Store

```typescript
// store/modules/tabs.ts
import { create } from 'zustand'
import { persist } from 'zustand/middleware'
import type { Tab } from '@/types/tabs'

interface TabsStore {
  tabs: Tab[]
  activeTab: string
  current: Partial<Tab>
  keepAliveExclude: string[]

  // Actions
  openTab: (tab: Tab) => void
  removeTab: (path: string) => void
  removeLeft: (path: string) => void
  removeRight: (path: string) => void
  removeOthers: (path: string) => void
  removeAll: () => void
  toggleFixed: (path: string) => void
  setActiveTab: (path: string) => void
  clearAll: () => void
}

export const useTabsStore = create<TabsStore>()(
  persist(
    (set, get) => ({
      tabs: [],
      activeTab: '',
      current: {},
      keepAliveExclude: [],

      openTab: (tab) => {
        const { tabs } = get()
        const exists = tabs.find((t) => t.path === tab.path)
        
        if (!exists) {
          set({ tabs: [...tabs, tab] })
        }
        set({ activeTab: tab.path, current: tab })
      },

      removeTab: (path) => {
        const { tabs, activeTab } = get()
        if (tabs.length <= 1) return

        const newTabs = tabs.filter((t) => t.path !== path)
        const newActive = activeTab === path 
          ? newTabs[newTabs.length - 1]?.path 
          : activeTab

        set({ tabs: newTabs, activeTab: newActive })
      },

      removeLeft: (path) => {
        const { tabs, activeTab } = get()
        const index = tabs.findIndex((t) => t.path === path)
        if (index <= 0) return

        const newTabs = tabs.filter((t, i) => 
          i >= index || t.fixedTab
        )
        set({ tabs: newTabs })
      },

      removeRight: (path) => {
        const { tabs } = get()
        const index = tabs.findIndex((t) => t.path === path)
        if (index === -1 || index === tabs.length - 1) return

        const newTabs = tabs.filter((t, i) => 
          i <= index || t.fixedTab
        )
        set({ tabs: newTabs })
      },

      removeOthers: (path) => {
        const { tabs } = get()
        const newTabs = tabs.filter((t) => 
          t.path === path || t.fixedTab
        )
        set({ tabs: newTabs, activeTab: path })
      },

      removeAll: () => {
        const { tabs } = get()
        const newTabs = tabs.filter((t) => t.fixedTab)
        set({ 
          tabs: newTabs.length > 0 ? newTabs : [], 
          activeTab: newTabs[0]?.path || '' 
        })
      },

      toggleFixed: (path) => {
        const { tabs } = get()
        const newTabs = tabs.map((t) => 
          t.path === path ? { ...t, fixedTab: !t.fixedTab } : t
        )
        set({ tabs: newTabs })
      },

      setActiveTab: (path) => set({ activeTab: path }),
      clearAll: () => set({ tabs: [], activeTab: '', current: {} }),
    }),
    {
      name: 'tabs-storage',
    }
  )
)
```

### User 用户状态 Store

```typescript
// store/modules/user.ts
import { create } from 'zustand'
import { persist } from 'zustand/middleware'

interface UserInfo {
  id: string
  name: string
  avatar?: string
  email?: string
  role?: string[]
}

interface UserState {
  userInfo: UserInfo | null
  accessToken: string | null
  language: string
  isLogin: boolean

  // Actions
  setUserInfo: (info: UserInfo) => void
  setToken: (token: string) => void
  setLanguage: (lang: string) => void
  logout: () => void
}

export const useUserStore = create<UserState>()(
  persist(
    (set) => ({
      userInfo: null,
      accessToken: null,
      language: 'zh-CN',
      isLogin: false,

      setUserInfo: (info) => set({ userInfo: info, isLogin: true }),
      setToken: (token) => set({ accessToken: token }),
      setLanguage: (lang) => set({ language: lang }),
      logout: () => set({ userInfo: null, accessToken: null, isLogin: false }),
    }),
    {
      name: 'user-storage',
    }
  )
)
```

## 核心组件详解

### BasicLayout 主布局

```tsx
// layouts/BasicLayout/index.tsx
import { useEffect } from 'react'
import { Outlet, useLocation, useNavigate } from 'react-router-dom'
import Header from '../components/Header'
import Sidebar from '../components/Sidebar'
import TabsNav from '../components/Tabs'
import Content from '../components/Content'
import { useLayoutStore } from '@/store/modules/layout'
import { useTabsStore } from '@/store/modules/tabs'
import { useTheme } from '@/hooks/useTheme'
import styles from './index.module.scss'

export default function BasicLayout() {
  const location = useLocation()
  const navigate = useNavigate()
  const { menuOpen, menuOpenWidth } = useLayoutStore()
  const { openTab, tabs } = useTabsStore()
  const { isDark } = useTheme()

  // 路由变化时自动打开标签页
  useEffect(() => {
    const path = location.pathname
    const tab = tabs.find((t) => t.path === path)
    
    if (!tab && path !== '/') {
      openTab({
        path,
        name: path,
        title: getPageTitle(path),
      })
    }
  }, [location.pathname])

  return (
    <div className={classNames(styles.layout, isDark && styles.dark)}>
      {/* 侧边栏 */}
      <Sidebar />

      {/* 主内容区 */}
      <div
        className={styles.main}
        style={{
          marginLeft: menuOpen ? menuOpenWidth : 64,
          transition: 'margin-left 0.3s ease',
        }}
      >
        {/* 顶栏 */}
        <Header />

        {/* 标签页 */}
        <TabsNav />

        {/* 内容区 */}
        <Content>
          <Outlet />
        </Content>
      </div>
    </div>
  )
}

// 获取页面标题的辅助函数
function getPageTitle(path: string): string {
  const titleMap: Record<string, string> = {
    '/admin/dashboard': '工作台',
    '/admin/system/user': '用户管理',
    '/admin/system/role': '角色管理',
  }
  return titleMap[path] || path.split('/').pop() || '未命名'
}
```

### Header 顶栏组件

```tsx
// layouts/components/Header/index.tsx
import { useState } from 'react'
import { Button, Tooltip, Dropdown } from 'antd'
import type { MenuProps } from 'antd'
import {
  MenuFoldOutlined,
  MenuUnfoldOutlined,
  FullscreenOutlined,
  FullscreenExitOutlined,
  GlobalOutlined,
  BellOutlined,
  SettingOutlined,
} from '@ant-design/icons'
import Logo from './Logo'
import Breadcrumb from './Breadcrumb'
import GlobalSearch from './GlobalSearch'
import Notice from './Notice'
import ThemeToggle from './ThemeToggle'
import UserMenu from './UserMenu'
import { useLayoutStore } from '@/store/modules/layout'
import { useCommon } from '@/hooks/useCommon'
import styles from './Header.module.scss'

export default function Header() {
  const [searchOpen, setSearchOpen] = useState(false)
  const [isFullscreen, setIsFullscreen] = useState(false)
  const {
    menuOpen,
    toggleMenuOpen,
    showMenuButton,
    showBreadcrumb,
    showGlobalSearch,
    showFullscreen,
    showLanguage,
    showNotification,
    showSettings,
  } = useLayoutStore()

  const { refresh } = useCommon()

  // 全屏切换
  const toggleFullscreen = () => {
    if (!document.fullscreenElement) {
      document.documentElement.requestFullscreen()
      setIsFullscreen(true)
    } else {
      document.exitFullscreen()
      setIsFullscreen(false)
    }
  }

  return (
    <header className={styles.header}>
      <div className={styles.left}>
        {/* 菜单折叠按钮 */}
        {showMenuButton && (
          <Tooltip title={menuOpen ? '收起菜单' : '展开菜单'}>
            <Button
              type="text"
              icon={menuOpen ? <MenuFoldOutlined /> : <MenuUnfoldOutlined />}
              onClick={toggleMenuOpen}
            />
          </Tooltip>
        )}

        <Logo />

        {/* 刷新按钮 */}
        <Tooltip title="刷新页面">
          <Button type="text" icon={<GlobalOutlined />} onClick={refresh} />
        </Tooltip>

        {/* 面包屑 */}
        {showBreadcrumb && <Breadcrumb />}
      </div>

      <div className={styles.right}>
        {/* 全局搜索 */}
        {showGlobalSearch && (
          <Button
            type="text"
            className={styles.searchBtn}
            onClick={() => setSearchOpen(true)}
          >
            搜索...
          </Button>
        )}

        {/* 全屏 */}
        {showFullscreen && (
          <Tooltip title={isFullscreen ? '退出全屏' : '全屏'}>
            <Button
              type="text"
              icon={isFullscreen ? <FullscreenExitOutlined /> : <FullscreenOutlined />}
              onClick={toggleFullscreen}
            />
          </Tooltip>
        )}

        {/* 通知 */}
        {showNotification && (
          <Notice>
            <Badge count={5}>
              <Button type="text" icon={<BellOutlined />} />
            </Badge>
          </Notice>
        )}

        {/* 设置 */}
        {showSettings && (
          <Tooltip title="设置">
            <Button type="text" icon={<SettingOutlined />} />
          </Tooltip>
        )}

        {/* 主题切换 */}
        <ThemeToggle />

        {/* 用户菜单 */}
        <UserMenu />
      </div>

      {/* 全局搜索弹窗 */}
      <GlobalSearch open={searchOpen} onClose={() => setSearchOpen(false)} />
    </header>
  )
}
```

### Sidebar 侧边栏组件

```tsx
// layouts/components/Sidebar/index.tsx
import { useMemo } from 'react'
import { useLocation, useNavigate } from 'react-router-dom'
import { Menu, Scrollbar } from 'antd'
import type { MenuProps } from 'antd'
import { useLayoutStore } from '@/store/modules/layout'
import { useMenuStore } from '@/store/modules/menu'
import SubMenu from './SubMenu'
import styles from './Sidebar.module.scss'

export default function Sidebar() {
  const location = useLocation()
  const navigate = useNavigate()
  const { menuOpen, menuOpenWidth, uniqueOpened } = useLayoutStore()
  const { menuList } = useMenuStore()

  const currentPath = location.pathname

  // 转换菜单数据为 Ant Design Menu 格式
  const menuItems: MenuProps['items'] = useMemo(() => {
    return menuList.map((item) => convertMenuItem(item))
  }, [menuList])

  function convertMenuItem(item: MenuItem): MenuProps['items'][number] {
    const hasChildren = item.children && item.children.length > 0

    if (hasChildren) {
      return {
        key: item.path,
        icon: item.icon && <Icon icon={item.icon} />,
        label: item.title,
        children: item.children?.map(convertMenuItem),
      }
    }

    return {
      key: item.path,
      icon: item.icon && <Icon icon={item.icon} />,
      label: item.title,
    }
  }

  const handleMenuClick: MenuProps['onClick'] = ({ key }) => {
    navigate(key)
  }

  return (
    <aside
      className={styles.sidebar}
      style={{
        width: menuOpen ? menuOpenWidth : 64,
        transition: 'width 0.3s ease',
      }}
    >
      <Scrollbar>
        <Menu
          mode="inline"
          theme="light"
          selectedKeys={[currentPath]}
          defaultOpenKeys={getDefaultOpenKeys(currentPath, menuList)}
          items={menuItems}
          inlineCollapsed={!menuOpen}
          uniqueOpened={uniqueOpened}
          onClick={handleMenuClick}
        />
      </Scrollbar>
    </aside>
  )
}

// 获取默认展开的菜单 keys
function getDefaultOpenKeys(path: string, menuList: MenuItem[]): string[] {
  const keys: string[] = []
  
  for (const item of menuList) {
    if (item.children?.some((child) => path.startsWith(child.path))) {
      keys.push(item.path)
    }
  }
  
  return keys
}
```

### TabsNav 标签页导航

```tsx
// layouts/components/Tabs/index.tsx
import { useRef, useEffect } from 'react'
import { Tabs, Dropdown, Button } from 'antd'
import type { TabsProps } from 'antd'
import { CloseOutlined, DownOutlined } from '@ant-design/icons'
import { useTabsStore } from '@/store/modules/tabs'
import { useLayoutStore } from '@/store/modules/layout'
import styles from './Tabs.module.scss'

export default function TabsNav() {
  const containerRef = useRef<HTMLDivElement>(null)
  const { tabs, activeTab, setActiveTab, removeTab } = useTabsStore()
  const { showWorkTab, tabStyle } = useLayoutStore()

  if (!showWorkTab) return null

  const tabItems: TabsProps['items'] = tabs.map((tab) => ({
    key: tab.path,
    label: (
      <span className={styles.tabLabel}>
        {tab.icon && <span className={styles.tabIcon}>{tab.icon}</span>}
        {tab.customTitle || tab.title}
        {tabs.length > 1 && !tab.fixedTab && (
          <CloseOutlined
            className={styles.closeIcon}
            onClick={(e) => {
              e.stopPropagation()
              removeTab(tab.path)
            }}
          />
        )}
        {tab.fixedTab && <span className={styles.fixedIcon}>📌</span>}
      </span>
    ),
  }))

  const contextMenuItems = [
    { key: 'refresh', label: '刷新' },
    { key: 'fixed', label: activeTab ? '取消固定' : '固定' },
    { type: 'divider' as const },
    { key: 'left', label: '关闭左侧' },
    { key: 'right', label: '关闭右侧' },
    { key: 'other', label: '关闭其他' },
    { key: 'all', label: '关闭全部' },
  ]

  const handleContextMenuClick: MenuProps['onClick'] = ({ key }) => {
    const store = useTabsStore.getState()
    switch (key) {
      case 'refresh':
        window.location.reload()
        break
      case 'fixed':
        store.toggleFixed(activeTab)
        break
      case 'left':
        store.removeLeft(activeTab)
        break
      case 'right':
        store.removeRight(activeTab)
        break
      case 'other':
        store.removeOthers(activeTab)
        break
      case 'all':
        store.removeAll()
        break
    }
  }

  return (
    <div className={`${styles.tabs} ${styles[tabStyle]}`}>
      <div className={styles.tabsContainer} ref={containerRef}>
        <Tabs
          activeKey={activeTab}
          onChange={setActiveTab}
          items={tabItems}
          size="small"
        />
      </div>
      <Dropdown
        menu={{ items: contextMenuItems, onClick: handleContextMenuClick }}
        trigger={['click']}
      >
        <Button type="text" size="small" icon={<DownOutlined />} />
      </Dropdown>
    </div>
  )
}
```

### Breadcrumb 面包屑组件

```tsx
// layouts/components/Header/Breadcrumb.tsx
import { Breadcrumb } from 'antd'
import { useLocation, Link } from 'react-router-dom'
import { HomeOutlined } from '@ant-design/icons'
import { useMenuStore } from '@/store/modules/menu'

export default function Breadcrumb() {
  const location = useLocation()
  const { menuList } = useMenuStore()
  const pathSnippets = location.pathname.split('/').filter((i) => i)

  // 根据路径生成面包屑
  const breadcrumbItems = generateBreadcrumb(pathSnippets, menuList)

  return (
    <Breadcrumb
      items={[
        {
          title: (
            <Link to="/">
              <HomeOutlined />
            </Link>
          ),
        },
        ...breadcrumbItems,
      ]}
    />
  )
}

function generateBreadcrumb(
  paths: string[],
  menuList: MenuItem[]
): BreadcrumbItem[] {
  const items: BreadcrumbItem[] = []
  let currentList = menuList

  for (let i = 0; i < paths.length; i++) {
    const path = '/' + paths.slice(0, i + 1).join('/')
    const current = currentList.find((item) => item.path === path)

    if (current) {
      items.push({
        title: current.meta?.title || current.title,
      })

      if (current.children) {
        currentList = current.children
      }
    }
  }

  return items
}
```

### UserMenu 用户菜单

```tsx
// layouts/components/Header/UserMenu.tsx
import { Dropdown, Avatar, Space, Menu } from 'antd'
import { UserOutlined, SettingOutlined, LogoutOutlined } from '@ant-design/icons'
import { useNavigate } from 'react-router-dom'
import { useUserStore } from '@/store/modules/user'

export default function UserMenu() {
  const navigate = useNavigate()
  const { userInfo, logout } = useUserStore()

  const menuItems = [
    {
      key: 'profile',
      icon: <UserOutlined />,
      label: '个人中心',
    },
    {
      key: 'settings',
      icon: <SettingOutlined />,
      label: '账号设置',
    },
    { type: 'divider' as const },
    {
      key: 'logout',
      icon: <LogoutOutlined />,
      label: '退出登录',
      danger: true,
    },
  ]

  const handleMenuClick = ({ key }: { key: string }) => {
    switch (key) {
      case 'profile':
        navigate('/profile')
        break
      case 'settings':
        navigate('/settings')
        break
      case 'logout':
        logout()
        navigate('/login')
        break
    }
  }

  return (
    <Dropdown
      menu={{ items: menuItems, onClick: handleMenuClick }}
      trigger={['click']}
      placement="bottomRight"
    >
      <Space className={styles.userMenu}>
        <Avatar src={userInfo?.avatar} icon={<UserOutlined />} />
        <span>{userInfo?.name || 'Admin'}</span>
      </Space>
    </Dropdown>
  )
}
```

## 主题管理

### useTheme Hook

```typescript
// hooks/useTheme.ts
import { useEffect } from 'react'
import { useLayoutStore } from '@/store/modules/layout'
import { themeColors } from '@/config/app'

export function useTheme() {
  const { themeType, themeColor, setTheme } = useLayoutStore()

  // 判断是否为暗色模式
  const isDark = computed(() => {
    if (themeType === 'dark') return true
    if (themeType === 'light') return false
    // auto 模式
    return window.matchMedia('(prefers-color-scheme: dark)').matches
  })

  // 应用主题到 document
  useEffect(() => {
    const root = document.documentElement

    if (isDark) {
      root.classList.add('dark')
    } else {
      root.classList.remove('dark')
    }

    // 应用主题色
    root.style.setProperty('--theme-color', themeColor)
  }, [themeType, isDark, themeColor])

  // 监听系统主题变化
  useEffect(() => {
    if (themeType !== 'auto') return

    const mediaQuery = window.matchMedia('(prefers-color-scheme: dark)')
    const handler = (e: MediaQueryListEvent) => {
      document.documentElement.classList.toggle('dark', e.matches)
    }

    mediaQuery.addEventListener('change', handler)
    return () => mediaQuery.removeEventListener('change', handler)
  }, [themeType])

  // 切换主题
  const toggleTheme = () => {
    const themes = ['light', 'dark', 'auto']
    const currentIndex = themes.indexOf(themeType)
    const nextTheme = themes[(currentIndex + 1) % themes.length]
    setTheme(nextTheme as 'light' | 'dark' | 'auto')
  }

  return { isDark, themeType, toggleTheme }
}
```

### Tailwind CSS 深色模式配置

```typescript
// tailwind.config.ts
import type { Config } from 'tailwindcss'

export default {
  darkMode: 'class',
  content: ['./index.html', './src/**/*.{js,ts,jsx,tsx}'],
  theme: {
    extend: {
      colors: {
        primary: {
          50: '#f0f9ff',
          500: '#3b82f6',
          600: '#2563eb',
          700: '#1d4ed8',
        },
      },
    },
  },
  plugins: [],
} satisfies Config
```

## 路由配置

### React Router 路由设置

```tsx
// router/index.tsx
import { createBrowserRouter, RouterProvider, Navigate } from 'react-router-dom'
import BasicLayout from '@/layouts/BasicLayout'
import Dashboard from '@/pages/Dashboard'
import UserList from '@/pages/system/UserList'
import Login from '@/pages/Login'

const router = createBrowserRouter([
  {
    path: '/login',
    element: <Login />,
  },
  {
    path: '/',
    element: <Navigate to="/admin/dashboard" replace />,
  },
  {
    path: '/admin',
    element: <BasicLayout />,
    children: [
      {
        index: true,
        element: <Navigate to="dashboard" replace />,
      },
      {
        path: 'dashboard',
        element: <Dashboard />,
        meta: { title: '工作台', icon: 'DashboardOutlined' },
      },
      {
        path: 'system',
        children: [
          {
            path: 'user',
            element: <UserList />,
            meta: { title: '用户管理', icon: 'UserOutlined' },
          },
          {
            path: 'role',
            element: <RoleList />,
            meta: { title: '角色管理', icon: 'TeamOutlined' },
          },
          {
            path: 'menu',
            element: <MenuList />,
            meta: { title: '菜单管理', icon: 'MenuOutlined' },
          },
        ],
      },
    ],
  },
])

export default function Router() {
  return <RouterProvider router={router} />
}
```

### 路由守卫

```tsx
// router/guards.tsx
import { useEffect } from 'react'
import { useNavigate, useLocation } from 'react-router-dom'
import { useUserStore } from '@/store/modules/user'
import { useTabsStore } from '@/store/modules/tabs'

export function useRouteGuard() {
  const navigate = useNavigate()
  const location = useLocation()
  const { isLogin } = useUserStore()
  const { openTab } = useTabsStore()

  useEffect(() => {
    // 检查登录状态
    if (!isLogin && !location.pathname.startsWith('/login')) {
      navigate('/login', { replace: true })
      return
    }

    // 登录后自动打开首页
    if (isLogin && location.pathname === '/') {
      navigate('/admin/dashboard', { replace: true })
    }

    // 路由变化时自动添加标签页
    if (isLogin && location.pathname !== '/login') {
      const route = findRouteByPath(location.pathname)
      if (route?.meta?.title) {
        openTab({
          path: location.pathname,
          name: location.pathname,
          title: route.meta.title,
          icon: route.meta.icon,
        })
      }
    }
  }, [location.pathname, isLogin])
}

// 根据路径查找路由配置
function findRouteByPath(path: string) {
  // 实现路由查找逻辑
}
```

## 响应式布局

### 移动端适配

```tsx
// layouts/components/Sidebar/Sidebar.tsx
import { useState, useEffect } from 'react'
import { Drawer } from 'antd'
import { useLocation } from 'react-router-dom'
import { useLayoutStore } from '@/store/modules/layout'

const MOBILE_BREAKPOINT = 768

export default function Sidebar() {
  const [mobileOpen, setMobileOpen] = useState(false)
  const location = useLocation()
  const { menuOpen, toggleMenuOpen } = useLayoutStore()

  // 检测是否为移动端
  const isMobile = typeof window !== 'undefined' && window.innerWidth < MOBILE_BREAKPOINT

  // 移动端路由变化时关闭侧边栏
  useEffect(() => {
    if (isMobile) {
      setMobileOpen(false)
    }
  }, [location.pathname])

  // 移动端渲染
  if (isMobile) {
    return (
      <>
        <Button onClick={() => setMobileOpen(true)}>打开菜单</Button>
        <Drawer
          open={mobileOpen}
          onClose={() => setMobileOpen(false)}
          placement="left"
          width={280}
          className="mobile-drawer"
        >
          <Menu mode="inline" {...menuProps} />
        </Drawer>
      </>
    )
  }

  return <aside className={styles.desktop}>{/* 桌面端菜单 */}</aside>
}
```

## 样式配置

### 布局样式

```scss
// layouts/BasicLayout/index.module.scss
.layout {
  min-height: 100vh;
  background: var(--bg-color);

  &.dark {
    --bg-color: #141414;
    --text-color: #e8e8e8;
  }
}

.main {
  display: flex;
  flex-direction: column;
  min-height: 100vh;
  margin-left: 240px;
  transition: margin-left 0.3s ease;
}

// 响应式适配
@media (max-width: 768px) {
  .main {
    margin-left: 0;
  }
}
```

### 侧边栏样式

```scss
// layouts/components/Sidebar/Sidebar.module.scss
.sidebar {
  position: fixed;
  left: 0;
  top: 0;
  bottom: 0;
  z-index: 100;
  background: var(--sidebar-bg);
  border-right: 1px solid var(--border-color);
  overflow: hidden;

  :global(.ant-menu) {
    height: 100%;
    border-right: 0;
  }
}
```

## 常用命令

```bash
# 安装依赖
pnpm install

# 开发环境
pnpm dev

# 生产构建
pnpm build

# 类型检查
pnpm tsc

# 代码检查
pnpm lint

# 代码修复
pnpm fix

# 格式化代码
pnpm lint:prettier
```

## 环境变量配置

```env
# .env.development
VITE_API_URL=http://localhost:8888
VITE_APP_TITLE=Art Design Pro

# .env.production
VITE_API_URL=https://api.example.com
VITE_APP_TITLE=Art Design Pro
```

## 应用配置

```typescript
// config/app.ts

/** 系统配置 */
export const AppConfig = {
  // 系统信息
  systemInfo: {
    name: 'Art Design Pro',
    version: '1.0.0',
  },

  // 主题色列表
  themeColors: [
    '#1677ff', // 默认蓝
    '#52c41a', // 绿色
    '#faad14', // 黄色
    '#f5222d', // 红色
    '#722ed1', // 紫色
    '#eb2f96', // 粉色
  ],

  // 主题风格列表
  themeList: [
    { theme: 'default', name: '默认' },
    { theme: 'bright', name: '明亮' },
    { theme: 'dark', name: '暗色' },
  ],

  // 菜单布局列表
  menuLayoutList: [
    { type: 'left', name: '左侧菜单' },
    { type: 'top', name: '顶部菜单' },
    { type: 'top-left', name: '混合菜单' },
    { type: 'dual', name: '双列菜单' },
  ],

  // 首页路径
  homePath: '/admin/dashboard',
}
```

## 参考资源

- React 官方文档: https://react.dev/
- Ant Design 官方文档: https://ant.design/
- Tailwind CSS 官方文档: https://tailwindcss.com/
- Zustand 官方文档: https://zustand-demo.pmnd.rs/
- React Router 官方文档: https://reactrouter.com/