var poolA = [];
var poolB = [];
var isPoolCanUse = true;
var timeSecond = 0;
var logEntity = require("logEntity.js")

var enqueue = function (logDto) {
  var currentPool = getCurrentPool();
  currentPool.push(logDto);
}

var getCurrentPool = function (logDto) {
  var currentPool = getCurrentPool();
  currentPool.push(logDto);
}

var getCurrentPool = function () {
  if (isPoolCanUse) {
    return poolA;
  } else {
    return poolB;
  }
}

//清空pool的时候，将切换另外一个poolB替代pool
var clearPool = function () {
  var currentPool = getCurrentPool();
  if (currentPool.length > 0) {
    var common = require("../../utils/common.js")
    var commomData = logEntity.getCommonData();
    commomData.data = currentPool;
    if (isPoolCanUse) {
      poolA = [];
    } else {
      poolB = [];
    }
    isPoolCanUse = !isPoolCanUse;
    common.invokeAPI(`${getApp().globalData.domain}api/logweb/log`, commomData, {
      successCallbac: function () { },
      errorCallback: function () { },
      noLog: true
    });
  }
}

var poolStarted = false;
var startPool = function () {
  if (!poolStarted) {
    setInterval(function () {
      if (timeSecond == 5) {
        timeSecond = 0;
        clearPool();
      } else {
        timeSecond++;
      }
    }, 1000);
  }
}

module.exports = {
  enqueue: enqueue,
  startPool: startPool
};