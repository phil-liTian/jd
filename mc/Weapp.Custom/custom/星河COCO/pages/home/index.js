import master from '../../utils/app/master'
import common from '../../utils/common'
Page(master.build({
  data: {},
  onShow: function () {
    common.goRoutePage(getApp().globalData.homePageUrl ,'reLaunch')
  },
}))
