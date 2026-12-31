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
  isSavePromise?: boolean
  apiName?: string
  mallIdKey?: string
  isShowLoading?: boolean
}

const instance = function<T> (api: string, postData: {[K:string]: unknown } = {}, noShowError? : boolean, options?: InstanceOptions): Promise<ApiRes<T>> {
  const { domain: baseUrl, mallId } = getApp().globalData
  if(options?.apiName) {
    options.apiName = `${options.apiName}_${mallId}`
  }

  const promise =
    options?.apiName && options.isSavePromise && apiPromises[`${options.apiName}${mallId}`]
      ? apiPromises[`${options.apiName}${mallId}`]
      : new Promise(function (resolve, reject) {
          common.invokeAPI(
            `${baseUrl}${api}`,
            {
              [options?.mallIdKey || 'mallId']: mallId,
              ...postData,
            },
            {
              isShowLoading: typeof options?.isShowLoading === 'boolean' ? options?.isShowLoading : false,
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
    apiPromises[`${apiName}${mallId}`] = promise
    //   /* 5000ms后清除 */
    apiPromises[`${apiName}${mallId}timer`] && clearTimeout(apiPromises[`${options.apiName}timer`])
    apiPromises[`${apiName}${mallId}timer`] = setTimeout(function () {
      apiPromises[`${apiName}${mallId}`] = null
    }, 2000)
  }
  return promise
}
export default instance
