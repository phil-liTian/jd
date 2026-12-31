const express = require('express');
const router = express.Router();
const { success, error } = require('../utils/response.util');
const User = require('../models/user.model');
const Checkin = require('../models/checkin.model');
const Habit = require('../models/habit.model');
const Reward = require('../models/reward.model');
const UserHabitStars = require('../models/user_habit_stars.model');
const UserReward = require('../models/user_reward.model');
const StarHistory = require('../models/star_history.model');
const RewardExchange = require('../models/reward_exchange.model');
const config = require('../config');

// 打卡接口
router.post('/', async (req, res) => {
  const t = await require('../config/database').sequelize.transaction();
  
  try {
    const { habitType, duration, userId } = req.body;
    
    // 参数验证
    if (!habitType || !userId) {
      await t.rollback();
      return error(res, '缺少必要参数', 400);
    }

    const validHabitTypes = ['early_sleep', 'reading', 'exercise', 'housework'];
    if (!validHabitTypes.includes(habitType)) {
      await t.rollback();
      return error(res, '无效的习惯类型', 400);
    }

    // 1. 检查用户是否存在
    const user = await User.findByPk(userId, { transaction: t });
    if (!user) {
      await t.rollback();
      return error(res, '用户不存在', 404);
    }

    // 2. 检查今日是否已打卡
    const today = new Date().toISOString().split('T')[0];
    const existingCheckin = await Checkin.findOne({
      where: {
        user_id: userId,
        habit_type: habitType,
        checkin_date: today
      },
      transaction: t
    });

    if (existingCheckin) {
      await t.rollback();
      return error(res, '今日已完成该习惯打卡', 400);
    }

    // 3. 获取习惯的基础星星数（从数据库）
    const habit = await Habit.findOne({
      where: { type: habitType, is_active: true }
    });
    
    if (!habit) {
      await t.rollback();
      return error(res, '该习惯不存在或已禁用', 400);
    }
    
    // 获取用户自定义的星星数
    const userHabitStars = await UserHabitStars.findOne({
      where: { user_id: userId, habit_type: habitType }
    });
    
    let starsEarned = userHabitStars?.stars || userHabitStars?.default_stars || habit.stars || 3;
    
    let bonusReason = '';

    // 额外奖励：阅读超过1小时
    if (habitType === 'reading' && duration && duration >= 60) {
      starsEarned += config.star.bonusStars.reading;
      bonusReason += '阅读超过1小时 ';
    }

    // 额外奖励：早睡提前30分钟（假设21:00前）
    if (habitType === 'early_sleep') {
      const now = new Date();
      const hour = now.getHours();
      if (hour < 21) {
        starsEarned += config.star.bonusStars.early_sleep;
        bonusReason += '提前完成 ';
      }
    }

    // 额外奖励：运动超过30分钟
    if (habitType === 'exercise' && duration && duration >= 30) {
      starsEarned += config.star.bonusStars.exercise;
      bonusReason += '运动达标 ';
    }

    // 4. 处理连续打卡
    const lastCheckinDate = user.last_checkin_date;
    let newStreak = user.streak;
    
    if (!lastCheckinDate) {
      // 首次打卡
      newStreak = 1;
    } else {
      const yesterday = new Date();
      yesterday.setDate(yesterday.getDate() - 1);
      const yesterdayStr = yesterday.toISOString().split('T')[0];
      
      if (lastCheckinDate === yesterdayStr) {
        // 昨天打卡了，连续+1
        newStreak = user.streak + 1;
      } else if (lastCheckinDate === today) {
        // 今天已经打过卡（理论上不会到这里）
        newStreak = user.streak;
      } else {
        // 中断了，重新开始
        newStreak = 1;
      }
    }

    // 连续7天奖励
    if (newStreak === 7) {
      starsEarned += config.star.aiBonusStars.early_sleep;
      bonusReason += '连续7天打卡奖励 ';
    }

    // 5. 创建打卡记录（使用服务器时间）
    const now = new Date();
    const checkinRecord = await Checkin.create({
      user_id: userId,
      habit_type: habitType,
      duration: duration || null,
      stars_earned: starsEarned,
      completed_at: now,
      checkin_date: today,
      is_voice: req.body.isVoice || false,
      bonus_reason: bonusReason.trim() || null
    }, { transaction: t });

    // 6. 更新用户信息
    await user.update({
      total_stars: user.total_stars + starsEarned,
      today_stars: user.today_stars + starsEarned,
      week_stars: user.week_stars + starsEarned,
      streak: newStreak,
      last_checkin_date: today,
      total_checkin_count: (user.total_checkin_count || 0) + 1
    }, { transaction: t });

    // 7. 记录星星变动历史
    await StarHistory.create({
      user_id: userId,
      change_type: 'checkin',
      amount: starsEarned,
      balance: user.total_stars + starsEarned,
      remark: bonusReason.trim() || `打卡-${habitType}`,
      related_id: checkinRecord.id,
      change_time: now
    }, { transaction: t });

    await t.commit();

    // 7. 自动检查并更新用户成就
    const UserAchievement = require('../models/user_achievement.model');
    const updatedUser = await User.findByPk(userId);
    const newlyUnlockedAchievements = await UserAchievement.checkAndUnlockAchievements(userId, updatedUser);
    
    // 如果有新成就解锁，更新用户星星数
    if (newlyUnlockedAchievements.length > 0) {
      const achievementStars = newlyUnlockedAchievements.reduce((sum, item) => sum + item.stars_earned, 0);
      await updatedUser.increment('total_stars', { by: achievementStars });
      await updatedUser.reload();
    }

    // 8. 检查徽章解锁
    let badgeUnlocked = null;
    if (newStreak >= 7 && habitType === 'early_sleep') {
      badgeUnlocked = { icon: '🌙', title: '早睡小达人', description: '连续7天早睡' };
    } else if (newStreak >= 30) {
      badgeUnlocked = { icon: '🔥', title: '坚持王者', description: '连续打卡30天' };
    }

    const responseData = {
      habitType,
      starsEarned,
      totalStars: user.total_stars + starsEarned,
      todayStars: user.today_stars + starsEarned,
      streak: newStreak,
      message: generateStarbotMessage(habitType, newStreak, starsEarned),
      badgeUnlocked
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
      responseData.achievementStars = newlyUnlockedAchievements.reduce((sum, item) => sum + item.stars_earned, 0);
    }

    success(res, responseData, newlyUnlockedAchievements.length > 0 ? '打卡成功，新成就解锁！' : '打卡成功');
  } catch (err) {
    await t.rollback();
    console.error('打卡失败:', err);
    error(res, '打卡失败: ' + err.message, 500);
  }
});

