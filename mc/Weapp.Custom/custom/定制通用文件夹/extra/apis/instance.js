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

/**
 * 判断是否为CustomV3ApiRes类型
 * @param {*} apiRes 
 * @returns {boolean}
 */
function isCustomV3ApiRes (apiRes) {
  return typeof apiRes.d === 'object' && apiRes.d !== null && 'bizCode' in apiRes.d
}

/**
 * 获取错误信息
 * @param {*} apiRes 
 * @returns {string}
 */
function getErrorMessage (apiRes) {
  const isCustomV3 = isCustomV3ApiRes(apiRes)
  if (apiRes.m === 1 && !isCustomV3) {
    return ''
  }
  if (isCustomV3) {
    const customRes = apiRes
    return customRes.d.msg
  } else {
    return apiRes.e
  }
}

/**
 * API请求实例
 * @param {string} api API接口地址
 * @param {Object} postData 请求参数对象
 * @param {boolean} notShowError 是否不显示错误信息
 * @param {Object} options 配置选项
 * @param {boolean} options.isSavePromise 是否需要缓存promise
 * @param {string} options.apiName API名称
 * @param {string} options.mallIdKey mallId字段的key名称，默认为'mallId'
 * @param {boolean} options.noShowLoading 是否不显示加载状态
 * @param {boolean} options.noShowError 是否不显示错误信息
 * @param {boolean} options.notShowError 是否不显示错误信息（兼容性字段）
 * @param {number} options.cacheSeconds 缓存时间（毫秒），默认5000ms
 * @returns {Promise}
 */
const instance = function (api, postData = {}, notShowError, options = {}) {
  const { domain: baseUrl, mallId } = getApp().globalData
  const noShowError = options?.notShowError || options?.noShowError
  if(options?.apiName) {
    options.apiName = `${options.apiName}_${mallId}`
  }
  // console.log('%c ===>', 'font-size:20px;color:#5c5c;', api, options)
  const promise =
    options?.apiName && options.isSavePromise && apiPromises[options.apiName]
      ? apiPromises[options.apiName]
      : new Promise(function (resolve, reject) {
        common.invokeAPI(
          `${/^http/.test(api || '') ? '' : (options?.baseUrl || baseUrl)}${api}`,
          {
            [options?.mallIdKey || 'mallId']: mallId,
            ...postData,
          },
          {
            isShowLoading: !options?.noShowLoading,
            successCallback: (res) => {
              resolve(res)
              const error = getErrorMessage(res)
              if (error) {
                if(!noShowError && !notShowError) {
                  setTimeout(() => {
                    common.showToast(error || '网络异常,请重试')
                  }, 10)
                }else{
                  reject(res)
                }
              }
            },
            errorCallback: (err) => {
              reject(err)
              setTimeout(() => {
                const error = getErrorMessage(err)
                !noShowError && !notShowError && common.showToast(error || '网络异常,请重试')
              }, 10)
            },
          }
        )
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

/**
 * 清除指定 apiName 的 Promise 缓存（含 mallId 后缀），下次调用重新发请求。
 * 用于下拉刷新等需要绕过短缓存的场景。apiName 传调用时的原始名（不带 mallId 后缀）。
 */
instance.clearApiCache = function (apiName) {
  const { mallId } = getApp().globalData
  const key = `${apiName}_${mallId}`
  apiPromises[`${key}timer`] && clearTimeout(apiPromises[`${key}timer`])
  apiPromises[key] = null
}

module.exports = instance