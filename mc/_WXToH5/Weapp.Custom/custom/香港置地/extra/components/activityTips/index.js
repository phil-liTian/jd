import commonBehavior from '../commonBehavior'
import { getCouponByType } from '../../apis/coupon'

Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
    },
  },
  observers: {
    isLogin (value) {
      if (value) {
        this.setShow()
      }
    },
  },

  data: {
    ...(function () {
      const { statusBarHeight } = getApp().globalData
      return {
        navigationBarHeight: statusBarHeight + 44,
      }
    })(),
  },

  methods: {
    setShow () {
      getCouponByType({
        PageSize: 50,
        ReceiveTimeSort: 2,
        SearchType: 1,
        CouponTypeList: [7],
      }).then(res => {
        if (res.m !== 1) {
          return
        }
        const dayAfter7 = new Date().setDate(new Date().getDate() + 7) 
        const list = res.d?.filter(n => new Date(n.EnableTime?.replace(/-/g, '/')) <= dayAfter7 )
        this.setData({
          show: list?.length > 0,
        })
        

      })
    },
  },
})
