import {ApiRes} from '../../../../@types/api'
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
type InstanceOptions = {
  isSavePromise?: boolean,
  apiName?: string
  mallIdKey?: string
}

const instance = function<T> (api: string, postData: {[K:string]: unknown } = {}, noShowError? : boolean, options?: InstanceOptions): Promise<ApiRes<T>> {
  const { domain: baseUrl, mallId } = getApp().globalData
  const promise =
    options?.apiName && options.isSavePromise && apiPromises[options.apiName]
      ? apiPromises[options.apiName]
      : new Promise(function (resolve, reject) {
          common.invokeAPI(
            `${baseUrl}${api}`,
            {
              [options?.mallIdKey || 'mallId']: mallId,
              ...postData,
            },
            {
              isShowLoading: true,
              successCallback: (res: ApiRes<T>) => {
                resolve(res)
              },
              errorCallback: (err: ApiRes<T>) => {
                reject(err)
                !noShowError && common.showToast(err.e || '网络异常,请重试')
              },
            }
          )
        })
  if (options && options.isSavePromise && options.apiName) {
    const {apiName} = options
    apiPromises[apiName] = promise
    //   /* 5000ms后清除 */
    apiPromises[`${apiName}timer`] && clearTimeout(apiPromises[`${options.apiName}timer`])
    apiPromises[`${apiName}timer`] = setTimeout(function () {
      apiPromises[apiName] = null
    }, 5000)
  }
  return promise
}
export default instance
