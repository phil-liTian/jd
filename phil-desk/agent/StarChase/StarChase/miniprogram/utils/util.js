// 工具函数

// 格式化时间
const formatTime = date => {
  const year = date.getFullYear()
  const month = date.getMonth() + 1
  const day = date.getDate()
  const hour = date.getHours()
  const minute = date.getMinutes()
  const second = date.getSeconds()

  return `${[year, month, day].map(formatNumber).join('/')} ${[hour, minute, second].map(formatNumber).join(':')}`
}

const formatNumber = n => {
  n = n.toString()
  return n[1] ? n : `0${n}`
}

// 获取问候语
const getGreeting = () => {
  const hour = new Date().getHours()
  if (hour < 12) return '早安'
  if (hour < 18) return '午安'
  return '晚安'
}

// 生成随机ID
const generateId = () => {
  return Date.now() + Math.random().toString(36).substr(2, 9)
}

// StarBot 随机回复
const starbotResponses = [
  '太棒了！你真是太厉害了！🎉',
  '继续保持哦，你已经做得很好了！💪',
  '我看到你的努力啦，加油！✨',
  '没关系，休息一下再继续也可以~',
  '你是最棒的！继续加油！⭐',
  '哇，今天表现很好呢！😊'
]

const getStarbotResponse = () => {
  return starbotResponses[Math.floor(Math.random() * starbotResponses.length)]
}

// StarBot 问候语
const starbotGreetings = [
  "今天也要加油哦！💪",
  "记得按时完成任务~",
  "你是最棒的！✨",
  "期待看到你的进步！",
  "一起努力吧！🌟",
  "相信自己，你可以的！"
]

const getStarbotGreeting = () => {
  return starbotGreetings[Math.floor(Math.random() * starbotGreetings.length)]
}

// 计算进度百分比
const calculateProgress = (current, total) => {
  if (total === 0) return 0
  return Math.min(Math.round((current / total) * 100), 100)
}

// 获取星期几
const getWeekDay = (index) => {
  const days = ['周日', '周一', '周二', '周三', '周四', '周五', '周六']
  return days[index]
}

module.exports = {
  formatTime,
  getGreeting,
  generateId,
  getStarbotResponse,
  getStarbotGreeting,
  calculateProgress,
  getWeekDay
}
