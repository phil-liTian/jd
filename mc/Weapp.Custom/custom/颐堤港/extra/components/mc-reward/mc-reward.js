const common = require('../../../utils/common.js')
import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    taskList: {
      type: Array,
      value: [],
    },
  },
  data: {
    rewardList: [],
  },
  lifetimes: {
    ready() {},
  },
  pageLifetimes: {},
  methods: {
    checkReward(e) {
    

      const { type } = e.currentTarget.dataset
      console.log('type', type)
      const quanListUrl = `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`
      const pointsUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`
      const incentiveUrl = `${getApp().globalData.domain}a/incentive/${getApp().globalData.mallId}`
      const tuanUrl = `${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/tuan/index`

      switch (type) {
        case 1: //券
          common.goRoutePage(quanListUrl)
          break
        case 2: //积分
          common.goRoutePage(pointsUrl)
          break
        case 3: //抽奖
          break
        case 4: //满赠
          common.goRoutePage(incentiveUrl)
          break
        case 5: //团购
          common.goRoutePage(tuanUrl)
          break
      }
    },
   
  },
})
