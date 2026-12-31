import ucommon from './ucommon'
const ali_login = {
  async initLoad() {
    // 经典开卡
    // 自动登录
    await this.$store.dispatch('user/aliCardLogin', { LoginType: 1 })
    uni.hideLoading()
    if (this.$store.getters.token) {
      // 有用户主动返回
      this.goRoutePage({ url: this.redirectUrl, routeType: 'replaceAll' })
      return
    } else {
      // 注册
      await ucommon.regShow.call(this)
    }
  },
  async initShow() {},
  getAliPhoneNumber() {
    my.getPhoneNumber({
      protocols: {
        isvAppId: this.$store.getters.isvAppId,
      },
      success: async (res) => {
        uni.showLoading({
          title: '登录中...',
          mask: true,
        })
        const encryptedData = JSON.parse(res.response)
        const { m, e, d } = await this.$store.dispatch('user/classicsReg', { loginType: 3, mobile: encryptedData.response })
        this.loginCb({ m, e, d })
        uni.hideLoading()
      },
    })
  },
}
export default ali_login
