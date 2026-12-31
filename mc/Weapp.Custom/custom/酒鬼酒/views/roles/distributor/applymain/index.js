// views/ddddd/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      superInviteCode: '',
      showConfirm: false,
    },
    handleConfirm() {
      common.goRoutePage(`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`, 'reLaunch')
    },
    getUserBasic() {
      wx.showLoading({
        mask: true,
      })
      let url = `${getApp().globalData.domain}api/distribution/user/basic`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            wx.hideLoading()
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              if (res.d.data.type === 2 || (res.d.data.type === 7 && res.d.data.secType === 2)) {
                this.setData({
                  applyURL: `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/index/index`,
                })
              }
              if (res.d.data.type === 7 && res.d.data.secType !== 2) {
                this.setData({
                  applyURL: `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/staffapply/index`,
                })
              }
              if (res.d.data.type === 1) {
                this.setData({
                  applyURL: `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/apply/index`,
                })
              }
              // 不是分享官以及员工以及普通用户的时候隐藏
              if (!(res.d.data.type === 2 || res.d.data.type === 7 || res.d.data.type === 1)) {
                this.setData({
                  showConfirm: true,
                })
              } else {
                common.goRoutePage(this.data.applyURL, 'reLaunch')
              }
            } else {
              common.goRoutePage(`${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/apply/index`, 'reLaunch')
            }
          },
          errorCallback: err => {
            wx.hideLoading()
            common.showToast(err?.msg || '请求失败')
            setTimeout(() => {
              common.goRoutePage(`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`, 'reLaunch')
            }, 1000)
          },
        },
      )
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.setData({
        superInviteCode: options?.code || '',
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      if (!common.isLogin()) {
        const urln = `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/applymain/index?code=${this.data.superInviteCode}`
        common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Login?redirectUrl=${encodeURIComponent(urln)}`, 'reLaunch')
      } else {
        this.getUserBasic()
      }
    },
  }),
)
