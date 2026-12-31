/* eslint-disable no-undef */
/**
 * uni-simple-router 官网
 * https://hhyang.cn/v2/start/cross/codeRoute.html
 */
import { RouterMount, createRouter } from 'uni-simple-router'
import store from '@/store/index'
import Storage from '@/libs/utils/util/storage'
import $common from '@/libs/utils/common'
const whiteList = ['/v/index/404']
import appInit from '@/libs/utils/app/'

const router = createRouter({
  // 'h5'|'app-plus'|'app-lets'|'mp-weixin'|'mp-baidu'|'mp-alipay'|'mp-toutiao'|'mp-qq'|'mp-360'
  platform: process.env.VUE_APP_PLATFORM,
  applet: {
    animationDuration: 0,
  },
  routerBeforeEach: async (to, from, next) => {
    let queryError = false

    // fixed pay QueryError
    const query = JSON.parse(JSON.stringify(to.query))
    Object.keys(query).forEach((key) => {
      if (key.includes('amp;')) {
        queryError = true
        query[key.replace('amp;', '')] = query[key]
        delete query[key]
      }
    })

    if (queryError) {
      to.fullPath = to.fullPath.replace(/&amp%3B/g, '&').replace(/&amp;/g, '&')
      to.query = query
    }

    // H5内部跳转不带mid，根据from推测to
    const toMid = query.mid
    const queryToMid = toMid
    const queryFromMid = from.query.mid
    const queryMid = queryToMid || queryFromMid
    const cancelToken = store.getters.cancelToken
    const storageMid = Storage.getCookie('_mid')
    const storageSelectMid = Storage.getCookie('selectMallId')
    
    // #ifdef H5
    const fromPath = from.fullPath
    if(to.name === 'p404' && fromPath.includes('.txt')) {
      let mid = from.query.mallId || from.query.mid || $common.captureNumber(from.fullPath) || queryToMid || storageMid
      let idx = fromPath.lastIndexOf('/')
      let endIdx = fromPath.includes('?') ? fromPath.lastIndexOf('?') : fromPath.length
      window.location.replace(`${window.location.origin}/a/fileauth/${mid}/${fromPath.slice(idx + 1, endIdx)}`)
      return
    }
    // #endif

    // 清除上一个页面未完成的ajax请求
    if (cancelToken.length) {
      store.commit('base/setCancelToken', { index: -1, cancelToken })
    }

    // 缓存没有时
    if (!store.getters.mid) {
      if (queryToMid) { // 如果path路径参数中带有指定商场mid，则优先级最高
        store.commit('base/setMid', queryToMid)
      } else if (uni.getLaunchOptionsSync?.().query?.mid) { // 如果全局参数中带有指定商场mid，则设置指定mid
        mid = uni.getLaunchOptionsSync().query.mid
      } else if (storageSelectMid) {
        store.commit('base/setMid', storageSelectMid)
      } else if (storageMid) {
        store.commit('base/setMid', storageMid)
      }
    }

    // 参数与缓存不等时,切换mid
    let isChangeMid = false
    if (queryFromMid && storageMid && queryFromMid !== storageMid) {
      isChangeMid = true
    }
    if (queryToMid && storageMid && queryToMid !== storageMid) {
      store.commit('base/setMid', queryMid)
      isChangeMid = true
    }

    // H5环境下 且 非集团商场切换清除缓存（为了解决用户通过浏览器打开站点来回切换的问题）
    if (store.getters.platform === 'h5' && isChangeMid) {
      const isAvailableToken = await store.dispatch('user/checkToken')
      if (!isAvailableToken) {
        store.commit('user/cleanStorage')
        store.commit('user/cleanSignStorage')
        window.location.href = to.fullPath
      }
      if (store.getters.isInsideWallet) {
        Storage.removeCookie('_miniOpenId')
        Storage.removeCookie('_redirectUrl')
      }
    }

    // 等mid设置后初始化
    const gdata = getApp().globalData
    if (!gdata.initResolved) {
      gdata.initResolved = true
      await appInit()
    }

    // 小程序初始化onlaunch在router之后执行，ext未初始化，没有mid等参数
    if (!store.getters.mid) {
      // 放行404
      if (whiteList.includes(to.path)) {
        next()
      } else {
        // 没有mid 自动进404
        next({ path: '/v/index/404', replace: true })
      }
      return
    }

    // H5需要带mid, 小程序借用vuex
    if (store.getters.platform === 'h5') {
      let url = ''

      // 预览图片直接跳过处理
      if (to.path.includes('preview-image')) {
        next()
        return
      }

      if (toMid) {
        url = to.fullPath
      } else {
        /**
         * 小程序机制问题 next
         * 场景:小程序中转页,初次渲染不带mid，从ext中获得mid后再执行一遍next('xx')
         * 当前页面会一闪而过，再渲染页
         */
        to.query = { ...to.query, mid: store.getters.mid }
        url = `${to.path}?${$common.objToQueryString(to.query)}`
      }

      // h5环境(非云闪付)，匹配重定向路由，跳转老版本H5页面
      // if (!store.getters.isInsideWallet) {
      //   const isRedirect = await $common.checkPageRedirect({ to })
      //   if (isRedirect) return
      // }

      const path = (toMid && queryError) || !toMid ? { path: url } : {}
      const isReplacePage = to.NAVTYPE === 'replace' || to.NAVTYPE === 'replaceAll'
      const isIosWxH5Error = store.getters.platform === 'ios' && store.getters.isInsideWechat && to.path !== window.location.pathname

      // 处理IOS微信H5URL未刷新问题
      if (isIosWxH5Error) {
        if (isReplacePage) {
          window.location.replace(url)
        } else {
          window.location.assign(url)
        }
        return
      }

      next({ ...path, replace: isReplacePage })
    } else {
      next()
    }
  },
  routerErrorEach: ({ type, msg }) => {
    if (type !== 2) {
      router.$lockStatus = false
    }
  },
  routes: [
    ...ROUTES,
    {
      path: '*',
      redirect: () => {
        return { name: 'p404' }
      },
    },
  ],
  beforeProxyHooks: {
    onLoad(options, next) {
      next([router.currentRoute.query])
    },
    onShow([options], next) {
      const args = options || router.currentRoute.query
      next([args])
    },
  },
})


export { router, RouterMount }
