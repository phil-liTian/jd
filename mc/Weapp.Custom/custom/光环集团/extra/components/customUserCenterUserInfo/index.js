import { getUserAndMallCard } from '../../apis/user/index'
import { getUserTagList } from '../../apis/user'
import baseBehavior from '../../../utils/behavior/baseBehavior.js'
import common from '../../../utils/common.js'
import { getAboutToExpireCoupon } from '../../apis/coupon.js'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'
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
      observer: function (newVal) {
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
    this.getConfig()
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
    getConfig () {
      getDataByTemplate('userCenterConfig', 'userCardConfig', ['bg', 'qrCodeIcon', 'avatar', 'pointBg', 'couponBg', 'cardPhoto', 'pointBtn', 'couponBtn']).then(res => { 
        const { bg, qrCodeIcon, avatar, pointBg, couponBg, cardPhoto, pointBtn, couponBtn } = res?.list?.[0] || {}
        console.log(res)
        this.setData({
          photoConfig: {
            bg: common.formatImgUrl(bg, null, null, 1, 100, '_raw'),
            qrCodeIcon: common.formatImgUrl(qrCodeIcon, null, null, 1, 100, '_raw'),
            avatar: common.formatImgUrl(avatar,null, null, 1, 100, '_raw'),
            pointBg: common.formatImgUrl(pointBg,null, null, 1, 100, '_raw'),
            couponBg: common.formatImgUrl(couponBg,null, null, 1, 100, '_raw'),
            cardPhoto: common.formatImgUrl(cardPhoto,null, null, 1, 100, '_raw'),
            pointBtn: common.formatImgUrl(pointBtn, null, null, 1, 100, '_raw'),
            couponBtn: common.formatImgUrl(couponBtn, null, null, 1, 100, '_raw'),
          },
        })
      })
    },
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
    getUserTagList () {
      const {mallId} = getApp().globalData
      getUserTagList({group: false}).then(res => {
        if (res.m === 1 && res.d && res.d.data && res.d.data.length > 0) {
          let tagItem = null
          if (mallId === 12910) { // 重庆光环
            tagItem = res.d.data.find(item => item.tag_name === '重庆光环')
          } else if (mallId === 12911) { // 渝北光环花园城
            tagItem = res.d.data.find(item => item.tag_name === '渝北光环花园城')
          } else if (mallId === 12893) { // 启元光里
            tagItem = res.d.data.find(item => item.tag_name === '启元光里')
          }
          this.setData({
            tagItem,
          })
        }
      })
    },
    getUserAndMallCard () {
      if(!common.isLogin()) {
        return
      }
      this.getAboutToExpireCoupon()
      this.getUserTagList()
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
      common.invokeAPI(`${getApp().globalData.domain}api/user/Coupon/GetMyCouponCount`, postData, {
        successCallback: (res) => {
          if (res?.d) {
            this.setData({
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
