import Storage from '@/libs/utils/util/storage'
import ucommon from './ucommon'
const union_login = {
  async initLoad() {
    // 自动登录
    const { d } = await this.$store.dispatch('user/unionCardLogin')
    if (d.Token) {
      // 有用户主动返回
      this.goRoutePage({ url: this.redirectUrl, routeType: 'replaceAll' })
    }
    // 没猫酷卡，走闪付领卡流程
    const unionConfig = await this.$store.dispatch('user/getUnionConfig')
    this.unionpay.IsSelected = unionConfig.IsSelected
    // unionpay未开启或激活回调走正常注册，否则走云闪付领卡流程
    if (!unionConfig.IsSelected || this.$Route.query.activate === '1') {
      await ucommon.regShow.call(this)
      if (this.$Route.query.activate === '1') {
        this.redirectUrl = Storage.getCookie('_redirectUrl') || this.redirectUrl
        Storage.removeCookie('_redirectUrl')
      }
    } else {
      const res_url = await this.$store.dispatch('user/getUnionCardUrl')
      const cardUrl = res_url.CardActivateUrl
      // 3分钟过期
      Storage.setCookie('_redirectUrl', this.redirectUrl)
      location.replace(cardUrl)
    }
    uni.hideLoading()
  },
  initShow() {},
  async getUnionPhoneNumber(code) {
    const { m, e, d } = await this.$store.dispatch('user/classicsReg', { loginType: 3, AuthCode: code })
    this.loginCb({ m, e, d })
  },
}
export default union_login
