import { defineStore } from 'pinia'
import Storage from '@/utils/storage'
import axios from '@/utils/request.js'
import guid from '@/utils/libs/guid'
import { useAppStore } from './app'

export const useUserStore = defineStore('user', {
  state: () => ({
    uuid: '',
    token: '',
    miniOpenId: '',
    //轻用户（无手机号）
    lightUid: '',
    mobile: '',
    uid: '',
    //openid签名
    signId: '',
    // 微信公众号openid
    wxOpenId: '',
    // 微信公众号appid
    wxAppid: '',
  }),
  getters: {},
  actions: {
    init() {
      // 旧版mobile
      let _u_mobile = Storage.getCookie('_userInfo')
      if (_u_mobile) {
        _u_mobile = _u_mobile.split('=')[1]
      }
      this.mobile = Storage.getCookie('_mobile') || _u_mobile
      this.signId = Storage.getCookie('_signId')
      this.uid = Storage.getCookie('_uid')
      this.uuid = Storage.getCookie('_uuid')
      this.token = Storage.getCookie('_token')
      this.miniOpenId = Storage.getCookie('_miniOpenId') || Storage.getCookie('_wx_authid')
      this.lightUid = Storage.getCookie('_lightUid')
      this.wxOpenId = Storage.getCookie('_wxOpenId')
    },
    /**
     * 游客标识，把埋点数据关联到登录后的user上，仅用于BI
     * uuid + mid组合产生唯一，切换商场时无需重置uuid，可继续使用缓存中
     */
    createUuid() {
      let uuid = Storage.getCookie('UUID')
      if (!uuid) {
        uuid = guid.createUuid().ToString('N')
        Storage.setCookie('_uuid', uuid)
      }
      this.uuid = uuid
    },
    setMobile(v: string) {
      if (v) {
        Storage.setCookie('_mobile', v)
        this.mobile = v
        // 旧版h5
        Storage.setCookie('_userInfo', `mobile=${v}`)
      }
    },
    setSignId(v: string) {
      if (v) {
        Storage.setCookie('_signId', v)
        this.signId = v
      }
    },
    setUid(id: string) {
      if (id) {
        Storage.setCookie('_uid', id)
        this.uid = id
      }
    },
    setToken(token: string) {
      if (token) {
        Storage.setCookie('_token', token)
        this.token = token
      }
    },
    setMnOpenId(id: string) {
      if (id) {
        Storage.setCookie('_miniOpenId', id)
        Storage.setCookie('_wx_authid', id)
        this.miniOpenId = id
      }
    },
    setLightUid(id: string) {
      if (id) {
        Storage.setCookie('_lightUid', id)
        this.lightUid = id
      }
    },
    setWxOpenId(id: string) {
      if (id) {
        Storage.setCookie('_wxOpenId', id)
        this.wxOpenId = id
      }
    },
    // 清除用户身份
    cleanStorage() {
      this.uid = ''
      this.token = ''
      this.mobile = ''
      Storage.removeCookie('_uid')
      Storage.removeCookie('_token')
      Storage.removeCookie('_mobile')
      Storage.removeCookie('_userInfo')
    },
    // 签名失败、mid切换
    cleanSignStorage() {
      this.signId = ''
      Storage.removeCookie('_signId')
      this.miniOpenId = ''
      Storage.removeCookie('_miniOpenId')
      Storage.removeCookie('_wx_authid')
      this.wxAppid = ''
      this.lightUid = ''
      Storage.removeCookie('_lightUid')
    },
    /**
     * 退出登录，后端需解除用户关联openid、miniopenid、redis _token删除
     * 不解绑就会出现根据openid自动登录的情况
     */
    logOut() {},
    // 公众号appid
    setWxAppid(id: string) {
      if (id) {
        this.wxAppid = id
      }
    },
    // 获取微信公众号appid
    async getWxAppid() {
      const appStore = useAppStore()
      return new Promise<any>(async (resolve) => {
        let appid = ''
        if (this.wxAppid) {
          return resolve(this.wxAppid)
        }
        const res = await axios({
          url: '/api/home/MP/GetWxConfig?_type=5',
          data: {
            MallID: appStore.mid,
            SigUrl: location.href,
          },
        })
        if (res.m === 1) {
          appid = res.d.appid
          this.setWxAppid(appid)
        }
        resolve(appid)
      })
    },
    // getCode
    wxGetCode() {
      const appStore = useAppStore()
      return new Promise<any>(async (resolve) => {
        const wxAppid = await this.getWxAppid()
        let u = encodeURIComponent(location.href)
        const url = `https://open.weixin.qq.com/connect/oauth2/authorize?appid=${wxAppid}&redirect_uri=${u}&response_type=code&scope=snsapi_base&state=login&component_appid=${appStore.envConfig.componentAppid}#wechat_redirect`
        // @ts-ignore
        const params = new URL(window.document.location).searchParams
        // 兜底处理，有时出现其他appid，导致code无效
        if (params.get('appid') !== wxAppid) {
          // 清除URL中的旧参数
          const currentUrl = new URL(decodeURIComponent(u))
          currentUrl.searchParams.delete('code')
          currentUrl.searchParams.delete('state')
          currentUrl.searchParams.delete('appid')
          u = encodeURIComponent(currentUrl.href)
          location.replace(url)
          return
        }
        const AuthCode = params.get('code')
        if (AuthCode) {
          if (params.get('state') === 'login') {
            return resolve(AuthCode)
          }
          resolve(false)
        } else {
          location.replace(url)
        }
      })
    },
    // 微信公众号自动登录
    async wxH5LoginPost(authCode: string) {
      const appStore = useAppStore()
      return new Promise<void>(async (resolve) => {
        if (!authCode) {
          return resolve()
        }
        const { d, m } = await axios({
          url: '/api/user/Wechat/LoginByAuthCode',
          data: {
            MallID: appStore.mid,
            AuthCode: authCode,
          },
        })
        if (m === 1 || m === 328) {
          // 取不到用户时，清除垃圾缓存
          if (!d.Token) {
            this.cleanStorage()
          }
          this.setMobile(d.Mobile)
          this.setSignId(d.SignID)
          this.setUid(d.UID)
          d.Token && this.setToken(`${d.Token},${d.ProjectType}`)
          this.setMnOpenId(d.OpenID)
          //todo应该接口包好返回lightuid
          await this.getLightUid()
        }
        resolve()
      })
    },
    async getLightUid() {
      const appStore = useAppStore()
      let _lightUid = this.lightUid
      return new Promise<any>(async (resolve) => {
        if (_lightUid) {
          return resolve(_lightUid)
        }
        const res = await axios({
          url: '/a/liteapp/api/identitys/GetLightUID',
          data: {
            MallID: appStore.mid,
            APPUUID: this.miniOpenId,
          },
        })
        if (res.m === 1) {
          _lightUid = res.d.LightUID
          this.setLightUid(_lightUid)
        }
        resolve(_lightUid)
      })
    },
  },
})
