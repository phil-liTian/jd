import share from './share.js'
import store from '@/store/index.js'
import router from '@/router/index'
import { getUid } from '@/utils/auth'
import { funcUrlDel, isMiniProgram } from '@/utils/index'
import { handleUrl } from './axios'
const wx = require('weixin-js-sdk')
import { getQueryVariable } from '@/utils/index'
import jsCookie from 'js-cookie'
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
export default {
  data() {
    if (localStorage.getItem('mallId') == 11470) {
      var jifen = '金币'
    } else if (
      localStorage.getItem('mallId') == 10008 ||
      localStorage.getItem('mallId') == 11461 ||
      localStorage.getItem('mallId') == 11647 ||
      localStorage.getItem('mallId') == 11643 ||
      localStorage.getItem('mallId') == 11646
    ) {
      jifen = '万粉豆'
    } else {
      jifen = '积分'
    }
    return {
      jifen,
      isShare: false,
      bomStatus: 1,
    }
  },
  created() {
    this.getJifen()
  },
  mounted() {
    if (
      this.$route &&
      this.$route.query &&
      (this.$route.query.isShare == 'share' ||
        getQueryVariable('isShare') === 'share')
    ) {
      store.commit('setShare', true)
    }
  },
  beforeDestroy() {
    //清楚其他页面的alert
    // if(document.body.contains(document.querySelector('.pop-all-bg'))){
    //    document.querySelector('.pop-all-bg').remove()
    //    Array.from(document.getElementsByClassName('alert')).forEach(item => {
    //        item.remove()
    //        console.log(2)
    //    })
    // }
  },
  methods: {
    getUid,
    getQueryVariable(variable) {
      var query = window.location.search.substring(1)
      var vars = query.split('&')
      for (var i = 0; i < vars.length; i++) {
        var pair = vars[i].split('=')
        if (pair[0] == variable) {
          return pair[1]
        }
      }
      return false
    },
    getJifen() {
      if (!this.$store || this.$store.state.getJifenStatus) return

      this.$store.commit('setJifenStatus', true)

      let data = {
        MallID: localStorage.getItem('mallId'),
        SearchKey: 1,
      }
      this.$http({
        url: '/api/fun/Lottery/V1/GlobalConfig/GetBounusConfig',
        data,
      }).then((res) => {
        if (res && res.d) {
          this.jifen = res.d.BonusText
          this.$store.commit('setJifenText', res.d.BonusText)
          // alert(this.jifen)
        }
      })
    },
    // 跳转小程序方法type == 1 则为H5地址需要经过中转页，反之为小程序地址
    gotoMinApp(url, type = 1) {
      gotoMinApp(url, type, this)
    },
    loadImg(url) {
      return new Promise((res, rej) => {
        let img = new Image()
        img.src = this.img(url)
        img.onload = function() {
          res()
        }
        img.onerror = function() {
          rej()
        }
      })
    },
    //去登录
    gotoLogin() {
      var getOpenIDUrl = ''
      let windowLocationUrl = funcUrlDel(
        funcUrlDel(window.location.href, '_wxOpenID'),
        '_wxToken'
      )
      var ua = window.navigator.userAgent.toLowerCase()
      //云闪付下登录页面跳转
      console.log(isMiniProgram(), 'isMiniProgram()')
      if (
        ua.match(/CloudPay/i) == 'cloudpay' ||
        store.state.app == 'uniH5' ||
        (!window.my && isMiniProgram() != 1)
      ) {
        jsCookie.remove('_token', {
          path: '/',
          domain: `.${process.env.VUE_APP_HOST}`,
        })
        window.location.replace(
          `${
            window.location.origin
          }/v/index/identity?redirectUrl=${encodeURIComponent(
            window.location.href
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

      if (navigator.userAgent.indexOf('AlipayClient') > -1) {
        window.location.href = getOpenIDUrl
      } else {
        window.location.replace(getOpenIDUrl)
      }
    },
    reachBottom() {
      // this.getList()
      // this.$children[0].onReachBottom()
    },
    share() {
      share.apply(this)
    },
    toThousands(num) {
      return (num || 0).toString().replace(/(\d)(?=(?:\d{3})+$)/g, '$1,')
    },
    parseStringToStar(str) {
      if (!str) return

      if (str && str.indexOf('%') > -1) {
        str = str.replace(/%/g, '%25')
      }

      let sArray = Array.from(decodeURIComponent(str))
      if (sArray.length) {
        let firstChar = sArray.slice(0, 1).join('')
        let lastChar = sArray.slice(-1).join('')
        if (sArray.length == 1) {
          return firstChar
        } else if (sArray.length == 2) {
          return firstChar + '*'
        } else if (sArray.length == 3) {
          return firstChar + '*' + lastChar
        } else {
          return firstChar + '**' + lastChar
        }
      } else {
        return ''
      }
      // str = decodeURIComponent(str)
      // return str.length && str.length > 2 ? str.substr(0, 1) + (str.length - 1 >= 3 ? '***' : new Array(str.length - 1).join('*')) + str.substr(str.length - 1, 1) : str.substr(0, 1) + '*'
    },
  },
}

export function gotoMinApp(url, type = 1, that = {}) {
  //判断来源是否是大屏
  if (getQueryVariable('from') == 2) {
    //弹出弹窗
    that.$showCode(url)
    return
  }

  //判断是否在云闪付环境下
  var ua = window.navigator.userAgent.toLowerCase()
  if (
    ua.match(/CloudPay/i) == 'cloudpay' ||
    store.state.app == 'uniH5' ||
    (!window.my && isMiniProgram() != 1)
  ) {
    window.location.href =
      '/v' + url + '&mid=' + router.currentRoute.query.mallId
    return
  }

  url =
    type == 1
      ? store.state.appMain + encodeURIComponent(url)
      : store.state.domain + url
  if (store.state.app == 'alipay') {
    my.navigateTo({
      url,
    })
  } else {
    wx.miniProgram.navigateTo({
      url,
    })
  }
}
