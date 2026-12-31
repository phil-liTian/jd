import common from '@/libs/utils/common.js'
import store from '@/store'
import axios from '@/libs/utils/util/request.js'
import { templateMaping } from './templateMaping'

const getData = require('./getData')

const ext = {
  closecallback() {
    this.isAddminiShow = false
  },
  addMini() {
    //小程序收藏指引
    const scene = store.getters.scene
    const nowTime = Date.now()

    if (scene != 1001 && scene != 1089 && scene != 1103 && scene != 1104) {
      const addMiniTime = common.getCookie('_addMiniTime')

      if (common.isNullOrEmpty(addMiniTime)) {
        this.isAddminiShow = true
        common.setCookie('_addMiniTime', nowTime)
      } else {
        const timeDiff = (nowTime - addMiniTime) / 1000 / 3600 / 24
        // console.log('timeDiff = ' + timeDiff) //未收藏小程序7天提醒一次

        if (timeDiff > 7) {
          this.isAddminiShow = true
          common.setCookie('_addMiniTime', nowTime)
        }
      }
    } else {
      common.setCookie('_addMiniTime', nowTime)
    }
  },
  //重载页面的内容
  LoadPageData: function (reloadCallback) {
    const that = this
    store.dispatch('headSideBar/setDefaultHead')
    uni.showLoading({
      title: '内容加载',
    }) //创建video实例

    getData.getPageData(
      that,
      that.loadPageData,
      templateMaping,
      function (res, d) {
        var globalSetting = d
        var mainStyle = `background-color: ${globalSetting.BgColor};min-height:100vh;`
        //#ifdef MP-WEIXIN
        uni.setBackgroundColor({
          backgroundColorBottom: common.hexify(globalSetting.BgColor),
          backgroundColorTop: common.hexify(globalSetting.BgColor),
        })
        //#endif
        //#ifdef MP-ALIPAY
        my.setBackgroundColor({
          backgroundColorBottom: common.hexify(globalSetting.BgColor),
          backgroundColorTop: common.hexify(globalSetting.BgColor),
        })
        //#endif

        if (!common.isNullOrEmpty(globalSetting.BgPhoto)) {
          globalSetting.BgPhoto = common.formatImgUrl(globalSetting.BgPhoto)
          mainStyle += `background-image: url('${globalSetting.BgPhoto}');`
        }

        //小程序收藏指引
        if (globalSetting.IsCollect) {
          that.addMini()
        }

        //先初始化值再设置值
        //灰白主题
        if (globalSetting.IsGrayTheme) {
          that.IsGrayTheme = true
          that.setGraytheme(true)
        } else {
          that.IsGrayTheme = false
          that.setGraytheme()
        }

        that.pageJson = []
        that.$nextTick(() => {
          that.pageJson = res || []
        })
        that.mainStyle = mainStyle || ''
        that.bottomMenuHeight = ''
        that.fAdBottom = ''
        that.setMenuBottom(globalSetting.BgColor)

        if (that.token) {
          that.refreshComponentsData(res)
        } else {
          store.dispatch('userCard/setDefaultUser')
        }

        that.firstIn = false
        reloadCallback && reloadCallback(that)
        uni.hideLoading()
      },
      function (res) {
        uni.hideLoading()
        let t = '加载超时'
        if (res.e) {
          t = res.e
        }
        uni.showToast({
          icon: 'none',
          image: '/@sources_i1/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
          title: t,
        })
      }
    )
  },
  //我的券包，展示可用券数
  async getMyCouponCount() {
    if (store.getters.quanNum !== null) return
    var postData = {
      MallId: store.getters.mid,
      SearchType: 1,
    }
    const res = await axios({
      url: 'api/user/Coupon/GetMyCouponCount',
      data: postData,
    })
    if (res.m === 1) {
      var quanNum = res.d
      store.dispatch('userCard/setQuanNum', quanNum)
    } else {
      uni.showToast({
        icon: 'none',
        duration: 2000,
        title: res.e ? res.e : res.errMsg,
      })
    }
  },

  //付费会员
  async getMemberPlus() {
    if (!this.token) {
      return
    }
    const postData = {
      MallId: store.getters.mid,
    }
    const res = await axios({
      url: 'a/vip/API/MemberPlus/Get',
      data: postData,
    })
    if (res.m === 1) {
      const data = res.d

      if (data != null) {
        const currentDate = common.dateFormat(new Date(), 'yyyy-MM-dd')
        const icon = data.Icon
        let isHaveIcon = true
        const url = data.DescUrl
        const rightUrl = 'v/home/payvip/index'
        const rightConfirmUrl = 'v/user/payvip/order'

        if (common.isNullOrEmpty(icon)) {
          isHaveIcon = false
        }

        data.DescUrl = url
        data.CurrentDate = currentDate
        data.rightUrl = rightUrl
        data.rightConfirmUrl = rightConfirmUrl
        data.isHaveIcon = isHaveIcon
        store.dispatch('userCard/setMemberPlusInfo', data)
        const SeniorMember = store.getters.SeniorMember
        if (SeniorMember && SeniorMember.Content && SeniorMember.Content[1] && SeniorMember.Content[1].LinkType !== 2) {
          SeniorMember.linkUrl = rightUrl
        }
        store.dispatch('userCard/setSeniorMember', SeniorMember)
      }
    } else {
      uni.showToast({
        icon: 'none',
        duration: 2000,
        title: res.e ? res.e : res.errMsg,
      })
    }
  },
  //跳转链接
  initUrl: function () {
    var redirect = 'v/home/user/index'
    var obcUrl = 'v/user/obc/index?redirectUrl=' + encodeURIComponent(redirect)
    var openCardUrl = 'v/user/useragreement/index?redirectUrl=' + encodeURIComponent(redirect)
    var ccUrl = `/v/user/obc/changecard?redirectUrl=${encodeURIComponent(redirect)}`
    var loginUrl = `/v/index/identity?redirectUrl=${encodeURIComponent(redirect)}`
    var pointListUrl = 'v/user/point/list/index'
    var userRightUrl = 'v/user/right/privilege/index'
    var checkInUrl = 'v/user/checkin/index/index'
    var raidersUrl = 'v/user/right/privilege/raiders'
    var favourlistUrl = 'v/shop/FavouriteList/FavouriteList'
    var noticelistUrl = 'v/user/message/index/index'
    var userinfoUrl = 'v/user/info/index'

    var urlJson = {
      obcUrl: obcUrl,
      openCardUrl: openCardUrl,
      ccUrl: ccUrl,
      loginUrl: loginUrl,
      pointListUrl: pointListUrl,
      userRightUrl: userRightUrl,
      checkInUrl: checkInUrl,
      raidersUrl: raidersUrl,
      favourlistUrl: favourlistUrl,
      noticelistUrl: noticelistUrl,
      userinfoUrl: userinfoUrl,
    }
    store.dispatch('userCard/setUrlJson', urlJson)
  },
  //获取会员的一些登录信息
  async getUserAndMallCard(isRefresh) {
    if (!this.token) {
      return
    }

    const res = await axios({
      url: 'api/user/user/GetUserAndMallCard',
      data: {
        MallId: store.getters.mid,
      },
    })
    if (res.m === 1) {
      //memberCenter组件
      let obj = {}
      let userInfo = res.d
      const pageJson = this.pageJson
      var loginStatus = {}
      let isHaveMC = false
      pageJson.map((item, index) => {
        if (item && item.PageAsse == 19) {
          isHaveMC = true
          userInfo = res.d

          if (common.isNullOrEmpty(userInfo.Avatar)) {
            userInfo.Avatar = '/@sources_i1/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg'
          } else if (userInfo.Avatar.indexOf('http') < 0) {
            userInfo.Avatar = store.state.base.envConfig.img + userInfo.Avatar.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')
          }

          obj = `pageJson[${index}].userInfo`
          loginStatus = `pageJson[${index}].isLogin`
        }
      })

      if (isHaveMC) {
        if (!common.isNullOrEmpty(userInfo.QrCode)) {
          var qrCodeUrl = store.getters.domain + 'a/home/' + store.getters.mid + '/service/CreateQrCode?code=' + userInfo.QrCode + '&w=440&h=440'
          var barCodeUrl = store.getters.domain + 'a/home/' + store.getters.mid + '/service/CreateBarCode?code=' + userInfo.BarCode + '&w=710&h=140'
        }

        userInfo.qrCodeUrl = qrCodeUrl
        userInfo.barCodeUrl = barCodeUrl
        userInfo.codeHide = false
        this[obj] = userInfo
        this[loginStatus] = true
      }

      const info = res.d //2019-10-25新增样式5积分转换

      info.Bonus2 = (function () {
        if (info.Bonus > 9999) {
          return info.Bonus > 1000000 ? '100w+' : parseInt((info.Bonus / 10000) * 10) / 10 + 'w'
        }

        return info.Bonus
      })()

      let sex = ''

      if (info.Gender == 1) {
        sex = '男士'
      } else if (info.Gender == 2) {
        sex = '女士'
      }

      const userinfoUrl = 'v/user/info/index'

      const noticelistUrl = 'v/user/message/index/index'

      const favourlistUrl = 'v/shop/FavouriteList/FavouriteList'

      const avatar = info.Avatar
      info.Sex = sex

      if (!common.isNullOrEmpty(avatar) && this.token) {
        info.mAvatar = 'background-image:url(' + common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw')
        ;+')'
      } else {
        info.mAvatar = 'background-image:url("/@sources_i1/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg")'
      }
      info.userinfoUrl = userinfoUrl
      info.noticelistUrl = noticelistUrl
      info.favourlistUrl = favourlistUrl

      if (info.SyncState == 2) {
        //会员卡图片
        let imgUserCard = info.CardPhoto

        if (!common.isNullOrEmpty(imgUserCard)) {
          imgUserCard = common.formatImgUrl(imgUserCard, 710, 420, 0, 100, '_raw')
        } else {
          imgUserCard = common.formatImgUrl('sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg', 710, 420, 0, 100, '_raw')
        }

        info.CardPhoto = imgUserCard //会员卡号

        const cardNo = info.CardNo
        const cardnoArr = cardNo.split('')
        let cardnoformat = ''

        for (let i = 0; i < cardnoArr.length; i++) {
          if ((i + 1) % 4 != 0) {
            if (cardnoArr.length > i) {
              cardnoformat += cardnoArr[i]
            }
          } else {
            if (cardnoArr.length > i) {
              cardnoformat += cardnoArr[i] + ' '
            }
          }
        }

        info.CardNo = cardnoformat
        const codeJson = store.getters.codeJson
        codeJson.cardNo = cardnoformat
        codeJson.cardTitle = info.CardTitle
        var redirect = 'v/home/user/index'
        store.dispatch('userCard/setCodeJson', codeJson)
        store.dispatch('userCard/setUrlJson', {
          ccUrl: `/v/user/obc/changecard?redirectUrl=${encodeURIComponent(redirect)}`,
        })
      }
      if (pageJson != null) {
        for (var item in pageJson) {
          if (pageJson[item] && (pageJson[item].PageAsse == 101 || pageJson[item].PageAsse == 102)) {
            if (pageJson[item].PageAsse == 101) {
              const userInfoStyle = pageJson[item].UserInfoStyle

              if (userInfoStyle == 2 && !common.isNullOrEmpty(avatar) && this.token) {
                info.mAvatar = 'background-image:url(' + common.formatImgUrl(avatar, 164, 164, 1, 100, '_raw')
                ;+')'
              }

              let mUserBG = ''

              if (!common.isNullOrEmpty(pageJson[item]._UserInfoBgPhotoUrl)) {
                mUserBG = common.formatImgUrl(pageJson[item]._UserInfoBgPhotoUrl, 750, 0, 3, 100, '_raw')
              }

              if (pageJson[item].HasCardBg && info.CardNo) {
                mUserBG = info.CardPhoto
              }

              if (!common.isNullOrEmpty(mUserBG)) {
                pageJson[item].mCssUserBG = 'mine-hd-bg1 mine-hd-mask'

                if (pageJson[item].mUserStyle == 2) {
                  pageJson[item].mCssUserBG = 'mine-hd-bg1'
                }
              }

              pageJson[item].mUserBG = mUserBG

              if (pageJson[item].mUserStyle == 3 || pageJson[item].mUserStyle == 4 || pageJson[item].mUserStyle == 5) {
                this.getMemberPlus(item)
              }
            }

            if (isRefresh && pageJson[item].UserInfo) {
              info.CardTitle = pageJson[item].UserInfo.CardTitle
              info.Bonus = pageJson[item].UserInfo.Bonus
            }

            pageJson[item].UserInfo = info //2019年10月25新增样式5背景
            if (pageJson[item].UserInfoStyle == 5) {
              if (pageJson[item].HasCardBg && pageJson[item].UserInfo.CardPhoto) {
                //使用卡片的背景
                pageJson[item].bg5 = 'background-image:url(' + pageJson[item].UserInfo.CardPhoto + ')'
              } else if (pageJson[item]._UserInfoBgPhotoUrl) {
                pageJson[item].bg5 = 'background-image:url(' + pageJson[item]._UserInfoBgPhotoUrl + ')'
              } else if (pageJson[item].BgColor) {
                pageJson[item].bg5 = 'background-color:' + pageJson[item].BgColor
              } else {
                pageJson[item].bg5 = ''
              }
            }
          }
        }
        this.pageJson = pageJson
      }
      store.dispatch('userCard/setUserInfo', Object.assign(userInfo, info))
    } else {
      store.dispatch('userCard/setUserInfo', null)
    }
  },
  onPullDownRefresh: function (check) {
    const that = this
    //需要对下拉高度进行判断
    that.LoadPageData(function () {
      uni.stopPullDownRefresh()
      setTimeout(() => {
        // 下拉刷新Ad
        if (check) {
          that.$refs.mcPopAd?.setSetting()
          that.$refs.mcPopAd?.maskADClose()
        }
        that.$refs.mcPopAd?.check(check)
        that.$refs.mcFloatAd?.check()
      }, 500)
    })
  },
  //如果有浮动广告且广告在底部，设置页面距离底部高度
  addfAdBottom: function (e) {
    this.fAdBottom = `padding-bottom:${e.detail.h}rpx;`
  },
  // 底部有menu时，设置页面距底部的距离
  setMenuBottom: function (color) {
    this.menuBottom = color ? `background-color: ${color}` : ''
  },
  async getNoticeFavoriteAndCheckinCount() {
    const res = await axios({
      url: 'api/user/user/GetNoticeFavoriteAndCheckinCount',
      data: {
        MallId: store.getters.mid,
      },
    })
    if (res.m === 1 && res.d != null) {
      store.dispatch('userCard/setNoticeInfo', res.d)
    } else {
      uni.showToast({
        icon: 'none',
        duration: 2000,
        title: res.e ? res.e : res.errMsg,
      })
    }
  },
  //获取升降级规则
  async getMemberGradeSetting() {
    const postData = {
      MallId: store.getters.mid,
    }
    const res = await axios({
      url: 'api/user/user/GetMemberGradeSetting',
      data: postData,
    })
    if (res.d != null) {
      let pageJson = this.pageJson
      if (pageJson != null) {
        for (var item in pageJson) {
          if (pageJson[item] && pageJson[item].PageAsse == 102) {
            let result = res.d
            let rurl = ''
            if (result.StrategyType == 1) {
              rurl = this.urlJson.raidersUrl
            } else if (result.StrategyType == 2) {
              rurl = result.StrategyURL
            } else {
              rurl = ''
            }
            pageJson[item].IsCardAutoUpgrade = result.IsCardAutoUpgrade
            pageJson[item].radiersUrl = rurl
          }
        }
        this.pageJson=pageJson
      }
    }else{
      uni.showToast({
        icon: 'none',
        duration: 2000,
        title: res.e ? res.e : res.errMsg,
      })
    }
  },
  async getUserGiftPackage() {
    const postData = {
      MallId: store.getters.mid,
      GiftPackageType: 1,
    }
    const res = await axios({
      url: 'api/user/user/GetUserGiftPackage',
      data: postData,
    })
    if (res.d != null) {
      const giftList = res.d

      for (var item in giftList) {
        if (!giftList[item].IsGet) {
          const url = 'v/marketing/promotion/detail?id=' + giftList[item].GiftPackageRefID + '&giftPackageID=' + giftList[item].GiftPackageID
          giftList[item].url = url
        }
      }
      store.dispatch('userCard/setGiftList', giftList)
    } else {
      uni.showToast({
        icon: 'none',
        duration: 2000,
        title: res.e ? res.e : res.errMsg,
      })
    }
  },
  async getUserGiftPackageForMemerInfo() {
    const postData = {
      MallId: store.getters.mid,
      GiftPackageType: 2,
    }
    const res = await axios({
      url: 'api/user/user/GetUserGiftPackage',
      data: postData,
    })
    if (res.d != null) {
      const giftMemerberList = res.d

      for (var item in giftMemerberList) {
        if (!giftMemerberList[item].IsGet) {
          const url = 'v/marketing/promotion/detail?id=' + giftMemerberList[item].GiftPackageRefID + '&giftPackageID=' + giftMemerberList[item].GiftPackageID
          giftMemerberList[item].url = url
        }
      }
      store.dispatch('userCard/setGiftMemberList', giftMemerberList)
    } else {
      uni.showToast({
        icon: 'none',
        duration: 2000,
        title: res.e ? res.e : res.errMsg,
      })
    }
  },
  //电商用户分销
  async getDistribtutionSummary() {
    const postData = {
      MallId: store.getters.mid,
    }
    const res = await axios({
      url: 'api/shopping/Distribution/Summary?_mid=' + store.getters.mid,
      data: postData,
    })
    if (res.m === 1) {
      const data = res.d

      if (data != null) {
        data.withdrawURL = `v/withdraw/withdraw/index`
        data.disIncomeURL = `v/shopping/disIncome`
        data.ordersURL = `v/shopping/order/list`
        store.dispatch('userCard/setDisdata', data)
      }
    } else {
      uni.showToast({
        icon: 'none',
        duration: 2000,
        title: res.e ? res.e : res.errMsg,
      })
    }
  },
  refreshComponentsData(pageJson) {
    if (!store.getters.token) return
    const _pageJson = pageJson || this.pageJson
    this.getUserAndMallCard()
    _pageJson.map((item) => {
      if (item && item.PageAsse === 19) {
        this.getMyCouponCount()
      } else if (item && item.PageAsse === 2) {
        this.getMyCouponCount()
      } else if (item && item.PageAsse === 101) {
        this.getNoticeFavoriteAndCheckinCount()
      } else if (item && item.PageAsse === 102) {
        this.getMemberGradeSetting()
        this.getUserGiftPackage()
        this.getUserGiftPackageForMemerInfo()
      } else if (item && item.PageAsse === 103) {
        this.getMemberPlus()
      } else if (item && item.PageAsse === 108) {
        this.getDistribtutionSummary()
      }
    })
  },
  setGraytheme(prop) {
    // #ifdef H5
    this.IsShowGrayTheme = false
    document.getElementsByTagName('html')[0].style.filter = prop ? 'grayscale(1)' : ''
    // #endif
    // #ifndef H5
    this.IsShowGrayTheme = !!prop
    // #endif
  },
}

export default {
  data() {
    return {
      firstIn: true,
      IsGrayTheme: false,
      IsShowGrayTheme: false,
    }
  },
  methods: ext,
  watch: {
    '$store.getters.watchToken'(val) {
      if (val) {
        this.refreshComponentsData()
      }
    },
  },
  onShow() {
    if (!this.firstIn) {
      // 修复回退页面时pageJSON被清空问题
      if (!this.pageJson.length) {
        this.LoadPageData(() => {
          this.refreshComponentsData()
        })
      } else {
        this.refreshComponentsData()
      }
      if (this.IsGrayTheme) {
        this.setGraytheme(true)
      } else {
        this.setGraytheme()
      }
    }
    this.firstIn = false
  },
  onHide() {
    this.setGraytheme()
  },
  onUnload() {
    this.firstIn = true
  },
}
