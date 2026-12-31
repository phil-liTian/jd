const common = require('../../utils/common.js')
/**
 * @describe:
 * @user: holmes
 * @date: 2021/9/17
 * @params: api[string] => 调用api的url
 *          postData[any] => 传参
 *          noShowError[boolean] => 是否展示errorMsg 默认是false
 * @return
 */

const instance = function (api, postData = {}, noShowError, mallIdKey = 'mallId', options = {}) {
  let key = mallIdKey
  if(typeof mallIdKey === 'object') {
    key = mallIdKey.mallIdKey  || 'mallId'
  }
  const { domain: baseUrl, mallId } = getApp().globalData
  wx.showLoading({
    mask: true,
  })
  return new Promise(function (resolve, resolved) {
    common.invokeAPI(
      `${/^http/.test(api || '') ? '' : (options.baseUrl || baseUrl)}${api}`,
      {
        [key]: mallId,
        ...postData,
      },
      {
        successCallback: res => {
          wx.hideLoading()
          resolve(res)
        },
        errorCallback: err => {
          wx.hideLoading()
          resolved(err)
          !noShowError && common.showToast(err.e ? err.e : '网络异常,请重试')
        },
      }
    )
  })
}
export default instance