// 获取今日打卡状态
router.get('/today', async (req, res) => {
  try {
    const { userId } = req.query;
    
    // 检查用户是否存在
    const user = await User.findByPk(userId);
    if (!user) {
      return error(res, '用户不存在', 404);
    }

    // 获取今日打卡记录
    const todayCheckins = await Checkin.getTodayCheckins(userId);
    
    // 构建打卡状态
    const habits = ['early_sleep', 'reading', 'exercise', 'housework'];
    const status = {};
    let totalCompleted = 0;
    
    habits.forEach(habit => {
      const checked = todayCheckins.some(c => c.habit_type === habit);
      status[habit] = checked;
      if (checked) totalCompleted++;
    });

    const mockResponse = {
      ...status,
      totalCompleted,
      totalHabits: habits.length,
      todayStars: user.today_stars,
      streak: user.streak
    };

    success(res, mockResponse, '获取成功');
  } catch (err) {
    console.error('获取打卡状态失败:', err);
    error(res, '获取失败', 500);
  }
});

// 获取打卡历史记录 - 改用 query 传参
router.get('/history', async (req, res) => {
  try {
    const { userId } = req.query;
    const { limit = 7 } = req.query;
    
    if (!userId) {
      return error(res, '缺少用户ID', 400);
    }
    
    const records = await Checkin.findAll({
      where: { user_id: userId },
      order: [['completed_at', 'DESC']],
      limit: parseInt(limit)
    });

    success(res, records, '获取成功');
  } catch (err) {
    console.error('获取打卡历史失败:', err);
    error(res, '获取失败', 500);
  }
});


