const express = require('express');
const router = express.Router();
const { success, error } = require('../utils/response.util');
const User = require('../models/user.model');
const Checkin = require('../models/checkin.model');
const StarHistory = require('../models/star_history.model');
const { Op } = require('sequelize');

// 获取星星数 - 改用 query 传参
router.get('/count', async (req, res) => {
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

    // 获取本周星星数和打卡次数
    const weekCheckins = await Checkin.findAll({
      where: {
        user_id: userId,
        completed_at: { [Op.gte]: weekStart }
      },
      attributes: [[require('sequelize').fn('SUM', require('sequelize').col('stars_earned')), 'total']]
    });
    console.log('weekCheckins', weekCheckins);
    
    const weekStars = parseInt(weekCheckins[0]?.dataValues?.total || 0);

    // 获取本周打卡次数
    const weekCheckinCountResult = await Checkin.findAll({
      where: {
        user_id: userId,
        completed_at: { [Op.gte]: weekStart }
      },
      attributes: [[require('sequelize').fn('COUNT', require('sequelize').col('id')), 'count']]
    });
    console.log('weekCheckinCountResult', weekCheckinCountResult);
    
    const weekCheckinCount = parseInt(weekCheckinCountResult[0]?.dataValues?.count || 0);

    // 获取本月星星数
    const monthCheckins = await Checkin.findAll({
      where: {
        user_id: userId,
        completed_at: { [Op.gte]: monthStart }
      },
      attributes: [[require('sequelize').fn('SUM', require('sequelize').col('stars_earned')), 'total']]
    });
    const monthStars = parseInt(monthCheckins[0]?.dataValues?.total || 0);

    const response = {
      totalStars: user.total_stars,
      todayStars: user.today_stars,
      weekStars: weekStars,
      monthStars: monthStars,
      weekCheckinCount,
      totalCheckinCount: user.total_checkin_count || 0
    };

    success(res, response, 'success');
  } catch (err) {
    console.error('获取星星数失败:', err);
    error(res, '获取失败: ' + err.message, 500);
  }
});

