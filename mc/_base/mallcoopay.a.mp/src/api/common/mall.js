import { request } from '@/utils/request'


export function getAllMallListApi(data) {
    return request({
      url: '/Mall/GetAllMallList',
      data,
    })
  }