// 生成StarBot消息
function generateStarbotMessage(habitType, streak, stars) {
  const messages = {
    early_sleep: [
      '太棒了！早睡对身体好，明天也要早点休息哦~',
      '你真棒！按时睡觉的孩子才能健康成长！',
      '星星为你点赞！继续保持早睡的好习惯吧！'
    ],
    reading: [
      `太棒啦！你已经连续${streak}天阅读了，离"阅读之星"徽章只差${Math.max(0, 10 - Math.floor(streak / 7))}周哦！`,
      '阅读让你变得更聪明！今天又学到了新知识吧？',
      '你是一个小小阅读家！继续加油！'
    ],
    exercise: [
      '运动让你更强壮！你是最棒的！',
      '流汗的感觉很棒吧？坚持运动的孩子最健康！',
      '太厉害了！运动小健将就是你！'
    ],
    housework: [
      '主动做家务的孩子最棒了！爸爸妈妈一定很开心！',
      '你是一个小帮手！独立又能干！',
      '懂得分担家务的孩子最可爱！继续加油！'
    ]
  };

  const habitMessages = messages[habitType] || messages.reading;
  return habitMessages[Math.floor(Math.random() * habitMessages.length)];
}

// 获取习惯列表（星星可修改）
router.get('/habits', async (req, res) => {
  try {
    const { userId } = req.query;

    if (!userId) {
      return error(res, '缺少用户ID', 400);
    }

    // 从数据库获取习惯列表
    const habits = await Habit.findAll({
      where: { is_active: true },
      order: [['sort_order', 'ASC']]
    });

    // 获取用户自定义的星星数
    const userStars = await UserHabitStars.findAll({
      where: { user_id: userId }
    });
    
    const userStarsMap = {};
    userStars.forEach(us => {
      userStarsMap[us.habit_type] = us.stars;
    });

    // 构建返回数据
    const result = habits.map(habit => ({
      id: habit.id,
      type: habit.type,
      name: habit.name,
      icon: habit.icon,
      description: habit.description,
      stars: userStarsMap[habit.type] !== undefined ? userStarsMap[habit.type] : habit.default_stars
    }));

    success(res, result, '获取成功');
  } catch (err) {
    console.error('获取习惯列表失败:', err);
    error(res, '获取失败', 500);
  }
});

// 修改习惯星星数
router.put('/habits/stars', async (req, res) => {
  const t = await require('../config/database').sequelize.transaction();
  
  try {
    const { userId, habitType, stars } = req.body;

    // 参数验证
    if (!userId || !habitType || stars === undefined) {
      await t.rollback();
      return error(res, '缺少必要参数', 400);
    }

    // 验证习惯类型是否存在
    const habit = await Habit.findOne({ where: { type: habitType, is_active: true } });
    if (!habit) {
      await t.rollback();
      return error(res, '无效的习惯类型', 400);
    }
    
    // 验证星星数范围 (1-10)
    if (stars < 1 || stars > 10) {
      await t.rollback();
      return error(res, '星星数必须是1-10之间的数字', 400);
    }

    // 更新或创建用户的习惯星星数
    const [userHabitStar, created] = await UserHabitStars.findOrCreate({
      where: { user_id: userId, habit_type: habitType },
      defaults: { stars },
      transaction: t
    });

    if (!created) {
      await userHabitStar.update({ stars }, { transaction: t });
    }

    await t.commit();

    success(res, {
      habitType,
      stars,
      message: '修改成功'
    }, '修改成功');
  } catch (err) {
    await t.rollback();
    console.error('修改习惯星星数失败:', err);
    error(res, '修改失败', 500);
  }
});

