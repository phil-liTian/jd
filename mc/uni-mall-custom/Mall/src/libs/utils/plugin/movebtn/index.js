import moveBtn from './index.vue'
import Vue from 'vue'
import store from '@/store/index'
import $common from '@/libs/utils/common'
import Storage from '@/libs/utils/util/storage'

function checkHasHomeBtn(url) {
  //获取当前url，并与mng_homeurl 匹配，如果匹配成功，则不显示返回首页icon
  let cur_url = window.location.href
  cur_url = cur_url.indexOf('?__r=') > 0 ? cur_url.substr(0, cur_url.indexOf('?__r=')) : cur_url
  if (url == cur_url || url + '/' == cur_url) {
    return false
  } else {
    return true
  }
}

// 小程序内嵌H5不显示HOME键
function getHasHomeBtn() {
  const mid = store.getters.mid
  let hasHomeBtn = true
  let homeUrl = `${store.getters.domain}/a/home/${mid}`

  // 微信小程序环境
  if (store.getters.isWxMPH5) {
    // 小程序首页地址记录
    const callbackUrl = decodeURIComponent(decodeURIComponent($common.getQueryString('callbackUrl'))) //传过来的回调url必须经过编码的。
    const redirectUrl = decodeURIComponent($common.getQueryString('redirectUrl'))
    let globalBackUrl = homeUrl
    if (!$common.isNullOrEmpty(callbackUrl) && callbackUrl != 'null') {
      globalBackUrl = callbackUrl
    } else if (!$common.isNullOrEmpty(redirectUrl) && redirectUrl != 'null') {
      globalBackUrl = redirectUrl
    }
    globalBackUrl = globalBackUrl.indexOf('?') ? globalBackUrl.substr(globalBackUrl.indexOf('?') + 1) : ''
    if ($common.getQueryString('__mnp_homeurl')) {
      homeUrl = decodeURIComponent($common.getQueryString('__mnp_homeurl'))
    } else if ($common.getQueryString('mng_homeUrl')) {
      homeUrl = decodeURIComponent($common.getQueryString('mng_homeUrl'))
    } else if ($common.queryStringToObj(globalBackUrl).__mnp_homeurl) {
      homeUrl = decodeURIComponent($common.queryStringToObj(globalBackUrl).__mnp_homeurl)
    }

    if (homeUrl) {
      Storage.setCookie(`MNP_${mid}_homeurl`, encodeURIComponent(homeUrl))
    } else {
      homeUrl = Storage.getCookie(`MNP_${mid}_homeurl`)
    }

    if (homeUrl && !$common.isNullOrEmpty(Storage.getCookie(`MNP_${mid}_homeurl`))) {
      homeUrl = Storage.getCookie(`MNP_${mid}_homeurl`)
    }

    homeUrl = decodeURIComponent(homeUrl)
    hasHomeBtn = checkHasHomeBtn(homeUrl)
  }

  // 支付宝小程序环境
  if (store.getters.isAliMPH5) {
    hasHomeBtn = checkHasHomeBtn(homeUrl)
  }

  return hasHomeBtn
}

// 使用 Vue.extend() 创建 Toast 的构造器
const MoveBtnConstructor = Vue.extend(moveBtn)
const plugin = {}
const moveBtnInstance = new MoveBtnConstructor().$mount()

plugin.install = function (Vue) {
  Vue.prototype.$globalMoveBtn = function (options) {
    const opt = { ...options } //hasHomeBtn: getHasHomeBtn()
    if (moveBtnInstance) {
      moveBtnInstance.setMoveBtnData(opt)
      if (!document.getElementById(moveBtnInstance.$el.id)) {
        document.body.appendChild(moveBtnInstance.$el)
        return moveBtnInstance
      }
    }
  }
}

export default plugin
