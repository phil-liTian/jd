const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    data: {
      loading: false,
      birthDayStatus: 0,
      userBirthDay: [],
    },

    onLoad() {
      this.getUserInfo()
    },

    getUserInfo() {
      const url = `${api.ApiRootUrl_Shopping}ShoppingUser/GetUserInfo?mallId=${getApp().globalData.mallId}`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: res => {
            if (res.m === 1) {
              if (!common.isNullOrEmpty(res.d)) {
                if (res.d.Birthday) {
                  this.setData({
                    birthDayStatus: 1,
                    userBirthDay: common.dateFormat(res.d.Birthday, 'yyyy-MM-dd').split('-'),
                  })
                  return
                }
              }
            }
            this.setData({
              birthDayStatus: -1,
            })
          },
          errorCallback: err => {
            this.setData({
              birthDayStatus: -1,
            })
          },
        },
      )
    },

    handleSubmit() {
      if (this.data.loading) return
      this.data.loading = true
      wx.showLoading({
        title: '提交中...',
      })
      const url = api.ApiRootUrl_Shopping + 'ShoppingUser/SaveBrithDay'
      common.invokeAPI(
        url,
        { Birthday: this.data.userBirthDay.join('-'), MallID: getApp().globalData.mallId },
        {
          successCallback: res => {
            this.data.loading = false
            wx.hideLoading()
            if (res.m === 1) {
              common.showToast('提交成功', 'success')
              this.setData({
                birthDayStatus: 1,
              })
            }
          },
          errorCallback: err => {
            this.data.loading = false
            wx.hideLoading()
            common.showToast(err.Message || err.e)
          },
        },
      )
    },

    handleChangeDate(e) {
      this.setData({
        userBirthDay: e.detail.date,
      })
    },
  }),
)