// 获取统计数据 - 改用 query 传参
router.get('/statistics', async (req, res) => {
  try {
    const { userId, period = 'week' } = req.query;
    
    if (!userId) {
      return error(res, '缺少用户ID', 400);
    }

    const user = await User.findByPk(userId);
    
    if (!user) {
      return error(res, '用户不存在', 404);
    }

    // 计算日期范围
    const now = new Date();
    let startDate;
    let daysBack;

    switch (period) {
      case 'month':
        daysBack = 30;
        startDate = new Date(now.getFullYear(), now.getMonth(), 1);
        break;
      case 'all':
        startDate = new Date(0); // 1970年
        daysBack = 365;
        break;
      case 'week':
      default:
        daysBack = 7;
        dayOfWeek = now.getDay() || 7;
        startDate = new Date(now);
        startDate.setDate(now.getDate() - dayOfWeek + 1);
        startDate.setHours(0, 0, 0, 0);
        break;
    }

    // 获取所有打卡记录
    const checkinRecords = await Checkin.findAll({
      where: {
        user_id: userId,
        completed_at: { [Op.gte]: startDate }
      },
      order: [['completed_at', 'ASC']]
    });

    // 按日期分组
    const recordsByDate = {};
    checkinRecords.forEach(record => {
      const date = record.checkin_date;
      if (!recordsByDate[date]) {
        recordsByDate[date] = [];
      }
      recordsByDate[date].push(record.habit_type);
    });

    // 计算习惯统计
    const habitStats = {};
    const habitTypes = ['early_sleep', 'reading', 'exercise', 'housework'];
    const habitNames = {
      early_sleep: '早睡',
      reading: '阅读',
      exercise: '运动',
      housework: '做家务'
    };

    // 获取所有历史记录来计算统计
    const allCheckins = await Checkin.findAll({
      where: { user_id: userId },
      order: [['checkin_date', 'ASC']]
    });

    // 按习惯类型分组
    const habitCheckins = {};
    habitTypes.forEach(habit => {
      habitCheckins[habit] = allCheckins.filter(c => c.habit_type === habit);
    });

    habitTypes.forEach(habit => {
      const records = habitCheckins[habit];
      const totalDays = records.length;
      
      // 计算完成率（基于有记录的天数）
      const uniqueDays = new Set(records.map(r => r.checkin_date)).size;
      
      // 计算最佳连续天数
      let bestStreak = 0;
      let currentStreak = 0;
      let prevDate = null;

      records.forEach((checkin, index) => {
        const currentDate = new Date(checkin.checkin_date);
        if (index === 0) {
          currentStreak = 1;
        } else {
          const diffDays = Math.floor((currentDate - prevDate) / (1000 * 60 * 60 * 24));
          if (diffDays === 1) {
            currentStreak++;
          } else {
            currentStreak = 1;
          }
        }
        if (currentStreak > bestStreak) {
          bestStreak = currentStreak;
        }
        prevDate = currentDate;
      });

      // 计算平均时长
      const durations = records.filter(r => r.duration).map(r => r.duration);
      const averageDuration = durations.length > 0 
        ? Math.round(durations.reduce((a, b) => a + b, 0) / durations.length)
        : 0;

      // 计算完成率（相对于总天数）
      const completionRate = daysBack > 0 ? Math.round((uniqueDays / daysBack) * 100) : 0;

      habitStats[habit] = {
        name: habitNames[habit],
        totalDays,
        completionRate: Math.min(100, completionRate),
        averageDuration,
        bestStreak
      };
    });

    // 计算总体连续打卡
    let currentStreakVal = 0;
    if (allCheckins.length > 0) {
      const sortedDates = [...new Set(allCheckins.map(c => c.checkin_date))].sort().reverse();
      const today = new Date().toISOString().split('T')[0];
      const yesterday = new Date();
      yesterday.setDate(yesterday.getDate() - 1);
      const yesterdayStr = yesterday.toISOString().split('T')[0];
      
      if (sortedDates[0] === today || sortedDates[0] === yesterdayStr) {
        currentStreakVal = 1;
        for (let i = 1; i < sortedDates.length; i++) {
          const curr = new Date(sortedDates[i - 1]);
          const prev = new Date(sortedDates[i]);
          const diffDays = Math.floor((curr - prev) / (1000 * 60 * 60 * 24));
          if (diffDays === 1) {
            currentStreakVal++;
          } else {
            break;
          }
        }
      }
    }

    // 总体完成率
    const totalCompleted = Object.values(habitStats).reduce((sum, h) => sum + (h.completionRate > 0 ? 1 : 0), 0);
    const completionRate = Math.round((totalCompleted / 4) * 100);

    // 最佳连续天数
    let bestStreak = 0;
    let tempStreak = 0;
    let prevDate = null;
    const sortedAllDates = [...new Set(allCheckins.map(c => c.checkin_date))].sort();
    sortedAllDates.forEach((date, index) => {
      if (index === 0) {
        tempStreak = 1;
      } else {
        const curr = new Date(date);
        const prev = new Date(sortedAllDates[index - 1]);
        const diffDays = Math.floor((curr - prev) / (1000 * 60 * 60 * 24));
        if (diffDays === 1) {
          tempStreak++;
        } else {
          tempStreak = 1;
        }
      }
      if (tempStreak > bestStreak) {
        bestStreak = tempStreak;
      }
    });

    const response = {
      checkinRecords: Object.entries(recordsByDate).map(([date, habits]) => ({
        date,
        habits
      })),
      habitStats,
      completionRate,
      bestStreak,
      currentStreak: currentStreakVal
    };

    success(res, response, 'success');
  } catch (err) {
    console.error('获取统计数据失败:', err);
    error(res, '获取失败: ' + err.message, 500);
  }
});

