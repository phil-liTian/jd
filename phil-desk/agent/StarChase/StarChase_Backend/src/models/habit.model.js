const { DataTypes } = require('sequelize');
const { sequelize } = require('../config/database');

const Habit = sequelize.define('Habit', {
  id: {
    type: DataTypes.INTEGER,
    autoIncrement: true,
    primaryKey: true,
    comment: '习惯ID'
  },
  type: {
    type: DataTypes.STRING(50),
    allowNull: false,
    unique: true,
    comment: '习惯类型标识'
  },
  name: {
    type: DataTypes.STRING(50),
    allowNull: false,
    comment: '习惯名称'
  },
  icon: {
    type: DataTypes.STRING(10),
    allowNull: false,
    comment: '习惯图标'
  },
  description: {
    type: DataTypes.STRING(200),
    allowNull: true,
    comment: '习惯描述'
  },
  default_stars: {
    type: DataTypes.INTEGER,
    defaultValue: 3,
    comment: '默认星星数'
  },
  sort_order: {
    type: DataTypes.INTEGER,
    defaultValue: 0,
    comment: '排序顺序'
  },
  is_active: {
    type: DataTypes.BOOLEAN,
    defaultValue: true,
    comment: '是否启用'
  }
}, {
  tableName: 'habits',
  timestamps: true,
  underscored: true,
  comment: '习惯列表'
});

// 初始化默认习惯数据
Habit.initDefaultHabits = async () => {
  const defaultHabits = [
    { type: 'early_sleep', name: '早睡', icon: '🌙', description: '每天按时睡觉，养成健康作息', default_stars: 3, sort_order: 1 },
    { type: 'reading', name: '阅读', icon: '📚', description: '每天阅读书籍或绘本', default_stars: 2, sort_order: 2 },
    { type: 'exercise', name: '运动', icon: '⚽', description: '每天运动锻炼身体', default_stars: 3, sort_order: 3 },
    { type: 'housework', name: '家务', icon: '🧹', description: '主动承担家务活', default_stars: 2, sort_order: 4 }
  ];

  for (const habit of defaultHabits) {
    await Habit.findOrCreate({
      where: { type: habit.type },
      defaults: habit
    });
  }
};

module.exports = Habit;