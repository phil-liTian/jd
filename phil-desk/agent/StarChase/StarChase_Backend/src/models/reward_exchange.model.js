const { DataTypes } = require('sequelize');
const { sequelize } = require('../config/database');

const RewardExchange = sequelize.define('RewardExchange', {
  id: {
    type: DataTypes.UUID,
    defaultValue: DataTypes.UUIDV4,
    primaryKey: true,
    comment: '兑换记录ID'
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
  reward_id: {
    type: DataTypes.INTEGER,
    allowNull: false,
    comment: '奖励ID',
    references: {
      model: 'rewards',
      key: 'id'
    }
  },
  stars_spent: {
    type: DataTypes.INTEGER,
    allowNull: false,
    comment: '消耗的星星数'
  },
  status: {
    type: DataTypes.ENUM('pending', 'completed', 'cancelled'),
    defaultValue: 'pending',
    comment: '兑换状态：pending-待处理, completed-已完成, cancelled-已取消'
  },
  reward_name: {
    type: DataTypes.STRING(50),
    allowNull: false,
    comment: '奖励名称（冗余字段，记录兑换时的奖励名称）'
  },
  reward_icon: {
    type: DataTypes.STRING(10),
    allowNull: false,
    comment: '奖励图标（冗余字段，记录兑换时的奖励图标）'
  },
  reward_description: {
    type: DataTypes.STRING(200),
    allowNull: true,
    comment: '奖励描述（冗余字段，记录兑换时的奖励描述）'
  }
}, {
  tableName: 'reward_exchanges',
  comment: '奖励兑换记录表',
  indexes: [
    {
      fields: ['user_id', 'created_at']
    },
    {
      fields: ['user_id', 'status']
    }
  ]
});

module.exports = RewardExchange;