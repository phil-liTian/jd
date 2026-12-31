//页面跳转
function gotoWebPage(url) {
  window?.MallcooJavaScriptInterface?.openPage(url)
  handleIOSAPPJSBridge('openPage', { url })
}
//隐藏APP键盘
// function onHiddenKeyBoard() {
//   window?.MallcooJavaScriptInterface?.onHiddenKeyBoard()
// }

//返回首页
/*
 * mid 切换商场的ID(需要切换商场时传)
 */
// function goBackHome(mid) {
//   window?.MallcooJavaScriptInterface?.goBackHome(mid)
//   handleIOSAPPJSBridge('goBackHome', { mid })
// }

//刷新页面
/*
 *@ refreshUrl 为需要刷新的 URL
 */
// function pageRefresh(refreshUrl) {
//   window?.MallcooJavaScriptInterface?.pageRefresh(refreshUrl)
// }
// //后退
// function backPage() {
//   window?.MallcooJavaScriptInterface?.pageExit()
//   handleIOSAPPJSBridge('pageExit', 'pageExit', '')
// }
//打电话
/*
 *@ number 电话号码
 */
function callPhone(number) {
  window?.MallcooJavaScriptInterface?.callPhone(number + '')
  handleIOSAPPJSBridge('callPhone', { phoneNumber: number })
}

//二维码扫描
/*
 * 传入参数
 *@ titleString 扫码页面头部名称
 *@ qrCallback 扫码完成后回调JS
 *返回参数 qrResult 扫码内容(0，如果返回0的话则表示扫码失败或者用户没有扫码直接点了返回键)
 */
function qrScan(titleString = '', qrCallback) {
  window?.MallcooJavaScriptInterface?.onQrScan(titleString, qrCallback)
  handleIOSAPPJSBridge('onQrScan', { callbackfunction: qrCallback })
}

//拍照
/*
 *@ APPUpLoad 拍照之后调用的js方法(app会把拍照后得到的base64通过这个方法传给H5)
 *@ type 0,不需要裁剪 1,需要裁剪
 */
function openCamera(callbackok, callbackerr, type = '0') {
  window?.MallcooJavaScriptInterface?.openCamera(callbackok, callbackerr, type)
  // handleIOSAPPJSBridge('opendCamera', APPUpLoad, type)
}

//相册
/*
 *@ APPUpLoad 选取图片之后调用的js方法(app会把选取图片后得到的base64通过这个方法传给H5)
 *@ type 0,不需要裁剪 1,需要裁剪
 */
function openAlbum(callbackok, callbackerr, type = '0') {
  window?.MallcooJavaScriptInterface?.openAlbum(callbackok, callbackerr, type)
  // handleIOSAPPJSBridge('openAlbum', APPUpLoad, type)
}

//打开选择拍照和相册界面
// function openAlbumAndCameraChoosePage(chooseStr) {
//   window?.MallcooJavaScriptInterface?.openAlbumAndCameraChoosePage(chooseStr)
//   handleIOSAPPJSBridge('openAlbumAndCameraChoosePage', chooseStr, '')
// }

//微信支付
/*
 *@ payUrl 支付链接
 *@ redirecturl 支付完成后的重定向地址
 */
// function onWeixinPay(payUrl, redirecturl) {
//   window?.MallcooJavaScriptInterface?.onWeixinPay(payUrl, redirecturl)
//   handleIOSAPPJSBridge('onWeixinPay', payUrl, redirecturl)
// }

//支付宝支付
/*
 *@ payUrl 支付链接
 *@ redirecturl 支付完成后的重定向地址
 */
// function onAliPay(payUrl, redirecturl) {
//   window?.MallcooJavaScriptInterface?.onAliPay(payUrl, redirecturl)
//   handleIOSAPPJSBridge('onAliPay', payUrl, redirecturl)
// }

//银联支付
/*
 *@ payUrl 支付链接
 *@ redirecturl 支付完成后的重定向地址
 */
// function onUnionPay(payUrl, redirecturl) {
//   window?.MallcooJavaScriptInterface?.onUnionPay(payUrl, redirecturl)
//   handleIOSAPPJSBridge('onUnionPay', payUrl, redirecturl)
// }

//初始化头部文字图片
/*
 * 传入参数
 *@ title 标题文字内容
 *@ titleImg 标题文字旁边的图片地址（如果有）
 *@ callback 点击之后调用的js方法(可以忽略)
 */
// function onHeaderTitle(title, titleImg, callback) {
//   window?.MallcooJavaScriptInterface?.onHeaderTitle(title, titleImg, callback)
//   handleIOSAPPJSBridge('onHeaderTitle', title, callback)
// }
/*
 * 调用方法action
 *@ params 传入的参数可为空
 */
function handleIOSAPPJSBridge(action, params) {
  if (window?.webkit) {
    //原生IOSAPP WKWebview交互
    window?.webkit?.messageHandlers[action].postMessage(params)
  }
}

export default {
  gotoWebPage,
  // onHiddenKeyBoard,
  // goBackHome,
  // pageRefresh,
  // backPage,
  callPhone,
  qrScan,
  openCamera,
  openAlbum,
  // openAlbumAndCameraChoosePage,
  // onWeixinPay,
  // onAliPay,
  // onUnionPay,
  // onHeaderTitle,
}
