export const wxbusinesscircle = {
  props: ['messages'],
  data() {
    return {
      jifen: this.$store.getters.ext.jifen,
      wxMchId: '',
    }
  },
  methods: {
    initwx() {
      const pluginVersion = '1.9.6'
      const version = uni.getSystemInfoSync().SDKVersion
      if (this.compareVersion(version, pluginVersion) >= 0) {
        //获取商圈商户号
        this.getWxMchInfo()
      } else {
        // 如果希望用户在最新版本的客户端上体验您的小程序，可以这样子提示
        this.$showModal({
          title: '提示',
          content: '当前微信版本过低，无法使用该功能，请升级到最新微信版本后重试。',
          success: () => {
            this.$common.goHomePage() //跳转首页
          },
        })
      }
    },
    //获取微信商圈商户号
    async getWxMchInfo() {
      const res = await this.$axios({
        url: 'api/pay/mppay/GetWxMchInfo',
        data: {
          MallId: this.$store.getters.mid,
        },
      })
      if (res.m === 1) {
        this.wxMchId = res.d.MchId
        this.applyWxBusinessCircle()
      } else {
        this.$showModal({
          title: '提示',
          content: '未配置商圈商户号',
          confirmText: '确认',
          success: (res) => {
            if (getCurrentPages().length > 1) {
              this.$common.goBack()
            } else {
              this.$common.goHomePage()
            }
          },
        })
      }
    },

    //同意微信商圈插件能力
    async applyWxBusinessCircle() {
      //判断用户是否登录，如果非登录就跳转登录
      const wxminiOpenid = this.$store.getters.miniOpenId
      if (!this.token || !wxminiOpenid) {
        //跳转登录页面
        this.$common.goAuthPage()
        return
      }

      //判断用户是否会员，如果非会员就跳转开卡流程
      const res = await this.$axios({
        url: 'api/user/user/GetMallCardInfo',
        data: {
          MallID: this.$store.getters.mid,
        },
      })
      if (res.m === 1) {
        //已经开卡
        this.signOfflineUserAuth()
      } else {
        //如果没有会员卡的话，就跳转到开卡页面
        if (res.m === 403) {
          this.gotoOBC()
        } else {
          uni.showToast(res.e)
        }
      }
    },
    async signOfflineUserAuth() {
      const res = await this.$axios({
        url: 'api/pay/OfflineAccount/SignOfflineUserAuth',
        data: {
          MallID: this.$store.getters.mid,
          OffLinePayChannel: 2,
          OpenId: this.$store.getters.miniOpenId,
          AppId: this.$store.getters.appId,
        },
      })
      if (res.m === 1) {
        const PluginName = 'businessCirclePlugin'
        const wxminiOpenid = this.$store.getters.miniOpenId
        // eslint-disable-next-line no-undef
        const myPluginInterface = requirePlugin(PluginName)
        myPluginInterface.getLocation(wxminiOpenid).then((res) => {
          const openUrl = 'plugin://' + PluginName + '/index?openid=' + wxminiOpenid + '&mch_id=' + this.wxMchId
          wx.navigateTo({
            url: openUrl,
          })
        })
      } else {
        uni.showToast(res.e)
      }
    },
    //检查版本号
    compareVersion(v1, v2) {
      v1 = v1.split('.')
      v2 = v2.split('.')
      const len = Math.max(v1.length, v2.length)

      while (v1.length < len) {
        v1.push('0')
      }
      while (v2.length < len) {
        v2.push('0')
      }
      for (let i = 0; i < len; i++) {
        const num1 = parseInt(v1[i])
        const num2 = parseInt(v2[i])

        if (num1 > num2) {
          return 1
        } else if (num1 < num2) {
          return -1
        }
      }
      return 0
    },
  },
}
