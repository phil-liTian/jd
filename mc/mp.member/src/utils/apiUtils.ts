import { ElMessage } from 'element-plus'

/**
 * API响应状态码
 */
export enum ApiStatus {
  SUCCESS = 1,
  ERROR = 0
}

/**
 * 业务状态码
 */
export enum BizStatus {
  SUCCESS = 1,
  ERROR = 0
}

/**
 * API响应数据结构
 */
export interface ApiResponse<T = any> {
  m: ApiStatus
  d: {
    bizCode: BizStatus
    msg?: string
    data?: T
  }
}

/**
 * 统一处理API请求
 * @param apiCall API调用函数
 * @param successMessage 成功消息
 * @param errorMessage 错误消息
 */
export const apiRequest = async <T>(
  apiCall: () => Promise<ApiResponse<T>>,
  successMessage?: string,
  errorMessage?: string
): Promise<T | null> => {
  try {
    const res = await apiCall()
    
    if (res.m === ApiStatus.SUCCESS) {
      if (res.d.bizCode === BizStatus.SUCCESS) {
        if (successMessage) {
          ElMessage.success(successMessage)
        }
        return res.d.data || null
      } else {
        const msg = res.d?.msg || errorMessage || '操作失败'
        ElMessage.error(msg)
        return null
      }
    } else {
      ElMessage.error(errorMessage || '操作失败')
      return null
    }
  } catch (error) {
    console.error(errorMessage || '操作失败:', error)
    ElMessage.error(errorMessage || '操作失败，请稍后重试')
    return null
  }
}

/**
 * 分页数据接口
 */
export interface PageData<T> {
  list: T[]
  totalCount: number
}

/**
 * 分页查询参数
 */
export interface PageParams {
  pageIndex?: number
  pageSize?: number
}

/**
 * 统一处理分页查询
 * @param apiCall API调用函数
 * @param pageIndex 页码
 * @param pageSize 每页数量
 * @param errorMessage 错误消息
 */
export const apiPageRequest = async <T>(
  apiCall: (params: PageParams) => Promise<ApiResponse<PageData<T>>>,
  pageIndex: number = 1,
  pageSize: number = 10,
  errorMessage: string = '获取列表失败'
): Promise<PageData<T> | null> => {
  try {
    const res = await apiCall({ pageIndex, pageSize })
    
    if (res.m === ApiStatus.SUCCESS && res.d.bizCode === BizStatus.SUCCESS) {
      return res.d.data || { list: [], totalCount: 0 }
    } else {
      ElMessage.error(res.d?.msg || errorMessage)
      return { list: [], totalCount: 0 }
    }
  } catch (error) {
    console.error(errorMessage, error)
    ElMessage.error(errorMessage + '，请稍后重试')
    return { list: [], totalCount: 0 }
  }
}