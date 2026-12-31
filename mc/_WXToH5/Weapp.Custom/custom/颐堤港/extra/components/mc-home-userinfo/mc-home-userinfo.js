const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
import behaviors from '../commonBehavior'
Component({
  behaviors: [behaviors],
  properties: {
    IsGrayTheme: {
      type: String,
    },
  },
  data: {
    medals: [],
    isLogin: true,
    userInfo: {},
    counponNum: 0,
    pointsUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`,
    counponUrl: `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`,
  },
  lifetimes: {
    ready() {
      const isLogin = common.isLogin()
      this.setData({
        isLogin,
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
          let allmedals = res.d?.reverse()
          if (allmedals && allmedals.length > 0) {
            const medals = allmedals.slice(0, 1)
            medals[0].isMallMedal = medals[0].medalName.includes('写字楼')
            medals[0].isFriendMedal = medals[0].medalName.includes('群友')
            this.setData({
              medals,
            })
          }
        },
      })
    },
    _getCounponNum() {
      var requestData = { MallID: getApp().globalData.mallId, searchType: 1 }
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
      const levelImgs = [
        {
          level: 1,
          img: 'https://i1.mallcoo.cn/sp_mall/786768c2-3fdd-414f-a34b-f488fe3fcb52.png',
        },
        {
          level: 2,
          img: 'https://i1.mallcoo.cn/sp_mall/75626306-2910-4c9a-8322-a5ad1139ca6d.png',
        },
        {
          level: 3,
          img: 'https://i1.mallcoo.cn/sp_mall/7a666323-c2cf-45c8-bd94-171e7d138154.png',
        },
        {
          level: 4,
          img: 'https://i1.mallcoo.cn/sp_mall/786f6685-fc9e-498b-8257-faf80c31bc16.png',
        },
        {
          level: 5,
          img: 'https://i1.mallcoo.cn/sp_mall/716e6883-8930-41ef-95a9-b79b4d8d0286.png',
        },
      ]
      var requestData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/common/GetUserAndMallCard`, requestData, {
        successCallback(res) {
          if (res.m === 1) {
            var data = res.d
            const CardLevel = data.CardLevel
            const curLevelArr = levelImgs.find(ele => ele.level === CardLevel)
            if (curLevelArr) {
              self.setData({
                levelImg: curLevelArr.img,
              })
            }
            if (common.isNullOrEmpty(data.Avatar)) {
              data.Avatar = 'https://i1.mallcoo.cn/sp_mall/64gdy208-0058-4630-a986-8cc32ebb1a12.png'
            } else {
              data.Avatar = common.getAvatar(data.Avatar, 320, 320)
            }
            self.setData({
              userInfo: data,
            })
          }
        },
      })
    },

    // 点击用户头像
    gotoUserInfo() {
      const isLogin = this.data.isLogin
      const userinfoUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
      if (isLogin) {
        common.goRoutePage(userinfoUrl)
      } else {
        common.goAuthPage(this.pageUrl)
      }
    },
    gotoLogin() {
      common.goAuthPage(this.pageUrl)
    },
    // 跳转页面
    gotoPage(e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
  },
})
