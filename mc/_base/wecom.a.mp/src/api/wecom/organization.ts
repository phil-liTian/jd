import request from '@/utils/request'
const api = '/api/enterprisewx'

// 获取组织结构列表
export function getDepartmentDownListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/department/downList',
    method: 'get',
    params: data,
  })
}

// 获取关联数据列表
export function getRelationListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/mallDepartment/relation/getList',
    data,
  })
}

// 绑定组织节点
export function editRelationApi(data: any): Promise<unknown> {
  return request({
    url: api + '/mallDepartment/relation/edit',
    data,
  })
}

