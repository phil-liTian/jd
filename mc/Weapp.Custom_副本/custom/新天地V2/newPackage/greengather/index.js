const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      userInfo: {},
      DoubleGraphicTemplates: [],
      SingleGraphicTemplates: [],
      CouponUseCount: 0,
      RewardLink: '',
      BannerLink: '',
      bonusUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`,
    },
    onShareAppMessage: function() {
      let _this = this
      let shareUrl = _this.shareUrl
      return {
        title: 'Welcome',
        path: shareUrl,
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {
      this._getUserInfo()
      this._getConfig()
    },
    goPage(e) {
      console.log(e)
      const url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },
    _getUserInfo() {
      const params = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/custom/common/GetUserAndMallCard`, params, {
        successCallback: res => {
          console.log('绿色信息', res)
          const userInfo = res.d
          if (common.isNullOrEmpty(userInfo.Avatar)) {
            userInfo.Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
          }
          if (userInfo.Avatar.indexOf('http') < 0) {
            userInfo.Avatar = common.formatImgUrl(userInfo.Avatar, 105, 105, 1, 100, '_raw')
          }
          this.setData({
            userInfo,
          })
        },
      })
    },
    _getConfig() {
      const params = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/custom/xtd/GetGreenPolymerizationConfig`, params, {
        successCallback: res => {
          console.log('配置', res)
          const BannerPicture = common.formatImgUrl(res.d.BannerPicture, 710, 580, 0, 100, 'png')
          const BannerLink = res.d.BannerLink
          const DoubleGraphicTemplates = res.d.DoubleGraphicTemplates
          const SingleGraphicTemplates = res.d.SingleGraphicTemplates
          let CouponUseCount = res.d.CouponUseCount
          if (CouponUseCount >= 5) {
            CouponUseCount = 5
          }
          const RewardLink = res.d.RewardLink
          for (const item of DoubleGraphicTemplates) {
            item.Picture = common.formatImgUrl(item.Picture, 335, 260, 0, 100, 'png')
          }
          for (const item of SingleGraphicTemplates) {
            item.Picture = common.formatImgUrl(item.Picture)
            wx.getImageInfo({
              src: item.Picture,
              success(res) {
                item.PictureHeight = res.height
              },
            })
          }
          this.setData({
            RewardLink,
            BannerPicture,
            BannerLink,
            CouponUseCount,
            DoubleGraphicTemplates,
            SingleGraphicTemplates,
          })
        },
      })
    },
  }),
)
