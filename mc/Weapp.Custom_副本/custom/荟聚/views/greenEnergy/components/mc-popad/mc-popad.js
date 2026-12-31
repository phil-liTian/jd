import commonBehaviors from '../../../../extra/components/commonBehavior'
import common from '../../../../utils/common'
Component({
  behaviors: [commonBehaviors],
  properties: {
    list: {
      type: Array,
    },
  },
  data: {
    isShowAd: false,
  },
  observers: {
    list (value) {
      if (!value?.length) {
        return
      }
      const date = common.dateFormat(new Date(), 'yyyy-MM-dd')
      if (wx.getStorageSync('greenEnergyAdModal') === date) {
        return
      } else {
        wx.setStorageSync('greenEnergyAdModal', date)
        this.setData({
          isShowAd: true,
        })
      }
    },
  },
  methods: {
    stopPageScroll () {
      return
    },
    maskADClose () {
      this.setData({
        isShowAd: false,
      })
    },

    handleSwiper (e) {
      this.setData({
        crrentIndex: e.detail.current,
      })
    },
  },
})