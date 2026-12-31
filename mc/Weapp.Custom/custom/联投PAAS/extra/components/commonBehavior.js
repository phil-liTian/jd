import common from '../../utils/common'
import { requestSubscribeMessage } from '../../utils/page/msgTemplate.js'
import { dealWidthImage } from '../extraUtils/extraUtils'
import sensors from '../../lib/sensorsdata.es6.full.js'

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
      const { url, type,routeType,routetype, refid, iconname, name, id, eventarg } = e.currentTarget.dataset
      if (url) {
        if ( sensors ) {
          // sensors.track('$MPClick', {
          //   elementName: e.currentTarget.dataset.name || '未知按钮', // 按钮名称（从 wxml 传参）
          //   pagePath: getCurrentPages().pop().route, // 当前页面路径
          //   clickTime: new Date().getTime(),
          // })
          sensors.track('$MPClick', {
            page_ref_name: iconname || name || '未知按钮', // 按钮名称（从 wxml 传参）
            page_ref_id: refid || eventarg || '',
            pagePath: getCurrentPages().pop().route, // 当前页面路径
            clickTime: new Date().getTime(),
            $element_id: id,
            $element_eventname: 'tap',
          })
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
