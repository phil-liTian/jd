
const common = require("../common.js");
const { getMessageTemplate, requestSubscribeMessage, requestSubscribeMessageByMsgkey } = require('../page/msgTemplate.js'); // 订阅消息模板

module.exports = Behavior({
  ready: function () {
    // 加载订阅消息模板
    getMessageTemplate(this)
  },
  methods: {
    //这边代理方法供全局的动作埋点和接入消息中心使用
    tapProxy: function (e) {
      if (e.currentTarget.dataset) {
        let { eventarg, eventargs, msgkey, tap } = e.currentTarget.dataset
        //动作埋点
        if (!!eventarg || !!eventargs) {
          try {
            common.saAddEventArg(e.currentTarget.dataset);
          } catch (ex) { }
        }
        //消息订阅
        if (!!msgkey) {
          try {
            requestSubscribeMessage(e, this)
          } catch (ex) { }
        } else {
          this[tap].call(this, e);
        }
      }
    },
    // 全局手动通过template订阅消息模板
    requestSubscribeMessageByMsgkey: function (msgkey) {
      return requestSubscribeMessageByMsgkey({ msgkey }, this)
    }
  },
})