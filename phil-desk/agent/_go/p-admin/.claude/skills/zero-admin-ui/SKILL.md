---
name: zero-admin-ui
description: |
  基于 React + UmiJS + Ant Design Pro 创建电商后台管理系统前端项目。适用于以下场景：
  - 创建新的 React 后台管理前端项目
  - 搭建电商系统、管理系统等业务后台前端
  - 需要 Ant Design Pro 组件库
  - 需要 UmiJS 企业级前端框架
  - 需要 RBAC 权限管理、动态菜单
  - 需要 TypeScript 类型安全开发
  
  当用户提到：React、UmiJS、Ant Design Pro、ant-design-pro、后台管理前端、电商后台前端、zero-admin-ui、Ant Design 前端项目时使用此技能。
metadata:
  short-description: 基于 React + UmiJS + Ant Design Pro 的后台管理系统前端项目生成器
---

# Zero-Admin-UI 后台管理系统前端项目生成技能

## 项目概述

本技能基于 zero-admin-ui 项目模板，用于快速生成标准化的 React 后台管理前端项目。

## 核心技术栈

- React 19
- UmiJS 3.5.x (企业级前端框架)
- Ant Design 6.3.x (UI 组件库)
- Ant Design Pro (Pro 组件库)
- TypeScript 4.5.x
- ECharts 5.4.x (数据可视化)

## 项目架构

前端项目 -> HTTP REST -> 后端 API (go-zero API 网关) -> MySQL/Redis

## 项目目录结构

project-name/
├── config/                    # 配置文件目录
│   ├── config.ts            # UmiJS 主配置
│   ├── routes.ts            # 路由配置
│   ├── proxy.ts              # 代理配置
│   ├── defaultSettings.ts   # 默认布局设置
│   └── oneapi.json          # OpenAPI 配置
├── public/                   # 静态资源目录
├── src/
│   ├── app.tsx               # 应用入口配置
│   ├── global.tsx           # 全局入口
│   ├── global.less          # 全局样式
│   ├── access.ts            # 权限控制配置
│   ├── manifest.json        # PWA 配置
│   ├── components/          # 公共组件
│   │   ├── Footer/          # 页脚组件
│   │   ├── HeaderDropdown/  # 头部下拉菜单
│   │   ├── HeaderSearch/    # 头部搜索
│   │   ├── NoticeIcon/      # 通知图标
│   │   ├── RightContent/    # 右侧内容区
│   │   └── common/          # 通用组件
│   ├── pages/                # 页面组件
│   │   ├── user/            # 用户相关页面
│   │   │   └── login/       # 登录页面
│   │   ├── system/          # 系统管理模块
│   │   ├── log/             # 日志管理模块
│   │   ├── ums/             # 会员管理模块
│   │   ├── pms/              # 商品管理模块
│   │   ├── oms/              # 订单管理模块
│   │   ├── sms/              # 营销管理模块
│   │   └── cms/              # 内容管理模块
│   ├── services/            # API 服务层
│   ├── models/               # DVA 数据模型
│   ├── locales/             # 国际化配置
│   └── utils/               # 工具函数
├── mock/                    # Mock 数据
├── images/                  # 项目图片资源
├── tests/                   # 测试配置
└── package.json             # 项目依赖配置

## 快速开始

### 1. 初始化项目

使用 Ant Design Pro 官方脚手架初始化：

```bash
# 使用 npm
npm create umi@latest my-admin-app

# 使用 yarn
yarn create umi my-admin-app

# 选择选项：
# - Select the boilerplate type: ant-design-pro
# - Select the programming language: TypeScript
# - Select the UI framework: antd
# - Complete project setup
```

### 2. 安装依赖

```bash
cd my-admin-app
npm install --legacy-peer-deps
```

### 3. 配置代理

修改 `config/proxy.ts`:

```typescript
export default {
  dev: {
    '/api': {
      target: 'http://127.0.0.1:8888',
      changeOrigin: true,
    },
  },
  test: {
    '/api': {
      target: 'http://129.204.203.29',
      changeOrigin: true,
    },
  },
  pre: {
    '/api': {
      target: 'your pre url',
      changeOrigin: true,
    },
  },
};
```

