// 券item组件
import commonBehavior from '../../../../extra/components/commonBehavior'
const CUtil = require('../../utils/CUtil.js')
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    // 券数据
    coupon: {
      type: Object,
      value: {
        
      },
    },
    useState: {
      type: Number,
    },
    // 主题
    theme: {
      type: String,
      value: 'default',
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    href: `${CUtil.mDomain}/${getApp().globalData.mallId}/MyCoupon/Details?couponID=`,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    // 使用券
    onUseCoupon () {
      this.triggerEvent('usecoupon', {
        coupon: this.data.coupon,
      })
    },
  },
})