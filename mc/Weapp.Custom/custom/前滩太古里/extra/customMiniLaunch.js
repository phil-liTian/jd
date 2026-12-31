const common = require('../utils/common') //git
const locator = require('./mapUtils/locator');
var launchUtil = {
  data: {
    app: {}
  },
  /**
   * app对象是
   */
  execute: function (app) {
    launchUtil.data.app = app;
    launchUtil.initWithExtJson(app);
    launchUtil.setCommonValue(app);
  },
  setCommonValue: function (app) {
    /* GMService: 获取自定义标题栏高度 */
    wx.getSystemInfo({
      success: (e) => {
        app.globalData.statusBar = e.statusBarHeight;
        let capsule = wx.getMenuButtonBoundingClientRect();
        if (capsule) {
          app.globalData.customBar =
            capsule.bottom + capsule.top - e.statusBarHeight + 4;
        } else {
          app.globalData.customBar = e.statusBarHeight + 54;
        }
      }
    });
    locator.registerAccelerometer(() => {
      let pages = getCurrentPages();
      return pages[pages.length - 1];
    });
    locator.registerGyroscope(() => {
      let pages = getCurrentPages();
      return pages[pages.length - 1];
    });
    locator.registerCompass(() => {
      let pages = getCurrentPages();
      return pages[pages.length - 1];
    });
  
  },
  /**
   * 初始化extjson
   */
  initWithExtJson: function (app) {
    if (app) {
      common.extend(app.globalData, {
        //第三方游戏
        openid: '',
        gmscheck: false,
        gmsroot: '/gmservice/',
        gmshome: '/gmservice/home',
        gmsid: 'gms-t7ydasv36h2g',
        arpkey: '7f0670302544646a7648c63adc51431e',
        arpsecret: 'arp-knhlxor0zy4p8jgw',
      })
      app.group= 'QTTGL_SH'
    }
    console.log(app, "app.globalData")
  },
};
module.exports = {
  execute: launchUtil.execute
};