// 修改星星数（支持备注）
router.put('/adjust', async (req, res) => {
  const t = await require('../config/database').sequelize.transaction();

  try {
    const { userId, amount, remark } = req.body;

    // 参数验证
    if (!userId || amount === undefined) {
      await t.rollback();
      return error(res, '缺少必要参数', 400);
    }

    // amount 必须是整数
    // if (!Number.isInteger(amount)) {
    //   await t.rollback();
    //   return error(res, '星星数必须是整数', 400);
    // }

    // 获取用户
    const user = await User.findByPk(userId, { transaction: t });
    if (!user) {
      await t.rollback();
      return error(res, '用户不存在', 404);
    }

    // 计算新星星数
    const currentStars = user.total_stars;
    const newStars = currentStars + Number(amount);

    // 星星数不能为负
    if (newStars < 0) {
      await t.rollback();
      return error(res, '星星数不足', 400);
    }

    // 更新用户星星数（同步更新今日和本周星星数）
    const updateData = {
      total_stars: newStars
    };
    
    // 如果是增加星星，同步增加今日和本周星星
    updateData.today_stars = Number(user.today_stars) + Number(amount);
    updateData.week_stars = Number(user.week_stars) + Number(amount);

    // if (amount > 0) {
    //   updateData.today_stars = user.today_stars + amount;
    //   updateData.week_stars = user.week_stars + amount;
    // } else {
    //   // 如果是减少星星，确保今日和本周星星不为负
    //   const deductAmount = Math.abs(amount);
    //   updateData.today_stars = Math.max(0, user.today_stars - deductAmount);
    //   updateData.week_stars = Math.max(0, user.week_stars - deductAmount);
    // }
    
    await user.update(updateData, { transaction: t });

    // 记录星星变动历史
    await StarHistory.create({
      user_id: userId,
      change_type: amount > 0 ? 'adjust' : 'deduct',
      amount: amount,
      balance: newStars,
      remark: remark || (amount > 0 ? '管理员调整增加' : '管理员调整扣除'),
      change_time: new Date()
    }, { transaction: t });

    await t.commit();

    // 8. 自动检查并更新用户成就
    const UserAchievement = require('../models/user_achievement.model');
    const updatedUser = await User.findByPk(userId);
    const newlyUnlockedAchievements = await UserAchievement.checkAndUnlockAchievements(userId, updatedUser);
    
    // 如果有新成就解锁，更新用户星星数
    if (newlyUnlockedAchievements.length > 0) {
      const achievementStars = newlyUnlockedAchievements.reduce((sum, item) => sum + item.stars_earned, 0);
      await updatedUser.increment('total_stars', { by: achievementStars });
      await updatedUser.reload();
    }

    // 9. 构建返回数据（包含新成就信息）
    const responseData = {
      userId,
      previousStars: currentStars,
      amount: amount,
      currentStars: newStars,
      todayStars: updateData.today_stars,
      weekStars: updateData.week_stars,
      remark: remark
    };

    // 如果有新成就解锁，加入返回数据
    if (newlyUnlockedAchievements.length > 0) {
      responseData.newly_unlocked = newlyUnlockedAchievements.map(item => ({
        id: item.achievement_id,
        name: item.name,
        icon: item.icon,
        description: item.description,
        stars_earned: item.stars_earned
      }));
      responseData.total_achievement_stars = newlyUnlockedAchievements.reduce((sum, item) => sum + item.stars_earned, 0);
    }

    success(res, responseData, newlyUnlockedAchievements.length > 0 ? '修改成功，新成就解锁！' : '修改成功');
  } catch (err) {
    await t.rollback();
    console.error('修改星星数失败:', err);
    error(res, '修改失败: ' + err.message, 500);
  }
});

// 获取星星变动历史记录
router.get('/history', async (req, res) => {
  try {
    const { userId, limit = 20, offset = 0, type } = req.query;

    if (!userId) {
      return error(res, '缺少用户ID', 400);
    }

    const user = await User.findByPk(userId);
    if (!user) {
      return error(res, '用户不存在', 404);
    }

    // 构建查询条件
    const whereCondition = { user_id: userId };
    if (type) {
      // 验证类型是否有效
      const validTypes = ['checkin', 'adjust', 'bonus', 'deduct'];
      if (!validTypes.includes(type)) {
        return error(res, `无效的类型，支持的类型有: ${validTypes.join(', ')}`, 400);
      }
      whereCondition.change_type = type;
    }

    // 获取星星变动历史
    const history = await StarHistory.findAndCountAll({
      where: whereCondition,
      order: [['created_at', 'DESC']],
      limit: parseInt(limit),
      offset: parseInt(offset)
    });

    // 获取所有打卡记录（用于关联）
    const checkins = await Checkin.findAll({
      where: { user_id: userId },
      attributes: ['id', 'habit_type', 'duration', 'completed_at']
    });
    
    // 构建打卡记录映射
    const checkinMap = {};
    checkins.forEach(c => {
      checkinMap[c.id] = {
        habitType: c.habit_type,
        duration: c.duration,
        completedAt: c.completed_at
      };
    });

    // 格式化返回数据
    const records = history.rows.map(item => {
      const record = {
        id: item.id,
        changeType: item.change_type,
        amount: item.amount,
        balance: item.balance,
        remark: item.remark,
        createdAt: item.created_at,
        relatedId: item.related_id,
        changeTime: item.change_time
      };

      // 如果有关联的打卡记录，附加详情
      if (item.related_id && checkinMap[item.related_id]) {
        record.checkinDetail = checkinMap[item.related_id];
      }

      return record;
    });

    success(res, {
      records,
      total: history.count,
      limit: parseInt(limit),
      offset: parseInt(offset)
    }, '获取成功');
  } catch (err) {
    console.error('获取星星历史失败:', err);
    error(res, '获取失败: ' + err.message, 500);
  }
});

module.exports = router;