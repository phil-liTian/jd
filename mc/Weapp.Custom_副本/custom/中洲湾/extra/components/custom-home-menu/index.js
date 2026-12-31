import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { getUserAndMallCard } from '../../../extra/apis/common'
import { getMyCouponCount } from '../../apis/user'
import baseBehavior from'../../../utils/behavior/baseBehavior.js'

Component({
  behaviors: [baseBehavior, commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    componentData: {
      type: Object,
    },
    hasGetLoginStatus: {
      type: Boolean,
      value: false,
      observer (value) {
        if (!value) {
          return
        }
        const isLogin = common.isLogin()
        if (isLogin) {
          this.getUserAndMallCard()
          this.getMyCouponCount()
        }
        this.setData({
          isLogin,
        })
      },
    },
  },
  data: {
    userInfo: {},
    couponCount: 0,
    subscribeMessageConfig: [
      {
        msgkey: 503, // key值根据msg.js中的来
        template: null,
      },
    ],
  },
  ready () {
    const { domain, mallId } = getApp().globalData
    this.setData({
      quanUrl: `${domain}a/coupon/${mallId}`,
      pointUrl: `${domain}a/user/${mallId}/point/list`,
    })
  },

  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    gotoLogin () {
      common.goAuthPage()
    },
    getUserAndMallCard () {
      getUserAndMallCard().then(res => {
        if (!res.d) {
          return
        }
        const { domain, mallId } = getApp().globalData
        const d = res.d || {}
        this.setData({
          userInfo: {
            ...d,
            barCodeUrl: `${domain}a/home/${mallId}/service/CreateBarCode?code=${d.CardNo}&w=534&h=112`,
            qrCodeUrl: `${domain}a/home/${mallId}/service/CreateQrCode?code=${d.CardNo}&w=458&h=458`,
          },
        })
      })
    },
    /* 获取券包数量 */
    getMyCouponCount () {
      getMyCouponCount({ SearchType: 1 }).then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          couponCount: res.d,
        })
      })
    },
    openPanel () {
      this.setData({
        showPanel: true,
      })
    },
    closePanel () {
      this.setData({
        showPanel: false,
      })
    },
  },
})
