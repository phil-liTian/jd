const common = require('../../utils/common.js')
const apiPromises = {}
function isCustomV3ApiRes (apiRes) {
  return typeof apiRes.d === 'object' && apiRes.d !== null && 'bizCode' in apiRes.d
}
function getErrorMessage (apiRes) {
  const isCustomV3 = isCustomV3ApiRes(apiRes)
  if (apiRes.m === 1 && !isCustomV3) {
    return ''
  }
  if (isCustomV3) {
    const customRes = apiRes
    return customRes.d.msg
  }
  else {
    return apiRes.e
  }
}
const instance = function (api, postData = {}, notShowError, options) {
  const { domain: baseUrl, mallId } = getApp().globalData
  const noShowError = (options === null || options === void 0 ? void 0 : options.notShowError) || (options === null || options === void 0 ? void 0 : options.noShowError)
  if (options === null || options === void 0 ? void 0 : options.apiName) {
    options.apiName = `${options.apiName}_${mallId}`
  }
  // console.log('%c ===>', 'font-size:20px;color:#5c5c;', api, options)
  const promise = (options === null || options === void 0 ? void 0 : options.apiName) && options.isSavePromise && apiPromises[options.apiName]
    ? apiPromises[options.apiName]
    : new Promise(function (resolve, reject) {
      common.invokeAPI(`${/^http/.test(api || '') ? '' : baseUrl}${api}`, Object.assign({ [(options === null || options === void 0 ? void 0 : options.mallIdKey) || 'mallId']: mallId }, postData), {
        isShowLoading: !(options === null || options === void 0 ? void 0 : options.noShowLoading),
        successCallback: (res) => {
          resolve(res)
          const error = getErrorMessage(res)
          if (error) {
            setTimeout(() => {
              !noShowError && !notShowError && common.showToast(error || '网络异常,请重试')
            }, 10)
          }
        },
        errorCallback: (err) => {
          reject(err)
          setTimeout(() => {
            const error = getErrorMessage(err)
            !noShowError && !notShowError && common.showToast(error || '网络异常,请重试')
          }, 10)
        },
      })
    })
  if (options && options.isSavePromise && options.apiName) {
    const { apiName } = options
    apiPromises[apiName] = promise
    //   /* 5000ms后清除 */
    apiPromises[`${apiName}timer`] && clearTimeout(apiPromises[`${options.apiName}timer`])
    apiPromises[`${apiName}timer`] = setTimeout(function () {
      apiPromises[apiName] = null
    }, options.cacheSeconds || 5000)
  }
  return promise
}
export default instance
