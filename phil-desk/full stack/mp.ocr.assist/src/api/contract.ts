import request from '@/utils/request'
import request2 from '@/utils/request2'
import { uploadFile } from '@/utils/img'
import config from '@/utils/config'

export function getContractInfoList(data: any) {
  return request2({
    url: '/contract/info/list',
    data,
  })
}

export function getContractInfoLookup(data: any) {
  return request2({
    url: '/contract/info/lookup',
    data,
  })
}

export function createContractInfo(data: any) {
  return request2({
    url: '/contract/info/create',
    data,
  })
}

export function updateContractInfo(data: any) {
  return request2({
    url: '/contract/info/update',
    data,
  })
}

export function getContractMallList(data: any) {
  return request2({
    url: '/contract/mall/list',
    data,
  })
}

export function createContractMall(data: any) {
  return request2({
    url: '/contract/mall/create',
    data,
  })
}

export function updateContractMall(data: any) {
  return request2({
    url: '/contract/mall/update',
    data,
  })
}

export function getContractShopList(data: any) {
  return request2({
    url: '/contract/shop/list',
    data,
  })
}

export function getContractUserList(data: any) {
  return request2({
    url: '/contract/user/list',
    data,
  })
}
