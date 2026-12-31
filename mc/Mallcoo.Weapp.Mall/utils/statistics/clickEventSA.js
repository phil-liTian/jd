/**
 * 小程序点击事件的方法，抽离出来
 * 点击事件有两个触发方式，
 * 1：点击代理传递过来，比较简单只有一个eventargs
 * 2：主动触发的方式，带过来的参数均会带给所有的点击事件，
 * 注：由于所有的点击埋点均会收到这个消息，所以请相关埋点通过标致去区分，防止发错了埋点接收方
 */
var clickEvent = {
  init: function() {
    clickEvent.eventArgs = [];
  },
  //点击事件队列
  eventArgs: [],
  //填入事件要求
  pushEventArg: function(eventInfo) {
    clickEvent.eventArgs.push({ 
      arg: eventInfo
    })
  },


  //这边暂时不考虑高并发的情况
  excuteEvent: function(statistics, commonData) {
    clickEvent.eventArgs.forEach(function(eventArgContext) {
      if (eventArgContext.complete) {
        return;
      }
      eventArgContext.complete = true;
      var sas = statistics;
      if (Array.isArray(sas)) {
        sas.forEach(function(item) {
          try {
            var saItem = require(item);
            saItem.executeEvent&&saItem.executeEvent(commonData, eventArgContext.arg);
          } catch (e) {
            console.log(e);
          }
        });
      }
    });
  }
};
module.exports = {
  init: clickEvent.init,
  excuteClickEvent: clickEvent.excuteEvent,
  pushEventArg: clickEvent.pushEventArg
}