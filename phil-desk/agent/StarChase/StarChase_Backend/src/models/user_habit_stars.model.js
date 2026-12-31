const { DataTypes } = require('sequelize');
const { sequelize } = require('../config/database');

const UserHabitStars = sequelize.define('UserHabitStars', {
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
  habit_type: {
    type: DataTypes.STRING(50),
    allowNull: false,
    comment: '习惯类型'
  },
  stars: {
    type: DataTypes.INTEGER,
    allowNull: false,
    defaultValue: 3,
    comment: '自定义星星数'
  }
}, {
  tableName: 'user_habit_stars',
  timestamps: true,
  underscored: true,
  comment: '用户习惯星星数',
  indexes: [
    {
      unique: true,
      fields: ['user_id', 'habit_type']
    }
  ]
});

module.exports = UserHabitStars;