// 星星仓库页面
const app = getApp()
const api = require('../../utils/apis/index.js')

Page({
  data: {
    totalStars: 0,
    aiAchievements: [],
    basicAchievements: [],
    rewards: [],
    loading: true,
    // 星星编辑弹框
    showStarEditDialog: false,
    editStarAmount: '',
    editStarRemark: '',
    adjustedStarAmount: 0
  },

  onLoad() {
    this.loadData()
  },

  onShow() {
    this.loadData()
  },

  loadData() {
    this.setData({ loading: true })

    // 优先使用本地数据
    this.setData({
      totalStars: app.globalData.userInfo ? app.globalData.userInfo.totalStars || 0 : 0
    })

    if (app.globalData.userId) {
      this.loadDataFromServer()
    } else {
      // 未登录时显示模拟数据
      this.setData({
        basicAchievements: [
          { id: 'badge_early_sleep', icon: '🌙', title: '早睡小达人', description: '连续7天早睡', unlocked: false, type: 'basic' },
          { id: 'badge_reading', icon: '📚', title: '阅读之星', description: '累计阅读10小时', unlocked: false, type: 'basic' },
          { id: 'badge_exercise', icon: '🏃', title: '运动健将', description: '累计运动5小时', unlocked: false, type: 'basic' },
          { id: 'badge_housework', icon: '🧹', title: '家务小帮手', description: '完成20次家务', unlocked: false, type: 'basic' }
        ],
        aiAchievements: [
          { id: 'badge_ai_friend', icon: '🤖', title: 'StarBot好朋友', description: '与StarBot对话100次', unlocked: false, type: 'ai' },
          { id: 'badge_ai_target', icon: '🎯', title: '目标达成者', description: '完成AI推荐的月度目标', unlocked: false, type: 'ai' }
        ],
        rewards: [
          { id: 1, name: '看动画片 30 分钟', icon: '📺', starsRequired: 100 },
          { id: 2, name: '买小玩具', icon: '🎁', starsRequired: 200 },
          { id: 3, name: '去游乐园', icon: '🎢', starsRequired: 300 }
        ]
      })
    }
    

    this.setData({ loading: false })
  },

  // 从服务器加载数据
  loadDataFromServer() {
    const userId = app.globalData.userId

    // 获取星星数
    api.getStarCount(userId).then(res => {
      const data = res.data
      this.setData({
        totalStars: data.totalStars || 0
      })
      app.globalData.userInfo.totalStars = data.totalStars || 0
    }).catch(err => {
      console.error('获取星星数失败', err)
    })

    // 获取成就列表
    api.getAchievements(userId).then(res => {
      const achievements = (res.data || []).map(item => ({
        id: item.id,
        icon: item.icon || '⭐',
        title: item.name,
        description: item.description,
        unlocked: item.achieved,
        earnedAt: item.achieved_at,
        starsEarned: item.stars_earned || 0,
        type: item.type
      }))
      
      // 根据成就类型分类
      this.setData({
        basicAchievements: achievements.filter(b => b.type === 'basic'),
        aiAchievements: achievements.filter(b => b.type === 'ai')
      })
    }).catch(err => {
      console.error('获取成就失败', err)
    })

    // 获取奖励列表
    api.getRewards(userId).then(res => {
      if (res.data) {
        this.setData({
          rewards: res.data
        })
      }
    }).catch(err => {
      console.error('获取奖励列表失败', err)
    })
  },

  // 显示星星编辑弹框
  showStarEditDialog() {
    if (!app.globalData.userId) {
      wx.navigateTo({
        url: '/pages/login/login'
      })
      return
    }

    this.setData({
      showStarEditDialog: true,
      editStarAmount: '',
      editStarRemark: ''
    })
  },

  // 隐藏星星编辑弹框
  hideStarEditDialog() {
    this.setData({
      showStarEditDialog: false,
      editStarAmount: '',
      editStarRemark: '',
      adjustedStarAmount: 0
    })
  },

  // 星星数量输入变化
  onStarAmountChange(e) {
    let value = e.detail.value
    // 只允许输入数字和负号，且负号只能在开头
    value = value.replace(/[^\d-]/g, '') // 移除非数字和非负号
    value = value.replace(/(?!^)-/g, '') // 移除不在开头的负号
    
    const amount = Number(value || 0)
    const { totalStars } = this.data
    this.setData({
      editStarAmount: value,
      adjustedStarAmount: totalStars + amount
    })
  },

  // 星星备注输入变化
  onStarRemarkChange(e) {
    this.setData({
      editStarRemark: e.detail.value
    })
  },

  // 确认星星编辑
  confirmStarEdit() {
    const { editStarAmount, editStarRemark, totalStars } = this.data
    const amount = parseInt(editStarAmount)

    if (isNaN(amount) || amount === 0) {
      wx.showToast({
        title: '请输入有效数字',
        icon: 'none'
      })
      return
    }

    // 检查减少时星星是否足够
    if (amount < 0 && totalStars + amount < 0) {
      wx.showToast({
        title: '星星数不足',
        icon: 'none'
      })
      return
    }

    const userId = app.globalData.userId
    if (!userId) {
      wx.showToast({
        title: '请先登录',
        icon: 'none'
      })
      return
    }

    wx.showLoading({ title: '提交中...' })

    api.adjustStar(userId, amount, editStarRemark).then(res => {
      wx.hideLoading()
      if (res.code === 200) {
        const newTotalStars = res.data.currentStars
        this.setData({
          totalStars: newTotalStars,
          showStarEditDialog: false,
          editStarAmount: '',
          editStarRemark: '',
          adjustedStarAmount: 0
        })
        app.globalData.userInfo.totalStars = newTotalStars
        wx.showToast({
          title: '修改成功',
          icon: 'success'
        })
      } else {
        wx.showToast({
          title: res.message || '修改失败',
          icon: 'none'
        })
      }
    }).catch(err => {
      wx.hideLoading()
      console.error('调整星星失败', err)
      wx.showToast({
        title: '网络错误',
        icon: 'none'
      })
    })
  },

  // 处理兑换奖励
  handleExchange(e) {
    const item = e.currentTarget.dataset.item
    const { totalStars } = this.data
    const userId = app.globalData.userId

    if (!userId) {
      wx.navigateTo({
        url: '/pages/login/login'
      })
      return
    }

    if (totalStars < item.starsRequired) {
      wx.showToast({
        title: '星星数不足',
        icon: 'none'
      })
      return
    }

    wx.showModal({
      title: '确认兑换',
      content: `确定要使用 ${item.starsRequired} 颗星星兑换「${item.name}」吗？`,
      success: (res) => {
        if (res.confirm) {
          this.exchangeReward(userId, item.id, item.name, item.starsRequired)
        }
      }
    })
  },

  // 执行兑换奖励
  exchangeReward(userId, rewardId, rewardName, starsRequired) {
    wx.showLoading({ title: '兑换中...' })

    api.exchangeReward(userId, rewardId).then(res => {
      wx.hideLoading()
      if (res.code === 200) {
        const newTotalStars = res.data.currentStars
        this.setData({
          totalStars: newTotalStars
        })
        app.globalData.userInfo.totalStars = newTotalStars
        
        wx.showModal({
          title: '兑换成功',
          content: `成功兑换「${rewardName}」，消耗了 ${starsRequired} 颗星星`,
          showCancel: false,
          confirmText: '好的'
        })
      } else {
        wx.showToast({
          title: res.message || '兑换失败',
          icon: 'none'
        })
      }
    }).catch(err => {
      wx.hideLoading()
      console.error('兑换奖励失败', err)
      wx.showToast({
        title: '网络错误',
        icon: 'none'
      })
    })
  }
})
