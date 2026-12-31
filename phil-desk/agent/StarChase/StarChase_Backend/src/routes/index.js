const express = require('express');
const router = express.Router();

// 导入各个模块的路由
const authRoutes = require('./auth.routes');
const userRoutes = require('./user.routes');
const checkinRoutes = require('./checkin.routes');
const starRoutes = require('./star.routes');
const aiRoutes = require('./ai.routes');
const settingsRoutes = require('./settings.routes');
const achievementRoutes = require('./achievement.routes');

// 健康检查
router.get('/health', (req, res) => {
  res.json({
    code: 200,
    data: {
      status: 'healthy',
      timestamp: new Date().toISOString(),
      version: '1.1.0'
    },
    message: 'success'
  });
});

// 挂载各个模块的路由
router.use('/auth', authRoutes);
router.use('/users', userRoutes);
router.use('/checkin', checkinRoutes);
router.use('/star', starRoutes);
router.use('/ai', aiRoutes);
router.use('/settings', settingsRoutes);
router.use('/achievements', achievementRoutes);

module.exports = router;