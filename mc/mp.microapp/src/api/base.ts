import request from '@/utils/request'

const baseURL_bi = import.meta.env.VITE_APP_BIM_API

export function getProjectList(data: any) {
  return request({
    baseURL: baseURL_bi,
    url: '/Project/list',
    data
  })
}
