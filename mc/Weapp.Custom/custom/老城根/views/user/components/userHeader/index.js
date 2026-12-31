import commonBehavior from '../../../../extra/components/commonBehavior'
import {getUserAndMallCard2} from '../../../../extra/apis/common'
import {getMyCouponCount} from '../../../../extra/apis/coupon'
import common from '../../../../utils/common'
import {getPageUrl} from '../../../../extra/extraUtils/extraUtils'
import getDataByTemplate from '../../../../extra/extraUtils/getDataByTemplate2'
Component({
  behaviors: [commonBehavior],
  properties: {

    isLogin: {
      type: Boolean,
    },
  },
  observers: {
    isLogin (value) {
      if(value) {
        this.getUserAndMallCard()
        this.getMyCouponCount()
      }
    },
  },
  data: {
    couponCount: 0,
    ...getPageUrl([
      {pre:'user', name: 'info', next: 'info'},
      {pre:'user', name: 'pointList', next: 'Point/List'},
      {pre:'coupon', next: '', name: 'couponList'},
    ]),
    ...(function (){
      const {statusBarHeight} = getApp().globalData
      return {
        navigationBarHeight: statusBarHeight + 44,
      }
    }()),
  },
  ready (){
    this.getConfig()
  },
  methods: {
    getConfig () {
      getDataByTemplate('lcgUserCenterConfig', 'levelRemindConfig', []).then(res => {
        if(res.show) {
          this.setData({
            levelRemindConfig: res.list[0]?.url,
            levelRemindName: res.list[0]?.name,
          })
        }
      })
    },
    /* 获取券包数量 */
    getMyCouponCount () {
      getMyCouponCount({ SearchType: 1 }).then(res => {
        if (res.m !== 1) {
          return
        }
        this.setData({
          couponCount: res.d,
        })
      })
    },
    goAuthPage () {
      common.goAuthPage(this.pageUrl)
    },
    getUserAndMallCard (){
      getUserAndMallCard2().then(res => {
        if(res.m !== 1) {
          return
        }
        this.setData({
          userInfo: res.d,
        })
      })
    },
  },
})
