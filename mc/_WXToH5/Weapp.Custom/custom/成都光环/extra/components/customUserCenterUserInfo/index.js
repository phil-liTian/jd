import { getUserAndMallCard } from '../../apis/user/index'
import baseBehavior from '../../../utils/behavior/baseBehavior.js'
import common from '../../../utils/common.js'
import { getAboutToExpireCoupon } from '../../apis/coupon.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    userLogged: {
      type: Boolean,
      value: false,
      observer: 'getUserAndMallCard',
    },
    userName: {
      type: String,
      value: '',
      observer: function (newVal, oldVal) {
        let userInfo = this.data.userInfo
        userInfo.NickName = newVal
        this.setData({
          userInfo,
        })
      },
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    cardConfig: {},
    userInfo: { quanNum: 0 },
    jifenText: getApp().globalData.jifen,
    pointRecordURL: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/point/list`,
    quanListURL: `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`,
    subscribeMessageConfig: [
      {
        msgkey: 503,
        template: null,
      },
    ],
  },
  ready () {
    this.getAboutToExpireCoupon()
  },
  pageLifetimes: {
    show () {
      this.getAboutToExpireCoupon()
    },
  },
  behaviors: [baseBehavior],
  /**
   * 组件的方法列表
   */
  methods: {
    getAboutToExpireCoupon () {
      getAboutToExpireCoupon({
        MinID: 0,
        PageSize: 999,
      }).then(res => {
        if(res.d){
          this.setData({
            aboutToExpireCoupon: res.d.length,
          })
        }
      })
    },
    gotoPage: function (e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
    gotoUserInfo () {
      const { domain, mallId } = getApp().globalData
      const pageUrl = `${domain}a/user/${mallId}/center`
      if (common.isLogin()) {
        common.goRoutePage(`${domain}a/user/${mallId}/Info?redirectUrl=${encodeURIComponent(pageUrl)}`)
      } else {
        common.goAuthPage(pageUrl)
      }
    },
    showQRCodeHandler () {
      this.triggerEvent('showQRCodeHandler')
    },
    getUserAndMallCard () {
      getUserAndMallCard().then(res => {
        if (res.d) {
          const { d } = res
          console.log('111', d)
          d.CardPhoto = common.formatImgUrl(d.CardPhoto, 680, 420, 1, 100, 'jpg')
          this.setData({
            userInfo: d,
            gender: d.Gender ? (+d.Gender === 1 ? '男' : '女') : '',
          })
          this.getMyCouponCount()
          this.triggerEvent('getUserInfo', d)
        }
      })
    },
    // 我的券包，展示可用券数
    getMyCouponCount: function () {
      var postData = {
        MallId: getApp().globalData.mallId,
        SearchType: 1,
      }
      let that = this
      common.invokeAPI(`${getApp().globalData.domain}api/user/Coupon/GetMyCouponCount`, postData, {
        successCallback: function (res) {
          if (res?.d) {
            that.setData({
              ['userInfo.quanNum']: res.d,
            })
          }
        },
        errorCallback: function (res) {
          // that.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    gotoPointList () {
      const { domain, mallId } = getApp().globalData
      common.goRoutePage(`${domain}a/user/${mallId}/point/list`)
    },
    /**
     * @describe: 复制
     * @user: holmes
     * @date: 2022/4/11
     * @params:
     * @return:
     */
    copy (e) {
      const { dataset } = e.currentTarget
      wx.setClipboardData({
        data: dataset.copy,
        showToast: false,
        success: function () {
          common.showToast('复制成功')
        },
      })
    },
    cardConfigChange (e) {
      this.setData({
        cardConfig: e.detail,
      })
    },
    gotoLogin () {
      const { domain, mallId } = getApp().globalData
      let url = `${domain}a/user/${mallId}/center`
      common.goAuthPage(url)
    },

    // 积分查询
    pointList () {
      debugger
      common.goRoutePage(this.data.pointRecordURL)
    },
  },
})
