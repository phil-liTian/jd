import request from '@/utils/request'

export function checkpermissions(data) {
  return request({
    url: 'permission/ishaspermissions',
    data: data,
  })
}

export function getpermissions() {
  return request({
    url: 'permission/getpermissions'
  })
}