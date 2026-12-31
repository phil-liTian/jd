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

const instance = function (api, postData = {}, noShowError, options = {}) {
  const { domain: baseUrl, mallId } = getApp().globalData
  const promise =
    options.isSavePromise && apiPromises[options.apiName]
      ? apiPromises[options.apiName]
      : new Promise(function (resolve, reject) {
        common.invokeAPI(
          `${/^http/.test(api || '') ? '' : baseUrl}${api}`,
          Object.assign(postData, {
            [options.mallIdKey || 'mallId']: mallId,
          }),
          {
            isShowLoading: !options.noShowLoading,
            successCallback: res => {
              if (res?.d?.hasOwnProperty('bizCode')) {
                if (res?.d?.bizCode === 1) {
                  resolve(res.d)
                } else {
                  setTimeout(() => {
                    !noShowError && common.showToast(res?.d?.msg || '网络异常,请重试')
                  }, 0)
                  reject(res?.d)
                }
              } else {
                resolve(res)
              }
            },
            errorCallback: err => {
              console.log('%c 请求错误===>', 'font-size:20px;color:#5c5c;', api, err)
              !noShowError && common.showToast(err?.e || '网络异常,请重试')
              reject(err)
            },
          }
        )
      })
  if (options.isSavePromise && options.apiName) {
    apiPromises[options.apiName] = promise
    //   /* 5000ms后清除 */
    apiPromises[`${options.apiName}timer`] && clearTimeout(apiPromises[`${options.apiName}timer`])
    apiPromises[`${options.apiName}timer`] = setTimeout(function () {
      apiPromises[options.apiName] = null
    }, options?.cache || 5000)
  }
  return promise
}
export default instance
