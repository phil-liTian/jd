import request from '@/utils/request_base'
import BI_config from '@/utils/config'

const baseURL_bi = BI_config.bimApi

export function getProjectList(data: any) {
  return request({
    baseURL: baseURL_bi,
    url: '/project/dropdown',
    method: 'get',
  })
}
