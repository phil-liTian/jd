import store from '@/store/index'
import baseInit from './base'
export default function init() {
  return new Promise(async (resolved) => {
    const pf = store.getters.platform
    baseInit()
    store.commit('user/init')
    store.dispatch('headSideBar/setScene', uni.getLaunchOptionsSync?.().scene)

    // 加载主题方案
    // await store.dispatch('base/setSkin')

    // 加载跳转新版H5白名单页面
    if (pf === 'h5' && !store.getters.isInsideWallet) {
      await store.dispatch('base/setRedirectPageUrl')
    }

    // 微信小程序登录
    if (pf === 'mp-weixin') {
      await store.dispatch('user/wxLoginPost')
    }

    // #ifdef H5
    if (store.getters.isInsideWechat && !store.getters.isInsideWxwork && !store.getters.token) {
      // 微信公众号
      const AuthCode = await store.dispatch('user/wxGetCode')
      await store.dispatch('user/wxH5LoginPost', { AuthCode })
    } else if (store.getters.isInsideWallet) {
      // 云闪付获取应用id - unionpayid
      await store.dispatch('user/unionpayId')
      await store.dispatch('user/unionCardLogin')
    }
    // #endif

    // 支付宝launch时自动登录
    if (pf === 'mp-alipay') {
      await store.dispatch('user/aliCardLogin', { LoginType: 1 })
    }
    // 执行promise
    resolved()
  })
}
