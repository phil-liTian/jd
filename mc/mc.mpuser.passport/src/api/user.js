import request from '@/utils/request'

export function login(data) {
  return request({
    url: '/home/login',
    method: 'post',
    data
  })
}

export function updatePassword(data) {
  return request({
    url: '/home/updatePassword',
    method: 'post',
    data
  })
}

export function passwordChange(data) {
  return request({
    url: '/home/passwordChange',
    method: 'get',
    data
  })
}

export function getSmsCode(data) {
  return request({
    url: '/check/getSmsCode',
    method: 'post',
    data
  })
}

export function getSmsCodeBind(data) {
  return request({
    url: '/check/getSmsCodeBind',
    method: 'post',
    data
  })
}

export function checkSmsCode(data) {
  return request({
    url: '/check/checkSmsCode',
    method: 'post',
    data
  })
}

export function checkSmsCodeBind(data) {
  return request({
    url: '/check/checkSmsCodeBind',
    method: 'post',
    data
  })
}

export function modifyMpUserInfo(data) {
  return request({
    url: '/home/modifyMpUserInfo',
    method: 'post',
    data
  })
}

export function getMpUserInfo(data) {
  return request({
    url: '/home/getMpUserInfo',
    method: 'get',
    data
  })
}

export function getGoogleCode(data) {
  return request({
    url: '/check/getGoogleCode',
    method: 'get',
    data
  })
}

export function checkGoogleCode(data) {
  return request({
    url: '/check/checkGoogleCode',
    method: 'post',
    data
  })
}

export function getMobile() {
  return request({
    url: '/check/getMobile',
    method: 'get',
  })
}
export function getPasswordKey(data) {
  return request({
    url: '/home/getPasswordKey',
    method: 'post',
    data
  })
}
