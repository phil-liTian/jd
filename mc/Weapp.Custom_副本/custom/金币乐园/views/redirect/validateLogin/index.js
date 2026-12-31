const master = require('../../../utils/app/master')
const common = require('../../../utils/common')


Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      ...(function (){
        const  {homeUrl} = getApp().globalData
        return {
          homeUrl,
        }
      }()),
    },
    onShow () {
      common.goRoutePage(decodeURIComponent(this.options.callbackUrl || '') ||  this.data.homePageUrl)
    },
  })
)
