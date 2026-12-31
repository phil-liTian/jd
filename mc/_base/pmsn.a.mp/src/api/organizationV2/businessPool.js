import { request } from '@/utils/request'

export const BusinessType = {
  UNCONFIGURED: 0,
  MEMBER_POOL: 1,
  POINT_POOL: 2,
  MEMBER_POINT_POOL: 3,
}

export function requestPostBusinessPoolAddOrUpdate(data) {
  return request({
    url: '/app/userBusinessPool/addOrUpdate',
    method: 'post',
    data,
  })
}

export function requestGetBusinessPoolDetail(id) {
  return request({
    url: '/app/userBusinessPool/getDetail',
    method: 'post',
    data: { id },
  })
}

export function requestPostBusinessPoolPage(params) {
  return request({
    url: '/app/userBusinessPool/getPage',
    method: 'post',
    data: params,
  })
}

export function requestGetBusinessPoolUsageDescription(id) {
  return request({
    url: '/app/userBusinessPool/getUsageDescription',
    method: 'post',
    data: { id },
  })
}

export function requestGetBusinessPoolUsageDescriptions(id) {
  return request({
    url: '/app/userBusinessPool/getUsageDescriptions',
    method: 'post',
    data: { id },
  })
}

export default {
  BusinessType,
  requestPostBusinessPoolAddOrUpdate,
  requestGetBusinessPoolDetail,
  requestPostBusinessPoolPage,
  requestGetBusinessPoolUsageDescription,
  requestGetBusinessPoolUsageDescriptions,
}
