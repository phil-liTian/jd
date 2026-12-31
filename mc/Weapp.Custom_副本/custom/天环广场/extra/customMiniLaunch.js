const locator = require('./mapUtils/locator');
const common = require('../utils/common') //git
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
    //解决accelerometer、gyroscope、compass回调函数无法停止的问题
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
        socket: null,
        acclermeterList: [],
        gyroscopeList: [],
        beaconsList: [],
        compassList: [],
        mallList: []
      })
      // 必填 定义组，映射商场、停车场 比如AIBEE
      app.group='TIANHUAN_GZ'
      app.project_id='TIANHUAN_GZ'
      app.h5_domain='https://guide-sop.aibee.cn/zhongguancunno1-v2/#/select-shop'
      app.h5_navigation= 'https://guide-sop.aibee.cn/zhongguancunno1-v2/#/omap'
      app.request_domain='https://vr-parccentral.aibee.cn/tianhuan-gz/vr-conf'
      //app.track = track;
    }
    console.log(app,"app.globalData")
  },
};
module.exports = {
  execute: launchUtil.execute
};