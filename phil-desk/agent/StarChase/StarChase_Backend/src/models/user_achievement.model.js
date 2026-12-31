const { DataTypes } = require('sequelize');
const { sequelize } = require('../config/database');

const UserAchievement = sequelize.define('UserAchievement', {
  id: {
    type: DataTypes.INTEGER,
    autoIncrement: true,
    primaryKey: true,
    comment: 'ID'
  },
  user_id: {
    type: DataTypes.UUID,
    allowNull: false,
    comment: '用户ID',
    references: {
      model: 'users',
      key: 'id'
    }
  },
  achievement_id: {
    type: DataTypes.INTEGER,
    allowNull: false,
    comment: '成就ID',
    references: {
      model: 'achievements',
      key: 'id'
    }
  },
  achieved_at: {
    type: DataTypes.DATE,
    allowNull: false,
    defaultValue: DataTypes.NOW,
    comment: '达成时间'
  },
  stars_earned: {
    type: DataTypes.INTEGER,
    defaultValue: 0,
    comment: '获得星星数'
  }
}, {
  tableName: 'user_achievements',
  timestamps: true,
  underscored: true,
  comment: '用户成就达成记录',
  indexes: [
    {
      unique: true,
      fields: ['user_id', 'achievement_id'],
      name: 'unique_user_achievement'
    },
    {
      fields: ['user_id']
    },
    {
      fields: ['achievement_id']
    }
  ]
});

// 根据userId查询用户已解锁的成就
UserAchievement.getUserAchievements = async (userId) => {
  const Achievement = require('./achievement.model');
  return await UserAchievement.findAll({
    where: { user_id: userId },
    include: [{
      model: Achievement,
      as: 'achievement',
      attributes: ['id', 'name', 'description', 'icon', 'type', 'condition_type', 'condition_value']
    }],
    order: [['achieved_at', 'DESC']]
  });
};

// 查询用户所有成就状态（包含已解锁和未解锁）
UserAchievement.getUserAchievementsWithStatus = async (userId) => {
  const Achievement = require('./achievement.model');
  
  // 获取用户已解锁的成就ID
  const userAchievements = await UserAchievement.findAll({
    where: { user_id: userId },
    attributes: ['achievement_id', 'achieved_at', 'stars_earned']
  });
  
  const unlockedMap = {};
  userAchievements.forEach(ua => {
    unlockedMap[ua.achievement_id] = {
      achieved: true,
      achieved_at: ua.achieved_at,
      stars_earned: ua.stars_earned
    };
  });
  
  // 获取所有成就
  const allAchievements = await Achievement.findAll({
    where: { is_active: true },
    order: [['type', 'ASC'], ['condition_value', 'ASC']]
  });
  
  // 合并状态
  return allAchievements.map(achievement => ({
    id: achievement.id,
    name: achievement.name,
    description: achievement.description,
    icon: achievement.icon,
    type: achievement.type,
    condition_type: achievement.condition_type,
    condition_value: achievement.condition_value,
    stars_reward: achievement.stars_reward,
    ...unlockedMap[achievement.id] || { achieved: false, achieved_at: null, stars_earned: 0 }
  }));
};

// 根据userId和成就ID检查用户是否已达成该成就
UserAchievement.hasAchievement = async (userId, achievementId) => {
  const record = await UserAchievement.findOne({
    where: {
      user_id: userId,
      achievement_id: achievementId
    }
  });
  return !!record;
};

// 根据userId和成就类型查询用户是否已达成该类型成就
UserAchievement.hasAchievementByType = async (userId, conditionType) => {
  const Achievement = require('./achievement.model');
  const achievement = await Achievement.findOne({ where: { condition_type: conditionType } });
  if (!achievement) return false;
  
  return await UserAchievement.hasAchievement(userId, achievement.id);
};

// 检查并更新用户成就
UserAchievement.checkAndUnlockAchievements = async (userId, user) => {
  const Achievement = require('./achievement.model');
  
  // 获取用户未解锁的成就
  const userAchievements = await UserAchievement.findAll({
    where: { user_id: userId },
    attributes: ['achievement_id']
  });
  const unlockedIds = userAchievements.map(ua => ua.achievement_id);
  
  const availableAchievements = await Achievement.findAll({
    where: {
      is_active: true,
      id: { [sequelize.Sequelize.Op.notIn]: unlockedIds.length > 0 ? unlockedIds : [0] }
    }
  });
  
  const newlyUnlocked = [];
  
  for (const achievement of availableAchievements) {
    let isUnlocked = false;
    
    switch (achievement.condition_type) {
      case 'total_stars':
        isUnlocked = user.total_stars >= achievement.condition_value;
        break;
      case 'streak':
        isUnlocked = user.streak >= achievement.condition_value;
        break;
      case 'total_checkins':
        isUnlocked = user.total_checkin_count >= achievement.condition_value;
        break;
      case 'habit_checkins':
        // 需要查询特定习惯的打卡次数
        const Checkin = require('./checkin.model');
        const habitCount = await Checkin.count({
          where: {
            user_id: userId,
            habit_type: achievement.habit_type
          }
        });
        isUnlocked = habitCount >= achievement.condition_value;
        break;
      case 'voice_checkins':
        // 需要查询语音打卡次数
        const VoiceCheckin = require('./checkin.model');
        const voiceCount = await VoiceCheckin.count({
          where: {
            user_id: userId,
            is_voice: true
          }
        });
        isUnlocked = voiceCount >= achievement.condition_value;
        break;
      // AI相关成就需要额外查询AI使用记录
      case 'ai_first_use':
      case 'ai_usage_count':
      case 'ai_voice_usage':
      case 'ai_all_features':
        // AI成就需要在AI功能模块中单独处理
        break;
    }
    
    if (isUnlocked) {
      await UserAchievement.create({
        user_id: userId,
        achievement_id: achievement.id,
        stars_earned: achievement.stars_reward,
        achieved_at: new Date()
      });
      newlyUnlocked.push({
        achievement: achievement,
        stars_earned: achievement.stars_reward
      });
    }
  }
  
  return newlyUnlocked;
};

module.exports = UserAchievement;