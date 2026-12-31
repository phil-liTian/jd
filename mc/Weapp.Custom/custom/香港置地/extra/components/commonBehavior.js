import common from '../../utils/common'
import { requestSubscribeMessage } from '../../utils/page/msgTemplate.js'
import { dealWidthImage } from '../extraUtils/extraUtils'
export default Behavior({
  ...common,
  data: { jifen: getApp().globalData.jifen },
  methods: {
    dealWidthImage,
    loop () {},
    getUid () {
      return common.getCookie('_uid') || ''
    },
    // 跳转链接
    gotoPage (e) {
      const { url, type,routeType,routetype } = e.currentTarget.dataset
      if (url) {
        const queryObj = common.queryStringToObj(url.split('?')?.[1]) || {}
        if(queryObj.callPhone) {
          wx.makePhoneCall({
            phoneNumber:queryObj.callPhone,
          })
          return
        }
        common.goRoutePage(url, type || routetype || routeType || 'navigateTo', false, this.needAuth)
      }
    },
    tapProxy (e) {
      if (e.currentTarget.dataset) {
        // 动作埋点
        if (e.currentTarget.dataset.eventarg) {
          try {
            common.saAddEventArg(e.currentTarget.dataset)
          } catch  (ex) {
            console.log(ex)
          }
        }
        // 消息订阅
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
