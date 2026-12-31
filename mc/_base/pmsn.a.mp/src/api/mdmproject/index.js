import { request } from '@/utils/request'
import { request_bi } from '../../utils/request'
export function getMdmOrganizationList(data) {
  return request({
    url: '/mdmOrganization/list',
    method: 'post',
    data,
  })
}
export function updateActiveStatus(data) {
  return request({
    url: '/mdmOrganization/updateActiveStatus',
    method: 'post',
    data,
  })
}
export function getInnerUserList(data) {
  return request({
    url: '/account/get/innerUserList',
    method: 'post',
    data,
  })
}
export function getlistCurrentRolesAPI(data) {
  return request({
    url: '/role/listCurrentRoles',
    method: 'post',
    data,
  })
}
// 用户新增接口
export function addApi(data) {
  return request({
    url: '/account/addInner',
    method: 'post',
    data,
  })
}
// 用户修改接口
export function updateApi(data) {
  return request({
    url: '/account/updateInner',
    method: 'post',
    data,
  })
}
// 用户修改接口
export function updateInnerStatusApi(data) {
  return request({
    url: '/account/update/innerStatus',
    method: 'post',
    data,
  })
}
// 查询编辑用户
export function getUserApi(data) {
  return request({
    url: '/account/getInnerUser',
    method: 'post',
    data,
  })
}
export function getProjectmallrelations() {
  return request_bi({
    url: `/project/mall/relations`,
    method: 'get',
  })
}
export function postCanAllocateDashboardAndEvent(data) {
  return request_bi({
    url: `/user/Project/dashboardAndEvent`,
    method: 'post',
    data: data,
  })
}
/** 
查询可访问的项目
**/
export function postProjectList(data) {
  return request_bi({
    url: '/project/dropdown',
    method: 'post',
    data: data,
  })
}
/** 
可分配的角色
**/

export function getCanAllocateRoles() {
  return request_bi({
    url: `/user/roles`,
    method: 'get',
  })
}
/** 
用户详情
**/
export function getUserDetail(userID) {
  return request_bi({
    url: `/user?userID=${userID}`,
    method: 'get',
  })
}
/** 
更新用户
**/
export function updateUser(data) {
  return request_bi({
    url: `/user`,
    method: 'put',
    data: data,
  })
}
/** 
新增用户
**/
export function addUser(data) {
  return request_bi({
    url: `/user`,
    method: 'post',
    data: data,
  })
}

export function getUserFromMp(name) {
  return request_bi({
    url: `/user/search?name=${name}`,
    method: 'get',
  })
}
