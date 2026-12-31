const express = require('express');
const router = express.Router();
const { success, error } = require('../utils/response.util');
const User = require('../models/user.model');
const Checkin = require('../models/checkin.model');
const { Op } = require('sequelize');

// 获取用户信息 - 改用 query 传参
router.get('/', async (req, res) => {
  try {
    const { userId } = req.query;
    
    if (!userId) {
      return error(res, '缺少用户ID', 400);
    }
    
    const user = await User.findByPk(userId);
    
    if (!user) {
      return error(res, '用户不存在', 404);
    }

    // 计算本周开始日期（周一）
    const now = new Date();
    const dayOfWeek = now.getDay() || 7;
    const weekStart = new Date(now);
    weekStart.setDate(now.getDate() - dayOfWeek + 1);
    weekStart.setHours(0, 0, 0, 0);

    // 计算本月开始日期
    const monthStart = new Date(now.getFullYear(), now.getMonth(), 1);

    // 获取本周星星数
    const weekCheckins = await Checkin.findAll({
      where: {
        user_id: userId,
        completed_at: { [Op.gte]: weekStart }
      },
      attributes: [[require('sequelize').fn('SUM', require('sequelize').col('stars_earned')), 'total']]
    });
    const weekStars = parseInt(weekCheckins[0]?.dataValues?.total || 0);

    // 获取本月星星数
    const monthCheckins = await Checkin.findAll({
      where: {
        user_id: userId,
        completed_at: { [Op.gte]: monthStart }
      },
      attributes: [[require('sequelize').fn('SUM', require('sequelize').col('stars_earned')), 'total']]
    });
    const monthStars = parseInt(monthCheckins[0]?.dataValues?.total || 0);

    // 获取最佳连续打卡天数
    const allCheckins = await Checkin.findAll({
      where: { user_id: userId },
      order: [['checkin_date', 'ASC']]
    });

    let bestStreak = 0;
    let currentCheckStreak = 0;
    let prevDate = null;

    allCheckins.forEach((checkin, index) => {
      const currentDate = new Date(checkin.checkin_date);
      if (index === 0) {
        currentCheckStreak = 1;
      } else {
        const diffDays = Math.floor((currentDate - prevDate) / (1000 * 60 * 60 * 24));
        if (diffDays === 1) {
          currentCheckStreak++;
        } else {
          currentCheckStreak = 1;
        }
      }
      if (currentCheckStreak > bestStreak) {
        bestStreak = currentCheckStreak;
      }
      prevDate = currentDate;
    });

    const response = {
      id: user.id,
      name: user.name,
      avatar: user.avatar,
      totalStars: user.total_stars,
      todayStars: user.today_stars,
      weekStars: weekStars || user.week_stars,
      monthStars: monthStars,
      streak: user.streak,
      bestStreak: bestStreak,
      lastCheckinDate: user.last_checkin_date
    };

    success(res, response, '获取成功');
  } catch (err) {
    console.error('获取用户信息失败:', err);
    error(res, '获取失败: ' + err.message, 500);
  }
});

// 更新用户信息 - 改用 query 传参
router.put('/', async (req, res) => {
  try {
    const { userId } = req.query;
    
    if (!userId) {
      return error(res, '缺少用户ID', 400);
    }

    const user = await User.findByPk(userId);
    
    if (!user) {
      return error(res, '用户不存在', 404);
    }

    const { name, avatar } = req.body;
    const updateData = {};
    
    if (name) updateData.name = name;
    if (avatar) updateData.avatar = avatar;

    if (Object.keys(updateData).length > 0) {
      await user.update(updateData);
    }

    success(res, { success: true, userId: user.id }, '更新成功');
  } catch (err) {
    console.error('更新用户信息失败:', err);
    error(res, '更新失败: ' + err.message, 500);
  }
});

// 获取用户徽章列表 - 改用 query 传参
router.get('/badges', async (req, res) => {
  try {
    const { userId } = req.query;
    
    if (!userId) {
      return error(res, '缺少用户ID', 400);
    }

    const user = await User.findByPk(userId);
    
    if (!user) {
      return error(res, '用户不存在', 404);
    }

    // 基于用户数据生成徽章
    const badges = [];
    const today = new Date().toISOString().split('T')[0];
    const streak = user.streak;
    const totalStars = user.total_stars;

    // 早睡小达人：连续7天打卡
    if (streak >= 7) {
      badges.push({
        id: 'badge_early_sleep',
        name: '早睡小达人',
        description: '连续早睡7天',
        icon: '🌙',
        earnedAt: user.last_checkin_date
      });
    }

    // 阅读之星：获得50颗星星
    if (totalStars >= 50) {
      badges.push({
        id: 'badge_reading_star',
        name: '阅读之星',
        description: '累计获得50颗星星',
        icon: '📚',
        earnedAt: today
      });
    }

    // 运动健将：连续14天打卡
    if (streak >= 14) {
      badges.push({
        id: 'badge_exercise',
        name: '运动健将',
        description: '连续运动14天',
        icon: '🏃',
        earnedAt: user.last_checkin_date
      });
    }

    // 家务小帮手：连续7天打卡
    if (streak >= 7) {
      badges.push({
        id: 'badge_housework',
        name: '家务小帮手',
        description: '连续做家务7天',
        icon: '🧹',
        earnedAt: user.last_checkin_date
      });
    }

    // 坚持王者：连续30天打卡
    if (streak >= 30) {
      badges.push({
        id: 'badge_streak_king',
        name: '坚持王者',
        description: '连续打卡30天',
        icon: '🔥',
        earnedAt: user.last_checkin_date
      });
    }

    // 星星富翁：累计100颗星星
    if (totalStars >= 100) {
      badges.push({
        id: 'badge_star_rich',
        name: '星星富翁',
        description: '累计获得100颗星星',
        icon: '💰',
        earnedAt: today
      });
    }

    // 全部可用徽章定义
    const allBadges = [
      { id: 'badge_early_sleep', name: '早睡小达人', description: '连续早睡7天', icon: '🌙' },
      { id: 'badge_reading_star', name: '阅读之星', description: '累计获得50颗星星', icon: '📚' },
      { id: 'badge_exercise', name: '运动健将', description: '连续运动14天', icon: '🏃' },
      { id: 'badge_housework', name: '家务小帮手', description: '连续做家务7天', icon: '🧹' },
      { id: 'badge_streak_king', name: '坚持王者', description: '连续打卡30天', icon: '🔥' },
      { id: 'badge_star_rich', name: '星星富翁', description: '累计获得100颗星星', icon: '💰' }
    ];

    const availableBadges = allBadges.length - badges.length;

    success(res, {
      badges,
      totalBadges: badges.length,
      availableBadges: availableBadges
    }, '获取成功');
  } catch (err) {
    console.error('获取徽章列表失败:', err);
    error(res, '获取失败: ' + err.message, 500);
  }
});

module.exports = router;