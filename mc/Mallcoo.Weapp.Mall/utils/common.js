const dateUtil = require('./util/dateUtil.js')
const imgUtil = require('./util/imgUtil.js')
const urlUtil = require('./util/urlUtil.js')
const util = require('./util/util.js')
const route = require('../utils/route/route.js')
const netUtil = require('./util/netUtil.js')
const mobileUtil = require('./util/mobile.js')
const checkIDCardUtil = require('./util/checkIDCard.js')
const logUtil = require('../utils/log/log.js')
const switchMallUtil = require('../utils/auth/switchMall.js')
const statistics = require('../utils/statistics/statistics.js')
const lightUser = require('./userInfo/lightUser.js')
const msgTemplate = require('./page/msgTemplate.js')
const device = require('./util/device.js')
const slideUtil = require('./util/slideUtil.js')
const locationUtil = require('./util/locationUtil.js')

module.exports = {
  /** dateUtil */
  formatTime: dateUtil.formatTime,
  dateFormat: dateUtil.dateFormat,
  formatNumber: dateUtil.formatNumber,
  judgeDate: dateUtil.judgeDate,
  getDay: dateUtil.getDay,
  getTimePeriod: dateUtil.getTimePeriod,
  getAgeByBirthday: dateUtil.getAgeByBirthday,

  /** imgUtil */
  formatImgUrl: imgUtil.formatImgUrl,
  formatRichText: imgUtil.formatRichText,
  getAvatar: imgUtil.getAvatar,
  dateSlotFromat: dateUtil.dateSlotFromat,
  imgPreview: imgUtil.imgPreview,
  //uploadBaseURL: imgUtil.uploadBaseURL,
  img_folder: imgUtil.img_folder,
  uploadBase64: imgUtil.uploadBase64,
  formatPxToRpx: imgUtil.formatPxToRpx,
  setWxImageToBase64Url: imgUtil.setWxImageToBase64Url,
  getCompressWxImage: imgUtil.getCompressWxImage,
  checkImageFit: imgUtil.checkImageFit,
  getUploadImageData: imgUtil.getUploadImageData,
  /** urlUtil */
  matchUrl: urlUtil.matchUrl,
  getQueryString: urlUtil.getQueryString,
  queryStringToObj: urlUtil.queryStringToObj,
  objToQueryString: urlUtil.objToQueryString,
  getShareUrl: urlUtil.getShareUrl, //获取分享地址
  /** util */
  showToast: util.showToast,
  errMsg: util.errMsg,
  extend: util.extend,
  copy: util.copy,
  isNullOrEmpty: util.isNullOrEmpty,
  isPwd: util.isPwd,
  isMobile: util.isMobile,
  isEmail: util.isEmail,
  isSpecialChars: util.isSpecialChars,
  isCardNo: util.isCardNo,
  isCardNoForHK: util.isCardNoForHK,
  isPassPortCard: util.isPassPortCard,
  isHKMacaoCard: util.isHKMacaoCard,
  isTaiwanCard: util.isTaiwanCard,
  isOfficerCard: util.isOfficerCard,
  getLocation: util.getLocation,
  priceToYuan: util.priceToYuan,
  signFigures: util.signFigures,
  getIP: util.getIP,
  //新增wxopenid的相关操作
  getWxOpenId: util.getWxOpenId,
  setWxOpenId: util.setWxOpenId,
  removeWxOpenId: util.removeWxOpenId,
  Guid: util.Guid,
  getcode: util.getcode,
  getcodeSync: util.getcodeSync,
  setCookie: util.setCookie,
  setCookieMinute: util.setCookieMinute,
  getCookie: util.getCookie,
  removeCookie: util.removeCookie,
  throttle: util.throttle,
  scanQRCode: util.scanQRCode,
  checkIntegral: util.checkIntegral,
  getDistance: util.getDistance,
  getInternationalMobile: util.getInternationalMobile,
  htmlEnCode: util.htmlEnCode,
  htmlDeCode: util.htmlDeCode,
  numFormat: util.numFormat,
  numSeparateFormat: util.numSeparateFormat,
  hexToRgba: util.hexToRgba,
  scrollHeaderBg: util.scrollHeaderBg,
  hexify: util.hexify,
  handleOrignalData: util.handleOrignalData,
  transformObjectPropertyFirstWordToUpperCase: util.transformObjectPropertyFirstWordToUpperCase,
  queryElementInfoSync: util.queryElementInfoSync,
  strWrap: util.strWrap,
  deepDecodeURIComponent: util.deepDecodeURIComponent,
  /**route */
  goRoutePage: route.goRoutePage,
  goHomePage: route.goHomePage,
  goAuthPage: route.goAuthPage,
  goAuthPageParamter: route.goAuthPageParamter,
  addParametsForLoginAndOpencard: route.addParametsForLoginAndOpencard,
  /**netUtil */
  invokeAPI: netUtil.invokeAPI,
  getAuthToken: netUtil.getAuthToken,
  isLogin: netUtil.isLogin,
  getUid: netUtil.getUid,
  getNetType: netUtil.getNetType,
  removeUserCookie: netUtil.removeUserCookie,
  setUserCookie: netUtil.setUserCookie,
  /**mobileUtil */
  mobileDimmed: mobileUtil.mobileDimmed,
  /**checkIDCardUtil */
  checkIDCard: checkIDCardUtil.checkCard,
  /**log */
  logError: logUtil.logError,
  getErrors: logUtil.getErrors,
  logInfo: logUtil.logInfo,
  logWarn: logUtil.logWarn,
  /**switchmall */
  switchMall: switchMallUtil.switchMall,
  /**statistics */
  saSetPageData: statistics.setPageData,
  saAddEventArg: statistics.addEventArg,
  saSetUtmData: statistics.setUtmData,
  saTrackOpts: statistics.trackOpts,
  /**lightUser */
  getLigthUID: lightUser.getLigthUID,
  getLigthUIDSync: lightUser.getLigthUIDSync,
  /**msgTemplate */
  requestSubscribeMessageByMsgkey: msgTemplate.requestSubscribeMessageByMsgkey,
  getSubscribeMessageAuth: msgTemplate.getSubscribeMessageAuth,
  getDeviceId: device.getDeviceId,
  setTimeDiff: dateUtil.setTimeDiff,
  getServerTime: dateUtil.getServerTime,
  /**slideUtil 新版图形验证码接口 */
  formatSlideRequestUrl: slideUtil.formatSlideRequestUrl,
  /**locationUtil */
  gcj02tobd09: locationUtil.gcj02tobd09,
  bd09togcj02: locationUtil.bd09togcj02,
  getLocationPoint: locationUtil.getLocationPoint,
}