### 4. 启动开发服务器

```bash
npm run dev
```

## 功能模块设计

### 系统管理 (/system)

| 功能 | 路由 | 描述 |
|------|------|------|
| 用户列表 | /system/user/list | 管理系统用户 |
| 角色列表 | /system/role/list | 角色权限管理 |
| 菜单列表 | /system/menu/list | 菜单配置管理 |
| 机构列表 | /system/dept/list | 组织机构管理 |
| 字典列表 | /system/dict/list | 数据字典管理 |
| 岗位管理 | /system/post/list | 岗位职位管理 |

### 业务模块

| 模块 | 路由前缀 | 描述 |
|------|----------|------|
| 会员管理 | /ums | 会员信息、等级、标签 |
| 商品管理 | /pms | 商品、分类、品牌、属性 |
| 订单管理 | /oms | 订单、退货、售后 |
| 营销管理 | /sms | 优惠券、秒杀、广告 |
| 内容管理 | /cms | 专题、推荐 |

## 页面组件结构规范

每个功能页面采用统一结构：

```
pages/xxx/
├── index.tsx          # 主页面组件
├── service.ts         # API 接口定义
├── data.d.ts          # TypeScript 类型定义
├── index.less         # 页面样式（可选）
└── components/        # 子组件目录
    ├── AddModal.tsx   # 新增弹窗
    └── UpdateModal.tsx # 编辑弹窗
```

### 标准页面组件示例

```typescript
// pages/system/user/list/index.tsx
import { PlusOutlined } from '@ant-design/icons';
import { ActionType, ProColumns, ProTable } from '@ant-design/pro-table';
import { Button, message } from 'antd';
import { useRef } from 'react';
import { queryUserList, deleteUser } from '../service';
import AddModal from './components/AddModal';
import UpdateModal from './components/UpdateModal';

export default () => {
  const actionRef = useRef<ActionType>();
  const addModalRef = useRef<{ open: (record?: any) => void }>();
  const updateModalRef = useRef<{ open: (record: any) => void }>();

  const columns: ProColumns[] = [
    { title: '用户名', dataIndex: 'userName' },
    { title: '昵称', dataIndex: 'nickName' },
    { title: '手机号', dataIndex: 'mobile' },
    { title: '状态', dataIndex: 'status', valueType: 'radioButton' },
    { title: '创建时间', dataIndex: 'createTime', valueType: 'dateTime' },
    {
      title: '操作',
      valueType: 'option',
      render: (_, record) => [
        <a key="edit" onClick={() => updateModalRef.current?.open(record)}>编辑</a>,
        <a key="delete" onClick={() => handleDelete(record.id)}>删除</a>,
      ],
    },
  ];

  return (
    <ProTable
      headerTitle="用户列表"
      actionRef={actionRef}
      rowKey="id"
      request={async (params) => {
        const result = await quer        const result = await quer        const t.data, success: true, total: result.total };
      }}
      columns={columns}
      toolBarRender={() => [
        <Butto        <Butto        <Butto        <Butto        <Butto        < addModalRef.current?.open()}>
          新增
        </Button>,
      ]}
    />
  );
};
```

### API 服务层示例

```typescript
// pages/system/user/list/service.ts
import { request } from 'umi';

export async function queryUserList(params: any) {
  return request('/api/sys/user/list', { params });
}

export async function addUser(data: any) {
  return request('/api/sys/user', { method: 'POST', data });
}

export async function updateUser(data: any) {
  return request('/api/sys/user', { method: 'PUT', data });
}

export async function deleteUser(id: number) {
  return request(`/api/sys/user/${id}`, { method: 'DELETE' });
}
```

## 登录认证实现

### 请求拦截器配置

在 `src/app.tsx` 中配置：

