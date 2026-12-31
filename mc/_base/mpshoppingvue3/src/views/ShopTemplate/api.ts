import request from '@/utils/request'

export function getActivityListAPI(data: any) {
  return request({
    url: '/api/shopping/ShopTemplate/GetActivityList',
    method: 'post',
    data,
  })
}

export function getActivityAPI(id: number) {
  return request({
    url: `/api/shopping/ShopTemplate/GetActivity/${id}`,
    method: 'get',
  })
}

export function addUpdateActivityAPI(data: any) {
  return request({
    url: '/api/shopping/ShopTemplate/AddUpdateActivity',
    method: 'post',
    data,
  })
}

export function getFocusPhotosListAPI(data: any) {
  return request({
    url: '/api/shopping/ShopTemplate/GetFocusPhotosList',
    method: 'post',
    data,
  })
}

export function addUpdateFocusPhotoAPI(data: any) {
  return request({
    url: '/api/shopping/ShopTemplate/AddUpdateFocusPhoto',
    method: 'post',
    data,
  })
}
