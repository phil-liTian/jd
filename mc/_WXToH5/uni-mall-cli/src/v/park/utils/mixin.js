import util from './index'
import { mapGetters } from 'vuex'

const myMixin = {
  data() {
    return {
      pidD: -1,
      mFwsName: 'MCOpendID',
      mFwsExp: 90,
      mFWSUrl: '',
      wxPathDefault: '/pages/route/index',
      wxUnAuthDefault: '/pages/index/index',
      dProvice: '京',
    }
  },
  onLoad() {
    // 服务商相关配置数据
    if (this.openMcOpenID) {
      const currePageUrl = this.domain.slice(0, -1) + this.$Route.fullPath
      this.mFWSUrl = `${this.domain}v/park/oauth/fwsidentity?fromurl=${encodeURIComponent(currePageUrl)}`
    }
  },
  computed: {
    isLogin() {
      return !!this.$store.getters.token
    },
    ...mapGetters(['platform', 'domain', 'isInsideWechat', 'mid']),
    openMcOpenID() {
      // 微信小程序或者微信H5支持微信服务商授权
      return this.platform === 'mp-weixin' || (this.platform === 'h5' && this.isInsideWechat)
    },
  },
  filters: {
    getPlateNoSplite(plateNo, index) {
      let str1 = ''
      let str2 = ''
      if (plateNo.length < 2) {
        str1 = plateNo
        str2 = ''
      } else {
        str1 = plateNo.slice(0, 2)
        str2 = plateNo.slice(2)
      }
      if (index === 0) {
        return str1
      } else if (index === 1) {
        return str2
      }
    },
  },
  methods: {
    gotoLogin(e) {
      const urlFirst = decodeURIComponent(this.pageUrl) || `${this.domain}v/park/index/index?mid=${this.mid}`
      const url = urlFirst.split('#')[0]
      const hash = urlFirst.split('#')[1]
      const suffix = `_ops_id=5&_ops_data=${encodeURIComponent(e?.currentTarget.dataset._ops_data || '')}`
      let gotourl = !this.$common.isNullOrEmpty(url.match(/\?.*/)) ? `${url}&${suffix}` : `${url}?${suffix}`
      gotourl = hash ? `${gotourl}#${hash}` : gotourl
      this.$common.goAuthPage({ url: gotourl })
    },
    gotoParkErrorPage({ pid = '', msg = '', routeType = 'push', paramsStr = '' }) {
      /**
       * 编码两次：兼容url中有换行符号无法解码的情况
       * */
      this.$nextTick(() => {
        this.$common.goRoutePage({
          url: `/v/park/error/error?pid=${pid}&msg=${encodeURIComponent(encodeURIComponent(msg))}${paramsStr}`,
          routeType,
        })
      })
    },
    async getMcOpendID(cb, get = true) {
      if (this.canSetMcOpendID(cb) || !get) return
      const res = await this.$axios({
        url: 'api/park/BindCar/GetParkAuthConfig',
        data: {
          MallID: this.mid,
          ParkID: this.pid,
        },
      })
      if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
        const result = res.d
        if (result.IsSupportNoPwdPay && result.AuthChannels?.length && (result.AuthChannels.includes(2) || result.AuthChannels.includes(7))) {
          if (!this.canSetMcOpendID(cb)) {
            this.$nextTick(() => {
              this.$common.goRoutePage({
                url: this.mFWSUrl,
                isH5: true,
              })
            })
          }
        }
      }
    },
    canSetMcOpendID(cb) {
      const mCOpendID = this.$common.getCookie(this.mFwsName) || this.oMCOpendID || ''
      if (mCOpendID != '') {
        if (this.oMCOpendID != '') {
          this.$common.setCookie(this.mFwsName, this.oMCOpendID, this.mFwsExp)
        }
        typeof cb === 'function' && cb(mCOpendID)
        return true
      }
      return false
    },
  },
}

export default myMixin
