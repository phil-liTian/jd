var errors = [];
const logPool = require("../log/logPool.js")
const logEntity = require("../log/logEntity.js")
/**
 * 记录异常数据，目前分三种
 * 1：系统异常
 * 2：接口调用出错
 * 3：H5页面访问报错
 * 
 */
const logError = function (error, logType = 1, requestUrl, tracingId = "", status = 200) {
  logToServer(error, 3, logType, requestUrl, tracingId, status);
}

/**
 * 记录日志，目前分三种
 * 1：记录正常日志
 * 2：访问记录，包括H5的访问记录
 * 注：并不是所有的filter都能记录，有版本依赖关系，优先存第一个
 */
const logInfo = function (info, logType = 1, requestUrl = "", tracingId = "", status = 200,mid) {
  logToServer(info, 1, logType, requestUrl, tracingId, status,mid);
}

/**
 * 系统记录警告异常
 * 1：内存不足
 */
const logWarn = function (warn, logType = 1, tracingId = "", status = 200) {
  logToServer(warn, 2, logType, "", tracingId, status);
}

/**
 * 
 * @param {*} msg 记录信息
 * @param {*} level 日志级别，1:正常记录（info）、2警告 warn 、3异常 error 、4严重 fatal 
 * @param {*} logType 系统异常类型,1:页面访问(visit)，2、接口调用(invoke) ，3、系统记录(appRecord)
 * @param {*} tracingId tracingId
 * @param {*} status 接口状态
 */
function logToServer(msg, level, logType, requestUrl, tracingId, status,mid) {
  try {
    var page = getCurrentPages()[getCurrentPages().length - 1];
    var logdto = logEntity.getLogDto(page, msg,mid);
    logdto.logLevel = level;
    logdto.logType = logType;
    logdto.tracingId = tracingId;
    logdto.status = status;
    logdto.requestUrl = requestUrl;
    logPool.enqueue(logdto);
  } catch (ex) {
    console.log(ex);
  }
}

//得到异常数据
const getErrors = function () {
  return errors;
}

module.exports = {
  logError: logError,
  logInfo: logInfo,
  logWarn: logWarn,
  getErrors: getErrors
}