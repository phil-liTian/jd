const { DataTypes } = require('sequelize');
const { sequelize } = require('../config/database');

const Checkin = sequelize.define('Checkin', {
  id: {
    type: DataTypes.UUID,
    defaultValue: DataTypes.UUIDV4,
    primaryKey: true,
    comment: '打卡记录ID'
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
  habit_type: {
    type: DataTypes.ENUM('early_sleep', 'reading', 'exercise', 'housework'),
    allowNull: false,
    comment: '习惯类型'
  },
  duration: {
    type: DataTypes.INTEGER,
    allowNull: true,
    comment: '持续时长（分钟）'
  },
  stars_earned: {
    type: DataTypes.INTEGER,
    defaultValue: 0,
    comment: '获得星星数'
  },
  completed_at: {
    type: DataTypes.DATE,
    allowNull: false,
    comment: '完成时间'
  },
  checkin_date: {
    type: DataTypes.DATEONLY,
    allowNull: false,
    comment: '打卡日期'
  },
  is_voice: {
    type: DataTypes.BOOLEAN,
    defaultValue: false,
    comment: '是否语音打卡'
  },
  bonus_reason: {
    type: DataTypes.STRING(200),
    allowNull: true,
    comment: '奖励原因'
  }
}, {
  tableName: 'checkins',
  comment: '打卡记录表',
  indexes: [
    {
      fields: ['user_id', 'habit_type', 'checkin_date'],
      unique: true,
      name: 'unique_user_habit_date'
    },
    {
      fields: ['user_id', 'checkin_date']
    },
    {
      fields: ['habit_type']
    }
  ]
});

// 检查用户今日是否已打卡
Checkin.isCheckedInToday = async (userId, habitType) => {
  const today = new Date().toISOString().split('T')[0];
  const record = await Checkin.findOne({
    where: {
      user_id: userId,
      habit_type: habitType,
      checkin_date: today
    }
  });
  return !!record;
};

// 获取用户今日打卡记录
Checkin.getTodayCheckins = async (userId) => {
  const today = new Date().toISOString().split('T')[0];
  const records = await Checkin.findAll({
    where: {
      user_id: userId,
      checkin_date: today
    }
  });
  return records;
};

// 获取用户本周打卡记录
Checkin.getWeekCheckins = async (userId) => {
  const now = new Date();
  const weekStart = new Date(now);
  weekStart.setDate(now.getDate() - now.getDay());
  const weekStartStr = weekStart.toISOString().split('T')[0];
  
  const records = await Checkin.findAll({
    where: {
      user_id: userId,
      checkin_date: { $gte: weekStartStr }
    }
  });
  return records;
};

module.exports = Checkin;