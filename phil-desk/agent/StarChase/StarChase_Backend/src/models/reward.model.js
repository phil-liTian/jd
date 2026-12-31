const { DataTypes } = require('sequelize');
const { sequelize } = require('../config/database');

const Reward = sequelize.define('Reward', {
  id: {
    type: DataTypes.INTEGER,
    autoIncrement: true,
    primaryKey: true,
    comment: '奖励ID'
  },
  name: {
    type: DataTypes.STRING(50),
    allowNull: false,
    comment: '奖励名称'
  },
  icon: {
    type: DataTypes.STRING(10),
    allowNull: false,
    comment: '奖励图标'
  },
  stars_required: {
    type: DataTypes.INTEGER,
    allowNull: false,
    comment: '所需星星数'
  },
  description: {
    type: DataTypes.STRING(200),
    allowNull: true,
    comment: '奖励描述'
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
  tableName: 'rewards',
  timestamps: true,
  underscored: true,
  comment: '奖励列表'
});

// 初始化默认奖励数据
Reward.initDefaultRewards = async () => {
  const defaultRewards = [
    { name: '多看15分钟动画片', icon: '📺', stars_required: 50, description: '多看15分钟动画片', sort_order: 1 },
    { name: '吃一次冰淇淋', icon: '🍦', stars_required: 100, description: '吃一次冰淇淋', sort_order: 2 },
    { name: '买一本喜欢的书', icon: '📖', stars_required: 200, description: '买一本喜欢的书', sort_order: 3 },
    { name: '去游乐园', icon: '🎢', stars_required: 300, description: '去一次游乐园', sort_order: 4 },
    { name: '实现一个小愿望', icon: '⭐', stars_required: 500, description: '实现一个小愿望', sort_order: 5 }
  ];

  for (const reward of defaultRewards) {
    await Reward.findOrCreate({
      where: { name: reward.name },
      defaults: reward
    });
  }
};

module.exports = Reward;