import store from '@/store/index'
import storage from '@/libs/utils/util/storage'
export default function base() {
  let mid = storage.getCookie('_mid')
  // 第三方信息
  let extConfig = {}
  const pf = store.getters.platform
  if (pf === 'mp-weixin' || pf === 'mp-alipay') {
    if (pf === 'mp-weixin') {
      extConfig = uni.getExtConfigSync ? uni.getExtConfigSync() : {}
    }
    if (pf === 'mp-alipay') {
      extConfig = my.getExtConfigSync ? my.getExtConfigSync() : {}
    }
    // 缓存没有，走ext默认mid
    if (!mid) {
      mid = extConfig.mallId
    }
    store.commit('base/setMid', '' + mid)
    store.commit('base/setExt', extConfig)
  }

  // 系统信息
  // try {
  //   const res = uni.getSystemInfoSync()
  //   store.commit('base/getSystemInfo', res)
  // } catch (e) {
  //   // error
  // }

  // uuid
  if (!storage.getCookie('_uuid')) {
    store.commit('user/createUuid')
  }

  // 获取首页url
  // eslint-disable-next-line no-undef
  const $route = ROUTES.find((item) => {
    return item?.meta?.isHome
  })

  if ($route?.path) {
    store.commit('base/setHomePageUrl', $route?.path)
  }

  // 设置环境
  store.commit('base/setEnvConfig')
  store.commit('base/setSnsDs')
  store.commit('base/init')

  return {
    extConfig,
    mid,
  }
}
