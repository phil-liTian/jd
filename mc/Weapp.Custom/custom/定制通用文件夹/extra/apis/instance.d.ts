import { ApiRes } from '../../../../@types/api'

/**
 * Instance 选项配置类型
 */
export interface InstanceOptions {
  /** 是否需要缓存promise */
  isSavePromise?: boolean
  /** API名称 */
  apiName?: string
  /** mallId字段的key名称，默认为'mallId' */
  mallIdKey?: string
  /** 是否不显示加载状态 */
  noShowLoading?: boolean
  /** 是否不显示错误信息 */
  noShowError?: boolean
  /** 是否不显示错误信息（兼容性字段） */
  notShowError?: boolean
  /** 缓存时间（毫秒），默认5000ms */
  cacheSeconds?: number
}

/**
 * Instance 函数类型定义
 * @param api API接口地址
 * @param postData 请求参数对象
 * @param notShowError 是否不显示错误信息（已废弃，建议使用options.notShowError）
 * @param options 配置选项
 * @returns Promise<ApiRes<T>>
 */
declare function instance<T>(
  api: string,
  postData?: { [K: string]: unknown },
  notShowError?: boolean,
  options?: InstanceOptions
): Promise<ApiRes<T>>

export default instance