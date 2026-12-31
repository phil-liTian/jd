const express = require('express');
const router = express.Router();
const { success, error } = require('../utils/response.util');
const chatBot = require('../services/chat-bot');
const User = require('../models/user.model');
const Checkin = require('../models/checkin.model');
const { Op } = require('sequelize');

// AI问候
router.post('/greeting', async (req, res) => {
  try {
    const { userId, timeOfDay, weather, lastCheckin } = req.body;

    // 如果提供了 userId，获取用户真实数据
    let userData = null;
    if (userId) {
      const user = await User.findByPk(userId);
      if (user) {
        userData = {
          name: user.name,
          todayStars: user.today_stars,
          streak: user.streak,
          lastCheckinDate: user.last_checkin_date
        };
      }
    }

    // 调用AI服务生成个性化问候语，传入用户真实数据
    const aiResponse = await chatBot.generateGreeting(userId, timeOfDay, weather, lastCheckin, userData);

    success(res, aiResponse, 'success');
  } catch (err) {
    console.error('AI问候接口错误:', err);
    error(res, 'AI服务异常', 502);
  }
});

// StarBot对话
router.post('/chat', async (req, res) => {
  try {
    const { userId, message, context } = req.body;

    if (!message) {
      return error(res, '消息不能为空', 400);
    }

    // 获取用户信息（如果有 userId）
    let userData = null;
    if (userId) {
      const user = await User.findByPk(userId);
      if (user) {
        // 获取用户今日打卡情况
        const today = new Date().toISOString().split('T')[0];
        const todayCheckins = await Checkin.findAll({
          where: {
            user_id: userId,
            checkin_date: today
          }
        });
        
        userData = {
          id: user.id,
          name: user.name,
          totalStars: user.total_stars,
          todayStars: user.today_stars,
          streak: user.streak,
          todayCompletedHabits: todayCheckins.map(c => c.habit_type)
        };
      }
    }

    // 调用AI服务进行对话，传入用户数据
    const aiResponse = await chatBot.processMessage(message, userData);

    // 构造返回格式
    const response = {
      reply: aiResponse.message,
      emotion: aiResponse.emotion || 'happy',
      suggestedActions: []
    };

    // 如果检测到用户想打卡，添加建议动作
    const lowerMessage = message.toLowerCase();
    if (lowerMessage.includes('运动') || lowerMessage.includes('跑步')) {
      response.suggestedActions.push({
        type: 'checkin',
        habitType: 'exercise',
        label: '运动打卡'
      });
    } else if (lowerMessage.includes('阅读') || lowerMessage.includes('看书')) {
      response.suggestedActions.push({
        type: 'checkin',
        habitType: 'reading',
        label: '阅读打卡'
      });
    } else if (lowerMessage.includes('睡觉') || lowerMessage.includes('早睡')) {
      response.suggestedActions.push({
        type: 'checkin',
        habitType: 'early_sleep',
        label: '早睡打卡'
      });
    } else if (lowerMessage.includes('家务') || lowerMessage.includes('做家务')) {
      response.suggestedActions.push({
        type: 'checkin',
        habitType: 'housework',
        label: '家务打卡'
      });
    }

    success(res, response, 'success');
  } catch (err) {
    console.error('StarBot对话接口错误:', err);
    error(res, 'AI服务异常', 502);
  }
});

// 智能提醒
router.post('/reminder', async (req, res) => {
  try {
    const { userId, habits } = req.body;

    // 如果提供了 userId，从数据库获取真实的习惯完成情况
    let habitData = habits;
    
    if (userId && !habits) {
      const user = await User.findByPk(userId);
      if (user) {
        const today = new Date().toISOString().split('T')[0];
        const todayCheckins = await Checkin.findAll({
          where: {
            user_id: userId,
            checkin_date: today
          }
        });
        
        const completedHabits = todayCheckins.map(c => c.habit_type);
        
        habitData = [
          { name: '早睡', time: '21:00前', completed: completedHabits.includes('early_sleep') },
          { name: '阅读', time: '30分钟', completed: completedHabits.includes('reading') },
          { name: '运动', time: '30分钟', completed: completedHabits.includes('exercise') },
          { name: '做家务', time: '每天一项', completed: completedHabits.includes('housework') }
        ];
      }
    }

    // 如果没有传入习惯数据，使用默认数据
    if (!habitData) {
      habitData = [
        { name: '早睡', time: '21:00前', completed: false },
        { name: '阅读', time: '30分钟', completed: false },
        { name: '运动', time: '30分钟', completed: false },
        { name: '做家务', time: '每天一项', completed: false }
      ];
    }

    // 调用AI服务生成智能提醒
    const aiResponse = await chatBot.generateReminder(userId, habitData);

    success(res, aiResponse, 'success');
  } catch (err) {
    console.error('智能提醒接口错误:', err);
    error(res, 'AI服务异常', 502);
  }
});

