const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const { getUserAndMallCard, getUserAndMallcardSetting, wxMinLoginOut } = require('../../apis/common')
// views/12/index.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    showCard: {
      type: Boolean,
      value: false,
    },
    pageUrl: {
      type: String,
      value: false,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    isLogin: false,
    userInfo: {
      mAvatar:
        'background-image:url(' +
        common.formatImgUrl('https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_300x300_0_0_80.jpg', 90, 90, 1, 100, '_raw'),
    },
  },
  ready() {
    const isLogin = common.isLogin()
    this.setData({
      isLogin,
    })
    if (isLogin) {
      this.getUserAndMallCard()
      this.getUserAndMallcardSetting()
    }
  },
  /**
   * 组件的方法列表
   */
  methods: {
    /**
     * @describe: 判断是否登录
     * @user: holmes
     * @date: 2021/10/8
     * @params:
     * @return:
     */
    gotoLoginPage() {
      wxMinLoginOut({}).then(res => {
        if (res.m === 1) {
          common.removeCookie(siteCommon.Cookie_TokenName)
          common.removeCookie(siteCommon.Cookie_UidName)
          common.removeCookie(siteCommon.Cookie_WxOpenIDName) //清除所有的wxopenid
          common.removeCookie(siteCommon.Cookie_Mobile)
          common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
          common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
          common.goAuthPage('')
        }
      })
    },
    dealWidthImage(src = '') {
      if (src?.indexOf('http') < 0) {
        return (
          getApp().globalData.domain_dynamicImagePath +
          src
            .replace(/\//g, '')
            .replace(/sp_mall/g, 'sp_mall/')
            .replace(/mc/g, 'mc/')
        )
      }
      return src
    },
    getUserAndMallcardSetting() {
      console.log(getUserAndMallcardSetting)
      getUserAndMallcardSetting().then(res => {
        if (res.d && res.m) {
          this.setData({
            ['userInfo.Name']: res.d.Name,
          })
        }
      })
    },
    getUserAndMallCard() {
      const isLogin = common.isLogin()
      if (!isLogin) {
        return
      }
      getUserAndMallCard().then(res => {
        if (res.d && res.m) {
          let userInfo = res.d
          if (common.isNullOrEmpty(userInfo.Avatar)) {
            userInfo.Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
          } else if (userInfo.Avatar.indexOf('http') < 0) {
            userInfo.Avatar = this.dealWidthImage(userInfo.Avatar)
          }

          if (!common.isNullOrEmpty(userInfo.Avatar) && isLogin) {
            userInfo.mAvatar = 'background-image:url(' + common.formatImgUrl(userInfo.Avatar, 90, 90, 1, 100, '_raw')
            ;+')'
          } else {
            userInfo.mAvatar = 'background-image:url(' + getApp().globalData.defaultImgUrl + ')'
          }
          userInfo.cardImage = this.dealWidthImage(userInfo.CardPhoto)
          this.setData({
            userInfo: {
              ...userInfo,
            },
          })
        }
      })
    },
    gotoUserInfo: function() {
      console.log(this)
      if (common.isLogin()) {
        const { domain, mallId } = getApp().globalData
        common.goRoutePage(`${domain}a/user/${mallId}/Info?redirectUrl=${encodeURIComponent(this.properties.pageUrl)}`)
      } else {
        common.goAuthPage(this.properties.pageUrl)
      }
    },
  },
})
