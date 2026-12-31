import ucommon from './ucommon'
const h5_login = {
  async initLoad() {
    // 微信公众号
    if (this.$store.getters.token) {
      this.goRoutePage({ url: this.redirectUrl, routeType: 'replaceAll' })
      return
    }
    // 如果SignID为空
    if (this.$store.getters.isInsideWechat && !this.$store.getters.signId) {
      const AuthCode = await this.$store.dispatch('user/wxGetCode')
      await this.$store.dispatch('user/wxH5LoginPost', { AuthCode })
    }

    this.mobileV = this.$Route.query.loginmobile || ''
    // 短信登录
    await ucommon.regShow.call(this, 1)
    // #ifdef H5
    if (this.mallCardSetting.hasPwd && !this.$store.getters.isInsideWallet) {
      this.passwordLog.isSupport = true
    }
    // #endif
  },
}
export default h5_login
