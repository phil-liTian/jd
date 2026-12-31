import { request } from '@/utils/request'

export function getCurrentUserApi () {
  return request({
    url: '/account/get/curr',
    method: 'post',
    data: null,
  })
}

export function updateUserApi (data) {
  return request({
    url: '/account/update/basic',
    method: 'post',
    data,
  })
}

export function updatePwdApi (data) {
  return request({
    url: '/account/update/pwd',
    method: 'post',
    data,
  })
}

export function getPasswordKey () {
  return request({
    url: '/account/getPasswordKey',
    method: 'post',
  })
}
export function checkMerchantTemplateApi (data) {
  return request({
    url: '/account/importInvite/check',
    method: 'post',
    data
  })
}
export function deleteInviteUserAPI (data) {
  return request({
    url: '/account/deleteInviteUser',
    method: 'post',
    data
  })
}