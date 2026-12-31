import commonBehavior from '../../../../extra/components/commonBehavior'
import { getUserAndMallCard2 } from '../../../../extra/apis/common'

Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
      observer (value) {
        if (value) {
          // this.getUserAndMallCard()
        }
      },
    },
  },

  data: {
   
    ...(function () {
      const { domain, mallId } = getApp().globalData
      return {
        cardQrCodeUrl: `${domain}a/custom/${mallId}/cardQrCode`,
      }
    })(),
  },
  methods: {
    getUserAndMallCard () {
      getUserAndMallCard2({ noShowLoading: true }).then(res => {
        if (res.d) {
          const userInfo = res.d
          this.setData({
            userInfo: userInfo,
          })
        }
      })
    },
  },
})
