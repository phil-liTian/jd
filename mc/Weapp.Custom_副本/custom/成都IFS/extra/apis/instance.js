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

const instance = function(api, postData = {}, noShowError, options = {}, config = {}) {
  const { domain: baseUrl, mallId } = getApp().globalData
  const promise =
    options.isSavePromise && apiPromises[options.apiName]
      ? apiPromises[options.apiName]
      : new Promise(function(resolve, reject) {
          common.invokeAPI(
            `${options.baseUrl || baseUrl}${api}`,
            Object.assign(
              {},
              {
                [options.mallIdKey || 'mallId']: mallId,
              },
              postData,
            ),
            {
              // isShowLoading: true,
              ...config,
              successCallback: res => {
                resolve(res)
              },
              errorCallback: err => {
                reject(err)
                console.log('%c 请求错误===>', 'font-size:20px;color:#5c5c;', api, err)
                !noShowError && common.showToast(err?.e || '网络异常,请重试')
              },
            },
          )
        })
  if (options.isSavePromise && options.apiName) {
    apiPromises[options.apiName] = promise
    //   /* 5000ms后清除 */
    apiPromises[options.apiName + 'timer'] && clearTimeout(apiPromises[options.apiName + 'timer'])
    apiPromises[options.apiName + 'timer'] = setTimeout(function() {
      apiPromises[options.apiName] = null
    }, 5000)
  } else {
    options[options.apiName] = null
  }
  return promise
}
export default instance
