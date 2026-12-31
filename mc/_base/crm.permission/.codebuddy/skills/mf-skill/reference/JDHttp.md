# HTTP 请求库使用文档

本库基于 Axios 封装，提供了统一的 HTTP 请求处理方式，包含请求拦截、响应拦截、错误处理等功能。

## 目录

- [基本使用](#基本使用)
- [API 参考](#api-参考)
- [配置选项](#配置选项)
- [使用示例](#使用示例)
- [错误处理](#错误处理)
- [高级用法](#高级用法)

## 基本使用

### 默认实例

```typescript
import { defHttp } from "@/http";

// GET 请求
const getUserInfo = async () => {
  const userInfo = await defHttp.get("/api/user");
  return userInfo;
};

// POST 请求
const createUser = async (userData: any) => {
  const result = await defHttp.post("/api/user", userData);
  return result;
};
```

### 创建自定义实例

```typescript
import { createAxios } from "@/http";

const customHttp = createAxios({
  requestOptions: {
    apiUrl: "https://api.example.com",
    urlPrefix: "/v1",
    timeout: 5000,
  },
});
```

## API 参考

### defHttp 方法

- `get(url, params?, config?)`: GET 请求
- `post(url, data?, config?)`: POST 请求
- `put(url, data?, config?)`: PUT 请求
- `delete(url, config?)`: DELETE 请求
- `patch(url, data?, config?)`: PATCH 请求

### 参数说明

| 参数        | 类型               | 说明          |
| ----------- | ------------------ | ------------- |
| url         | string             | 请求地址      |
| params/data | object             | 请求参数/数据 |
| config      | AxiosRequestConfig | Axios 配置    |

## 配置选项

### 默认配置

```typescript
const defaultOptions = {
  timeout: 10 * 1000, // 超时时间
  authenticationScheme: "", // 认证方案
  header: { "Content-Type": "application/json" },
  requestOptions: {
    isReturnNativeResponse: false, // 是否返回原生响应
    isTransformResponse: true, // 是否转换响应数据
    joinPrefix: true, // 是否添加前缀
    urlPrefix: "", // URL 前缀
    apiUrl: "", // API 基础地址
    joinTime: true, // 是否添加时间戳
    joinParamsToUrl: false, // 是否将参数拼接到 URL
    formatDate: true, // 是否格式化日期
    ignoreCancelToken: true, // 是否忽略取消令牌
    retryRequest: {
      count: 5, // 重试次数
      isOpenRetry: true, // 是否开启重试
      waitTime: 100, // 重试等待时间
    },
  },
};
```

### 自定义配置示例

```typescript
const customHttp = createAxios({
  timeout: 30 * 1000,
  requestOptions: {
    apiUrl: "https://api.example.com",
    urlPrefix: "/api/v2",
    retryRequest: {
      count: 3,
      isOpenRetry: false,
    },
  },
});
```

## 使用示例

### 1. 基本 GET 请求

```typescript
import { defHttp } from "@/http";

// 获取用户列表
const getUserList = async () => {
  try {
    const userList = await defHttp.get("/api/users");
    console.log("用户列表:", userList);
    return userList;
  } catch (error) {
    console.error("获取用户列表失败:", error);
  }
};
```

### 2. 带参数的 GET 请求

```typescript
// 获取用户详情
const getUserDetail = async (userId: string) => {
  try {
    const userDetail = await defHttp.get("/api/user/detail", {
      params: { id: userId },
    });
    return userDetail;
  } catch (error) {
    console.error("获取用户详情失败:", error);
  }
};
```

### 3. POST 请求

```typescript
// 创建新用户
const createUser = async (userData: { name: string; email: string }) => {
  try {
    const result = await defHttp.post("/api/user/create", userData);
    console.log("创建用户成功:", result);
    return result;
  } catch (error) {
    console.error("创建用户失败:", error);
  }
};
```

### 4. 文件上传

```typescript
// 上传文件
const uploadFile = async (file: File) => {
  const formData = new FormData();
  formData.append("file", file);

  try {
    const result = await defHttp.post("/api/upload", formData, {
      headers: {
        "Content-Type": "multipart/form-data",
      },
    });
    return result;
  } catch (error) {
    console.error("文件上传失败:", error);
  }
};
```

### 5. 并发请求

```typescript
// 同时获取用户信息和订单信息
const getUserAndOrders = async (userId: string) => {
  try {
    const [userInfo, orders] = await Promise.all([
      defHttp.get("/api/user", { params: { id: userId } }),
      defHttp.get("/api/orders", { params: { userId } }),
    ]);

    return { userInfo, orders };
  } catch (error) {
    console.error("获取数据失败:", error);
  }
};
```

### 6. 自定义请求头

```typescript
// 带自定义请求头的请求
const getSecureData = async () => {
  try {
    const data = await defHttp.get("/api/secure-data", {
      headers: {
        "X-Custom-Header": "custom-value",
        Authorization: "Bearer your-token",
      },
    });
    return data;
  } catch (error) {
    console.error("获取安全数据失败:", error);
  }
};
```

### 7. 请求取消

```typescript
import { CancelToken } from "axios";

let cancelTokenSource;

// 取消请求示例
const fetchDataWithCancel = async () => {
  // 取消之前的请求
  if (cancelTokenSource) {
    cancelTokenSource.cancel("取消之前的请求");
  }

  // 创建新的取消令牌
  cancelTokenSource = CancelToken.source();

  try {
    const data = await defHttp.get("/api/data", {
      cancelToken: cancelTokenSource.token,
    });
    return data;
  } catch (error) {
    if (axios.isCancel(error)) {
      console.log("请求被取消:", error.message);
    } else {
      console.error("请求失败:", error);
    }
  }
};
```

## 错误处理

### 全局错误处理

```typescript
// 在需要的地方添加全局错误处理
defHttp.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response) {
      // 服务器响应了请求，但状态码不在 2xx 范围内
      switch (error.response.status) {
        case 401:
          // 未授权，跳转到登录页
          router.push("/login");
          break;
        case 403:
          // 无权限
          ElMessage.error("无权限访问");
          break;
        case 404:
          // 资源不存在
          ElMessage.error("请求的资源不存在");
          break;
        case 500:
          // 服务器错误
          ElMessage.error("服务器内部错误");
          break;
        default:
          ElMessage.error("请求失败");
      }
    } else if (error.request) {
      // 请求已发出，但没有收到响应
      ElMessage.error("网络错误，请检查网络连接");
    } else {
      // 其他错误
      ElMessage.error("请求配置错误");
    }
    return Promise.reject(error);
  }
);
```

### 业务错误处理

```typescript
// 处理业务逻辑错误
const createOrder = async (orderData: any) => {
  try {
    const result = await defHttp.post("/api/order/create", orderData);
    return result;
  } catch (error) {
    // 处理业务错误
    if (error.response?.data?.code === 1001) {
      ElMessage.error("库存不足");
    } else if (error.response?.data?.code === 1002) {
      ElMessage.error("用户余额不足");
    } else {
      ElMessage.error("创建订单失败");
    }
    throw error;
  }
};
```

## 高级用法

### 1. 请求拦截器

```typescript
// 添加请求拦截器
defHttp.interceptors.request.use(
  (config) => {
    // 在发送请求之前做些什么
    console.log("请求配置:", config);
    return config;
  },
  (error) => {
    // 对请求错误做些什么
    return Promise.reject(error);
  }
);
```

### 2. 响应拦截器

```typescript
// 添加响应拦截器
defHttp.interceptors.response.use(
  (response) => {
    // 对响应数据做点什么
    console.log("响应数据:", response.data);
    return response;
  },
  (error) => {
    // 对响应错误做点什么
    return Promise.reject(error);
  }
);
```

### 3. 创建多个实例

```typescript
// 创建不同的 HTTP 实例
const userHttp = createAxios({
  requestOptions: {
    apiUrl: "https://user-api.example.com",
    urlPrefix: "/user",
  },
});

const orderHttp = createAxios({
  requestOptions: {
    apiUrl: "https://order-api.example.com",
    urlPrefix: "/order",
  },
});

// 使用不同的实例
const getUserInfo = async () => {
  return await userHttp.get("/info");
};

const getOrderList = async () => {
  return await orderHttp.get("/list");
};
```

### 4. 请求重试

```typescript
// 启用请求重试（默认已启用）
const httpWithRetry = createAxios({
  requestOptions: {
    retryRequest: {
      count: 3, // 重试次数
      isOpenRetry: true,
      waitTime: 1000, // 重试等待时间（毫秒）
    },
  },
});

// 禁用请求重试
const httpWithoutRetry = createAxios({
  requestOptions: {
    retryRequest: {
      isOpenRetry: false,
    },
  },
});
```

### 5. 响应数据处理

```typescript
// 自定义响应数据处理
const customHttp = createAxios({
  transform: {
    transformResponseHook: (res, options) => {
      const { data } = res;

      // 自定义数据处理逻辑
      if (data && data.code === 0) {
        return data.data;
      } else {
        throw new Error(data.message || "请求失败");
      }
    },
  },
});
```

## 最佳实践

### 1. 封装 API 模块

```typescript
// api/user.ts
import { defHttp } from "@/http";

export interface UserInfo {
  id: string;
  name: string;
  email: string;
  avatar?: string;
}

export const userApi = {
  // 获取用户列表
  getUserList: (params?: { page?: number; size?: number }) => {
    return defHttp.get<UserInfo[]>("/api/users", { params });
  },

  // 获取用户详情
  getUserDetail: (id: string) => {
    return defHttp.get<UserInfo>(`/api/user/${id}`);
  },

  // 创建用户
  createUser: (data: Omit<UserInfo, "id">) => {
    return defHttp.post<UserInfo>("/api/user", data);
  },

  // 更新用户
  updateUser: (id: string, data: Partial<UserInfo>) => {
    return defHttp.put<UserInfo>(`/api/user/${id}`, data);
  },

  // 删除用户
  deleteUser: (id: string) => {
    return defHttp.delete(`/api/user/${id}`);
  },
};
```

### 2. 在组件中使用

```typescript
// components/UserList.vue
<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { userApi, type UserInfo } from '@/api/user';
import { ElMessage } from 'element-plus';

const userList = ref<UserInfo[]>([]);
const loading = ref(false);

const loadUserList = async () => {
  loading.value = true;
  try {
    userList.value = await userApi.getUserList({ page: 1, size: 10 });
  } catch (error) {
    ElMessage.error('获取用户列表失败');
  } finally {
    loading.value = false;
  }
};

const handleDeleteUser = async (id: string) => {
  try {
    await userApi.deleteUser(id);
    ElMessage.success('删除成功');
    await loadUserList(); // 重新加载列表
  } catch (error) {
    ElMessage.error('删除失败');
  }
};

onMounted(() => {
  loadUserList();
});
</script>
```

### 3. 类型安全

```typescript
// 定义 API 响应类型
interface ApiResponse<T> {
  code: number;
  message: string;
  data: T;
}

interface UserListResponse {
  list: UserInfo[];
  total: number;
}

// 使用泛型确保类型安全
const getUserList = async (params?: { page?: number; size?: number }) => {
  return defHttp.get<ApiResponse<UserListResponse>>("/api/users", { params });
};
```

## 常见问题

### 1. 如何处理跨域问题？

```typescript
// 在开发环境中配置代理
// vite.config.ts
export default defineConfig({
  server: {
    proxy: {
      "/api": {
        target: "https://api.example.com",
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/api/, ""),
      },
    },
  },
});
```

### 2. 如何设置全局请求头？

```typescript
// 在请求拦截器中设置
defHttp.interceptors.request.use((config) => {
  config.headers["X-Custom-Header"] = "custom-value";
  return config;
});
```

### 3. 如何处理 401 未授权错误？

```typescript
// 在响应拦截器中处理
defHttp.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      // 清除本地存储的token
      localStorage.removeItem("token");
      // 跳转到登录页
      router.push("/login");
    }
    return Promise.reject(error);
  }
);
```
