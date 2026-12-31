const common = require('../../../utils/common.js')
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
              // isShowLoading: !options.noShowLoading,
              successCallback: res => {
                resolve(res)
                if (!noShowError && (res?.d?.msg || !res?.m)) {
                  wx.hideLoading()
                  setTimeout(() => {
                    common.showToast(res?.e || res?.d?.msg || '网络异常,请重试')
                  }, 100)
                }
              },
              errorCallback: err => {
                reject(err)
                if (!noShowError) {
                  wx.hideLoading()
                  setTimeout(() => {
                    common.showToast(err?.e || err?.d?.msg || '网络异常,请重试')
                  }, 100)
                }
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
