import { router } from '@/router.js'
import $common from '@/libs/utils/common.js'
import store from '@/store/index'
import { trackAction } from '@/libs/sa/index'
import appNative from '../util/appNative'
const URLSearchParams = require('@/libs/utils/extra_library/url-search-params')
import { getRealTarget, schemeToParams } from '../extra_library/alipageGetRealTarget'

// 匹配URL
function matchUrl(u, r, routerStrict) {
  let s = u.split('?')[0]
  if (u.indexOf('//') > -1) {
    s = s.slice(s.match(/[^/]\/[^/]/)?.index + 1)
  }
  const o1 = s.replace(/\/$/, '')
  const d = u.match(r)
  // step1 先验证全局匹配，包含参数匹配
  if (d) {
    // step2 验证path字数，判别路径嵌套: a/home/10008, a/home/10008/shop/list
    const o = d[0].split('?')[0].replace(/\/$/, '')
    if (o.length === o1.length || routerStrict === false) {
      return true
    }
  }
}
/**
 *
 * @param {*} url
 * @returns {} | undefined
 */
function find_reg_path(url) {
  // 兼容/a/code通用码
  if (url.includes('/a/code/')) {
    if (url.includes('a/code/v2/')) {
      // V2后面的 3 为后台生成的 id
      //普通二维码https://m-t.mallcoo.cn/a/code/v2/3/v%2Fhome%2Fuser%2Findex%3Fmid%3D10008
      const pattern = /\/\d+\/(.*)/
      const match = url.match(pattern)
      // if (match) {
      //   url = `${decodeURIComponent(match[1])}` //${getApp().globalData.domain}
      // }
      try {
        // await this.matchUrlMid(url)
        url = hanlderPostURL(decodeURIComponent(match[1]))
        console.log(url,'code/v2')
      } catch (error) {
        console.error('Failed to decode URL:', error)
      }
    } else {
      url = url.replace(/\/code\/\d+/, '')
    }
    // url = url.replace(/\/code\/\d+/, '')
  }
  // 兼容/a/code2通用码
  if (url.includes('/a/code2/')) {
    if (url.includes('/v/')) {
      url = url.replace(/\/a\/code2\/\d+\/\d+\/\d+\/\d/, '')
    } else {
      url = url.replace(/\/code2\/\d+\/\d+/, '')
      const str = url.match(/\d+\/\d\/a\/[a-z]+/)[0]
      const arr = str.split('/')
      url = url.replace(/\d+\/\d\/a\/[a-z]+/, `${arr[3]}/${arr[0]}`)
    }
  }
  // eslint-disable-next-line no-undef
  const obj = ROUTES.find((item) => {
    // 优先匹配默认v路径
    if (url.indexOf(item.path.slice(1)) > -1) {
      return true
    }
    const rule = item.rule || []
    let flag = false
    // 正则匹配老路径,存在多个正则
    rule.forEach((sub) => {
      const r = new RegExp(sub, 'i')
      if (matchUrl(url, r, item.meta.routerStrict)) {
        flag = true
        // 集团商场切换，匹配动态mid，仅限路径中/
        const mid = url.match(/\/(\d{5})/)?.[1]
        store.commit('base/setMid', mid)
      }
    })
    return flag
  })
  return obj
}

// 小程序给web-view传入的返回首页路径及版本号
function addH5Params(url) {
  const homePageRoute = '/v/index/index'
  let temp_url = url
  if (url.indexOf('#') > -1) {
    temp_url = temp_url.split('#')[0]
  }
  //修改取参数的方法
  const search = temp_url.split('?')[1] || ''
  if (url.indexOf('?') > -1) {
    temp_url = temp_url.split('?')[0]
  }
  const hash = url.split('#')[1]

  const params1 = new URLSearchParams(search)
  //判断是否是mallcoo的地址，如果不是，就不添加相关参数
  if (temp_url.indexOf('mallcoo') > -1) {
    if (params1.get('__mnp_homeUrl') !== null) {
      params1.set('__mnp_homeUrl', homePageRoute)
      params1.set('__mnp_version', '1.0')
    } else {
      params1.append('__mnp_homeUrl', homePageRoute)
      params1.append('__mnp_version', '1.0')
    }
  }

  url = `${temp_url}?${params1.toString()}`
  url = hash ? `${url}#${hash}` : url
  return url
}

