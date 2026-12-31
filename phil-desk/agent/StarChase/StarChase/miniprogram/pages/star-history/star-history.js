const { getStarHistory } = require('../../utils/apis/index.js')

Page({
  data: {
    records: [],
    userId: null,
    total: 0,
    limit: 20,
    offset: 0,
    loading: false,
    currentType: '', // 当前筛选类型，空字符串表示全部
    currentFilterName: '全部', // 当前筛选名称
    filterItems: [
      { key: '', name: '全部' },
      { key: 'checkin', name: '打卡' },
      { key: 'adjust', name: '调整' },
      { key: 'bonus', name: '奖励' },
      { key: 'deduct', name: '扣除' }
    ]
  },

  onLoad() {
    const userId = wx.getStorageSync('userId')
    if (userId) {
      this.setData({ userId })
      this.fetchStarHistory()
    } else {
      wx.showToast({
        title: '请先登录',
        icon: 'none'
      })
    }
  },

  // picker 选择筛选类型
  onFilterChange(e) {
    const index = e.detail.value
    const filterItem = this.data.filterItems[index]
    const type = filterItem ? filterItem.key : ''
    const name = filterItem ? filterItem.name : '全部'
    
    this.setData({
      currentType: type,
      currentFilterName: name,
      offset: 0 // 重置偏移量
    })
    this.fetchStarHistory()
  },

  fetchStarHistory() {
    const { userId, limit, offset, currentType } = this.data
    this.setData({ loading: true })
    
    // 只有当 type 不为空时才传递
    const typeParam = currentType || undefined
    
    getStarHistory(userId, limit, offset, typeParam).then(res => {
      if (res.code === 200 && res.data) {
        const records = (res.data.records || []).map(item => ({
          id: item.id,
          type: item.amount > 0 ? 'add' : 'subtract',
          title: this.getChangeTypeTitle(item.changeType),
          description: item.remark || this.getChangeTypeDesc(item.changeType),
          stars: Math.abs(item.amount),
          time: item.changeTime ? this.formatTime(item.changeTime) : '',
          changeType: item.changeType,
          balance: item.balance,
          checkinDetail: item.checkinDetail
        }))
        this.setData({
          records,
          total: res.data.total || 0
        })
      }
    }).catch(err => {
      console.error('获取星星历史失败', err)
      wx.showToast({
        title: '获取记录失败',
        icon: 'none'
      })
    }).finally(() => {
      this.setData({ loading: false })
    })
  },

  getChangeTypeTitle(changeType) {
    const titles = {
      checkin: '打卡获得',
      adjust: '手动调整',
      bonus: '奖励',
      deduct: '扣除'
    }
    return titles[changeType] || '星星变动'
  },

  getChangeTypeDesc(changeType) {
    const descs = {
      checkin: '每日打卡奖励',
      adjust: '管理员调整',
      bonus: '表现优秀奖励',
      deduct: '违规扣除'
    }
    return descs[changeType] || ''
  },

  formatTime(timeStr) {
    if (!timeStr) return ''
    const date = new Date(timeStr)
    const year = date.getFullYear()
    const month = String(date.getMonth() + 1).padStart(2, '0')
    const day = String(date.getDate()).padStart(2, '0')
    const hour = String(date.getHours()).padStart(2, '0')
    const minute = String(date.getMinutes()).padStart(2, '0')
    return `${year}-${month}-${day} ${hour}:${minute}`
  }
})