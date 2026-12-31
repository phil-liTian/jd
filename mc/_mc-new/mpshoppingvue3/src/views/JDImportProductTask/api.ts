import request from '@/utils/request'

const API_BASE = '/api/shopping/PCL'

/**
 * POST /api/shopping/PCL/SearchJDProductImpoartTask
 * 查询京东商品导入任务列表
 * @param data - 查询参数
 */
export function searchJDProductImportTaskAPI(data: any) {
  return request({
    url: `${API_BASE}/SearchJDProductImpoartTask`,
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/PCL/ImportRetry?taskID={0}
 * 导入重试
 * @param taskID - 任务ID
 */
export function importRetryAPI(taskID: string) {
  return request({
    url: `${API_BASE}/ImportRetry?taskID=${taskID}`,
    method: 'post',
  })
}

/**
 * GET /api/shopping/PCL/GetOneJDImportTask?taskID={0}
 * 获取京东导入任务详情
 * @param taskID - 任务ID
 */
export function getJDImportTaskAPI(taskID: string) {
  return request({
    url: `${API_BASE}/GetOneJDImportTask?taskID=${taskID}`,
    method: 'get',
  })
}
