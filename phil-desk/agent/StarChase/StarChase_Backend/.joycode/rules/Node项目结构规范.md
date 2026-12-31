# Node.js 微信小程序后端项目结构规范

## 项目根目录结构

```
project-root/
├── src/                    # 源代码目录
│   ├── controllers/        # 控制器层 - 处理HTTP请求
│   ├── services/          # 业务逻辑层 - 核心业务处理
│   ├── models/            # 数据模型层 - 数据库模型定义
│   ├── routes/            # 路由定义 - API路由配置
│   ├── middlewares/       # 中间件 - 权限、日志、错误处理等
│   ├── utils/             # 工具函数 - 通用工具类
│   ├── config/            # 配置文件 - 环境配置
│   ├── constants/         # 常量定义 - 系统常量
│   ├── validators/        # 验证器 - 参数校验规则
│   ├── types/             # TypeScript类型定义（如使用TS）
│   └── app.js             # 应用入口文件
├── docs/                  # 项目文档
├── scripts/               # 脚本文件
│   ├── dev.js             # 开发环境启动脚本
│   ├── prod.js            # 生产环境启动脚本
│   └── db-setup.js        # 数据库初始化脚本
├── logs/                  # 日志文件
├── temp/                  # 临时文件
├── uploads/               # 上传文件
├── .env                   # 环境变量配置
├── .env.example          # 环境变量示例
├── .gitignore            # Git忽略文件
├── package.json          # 项目依赖配置
├── package-lock.json     # 依赖版本锁定
├── ecosystem.config.js   # PM2配置文件
├── Dockerfile            # Docker容器配置
├── docker-compose.yml    # Docker Compose配置
├── README.md             # 项目说明文档
└── nodemon.json          # Nodemon配置（开发热重载）
```

## 核心目录详细说明

### src/controllers/
```
controllers/
├── auth.controller.js     # 认证相关控制器
├── user.controller.js     # 用户相关控制器
├── checkin.controller.js  # 打卡相关控制器（微信小程序）
├── star.controller.js     # 星星积分控制器
├── ai.controller.js       # AI服务控制器
└── settings.controller.js # 设置相关控制器
```

### src/services/
```
services/
├── auth.service.js        # 认证业务逻辑
├── user.service.js        # 用户业务逻辑
├── checkin.service.js     # 打卡业务逻辑
├── star.service.js        # 星星积分逻辑
├── ai.service.js          # AI服务逻辑
├── notification.service.js # 通知服务
└── cache.service.js       # 缓存服务
```

### src/models/
```
models/
├── user.model.js          # 用户数据模型
├── checkin.model.js       # 打卡数据模型
├── habit.model.js         # 习惯数据模型
├── star.model.js          # 星星积分模型
├── reward.model.js        # 奖励模型
└── index.js               # 模型导出文件
```

### src/routes/
```
routes/
├── index.js               # 路由汇总
├── auth.routes.js         # 认证路由
├── user.routes.js         # 用户路由
├── checkin.routes.js      # 打卡路由
├── star.routes.js         # 星星积分路由
├── ai.routes.js           # AI服务路由
└── settings.routes.js     # 设置路由
```

### src/middlewares/
```
middlewares/
├── auth.middleware.js     # 认证中间件
├── error.middleware.js    # 错误处理中间件
├── logger.middleware.js   # 日志中间件
├── validation.middleware.js # 参数验证中间件
└── rate-limit.middleware.js # 限流中间件
```

### src/utils/
```
utils/
├── response.util.js       # 响应工具函数
├── date.util.js           # 日期处理工具
├── validator.util.js      # 验证工具函数
├── crypto.util.js         # 加密工具函数
├── wechat.util.js         # 微信小程序工具
└── logger.util.js         # 日志工具函数
```

### src/config/
```
config/
├── database.js            # 数据库配置
├── redis.js               # Redis配置
├── wechat.js              # 微信小程序配置
├── ai.js                  # AI服务配置
├── server.js              # 服务器配置
└── index.js               # 配置导出
```

## 微信小程序特有模块

### 微信小程序相关文件
```
src/utils/wechat.util.js       # 微信小程序API工具函数
src/services/wechat.service.js # 微信小程序业务服务
src/middlewares/wechat.middleware.js # 微信小程序认证中间件
src/config/wechat.js           # 微信小程序配置（appId, appSecret等）
```

