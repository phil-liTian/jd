import ucommon from './ucommon'
const wx_login = {
  async initLoad(opts) {
    const { _wxOpenID } = opts
    if (_wxOpenID) {
      // 注册
      // 接受微信H5返回的openid、token
      this.$store.commit('user/setWxOpenId', _wxOpenID)
      await ucommon.regShow.call(this)
    } else {
      // 自动登录
      const { m } = await this.$store.dispatch('user/wxLoginPost')
      if (m === 1) {
        // 成功
        this.goRoutePage({ url: this.redirectUrl })
        return
      }
      // 获取微信openid
      const identity_url = `/v/index/identity?redirectUrl=${encodeURIComponent(this.redirectUrl)}`
      const url = `${this.$store.getters.domain}a/user/${this.mid}/MP/AcceptWeiXinOpenID?callbackUrl=${encodeURIComponent(identity_url)}`
      this.goRoutePage({ url, isH5: true, routeType: 'replace' })
    }
  },
  async getPhoneNumberWx(ev) {
    const { encryptedData, errMsg, iv } = ev.detail
    if (errMsg.indexOf(':ok') > -1) {
      uni.showLoading({
        title: '登录中...',
        mask: true,
      })
      this.disabled = 'disabled'
      const { m, e } = await this.$store.dispatch('user/wxRegister', { encryptedData, iv })
      if (m === 1) {
        const res = await ucommon.getMallCardConf.call(this)
        // 注册即开卡流程
        if (this.mallCardSetting.isRegisterOpenCard && (res.d.SyncState === 0 || res.d.SyncState === 3)) {
          this.goRoutePage({ url: `/v/user/obc/index?redirectUrl=${this.redirectUrl}`, routeType: 'replace' })
        } else {
          this.goRoutePage({ url: this.redirectUrl, routeType: 'replaceAll' })
        }
        uni.hideLoading()
      } else {
        uni.hideLoading()
        // 失败
        this.disabled = ''
        uni.showToast({
          title: e,
          icon: 'none',
          duration: 2000,
        })
      }
    }
  },
}
export default wx_login
