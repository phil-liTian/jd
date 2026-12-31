import {getMall} from '../../apis/home'
import  commonBehavior from  '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  data: {
    ...(function () {
      const { mallId, domain} = getApp().globalData
      const {top,height} = wx.getMenuButtonBoundingClientRect()
      return {
        height,
        floatTop: `calc(${top + height / 2}px - 32rpx)`,
        chooseMallUrl: `${domain}a/home/${mallId}/chooseMall/index`,
      }
    })(),
  },
  ready () {
    this.getMall()
  },
  methods: {
    getMall () {
      const {  mallId } = getApp().globalData
      getMall({
        ID: mallId,
      }).then(res => {
        this.setData({
          mallInfo: res.d,
        })
      })
    },
  },
})
