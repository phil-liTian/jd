import request from '@/utils/request'
const api = '/api/advert'

// 新建编辑
export function createOrEditApi(data: any): Promise<unknown> {
  return request({
    url: api + '/adInfo/createOrEdit',
    data,
  })
}

// 根据ID查询信息
export function getByIDApi(data: any): Promise<unknown> {
  return request({
    url: api + '/adInfo/getByID',
    data,
  })
}

// 更新状态
export function updateStatusByIdApi(data: any): Promise<unknown> {
  return request({
    url: api + '/adInfo/updateStatusById',
    data,
  })
}

// 根据mallID、parkID查询
export function getListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/adInfo/getList',
    data,
  })
}

// 获取商场列表
export function getMallListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/adInfo/getMallList',
    data,
  })
}

// 根据mallID获取车场ID列表
export function getParkListByMallIdApi(data: any): Promise<unknown> {
  return request({
    url: api + '/adInfo/getParkListByMallId',
    data,
  })
}
