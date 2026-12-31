import request from '@/utils/request'

/**
 * POST 获取下载列表（商场）
 * Endpoint: /api/shopping/DownLoadCenter/Search
 * Purpose: 获取下载中心列表数据
 */
export function DownLoadCenterSearchAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/DownLoadCenter/Search',
    method: 'post',
    data
  })
}

/**
 * POST 获取下载列表（集团）
 * Endpoint: /api/shopping/DownLoadCenter/SearchForGroup
 * Purpose: 获取集团下载中心列表数据
 */
export function DownLoadCenterSearchForGroupAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/DownLoadCenter/SearchForGroup',
    method: 'post',
    data
  })
}

/**
 * GET 下载文件
 * Endpoint: /api/shopping/DownLoadCenter/GetData
 * Purpose: 下载导出文件
 */
export function DownLoadCenterGetDataAPI(params: { id: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/DownLoadCenter/GetData',
    method: 'get',
    params,
    responseType: 'blob'
  })
}

/**
 * 获取下载列表（根据 GroupID 判断调用哪个接口）
 * Endpoint: /api/shopping/DownLoadCenter/Search 或 /api/shopping/DownLoadCenter/SearchForGroup
 * Purpose: 获取下载中心列表数据
 */
export function DownLoadCenterListViewAPI(data: any): Promise<unknown> {
  const url = data.GroupID && data.GroupID > 0
    ? '/api/shopping/DownLoadCenter/SearchForGroup'
    : '/api/shopping/DownLoadCenter/Search'
  
  return request({
    url,
    method: 'post',
    data
  })
}

/**
 * 下载文件（兼容旧接口名）
 * Endpoint: /api/shopping/DownLoadCenter/GetData
 * Purpose: 下载导出文件
 */
export function DownLoadCenterDownLoadFileAPI(params: { id: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/DownLoad/GetDownLoad',
    method: 'get',
    params,
  })
}