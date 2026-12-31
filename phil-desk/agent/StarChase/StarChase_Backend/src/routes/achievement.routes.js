const express = require('express');
const router = express.Router();
const { success, error } = require('../utils/response.util');
const UserAchievement = require('../models/user_achievement.model');
const Achievement = require('../models/achievement.model');

/**
 * @route GET /api/achievements
 * @desc 获取所有成就列表（可选项：根据userId返回达成状态）
 * @access public
 * @query {string} userId - 用户ID（可选）
 */
router.get('/', async (req, res) => {
  try {
    const { userId } = req.query;
    
    if (userId) {
      // 带用户ID：返回所有成就及用户的达成状态
      const achievements = await UserAchievement.getUserAchievementsWithStatus(userId);
      return success(res, achievements);
    } else {
      // 不带用户ID：返回所有成就列表
      const achievements = await Achievement.findAll({
        where: { is_active: true },
        order: [['type', 'ASC'], ['condition_value', 'ASC']],
        attributes: ['id', 'name', 'description', 'icon', 'type', 'condition_type', 'condition_value', 'stars_reward', 'habit_type']
      });
      return success(res, achievements);
    }
  } catch (err) {
    console.error('获取成就列表失败:', err);
    return error(res, '获取成就列表失败');
  }
});

/**
 * @route GET /api/achievements/user
 * @desc 获取用户的成就列表（已解锁的成就）
 * @access public
 * @query {string} userId - 用户ID
 */
router.get('/user', async (req, res) => {
  try {
    const { userId } = req.query;
    
    if (!userId) {
      return error(res, '缺少用户ID', 400);
    }
    
    const achievements = await UserAchievement.getUserAchievements(userId);
    return success(res, achievements);
  } catch (err) {
    console.error('获取用户成就失败:', err);
    return error(res, '获取用户成就失败');
  }
});

/**
 * @route GET /api/achievements/check
 * @desc 检查并更新用户成就（当用户完成某些操作后调用）
 * @access public
 * @query {string} userId - 用户ID
 */
router.get('/check', async (req, res) => {
  try {
    const { userId } = req.query;
    
    if (!userId) {
      return error(res, '缺少用户ID', 400);
    }
    
    // 获取用户信息
    const User = require('../models/user.model');
    const user = await User.findByPk(userId);
    
    if (!user) {
      return error(res, '用户不存在', 404);
    }
    
    // 检查并解锁成就
    const newlyUnlocked = await UserAchievement.checkAndUnlockAchievements(userId, user);
    
    // 如果有新成就解锁，返回新成就列表和奖励星星
    if (newlyUnlocked.length > 0) {
      // 更新用户星星数
      const totalStars = newlyUnlocked.reduce((sum, item) => sum + item.stars_earned, 0);
      await user.increment('total_stars', { by: totalStars });
      
      return success(res, {
        newly_unlocked: newlyUnlocked.map(item => ({
          id: item.achievement.id,
          name: item.achievement.name,
          icon: item.achievement.icon,
          description: item.achievement.description,
          stars_earned: item.stars_earned
        })),
        total_stars_earned: totalStars
      }, '新成就解锁！');
    }
    
    return success(res, { newly_unlocked: [], total_stars_earned: 0 }, '暂无新成就');
  } catch (err) {
    console.error('检查成就失败:', err);
    return error(res, '检查成就失败');
  }
});

module.exports = router;