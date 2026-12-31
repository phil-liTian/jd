/**微信相关埋点，用于猫酷的日志系统 */
const common = require("../../utils/common.js");
var sa = {};
sa.execute = function (commonData) {
  common.logInfo("", 1);
}

sa.webView = function (pageurl) {
  common.logInfo("", 1);
}

module.exports = sa;