// 兼容app 跳转
function goPage(param) {
  // 猫酷app
  if (store.getters.isInsideMcApp && param.routeType === 'push') {
    let u = `${location.origin}${param.path}`
    if (Object.keys(param.query).length) {
      u = `${u}${u.indexOf('?') > -1 ? '&' : '?'}${$common.objToQueryString(param.query, false)}`
    }
    appNative.gotoPage(u)
    return
  } else {
    const p_arr = param.path.split('?')
    let q = {}
    if (p_arr[1]) {
      q = $common.queryStringToObj(p_arr[1], '&', false)
    }
    router[param.routeType].call(null, {
      path: p_arr[0],
      query: {
        ...q,
        ...param.query,
      },
    })
  }
}

// H5
function goWeb({ url, routeType = 'push', query = {} }) {
  // #ifdef H5
  let webUrl = url
  const routeTypeEnumH5 = {
    push: 'href',
    replace: 'replace',
    replaceAll: 'replace',
  }
  if (Object.keys(query).length) {
    webUrl = `${url}${url.indexOf('?') > -1 ? '&' : '?'}${$common.objToQueryString(query, false)}`
  }
  if (routeType === 'push') {
    if (store.getters.isInsideMcApp) {
      appNative.gotoPage(webUrl)
      return
    }
    location[routeTypeEnumH5[routeType]] = webUrl
  } else {
    location[routeTypeEnumH5[routeType]](webUrl)
  }
  // #endif

  // 小程序端web-view
  // #ifndef H5
  url = addH5Params(url)
  goPage({ path: '/v/index/index', query: { ...query, url: encodeURIComponent(url), _direct: true }, routeType })
  // #endif
}

function goAuthPage({ url = '', routeType = 'push', query = {} } = {}) {
  const $route = getCurrentPages()[getCurrentPages().length - 1]
  // 拦截重复跳登录(多个接口用户失效)
  if ($route?.route?.indexOf('v/index/identity') === -1) {
    // 兼容跳转老版登录页的情况
    if (url.startsWith('/v')) {
      url = store.getters.domain.slice(0, -1) + url
    } else {
      const dUrl = $common.deepDecodeURIComponent(url)
      if (dUrl.startsWith('/v')) {
        url = store.getters.domain.slice(0, -1) + dUrl
      }
    }
    goPage({ path: `/v/index/identity`, query: { ...query, redirectUrl: encodeURIComponent(url) }, routeType })
  }
}

/**
 * @param {*} url 支持| 小程序path|H5|第三方小程序|插件功能页
 * @param {*} routeType  routeType跳转类型 replace(redirectTo)|push|replaceAll(relaunch)|back
 * @param {*} isH5
 * @returns
 *
 */
