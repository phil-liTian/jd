import axios from 'axios'
import { getToken, getMallId } from '@/utils/auth.js'
const wx = require('weixin-js-sdk')
import { alert, toast } from '@/utils/alert'
import router from '@/router/index'
import { gotoMinApp } from './mixin'
import store from '@/store/index'
import login from '@/utils/login'
import { funcUrlDel, isMiniProgram } from '@/utils/index'
import jsCookie from 'js-cookie'
let error = {
  m: 320,
  e: '',
  d: {},
}
let instance = axios.create({
  baseURL: '',
  timeout: 5000,
})
let loginArrMallId = [
  '11407',
  '11092',
  '10210',
  '10208',
  '10206',
  '10204',
  '10202',
  '10131',
  '10126',
  '10087',
  '30008',
]

// 请求拦截器
instance.interceptors.request.use((config) => {
  if (getToken() && getToken() != 'undefined') {
    config.data.header = {
      Token: getToken(),
    }
  } else {
    if (store.state.app == 'alipay') {
      config.data.header = {
        Token: store.state.token,
      }
    }
  }
  return config
})

//返回拦截器
instance.interceptors.response.use(
  (res) => {
    //响应数据
    let data = res.data || {
      m: 0,
      e: '',
    }
    if (data.m && (data.m == 320 || data.m == 100 || data.m == 311)) {
      //判断是否是在大屏环境
      if (router.currentRoute.query.from == 2) {
        alert('您当前尚未登录，无法参与', '知道了', true)
        return
      }

      // //判断是否为多端小程序场景
      // if(store.state.app == 'alipay') {
      //     login(data)
      //     // my.navigateTo({
      //     //     url: `/v/index/identity?redirectUrl=${encodeURIComponent(window.location.href)}`
      //     // })
      //     return
      // }
      var getOpenIDUrl = ''
      let windowLocationUrl = funcUrlDel(
        funcUrlDel(window.location.href, '_wxOpenID'),
        '_wxToken'
      )
      console.log(isMiniProgram(), '-isMiniProgram')
      if (
        ua.match(/CloudPay/i) == 'cloudpay' ||
        store.state.app == 'uniH5' ||
        (!window.my && isMiniProgram() != 1)
      ) {
        jsCookie.remove('_token', {
          path: '/',
          domain: `.${window.location.hostname}`,
        })
        console.log(isMiniProgram(), '-isMiniProgram')
        window.location.replace(
          `${
            window.location.origin
          }/v/index/identity?redirectUrl=${encodeURIComponent(
            funcUrlDel(window.location.href, 'isLogin') + '&isLogin=1'
          )}&mid=${router.currentRoute.query.mallId}`
        )
        return
      }

      if (
        router.currentRoute.query.isLogin &&
        router.currentRoute.query.isLogin != 1
      ) {
        //提出参数
        var search =
          funcUrlDel(
            funcUrlDel(window.location.search, '_wxOpenID'),
            '_wxToken'
          ) + '&isShare=share'
        var currentUrl =
          process.env.VUE_APP_HOST +
          'a/lipstickmachine/' +
          localStorage.getItem('mallId') +
          '/webview/index' +
          search //当前页面地址
        var callbackUrl = ''
        if (loginArrMallId.includes(router.currentRoute.query.mallId)) {
          callbackUrl =
            '/pages/identity_c/identity' +
            '?redirectUrl=' +
            encodeURIComponent(currentUrl)
        } else if (router.currentRoute.query.mallId == 12067) {
          callbackUrl =
            '/views/identity_c/index' +
            '?redirectUrl=' +
            encodeURIComponent(currentUrl)
        } else {
          callbackUrl =
            store.state.appIdentity +
            encodeURIComponent(
              `${process.env.VUE_APP_HOST}a/user/${
                router.currentRoute.query.mallId
              }/Login?redirectUrl=${encodeURIComponent(currentUrl)}`
            ) +
            `&redirectUrl=${encodeURIComponent(currentUrl)}`
        }
        getOpenIDUrl =
          process.env.VUE_APP_HOST +
          'a/user/' +
          localStorage.getItem('mallId') +
          '/MP/AcceptWeiXinOpenID?'
        getOpenIDUrl += 'callbackUrl=' + encodeURIComponent(callbackUrl) // encodeURIComponent(getApp().globalData.authPageRoute);
        getOpenIDUrl +=
          '&mng_homeUrl=' + encodeURIComponent(store.state.appHome) //"views/home/index/index"
      } else {
        getOpenIDUrl =
          process.env.VUE_APP_HOST +
          'a/user/' +
          getMallId() +
          '/MP/AcceptWeiXinOpenID?'
        getOpenIDUrl += 'callbackUrl=' + encodeURIComponent(windowLocationUrl) //'/胜利views/home/index/index'
      }
      console.log(getOpenIDUrl)
      if (navigator.userAgent.indexOf('AlipayClient') > -1) {
        window.location.href = getOpenIDUrl
      } else {
        window.location.replace(getOpenIDUrl)
      }

      return Promise.resolve(error)
    } else if (data.m && data.m == 170) {
      if (containsClass('toast')) {
        classNameHide('toast')
      }
      let url = '/user/obc/index/index?midType=1'
      alert(data.e, '去开卡').then(() => {
        let query = router.currentRoute.query
        let h5Url = `${window.location.origin}/a/game/${query.gameName}?mallId=${query.mallId}&gameName=${query.gameName}&id=${query.id}&isShare=${query.isShare}`
        //判断是否在云闪付环境下
        var ua = window.navigator.userAgent.toLowerCase()
        if (
          ua.match(/CloudPay/i) == 'cloudpay' ||
          store.state.app == 'uniH5' ||
          (!window.my && isMiniProgram() != 1)
        ) {
          window.location.href =
            '/v/user/obc/index?mid=' +
            query.mallId +
            '&redirectUrl=' +
            encodeURIComponent(h5Url)
          return
        }
        if (store.state.app == 'alipay') {
          my.navigateTo({
            url: `/v/user/obc/index?redirectUrl=${encodeURIComponent(h5Url)}`,
          })
        } else {
          let redirectUrl = encodeURIComponent(h5Url)
          let pagesUrl = encodeURIComponent(
            `${window.location.origin}/a/user/${query.mallId}/obc?redirectUrl=${redirectUrl}`
          )
          wx.miniProgram.navigateTo({
            url: `/pages/index/index?url=${pagesUrl}`,
          })
        }
      })
      return res.data
    } else if (data.m && data.m == 6) {
      if (containsClass('toast')) {
        classNameHide('toast')
      }

      alert(data.e).then(() => {
        if (router.currentRoute.query.isShare == 'share') {
          let url =
            process.env.VUE_APP_HOST +
            'a/home/' +
            localStorage.getItem('mallId')
          if (navigator.userAgent.indexOf('AlipayClient') > -1) {
            my.navigateTo({
              url: '/v/index/index?redirectUrl=' + url,
            })
          } else if (
            ua.match(/CloudPay/i) == 'cloudpay' ||
            store.state.app == 'uniH5' ||
            (!window.my && isMiniProgram() != 1)
          ) {
            window.location.replace(
              `${
                process.env.VUE_APP_HOST
              }v/home/index/index?mid=${localStorage.getItem('mallId')}`
            )
          } else {
            wx.miniProgram.navigateTo({
              url: '/pages/index/index?q=' + url,
            })
          }
        } else {
          //活动不存在返回
          if (navigator.userAgent.indexOf('AlipayClient') > -1) {
            my.navigateBack()
          } else if (
            ua.match(/CloudPay/i) == 'cloudpay' ||
            store.state.app == 'uniH5' ||
            (!window.my && isMiniProgram() != 1)
          ) {
            window.history.back()
          } else {
            wx.miniProgram.navigateBack()
          }
        }
      })
    } else if (data.m && data.m == 130) {
      if (containsClass('alert') && !containsClass('loadingALL'))
        return res.data
      toast(data.e)
    }

    return res.data
  },
  (error) => {
    // 对响应错误做点什么
    // toast(error)
    return Promise.resolve(error)
  }
)

function request(data) {
  const mixinData = { method: 'post', ...data }

  return instance(mixinData)
}

function containsClass(className) {
  return document.getElementsByClassName(className).length > 0
}

function classNameHide(className) {
  let len = document.getElementsByClassName(className).length,
    objList = document.getElementsByClassName(className)
  for (let i = 0; i < len; i++) {
    objList[i] && objList[i].remove && objList[i].remove()
  }
}

export default request

export function handleUrl(currentUrl) {
  let url =
    store.state.app == 'wx'
      ? `/pages/index/index?url=${encodeURIComponent(
          window.location.origin +
            '/a/user/Login?redirectUrl=' +
            encodeURIComponent(currentUrl)
        )}`
      : store.state.appIdentity +
        encodeURIComponent(
          `${process.env.VUE_APP_HOST}a/user/${
            router.currentRoute.query.mallId
          }/Login?redirectUrl=${encodeURIComponent(currentUrl)}`
        ) +
        `&redirectUrl=${encodeURIComponent(currentUrl)}`
  console.log(url)
  return url
}
