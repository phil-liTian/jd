const common = require('../../../utils/common.js')
Component({
  data: {
    medals: [],
    othermedalNum: 0,
    isshowCode: false,
    pageUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`,
    isLogin: false,
    userInfo: {},
    showCom: false,
    counponNum: 0,
    allmedals: [],
    levelImg: '',
    pointsUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`,
    counponUrl: `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`,
  },
  lifetimes: {
    ready() {
      const isLogin = common.isLogin()
      this.setData({
        isLogin,
        showCom: true,
      })
      if (isLogin) {
        this._getMedals()
        this.getUserInfo()
        this._getCounponNum()
      }
    },
  },
  pageLifetimes: {},
  methods: {
    _getMedals() {
      var requestData = { mallId: getApp().globalData.mallId }
      common.invokeAPI(`${getApp().globalData.domain}api/medal/medal/getWinListByUserID`, requestData, {
        successCallback: res => {
          console.log('我的勋章', res)
          let allmedals = res.d?.reverse()
          if (allmedals && allmedals.length > 0) {
            const medals = allmedals.slice(0, 2)
            medals.forEach(element => {
              element.isMallMedal = element.medalName.includes('写字楼')
              element.isFriendMedal = element.medalName.includes('群友')
            });
            const othermedalNum = allmedals.length - 2
            this.setData({
              allmedals,
              medals,
              othermedalNum,
            })
          }
        },
      })
    },
    _getCounponNum() {
      var requestData = { MallId: getApp().globalData.mallId, SearchType: 1 }
      common.invokeAPI(`${getApp().globalData.domain}api/user/Coupon/GetMyCouponCount`, requestData, {
        successCallback: res => {
          this.setData({
            counponNum: res.d,
          })
        },
      })
    },
    // 获取用户信息
    getUserInfo() {
      const self = this

      var requestData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/common/GetUserAndMallCard`, requestData, {
        successCallback(res) {
          if (res.m === 1) {
            var data = res.d
            if (common.isNullOrEmpty(data.Avatar)) {
              data.Avatar = 'https://i1.mallcoo.cn/sp_mall/64gdy208-0058-4630-a986-8cc32ebb1a12.png'
            } else {
              data.Avatar = common.getAvatar(data.Avatar, 320, 320)
            }
            self.setData({
              userInfo: data,
            })
            self.getMallCard()
          }
        },
      })
    },

    // 展示二维码、条形码
    getMallCard: function (e) {
      var self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/MallCard/Get`, postData, {
        successCallback: function (res) {
          let data = res.d
          if (data != null) {
            let userInfo = self.data.userInfo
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
            userInfo.barCodeUrl = barCodeUrl
            userInfo.qrCodeUrl = qrCodeUrl
            // 显示弹框
            self.setData({
              userInfo: userInfo,
            })
          }
        },
      })
    },

    changeCodeStatus() {
      this.setData({
        isshowCode: true,
      })
      this.triggerEvent('show', true)
    },
    codeClose() {
      this.setData({
        isshowCode: false,
      })
      this.triggerEvent('show', false)
    },
    // 点击用户头像
    gotoUserInfo() {
      const isLogin = this.data.isLogin
      const userinfoUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Info`
      if (isLogin) {
        common.goRoutePage(userinfoUrl)
      } else {
        common.goAuthPage(this.data.pageUrl)
      }
    },
    gotoLogin() {
      common.goAuthPage(this.data.pageUrl)
    },
    // 跳转页面
    gotoPage(e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
  },
})
