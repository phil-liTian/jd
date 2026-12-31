const master = require('../utils/app/master.js')
var common = require("../utils/common.js");
var siteCommon = require("../utils/config/site.js");
Page(
  master.build({
    data: {},
    onLoad: function (options) {
      var url = decodeURIComponent(options.pageUrl).replace("mallcoo.", "")
      if (!options.third_id) {
        url = `https://guide-lite.aibee.cn/v6/#/guideV2?place_id=802&group=DJ_BJ&sensor_source=integratedMP&isH5=true&ar_env=version&navi_env=&sdk_version=v4&image_channel=1&store_id=84124&lang=zh-cn`;
      }
      console.log("================================")
      console.log(url)
      console.log("================================")
      common.goRoutePage(url, "redirectTo")
    },
  }),
)