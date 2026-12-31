// views/general/wecom/equity/equity.js
const master = require("../../../../utils/app/master.js");
import common from '../../../../utils/common.js'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      headTitle: '领取结果',
      detailData: {
        btnCount: 0,
        statusText: '',
        iconType: '',
        iconColor: '',
        describeText: '',
        primaryBtnText: '',
      },
      sendJobId: 0,
      url: '',
      text: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.data.sendJobId = options.sendJobId || 0

      this.setData({
        detailData: {
          btnCount: options.status == 1 ? 0 : 1,
          statusText: options.status == 1 ? '发放成功' : '领取失败',
          iconType: options.status == 1 ? 'success' : 'warn',
          iconColor: options.status == 1 ? '#45bb44' : '#fd6a5f',
          describeText: options.status == 1 ? '' : decodeURIComponent(options.message || ''),
          primaryBtnText: options.status == 1 ? '' : '返回',
        },
      })

      if (options.status == 1) {
        this.getDetail()
      }
    },

    goBack() {
      wx.navigateBack({
        delta: 1
      })
    },

    getDetail() {
      common.invokeAPI(
        `${getApp().globalData.domain}api/enterprisewx/equity/detail`,
        {
          id: this.data.sendJobId,
        },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1) {
              let result = res.d.data || {}

              if (result.equityType === 1) {
                this.setData({
                  url: `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}/MyCoupon/index`,
                  text: '前往券包',
                })
              } else if (result.equityType === 2) {
                this.setData({
                  url: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`,
                  text: '前往会员中心',
                })
              } else if (result.equityType === 3) {
                this.setData({
                  url: result.lotteryInfo?.url || '',
                  text: '前往游戏',
                })
              }
            }
          },
          errorCallback: () => {},
        }
      )
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},
  })
)
