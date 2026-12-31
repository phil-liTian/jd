// 成长数据看板页面
const app = getApp()
const api = require('../../utils/apis/index.js')

Page({
  data: {
    weekData: [],
    habitStats: [],
    completionRate: 0,
    currentStreak: 0,
    bestStreak: 0,
    weekCheckinCount: 0,
    weekStars: 0,
    aiSuggestions: [],
    loading: true
  },

  onLoad() {
    this.loadData()
  },

  onShow() {
    this.loadData()
  },

  loadData() {
    this.setData({ loading: true })

    if (app.globalData.userId) {
      this.loadDataFromServer()
    } else {
      this.setData({ loading: false })
    }
  },

  // 从服务器加载数据
  loadDataFromServer() {
    const userId = app.globalData.userId
    
    if (!userId) {
      this.setData({ loading: false })
      return
    }

    // 获取星星数和本周打卡次数
    api.getStarCount(userId).then(res => {
      const data = res.data
      this.setData({
        weekCheckinCount: data.weekCheckinCount || 0,
        weekStars: data.weekStars || 0
      })
    }).catch(err => {
      console.error('获取星星数失败', err)
    })

    // 获取统计数据
    api.getStarStatistics(userId, 'week').then(res => {
      const data = res.data
      const weekData = this.formatWeekData(data.checkinRecords || [])
      
      this.setData({
        weekData: weekData,
        habitStats: Object.values(data.habitStats || {}),
        completionRate: data.completionRate || 0,
        currentStreak: data.currentStreak || 0,
        bestStreak: data.bestStreak || 0,
        loading: false
      })
    }).catch(err => {
      console.error('获取统计数据失败', err)
      this.setData({ loading: false })
    })

    // 获取AI建议
    app.getAISuggestion('habit').then(data => {
      if (data.suggestions) {
        this.setData({
          aiSuggestions: data.suggestions
        })
      }
    }).catch(err => {
      console.error('获取AI建议失败', err)
    })
  },

  // 格式化周数据
  formatWeekData(records) {
    const weekDays = ['周一', '周二', '周三', '周四', '周五', '周六', '周日']
    const today = new Date()
    const dayOfWeek = today.getDay() || 7
    
    return weekDays.map((day, index) => {
      const date = new Date(today)
      date.setDate(today.getDate() - dayOfWeek + index + 1)
      const dateStr = date.toISOString().split('T')[0]
      
      const dayRecords = records.filter(r => r.date === dateStr)
      
      const completed = dayRecords.length
      const total = 4 // 四个习惯
      
      return {
        day,
        date: dateStr,
        stars: completed * 3, // 估算
        completed,
        total,
        percentage: Math.round((completed / total) * 100)
      }
    })
  }
})
