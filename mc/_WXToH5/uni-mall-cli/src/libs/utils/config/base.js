function getEnvConfig() {
  const conf = { develop: '-t', pre: '-p', production: '' }
  let env = process.env.VUE_APP_PACKAGE_ENV || 'develop'
  let host = ''
  let domain = '/'
  let img_domain = ''
  let isvAPPID = ''
  let componentAppid = ''
  // #ifdef H5
  const p = window.location.hostname
  if (p.includes('m-base.mallcoo.net')) {
    env = 'production'
  } else if (p.includes('m-t')) {
    env = 'develop'
  } else if (p.includes('-p')) {
    env = 'pre'
  } else {
    env = 'production'
  }
  // #endif

  host = `${process.env.VUE_APP_HOST}`
  domain = `${process.env.VUE_APP_DOMAIN}`
  img_domain = `${process.env.VUE_APP_IMG_DOMAIN}`
  isvAPPID = process.env.VUE_APP_ALI_ISV_APPID
  componentAppid = process.env.VUE_APP_WX_OPEN_THIRD_APPID
  return {
    env,
    host,
    domain,
    isvAPPID,
    img_domain,
    componentAppid,
  }
}

function getSourceConfig() {
  // 支付渠道
  const pay = {
    platformEnum: {
      Android: 2, // APP
      IOS: 2, // APP
      Web: 3, // Web轻应用
      Weixin: 5, // 微信H5
      AliPay: 7, // 支付宝H5
      MPWeixin: 10, // 微信小程序
      CMB: 11, // 招行APP
      MPAlipay: 12, // 支付宝小程序
      MPUnipay: 13, // 云闪付小程序
    },
    getPlatformName() {
      const params = new URL(window.location.href).searchParams
      const _type = params.get('_type')
      const ua = navigator.userAgent.toLowerCase()

      // web轻应用
      let os = 'Web'

      // 微信浏览器
      if (ua.includes('micromessenger')) {
        os = 'Weixin'
      }

      // 支付宝
      if (ua.includes('aliapp')) {
        os = 'AliPay'
      }

      // 招行APP
      if (ua.includes('mpbank')) {
        os = 'CMB'
      }

      // Android
      if (_type === '1' && window.MallcooJavaScriptInterface) {
        os = 'Android'
      }

      // IOS
      if (_type === '2' && window.MallcooJavaScriptInterface) {
        os = 'IOS'
      }

      return os
    },
    getSource() {
      let source = ''
      switch (process.env.VUE_APP_PLATFORM) {
        case 'h5':
          if (window.isInsideWallet) {
            source = this.platformEnum['MPUnipay']
          } else {
            source = this.platformEnum[this.getPlatformName()]
          }
          break
        case 'mp-weixin':
          source = this.platformEnum['MPWeixin']
          break
        case 'mp-alipay':
          source = this.platformEnum['MPAlipay']
          break
      }
      return source
    },
  }

  // 全局配置渠道（HOME键）
  const globalJson = {
    platformEnum: {
      Weixin: 1, // 微信H5
      AliPay: 2, // 支付宝H5
      MPWeixin: 11, // 微信小程序
      MPAlipay: 12, // 支付宝小程序
      MPUnipay: 13, // 云闪付小程序
    },
    getPlatformName() {
      const ua = navigator.userAgent.toLowerCase()

      // web轻应用
      let os = 'Weixin'

      // 微信浏览器
      if (ua.includes('micromessenger')) {
        os = 'Weixin'
      }

      // 支付宝
      if (ua.includes('aliapp')) {
        os = 'AliPay'
      }

      return os
    },
    getSource() {
      let source = ''
      switch (process.env.VUE_APP_PLATFORM) {
        case 'h5':
          if (window.isInsideWallet) {
            source = this.platformEnum['MPUnipay']
          } else {
            source = this.platformEnum[this.getPlatformName()]
          }
          break
        case 'mp-weixin':
          source = this.platformEnum['MPWeixin']
          break
        case 'mp-alipay':
          source = this.platformEnum['MPAlipay']
          break
      }
      return source
    },
  }

  const payDataSource = pay.getSource()
  const globalJsonDataSource = globalJson.getSource()

  return {
    payDataSource,
    globalJsonDataSource,
  }
}

function getSystemInfo() {
  let systemInfo = {}
  try {
    systemInfo = uni.getSystemInfoSync()
  } catch (e) {}
  return systemInfo
}

export default {
  getEnvConfig,
  getSourceConfig,
  getSystemInfo,
}
