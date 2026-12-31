import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { getUserAndMallCard, getMallExtentionConfig } from '../../../extra/apis/common'
import { getMyCouponCount, getWinCountByUserID } from '../../apis/user'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    hasGetLoginStatus: {
      type: Boolean,
      value: false,
      observer (value) {
        if (!value) {
          return
        }
        const isLogin = common.isLogin()
        this.setData({
          isLogin: common.isLogin(),
        })
        if (isLogin) {
          this.getUserAndMallCard()
          this.getMyCouponCount()
          this.getWinCountByUserID()
        }
      },
    },
    urlJson: {
      type: Object,
      value: false,
    },
  },
  data: {
    jifen: getApp().globalData.jifen,
    userInfo: {
      Bonus: '-',
    },
  },
  ready () {
    const { domain, mallId } = getApp().globalData
    this.setData({
      userCenterUrl: `${domain}a/user/${mallId}/center`,
      quanUrl: `${domain}a/coupon/${mallId}`,
      pointUrl: `${domain}a/user/${mallId}/point/list`,
      memberUrl: `${domain}a/user/${mallId}/Right/Privilege`,
      medalUrl: `${domain}a/home/${mallId}/general/businessCircle`,
    })
    this.getUserRightConfig()
  },
  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    getUserRightConfig () {
      getMallExtentionConfig({
        ConfigKey: 'RHCJ_HOME_UserRight',
      }).then(res => {
        if (res.d) {
          this.setData({
            userRightUrl: res.d.ConfigValue,
          })
        }
      })
    },
    gotoUserInfo () {
      const { homePageUrl } = getApp().globalData
      if (common.isLogin()) {
        common.goRoutePage(`${this.properties.urlJson.userinfoUrl}?redirectUrl=${encodeURIComponent(homePageUrl)}`)
      } else {
        common.goAuthPage(homePageUrl)
      }
    },
    getUserAndMallCard () {
      getUserAndMallCard().then(res => {
        if (!res.d) {
          return
        }
        const d = res.d || {}
        this.setData({
          userInfo: {
            ...d,
            Bonus: d.Bonus === 0 ? 0 : d.Bonus || '-',
          },
        })
      })
    },
    /* 获取券包数量 */
    getMyCouponCount () {
      getMyCouponCount({
        SearchType: 1,
      }).then(res => {
        if (res.m !== 1) {
          return
        }
        this.setData({
          couponCount: String(res.d),
        })
      })
    },
    getWinCountByUserID () {
      getWinCountByUserID().then(res => {
        if (res.m !== 1) {
          return
        }
        this.setData({
          medalCount: String(res.d),
        })
      })
    },
  },
})
