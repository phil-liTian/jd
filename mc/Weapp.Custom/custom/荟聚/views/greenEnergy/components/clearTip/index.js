import { getClearTip } from '../../apis/index'

// 本地缓存 key:记录最后被手动关闭的提示文案
const CLOSED_TIP_KEY = 'greenEnergy_clearTip_lastClosedText'

Component({
  options: {
    addGlobalClass: true,
  },
  data: {
    showTip: false,
    tipText: '',
    // 本次会话内是否已被手动关闭
    closed: false,
  },
  lifetimes: {
    attached () {
      this._getClearTip()
    },
  },
  methods: {
    _getClearTip () {
   
      getClearTip().then(res => {
        if (res.bizCode !== 1 || !res.data) return
        const { showTip, preClearEnergy, clearDate } = res.data
        // 根据字段拼接提示文案:您的绿色能量XX将于YYYY年MM月DD日 0:00:00到期,请尽快使用
        const dateParts = (clearDate || '').split('-')
        const formattedDate = dateParts.length === 3
          ? `${dateParts[0]}年${dateParts[1]}月${dateParts[2]}日`
          : clearDate || ''
        const text = preClearEnergy != null && formattedDate
          ? `您的绿色能量${preClearEnergy}将于${formattedDate} 0:00:00到期,请尽快使用`
          : ''
        // 本地已关闭过同一条提示文案,则不再显示
        const closedText = wx.getStorageSync(CLOSED_TIP_KEY) || ''
        this.setData({
          showTip: !!showTip,
          tipText: text,
          closed: !!text && closedText === text,
        })
      }).catch(console.log)
    },
    // 点击「去使用」,跳转礼品兑换
    onUse () {
      this.triggerEvent('use')
    },
    // 关闭提示
    onClose () {
      // 记住本次关闭的提示文案,后续不再重复展示同一条
      if (this.data.tipText) {
        wx.setStorageSync(CLOSED_TIP_KEY, this.data.tipText)
      }
      this.setData({ closed: true })
    },
  },
})