// 修改习惯信息（启用状态、名称、描述、星星数）
router.put('/habits', async (req, res) => {
  const t = await require('../config/database').sequelize.transaction();
  
  try {
    const { userId, habitType, name, description, stars, isActive } = req.body;

    // 参数验证
    if (!userId || !habitType) {
      await t.rollback();
      return error(res, '缺少必要参数 userId 和 habitType', 400);
    }

    // 参数验证
    if (!userId) {
      await t.rollback();
      return error(res, '缺少用户ID', 400);
    }

    // 验证习惯类型是否存在
    const habit = await Habit.findOne({ where: { type: habitType } });
    if (!habit) {
      await t.rollback();
      return error(res, '无效的习惯类型', 404);
    }

    // 构建更新数据
    const updateData = {};
    
    // 修改名称
    if (name !== undefined) {
      if (name.length > 50) {
        await t.rollback();
        return error(res, '名称不能超过50个字符', 400);
      }
      updateData.name = name;
    }

    // 修改描述
    if (description !== undefined) {
      if (description.length > 200) {
        await t.rollback();
        return error(res, '描述不能超过200个字符', 400);
      }
      updateData.description = description;
    }

    // 修改启用状态
    if (isActive !== undefined) {
      updateData.is_active = Boolean(isActive);
    }

    // 修改星星数（星星数存储在 UserHabitStars 表中）
    if (stars !== undefined) {
      // 验证星星数范围 (1-10)
      if (stars < 1 || stars > 10) {
        await t.rollback();
        return error(res, '星星数必须是1-10之间的数字', 400);
      }

      // 更新或创建用户的习惯星星数
      const [userHabitStar, created] = await UserHabitStars.findOrCreate({
        where: { user_id: userId, habit_type: habitType },
        defaults: { stars },
        transaction: t
      });

      if (!created) {
        await userHabitStar.update({ stars }, { transaction: t });
      }
    }

    // 更新习惯基本信息（只有当 name, description, is_active 有变化时才更新）
    if (Object.keys(updateData).length > 0) {
      await habit.update(updateData, { transaction: t });
    }

    await t.commit();

    // 获取更新后的数据
    const updatedHabit = await Habit.findOne({ where: { type: habitType } });
    const userStar = await UserHabitStars.findOne({
      where: { user_id: userId, habit_type: habitType }
    });

    success(res, {
      type: updatedHabit.type,
      name: updatedHabit.name,
      icon: updatedHabit.icon,
      description: updatedHabit.description,
      isActive: updatedHabit.is_active,
      stars: userStar ? userStar.stars : updatedHabit.default_stars,
      message: '修改成功'
    }, '修改成功');
  } catch (err) {
    await t.rollback();
    console.error('修改习惯信息失败:', err);
    error(res, '修改失败', 500);
  }
});

// 获取奖励列表
router.get('/rewards', async (req, res) => {
  try {
    const { userId } = req.query;

    if (!userId) {
      return error(res, '缺少用户ID', 400);
    }

    // 从数据库获取奖励列表
    const rewards = await Reward.findAll({
      where: { is_active: true },
      order: [['sort_order', 'ASC']]
    });

    // 获取用户自定义的奖励设置
    const userRewards = await UserReward.findAll({
      where: { user_id: userId }
    });

    const userRewardsMap = {};
    userRewards.forEach(ur => {
      userRewardsMap[ur.reward_id] = ur;
    });

    // 构建返回数据
    const result = rewards.map(reward => {
      const userReward = userRewardsMap[reward.id];
      return {
        id: reward.id,
        name: userReward && userReward.name !== null ? userReward.name : reward.name,
        icon: userReward && userReward.icon !== null ? userReward.icon : reward.icon,
        starsRequired: userReward && userReward.stars_required !== null ? userReward.stars_required : reward.stars_required,
        description: userReward && userReward.description !== null ? userReward.description : reward.description
      };
    });

    success(res, result, '获取成功');
  } catch (err) {
    console.error('获取奖励列表失败:', err);
    error(res, '获取失败', 500);
  }
});

