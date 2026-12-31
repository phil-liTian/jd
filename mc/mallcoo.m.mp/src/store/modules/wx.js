import axios from 'axios'

const state = {}

const mutations = {}

const actions = {
  initWxConfig({ mallId, async }) {
    function getConfig(cb) {
      let url = window.location.href
      if (url.indexOf('#') != -1) {
        url = url.substring(0, url.indexOf('#'))
      }
      const request = axios.create({})
      request({
        method: 'post',
        data: `MallID=${mallId}&SigUrl=${encodeURIComponent(url)}`,
        url: `${process.env.VUE_APP_WEIXIN_DOMAIN}api/home/MP/GetWxConfigForMGJ`,
      }).then(res => {
        const {
          data: { d },
        } = res

        wx.config({
          beat: true,
          debug: false, // 开启调试模式,调用的所有api的返回值会在客户端alert出来，若要查看传入的参数，可以在pc端打开，参数信息会通过log打出，仅在pc端时才会打印。
          appId: d.appid, // 必填，公众号的唯一标识
          timestamp: d.timestamp, // 必填，生成签名的时间戳
          nonceStr: d.noncestr, // 必填，生成签名的随机串
          signature: d.signature, // 必填，签名，见附录1
          jsApiList: ['onMenuShareTimeline', 'onMenuShareAppMessage', 'checkJsApi', 'chooseImage', 'getLocalImgData'], // 必填，需要使用的JS接口列表，所有JS接口列表见附录2
          openTagList: ['wx-open-launch-weapp', 'wx-open-launch-weapp'], // 可选，需要使用的开放标签列表，例如['wx-open-launch-app']
        })

        wx.ready(function() {
          console.log('wxjssdk ready!!!')
          cb && cb()
        })

        wx.error(function() {
          console.log('wxjssdk error!!!')
          cb && cb()
        })
      })
    }

    if (async) {
      return new Promise(resolve => {
        getConfig(resolve)
      })
    } else {
      getConfig()
    }
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
