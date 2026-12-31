import { request } from '@/utils/request'

export const OrganizationType = {
  GROUP: 1,
  PROJECT_GROUP: 2,
  PROJECT: 3,
  MERCHANT: 4,
}

export function requestPostOrganizationAddOrUpdate(data) {
  return request({
    url: '/organization/v2/addOrUpdate',
    method: 'post',
    data,
  })
}

export function requestPostOrganizationDelete(id) {
  return request({
    url: '/organization/v2/delete',
    method: 'post',
    data: { id },
  })
}

export function requestGetOrganizationList(keyword) {
  return request({
    url: '/organization/v2/getList',
    method: 'post',
    data: { keyword },
  })
}

export function requestGetOrganizationListByParentId(parentId) {
  return request({
    url: '/organization/v2/getListByParentId',
    method: 'post',
    data: { id: parentId },
  })
}

export function requestPostOrganizationBindUsers(data) {
  return request({
    url: '/organization/v2/bindUsers',
    method: 'post',
    data,
  })
}

export function requestPostOrganizationGetBindUsers(data) {
  return request({
    url: '/organization/v2/getBindUsers',
    method: 'post',
    data,
  })
}

export function requestPostOrganizationGetCount() {
  return request({
    url: '/organization/v2/getCount',
    method: 'post',
    data: {},
  })
}

export function requestPostOrganizationRemoveUserFromOrganization(data) {
  return request({
    url: '/organization/v2/removeUserFromOrganization',
    method: 'post',
    data,
  })
}

export default {
  OrganizationType,
  requestPostOrganizationAddOrUpdate,
  requestPostOrganizationDelete,
  requestGetOrganizationList,
  requestGetOrganizationListByParentId,
  requestPostOrganizationBindUsers,
  requestPostOrganizationGetBindUsers,
  requestPostOrganizationGetCount,
  requestPostOrganizationRemoveUserFromOrganization,
}
