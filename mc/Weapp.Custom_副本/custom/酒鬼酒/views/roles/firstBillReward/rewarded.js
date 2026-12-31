const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      ucode: '', // 上一个落地页传
      actStatusData: { isget: false }, // 最后一步判断领取状态
      showRewardPop: false, // 奖励弹框
      quanURL: '',
      getRewardURL: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(Option) {
      this.setData({
        ucode: Option?.ucode || '',
        quanURL: `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}/mycoupon/index`,
        getRewardURL: `${this.domain}a/shopping/${getApp().globalData.mallId}/Order/Confirm?IsTastWine=true`,
      })
      this.getActDetail()
    },
    handleBtmBtn: common.throttle(function(e) {
      if (this.data.actStatusData.CanReceive) {
        this.getReward()
      }
    }),
    getReward() {
      wx.showLoading({ title: '加载中', mask: true })
      let url = `${getApp().globalData.domain}api/shopping/receive/staff/share`
      common.invokeAPI(
        url,
        { MallID: getApp().globalData.mallId, StaffCode: this.data.ucode },
        {
          successCallback: res => {
            wx.hideLoading()
            if (res?.m === 1) {
              // 领取成功
              this.setData({
                ['actStatusData.btnType']: '2',
                ['actStatusData.btnClass']: '',
                showRewardPop: true,
              })
            } else {
              common.showToast(res?.e || '领取失败')
            }
          },
          errorCallback: err => {
            wx.hideLoading()
            common.showToast(err?.e || '请求失败')
          },
        },
      )
    },
    getActDetail() {
      let url = `${getApp().globalData.domain}api/shopping/get/staff/share`
      common.invokeAPI(
        url,
        { MallID: getApp().globalData.mallId, StaffCode: this.data.ucode },
        {
          successCallback: res => {
            if (res?.m === 1 && res?.d) {
              let result = res.d
              let btnType = '1' // 未领取
              let btnName = '立即领取奖励'
              let btnClass = 'btn1'
              if (!result.CanReceive) {
                if (result.Received) {
                  btnType = '2' // 已经领取
                  btnClass = ''
                } else {
                  btnType = '3' // 不能领取
                  btnName = result.BtnDesc
                  btnClass = 'dis'
                }
              }
              result.btnName = btnName
              result.btnType = btnType
              result.btnClass = btnClass
              this.setData({
                actStatusData: { ...result, isget: true },
              })
            } else {
              common.showToast(res?.e || '请求失败')
            }
          },
          errorCallback: err => {
            common.showToast(err?.e || '请求失败')
          },
        },
      )
    },
    handleClosePop() {
      this.setData({
        showRewardPop: false,
      })
    },
    onShow() {},
    // /**
    //  * 用户点击右上角分享
    //  */
    // onShareAppMessage() {},
  }),
)
