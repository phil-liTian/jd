const { DataTypes } = require('sequelize');
const { sequelize } = require('../config/database');

const UserReward = sequelize.define('UserReward', {
  id: {
    type: DataTypes.INTEGER,
    autoIncrement: true,
    primaryKey: true,
    comment: 'ID'
  },
  user_id: {
    type: DataTypes.UUID,
    allowNull: false,
    comment: '用户ID'
  },
  reward_id: {
    type: DataTypes.INTEGER,
    allowNull: false,
    comment: '奖励ID'
  },
  name: {
    type: DataTypes.STRING(50),
    allowNull: true,
    comment: '自定义名称'
  },
  icon: {
    type: DataTypes.STRING(10),
    allowNull: true,
    comment: '自定义图标'
  },
  stars_required: {
    type: DataTypes.INTEGER,
    allowNull: true,
    comment: '自定义所需星星数'
  },
  description: {
    type: DataTypes.STRING(200),
    allowNull: true,
    comment: '自定义描述'
  }
}, {
  tableName: 'user_rewards',
  timestamps: true,
  underscored: true,
  comment: '用户自定义奖励',
  indexes: [
    {
      unique: true,
      fields: ['user_id', 'reward_id']
    }
  ]
});

module.exports = UserReward;