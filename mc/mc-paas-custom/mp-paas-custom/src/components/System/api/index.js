import request from '../utils/request_sys'

import qs from 'qs'

const api = import.meta.env.MODE == 'development' ? '/sysapi' : ''
const FormContent = { 'Content-Type': 'application/x-www-form-urlencoded' }
const JsonContent = { 'Content-Type': 'application/json' }

export function getSelect(data) {
  let { iscross, ...d } = data
  let headers = iscross ? FormContent : JsonContent
  return request({
    //baseURL,
    url: api + '/Sysfunction/CommonSysfunction',
    data: iscross ? qs.stringify(d) : d,
    headers,
  })
}

export function getCategory(data) {
  let { iscross, ...d } = data
  let headers = iscross ? FormContent : JsonContent
  return request({
    //baseURL,
    url: api + '/Sysfunction/GetSysfuncCategoryList',
    data: iscross ? qs.stringify(d) : d,
    headers,
  })
}

export function getDetail(data) {
  let { iscross, ...d } = data
  let headers = iscross ? FormContent : JsonContent
  return request({
    //baseURL,
    url: api + '/Sysfunction/SysfunctionList',
    data: iscross ? qs.stringify(d) : d,
    headers,
  })
}

export function getShops(data) {
  let { iscross, ...d } = data
  let headers = iscross ? FormContent : JsonContent
  return request({
    // baseURL,
    url: api + '/Sysfunction/GetShopListByMallID',
    data: iscross ? qs.stringify(d) : d,
    headers,
  })
}

export function getChannels(data) {
  let { iscross, ...d } = data
  let headers = iscross ? FormContent : JsonContent
  return request({
    //baseURL,
    url: api + '/Sysfunction/GetChannelListByMallID',
    data: iscross ? qs.stringify(d) : d,
    headers,
  })
}