const goRoutePage = ({ url, routeType = 'push', isH5 = false, query = {} }) => {
  if (!url) {
    return
  }
  // 全局前置url参数auth验证
  const needLogin = $common.getQueryString(url, '_needlogin')
  if (needLogin === '1' && !$common.isLogin()) {
    goAuthPage({ url, routeType, query })
    return
  }

  // #ifdef MP-WEIXIN
  if ((url.includes('appId=') && url.includes('path=') && url.includes('params=')) || url.includes('shortLink=')) {
    const appId = $common.getQueryString(url, 'appId')
    const path = $common.getQueryString(url, 'path') ? decodeURIComponent($common.getQueryString(url, 'path')) : ''
    const extraData = $common.getQueryString(url, 'params') ? JSON.parse($common.getQueryString(url, 'path')) : {}
    const shortLink = $common.getQueryString(url, 'shortLink') ? JSON.parse($common.getQueryString(url, 'shortLink')) : ''
    wx.navigateToMiniProgram({
      appId,
      path,
      extraData,
      shortLink,
      success: (res) => {},
      fail: (res) => {},
    })
    return
  }
  // #endif

  // #ifdef MP-ALIPAY
  // 以 https://render.alipay.com/p/ 开头的 URL
  if (url.startsWith('https://render.alipay.com/p/')) {
    my.ap.navigateToAlipayPage({ path: encodeURIComponent(url) })
    return
  }
  // 域名为 ur.alipay.com 或 m.alipay.com 的短链接或以 https://ds.alipay.com/?scheme= 开头的 URL
  if (url.includes('ur.alipay.com') || url.includes('m.alipay.com') || url.startsWith('https://ds.alipay.com/?scheme=')) {
    getRealTarget(url).then((res) => {
      if (res.result && res.result.appId) {
        my.navigateToMiniProgram(res.result)
      } else {
        const _url = `https://render.alipay.com/p/s/i/?${url}`
        my.ap.navigateToAlipayPage({ path: encodeURIComponent(_url) })
      }
    })
    return
  }
  // 支付宝 scheme alipays://*
  if (url.startsWith('alipays://')) {
    const params = schemeToParams(url)
    if (!params || !params.appId) {
      console.log('跳转地址不合规')
      return
    }
    if (params.appId.length === 16) {
      my.navigateToMiniProgram({ ...params })
    } else if (params.appId == '20000067') {
      getRealTarget(url).then((res) => {
        if (res.result && res.result.appId) {
          my.navigateToMiniProgram(res.result)
        } else {
          const _url = `https://render.alipay.com/p/s/i/?${url}`
          my.ap.navigateToAlipayPage({ path: encodeURIComponent(_url) })
        }
      })
    } else {
      console.log('申请添加白名单')
      my.ap.navigateToAlipayPage({ path: encodeURIComponent(url) })
    }
    return
  }

  // 跳转第三方小程序及蚂蚁森林等支付宝业务
  if (url.includes('appId=') && url.includes('path=') && url.includes('params=')) {
    const appId = $common.getQueryString(url, 'appId')
    const path = $common.getQueryString(url, 'path') ? decodeURIComponent($common.getQueryString(url, 'path')) : ''
    const extraData = $common.getQueryString(url, 'params') ? JSON.parse($common.getQueryString(url, 'params')) : {}
    const query = $common.getQueryString(url, 'query') ? JSON.parse($common.getQueryString(url, 'query')) : {}
    my.navigateToMiniProgram({
      appId,
      path,
      extraData,
      query,
      success: (res) => {},
      fail: (res) => {},
    })
    return
  }
  // #endif

  // 直达web-view
  if (isH5) {
    goWeb({ url, routeType, query })
    return
  }

  // 微信插件

  // 第三方小程序

  // 小程序(h5跳过)
  if (!isH5) {
    // 处理平台统一码 a/code
    // 兼容/a/code通用码
    // if (url.includes('/a/code/')) {
    //   url = url.replace(/\/code\/\d+/, '')
    // }

    // // 兼容/a/code2通用码
    // if (url.includes('/a/code2/')) {
    //   if (url.includes('/v/')) {
    //     url = url.replace(/\/a\/code2\/\d+\/\d+\/\d+\/\d/, '')
    //   } else {
    //     url = url.replace(/\/code2\/\d+\/\d+/, '')
    //     const str = url.match(/\d+\/\d\/a\/[a-z]+/)[0]
    //     const arr = str.split('/')
    //     url = url.replace(/\d+\/\d\/a\/[a-z]+/, `${arr[3]}/${arr[0]}`)
    //   }
    // }

    const item_route = find_reg_path(url) || {}
    let path = item_route.path
    if (item_route.meta?.auth && !$common.isLogin()) {
      goAuthPage({ url, routeType, query })
      return
    }
    if (path) {
      // 携带原始参数
      const search = url.split('?')[1]
      if (search) {
        const searchParams = new URLSearchParams(search)
        const search_mid = Number(searchParams.get('mid'))
        if (search_mid < 10000 || search_mid > 99999) {
          searchParams.delete('mid')
        }
        const searchString = searchParams.toString()
        if (searchString.length > 1) {
          path = `${path}?${searchString}`
        }
      }
      goPage({ path, query, routeType })
      return
    }
  }
  // 小程序没找到相关路径就去web找
  goWeb({ url, routeType, query })
  return
}

// 事件点击
function gotoPage(e) {
  const url = e.currentTarget.dataset.url
  const routeType = e.currentTarget.dataset.routetype || 'push'
  goRoutePage({ url, routeType })
}

// 返回
function goBack(delta = 1) {
  if (store.getters.isInsideMcApp) {
    appNative.backPage()
  } else {
    uni.navigateBack({
      delta,
    })
  }
}

// 动作埋点
// 这里将点击事件进行一层拦截，用在点击即触发动作埋点的场景
async function tapProxy(e) {
  if (e.currentTarget.dataset) {
    const { eventarg, tap, msgkey, checkreauth } = e.currentTarget.dataset
    if (eventarg) {
      try {
        trackAction(e.currentTarget.dataset)
      } catch (ex) {
        //
      }
    }

    // 获取当前页面_this
    const $route = getCurrentPages()[getCurrentPages().length - 1]
    const _this = $route['$vm']

    // #ifdef MP-WEIXIN
    if (msgkey) {
      try {
        const { applyId, needReAuth } = await $common.requestSubscribeMessage({ subscribeMessageConfig: _this.subscribeMessageConfig, msgkey, checkreauth })
        e.applyId = applyId
        e.needReAuth = needReAuth
        _this[tap](e)
      } catch (e) {
        //
      }
      return
    }
    // #endif
    _this[tap](e)
  }
}

