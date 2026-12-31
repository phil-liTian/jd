//app.js
var mallID = 0
var callbackurl2 = '../identity/identity' //授权地址
const structs = require('/utils/struts/struts.js')
const common = require('/utils/common.js')
const log = require('./utils/log/log.js')
let plugin = null
try{
  plugin = requirePlugin('tdfp-plugin')
}catch(e) {
  
}


App({
  // 真的就这一行
  require: function ($uri) { return require($uri) },
  globalData: {
    appId: undefined,
    mallId: mallID,
    callbackurl2: callbackurl2,
    domain: undefined,
    statusBarHeight: '',
    domain_res: undefined,
    windowHeight: '',
    defaultImgUrl: 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg',
    tracker: null,
    // 兼容async
    regeneratorRuntime: require('./lib/runtime'),
    fromToken: undefined,
    fromMallId: undefined,
    fromMobile: undefined,
    _fmOpt: {
      partnerCode: 'cbdc', // 请填入您的partner code
      appName: 'abc', // 请填入您的app name 同一个公司的不同小程序请填入不同的AppName
      channel:'maoku_applet', // 请填入您的channel 用于区分渠道
    },
  },

  /**
   * 监听小程序初始化
   */
  onLaunch: function (options) {
    //对masterjs注入不同的时间来完成功能
    const master = require('./utils/app/master.js')
    //这边加载struts.js的配置
    //极力不推荐往this中添加方法和变量，推荐写在自己的js中，如果是
    structs.init(this, master)
    if (options && options.query && options.query.changeMid && options.query.changeMid != this.globalData.mallId) {
      this.globalData.mallId = options.query.changeMid
      common.setCookie('selectMallId', options.query.changeMid)
    }
    log.logInfo(`app-options:${JSON.stringify(options)}`,1,options.path,'',200,this.globalData.mallId)
    if(plugin) {
      let fmagent = new plugin.FMAgent(this.globalData._fmOpt)
      fmagent?.init()
    }
  },
  onReady:function (){
  },
  onShow: function (options) {
    this.globalData.redirectUrl = options.query.redirectUrl
  },
})