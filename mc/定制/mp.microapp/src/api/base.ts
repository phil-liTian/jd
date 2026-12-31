import request from '@/utils/request'
import config from '@/utils/config'

const baseURL_bi = config.bimApi

export function getProjectList(data: any) {
  return request({
    baseURL: baseURL_bi,
    url: '/project/list',
    method: 'post',
    data,
  })
}

export function getProjectDropdown(data: any) {
  return request({
    baseURL: baseURL_bi,
    url: '/project/dropdown',
    method: 'get',
  })
}