// 修改奖励信息（名称、图标、所需星星数、描述）
router.put('/rewards', async (req, res) => {
  const t = await require('../config/database').sequelize.transaction();

  try {
    const { userId, rewardId, name, icon, starsRequired, description } = req.body;

    // 参数验证
    if (!userId || !rewardId) {
      await t.rollback();
      return error(res, '缺少必要参数 userId 和 rewardId', 400);
    }

    // 验证奖励是否存在
    const reward = await Reward.findByPk(rewardId);
    if (!reward) {
      await t.rollback();
      return error(res, '无效的奖励ID', 404);
    }

    // 构建更新数据
    const updateData = {};

    // 修改名称
    if (name !== undefined) {
      if (name.length > 50) {
        await t.rollback();
        return error(res, '名称不能超过50个字符', 400);
      }
      updateData.name = name;
    }

    // 修改图标
    if (icon !== undefined) {
      if (icon.length > 10) {
        await t.rollback();
        return error(res, '图标不能超过10个字符', 400);
      }
      updateData.icon = icon;
    }

    // 修改所需星星数
    if (starsRequired !== undefined) {
      if (starsRequired < 1 || starsRequired > 10000) {
        await t.rollback();
        return error(res, '所需星星数必须在1-10000之间', 400);
      }
      updateData.stars_required = starsRequired;
    }

    // 修改描述
    if (description !== undefined) {
      if (description.length > 200) {
        await t.rollback();
        return error(res, '描述不能超过200个字符', 400);
      }
      updateData.description = description;
    }

    // 更新或创建用户的奖励自定义设置
    const [userReward, created] = await UserReward.findOrCreate({
      where: { user_id: userId, reward_id: rewardId },
      defaults: {
        name: updateData.name || null,
        icon: updateData.icon || null,
        stars_required: updateData.stars_required || null,
        description: updateData.description || null
      },
      transaction: t
    });

    if (!created) {
      // 只更新提供的字段，null 表示使用默认值
      const userUpdateData = {};
      if (name !== undefined) userUpdateData.name = name;
      if (icon !== undefined) userUpdateData.icon = icon;
      if (starsRequired !== undefined) userUpdateData.stars_required = starsRequired;
      if (description !== undefined) userUpdateData.description = description;

      await userReward.update(userUpdateData, { transaction: t });
    }

    await t.commit();

    // 获取更新后的数据
    const updatedUserReward = await UserReward.findOne({
      where: { user_id: userId, reward_id: rewardId }
    });

    success(res, {
      id: reward.id,
      name: updatedUserReward && updatedUserReward.name !== null ? updatedUserReward.name : reward.name,
      icon: updatedUserReward && updatedUserReward.icon !== null ? updatedUserReward.icon : reward.icon,
      starsRequired: updatedUserReward && updatedUserReward.stars_required !== null ? updatedUserReward.stars_required : reward.stars_required,
      description: updatedUserReward && updatedUserReward.description !== null ? updatedUserReward.description : reward.description,
      message: '修改成功'
    }, '修改成功');
  } catch (err) {
    await t.rollback();
    console.error('修改奖励信息失败:', err);
    error(res, '修改失败', 500);
  }
});

