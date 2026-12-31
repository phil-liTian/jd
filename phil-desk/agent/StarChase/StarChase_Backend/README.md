# StarChase 小星星打卡小程序后端

专为儿童设计的 AI 驱动习惯养成小程序后端服务，使用游戏化激励系统帮助孩子养成好习惯。

## 技术栈

- **框架**: Express.js 4.x
- **数据库**: MySQL 8.0+ (Sequelize ORM)
- **AI 服务**: LangChain + DeepSeek
- **认证**: JWT (JSON Web Token)

## 项目结构

```
src/
├── config/           # 配置文件
├── constants/        # 常量定义
├── controllers/      # 控制器层
├── middlewares/      # 中间件
├── models/           # 数据模型
├── routes/           # 路由定义
├── services/         # 业务逻辑
├── utils/            # 工具函数
├── validators/       # 参数校验
└── app.js            # 应用入口
```

## 功能特性

- 微信小程序登录
- 习惯打卡（早睡、阅读、运动、家务）
- 星星积分系统
- 成就徽章系统
- StarBot AI 智能助手
- AI 个性化建议
- AI 成长报告
- 数据统计分析
- 家长中心设置

## 快速开始

### 安装依赖

```bash
npm install
# 或使用 pnpm
pnpm install
```

### 配置环境变量

复制 `.env.example` 为 `.env` 并配置：

```bash
cp .env.example .env
```

### 启动服务

开发模式（热重载）：

```bash
npm run dev
```

生产模式：

```bash
npm start
```

服务默认运行在 `http://localhost:3000`

## API 文档

详细接口文档请查看 [API.md](./API.md)

### 核心接口

| 模块 | 接口 | 说明 |
|------|------|------|
| 认证 | POST /api/auth/login | 微信登录 |
| 用户 | GET /api/users | 获取用户信息 |
| 打卡 | POST /api/checkin | 打卡 |
| 星星 | GET /api/star/count | 获取星星数 |
| AI | POST /api/ai/chat | StarBot 对话 |
| 设置 | GET /api/settings | 获取设置 |

## 开发规范

- 使用 RESTful API 设计规范
- 控制器 → 服务 → 模型分层架构
- 统一响应格式
- 错误处理中间件
- 请求日志记录

## 星星获取规则

| 习惯 | 基础星星 | 额外奖励 |
|------|---------|---------|
| 早睡 | 3 颗 | 提前完成 +1 颗 |
| 阅读 | 2 颗 | 超过1小时 +2 颗 |
| 运动 | 3 颗 | 超过30分钟 +1 颗 |
| 做家务 | 2 颗 | 主动多做 +2 颗 |

## 许可证

MIT License