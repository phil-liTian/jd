const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

// 会员码、订阅消息与埋点转发给页面；升级数据复用标准版升级攻略接口。
const pageActions = ['tapProxy', 'getMallCard', 'giftDel', 'giftMemerberDel', 'refresh', 'reOpenCard']
const methods = {}

pageActions.forEach(action => {
  methods[action] = function (event) {
    const pages = getCurrentPages()
    const page = pages[pages.length - 1]
    if (page && typeof page[action] === 'function') {
      page[action](event)
    }
  }
})

methods.loadGrowth = function () {
  if (!this._attached) return
  const info = this.data.config && this.data.config.UserInfo
  if (!common.isLogin() || !info || Number(info.SyncState) !== 2) {
    this._growthRequest = null
    this.setData({ growthGroups: [], upgradeTip: '', growthLoaded: false })
    return
  }
  if (this._growthRequest) return
  const request = {}
  this._growthRequest = request
  // 与标准版升级攻略一致：使用升级条件，而不是可用积分 Bonus。
  common.invokeAPI(`${api.ApiRootUrl_User}User/GetMallCardUpConditionV2`, {
    MallID: getApp().globalData.mallId,
  }, {
    successCallback: res => {
      if (!this._attached || this._growthRequest !== request) return
      this._growthRequest = null
      const condition = res.d
      if (!condition) return
      const formatNumber = value => {
        const parts = String(value).split('.')
        parts[0] = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ',')
        return parts.join('.')
      }
      const present = item => {
        const current = Number(item.CurrentValue)
        const total = Number(item.ConditionNumberValue)
        const valid = Number.isFinite(current) && Number.isFinite(total) && total > 0
        return {
          title: item.ConditionTitle || '',
          current: valid ? formatNumber(item.CurrentValue) : '--',
          total: valid ? formatNumber(item.ConditionNumberValue) : '--',
          percent: valid ? Math.max(0, Math.min(100, current / total * 100)) : 0,
        }
      }
      // 会员卡进度使用接口返回的第一条升级条件。
      const conditions = (condition.GradeConditionList || []).concat(
        ...(condition.GradeConditionListAnd || [])
      )
      const pointCondition = conditions[0]
      const growthGroups = pointCondition ? [{ items: [present(pointCondition)] }] : []
      // 消费提示独立取消费条件，不能把积分差额当作金额。
      const consumeCondition = conditions.find(item => /消费/.test(item.ConditionTitle || ''))
      let upgradeTip = ''
      if (consumeCondition && condition.NextMemberCardName) {
        const current = Number(consumeCondition.CurrentValue)
        const total = Number(consumeCondition.ConditionNumberValue)
        const hasValues = consumeCondition.CurrentValue !== null && consumeCondition.CurrentValue !== undefined &&
          consumeCondition.ConditionNumberValue !== null && consumeCondition.ConditionNumberValue !== undefined
        if (hasValues && Number.isFinite(current) && Number.isFinite(total) && total > 0) {
          // 复用已有会员组件的门槛减当前值、保留两位小数的计算方式。
          const remaining = Math.max(0, Number((total - current).toFixed(2)))
          upgradeTip = `再消费 ${formatNumber(remaining)} 元升级为${condition.NextMemberCardName}`
        }
      }
      this.setData({ growthGroups, upgradeTip, growthLoaded: true })
    },
    errorCallback: res => {
      if (!this._attached || this._growthRequest !== request) return
      this._growthRequest = null
      wx.showToast({ icon: 'none', duration: 2000, title: res.e || res.errMsg })
    },
  })
}

Component({
  properties: {
    config: { type: Object, value: null },
    urlJson: { type: Object, value: {} },
    countdown: { type: String, value: '刷新' },
    giftHide: { type: Boolean, value: false },
    giftMemerberHide: { type: Boolean, value: false },
    ua_page: { type: String, value: '' },
    idx: { type: Number, value: 0 },
  },
  data: {
    growthGroups: [],
    upgradeTip: '',
    growthLoaded: false,
  },
  observers: {
    'config.isLogin, config.UserInfo': function () {
      this.loadGrowth()
    },
  },
  lifetimes: {
    attached () {
      this._attached = true
      this.loadGrowth()
    },
    detached () {
      this._attached = false
      this._growthRequest = null
    },
  },
  pageLifetimes: {
    show () {
      this.loadGrowth()
    },
  },
  methods,
})
