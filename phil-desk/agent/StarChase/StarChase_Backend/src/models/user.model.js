const { DataTypes } = require('sequelize');
const { sequelize } = require('../config/database');

const User = sequelize.define('User', {
  id: {
    type: DataTypes.UUID,
    defaultValue: DataTypes.UUIDV4,
    primaryKey: true,
    comment: '用户唯一ID'
  },
  openid: {
    type: DataTypes.STRING(128),
    allowNull: false,
    unique: true,
    comment: '微信openid'
  },
  session_key: {
    type: DataTypes.STRING(256),
    allowNull: true,
    comment: '微信session_key'
  },
  name: {
    type: DataTypes.STRING(50),
    defaultValue: '小星星',
    comment: '用户昵称'
  },
  avatar: {
    type: DataTypes.STRING(500),
    defaultValue: '',
    comment: '用户头像URL'
  },
  total_stars: {
    type: DataTypes.INTEGER,
    defaultValue: 0,
    comment: '总星星数'
  },
  today_stars: {
    type: DataTypes.INTEGER,
    defaultValue: 0,
    comment: '今日星星数'
  },
  week_stars: {
    type: DataTypes.INTEGER,
    defaultValue: 0,
    comment: '本周星星数'
  },
  streak: {
    type: DataTypes.INTEGER,
    defaultValue: 0,
    comment: '连续打卡天数'
  },
  total_checkin_count: {
    type: DataTypes.INTEGER,
    defaultValue: 0,
    comment: '总打卡次数'
  },
  last_checkin_date: {
    type: DataTypes.DATEONLY,
    allowNull: true,
    comment: '上次打卡日期'
  },
  parent_password: {
    type: DataTypes.STRING(100),
    allowNull: true,
    comment: '家长密码（加密存储）'
  },
  status: {
    type: DataTypes.ENUM('active', 'inactive'),
    defaultValue: 'active',
    comment: '用户状态'
  }
}, {
  tableName: 'users',
  comment: '用户表',
  indexes: [
    {
      unique: true,
      fields: ['openid']
    }
  ]
});

// 检查并重置每日星星
User.checkAndResetDailyStars = async (user) => {
  const today = new Date().toISOString().split('T')[0];
  const lastDate = user.last_checkin_date;

  if (lastDate !== today) {
    // 新的一天，重置今日星星
    if (!lastDate || new Date(today) - new Date(lastDate) > 1) {
      // 如果中断超过1天，重置连续打卡
      await user.update({ today_stars: 0, streak: 0 });
    } else {
      await user.update({ today_stars: 0 });
    }
  }
  return user;
};

module.exports = User;