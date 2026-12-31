import { ElMessage } from 'element-plus'

/**
 * 统一处理API错误
 * @param error 错误对象
 * @param defaultMessage 默认错误消息
 */
export const handleApiError = (error: any, defaultMessage: string = '操作失败') => {
  console.error(defaultMessage + ':', error)
  ElMessage.error(defaultMessage + '，请稍后重试')
}

/**
 * 统一处理API响应
 * @param res API响应对象
 * @param successCallback 成功回调函数
 * @param errorMessage 错误消息
 */
export const handleApiResponse = (
  res: any, 
  successCallback: (data: any) => void, 
  errorMessage: string = '操作失败'
) => {
  if (res.m === 1) {
    if (res.d.bizCode === 1) {
      successCallback(res.d.data)
    } else {
      ElMessage.error(res.d?.msg || errorMessage)
    }
  } else {
    ElMessage.error(errorMessage)
  }
}