```typescript
import { RequestConfig } from 'umi';

export const request: RequestConfig = {
  timeout: 10000,
  errorConfig: {
    errorHandler: (error) => {
      console.error('Request error:', error);
    },
  },
  requestInterceptors: [
    (config: any) => {
      // 添加 Token
      const token = localStorage.getItem('access_token');
      if (token) {
        config.headers['Authorization'] = `Bearer ${token}`;
      }
      return config;
    },
  ],
  responseInterceptors: [
    (response: Response) => {
      // 处理 401 未授权
      if (response.status === 401) {
        localStorage.removeItem('access_token');
        window.location.href = '/user/login';
      }
      return response;
    },
  ],
};
```

### 登录页面

```typescript
// src/pages/user/login/index.tsx
import { useState } from 'react';
import { Form, Input, Button, message } from 'antd';
import { history } from 'umi';
import { login } from './service';

export default () => {
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (values: { account: string; password: string }) => {
    setLoading(true);
    try {
      const result = await login(values);
      if (result.code === '0') {
        localStorage.setItem('access_token', result.data.token);
        localStorage.setItem('userInfo', JSON.stringify(result.data.userInfo));
        message.success('登录成功');
        history.push('/');
      } else {
        message.error(result.message);
      }
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="login-container">
      <Form onFinish={handleSubmit}>
        <Form.Item name="account" rules={[{ required: true }]}>
          <Input placeholder="账号" />
        </Form.Item>
        <Form.Item name="password" rules={[{ required: true }]}>
          <Input.Password placeholder="密码" />
        </Form.Item>
        <Button type="primary" htmlType="submit" loading={loading} block>
          登录
        </Button>
      </Form>
    </div>
  );
};
```

## 权限控制

### 路由权限

```typescript
// src/access.ts
export default (initialState: { currentUser?: API.CurrentUser }) => {
  const { currentUser } = initialState || {};
  
  return {
    canAdmin: currentUser?.userType === 'admin',
    canEdit: currentUser?.permissions?.includes('edit'),
    canDelete: currentUser?.permissions?.includes('delete'),
  };
};
```

### 菜单权限

菜单数据从后端获取，动态渲染：

```typescript
// src/app.tsx
export async function getInitialState(): Promise<{ currentUser?: API.CurrentUser; menuData?: any[] }> {
  const token = localStorage.getItem('access_token');
  if (token) {
    const userInfo = await queryCurrentUser();
    const menuData = await queryMenuTree();
    return { currentUser: userInfo, menuData };
  }
  return {};
}
```

## 常用命令

```bash
# 安装依赖
npm install --legacy-peer-deps

# 启动开发服务器
npm run dev

# 无 Mock 模式启动
npm run start:no-mock

# 生产环境构建
npm run build

# 类型检查
npm run tsc

# 代码检查
npm run lint
```

## 最佳实践

### ProTable 使用

```typescript
<ProTable
  headerTitle="数据列表"
  actionRef={actionRef}
  rowKey="id"
  search={{ labelWidth: 'auto' }}
  pagination={{ pageSize: 20 }}
  request={async (params, sort, filter) => {
    const result = await queryList({ ...params, ...sort, ...filter });
    return { data: result.list, success: true, total: result.total };
  }}
  columns={columns}
/>
```

### ProForm 使用

```typescript
<ProForm
  onFinish={async (values) => {
    await saveData(values);
    message.success('保存成功');
    return true;
  }}
>
  <ProFormText name="name" label="名称" rules={[{ required: true }]} />
  <ProFormTextArea name="description" label="描述" />
  <ProFormSelect name="status" label="状态" options={statusOptions} />
</ProForm>
```

### ProModal 使用

```typescript
<ProModal
  title="编辑"
  trigger={<Button type="link">编辑</Button>}
  onFinish={async (values) => {
    await updateData(values);
    message.success('更新成功');
    return true;
  }}
>
  <ProFormText name="name" label="名称" />
</ProModal>
```

## 参考资源

- Ant Design Pro 官方文档: https://pro.ant.design/
- UmiJS 官方文档: https://umijs.org/
- Ant Design 官方文档: https://ant.design/
