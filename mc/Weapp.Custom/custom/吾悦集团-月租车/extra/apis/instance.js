/*
 * @Author: Do not edit
 * @Date: 2022-01-26 15:04:43
 * @LastEditors: Please set LastEditors
 * @LastEditTime: 2022-03-09 18:09:37
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\extra\apis\instance.js
 * @Description: 请求api方法
 */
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
      : new Promise(function(resolve, reject) {
          common.invokeAPI(
            `${baseUrl}${api}`,
            Object.assign(postData, {
              [options.mallIdKey || 'MallID']: mallId,
            }),
            {
              isShowLoading: true,
              successCallback: res => {
                wx.hideLoading()
                if (res.d.hasOwnProperty('bizCode')) {
                  if (res?.d?.bizCode === 1) {
                    resolve(res.d.data)
                  } else {
                    setTimeout(() => {
                      !noShowError && common.showToast(res?.d?.msg || '网络异常,请重试')
                    }, 0)
                    reject(res?.d)
                  }
                } else {
                  resolve(res.d)
                }
              },
              errorCallback: err => {
                wx.hideLoading()
                reject(err)
                console.log('%c 请求错误===>', 'font-size:20px;color:#5c5c;', api, err)
                setTimeout(() => {
                  !noShowError && common.showToast(err?.e || '网络异常,请重试')
                }, 0)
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
