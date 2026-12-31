const path = require('path');
require('dotenv').config();

// 数据库配置
const database = {
  host: process.env.DB_HOST || 'localhost',
  port: process.env.DB_PORT || 3306,
  database: process.env.DB_NAME || 'starchase_dev',
  username: process.env.DB_USER || 'root',
  password: process.env.DB_PASSWORD || 'password',
  dialect: 'mysql',
  logging: process.env.NODE_ENV === 'development' ? console.log : false,
  pool: {
    max: 10,
    min: 0,
    acquire: 30000,
    idle: 10000
  }
};

// MongoDB配置
const mongodb = {
  uri: process.env.MONGODB_URI || 'mongodb://localhost:27017/starchase_dev',
  options: {
    useNewUrlParser: true,
    useUnifiedTopology: true
  }
};

// Redis配置
const redis = {
  host: process.env.REDIS_HOST || 'localhost',
  port: process.env.REDIS_PORT || 6379,
  password: process.env.REDIS_PASSWORD || '',
  db: 0
};

// 微信小程序配置
const wechat = {
  appId: process.env.WECHAT_APP_ID || '',
  appSecret: process.env.WECHAT_APP_SECRET || '',
  apiDomain: 'https://api.weixin.qq.com'
};

// AI服务配置
const ai = {
  serviceUrl: process.env.AI_SERVICE_URL || 'https://api.deepseek.com',
  apiKey: process.env.DEEPSEEK_API_KEY || '',
  model: 'deepseek-chat',
  temperature: 0.7,
  maxTokens: 2000
};

// 服务器配置
const server = {
  port: process.env.PORT || 3000,
  env: process.env.NODE_ENV || 'development',
  jwtSecret: process.env.JWT_SECRET || 'your-secret-key',
  jwtExpiresIn: process.env.JWT_EXPIRES_IN || '7d',
  logLevel: process.env.LOG_LEVEL || 'info',
  frontendUrl: process.env.FRONTEND_URL || ''
};

// 星星配置
const star = {
  baseStars: {
    early_sleep: 3,
    reading: 2,
    exercise: 3,
    housework: 2
  },
  bonusStars: {
    early_sleep: 1, // 提前30分钟额外奖励
    reading: 2,     // 超过1小时额外奖励
    exercise: 1,    // 高强度运动额外奖励
    housework: 2    // 主动多做额外奖励
  },
  aiBonusStars: {
    early_sleep: 2, // 连续7天额外奖励
    reading: 1,     // StarBot推荐书籍额外奖励
    exercise: 1,    // 新运动类型额外奖励
    housework: 1    // 主动报告额外奖励
  }
};

// 习惯列表配置
const habits = [
  {
    type: 'early_sleep',
    name: '早睡',
    icon: '🌙',
    description: '每天按时睡觉，养成健康作息',
    defaultStars: 3
  },
  {
    type: 'reading',
    name: '阅读',
    icon: '📚',
    description: '每天阅读书籍或绘本',
    defaultStars: 2
  },
  {
    type: 'exercise',
    name: '运动',
    icon: '⚽',
    description: '每天运动锻炼身体',
    defaultStars: 3
  },
  {
    type: 'housework',
    name: '家务',
    icon: '🧹',
    description: '主动承担家务活',
    defaultStars: 2
  }
];

module.exports = {
  database,
  mongodb,
  redis,
  wechat,
  ai,
  server,
  star,
  habits
};