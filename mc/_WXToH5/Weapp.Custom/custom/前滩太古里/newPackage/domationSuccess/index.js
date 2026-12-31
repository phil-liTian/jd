//logs.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const siteCommon = require('../../utils/config/site.js')

Page(
  master.build({
    data: {
      backgroundValue: 'transparent',
      headDiagram: [],
    },
    onLoad: function(options) {
      this._getCarbonConfig()
    },
    gotoPage() {
      var cookieMobile = common.getCookie(siteCommon.Cookie_Mobile)

      const url = `https://www-garbage-lvdoya-com.mallcoo.co/static/taikoo/taikoo-certificate.html?mobile=${cookieMobile}`
      console.log(url)
      common.goRoutePage(url)
    },
    _getCarbonConfig() {
      const postData = {
        mallID: getApp().globalData.mallId,
        uuid: common.getLigthUID(),
      }
      common.invokeAPI(`${getApp().globalData.domain}api/taikooli/Carbon/GetCarbonConfig`, postData, {
        successCallback: res => {
          console.log('配置', res)
          const headDiagram = res.d.headDiagram.map(element => {
            element = common.formatImgUrl(element, 750, 810, 1, 100, 'png') //头图
            return element
          })
          this.setData({
            headDiagram,
          })
        },
      })
    },
  }),
)
