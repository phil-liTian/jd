import { defineStore } from 'pinia'
import Cookies from 'js-cookie'
import { showToast } from '@nutui/nutui'
import wx from 'weixin-js-sdk'

export const useUserStore = defineStore('user', {
  state: () => ({
    token: Cookies.get('mp_session'),
    mid: '',
    sid: '',
    uid: '',
    shopIDList: [],
    utype: '',
    name: '',
    roles: [],
    platform: '', //来源平台
    requests: [], // 存储请求
  }),
  getters: {},
  actions: {
    addRequest(controller) {
      this.requests.push(controller)
    },
    removeRequest() {
      this.requests.forEach(controller => controller.abort())
      this.requests = []
    },
    init() {
      this.token = Cookies.get('mp_session')
      this.mid = ''
      this.sid = ''
      this.utype = ''
      this.name = ''
      this.platform = 'h5'
    },
    getUserInfo() {
      return new Promise((resolve, reject) => {
        GetUserInfo()
          .then((res: any) => {
            const data = res?.d || {}
            this.mid = data.MallIDList[0]
            this.utype = data.IdentityType
            if (data.IdentityType == 3) {
              this.sid = data.ShopIDList[0]
            }
            this.uid = data.UserID
            this.name = data.Name
            this.shopIDList = data.ShopIDList
            resolve(data)
          })
          .catch((error: any) => {
            reject(error)
          })
      })
    },
    getPermission() {
      return new Promise((resolve, reject) => {
        GetPermission()
          .then((response: any) => {
            const res = response
            let roles = res.d
            //筛选 siteID  14电商 2活动,6券,126美团券核销
            roles = roles.filter((i: any) => [52, 14, 2, 6, 126].includes(i.SiteID))
            this.roles = roles
            resolve(roles)
          })
          .catch((error: any) => {
            reject(error)
          })
      })
    },
    //获取微信配置
    getweixinConfigOuth(query: any) {
      if (window.__wxjs_environment == 'miniprogram') {
        //微信小程序环境
        this.platform = 'miniprogram'
      } else if (/(MicroMessenger)/i.test(navigator.userAgent)) {
        this.platform = 'weixinh5'
      } else {
        if (query?._platform == '1' || query?._type == '1') {
          this.platform = '1'
        } else if (query?._platform == '2' || query?._type == '2') {
          this.platform = '2'
        } else {
          this.platform = 'h5'
        }
      }
      if (this.platform === 'miniprogram' || this.platform === 'weixinh5') {
        return new Promise((resolve, reject) => {
          getweixinConfigApi({ MallID: this.mid, SigUrl: window.location.href })
            .then((res: any) => {
              if (res.m == 1) {
                if (res.d.appid == '') {
                  showToast.fail('请配置AppID')
                  return
                }
                const jsApiList: any = ['onMenuShareTimeline', 'onMenuShareAppMessage', 'scanQRCode', 'chooseImage', 'uploadImage', 'onMenuShareQQ', 'onMenuShareQZone', 'onMenuShareWeibo', 'openLocation', 'getLocation', 'checkJsApi']
                wx.config({
                  debug: false, // 开启调试模式,调用的所有api的返回值会在客户端alert出来，若要查看传入的参数，可以在pc端打开，参数信息会通过log打出，仅在pc端时才会打印。
                  appId: res.d.appid, // 必填，公众号的唯一标识
                  timestamp: res.d.timestamp, // 必填，生成签名的时间戳
                  nonceStr: res.d.noncestr, // 必填，生成签名的随机串
                  signature: res.d.signature, // 必填，签名，见附录1
                  jsApiList, // 必填，需要使用的JS接口列表
                })
              }
              resolve(res.d)
            })
            .catch((error: any) => {
              console.log('error:', error)
              reject(error)
            })
        })
      }
    },
    // 商场层 获取商场信息
    getBasic(context: any, data: any) {
      return new Promise((resolve, reject) => {
        GetBasic(data)
          .then((response: any) => {
            const { MallInfo, MallToDoList, CustomerServiceUrl } = response.d
            if (context.state.appId === '5') {
              context.commit('SET_MALL', { MallInfo, MallToDoList, CustomerServiceUrl })
            }
            // commit('SET_USER', UserInfo)
            resolve(response.d)
          })
          .catch((error: any) => {
            reject(error)
          })
      })
    },
    resetToken() {
      return new Promise(resolve => {
        this.cleanStorage()
        resolve(null)
      })
    },
    // 清除用户身份
    cleanStorage() {
      ;(this.token = ''), (this.mid = ''), (this.sid = ''), (this.utype = ''), (this.name = ''), (this.roles = [])
    },
  },
})
