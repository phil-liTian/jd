module.exports = {
  getDeviceId: getDeviceId
}

//此处使用的deviceId是使用不过期缓存来实现的，如果缓存被删除就使用新的了
function getDeviceId() {
  var common = require("../common");
  var deviceId = common.getCookie("_deviceId");
  if (!deviceId) {
    deviceId = common.Guid.newGuid().toString("N")
    common.setCookie("_deviceId", deviceId);
  }
  return deviceId;
}

