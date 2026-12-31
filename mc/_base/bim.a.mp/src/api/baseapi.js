import request from '@/utils/request'
import request_base from '@/utils/request_base'

/** 
获取集团列表
**/
export function getPmsnOrganizationGroupList() {
  return request_base({
    url: '/api/pmsn/organization/group/list',
    method: 'get',
  })
}

/** 
获取项目列表
**/
export function getPmsnOrganizationProjectList(id) {
  return request_base({
    url: '/api/pmsn/organization/project/list/' + id,
    method: 'get',
  })
}

/** 
绑定项目
**/
export function postProjectBindMalls(data) {
  return request({
    url: '/project/bindMalls',
    method: 'post',
    data: data,
  })
}

/** 
项目绑定组织架构和项目
**/
export function postProjectBindOrgAndMalls(data) {
  return request({
    url: '/project/bindOrgAndMalls',
    method: 'post',
    data: data,
  })
}

/** 
验证项目名称是否可用
**/
export function postProjectNameValidate(data) {
  return request({
    url: '/project/name/validate',
    method: 'post',
    data: data,
  })
}

/** 
解冻
**/
export function putProjectUnfreeze(projectId) {
  return request({
    url: '/project/unfreeze/' + projectId,
    method: 'put',
  })
}

/** 
冻结
**/
export function putProjectFreeze(projectId) {
  return request({
    url: '/project/freeze/' + projectId,
    method: 'put',
  })
}
