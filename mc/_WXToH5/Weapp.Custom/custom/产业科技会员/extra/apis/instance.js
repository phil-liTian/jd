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

const instance = function(api, postData = {}, noShowError, mallIdKey = 'mallId') {
  const { domain: baseUrl, mallId } = getApp().globalData
  wx.showLoading({
    mask: true,
  })
  return new Promise(function(resolve) {
    common.invokeAPI(
      `${baseUrl}${api}`,
      Object.assign(postData, {
        [mallIdKey]: mallId,
      }),
      {
        successCallback: res => {
          wx.hideLoading()
          resolve(res)
        },
        errorCallback: err => {
          wx.hideLoading()
          !noShowError && common.showToast(err.e ? err.e : '网络异常,请重试')
        },
      },
    )
  })
}
export default instance
