import request from '@/utils/request'

export function getConfigListAPI(data: any) {
  return request({
    url: '/api/shopping/PlatformShareConfig/GetList',
    method: 'post',
    data,
  })
}

export function getNotShopIdListAPI(mallID: number, id: number) {
  return request({
    url: `/api/shopping/PlatformShareConfig/GetNotShopIdList?mallId=${mallID}&id=${id}`,
    method: 'post',
  })
}

export function getSharePayAccountByMallAPI(data: any) {
  return request({
    url: '/api/shopping/PlatformShareConfig/GetSharePayAccountByMall',
    method: 'post',
    data,
  })
}

export function updateConfigAPI(data: any) {
  return request({
    url: '/api/shopping/PlatformShareConfig/UpdateConfig',
    method: 'post',
    data,
  })
}

export function updateConfigForGroupAPI(data: any) {
  return request({
    url: '/api/shopping/PlatformShareConfig/UpdateConfigForGroup',
    method: 'post',
    data,
  })
}

export function configEnableAPI(data: any) {
  return request({
    url: '/api/shopping/PlatformShareConfig/ConfigEnableForGroup',
    method: 'post',
    data,
  })
}

export function configDisEnableAPI(data: any) {
  return request({
    url: '/api/shopping/PlatformShareConfig/ConfigDisEnableForGroup',
    method: 'post',
    data,
  })
}
