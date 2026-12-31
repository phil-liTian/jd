// 登录页面
const app = getApp()

Page({
  data: {
    name: '',
    loading: false
  },

  onLoad() {
    // 检查是否已登录
    if (app.globalData.userId) {
      wx.navigateBack()
    }
  },

  // 获取用户昵称
  onNameInput(e) {
    this.setData({
      name: e.detail.value
    })
  },

  // 微信登录
  wxLogin() {
    this.setData({ loading: true })

    // 获取微信登录code
    wx.login({
      success: (res) => {
        console.log('res.code', res.code);
        
        if (res.code) {
          // 调用登录API
          app.login(res.code, {
            nickname: this.data.name || '小明'
          }).then(() => {
            wx.showToast({ title: '登录成功', icon: 'success' })
            setTimeout(() => {
              wx.navigateBack({
                fail: () => {
                  wx.switchTab({
                    url: '/pages/home/home'
                  })
                }
              })
            }, 1500)
          }).catch((err) => {
            this.setData({ loading: false })
            console.error('登录失败', err)
            // 开发环境模拟登录成功
            // this.mockLogin()
          })
        } else {
          this.setData({ loading: false })
          wx.showToast({ title: '登录失败', icon: 'none' })
        }
      },
      fail: () => {
        this.setData({ loading: false })
        // 开发环境模拟登录成功
        // this.mockLogin()
      }
    })
  },

  // 开发环境模拟登录
  // mockLogin() {
  //   app.globalData.userId = 10001
  //   app.globalData.userInfo.name = this.data.name || '小明'
  //   wx.setStorageSync('userId', 10001)
  //   wx.showToast({ title: '登录成功（模拟）', icon: 'success' })
  //   setTimeout(() => {
  //     wx.switchTab({
  //       url: '/pages/home/home'
  //     })
  //   }, 1500)
  // },

  // 游客模式（已移除，未登录不允许进入主页）
  guestMode() {
    // wx.showToast({ title: '请先登录', icon: 'none' })
  }
})