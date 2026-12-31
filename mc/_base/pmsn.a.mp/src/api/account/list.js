import { request } from '@/utils/request'
// 用户列表接口
export function getlistApi (data) {
  return request({
    url: 'account/get/list',
    method: 'post',
    data,
  })
}
// 项目查询
export function getCurrentMallApi () {
  return request({
    url: 'platform/mall/current',
    method: 'post',
  })
}
// 商户搜索接口
export function searchShopApi (data) {
  return request({
    url: 'platform/shop/getByMallIds',
    method: 'post',
    data,
  })
}
// 用户类型接口
export function getUserTypesApi (data) {
  return request({
    url: 'account/get/usertypes',
    method: 'post',
    data,
  })
}
// 更新状态接口
export function updateStatus (data) {
  return request({
    url: 'account/update/status',
    method: 'post',
    data,
  })
}
// 删除接口
export function deleteUser (data) {
  return request({
    url: 'account/delete/',
    method: 'post',
    data,
  })
}
export function unbindAuthKey (data) {
  return request({
    url: '/account/unbindauthkey',
    method: 'post',
    data,
  })
}
export function shopUserListAPI (data) {
  return request({
    url: '/account/get/shopUserList',
    method: 'post',
    data,
  })
}

export function getInviteUserListAPI (data) {
  return request({
    url: '/account/get/inviteUserList',
    method: 'post',
    data,
  })
}

export function exportInviteUserAPI (params) {
  return request({
    url: '/account/exportInviteUser',
    method: 'get',
    params,
    responseType: 'blob'
  })
}
export function resendInviteSMSAPI (params) {
  return request({
    url: '/account/invite/sendSMS',
    method: 'post',
    params
  })
}

