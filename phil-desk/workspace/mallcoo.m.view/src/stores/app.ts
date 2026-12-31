import { defineStore } from 'pinia'
import Storage from '@/utils/storage'
import conf from '@/utils/conf'
import { GetWxConfig } from '@/api/survey'

export const useAppStore = defineStore('app', {
  state: () => ({
    mid: '0',
    envConfig: {},
    isInsideWechat: window.isInsideWechat || false,
    isIOS: navigator.userAgent.match(/\(i[^;]+;( U;)? CPU.+Mac OS X/) || /(iPhone|iPad|iPod|iOS|Mac)/i.test(navigator.userAgent),
    isAndroid: navigator.userAgent.indexOf('Android') > -1 || navigator.userAgent.indexOf('Linux') > -1,
    isWxMPH5: !!(navigator.userAgent.match(/MicroMessenger/i) && navigator.userAgent.match(/miniprogram/i)) || window.__wxjs_environment === 'miniprogram',
  }),
  getters: {},
  actions: {
    setMid(mid: string) {
      if (mid) {
        this.mid = mid
        Storage.setCookie('_mid', mid)
      }
    },
    init(mid: any) {
      this.setMid(mid)
      this.setWxConfig()
      this.setEnvConfig()
    },
    async setWxConfig() {
      if (!this.isInsideWechat) return
      const res: any = await GetWxConfig({
        MallId: this.mid,
        SigUrl: window.location.href,
      })
      if (res && res.m === 1) {
        if (!res.d.appid) return
        // 通过config接口注入权限验证配置
        wx.config({
          debug: false, // 开启调试模式,调用的所有api的返回值会在客户端alert出来，若要查看传入的参数，可以在pc端打开，参数信息会通过log打出，仅在pc端时才会打印。调用的所有api的返回值会在客户端alert出来，若要查看传入的参数，可以在pc端打开，参数信息会通过log打出，仅在pc端时才会打印。
          appId: res.d.appid, // 必填，公众号的唯一标识
          timestamp: res.d.timestamp, // 必填，生成签名的时间戳
          nonceStr: res.d.noncestr, // 必填，生成签名的随机串
          signature: res.d.signature, // 必填，签名
          jsApiList: [],
          openTagList: ['wx-open-launch-weapp'],
        })
      }
    },
    setEnvConfig() {
      const enumComponentAppid = { develop: 'wxea54e8395637e7f2', production: 'wxa31ead93994d2e1c' }
      const { domain, env, img_domain } = conf.getEnvConfig()

      // 设置环境变量
      this.envConfig = {
        img: img_domain,
        domain,
        env,
        componentAppid: enumComponentAppid[env], // 微信公众号授权第三方平台id
      }
    },
  },
})
