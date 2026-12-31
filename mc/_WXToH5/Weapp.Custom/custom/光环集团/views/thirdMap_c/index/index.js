const master = require('../../../utils/app/master.js')
var common = require('../../../utils/common.js')
Page(
  master.build({
    data: {},
    onLoad: function (options) {
      if (options.type === 'aibee') {
        var url = ''
        if (options.third_id) {
          url = `${getApp().globalData.domain}/v/thirdMap/index/index?mid=${getApp().globalData.mallId}&project_id=${options.project_id}&third_id=${options.third_id}`
        } else {
          url = `${getApp().globalData.domain}/v/thirdMap/index/index?mid=${getApp().globalData.mallId}&project_id=${options.project_id}&guide_type=guideLite`
        }
        common.goRoutePage(url, 'redirectTo')
      }
    },
  })
)