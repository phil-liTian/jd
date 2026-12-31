# Zero-Admin 电商系统

基于 go-zero + React 实现的完整电商系统解决方案，包含后台管理系统和服务端 API。

## 项目结构

```
p-admin/
├── .source/
│   ├── zero-admin/        # Go 后端服务 (go-zero)
│   └── zero-admin-ui/     # React 前端 (Ant Design Pro)
└── README.md
```

## 技术栈

### 后端 (zero-admin)
- **框架**: go-zero
- **ORM**: GORM
- **数据库**: MySQL
- **架构**: RESTful API + gRPC 微服务

### 前端 (zero-admin-ui)
- **框架**: React + TypeScript
- **UI 库**: Ant Design Pro
- **路由**: UmiJS
- **状态管理**: Redux

## 功能模块

| 模块 | 说明 |
|------|------|
| 商品管理 | 商品信息维护、上下架 |
| 订单管理 | 订单处理、状态跟踪 |
| 会员管理 | 用户信息、会员等级 |
| 促销管理 | 满减、打折活动 |
| 运营管理 | 广告、推广内容 |
| 权限管理 | RBAC 角色权限 |
| 内容管理 | 公告、资讯 |
| 系统设置 | 基础配置 |

## 快速开始

### 后端启动

```bash
cd .source/zero-admin
# 查看 README.md 了解详细启动步骤
```

### 前端启动

```bash
cd .source/zero-admin-ui
npm install --legacy-peer-deps
npm run dev
```

## 相关链接

- [后端文档](./.source/zero-admin/README.md)
- [前端文档](./.source/zero-admin-ui/README.md)
- [在线演示](http://129.204.203.29/mall) (账号: admin / 密码: 123456)

## License

Apache-2.0