// 兑换奖励
router.post('/rewards/exchange', async (req, res) => {
  const t = await require('../config/database').sequelize.transaction();

  try {
    const { userId, rewardId } = req.body;

    // 参数验证
    if (!userId || !rewardId) {
      await t.rollback();
      return error(res, '缺少必要参数 userId 和 rewardId', 400);
    }

    // 1. 检查用户是否存在
    const user = await User.findByPk(userId, { transaction: t });
    if (!user) {
      await t.rollback();
      return error(res, '用户不存在', 404);
    }

    // 2. 获取奖励信息（优先使用用户自定义的奖励设置）
    const reward = await Reward.findByPk(rewardId, { transaction: t });
    if (!reward) {
      await t.rollback();
      return error(res, '奖励不存在', 404);
    }

    if (!reward.is_active) {
      await t.rollback();
      return error(res, '该奖励已下架', 400);
    }

    // 获取用户自定义的奖励设置
    const userReward = await UserReward.findOne({
      where: { user_id: userId, reward_id: rewardId },
      transaction: t
    });

    // 使用用户自定义的星星数，如果没有则使用默认值
    const starsRequired = userReward && userReward.stars_required !== null
      ? userReward.stars_required
      : reward.stars_required;

    // 3. 检查用户星星数是否足够
    if (user.total_stars < starsRequired) {
      await t.rollback();
      return error(res, `星星数不足，需要 ${starsRequired} 颗星星，当前只有 ${user.total_stars} 颗`, 400);
    }

    // 4. 获取奖励名称、图标和描述（优先使用用户自定义的）
    const rewardName = userReward && userReward.name !== null ? userReward.name : reward.name;
    const rewardIcon = userReward && userReward.icon !== null ? userReward.icon : reward.icon;
    const rewardDescription = userReward && userReward.description !== null ? userReward.description : reward.description;

    // 5. 创建兑换记录
    const exchangeRecord = await RewardExchange.create({
      user_id: userId,
      reward_id: rewardId,
      stars_spent: starsRequired,
      status: 'pending',
      reward_name: rewardName,
      reward_icon: rewardIcon,
      reward_description: rewardDescription
    }, { transaction: t });

    // 6. 扣减用户星星
    await user.update({
      total_stars: user.total_stars - starsRequired
    }, { transaction: t });

    // 7. 记录星星变动历史
    await StarHistory.create({
      user_id: userId,
      change_type: 'deduct',
      amount: -starsRequired,
      balance: user.total_stars - starsRequired,
      remark: `兑换奖励：${rewardName}`,
      related_id: exchangeRecord.id
    }, { transaction: t });

    await t.commit();

    // 8. 返回成功响应
    success(res, {
      exchangeId: exchangeRecord.id,
      rewardId: rewardId,
      rewardName: rewardName,
      rewardIcon: rewardIcon,
      rewardDescription: rewardDescription,
      starsSpent: starsRequired,
      currentStars: user.total_stars - starsRequired,
      status: 'pending',
      message: '兑换成功'
    }, '兑换成功');
  } catch (err) {
    await t.rollback();
    console.error('兑换奖励失败:', err);
    error(res, '兑换失败: ' + err.message, 500);
  }
});

// 获取兑换记录
router.get('/rewards/exchanges', async (req, res) => {
  try {
    const { userId, status, limit = 20, offset = 0 } = req.query;

    if (!userId) {
      return error(res, '缺少用户ID', 400);
    }

    // 构建查询条件
    const whereClause = { user_id: userId };
    if (status) {
      whereClause.status = status;
    }

    // 查询兑换记录
    const exchanges = await RewardExchange.findAll({
      where: whereClause,
      order: [['created_at', 'DESC']],
      limit: parseInt(limit),
      offset: parseInt(offset)
    });

    // 查询总数
    const total = await RewardExchange.count({
      where: whereClause
    });

    success(res, {
      records: exchanges,
      total: total,
      limit: parseInt(limit),
      offset: parseInt(offset)
    }, '获取成功');
  } catch (err) {
    console.error('获取兑换记录失败:', err);
    error(res, '获取失败', 500);
  }
});

module.exports = router;