// 回首页
function goHomePage({ routeType = 'replaceAll' } = {}) {
  if (store.getters.isInsideMcApp_Android) {
    appNative.goBackHome(store.getters.mid)
    return
  }
  goRoutePage({ url: store.getters.homePageUrl, routeType })
}

// 匹配重定向路由
function checkPageRedirect({ to }) {
  return new Promise((resolve) => {
    const { domain, redirectPageUrl } = store.getters
    const rule = to.rule
    const version = to.meta?.version
    const { mid, ...params } = to.query
    // 排除只有新版的页面
    if (version !== 3 && rule && mid) {
      let isMatchPage = false
      // 在白名单中
      const startMid = +redirectPageUrl?.all[1]?.Pages[0]?.replace('start_', '') || 100000
      const startMidExclude = redirectPageUrl?.all[1]?.Mids || []
      if (redirectPageUrl.all[0].Mids.includes(+mid) || (+mid > startMid && !startMidExclude.includes(+mid))) {
        return resolve(false)
      }
      isMatchPage = Object.keys(redirectPageUrl).some((key) => {
        // 匹配白名单路径
        const match1 = rule.some((j) => {
          return j.includes(key)
        })
        if (!match1) {
          return false
        }

        // 匹配mid pages组
        const whitePage = redirectPageUrl[key].filter((item) => (!item.Exclude && item.Mids?.includes(+mid)) || (item.Exclude && !item.Mids?.includes(+mid)))
        // 组内page匹配
        return whitePage.some((item) => {
          return item.Pages.some((sub_item) => {
            const oldH5Url = `/a/${key}/${sub_item.replace('${mid}', mid)}`
            return rule.some((rule_item) => matchUrl(oldH5Url, new RegExp(rule_item.replace(/\..*/g, ''), 'i')))
          })
        })
      })
      if (!isMatchPage) {
        // 给params编码
        Object.keys(params).forEach((key) => {
          params[key] = encodeURIComponent(params[key])
        })
        goRoutePage({
          url: domain + rule[0].replace(/^\//, '').replace('\\d*', mid).replace(/\..*/g, ''),
          query: params,
          isH5: true,
          routeType: to.NAVTYPE,
        })
        resolve(true)
        return
      }
    }
    resolve(false)
  })
}

// 匹配路由中的mallid
function captureNumber (path) {
  // 使用正则表达式匹配路径
  // 假设数字总是跟在第一个斜杠后的任意字符和第二个斜杠之间
  // 例如 /任意字符/要捕获的数字/其他
  const regex = /\/(\d+)/;
  const match = path.match(regex);

  // 如果匹配成功，返回捕获的数字
  if (match) {
    return match[1];
  } else {
    return null;
  }
}
//特殊处理处理小票二维码过长的问题https://m-crm.joycity.mobi/a/code/v2/9/pos?mid=10023&fn=UtKaANhkw%2FbXpK0VCPp82t6wygizcEcYVu2UVYEm8z5RRzWGZvD3NzmI5Y9plabS1xgwAcQ3iQ0%3D
const hanlderPostURL = url => {
  if (url.startsWith('pos?')) {
    //如果是pos 开始则拼接为正常的业务地址
    const values = getUrlDetails(url)
    const mid = values.mid
    if (mid != store.getters.mid) {
      store.commit('base/setMid', mid)
    }
    return `${store.getters.domain}v/user/point/index/index?${values.value}`
  }
  return url
}
const getUrlDetails = url => {
  // 获取 pos 后的所有内容
  const posContent = url.split('?')[1]
  // 获取 mid 对应的值
  const params = posContent.split('&')
  let midValue = null
  for (let i = 0; i < params.length; i++) {
    const pair = params[i].split('=')
    if (pair[0] === 'mid') {
      midValue = pair[1]
      break
    }
  }

  return {
    value: posContent,
    mid: midValue,
  }
}

export default { goRoutePage, gotoPage, tapProxy, goBack, goHomePage, goAuthPage, find_reg_path, checkPageRedirect, captureNumber }
