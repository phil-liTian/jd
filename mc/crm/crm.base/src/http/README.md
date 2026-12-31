# HTTP 请求库使用文档

本库基于 Axios 封装，提供统一的 HTTP 请求处理方式，包含请求拦截、响应拦截、重复请求取消、自动重试等功能。

## 目录

- [目录结构](#目录结构)
- [响应数据格式](#响应数据格式)
- [基本使用](#基本使用)
- [API 参考](#api-参考)
- [配置选项](#配置选项)
- [CreateAxiosOptions 入参](#createaxiosoptions-入参)
- [使用示例](#使用示例)
- [错误处理](#错误处理)
- [高级用法](#高级用法)
- [最佳实践](#最佳实践)
- [模块联邦使用](#模块联邦使用)
- [拦截器扩展与源码说明](#拦截器扩展与源码说明)
- [常见问题](#常见问题)

## 目录结构

```
src/http/
├── index.ts          # 入口：transform 实现、createAxios、defHttp 导出
├── Axios.ts          # JDAxios 类：封装请求方法、拦截器装配
├── AxiosCancel.ts    # 重复请求取消（基于 AbortController）
├── AxiosRetry.ts     # 请求自动重试机制
├── axiosTransform.ts # AxiosTransform 抽象类及 CreateAxiosOptions 接口
├── type.ts           # RequestOptions、Result、UploadFileParams 等类型
├── enum.ts           # ResultEnum、ContentTypeEnum、RequestEnum 枚举
├── helper.ts         # joinTimestamp、setObjToUrlParams、formatRequestDate 工具函数
└── utils.ts          # deepMerge、getToken 工具函数
```

## 响应数据格式

后端统一响应结构如下：

```typescript
interface Result<T = any> {
  m: number;   // 状态码，1 表示成功，5000 表示服务器错误
  d: T;        // 业务数据，d.bizCode === 1 表示业务成功
  e: string;   // 错误信息
}
```

请求成功条件：`m === 1` 且 `d.bizCode === undefined || d.bizCode === 1`。

## 基本使用

### 默认实例

```typescript
import { defHttp } from '@/http';

// GET 请求
const getUserInfo = async () => {
  const userInfo = await defHttp.get({ url: '/api/user' });
  return userInfo;
};

// POST 请求
const createUser = async (userData: any) => {
  const result = await defHttp.post({ url: '/api/user', data: userData });
  return result;
};
```

### 创建自定义实例

```typescript
import { createAxios } from '@/http';

const customHttp = createAxios({
  requestOptions: {
    apiUrl: 'https://api.example.com',
    urlPrefix: '/v1',
  },
});
```

## API 参考

### JDAxios 请求方法

所有请求方法的第一个参数为 `AxiosRequestConfig`，第二个可选参数为 `RequestOptions`（用于覆盖实例级默认配置）。

| 方法 | 签名 | 说明 |
|------|------|------|
| `get` | `get<T>(config, options?)` | GET 请求 |
| `post` | `post<T>(config, options?)` | POST 请求 |
| `put` | `put<T>(config, options?)` | PUT 请求 |
| `delete` | `delete<T>(config, options?)` | DELETE 请求 |
| `request` | `request<T>(config, options?)` | 通用请求 |
| `uploadFile` | `uploadFile<T>(config, params)` | 文件上传 |
| `setHeader` | `setHeader(headers)` | 设置全局请求头 |
| `getAxios` | `getAxios()` | 获取原生 AxiosInstance |

### RequestOptions 配置项

| 参数 | 类型 | 默认值 | 说明 |
|------|------|--------|------|
| `isReturnNativeResponse` | `boolean` | `false` | 返回原生 AxiosResponse（含 headers 等） |
| `isTransformResponse` | `boolean` | `true` | 是否对响应数据进行 transform 处理 |
| `joinPrefix` | `boolean` | `true` | 是否拼接 urlPrefix |
| `urlPrefix` | `string` | `''` | URL 前缀 |
| `apiUrl` | `string` | `''` | API 基础地址 |
| `joinTime` | `boolean` | `true` | GET 请求是否追加时间戳 `_t` |
| `joinParamsToUrl` | `boolean` | `false` | 是否将参数拼接至 URL |
| `formatDate` | `boolean` | `true` | 是否格式化请求参数中的日期 |
| `dateTimeFormat` | `string` | `'YYYY-MM-DD HH:mm:ss'` | 日期格式化模板 |
| `withToken` | `boolean` | — | 是否携带 Token（Bearer） |
| `ignoreCancelToken` | `boolean` | `true` | `true` 允许重复请求；`false` 自动取消上一个相同请求 |
| `retryRequest` | `RetryRequest` | 见下方 | 自动重试配置 |

### RetryRequest 配置项

| 参数 | 类型 | 默认值 | 说明 |
|------|------|--------|------|
| `isOpenRetry` | `boolean` | `true` | 是否开启重试 |
| `count` | `number` | `5` | 最大重试次数 |
| `waitTime` | `number` | `100` | 每次重试的等待时间（ms） |

> 重试仅对 GET 请求且非 401 响应生效。

## CreateAxiosOptions 入参

`createAxios(opt)` 接收 `Partial<CreateAxiosOptions>`。`CreateAxiosOptions` 继承自 Axios 原生 `AxiosRequestConfig`，并扩展 3 个定制字段（`axiosTransform.ts:14`）：

| 字段 | 类型 | 默认值 | 说明 |
|------|------|--------|------|
| `transform` | `AxiosTransform` | `index.ts` 内置 transform | 拦截器与响应处理的实现，可整体替换以自定义行为 |
| `authenticationScheme` | `string` | `''` | Token 鉴权方案前缀，如 `'Bearer'`，注入到 `Authorization` 头 |
| `requestOptions` | `RequestOptions` | 见下方默认 | 请求级行为配置（前缀、时间戳、取消、重试等） |
| `headers` | `AxiosRequestHeaders` | `{ 'Content-Type': 'application/json;charset=UTF-8' }` | 全局请求头（继承自 AxiosRequestConfig） |
| `timeout` | `number` | `10000` | 请求超时（ms） |
| `baseURL` | `string` | `''` | Axios 原生 baseURL，注意：`requestOptions.apiUrl` 也会拼接 url，二者可二选一 |
| `withCredentials` | `boolean` | `false` | 跨域是否携带 Cookie |
| `responseType` | `'json' \| 'blob' \| 'text' \| ...` | `'json'` | 响应数据类型，下载文件时用 `'blob'` |
| 其他 Axios 原生字段 | — | — | `paramsSerializer`、`adapter`、`proxy`、`decompress` 等均透传 |

### `createAxios` 默认值（`index.ts:153`）

```typescript
{
  timeout: 10 * 1000,
  authenticationScheme: '',
  transform: clone(transform),     // 内置 transform
  header: { 'Content-Type': ContentTypeEnum.JSON },
  requestOptions: {
    isReturnNativeResponse: false,
    isTransformResponse: true,
    joinPrefix: true,
    urlPrefix: '',
    apiUrl: '',
    joinTime: true,
    joinParamsToUrl: false,
    formatDate: true,
    dateTimeFormat: '',
    ignoreCancelToken: true,
    retryRequest: { count: 5, isOpenRetry: true, waitTime: 100 },
  },
}
```

### 可满足的定制需求

通过 `CreateAxiosOptions` 与 `requestOptions` 可覆盖以下定制场景：

| 需求 | 配置方式 |
|------|---------|
| 切换后端域名 / 网关 | `requestOptions.apiUrl: 'https://api.example.com'` |
| 为一组接口加统一前缀 | `requestOptions.urlPrefix: '/v1'` |
| 多业务域多实例 | 调用 `createAxios({ requestOptions: { apiUrl, urlPrefix } })` 为每个域创建独立实例 |
| 关闭 GET 时间戳防缓存 | `requestOptions.joinTime: false` |
| 不格式化 dayjs 等日期对象 | `requestOptions.formatDate: false` |
| 自定义日期格式 | `requestOptions.dateTimeFormat: 'YYYY/MM/DD'` |
| 防止重复请求自动取消 | `requestOptions.ignoreCancelToken: false`（相同 method+url+data 自动取消上一次） |
| 关闭 GET 自动重试 | `requestOptions.retryRequest: { isOpenRetry: false }` |
| 调整重试次数与间隔 | `requestOptions.retryRequest: { count: 3, waitTime: 500 }` |
| 携带 Token | `requestOptions.withToken: true`，Token 从 `localStorage.TOKEN__` 读取 |
| 自定义 Token 方案 | `authenticationScheme: 'Bearer'` + `withToken: true` |
| 取得原生响应头 | `requestOptions.isReturnNativeResponse: true` |
| 跳过响应 transform | `requestOptions.isTransformResponse: false`（返回原始 `{ m, d, e }`） |
| 全局换请求头 | `headers: { 'X-Tenant-Id': 'xxx' }` |
| 上传/下载文件 | 上传用 `defHttp.uploadFile`；下载配置 `responseType: 'blob'` + `isReturnNativeResponse: true` |
| 跨域带 Cookie | `withCredentials: true` |
| 自定义响应判定逻辑 | `transform: { transformResponseHook(res, options) { ... } }` 替换内置 transform |
| 追加自定义拦截器 | `createAxios(...)` 后调用 `instance.getAxios().interceptors.request.use(...)` |
| 替换请求参数序列化 | `paramsSerializer`（Axios 原生字段透传） |
| 自定义 HTTP adapter | `adapter`（Axios 原生字段透传，可用于 mock 或 node 环境特殊适配） |
| 代理转发 | `proxy`（Axios 原生字段透传） |
| 单次请求覆盖全局配置 | 调用方法时传入第二参数：`defHttp.get(config, { withToken: true, ignoreCancelToken: false })` |

### 自定义 transform 全量字段（`axiosTransform.ts:20`）

替换 `transform` 字段时可实现以下钩子（全部可选）：

| 钩子 | 触发时机 | 用途 |
|------|---------|------|
| `beforeRequestHook(config, options)` | 请求发出前 | 修改 url/params/data，注入前缀与时间戳 |
| `transformResponseHook(res, options)` | 响应回到 request() 后 | 处理 `{ m, d, e }`，提取业务数据 `d` |
| `requestCatchHook(e, options)` | transform 内部抛错 | 自定义错误转换 |
| `requestInterceptors(config, options)` | Axios 请求拦截器 | 注入 Token、自定义头 |
| `responseInterceptors(res)` | Axios 响应拦截器 | 原始响应改写 |
| `requestInterceptorsCatch(error)` | 请求拦截器错误 | 请求拦截层异常处理 |
| `responseInterceptorsCatch(axiosInstance, error)` | 响应拦截器错误 | GET 自动重试、统一错误上报 |

## 使用示例

### 1. 基本 GET 请求

```typescript
import { defHttp } from '@/http';

const getUserList = async () => {
  const list = await defHttp.get({ url: '/api/users' });
  return list;
};
```

### 2. 带查询参数的 GET 请求

```typescript
const getUserDetail = async (userId: string) => {
  const detail = await defHttp.get({
    url: '/api/user/detail',
    params: { id: userId },
  });
  return detail;
};
```

### 3. POST 请求

```typescript
const createUser = async (userData: { name: string; email: string }) => {
  const result = await defHttp.post({
    url: '/api/user/create',
    data: userData,
  });
  return result;
};
```

### 4. 文件上传

使用 `uploadFile` 方法，自动构造 `FormData`：

```typescript
import type { UploadFileParams } from '@/http';

const uploadAvatar = async (file: File) => {
  const result = await defHttp.uploadFile(
    { url: '/api/upload' },
    {
      file,
      filename: file.name,
      name: 'file',        // FormData 字段名，默认 'file'
      data: { type: 'avatar' }, // 附加参数
    }
  );
  return result;
};
```

### 5. 并发请求

```typescript
const getUserAndOrders = async (userId: string) => {
  const [userInfo, orders] = await Promise.all([
    defHttp.get({ url: '/api/user', params: { id: userId } }),
    defHttp.get({ url: '/api/orders', params: { userId } }),
  ]);
  return { userInfo, orders };
};
```

### 6. 获取原生响应（含响应头）

```typescript
import type { AxiosResponse } from 'axios';

const getWithHeaders = async () => {
  const res = await defHttp.get<AxiosResponse>(
    { url: '/api/data' },
    { isReturnNativeResponse: true }
  );
  console.log(res.headers['x-total-count']);
  return res.data;
};
```

### 7. 跳过响应 transform（获取原始 data）

```typescript
const getRawData = async () => {
  // 返回 res.data，即 { m, d, e } 原始结构
  const raw = await defHttp.get(
    { url: '/api/data' },
    { isTransformResponse: false }
  );
  return raw;
};
```

### 8. 防重复请求

```typescript
// 设置 ignoreCancelToken: false，相同请求自动取消上一次
const search = async (keyword: string) => {
  const result = await defHttp.get(
    { url: '/api/search', params: { keyword } },
    { ignoreCancelToken: false }
  );
  return result;
};
```

### 9. 携带 Token

```typescript
const getSecureData = async () => {
  const data = await defHttp.get(
    { url: '/api/secure-data' },
    { withToken: true }
  );
  return data;
};
```

Token 从 `localStorage.getItem('TOKEN__')` 读取，添加到请求头 `Authorization`。

## 错误处理

响应 transform 的内置错误处理逻辑：

| 条件 | 处理方式 |
|------|---------|
| `m === 1` 且 `bizCode` 通过 | 正常返回 `d` |
| `m === 5000` | `ElMessageBox.alert(e)` 弹框提示服务器错误并 `reject` |
| `d.bizCode !== 1` | `ElMessage.error(d.msg)` 并 `reject` |
| 其他错误 | `ElMessage.error(e)` 并 `reject` |
| 网络层错误（非 2xx） | 触发 `responseInterceptorsCatch`，GET 请求自动重试 |

在业务代码中捕获错误：

```typescript
const createOrder = async (orderData: any) => {
  try {
    const result = await defHttp.post({ url: '/api/order/create', data: orderData });
    return result;
  } catch (error) {
    // 此处 error 可能是 'request error' 字符串或 AxiosError
    console.error('创建订单失败:', error);
    throw error;
  }
};
```

## 高级用法

### 1. 创建多个业务实例

```typescript
// http/instances.ts
import { createAxios } from '@/http';

export const userHttp = createAxios({
  requestOptions: {
    apiUrl: import.meta.env.VITE_USER_API_URL,
    urlPrefix: '/user',
  },
});

export const orderHttp = createAxios({
  requestOptions: {
    apiUrl: import.meta.env.VITE_ORDER_API_URL,
    urlPrefix: '/order',
  },
});
```

### 2. 修改全局请求头

```typescript
import { defHttp } from '@/http';

// 登录成功后动态设置 Token
defHttp.setHeader({ Authorization: `Bearer ${token}` });
```

### 3. 获取原生 AxiosInstance

```typescript
const axiosInstance = defHttp.getAxios();

// 手动添加拦截器
axiosInstance.interceptors.request.use((config) => {
  config.headers['X-Request-ID'] = crypto.randomUUID();
  return config;
});
```

### 4. 自定义 transform

```typescript
import { createAxios } from '@/http';
import type { AxiosTransform } from '@/http/axiosTransform';

const myTransform: AxiosTransform = {
  transformResponseHook(res, options) {
    const { data } = res;
    if (data?.code === 0) return data.data;
    throw new Error(data?.message || '请求失败');
  },
};

const customHttp = createAxios({ transform: myTransform });
```

### 5. 禁用自动重试

```typescript
const httpNoRetry = createAxios({
  requestOptions: {
    retryRequest: { isOpenRetry: false, count: 0, waitTime: 0 },
  },
});
```

## 最佳实践

### 封装 API 模块

```typescript
// src/api/user.ts
import { defHttp } from '@/http';

export interface UserInfo {
  id: string;
  name: string;
  email: string;
  avatar?: string;
}

export const userApi = {
  getUserList: (params?: { page?: number; size?: number }) =>
    defHttp.get<UserInfo[]>({ url: '/api/users', params }),

  getUserDetail: (id: string) =>
    defHttp.get<UserInfo>({ url: `/api/user/${id}` }),

  createUser: (data: Omit<UserInfo, 'id'>) =>
    defHttp.post<UserInfo>({ url: '/api/user', data }),

  updateUser: (id: string, data: Partial<UserInfo>) =>
    defHttp.put<UserInfo>({ url: `/api/user/${id}`, data }),

  deleteUser: (id: string) =>
    defHttp.delete({ url: `/api/user/${id}` }),
};
```

### 在组件中使用

```typescript
// components/UserList.vue
import { ref, onMounted } from 'vue';
import { userApi, type UserInfo } from '@/api/user';
import { ElMessage } from 'element-plus';

const userList = ref<UserInfo[]>([]);
const loading = ref(false);

const loadUserList = async () => {
  loading.value = true;
  try {
    userList.value = await userApi.getUserList({ page: 1, size: 10 });
  } catch {
    ElMessage.error('获取用户列表失败');
  } finally {
    loading.value = false;
  }
};

onMounted(loadUserList);
```

### 类型安全示例

```typescript
interface PageResult<T> {
  list: T[];
  total: number;
}

// defHttp.get 的返回值即为 d 字段内容
const getPagedUsers = (params: { page: number; size: number }) =>
  defHttp.get<PageResult<UserInfo>>({ url: '/api/users', params });
```

## 模块联邦使用

本库通过 Vite 模块联邦以 `crm-base/JDHttp` 形式对外暴露，宿主项目（子应用）接入步骤如下：

### 1. 子应用 `vite.config.ts` 配置 remote

```typescript
import federation from '@phil/vite-plugin-federation';

export default defineConfig({
  plugins: [
    federation({
      name: 'child-app',
      remotes: {
        'crm-base': 'https://host/a/base/remoteEntry.js',
      },
      shared: {
        vue:            { singleton: true },
        'element-plus': { singleton: true },
        'vue-router':   { singleton: true },
      },
    }),
  ],
});
```

### 2. 子应用中按需引入

```typescript
// 同步引入（适合初始化阶段）
import { defHttp } from 'crm-base/JDHttp';

// 异步引入（推荐，避免首屏阻塞）
import { defineAsyncComponent } from 'vue';
const defHttp = defineAsyncComponent(() => import('crm-base/JDHttp'));
// 注：defHttp 为对象而非组件，多数场景直接同步引入更直观
```

### 3. 子应用调用示例

```typescript
// src/api/order.ts
import { defHttp } from 'crm-base/JDHttp';

export interface OrderInfo {
  orderId: string;
  amount: number;
  status: 'pending' | 'paid' | 'shipped';
}

export const orderApi = {
  getOrder: (id: string) =>
    defHttp.get<OrderInfo>({ url: '/api/order/detail', params: { id } }),
  createOrder: (data: Partial<OrderInfo>) =>
    defHttp.post<OrderInfo>({ url: '/api/order/create', data }),
};
```

### 4. 共享依赖说明

`vue`、`element-plus`、`vue-router` 在联邦配置中声明为 `singleton: true`。子应用与基座使用同一份实例，因此 `ElMessage`、`ElMessageBox` 错误提示在子应用中也能正常显示。

## 拦截器扩展与源码说明

### 整体架构

```
defHttp (createAxios)
  └── JDAxios
       ├── axios.create(options)         # 创建实例
       ├── setupInterceptors()           # 装配 4 个拦截器
       │    ├── request  → axiosCanceler.addPending + requestInterceptors(注入Token)
       │    ├── request  → requestInterceptorsCatch
       │    ├── response → axiosCanceler.removePending + responseInterceptors
       │    └── response → responseInterceptorsCatch(GET 自动重试)
       └── request() / get() / post() / put() / delete() / uploadFile()
```

### 1. 请求前处理 `beforeRequestHook`（`index.ts:20`）

职责：拼接 `urlPrefix`、`apiUrl`，GET 追加时间戳，非 GET 处理 `params`/`data` 互转，日期格式化。

```typescript
// 源码节选：非 GET 请求的 params/data 合并策略
if (Reflect.has(config, 'data') && config.data && Reflect.ownKeys(config.data).length > 0) {
  config.data = data;          // 已有 data，保留 data
  config.params = params;      // params 作为 query
} else {
  config.data = params;        // 没有 data，把 params 当 body
  config.params = undefined;
}
```

### 2. 响应处理 `transformResponseHook`（`index.ts:69`）

职责：按后端 `{ m, d, e }` 结构处理业务结果。

```typescript
// 源码节选：核心判定
const hasSuccess =
  data && Reflect.has(data, 'm') && m === ResultEnum.SUCCESS
  && (d?.bizCode === undefined || d?.bizCode === 1);

if (hasSuccess) return d;                       // 正常返回业务数据 d
else if (m === 5000) {                           // 服务器错误弹框并 reject
  ElMessageBox.alert(e || '服务器错误');
  return Promise.reject(new Error(e || '服务器错误'));
}
else if (d && d.bizCode !== 1) ElMessage.error(d.msg);  // 业务错误提示
else ElMessage.error(e);                          // 其他错误
```

未登录跳转：当 `m` 为 `1001` / `1002` 时，重定向到登录页并带上 `callbackUrl`。

### 3. Token 注入 `requestInterceptors`（`index.ts:115`）

```typescript
const token = getToken();          // 从 localStorage 读取 TOKEN__
const { withToken } = options.requestOptions || {};
if (token && withToken) {
  config.headers.Authorization =
    options.authenticationScheme ? `${options.authenticationScheme} ${token}` : token;
}
```

默认 `withToken` 未设置（不携带）；需要时单次开启：

```typescript
defHttp.get({ url: '/api/secure' }, { withToken: true });
```

### 4. 重复请求取消 `AxiosCanceler`（`AxiosCancel.ts`）

通过 `AbortController` 实现。识别 key 为 `method & url & JSON.stringify(data)`。

```typescript
// 开启：相同请求自动取消上一次
defHttp.get({ url: '/api/search', params: { q } }, { ignoreCancelToken: false });
```

手动清空全部进行中的请求：

```typescript
// 内部使用，如需对外暴露可自行扩展 JDAxios 暴露 canceler
// 当前版本未对外暴露 canceler 实例，可调用 getAxios() 后通过自定义拦截器实现
```

### 5. 自动重试 `AxiosRetry`（`AxiosRetry.ts`）

仅对 `GET` 请求且 `error.response.status !== 401` 生效。重试时清除返回的 `headers`，使用默认 headers 重新发送。

```typescript
// 关闭重试
defHttp.get(
  { url: '/api/data' },
  { retryRequest: { isOpenRetry: false, count: 0, waitTime: 0 } }
);
```

### 6. 文件上传 `uploadFile`（`Axios.ts:178`）

自动构造 `FormData`，强制 `multipart/form-data`，并设置 `ignoreCancelToken: true` 避免被取消。

```typescript
const result = await defHttp.uploadFile<{ url: string }>(
  { url: '/api/upload' },
  {
    file,                                  // File | Blob
    filename: file.name,                   // 上传文件名
    name: 'file',                          // FormData 字段名
    data: { bizType: 'avatar' },           // 附加字段
  }
);
```

### 7. 文件下载（基于 `getAxios` 自定义）

库未直接封装下载方法，推荐通过 `isReturnNativeResponse` + `responseType: 'blob'` 实现：

```typescript
const downloadFile = async (url: string, filename: string) => {
  const res = await defHttp.get<Blob>(
    { url, responseType: 'blob' },
    { isReturnNativeResponse: true, isTransformResponse: false }
  );
  const blob = res.data as Blob;
  const link = document.createElement('a');
  link.href = URL.createObjectURL(blob);
  link.download = filename;
  link.click();
  URL.revokeObjectURL(link.href);
};
```

### 8. 自定义拦截器（基于 `getAxios`）

```typescript
import { defHttp } from '@/http';

const axiosInstance = defHttp.getAxios();

// 追加请求 ID
axiosInstance.interceptors.request.use((config) => {
  config.headers['X-Request-ID'] = crypto.randomUUID();
  return config;
});

// 统一错误上报
axiosInstance.interceptors.response.use(
  (res) => res,
  (err) => {
    reportToMonitor(err);
    return Promise.reject(err);
  }
);
```

### 9. 表单格式化（`supportFormData`，`Axios.ts:65`）

当 `Content-Type` 为 `application/x-www-form-urlencoded` 时，自动用 `qs.stringify` 转换 `data`：

```typescript
// 方式 1：通过 setHeader 全局设置
defHttp.setHeader({ 'Content-Type': 'application/x-www-form-urlencoded;charset=UTF-8' });

// 方式 2：单次请求指定
defHttp.post({
  url: '/api/login',
  data: { username, password },
  headers: { 'Content-Type': 'application/x-www-form-urlencoded;charset=UTF-8' },
});
```

### 10. 并发请求与容错

```typescript
import { defHttp } from '@/http';

// Promise.all：一个失败即全部失败
const [user, orders] = await Promise.all([
  defHttp.get({ url: '/api/user', params: { id } }),
  defHttp.get({ url: '/api/orders', params: { id } }),
]);

// Promise.allSettled：允许部分失败
const results = await Promise.allSettled([
  defHttp.get({ url: '/api/optional-feature' }),
  defHttp.get({ url: '/api/main-feature' }),
]);
const data = results
  .filter((r): r is PromiseFulfilledResult<any> => r.status === 'fulfilled')
  .map(r => r.value);
```

### 11. TypeScript 泛型约束

```typescript
interface UserListResult {
  list: UserInfo[];
  total: number;
  page: number;
}

// defHttp.get<T> 的返回值即后端响应的 d 字段，类型为 T
const result = await defHttp.get<UserListResult>({
  url: '/api/users',
  params: { page: 1, size: 10 },
});
// result 类型：UserListResult
result.list.forEach(u => console.log(u.name));
```

### 12. 主动取消请求（`AbortController`）

```typescript
const controller = new AbortController();

const fetchOnDemand = (q: string) =>
  defHttp.get(
    { url: '/api/search', params: { q }, signal: controller.signal },
    { ignoreCancelToken: true }   // 避免 AxiosCanceler 覆盖 signal
  );

// 用户清空搜索框时取消
controller.abort();
```

## 常见问题

### 1. 如何处理开发环境跨域？

在 `vite.config.ts` 中配置代理：

```typescript
export default defineConfig({
  server: {
    proxy: {
      '/api': {
        target: 'https://api.example.com',
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/api/, ''),
      },
    },
  },
});
```

### 2. Token 存储在哪里？

Token 通过 `localStorage.getItem('TOKEN__')` 读取，常量 `TOKEN_KEY = 'TOKEN__'` 定义在 [`enum.ts`](./enum.ts)。

### 3. 如何关闭 GET 请求时间戳？

```typescript
defHttp.get({ url: '/api/data' }, { joinTime: false });
```

### 4. 为什么 POST 请求的参数放在 `data` 而不是 `params`？

`beforeRequestHook` 中对非 GET 请求会将 `params` 自动合并到 `data`，若 `config.data` 已有数据则保持各自独立。建议统一使用 `data` 传递请求体，`params` 传递 Query 参数。