### AI服务模块（V1.1版本新增）
```
src/services/ai.service.js     # AI业务逻辑
src/controllers/ai.controller.js # AI接口控制器
src/routes/ai.routes.js        # AI服务路由
src/config/ai.js               # AI服务配置
```

## 命名规范

### 文件命名
- 使用小写字母和连字符（kebab-case）
- 控制器文件以 `.controller.js` 结尾
- 服务文件以 `.service.js` 结尾
- 模型文件以 `.model.js` 结尾
- 路由文件以 `.routes.js` 结尾
- 中间件文件以 `.middleware.js` 结尾

### 变量和函数命名
- 变量名使用 camelCase
- 常量使用 UPPER_SNAKE_CASE
- 类名使用 PascalCase
- 私有方法和属性以下划线 `_` 开头

## 代码组织原则

1. **单一职责原则**：每个模块只负责一个功能
2. **分层架构**：控制器 → 服务 → 模型，层与层之间单向依赖
3. **依赖注入**：服务层通过构造函数注入依赖
4. **错误处理**：统一的错误处理机制
5. **日志记录**：完整的请求和错误日志
6. **输入验证**：所有外部输入都必须验证
7. **安全性**：敏感信息加密存储，接口权限控制

## 环境配置

### 开发环境 (.env.development)
```bash
NODE_ENV=development
PORT=3000
DB_HOST=localhost
DB_PORT=3306
DB_NAME=starchase_dev
DB_USER=root
DB_PASSWORD=password
REDIS_HOST=localhost
REDIS_PORT=6379
WECHAT_APP_ID=your_app_id
WECHAT_APP_SECRET=your_app_secret
AI_SERVICE_URL=your_ai_service_url
```

### 生产环境 (.env.production)
```bash
NODE_ENV=production
PORT=8080
DB_HOST=prod_db_host
DB_PORT=3306
DB_NAME=starchase_prod
DB_USER=prod_user
DB_PASSWORD=prod_password
REDIS_HOST=prod_redis_host
REDIS_PORT=6379
WECHAT_APP_ID=your_app_id
WECHAT_APP_SECRET=your_app_secret
AI_SERVICE_URL=your_ai_service_url
```

## 脚本命令

```json
{
  "scripts": {
    "start": "node src/app.js",
    "dev": "nodemon src/app.js",
    "lint": "eslint src/",
    "lint:fix": "eslint src/ --fix",
    "db:migrate": "node scripts/db-migrate.js",
    "db:seed": "node scripts/db-seed.js",
    "build": "npm run lint",
    "pm2:start": "pm2 start ecosystem.config.js",
    "pm2:stop": "pm2 stop ecosystem.config.js",
    "docker:build": "docker build -t starchase-backend .",
    "docker:run": "docker run -p 3000:3000 starchase-backend"
  }
}
```

## 安全规范

1. **输入验证**：所有用户输入都必须经过验证和清理
2. **SQL注入防护**：使用参数化查询或ORM
3. **XSS防护**：对输出进行适当的编码
4. **CSRF防护**：实施CSRF令牌验证
5. **敏感数据加密**：密码、令牌等敏感信息必须加密
6. **HTTPS**：生产环境必须使用HTTPS
7. **错误信息**：不要泄露敏感的错误信息
8. **依赖安全**：定期更新依赖包，修复安全漏洞

## 性能优化

1. **数据库索引**：为常用查询字段建立索引
2. **缓存策略**：合理使用Redis缓存
3. **连接池**：数据库连接池配置
4. **异步处理**：耗时操作使用异步处理
5. **分页查询**：大数据量查询必须分页
6. **CDN**：静态资源使用CDN加速
7. **压缩**：启用Gzip压缩
8. **监控**：实施性能监控和告警

## 部署规范

### Docker部署
```dockerfile
FROM node:16-alpine
WORKDIR /app
COPY package*.json ./
RUN npm ci --only=production
COPY src/ ./src/
EXPOSE 3000
CMD ["node", "src/app.js"]
```

### PM2配置
```javascript
module.exports = {
  apps: [{
    name: 'starchase-backend',
    script: 'src/app.js',
    instances: 'max',
    exec_mode: 'cluster',
    env: {
      NODE_ENV: 'production'
    }
  }]
};