// 获取建议 - 改用 POST 并使用数据库真实数据
router.post('/suggestion', async (req, res) => {
  try {
    const { userId, analysisType } = req.body;

    // 如果提供了 userId，获取用户真实统计数据
    let userStats = null;
    
    if (userId) {
      const user = await User.findByPk(userId);
      if (user) {
        // 获取最近30天的打卡记录
        const thirtyDaysAgo = new Date();
        thirtyDaysAgo.setDate(thirtyDaysAgo.getDate() - 30);
        
        const recentCheckins = await Checkin.findAll({
          where: {
            user_id: userId,
            completed_at: { [Op.gte]: thirtyDaysAgo }
          }
        });

        // 按习惯类型统计
        const habitStats = {};
        const habitTypes = ['early_sleep', 'reading', 'exercise', 'housework'];
        
        habitTypes.forEach(habit => {
          const habitRecords = recentCheckins.filter(c => c.habit_type === habit);
          const uniqueDays = new Set(habitRecords.map(r => r.checkin_date)).size;
          habitStats[habit] = {
            totalDays: habitRecords.length,
            completionRate: Math.round((uniqueDays / 30) * 100)
          };
        });

        userStats = {
          name: user.name,
          totalStars: user.total_stars,
          streak: user.streak,
          habitStats
        };
      }
    }

    // 调用AI服务分析并提供建议
    const aiResponse = await chatBot.generateSuggestion(userId, analysisType, userStats);

    success(res, aiResponse, 'success');
  } catch (err) {
    console.error('获取建议接口错误:', err);
    error(res, 'AI服务异常', 502);
  }
});

// 生成成长报告 - 改用 POST 并使用数据库真实数据
router.post('/report', async (req, res) => {
  try {
    const { userId, month } = req.body;

    // 如果提供了 userId，获取用户真实数据
    let userData = null;
    
    if (userId) {
      const user = await User.findByPk(userId);
      if (user) {
        // 计算月份范围
        const now = new Date();
        const targetMonth = month ? parseInt(month) : now.getMonth() + 1;
        const year = now.getFullYear();
        
        const monthStart = new Date(year, targetMonth - 1, 1);
        const monthEnd = new Date(year, targetMonth, 0);
        
        const monthCheckins = await Checkin.findAll({
          where: {
            user_id: userId,
            completed_at: {
              [Op.between]: [monthStart, monthEnd]
            }
          }
        });

        // 按习惯类型统计
        const habitStats = {};
        const habitTypes = ['early_sleep', 'reading', 'exercise', 'housework'];
        
        habitTypes.forEach(habit => {
          const habitRecords = monthCheckins.filter(c => c.habit_type === habit);
          const uniqueDays = new Set(habitRecords.map(r => r.checkin_date)).size;
          const daysInMonth = monthEnd.getDate();
          
          habitStats[habit] = {
            totalDays: habitRecords.length,
            totalStars: habitRecords.reduce((sum, r) => sum + r.stars_earned, 0),
            completionRate: Math.round((uniqueDays / daysInMonth) * 100)
          };
        });

        const totalStarsEarned = monthCheckins.reduce((sum, r) => sum + r.stars_earned, 0);
        const totalDays = new Set(monthCheckins.map(r => r.checkin_date)).size;

        userData = {
          name: user.name,
          month,
          year,
          totalCheckinDays: totalDays,
          totalStarsEarned,
          habitStats,
          currentStreak: user.streak
        };
      }
    }

    // 调用AI服务生成月度成长报告
    const aiResponse = await chatBot.generateReport(userId, month, userData);

    success(res, aiResponse, 'success');
  } catch (err) {
    console.error('生成成长报告接口错误:', err);
    error(res, 'AI服务异常', 502);
  }
});

// 获取聊天记录 - 确保使用 userId
router.get('/history', async (req, res) => {
  try {
    const { userId } = req.query;

    if (!userId) {
      return error(res, '缺少用户ID', 400);
    }

    // 获取对话历史
    const history = chatBot.getConversationHistory();

    // 筛选该用户的聊天记录
    const filteredHistory = history.filter(item => item.userId === userId);

    success(res, {
      records: filteredHistory,
      total: filteredHistory.length
    }, 'success');
  } catch (err) {
    console.error('获取聊天记录接口错误:', err);
    error(res, '获取聊天记录失败', 500);
  }
});

// 获取快捷回复
router.get('/quick-replies', async (req, res) => {
  try {
    const quickReplies = [
      '我完成打卡啦',
      '今天有点累',
      '给我鼓励',
      '我想要建议',
      '今天做了什么?',
      '我的星星有多少?'
    ];

    success(res, quickReplies, 'success');
  } catch (err) {
    console.error('获取快捷回复接口错误:', err);
    error(res, '获取失败', 500);
  }
});

module.exports = router;