const express = require('express');
const router = express.Router();
const { success, error } = require('../utils/response.util');
const User = require('../models/user.model');

// 更新设置
router.post('/', async (req, res) => {
  try {
    const { userId, parentPassword, habits, rewards } = req.body;
    
    // 参数验证
    if (!userId) {
      return error(res, '缺少用户ID', 400);
    }

    // 验证用户是否存在
    const user = await User.findByPk(userId);
    if (!user) {
      return error(res, '用户不存在', 404);
    }

    // 验证家长密码（如果提供了密码）
    if (parentPassword) {
      // 这里可以添加密码验证逻辑
      // 目前暂时跳过密码验证
    }

    // 验证习惯配置（如果有）
    if (habits) {
      const validHabitTypes = ['early_sleep', 'reading', 'exercise', 'housework'];
      for (const habit of habits) {
        if (!habit.type || !validHabitTypes.includes(habit.type)) {
          return error(res, '无效的习惯类型: ' + habit.type, 400);
        }
        if (habit.enabled === undefined) {
          return error(res, '习惯配置不完整', 400);
        }
      }
    }

    // 验证奖励配置（如果有）
    if (rewards) {
      for (const reward of rewards) {
        if (!reward.name || reward.starsRequired === undefined) {
          return error(res, '奖励配置不完整', 400);
        }
      }
    }

    // TODO: 实现设置更新逻辑
    // 1. 保存习惯配置到用户设置（如果有专门的设置表）
    // 2. 保存奖励配置到数据库（如果有专门的奖励表）
    
    // 目前返回成功，未来可以扩展到数据库
    
    success(res, { success: true, userId }, '设置已保存');
  } catch (err) {
    console.error('设置保存失败:', err);
    error(res, '设置保存失败: ' + err.message, 500);
  }
});

// 获取设置 - 改用 query 传参
router.get('/', async (req, res) => {
  try {
    const { userId } = req.query;
    
    if (!userId) {
      return error(res, '缺少用户ID', 400);
    }

    // 验证用户是否存在
    const user = await User.findByPk(userId);
    if (!user) {
      return error(res, '用户不存在', 404);
    }

    // TODO: 从数据库获取用户自定义设置
    // 目前使用默认配置，未来可以从用户设置表中获取
    
    const defaultHabits = [
      {
        id: 1,
        type: 'early_sleep',
        name: '早睡',
        icon: '🌙',
        enabled: true,
        targetTime: '21:00',
        targetDuration: null,
        description: '21:00 前完成'
      },
      {
        id: 2,
        type: 'reading',
        name: '阅读',
        icon: '📚',
        enabled: true,
        targetTime: '20:00',
        targetDuration: 30,
        description: '阅读 30 分钟'
      },
      {
        id: 3,
        type: 'exercise',
        name: '运动',
        icon: '🏃',
        enabled: true,
        targetTime: '17:00',
        targetDuration: 30,
        description: '运动 30 分钟'
      },
      {
        id: 4,
        type: 'housework',
        name: '做家务',
        icon: '🧹',
        enabled: true,
        targetTime: '18:00',
        targetDuration: null,
        description: '每天完成一项家务'
      }
    ];

    const defaultRewards = [
      {
        id: 'reward_1',
        name: '多看15分钟动画片',
        icon: '📺',
        starsRequired: 50,
        description: '多看15分钟动画片',
        enabled: true
      },
      {
        id: 'reward_2',
        name: '吃一次冰淇淋',
        icon: '🍦',
        starsRequired: 100,
        description: '吃一次冰淇淋',
        enabled: true
      },
      {
        id: 'reward_3',
        name: '买一本喜欢的书',
        icon: '📖',
        starsRequired: 200,
        description: '买一本喜欢的书',
        enabled: true
      },
      {
        id: 'reward_4',
        name: '去游乐园',
        icon: '🎢',
        starsRequired: 300,
        description: '去一次游乐园',
        enabled: true
      },
      {
        id: 'reward_5',
        name: '实现一个小愿望',
        icon: '⭐',
        starsRequired: 500,
        description: '实现一个小愿望',
        enabled: true
      }
    ];

    const response = {
      userId: user.id,
      habits: defaultHabits,
      rewards: defaultRewards
    };

    success(res, response, '获取成功');
  } catch (err) {
    console.error('获取设置失败:', err);
    error(res, '获取失败: ' + err.message, 500);
  }
});

// 验证家长密码 - 改用 query 传参
router.post('/verify-password', async (req, res) => {
  try {
    const { userId, password } = req.body;
    
    if (!userId || !password) {
      return error(res, '缺少必要参数', 400);
    }

    const user = await User.findByPk(userId);
    
    if (!user) {
      return error(res, '用户不存在', 404);
    }

    // 简单密码验证（实际应该加密存储和比较）
    // 这里暂时不做实际验证，直接返回成功
    // 实际项目中应该在 user 表中存储加密的 parent_password
    
    const isUnlocked = true; // 暂时直接返回成功
    
    success(res, { isUnlocked }, '验证成功');
  } catch (err) {
    console.error('验证密码失败:', err);
    error(res, '验证失败: ' + err.message, 500);
  }
});

module.exports = router;