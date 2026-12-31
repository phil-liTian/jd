import {ApiRes, CustomV3ApiRes} from '../../../../@types/api'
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
  noShowLoading?: boolean
}
function isCustomV3ApiRes<T> (apiRes: ApiRes<T>): apiRes is CustomV3ApiRes<T> {
  return typeof apiRes.d === 'object' && apiRes.d !== null && 'bizCode' in apiRes.d
}
function getErrorMessage<T> (apiRes: ApiRes<T>): string {
  if(apiRes.m === 1){
    return ''
  }
  if (isCustomV3ApiRes(apiRes)) {
    const customRes = apiRes as CustomV3ApiRes<T>
    return customRes.d.msg
  } else {
    return apiRes.e
  }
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
            isShowLoading: !options?.noShowLoading,
            successCallback: (res: ApiRes<T>) => {
              resolve(res)
              const error = getErrorMessage(res)
              if(error ) {
                setTimeout(() => {
                  !noShowError && common.showToast(error || '网络异常,请重试')
                }, 10)
              }
            },
            errorCallback: (err: ApiRes<T>) => {
              reject(err)
              setTimeout(() => {
                !noShowError && common.showToast(err.e || '网络异常,请重试')
              }, 10)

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
