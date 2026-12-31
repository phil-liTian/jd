import request from '@/utils/request'
const api = '/api/base'

export function getGroups(): Promise<unknown> {
  return request({
    method: 'get',
    url: api + '/organize/list/all',
  })
}

export function getProjectsByGroup(params: any): Promise<unknown> {
  return request({
    method: 'get',
    url: api + '/project/base/list/bygroup',
    params,
  })
}

export function getGroupList(data: any): Promise<unknown> {
  return request({
    url: api + '/organizes/list/page',
    data,
  })
}

export function addGroup(data: any): Promise<unknown> {
  return request({
    url: api + '/organize/insert',
    data,
  })
}

export function getGroupById(params: any): Promise<unknown> {
  return request({
    method: 'get',
    url: api + '/organize/get',
    params,
  })
}

export function editGroup(data: any): Promise<unknown> {
  return request({
    url: api + '/organize/update',
    data,
  })
}

