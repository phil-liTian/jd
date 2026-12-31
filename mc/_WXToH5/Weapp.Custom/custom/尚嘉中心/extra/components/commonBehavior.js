import common from '../../utils/common'
import { requestSubscribeMessage } from '../../utils/page/msgTemplate.js'
import { dealWidthImage } from '../extraUtils/extraUtils'
export default Behavior({
  ...common,
  data: { navigationBarHeight: getApp().globalData.statusBarHeight + 44, jifen: getApp().globalData.jifen },
  methods: {
    dealWidthImage,
    loop() {},
    getUid() {
      return common.getCookie('_uid') || ''
    },
    //跳转链接
    gotoPage(e) {
      const { url } = e.currentTarget.dataset
      if (url === 'https://m.mallcoo.cn#scanQRCode') {
        this.scanQRCode()
        return
      }
      if (url) {
        common.goRoutePage(url, e.currentTarget.dataset.type || 'navigateTo')
      }
    },
    scanQRCode() {
      var common = require('../../utils/common.js')
      common.scanQRCode(function(res) {
        common.checkIntegral(res.result, common)
      })
    },
    tapProxy(e) {
      if (e.currentTarget.dataset) {
        //动作埋点
        if (e.currentTarget.dataset.eventarg) {
          try {
            common.saAddEventArg(e.currentTarget.dataset)
          } catch (ex) {
            console.log(ex)
          }
        }
        //消息订阅
        if (e.currentTarget.dataset.msgkey) {
          try {
            requestSubscribeMessage(e, this)
          } catch (ex) {
            console.log(ex)
          }
        } else {
          var tap = e.currentTarget.dataset.tap || 'gotoPage'
          this[tap].call(this, e)
        }
      }
    },
  },
})
