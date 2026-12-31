import commonBehavior from '../../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    right: {
      type: Object,
      value: {},
    },
    selectedCardLevelBg: {
      type: String,
      value: '',
    },
    // 卡级主题: silver | gold | platinum | blackGold
    cardLevel: {
      type: String,
      value: 'gold',
    },
  },

  methods: {
    onCouponTap (e) {
      const { promotionId } = e.currentTarget.dataset
      // 优先跳转具体券的优惠详情，否则回退到权益整体的 redirectUrl
      const redirectUrl = promotionId
        ? `a/hui/${getApp().globalData.mallId}/promotion/detail?id=${promotionId}`
        : this.data.right.redirectUrl
      this.triggerEvent('righttap', { redirectUrl })
    },

    onMoreTap () {
      // 「全部」更多跳转：优先使用后台配置的 redirectUrl，否则回退到优惠领券列表页
      const right = this.data.right
      const mallId = getApp().globalData.mallId
      const redirectUrl = right.redirectUrl
        || `a/hui/${mallId}/promotion/list?t=2`
      this.triggerEvent('righttap', { redirectUrl })
    },
  },
})
