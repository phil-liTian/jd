import request from '@/utils/request'

// 获取商场下拉列表
export function getMallList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/service/getMallBriList',
    data,
  })
}

// 获取集团下拉列表
export function getGroupList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/service/getGroupBriList',
    data,
  })
}

// 获取BI项目组下拉列表
export function getProjectList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/service/getProjectBriList',
    data,
  })
}

// 查询数据字典
export function getMultipleBasicData(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/service/getMultipleBasicData',
    data,
  })
}

// 查询公司主体列表
export function getBriList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/pmsCompany/getBriList',
    data,
  })
}

// 查询数据字典
export function getBasicData(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/service/getBasicData',
    data,
  })
}

// 客户经理下拉列表接口
export function getCmsUserList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/service/getCmsUserList',
    data,
  })
}

// 2.0查询商场列表（含区域集团信息）
export function getMallSimListV3(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/service/getMallSimListV3',
    data,
  })
}

// 查询城市
export function getRegionListByLevel(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/service/getRegionListByLevel',
    data,
  })
}

export function getAllCmsUserList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/service/getAllCmsUserList',
    data,
  })
}
