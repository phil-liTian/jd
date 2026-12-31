---
name: project-structure
description: 项目目录规划文档，定义前后端项目命名和组织结构
type: reference
---

# 项目目录规划

## 项目命名规范

| 项目类型 | 项目名称 | 说明 |
|---------|---------|------|
| 前端项目 | `admin-ui` | React + UmiJS + Ant Design Pro 后台管理系统前端 |
| 后端项目 | `admin-go` | Go + go-zero 微服务后端 |

## 目录结构

```
p-admin/                          # 项目根目录
├── .joycode/                     # JoyCode 配置目录
│   ├── memory/                   # 记忆存储
│   ├── rules/                    # 代码规范规则
│   ├── skills/                   # 技能配置
│   └── project-structure.md      # 本文档
├── admin-go/                     # 后端项目 (Go + go-zero)
│   ├── api/                      # API 网关层
│   │   └── admin/                # admin 服务
│   │       ├── internal/         # 内部代码
│   │       │   ├── config/       # 配置
│   │       │   ├── handler/      # 请求处理器
│   │       │   ├── logic/        # 业务逻辑
│   │       │   ├── svc/          # 服务上下文
│   │       │   └── types/        # 类型定义
│   │       ├── doc/              # API 文档
│   │       │   ├── api/          # *.api 文件
│   │       │   └── http/         # HTTP 测试文件
│   │       └── etc/              # 配置文件
│   ├── rpc/                      # RPC 微服务层
│   │   ├── cms/                  # CMS 内容服务
│   │   ├── pms/                  # 商品服务
│   │   ├── oms/                  # 订单服务
│   │   ├── sms/                  # 营销服务
│   │   ├── ums/                  # 用户服务
│   │   └── sys/                  # 系统服务
│   ├── common/                   # 公共库
│   └── go.mod
├── admin-ui/                     # 前端项目 (React + UmiJS)
│   ├── src/
│   │   ├── api/                  # API 接口
│   │   ├── assets/               # 静态资源
│   │   ├── components/           # 公共组件
│   │   ├── e2e/                  # E2E 测试
│   │   ├── layouts/              # 布局组件
│   │   ├── models/               # 数据模型
│   │   ├── pages/                # 页面
│   │   │   ├── cms/              # CMS 模块
│   │   │   ├── pms/              # 商品模块
│   │   │   ├── oms/              # 订单模块
│   │   │   ├── sms/              # 营销模块
│   │   │   ├── ums/              # 用户模块
│   │   │   └── sys/              # 系统模块
│   │   ├── services/             # 服务层
│   │   ├── utils/                # 工具函数
│   │   ├── access.ts             # 权限配置
│   │   ├── app.tsx               # 应用入口
│   │   └── global.less           # 全局样式
│   ├── config/                   # 配置文件
│   ├── mock/                     # Mock 数据
│   ├── public/                   # 公共资源
│   ├── tests/                    # 测试配置
│   ├── package.json
│   └── tsconfig.json
└── README.md
```

## 模块说明

### 后端模块 (admin-go)

| 模块 | 说明 | 端口示例 |
|-----|------|---------|
| admin | API 网关 / BFF 层 | 8001 |
| cms | 内容管理服务 | 8002 |
| pms | 商品服务 | 8003 |
| oms | 订单服务 | 8004 |
| sms | 营销服务 | 8005 |
| ums | 用户服务 | 8006 |
| sys | 系统服务 | 8007 |

### 前端模块 (admin-ui)

| 模块 | 对应后端 | 说明 |
|-----|---------|------|
| cms | cms | 内容管理 |
| pms | pms | 商品管理 |
| oms | oms | 订单管理 |
| sms | sms | 营销管理 |
| ums | ums | 会员管理 |
| sys | sys | 系统管理 |

## 技术栈

### admin-go (后端)
- **框架**: go-zero
- **语言**: Go 1.21+
- **数据库**: MySQL 8.0+
- **缓存**: Redis
- **消息队列**: RabbitMQ
- **ORM**: GORM

### admin-ui (前端)
- **框架**: React 19
- **构建工具**: Vite
- **路由**: UmiJS 4
- **UI 库**: Ant Design Pro 5
- **语言**: TypeScript 5
- **状态管理**: UmiJS Model

## 命名约定

### 文件命名
- Go 文件: `snake_case.go` (如 `user_logic.go`)
- React 组件: `PascalCase.tsx` (如 `UserList.tsx`)
- 工具函数: `camelCase.ts` (如 `formatDate.ts`)

### 目录命名
- 统一使用 `kebab-case` 或 `snake_case`
- 模块目录使用对应模块缩写 (cms, pms, oms, sms, ums, sys)