const { DataTypes } = require('sequelize');
const { sequelize } = require('../config/database');

const StarHistory = sequelize.define('StarHistory', {
  id: {
    type: DataTypes.UUID,
    defaultValue: DataTypes.UUIDV4,
    primaryKey: true,
    comment: '记录ID'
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
  change_type: {
    type: DataTypes.ENUM('checkin', 'adjust', 'bonus', 'deduct'),
    allowNull: false,
    comment: '变动类型：checkin-打卡获得, adjust-手动调整, bonus-奖励, deduct-扣除'
  },
  amount: {
    type: DataTypes.INTEGER,
    allowNull: false,
    comment: '变动数量（正数增加，负数减少）'
  },
  balance: {
    type: DataTypes.INTEGER,
    allowNull: false,
    comment: '变动后余额'
  },
  remark: {
    type: DataTypes.STRING(200),
    allowNull: true,
    comment: '备注说明'
  },
  related_id: {
    type: DataTypes.UUID,
    allowNull: true,
    comment: '关联ID（如打卡记录ID）'
  },
  change_time: {
    type: DataTypes.DATE,
    allowNull: true,
    comment: '变动时间'
  }
}, {
  tableName: 'star_history',
  comment: '星星变动记录表',
  indexes: [
    {
      fields: ['user_id', 'created_at']
    },
    {
      fields: ['user_id', 'change_type']
    }
  ]
});

module.exports = StarHistory;