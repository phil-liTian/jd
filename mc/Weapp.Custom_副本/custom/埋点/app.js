//app.js
var mallID = 0
var callbackurl2 = '../identity/identity' //授权地址
const structs = require('/utils/struts/struts.js')
const common = require('/utils/common.js')
import sensors from './lib/sensorsdata.es6.full.js'

App({
  // 真的就这一行
  require: function ($uri) {
    return require($uri)
  },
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
    // 配置初始化参数
    sensors.init({
      name: 'sensors',
      server_url: `${this.globalData.domain}api/track/third/party/sensorsdata`,
      // server_url: `${'http://track-cdp-t.mallcoo.cn/' || this.globalData.domain}third/party/sensorsdata`,
      // 全埋点控制开关
      autoTrack: {
        appLaunch: true, // 默认为 true，false 则关闭 $MPLaunch 事件采集
        appShow: true, // 默认为 true，false 则关闭 $MPShow 事件采集
        appHide: true, // 默认为 true，false 则关闭 $MPHide 事件采集
        pageShow: true, // 默认为 true，false 则关闭 $MPViewScreen 事件采集
        pageShare: true, // 默认为 true，false 则关闭 $MPShare 事件采集
        mpClick: true, // 默认为 true，false 则开启 $MPClick 事件采集
        mpFavorite: true, // 默认为 true，false 则关闭 $MPAddFavorites 事件采集
        pageLeave: true, // 默认为 true，false true 则开启 $MPPageLeave事件采集
      },
      autotrack_exclude_page: { pageShow: common.getDetailPages() },
      // 是否允许控制台打印查看埋点数据(建议开启查看)
      show_log: true,
    })
    sensors.registerApp({
      mall_id: this.globalData.mallId,
      app_name: '测试uid',
      app_id: '698aecc8d3330b3184974f93',
    })
    if (common.getCookie('_uid')) {
      sensors.login('jd_user_12345')
      // sensors.login(common.getCookie('_uid'))
    }
  },
  onReady: function () {},
  onShow: function (options) {
    this.globalData.redirectUrl = options.query.redirectUrl
  },
})
