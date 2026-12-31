import { MallPay } from 'ep-open-tool-mini'

const myMixin = {
  data() {
    return {
      loadedPlugin: false,
      isOpenAuthPlugin: false,
    }
  },
  onLoad() {
    // #ifdef MP-ALIPAY
    this.loadIdentityPaymentPlugins()
    // #endif
  },
  methods: {
    loadIdentityPaymentPlugins(cb) {
      if (!my.canIUse('plugin.dynamic') && !my.isIDE) {
        uni.showModal({
          title: '提示',
          content: '当前版本较低，拉取支付插件失败，请升级应用后重试',
          cancelText: '取消',
          confirmText: '立即升级',
          success: (res) => {
            if (res.confirm) {
              my.ap && my.ap.updateAlipayClient && my.ap.updateAlipayClient()
            }
          },
        })
      } else {
        my.loadPlugin({
          plugin: '2021003148647429@*',
          success: () => {
            this.loadedPlugin = true
            cb && cb()
          },
          fail: () => {
            this.loadedPlugin = false
            this.$common.showToast('拉取支付插件失败，请重试')
          },
        })
      }
    },
    // 判断是否可发起支付
    checkCanUsePay(isAliSCF) {
      if (isAliSCF) {
        if (this.platform === 'mp-alipay') return true
      } else {
        if (this.platform === 'mp-weixin' || (this.platform === 'h5' && this.isInsideWechat)) return true
      }
      return false
    },
    // 发起支付
    async openMallcooPay(options) {
      let isError = false
      switch (options.extra.channel) {
        case 0:
          if (this.platform === 'mp-weixin' || (this.platform === 'h5' && this.isInsideWechat)) {
            this.$refs.popPay.accquireOrderInfo(options.id)
          } else {
            isError = true
          }
          break
        case 1:
          if (this.platform === 'mp-alipay') {
            if (options.extra.checkSCFUserAuth) {
              // 下单前需要再校验一次用户是否授权
              try {
                const res = await this.$axios({
                  url: 'api/mallcoopay/MallPay/GetSCFUserAuth',
                  data: {
                    MallID: this.mid,
                    AliUID: this.miniOpenId,
                  },
                })
                if (res?.m === -1 || (res.m === 1 && !res?.d?.IsAgree)) {
                  this.$common.showToast('用户未授权, 请刷新页面后重试')
                  return
                }
              } catch (e) {}
            }
            if (!this.loadedPlugin) {
              this.loadIdentityPaymentPlugins(() => {
                this.mallPayGotoPay(options)
              })
            } else {
              this.mallPayGotoPay(options)
            }
          } else {
            isError = true
          }
          break
        default:
          isError = true
          break
      }
      if (isError) {
        this.$common.showToast('当前环境不支持支付此订单')
      }
    },
    // 商场付支付跳转组件
    mallPayGotoPay(options) {
      // #ifdef MP-ALIPAY
      // eslint-disable-next-line no-undef
      const plugin = requirePlugin('dynamic-plugin://2021003148647429')
      plugin.goToPay({
        payParams: {
          subBizSceneCode: 'COMMON',
          bizSceneCode: 'MALL_PAY',
          payType: 'PAYCODE', // 扫一扫：'SCAN'；付款码：'PAYCODE'
          bizNo: options.id,
        },
        onPaySuccess: () => {
          options.success && options.success()
        },
        onPayFail: () => {
          // 支付失败/中断
          options.fail && options.fail({ errMsg: '发起支付失败' })
        },
        onError: ({ resultCode, resultMessage }) => {
          // resultCode: 4000-系统异常，4001-系统异常用户取消，6001-用户拒绝授权地理位置权限
          options.fail && options.fail({ errMsg: resultMessage || '发起支付失败' })
        },
      })
      // #endif
    },
    mallUserAuthorize(flowId) {
      if (this.isOpenAuthPlugin) return
      this.isOpenAuthPlugin = true
      // 商场付用户授权组件
      MallPay.userAuthorize({
        authorizeParams: {
          subBizSceneCode: 'COMMON',
          bizSceneCode: 'MALL_PAY',
          flowId,
        },
        // 用户授权成功处理
        onSuccess: () => {
          // this.$common.showToast('用户授权成功')
        },
        // 用户授权失败处理函数
        onError: ({ resultCode, resultMessage }) => {
          // resultCode: 4000-系统异常，4001-系统异常用户取消，6001-用户拒绝授权
          // this.$common.showToast('用户授权失败，请稍后再试')
          this.$showModal({
            title: '提示',
            content: `当前交易需要用户授权后才能进行交易`,
            showCancel: false,
            success: (res) => {
              if (res.confirm) {
                this.isOpenAuthPlugin = false
                this.mallUserAuthorize(flowId)
              }
            },
          })
        },
      })
    },
    // 先获取令牌，再进行授权
    async mallPayUserAuthorize() {
      const res = await this.$axios({
        url: 'api/mallcoopay/MallPay/GetSCFUserAuth',
        data: {
          MallID: this.mid,
          AliUID: this.miniOpenId,
        },
      })
      if (res?.m === -1 || (res.m === 1 && !res?.d?.IsAgree)) {
        this.applyUserAuth()
      }
    },
    async applyUserAuth() {
      const res = await this.$axios({
        url: 'api/mallcoopay/MallPay/ApplySCFUserAuth',
        data: {
          MallID: this.mid,
          AliUID: this.miniOpenId,
        },
      })
      if (res.m === 1 && res.d) {
        const { FlowID, FlowType } = res.d
        this.mallUserAuthorize(FlowID, FlowType)
      } else if (res.m === -1) {
        this.$showModal({
          title: '提示',
          content: `当前交易需要用户授权后才能进行交易`,
          showCancel: false,
          success: (res) => {
            if (res.confirm) {
              this.applyUserAuth()
            }
          },
        })
      }
    },
  },
}

export default myMixin
