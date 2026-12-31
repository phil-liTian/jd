const { DataTypes } = require('sequelize');
const { sequelize } = require('../config/database');
const UserAchievement = require('./user_achievement.model');

const Achievement = sequelize.define('Achievement', {
  id: {
    type: DataTypes.INTEGER,
    autoIncrement: true,
    primaryKey: true,
    comment: '成就ID'
  },
  name: {
    type: DataTypes.STRING(50),
    allowNull: false,
    comment: '成就名称'
  },
  description: {
    type: DataTypes.STRING(200),
    allowNull: true,
    comment: '成就描述'
  },
  icon: {
    type: DataTypes.STRING(20),
    allowNull: true,
    comment: '成就图标'
  },
  type: {
    type: DataTypes.ENUM('basic', 'ai'),
    allowNull: false,
    defaultValue: 'basic',
    comment: '成就类型: basic-基础成就, ai-AI专属成就'
  },
  condition_type: {
    type: DataTypes.STRING(50),
    allowNull: false,
    comment: '达成条件类型: total_stars(总星星数), streak(连续打卡), total_checkins(总打卡次数), habit_checkins(某习惯打卡次数), voice_checkins(语音打卡次数)'
  },
  condition_value: {
    type: DataTypes.INTEGER,
    allowNull: false,
    comment: '达成条件值'
  },
  habit_type: {
    type: DataTypes.ENUM('early_sleep', 'reading', 'exercise', 'housework'),
    allowNull: true,
    comment: '特定习惯类型(当condition_type为habit_checkins时需要)'
  },
  stars_reward: {
    type: DataTypes.INTEGER,
    defaultValue: 0,
    comment: '达成奖励星星数'
  },
  is_active: {
    type: DataTypes.BOOLEAN,
    defaultValue: true,
    comment: '是否启用'
  }
}, {
  tableName: 'achievements',
  timestamps: true,
  underscored: true,
  comment: '成就定义表',
  indexes: [
    {
      fields: ['type']
    },
    {
      fields: ['condition_type']
    },
    {
      fields: ['is_active']
    }
  ]
});

// 预定义成就数据
Achievement.defaultAchievements = [
  // 基础成就
  { name: '初出茅庐', description: '累计获得10颗星星', icon: '🌟', type: 'basic', condition_type: 'total_stars', condition_value: 10, stars_reward: 5 },
  { name: '小有成就', description: '累计获得50颗星星', icon: '⭐', type: 'basic', condition_type: 'total_stars', condition_value: 50, stars_reward: 10 },
  { name: '星星之子', description: '累计获得100颗星星', icon: '🌟', type: 'basic', condition_type: 'total_stars', condition_value: 100, stars_reward: 20 },
  { name: '星星达人', description: '累计获得500颗星星', icon: '✨', type: 'basic', condition_type: 'total_stars', condition_value: 500, stars_reward: 50 },
  { name: '星星王者', description: '累计获得1000颗星星', icon: '👑', type: 'basic', condition_type: 'total_stars', condition_value: 1000, stars_reward: 100 },
  
  // 连续打卡成就
  { name: '坚持不懈', description: '连续打卡3天', icon: '🔥', type: 'basic', condition_type: 'streak', condition_value: 3, stars_reward: 10 },
  { name: '习惯养成', description: '连续打卡7天', icon: '💪', type: 'basic', condition_type: 'streak', condition_value: 7, stars_reward: 20 },
  { name: '持之以恒', description: '连续打卡14天', icon: '🏆', type: 'basic', condition_type: 'streak', condition_value: 14, stars_reward: 30 },
  { name: '坚持到底', description: '连续打卡30天', icon: '🎯', type: 'basic', condition_type: 'streak', condition_value: 30, stars_reward: 50 },
  
  // 总打卡次数成就
  { name: '初次打卡', description: '累计打卡10次', icon: '📝', type: 'basic', condition_type: 'total_checkins', condition_value: 10, stars_reward: 10 },
  { name: '打卡达人', description: '累计打卡50次', icon: '📚', type: 'basic', condition_type: 'total_checkins', condition_value: 50, stars_reward: 25 },
  { name: '打卡狂人', description: '累计打卡100次', icon: '🏃', type: 'basic', condition_type: 'total_checkins', condition_value: 100, stars_reward: 50 },
  
  // AI专属成就
  { name: 'AI尝鲜者', description: '首次使用AI功能', icon: '🤖', type: 'ai', condition_type: 'ai_first_use', condition_value: 1, stars_reward: 15 },
  { name: 'AI探索者', description: '使用AI功能10次', icon: '🔍', type: 'ai', condition_type: 'ai_usage_count', condition_value: 10, stars_reward: 20 },
  { name: 'AI深度用户', description: '使用AI功能50次', icon: '🚀', type: 'ai', condition_type: 'ai_usage_count', condition_value: 50, stars_reward: 50 },
  { name: 'AI语音达人', description: '使用AI语音功能20次', icon: '🎤', type: 'ai', condition_type: 'ai_voice_usage', condition_value: 20, stars_reward: 30 },
  { name: 'AI全能使用者', description: '使用所有AI功能各5次', icon: '🌈', type: 'ai', condition_type: 'ai_all_features', condition_value: 5, stars_reward: 100 }
];

// 初始化默认成就
Achievement.initDefaultAchievements = async () => {
  for (const achievement of Achievement.defaultAchievements) {
    const existing = await Achievement.findOne({ where: { name: achievement.name } });
    if (!existing) {
      await Achievement.create(achievement);
    }
  }
  console.log('✅ 成就初始化完成');
};

// 关联定义
Achievement.hasMany(UserAchievement, {
  foreignKey: 'achievement_id',
  as: 'userAchievements'
});

UserAchievement.belongsTo(Achievement, {
  foreignKey: 'achievement_id',
  as: 'achievement'
});

module.exports = Achievement;