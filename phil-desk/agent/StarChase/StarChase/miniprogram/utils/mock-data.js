// 模拟数据

// 成就徽章数据
const achievements = [
  { id: 1, icon: '🌙', title: '早睡小达人', unlocked: true, description: '连续7天早睡', type: 'basic' },
  { id: 2, icon: '📚', title: '阅读之星', unlocked: true, description: '累计阅读10小时', type: 'basic' },
  { id: 3, icon: '🏃', title: '运动健将', unlocked: false, description: '累计运动5小时', type: 'basic' },
  { id: 4, icon: '🧹', title: '家务小帮手', unlocked: true, description: '完成20次家务', type: 'basic' },
  { id: 5, icon: '🔥', title: '坚持王者', unlocked: false, description: '连续打卡30天', type: 'advanced' },
  { id: 6, icon: '⭐', title: '星星富翁', unlocked: false, description: '累计500颗星星', type: 'advanced' },
  { id: 7, icon: '🤖', title: 'StarBot好朋友', unlocked: true, description: '与StarBot对话100次', type: 'ai' },
  { id: 8, icon: '💬', title: '沟通小达人', unlocked: false, description: '语音打卡50次', type: 'ai' }
]

// 奖励列表
const rewards = [
  { stars: 50, title: '多看15分钟动画片', icon: '📺' },
  { stars: 100, title: '吃一次冰淇淋', icon: '🍦' },
  { stars: 200, title: '买一本喜欢的书', icon: '📖' },
  { stars: 300, title: '去一次游乐园', icon: '🎡' }
]

// 本周打卡数据
const weekData = [
  { day: '周一', stars: 4, percentage: 100, emoji: '⭐⭐⭐⭐' },
  { day: '周二', stars: 3, percentage: 75, emoji: '⭐⭐⭐' },
  { day: '周三', stars: 4, percentage: 100, emoji: '⭐⭐⭐⭐' },
  { day: '周四', stars: 4, percentage: 100, emoji: '⭐⭐⭐⭐' },
  { day: '周五', stars: 2, percentage: 50, emoji: '⭐⭐' },
  { day: '周六', stars: 3, percentage: 75, emoji: '⭐⭐⭐' },
  { day: '周日', stars: 4, percentage: 100, emoji: '⭐⭐⭐⭐' }
]

// 习惯坚持率数据
const habitStats = [
  { name: '早睡', rate: 85, color: '#87CEEB', icon: '🌙' },
  { name: '阅读', rate: 90, color: '#90EE90', icon: '📚' },
  { name: '运动', rate: 70, color: '#FF7F7F', icon: '🏃' },
  { name: '家务', rate: 80, color: '#DDA0DD', icon: '🧹' }
]

// StarBot 聊天记录
const chatHistory = [
  { from: 'bot', text: '早上好小明！今天天气很好，记得做完运动再去上学哦~', time: '09:00' },
  { from: 'user', text: '好的！', time: '09:01' },
  { from: 'bot', text: '太棒啦！完成运动后记得告诉我，我给你点赞！🎉', time: '09:01' }
]

// 快捷回复
const quickReplies = [
  '我完成打卡啦',
  '今天有点累',
  '给我鼓励',
  '我想要建议'
]

// AI建议数据
const aiSuggestions = [
  {
    title: '🏃 运动优化',
    content: '运动习惯在周三、周五完成率较低，建议调整为周二、周四。放学后(16:00-17:00)运动效果最好！'
  },
  {
    title: '📚 阅读提升',
    content: '阅读时长稳定，可尝试增加阅读类型多样性，如科普、历史等不同类别的书籍。'
  }
]

module.exports = {
  achievements,
  rewards,
  weekData,
  habitStats,
  chatHistory,
  quickReplies,
  aiSuggestions
}
