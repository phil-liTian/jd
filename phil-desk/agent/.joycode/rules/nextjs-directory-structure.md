# React 项目目录结构指南

## 通用 React 项目结构 (Vite / CRA)

```
my-react-app/
├── public/                   # 静态资源 (直接映射到 / 路径)
│   ├── images/
│   ├── fonts/
│   └── favicon.ico
├── src/                      # 源代码目录
│   ├── assets/               # 静态资源 (会被构建处理)
│   │   ├── images/
│   │   ├── styles/
│   │   └── fonts/
│   ├── components/           # 可复用组件
│   │   ├── common/           # 通用组件 (Button, Modal, Input 等)
│   │   ├── layout/           # 布局组件 (Header, Footer, Sidebar 等)
│   │   └── features/         # 业务功能组件
│   ├── pages/                # 页面组件 (路由页面)
│   │   ├── Home/
│   │   ├── About/
│   │   └── User/
│   │       └── index.tsx
│   ├── hooks/                # 自定义 Hooks
│   │   ├── useAuth.ts
│   │   └── useLocalStorage.ts
│   ├── services/             # API 服务层
│   │   ├── api.ts
│   │   └── user.ts
│   ├── stores/               # 状态管理 (Zustand/Redux)
│   │   └── userStore.ts
│   ├── utils/                # 工具函数
│   │   ├── format.ts
│   │   └── validate.ts
│   ├── types/                # TypeScript 类型定义
│   │   └── index.ts
│   ├── constants/            # 常量定义
│   ├── layouts/              # 布局组件
│   │   └── MainLayout.tsx
│   ├── routes/               # 路由配置
│   │   └── index.tsx
│   ├── App.tsx               # 根组件
│   ├── main.tsx              # 入口文件
│   └── vite-env.d.ts         # Vite 类型声明
├── .env                      # 环境变量
├── .env.development          # 开发环境变量
├── .env.production           # 生产环境变量
├── index.html                # HTML 入口
├── vite.config.ts            # Vite 配置
├── tsconfig.json             # TypeScript 配置
├── tailwind.config.js        # Tailwind 配置 (如有)
├── postcss.config.js         # PostCSS 配置 (如有)
└── package.json
```

## 目录说明

| 目录/文件 | 说明 |
|-----------|------|
| `public/` | 静态资源目录，不经过构建处理，直接映射到 `/` |
| `src/` | 源代码目录，包含所有业务代码 |
| `src/components/` | 可复用 UI 组件，按功能分类 |
| `src/pages/` | 页面组件，每个文件夹对应一个路由页面 |
| `src/hooks/` | 自定义 React Hooks |
| `src/services/` | API 请求服务层 |
| `src/stores/` | 状态管理 (Zustand/Redux/Context) |
| `src/utils/` | 工具函数 |
| `src/types/` | TypeScript 类型定义 |
| `src/routes/` | 路由配置 (React Router) |
| `src/layouts/` | 页面布局组件 |

## 路由组织方式

### 方式 1: 页面文件夹模式
```
pages/
├── Home/
│   ├── index.tsx        # /home 或 /
│   └── components/      # 页面私有组件
├── About/
│   └── index.tsx        # /about
└── User/
    ├── index.tsx        # /user
    └── [id].tsx         # /user/:id (动态路由)
```

### 方式 2: 扁平化结构
```
pages/
├── Home.tsx
├── About.tsx
├── User.tsx
└── UserDetail.tsx       # /user/:id
```

## 组件组织原则

### 按功能模块划分 (推荐)
```
components/
├── common/              # 跨项目可复用的基础组件
│   ├── Button/
│   │   ├── Button.tsx
│   │   ├── Button.module.css
│   │   └── index.ts
│   └── Modal/
├── layout/              # 布局相关组件
│   ├── Header/
│   ├── Footer/
│   └── Sidebar/
└── features/            # 业务特定组件
    ├── UserCard/
    └── ProductList/
```

### 按页面划分
```
components/
├── Home/
│   ├── Hero/
│   └── Features/
└── User/
    ├── UserForm/
    └── UserList/
```

