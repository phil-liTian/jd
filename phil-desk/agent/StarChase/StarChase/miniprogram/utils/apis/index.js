// API 接口封装
const {request} = require('../request.js')

// ==================== 认证模块 ====================

// 微信小程序登录
const login = (code, userInfo) => {
  console.log('request', request);
  
  return request({
    url: '/a/api/auth/login',
    method: 'POST',
    data: { code, userInfo }
  })
}

// 退出登录
const logout = () => {
  return request({
    url: '/a/api/auth/logout',
    method: 'POST'
  }).then(() => {
    wx.removeStorageSync('token')
    wx.removeStorageSync('refreshToken')
    wx.removeStorageSync('userId')
  })
}

// ==================== 用户模块 ====================

// 获取用户信息
const getUserInfo = (userId) => {
  return request({
    url: '/a/api/users',
    method: 'GET',
    data: { userId }
  })
}

// 更新用户信息
const updateUserInfo = (userId, data) => {
  return request({
    url: '/a/api/users',
    method: 'PUT',
    data: { userId, ...data }
  })
}

// 获取用户徽章列表
const getUserBadges = (userId) => {
  return request({
    url: '/a/api/users/badges',
    method: 'GET',
    data: { userId }
  })
}

// ==================== 打卡模块 ====================

// 打卡
const checkin = (habitType, userId, duration, isVoice) => {
  return request({
    url: '/a/api/checkin',
    method: 'POST',
    data: { habitType, userId, duration, isVoice }
  })
}

// 获取今日打卡状态
const getTodayCheckin = (userId) => {
  return request({
    url: '/a/api/checkin/today',
    method: 'GET',
    data: { userId }
  })
}

// 获取打卡历史记录
const getCheckinHistory = (userId, limit) => {
  return request({
    url: '/a/api/checkin/history',
    method: 'GET',
    data: { userId, limit }
  })
}

// 获取习惯列表
const getHabits = (userId) => {
  return request({
    url: '/a/api/checkin/habits',
    method: 'GET',
    data: { userId }
  })
}

// 修改习惯状态
const updateHabit = (userId, habitType, isActive, name, description, stars) => {
  return request({
    url: '/a/api/checkin/habits',
    method: 'PUT',
    data: {
      userId,
      habitType,
      isActive,
      name: name || undefined,
      description: description || undefined,
      stars: stars || undefined
    }
  })
}

// ==================== 打卡模块 - 奖励 ====================

// 获取奖励列表
const getRewards = (userId) => {
  return request({
    url: '/a/api/checkin/rewards',
    method: 'GET',
    data: { userId }
  })
}

// 修改奖励信息
const updateReward = (userId, rewardId, data) => {
  return request({
    url: '/a/api/checkin/rewards',
    method: 'PUT',
    data: { userId, rewardId, ...data }
  })
}

// 兑换奖励
const exchangeReward = (userId, rewardId) => {
  return request({
    url: '/a/api/checkin/rewards/exchange',
    method: 'POST',
    data: { userId, rewardId }
  })
}

// 获取兑换记录
const getRewardExchanges = (userId, status, limit, offset) => {
  return request({
    url: '/a/api/checkin/rewards/exchanges',
    method: 'GET',
    data: { userId, status, limit, offset }
  })
}

// ==================== 星星模块 ====================

// 获取星星数
const getStarCount = (userId) => {
  return request({
    url: '/a/api/star/count',
    method: 'GET',
    data: { userId }
  })
}

// 获取统计数据
const getStarStatistics = (userId, period) => {
  return request({
    url: '/a/api/star/statistics',
    method: 'GET',
    data: { userId, period }
  })
}

// 获取星星变动历史记录
const getStarHistory = (userId, limit, offset, type) => {
  const data = { userId, limit, offset }
  if ( type ) {
    data.type = type
  }
  return request({
    url: '/a/api/star/history',
    method: 'GET',
    data
  })
}

// 调整星星数（支持备注）
const adjustStar = (userId, amount, remark) => {
  return request({
    url: '/a/api/star/adjust',
    method: 'PUT',
    data: { userId, amount, remark }
  })
}

// ==================== AI 模块 ====================

// AI 问候
const getAIGreeting = (userId, timeOfDay, weather, lastCheckin) => {
  return request({
    url: '/a/api/ai/greeting',
    method: 'POST',
    data: { userId, timeOfDay, weather, lastCheckin }
  })
}

// StarBot 对话
const chatWithStarBot = (userId, message, context) => {
  return request({
    url: '/a/api/ai/chat',
    method: 'POST',
    data: { userId, message, context }
  })
}

// 智能提醒
const getAIReminder = (userId, habits) => {
  return request({
    url: '/a/api/ai/reminder',
    method: 'POST',
    data: { userId, habits }
  })
}

// 获取 AI 建议
const getAISuggestion = (userId, analysisType) => {
  return request({
    url: '/a/api/ai/suggestion',
    method: 'POST',
    data: { userId, analysisType }
  })
}

// 生成成长报告
const generateGrowthReport = (userId, month) => {
  return request({
    url: '/a/api/ai/report',
    method: 'POST',
    data: { userId, month }
  })
}

// 获取聊天记录
const getAIHistory = (userId) => {
  return request({
    url: '/a/api/ai/history',
    method: 'GET',
    data: { userId }
  })
}

// ==================== 设置模块 ====================

// 更新设置
const updateSettings = (userId, data) => {
  return request({
    url: '/a/api/settings',
    method: 'POST',
    data: { userId, ...data }
  })
}

// 获取设置
const getSettings = (userId) => {
  return request({
    url: '/a/api/settings',
    method: 'GET',
    data: { userId }
  })
}

// 验证家长密码
const verifyParentPassword = (userId, password) => {
  return request({
    url: '/a/api/settings/verify-password',
    method: 'POST',
    data: { userId, password }
  })
}

// ==================== 成就模块 ====================

// 获取成就列表
const getAchievements = (userId) => {
  return request({
    url: '/a/api/achievements',
    method: 'GET',
    data: { userId }
  })
}

module.exports = {
  login,
  logout,
  getUserInfo,
  updateUserInfo,
  getUserBadges,
  getHabits,
  updateHabit,
  checkin,
  getTodayCheckin,
  getCheckinHistory,
  getStarCount,
  getStarStatistics,
  getStarHistory,
  adjustStar,
  getAIGreeting,
  chatWithStarBot,
  getAIReminder,
  getAISuggestion,
  generateGrowthReport,
  getAIHistory,
  updateSettings,
  getSettings,
  verifyParentPassword,
  getAchievements,
  getRewards,
  updateReward,
  exchangeReward,
  getRewardExchanges
}