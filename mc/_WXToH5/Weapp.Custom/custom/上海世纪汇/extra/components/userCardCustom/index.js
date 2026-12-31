import commonBehavior from '../commonBehavior'
import {getUserAndMallCard} from '../../apis/common'
import baseBehavior from '../../../utils/behavior/baseBehavior'
import common from '../../../utils/common'
Component({
  behaviors: [commonBehavior,baseBehavior],
  properties: {
    isLogin: {
      type: Boolean,
      observer: 'init',
    },
  },
  data: {
    // 微信模板消息数据配置
    subscribeMessageConfig: [{
        msgkey: 503,
        template: null,
      },
    ],
    ...(function (){
      const {mallId,domain} = getApp().globalData
      return {
        userCenterUrl: `${domain}a/user/${mallId}/center`,
        pointUrl: `${domain}a/user/${mallId}/Point/List`,
        rightUrl: `${domain}a/user/${mallId}/Right/Privilege`,
        centerUrl: `${domain}a/user/${mallId}/center`,
        obcUrl: `${domain}a/user/${mallId}/obc`,
      }
    }()),
  },
  methods: {
    gotoLogin () {
      common.goAuthPage()
    },
    init () {
      if(!common.isLogin()) {
        this.setData({
          userInfo: {},
          isLocalLogin: false,
        })
        return
      }
      getUserAndMallCard().then(res => {
        if(res.d) {
          this.setData({
            isLocalLogin: true,
            userInfo: res.d,
          })
        }
      })
    },
    openQrCode () {
      this.triggerEvent('openQrCode')
    },
  },
})
