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

const instance = function(api, postData = {}, noShowError, mallIdKey = 'mallID') {
  const { domain: baseUrl, mallId } = getApp().globalData
  return new Promise(function(resolve, reject) {
    common.invokeAPI(
      `${baseUrl}${api}`,
      Object.assign(postData, {
        [mallIdKey]: mallId,
      }),
      {
        isShowLoading: true,
        successCallback: res => {
          resolve(res)
        },
        errorCallback: err => {
          reject(err)
          if (!noShowError) {
            wx.hideToast()
            wx.hideLoading()
            setTimeout(() => {
              common.showToast(err.e ? err.e : '网络异常,请重试')
            }, 300)
          }
        },
      },
    )
  })
}
export default instance
