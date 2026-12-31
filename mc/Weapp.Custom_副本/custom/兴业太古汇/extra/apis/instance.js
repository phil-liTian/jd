const common = require('../../utils/common.js')
const apiPromises = {}

/**
 * @describe:
 * @user: holmes
 * @date: 2021/9/17
 * @params: api[string] => 调用api的url
 *          postData[any] => 传参
 *          noShowError[boolean] => 是否展示errorMsg 默认是false
 *          options {
 *            apiName
 *            isSavePromise 是否需要缓存promise
 *          }
 * @return
 */

const instance = function(api, postData = {}, noShowError, options = {}) {
  const { domain: baseUrl, mallId } = getApp().globalData
  const promise =
    options.isSavePromise && apiPromises[options.apiName]
      ? apiPromises[options.apiName]
      : new Promise(function(resolve) {
          common.invokeAPI(
            `${baseUrl}${api}`,
            Object.assign(postData, {
              mallID: mallId,
            }),
            {
              successCallback: res => {
                resolve(res)
              },
              errorCallback: err => {
                !noShowError && common.showToast(err.e ? err.e : '网络异常,请重试')
              },
            },
          )
        })
  console.log('isSavePromise', options.isSavePromise && options.apiName)
  if (options.isSavePromise && options.apiName) {
    apiPromises[options.apiName + 'timer'] && clearTimeout(apiPromises[options.apiName + 'timer'])
    apiPromises[options.apiName] = promise
    apiPromises[options.apiName + 'timer'] = setTimeout(() => {
      apiPromises[options.apiName] = null
    }, 5000)
  } else {
    apiPromises[options.apiName] = null
  }
  return promise
}
export default instance
