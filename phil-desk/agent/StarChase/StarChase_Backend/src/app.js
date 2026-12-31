const express = require('express');
const cors = require('cors');
const helmet = require('helmet');
const compression = require('compression');
const rateLimit = require('express-rate-limit');
require('dotenv').config();

const routes = require('./routes');
const errorMiddleware = require('./middlewares/error.middleware');
const loggerMiddleware = require('./middlewares/logger.middleware');
const { sequelize, testConnection } = require('./config/database');
const Habit = require('./models/habit.model');
const Achievement = require('./models/achievement.model');

const app = express();
const PORT = process.env.PORT || 3000;

// 安全中间件
app.use(helmet());

// CORS配置
app.use(cors({
  origin: process.env.NODE_ENV === 'production' 
    ? process.env.FRONTEND_URL 
    : ['http://localhost:3000', 'http://localhost:8080'],
  credentials: true
}));

// 压缩中间件
app.use(compression());

// 请求体解析
app.use(express.json({ limit: '10mb' }));
app.use(express.urlencoded({ extended: true }));

// 限流中间件
const limiter = rateLimit({
  windowMs: 15 * 60 * 1000, // 15分钟
  max: 1000, // 限制每个IP每15分钟最多100个请求
  message: {
    code: 429,
    data: null,
    message: '请求过于频繁，请稍后再试'
  }
});
app.use('/api/', limiter);

// 日志中间件
app.use(loggerMiddleware);

// 健康检查端点
app.get('/health', (req, res) => {
  res.json({
    code: 200,
    data: {
      status: 'healthy',
      timestamp: new Date().toISOString(),
      version: '1.1.0'
    },
    message: '服务运行正常'
  });
});

// API路由
app.use('/api', routes);

// 404处理
app.use((req, res) => {
  res.status(404).json({
    code: 404,
    data: null,
    message: '接口不存在'
  });
});

// 错误处理中间件
app.use(errorMiddleware);

// 初始化数据库并启动服务器
const startServer = async () => {
  try {
    // 测试数据库连接
    await testConnection();
    
    // 同步数据库模型（开发环境）
    if (process.env.NODE_ENV === 'development') {
      await sequelize.sync({ alter: true });
      console.log('✅ 数据库模型同步完成');
      
      // 初始化默认习惯数据
      await Habit.initDefaultHabits();
      console.log('✅ 习惯列表初始化完成');
      
      // 初始化默认奖励数据
      const Reward = require('./models/reward.model');
      await Reward.initDefaultRewards();
      console.log('✅ 奖励列表初始化完成');
      
      // 初始化默认成就数据
      await Achievement.initDefaultAchievements();
    }
    
    // 启动服务器
    const server = app.listen(PORT, () => {
      console.log(`🚀 StarChase 后端服务启动成功`);
      console.log(`📡 服务端口: ${PORT}`);
      console.log(`🌍 环境: ${process.env.NODE_ENV || 'development'}`);
      console.log(`⏰ 启动时间: ${new Date().toLocaleString()}`);
    });
    
    return server;
  } catch (error) {
    console.error('❌ 服务启动失败:', error.message);
    process.exit(1);
  }
};

const server = startServer();

// 优雅关闭
process.on('SIGTERM', () => {
  console.log('🛑 收到 SIGTERM 信号，开始优雅关闭...');
  server.close(() => {
    console.log('✅ 服务器已关闭');
    process.exit(0);
  });
});

process.on('SIGINT', () => {
  console.log('🛑 收到 SIGINT 信号，开始优雅关闭...');
  server.close(() => {
    console.log('✅ 服务器已关闭');
    process.exit(0);
  });
});

module.exports = app;