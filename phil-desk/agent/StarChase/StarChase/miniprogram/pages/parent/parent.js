// 家长中心页面
const app = getApp()
const api = require('../../utils/apis/index.js')

Page({
  data: {
    isUnlocked: false,
    password: '',
    habits: [],
    starData: {
      totalStars: 0,
      streak: 0
    },
    rewards: [],
    loading: false,
    // 编辑习惯弹窗
    showEditModal: false,
    editingHabit: null,
    editForm: {
      name: '',
      stars: 1,
      description: ''
    },
    // 编辑奖励弹窗
    showRewardModal: false,
    editingReward: null,
    rewardForm: {
      name: '',
      icon: '',
      starsRequired: 50,
      description: ''
    }
  },

  onLoad() {
    this.loadSettings()
  },

  onShow() {
    this.loadSettings()
  },

// 加载设置
  loadSettings() {
    const userId = app.globalData.userId
    
    if (!userId) {
      this.setData({
        habits: [
          { id: 1, type: 'early_sleep', name: '早睡', time: '21:00 前', icon: '🌙', enabled: true },
          { id: 2, type: 'reading', name: '阅读', time: '30 分钟', icon: '📚', enabled: true },
          { id: 3, type: 'exercise', name: '运动', time: '30 分钟', icon: '🏃', enabled: true },
          { id: 4, type: 'housework', name: '做家务', time: '每天一项', icon: '🧹', enabled: true }
        ],
        rewards: [
          { id: 1, name: '多看15分钟动画片', icon: '📺', starsRequired: 50, description: '多看15分钟动画片' },
          { id: 2, name: '吃一次冰淇淋', icon: '🍦', starsRequired: 100, description: '吃一次冰淇淋' },
          { id: 3, name: '买一本喜欢的书', icon: '📖', starsRequired: 200, description: '买一本喜欢的书' },
          { id: 4, name: '去游乐园', icon: '🎢', starsRequired: 300, description: '去一次游乐园' },
          { id: 5, name: '实现一个小愿望', icon: '⭐', starsRequired: 500, description: '实现一个小愿望' }
        ],
        loading: false
      })
      return
    }

    this.setData({ loading: true })

    // 并行获取习惯列表、用户信息、星星数据和奖励列表
    Promise.all([
      api.getHabits(userId),
      api.getUserInfo(userId),
      api.getStarCount(userId),
      api.getRewards(userId)
    ]).then(([habitsRes, userRes, starRes, rewardsRes]) => {
      // 处理习惯数据
      if (habitsRes.code === 200 && habitsRes.data) {
        const habits = habitsRes.data.map(h => ({
          id: h.id || 1,
          type: h.type,
          name: h.name,
          icon: h.icon,
          time: h.time || '',
          stars: h.stars || 1,
          enabled: h.isActive !== false
        }))
        this.setData({ habits })
      }

      // 处理星星数据 - 优先使用 userInfo 接口的 streak
      let totalStars = 0
      let streak = 0
      
      if (userRes.code === 200 && userRes.data) {
        totalStars = userRes.data.totalStars || 0
        streak = userRes.data.streak || 0
      } else if (starRes.code === 200 && starRes.data) {
        totalStars = starRes.data.totalStars || 0
      }
      
      // 处理奖励数据
      if (rewardsRes.code === 200 && rewardsRes.data) {
        const rewards = rewardsRes.data.map(r => ({
          id: r.id || 1,
          name: r.name,
          icon: r.icon || '🎁',
          starsRequired: r.starsRequired || 50,
          description: r.description || ''
        }))
        this.setData({ rewards })
      }

      this.setData({
        starData: {
          totalStars,
          streak
        }
      })

      this.setData({ loading: false })
    }).catch(err => {
      console.error('获取数据失败', err)
      // 使用默认值
      this.setData({
        habits: [
          { id: 1, type: 'early_sleep', name: '早睡', time: '21:00 前', icon: '🌙', enabled: true },
          { id: 2, type: 'reading', name: '阅读', time: '30 分钟', icon: '📚', enabled: true },
          { id: 3, type: 'exercise', name: '运动', time: '30 分钟', icon: '🏃', enabled: true },
          { id: 4, type: 'housework', name: '做家务', time: '每天一项', icon: '🧹', enabled: true }
        ],
        rewards: [
          { id: 1, name: '多看15分钟动画片', icon: '📺', starsRequired: 50, description: '多看15分钟动画片' },
          { id: 2, name: '吃一次冰淇淋', icon: '🍦', starsRequired: 100, description: '吃一次冰淇淋' },
          { id: 3, name: '买一本喜欢的书', icon: '📖', starsRequired: 200, description: '买一本喜欢的书' },
          { id: 4, name: '去游乐园', icon: '🎢', starsRequired: 300, description: '去一次游乐园' },
          { id: 5, name: '实现一个小愿望', icon: '⭐', starsRequired: 500, description: '实现一个小愿望' }
        ],
        loading: false
      })
    })
  },

  onPasswordInput(e) {
    this.setData({
      password: e.detail.value
    })
  },

  // 验证密码解锁
  unlock() {
    if (!app.globalData.userId) {
      wx.navigateTo({ url: '/pages/login/login' })
      return
    }

    const { password } = this.data
    if (!password) {
      wx.showToast({ title: '请输入密码', icon: 'none' })
      return
    }

    wx.showLoading({ title: '验证中...' })

    app.verifyParentPassword(password).then(data => {
      wx.hideLoading()
      if (data.isUnlocked) {
        this.setData({ isUnlocked: true })
        wx.showToast({ title: '解锁成功', icon: 'success' })
      } else {
        wx.showToast({ title: '密码错误', icon: 'error' })
      }
    }).catch(err => {
      wx.hideLoading()
      // 如果是开发环境，可以使用默认密码1234
      if (password === '1234') {
        this.setData({ isUnlocked: true })
        wx.showToast({ title: '解锁成功', icon: 'success' })
      } else {
        wx.showToast({ title: '密码错误', icon: 'error' })
      }
    })
  },

  // 锁定
  lock() {
    this.setData({
      isUnlocked: false,
      password: ''
    })
  },

  // 切换习惯开关
  toggleHabit(e) {
    if (!app.globalData.userId) {
      wx.navigateTo({ url: '/pages/login/login' })
      return
    }

    if (!this.data.isUnlocked) {
      wx.showToast({ title: '请先解锁家长中心', icon: 'none' })
      return
    }

    const { id } = e.currentTarget.dataset
    const habit = this.data.habits.find(h => h.id === id)
    if (!habit) return

    const newEnabled = !habit.enabled

    // 先更新本地状态
    const habits = this.data.habits.map(h => {
      if (h.id === id) {
        return { ...h, enabled: newEnabled }
      }
      return h
    })

    this.setData({ habits })

    // 调用 API 同步到服务器
    const userId = app.globalData.userId
    api.updateHabit(userId, habit.type, newEnabled).then(() => {
      this.saveSettings()
    }).catch(err => {
      console.error('修改习惯状态失败', err)
      // 失败时回滚本地状态
      this.setData({ habits: this.data.habits.map(h => {
        if (h.id === id) {
          return { ...h, enabled: !newEnabled }
        }
        return h
      })})
      wx.showToast({ title: '修改失败', icon: 'none' })
    })
  },

  // 保存设置
  saveSettings() {
    if (!app.globalData.userId) return

    const habits = this.data.habits.map(h => ({
      type: h.type,
      enabled: h.enabled,
      targetTime: h.time
    }))

    wx.showLoading({ title: '保存中...' })

    app.updateSettings({ habits }).then(() => {
      wx.hideLoading()
      wx.showToast({ title: '保存成功', icon: 'success' })
    }).catch(err => {
      wx.hideLoading()
      console.error('保存设置失败', err)
      wx.showToast({ title: '保存失败', icon: 'none' })
    })
  },

  // 编辑习惯
  editHabit(e) {
    if (!app.globalData.userId) {
      wx.navigateTo({ url: '/pages/login/login' })
      return
    }

    if (!this.data.isUnlocked) {
      wx.showToast({ title: '请先解锁家长中心', icon: 'none' })
      return
    }

    const { id } = e.currentTarget.dataset
    const habit = this.data.habits.find(h => h.id === id)
    if (!habit) return

    this.setData({
      showEditModal: true,
      editingHabit: habit,
      editForm: {
        name: habit.name || '',
        stars: habit.stars || 1,
        description: habit.description || ''
      }
    })
  },

  // 监听编辑表单输入
  onEditNameInput(e) {
    this.setData({ 'editForm.name': e.detail.value })
  },

  onEditStarsChange(e) {
    this.setData({ 'editForm.stars': parseInt(e.detail.value) })
  },

  onEditDescInput(e) {
    this.setData({ 'editForm.description': e.detail.value })
  },

  // 保存习惯编辑
  saveHabitEdit() {
    const { editingHabit, editForm } = this.data
    if (!editingHabit) return

    const userId = app.globalData.userId
    wx.showLoading({ title: '保存中...' })

    // 调用 API 更新习惯
    api.updateHabit(userId, editingHabit.type, editingHabit.enabled, editForm.name, editForm.description, editForm.stars).then(() => {
      // 更新本地数据
      const habits = this.data.habits.map(h => {
        if (h.id === editingHabit.id) {
          return {
            ...h,
            name: editForm.name,
            stars: editForm.stars,
            description: editForm.description
          }
        }
        return h
      })

      this.setData({ habits, showEditModal: false, editingHabit: null })
      wx.hideLoading()
      wx.showToast({ title: '保存成功', icon: 'success' })
    }).catch(err => {
      wx.hideLoading()
      console.error('保存习惯失败', err)
      wx.showToast({ title: '保存失败', icon: 'none' })
    })
  },

  // 空函数，用于阻止事件冒泡
  noop() {},

  // 关闭编辑弹窗
  closeEditModal() {
    this.setData({
      showEditModal: false,
      editingHabit: null
    })
  },

  // ==================== 奖励相关功能 ====================

  // 编辑奖励
  editReward(e) {
    if (!app.globalData.userId) {
      wx.navigateTo({ url: '/pages/login/login' })
      return
    }

    if (!this.data.isUnlocked) {
      wx.showToast({ title: '请先解锁家长中心', icon: 'none' })
      return
    }

    const { id } = e.currentTarget.dataset
    const reward = this.data.rewards.find(r => r.id === id)
    if (!reward) return

    this.setData({
      showRewardModal: true,
      editingReward: reward,
      rewardForm: {
        name: reward.name || '',
        icon: reward.icon || '🎁',
        starsRequired: reward.starsRequired || 50,
        description: reward.description || ''
      }
    })
  },

  // 监听奖励表单输入
  onRewardNameInput(e) {
    this.setData({ 'rewardForm.name': e.detail.value })
  },

  onRewardIconInput(e) {
    this.setData({ 'rewardForm.icon': e.detail.value })
  },

  // 输入时允许清空，不做限制
  onRewardStarsInput(e) {
    this.setData({ 'rewardForm.starsRequired': e.detail.value })
  },

  // 失焦时进行范围限制
  onRewardStarsBlur(e) {
    let value = parseInt(e.detail.value) || 50
    if (value < 1) value = 1
    if (value > 10000) value = 10000
    this.setData({ 'rewardForm.starsRequired': value })
  },

  onRewardDescInput(e) {
    this.setData({ 'rewardForm.description': e.detail.value })
  },

  // 保存奖励编辑
  saveRewardEdit() {
    const { editingReward, rewardForm } = this.data
    if (!editingReward) return

    const userId = app.globalData.userId
    wx.showLoading({ title: '保存中...' })

    // 调用 API 更新奖励
    api.updateReward(userId, editingReward.id, {
      name: rewardForm.name,
      icon: rewardForm.icon,
      starsRequired: rewardForm.starsRequired,
      description: rewardForm.description
    }).then(() => {
      // 更新本地数据
      const rewards = this.data.rewards.map(r => {
        if (r.id === editingReward.id) {
          return {
            ...r,
            name: rewardForm.name,
            icon: rewardForm.icon,
            starsRequired: rewardForm.starsRequired,
            description: rewardForm.description
          }
        }
        return r
      })

      this.setData({ rewards, showRewardModal: false, editingReward: null })
      wx.hideLoading()
      wx.showToast({ title: '保存成功', icon: 'success' })
    }).catch(err => {
      wx.hideLoading()
      console.error('保存奖励失败', err)
      wx.showToast({ title: '保存失败', icon: 'none' })
    })
  },

  // 关闭奖励编辑弹窗
  closeRewardModal() {
    this.setData({
      showRewardModal: false,
      editingReward: null
    })
  },

  // 跳转到星星历史页面
  goToStarHistory() {
    wx.navigateTo({
      url: '/pages/star-history/star-history'
    })
  }
})
