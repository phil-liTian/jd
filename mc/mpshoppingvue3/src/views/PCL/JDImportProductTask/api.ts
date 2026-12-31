import request from '@/utils/request'

/**
 * 获取京东商品组
 */
export function getJDGroups(pageNo: number = 1, pageSize: number = 20): Promise<unknown> {
  return request({
    url: '/api/shopping/PCL/FindWareGroups',
    method: 'post',
    data: {
      pageNo,
      pageSize,
    },
  })
}

/**
 * 获取京东商品导入任务列表
 */
export function getJDImportTaskList(params: any): Promise<unknown> {
  return request({
    url: '/api/shopping/PCL/SearchJDProductImpoartTask',
    method: 'post',
    data: params,
  })
}

/**
 * 导入京东商品，重试
 */
export function importRetry(taskID: string): Promise<unknown> {
  return request({
    url: '/api/shopping/PCL/ImportRetry',
    method: 'post',
    data: { taskID },
  })
}

/**
 * 获取京东导入任务记录
 */
export function getJDImportTask(taskId: string): Promise<unknown> {
  return request({
    url: `/api/shopping/PCL/GetOneJDImportTask?taskID=${taskId}`,
    method: 'get',
  })
}