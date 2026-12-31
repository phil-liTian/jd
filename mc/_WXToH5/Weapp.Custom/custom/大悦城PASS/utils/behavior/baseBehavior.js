
const common = require('../common.js')
import sensors from '../../lib/sensorsdata.es6.full' 
const { getMessageTemplate, requestSubscribeMessage, requestSubscribeMessageByMsgkey } = require('../page/msgTemplate.js') // 订阅消息模板

module.exports = Behavior({
  ready: function () {
    // 加载订阅消息模板
    getMessageTemplate(this)
  },
  methods: {
    //这边代理方法供全局的动作埋点和接入消息中心使用
    tapProxy: function (e) {
      if (e.currentTarget.dataset) {
        let { eventarg, eventargs, msgkey, tap, iconname, name, refid, id } = e.currentTarget.dataset
        //动作埋点
        if (!!eventarg || !!eventargs) {
          try {
            common.saAddEventArg(e.currentTarget.dataset)
          } catch (ex) { }
        }

        sensors.track('$MPClick', {
          page_ref_name: iconname || name || '未知按钮', // 按钮名称（从 wxml 传参）
          page_ref_id: refid || eventarg || '位置id',
          pagePath: getCurrentPages().pop().route, // 当前页面路径
          clickTime: new Date().getTime(),
          $element_id: id,
          $element_eventname: 'tap',
        })
        //消息订阅
        if (!!msgkey) {
          try {
            requestSubscribeMessage(e, this)
          } catch (ex) { }
        } else {
          this[tap].call(this, e)
        }
      }
    },
    // 全局手动通过template订阅消息模板
    requestSubscribeMessageByMsgkey: function (msgkey) {
      return requestSubscribeMessageByMsgkey({ msgkey }, this)
    },
  },
})