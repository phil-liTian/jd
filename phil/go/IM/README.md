# IM 即时通讯项目

<p align="center">
  <img width="150px" src="./docs/logo.svg" alt="IM Project Logo">
</p>

<p align="center">
  基于悟空IM通讯引擎的即时通讯系统
</p>

<div align="center">

![Go](https://img.shields.io/badge/Go-1.25+-00ADD8?style=flat-square&logo=go)
![React](https://img.shields.io/badge/React-17.0.2-61DAFB?style=flat-square&logo=react)
![TypeScript](https://img.shields.io/badge/TypeScript-5.0.4-3178C6?style=flat-square&logo=typescript)
![License](https://img.shields.io/badge/License-Apache%202.0-green?style=flat-square)

</div>

---

## 项目简介

这是一个功能完善的即时通讯（IM）系统，包含完整的客户端和服务端解决方案。

**核心技术架构：**
- **通讯层**：悟空IM（WuKongIM）- 负责长连接维护、消息投递、消息存储等
- **业务层**：唐僧叨叨（TangSengDaoDao）- 负责好友关系、群组管理、用户资料等业务逻辑

## 项目结构

```
IM/
├── server/                     # Go 后端服务
│   ├── cmd/                   # 入口文件
│   ├── config/                # 配置模块
│   ├── modules/               # 业务模块
│   ├── pkg/                   # 公共包
│   ├── config.yaml            # 配置文件
│   └── go.mod                 # Go 依赖
├── web/                       # React 前端应用
│   ├── src/                   # 源代码
│   ├── public/                # 静态资源
│   ├── package.json           # 前端依赖
│   └── vite.config.js         # Vite 配置
├── .source/                   # 子项目源码
│   ├── TangSengDaoDaoServer/  # 唐僧叨叨业务服务端
│   ├── TangSengDaoDaoWeb/     # 唐僧叨叨 Web/PC 端
│   ├── WuKongIM/              # 悟空IM通讯引擎
│   └── WuKongIMJSSDK/         # 悟空IM JS SDK
└── docs/                      # 文档资源
```

## 技术栈

### 后端 (Server)

- **语言**：Go 1.25+
- **框架**：Gin Web 框架
- **数据库**：MySQL
- **认证**：JWT

### 前端 (Web)

- **框架**：React 19.2.6 + TypeScript 5.0
- **构建工具**：Vite
- **UI组件**：Semi UI 2.24
- **桌面端**：Electron 26 / Tauri 1.5

### 通讯引擎

- **WuKongIM**：高性能即时通讯服务器
- **WuKongIMJSSDK**：Web 端 IM 通讯 SDK

## 功能特性

### 消息功能

- [x] 文本消息
- [x] 图片消息
- [x] 语音消息
- [x] 视频消息
- [x] GIF 消息
- [x] 位置消息
- [x] 名片消息
- [x] 合并转发
- [x] 消息回复
- [x] 消息撤回
- [x] 消息转发
- [x] 消息收藏
- [x] 消息删除
- [x] 消息搜索

### 社交功能

- [x] 好友申请与处理
- [x] 好友备注
- [x] 黑名单管理
- [x] 新的朋友
- [x] 保存的群

### 群组功能

- [x] 创建群聊
- [x] 添加/移除群成员
- [x] 群成员列表
- [x] 群名称修改
- [x] 群公告
- [x] 群二维码
- [x] 群@消息
- [x] 群系统消息

### 系统功能

- [x] 用户注册与登录
- [x] 消息免打扰
- [x] 会话置顶
- [x] 未读消息数
- [x] 输入中状态
- [x] 多端同步
- [x] 黑暗模式
- [x] 多语言支持

## 快速开始

### 环境要求

- Go >= 1.20
- Node.js >= 16
- MySQL >= 5.7

### 后端启动

```bash
# 进入 server 目录
cd server

# 复制配置模板
cp config.example.yaml config.yaml

# 修改 config.yaml 中的数据库配置

# 启动服务
go run cmd/main.go
```

### 前端启动

```bash
# 进入 web 目录
cd web

# 安装依赖
npm install

# 启动开发服务器
npm run dev
```

## 在线体验

| 平台 | 地址 |
|------|------|
| Web 端 | https://web.botgate.cn |

**演示账号：**

| 账号 | 密码 |
|:---:|:---:|
| admin | 123456 |

## 文档

- [唐僧叨叨文档](https://tsdaodao.com)
- [悟空IM文档](https://githubim.com)
- [API 文档](./API.md)

## 许可证

本项目基于 Apache 2.0 许可证开源。详情请参阅 [LICENSE](./LICENSE) 文件。

---

<p align="center">
  如果本项目对您有帮助，欢迎 star ⭐
</p>