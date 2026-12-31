const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api')
const { getHomeConfig } = require('../../apis/commonConfig')

import myBehavior from '../commonBehavior.js'
import {thousandSeparator} from '../../extraUtils/extraUtils'

Component({
  behaviors: [myBehavior],
  data: {
    THBonusTomoney: '',
    showPage: false,
    showCode: false,
    // 是否登录
    isLogin: false,
    isopenCard: true,
    CardTitle: '',
    CardNo: '',
    barCodeUrl: '',
    qrCodeUrl: '',
    couponCount: 0,
    pointsToMoney: 0,
    centerUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`,

    counponUrl: `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`,
    pointDetailUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`,
    pointTomoneyUrl: `${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/article/detail?id=16329`,

    rightsUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Privilege`,
    messageListUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Notice/List`,
    // 用户信息
    userInfo: {},
    bgUrl: '',
  },
  lifetimes: {
    ready () {
      const isLogin = common.isLogin()
      this.setData({
        isLogin,
        showPage: true,
      })
      this._loadBgFromConfig()
      if (isLogin) {
        this.getUserInfo()
        this.getMallCard()
        this.getMyCouponCount()
        this.getUnreadMsg()
      }
    },
  },
  methods: {
    // 获取消息中心2.0未读消息
    getUnreadMsg () {
      common.invokeAPI(`${api.ApiRoutUrl_Msg2}notifyMessage/getUnReadMessageCount`, {
        mallId: getApp().globalData.mallId,
      }, {
        successCallback:  (res) => {
          if (res.d) {
            this.setData({
              unReadNoticeCount: res.d.count,
            })
          }
        },
      })
    },
    _loadBgFromConfig () {
      getHomeConfig().then(cfg => {
        this._homeConfig = cfg
        if (!this.data.isLogin && cfg.nologinbg) {
          this.setData({ bgUrl: common.formatImgUrl(cfg.nologinbg) })
        }
        if (this.data.isLogin && this.data.CardLevel !== undefined) {
          this._applyCardBg()
        }
      }).catch(err => {
        console.warn('[mc-home-user] 配置读取失败', err)
      })
    },
    _applyCardBg () {
      const cfg = this._homeConfig
      if (!cfg) return
      const list = cfg.cardbglist
      if (!Array.isArray(list) || list.length === 0) return
      const level = String(this.data.CardLevel)
      const match = list.find(it => String(it.cardlevel) === level)
      const bg = match ? match.bg : list[0].bg
      if (bg) {
        this.setData({ cardBg: common.formatImgUrl(bg, 700, 180, 1, 100, '_raw') })
      }
    },
    goAuth () {
      common.goAuthPage(this.pageUrl)
    },
    hideCode () {
      this.setData({
        showCode: false,
      })
    },
    showqrCode () {
      this.setData({
        showCode: true,
      })
    },
    replaceStr (str) {
      return str.replace(/(.{4})/g, '$1 ')
    },
    getMyCouponCount () {
      var postData = {
        MallId: getApp().globalData.mallId,
        SearchType: 1,
      }
      console.log('postData', postData)
      common.invokeAPI(`${getApp().globalData.domain}api/user/Coupon/GetMyCouponCount`, postData, {
        successCallback: res => {
          let couponCount = res.d
          console.log('券包', couponCount)
          this.setData({
            couponCount,
          })
        },
      })
    },
    getMallCard: function () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/MallCard/Get`, postData, {
        successCallback: function (res) {
          let data = res.d
          if (data != null) {
            let barCode = data.BarCode
            let qrCode = data.QrCode
            let barCodeUrl = data.BarCode
            let qrCodeUrl = data.QrCode
            if (!common.isNullOrEmpty(barCode)) {
              barCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${barCode}&w=710&h=140`
            }
            if (!common.isNullOrEmpty(qrCode)) {
              qrCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${qrCode}&w=440&h=440`
            }
            self.setData({
              CardNo: self.replaceStr(data.CardNo),
              CardTitle: data.CardTitle,
              barCodeUrl,
              qrCodeUrl,
              CardLevel: data.CardLevel,
            })
            self._applyCardBg()
          }
        },
        errorCallback: function () {},
      })
    },
 
    // 获取用户信息
    getUserInfo () {
      const self = this
      var requestData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, requestData, {
        successCallback (res) {
          if (res.m === 1) {
            var data = res.d
            const Bonus = data.Bonus
            data.Bonus = thousandSeparator(Bonus)
            if (common.isNullOrEmpty(data.Avatar)) {
              data.Avatar = 'https://i1.mallcoo.cn/sp_mall/64gdy208-0058-4630-a986-8cc32ebb1a12.png'
            } else {
              data.Avatar = common.getAvatar(data.Avatar, 320, 320)
            }
            self._getBonusRate(Bonus)
            self.setData({
              userInfo: data,
            })
          }
        },
      })
    },
    async _getBonusRate (Bonus) {
      console.log('_getBonusRate',Bonus)
      const postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'THBonusTomoney',
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
        successCallback: res => {
          const value = +res.d.ConfigValue
          const pointsToMoney = parseInt(Bonus / value)
          this.setData({
            pointsToMoney,
          })
        },
      })
    },

    // 点击用户头像
    gotoUserInfo () {
      const isLogin = this.data.isLogin
      const userinfoUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Info`
      if (isLogin) {
        common.goRoutePage(userinfoUrl)
      } else {
        common.goAuthPage(this.pageUrl)
      }
    },
  },
})