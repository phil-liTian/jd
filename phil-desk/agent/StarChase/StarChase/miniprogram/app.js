// app.js
const api = require('./utils/apis/index.js')

App({
  globalData: {
    userInfo: {
      name: '未命名',
      todayStars: 0,
      totalStars: 0,
      streak: 0,
      weekStars: 0
    },
    habits: [
      {
        id: 1,
        type: 'early_sleep',
        icon: '🌙',
        title: '早睡打卡',
        description: '21:00 前完成',
        stars: 3,
        color: 'sleep',
        checked: false,
        progress: 85
      },
      {
        id: 2,
        type: 'reading',
        icon: '📚',
        title: '阅读打卡',
        description: '30 分钟',
        stars: 2,
        color: 'read',
        checked: false,
        progress: 90
      },
      {
        id: 3,
        type: 'exercise',
        icon: '🏃',
        title: '运动打卡',
        description: '30 分钟',
        stars: 3,
        color: 'sport',
        checked: false,
        progress: 70
      },
      {
        id: 4,
        type: 'housework',
        icon: '🧹',
        title: '做家务打卡',
        description: '每天一项',
        stars: 2,
        color: 'chore',
        checked: false,
        progress: 80
      }
    ],
    userId: null,
    settings: null
  },

  onLaunch() {
    // 初始化数据
    this.loadUserData();
    // 自动登录
    this.autoLogin();
  },

  autoLogin() {
    const token = wx.getStorageSync('token')
    const userId = wx.getStorageSync('userId')
    if (token && userId) {
      this.globalData.userId = userId
      this.loadUserDataFromServer(userId)
    } else {
      // 未登录，跳转到登录页
      // wx.redirectTo({
      //   url: '/pages/login/login'
      // })
    }
  },

  // 登录
  login(code, userInfo) {
    return api.login(code, userInfo).then(res => {
      wx.setStorageSync('token', res.data.token)
      wx.setStorageSync('userId', res.data.userId)
      this.globalData.userId = res.data.userId
      if (res.data.name) {
        this.globalData.userInfo.name = res.data.name
      }
      return res
    })
  },

  // 从服务器加载用户数据
  loadUserDataFromServer(userId) {
    // 获取用户信息
    api.getUserInfo(userId).then(res => {
      const data = res.data
      this.globalData.userInfo = {
        name: data.name || '小明',
        todayStars: data.todayStars || 0,
        totalStars: data.totalStars || 0,
        weekStars: data.weekStars || 0,
        monthStars: data.monthStars || 0,
        streak: data.streak || 0,
        bestStreak: data.bestStreak || 0
      }
      this.saveUserData()
    }).catch(err => {
      console.error('获取用户信息失败', err)
    })

    // 获取今日打卡状态
    api.getTodayCheckin(userId).then(res => {
      const data = res.data
      this.globalData.habits = this.globalData.habits.map(habit => ({
        ...habit,
        checked: data[habit.type] || false,
        progress: data[habit.type] ? 100 : 0
      }))
      this.globalData.userInfo.todayStars = data.todayStars || 0
      this.globalData.userInfo.streak = data.streak || 0
      this.saveUserData()
    }).catch(err => {
      console.error('获取打卡状态失败', err)
    })

    // 获取设置
    api.getSettings(userId).then(res => {
      this.globalData.settings = res.data
    }).catch(err => {
      console.error('获取设置失败', err)
    })
  },

  loadUserData() {
    // 从本地存储加载用户数据
    const userInfo = wx.getStorageSync('userInfo');
    const habits = wx.getStorageSync('habits');

    if (userInfo) {
      this.globalData.userInfo = userInfo;
    }
    if (habits) {
      this.globalData.habits = habits;
    }
  },

  saveUserData() {
    // 保存用户数据到本地存储
    wx.setStorageSync('userInfo', this.globalData.userInfo);
    wx.setStorageSync('habits', this.globalData.habits);
  },

  // 打卡操作
  checkIn(habitType, duration = 30, isVoice = false) {
    const userId = this.globalData.userId
    if (!userId) {
      wx.showToast({ title: '请先登录', icon: 'none' })
      return Promise.reject(new Error('未登录'))
    }

    const habit = this.globalData.habits.find(h => h.type === habitType);
    if (!habit || habit.checked) return Promise.resolve(false);

    return api.checkin(habitType, userId, duration, isVoice).then(res => {
      const data = res.data
      // 更新本地数据
      habit.checked = true
      habit.progress = 100
      this.globalData.userInfo.todayStars = data.todayStars
      this.globalData.userInfo.totalStars = data.totalStars
      this.globalData.userInfo.streak = data.streak

      // 保存数据
      this.saveUserData()

      return {
        success: true,
        starsEarned: data.starsEarned,
        message: data.message,
        badgeUnlocked: data.badgeUnlocked
      }
    }).catch(err => {
      console.error('打卡失败', err)
      wx.showToast({ title: '打卡失败', icon: 'none' })
      return Promise.reject(err)
    })
  },

  // 获取星星数
  getStarCount() {
    const userId = this.globalData.userId
    if (!userId) return Promise.reject(new Error('未登录'))

    return api.getStarCount(userId).then(res => {
      const data = res.data
      this.globalData.userInfo.totalStars = data.totalStars
      this.globalData.userInfo.todayStars = data.todayStars
      this.globalData.userInfo.weekStars = data.weekStars
      this.globalData.userInfo.monthStars = data.monthStars
      return data
    })
  },

  // 获取统计数据
  getStarStatistics(period = 'week') {
    const userId = this.globalData.userId
    if (!userId) return Promise.reject(new Error('未登录'))

    return api.getStarStatistics(userId, period).then(res => {
      return res.data
    })
  },

  // 获取AI问候
  getAIGreeting() {
    const userId = this.globalData.userId
    const hour = new Date().getHours()
    let timeOfDay = 'morning'
    if (hour >= 12 && hour < 18) timeOfDay = 'afternoon'
    if (hour >= 18) timeOfDay = 'evening'

    return api.getAIGreeting(userId, timeOfDay).then(res => {
      return res.data
    })
  },

  // 获取AI建议
  getAISuggestion(analysisType = 'general') {
    const userId = this.globalData.userId
    if (!userId) return Promise.reject(new Error('未登录'))

    return api.getAISuggestion(userId, analysisType).then(res => {
      return res.data
    })
  },

  // 获取设置
  getSettings() {
    const userId = this.globalData.userId
    if (!userId) return Promise.reject(new Error('未登录'))

    return api.getSettings(userId).then(res => {
      this.globalData.settings = res.data
      return res.data
    })
  },

  // 更新设置
  updateSettings(data) {
    const userId = this.globalData.userId
    if (!userId) return Promise.reject(new Error('未登录'))

    return api.updateSettings(userId, data).then(res => {
      return res.data
    })
  },

  // 验证家长密码
  verifyParentPassword(password) {
    const userId = this.globalData.userId
    if (!userId) return Promise.reject(new Error('未登录'))

    return api.verifyParentPassword(userId, password).then(res => {
      return res.data
    })
  },

  // 获取用户徽章
  getUserBadges() {
    const userId = this.globalData.userId
    if (!userId) return Promise.reject(new Error('未登录'))

    return api.getUserBadges(userId).then(res => {
      return res.data
    })
  },

  // 获取问候语
  getGreeting() {
    const hour = new Date().getHours();
    if (hour < 12) return '早安';
    if (hour < 18) return '午安';
    return '晚安';
  }
});