## 状态管理选择

| 方案 | 适用场景 |
|------|----------|
| React Context | 小型项目、低频状态更新 |
| Zustand | 中型项目、需要简单 API |
| Redux Toolkit | 大型项目、需要中间件 |
| Jotai | 原子化状态、需要派生状态 |

## 最佳实践

1. **使用 Vite**: 新项目优先使用 Vite，开发体验更好
2. **src 目录**: 始终将应用代码放在 `src/` 下
3. **组件组织**: 按功能模块划分，页面私有组件放各自目录下
4. **类型安全**: 使用 TypeScript，避免使用 `any`
5. **API 分离**: 将 API 调用统一放在 `services/` 目录
6. **环境变量**: 使用 `.env` 文件，敏感信息加前缀 `VITE_`
7. **路径别名**: 配置 `@/` 指向 `src/`，简化导入路径

## Vite 路径别名配置

```ts
// vite.config.ts
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import path from 'path'

export default defineConfig({
  plugins: [react()],
  resolve: {
    alias: {
      '@': path.resolve(__dirname, './src'),
    },
  },
})
```

## Axios 封装示例

```ts
// src/services/api.ts
import axios, { AxiosInstance, AxiosRequestConfig, AxiosResponse, AxiosError } from 'axios'
import { useAuthStore } from '@/stores/authStore'

// 创建 axios 实例
const createApiClient = (): AxiosInstance => {
  const client = axios.create({
    baseURL: import.meta.env.VITE_API_BASE_URL || '/api',
    timeout: 15000,
    headers: {
      'Content-Type': 'application/json',
    },
  })

  // 请求拦截器
  client.interceptors.request.use(
    (config) => {
      const token = useAuthStore.getState().token
      if (token) {
        config.headers.Authorization = `Bearer ${token}`
      }
      return config
    },
    (error) => {
      return Promise.reject(error)
    }
  )

  // 响应拦截器
  client.interceptors.response.use(
    (response: AxiosResponse) => {
      return response.data
    },
    (error: AxiosError) => {
      const { response } = error
      
      if (response) {
        switch (response.status) {
          case 401:
            // 处理未授权
            useAuthStore.getState().logout()
            break
          case 403:
            console.error('没有权限访问')
            break
          case 404:
            console.error('请求资源不存在')
            break
          case 500:
            console.error('服务器错误')
            break
          default:
            console.error('请求失败')
        }
      }
      
      return Promise.reject(error)
    }
  )

  return client
}

export const apiClient = createApiClient()

// 封装常用请求方法
export const api = {
  get: <T = any>(url: string, config?: AxiosRequestConfig): Promise<T> =>
    apiClient.get(url, config),
  
  post: <T = any>(url: string, data?: any, config?: AxiosRequestConfig): Promise<T> =>
    apiClient.post(url, data, config),
  
  put: <T = any>(url: string, data?: any, config?: AxiosRequestConfig): Promise<T> =>
    apiClient.put(url, data, config),
  
  delete: <T = any>(url: string, config?: AxiosRequestConfig): Promise<T> =>
    apiClient.delete(url, config),
  
  patch: <T = any>(url: string, data?: any, config?: AxiosRequestConfig): Promise<T> =>
    apiClient.patch(url, data, config),
}

export default api
```

### 使用示例

```ts
// src/services/user.ts
import { api } from './api'

export interface User {
  id: number
  name: string
  email: string
}

export const userService = {
  getList: (params?: any) => api.get<User[]>('/users', { params }),
  
  getById: (id: number) => api.get<User>(`/users/${id}`),
  
  create: (data: Partial<User>) => api.post<User>('/users', data),
  
  update: (id: number, data: Partial<User>) => api.put<User>(`/users/${id}`, data),
  
  delete: (id: number) => api.delete(`/users/${id}`),
}
```

```json
// tsconfig.json
{
  "compilerOptions": {
    "baseUrl": ".",
    "paths": {
      "@/*": ["src/*"]
    }
  }
}