// 首页
const app = getApp()
const util = require('../../utils/util.js')

Page({
  data: {
    greeting: '',
    userName: '',
    todayStars: 0,
    weekStars: 0,
    streak: 0,
    habits: [],
    starbotGreeting: '',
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

    const userInfo = app.globalData.userInfo
    const habits = app.globalData.habits

    // 优先使用本地数据渲染
    this.setData({
      greeting: app.getGreeting(),
      userName: userInfo.name,
      todayStars: userInfo.todayStars,
      weekStars: userInfo.weekStars,
      streak: userInfo.streak,
      habits: habits,
      starbotGreeting: util.getStarbotGreeting(),
      loading: false
    })

    // 从服务器刷新数据
    if (app.globalData.userId) {
      this.loadDataFromServer()
    }
  },

  // 从服务器加载数据
  loadDataFromServer() {
    const userId = app.globalData.userId
    const apis = require('../../utils/apis/index.js')

    // 获取AI问候
    app.getAIGreeting().then(data => {
      if (data.message) {
        this.setData({ starbotGreeting: data.message })
      }
    }).catch(err => {
      console.error('获取AI问候失败', err)
    })

    // 获取习惯列表
    apis.getHabits(userId).then(res => {
      const habitsData = res.data
      // 将服务器数据转换为本地格式
      const colorMap = {
        early_sleep: 'sleep',
        reading: 'read',
        exercise: 'sport',
        housework: 'chore'
      }
      const habits = habitsData.map((item, index) => ({
        id: index + 1,
        type: item.type,
        icon: item.icon,
        title: item.name + '打卡',
        description: item.description,
        stars: item.stars,
        color: colorMap[item.type] || 'default',
        checked: false,
        progress: 0
      }))

      this.setData({ habits })
      app.globalData.habits = habits
    }).catch(err => {
      console.error('获取习惯列表失败', err)
    })

    // 获取今日打卡状态
    apis.getTodayCheckin(userId).then(res => {
      const data = res.data
      const habits = this.data.habits.map(habit => ({
        ...habit,
        checked: data[habit.type] || false,
        progress: data[habit.type] ? 100 : 0
      }))

      this.setData({
        habits: habits,
        todayStars: data.todayStars || 0,
        streak: data.streak || 0
      })

      // 更新全局数据
      app.globalData.habits = habits
      app.globalData.userInfo.todayStars = data.todayStars || 0
      app.globalData.userInfo.streak = data.streak || 0
    }).catch(err => {
      console.error('获取打卡状态失败', err)
    })

    // 获取用户信息
    apis.getUserInfo(userId).then(res => {
      const data = res.data
      this.setData({
        userName: data.name,
        weekStars: data.weekStars || 0
      })
      app.globalData.userInfo.name = data.name
      app.globalData.userInfo.weekStars = data.weekStars || 0
    }).catch(err => {
      console.error('获取用户信息失败', err)
    })
  },

  handleCheckIn(e) {
    if (!app.globalData.userId) {
      wx.navigateTo({
        url: '/pages/login/login'
      })
      return
    }

    const { type, stars } = e.detail
    const isVoice = e.detail.isVoice || false

    // 检查是否已打卡
    const habit = this.data.habits.find(h => h.type === type)
    if (habit && habit.checked) {
      wx.showToast({ title: '今日已完成打卡', icon: 'none' })
      return
    }

    wx.showLoading({ title: '打卡中...' })

    // 调用app全局方法打卡
    app.checkIn(type, 30, isVoice).then(result => {
      wx.hideLoading()

      if (result.success) {
        // 刷新数据
        this.loadDataFromServer()

        // 显示提示
        wx.showToast({
          title: `打卡成功！+${result.starsEarned}⭐`,
          icon: 'success',
          duration: 2000
        })

        // 显示消息
        if (result.message) {
          setTimeout(() => {
            wx.showToast({
              title: result.message,
              icon: 'none',
              duration: 2500
            })
          }, 2200)
        }

        // 显示解锁的徽章
        if (result.badgeUnlocked) {
          setTimeout(() => {
            wx.showModal({
              title: '🎉 徽章解锁！',
              content: `恭喜获得「${result.badgeUnlocked.name}」徽章`,
              showCancel: false
            })
          }, 3000)
        }
      }
    }).catch(err => {
      wx.hideLoading()
      console.error('打卡失败', err)
    })
  }
})
