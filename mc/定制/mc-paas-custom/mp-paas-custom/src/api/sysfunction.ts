import request from '@/utils/request_fn'
const api = import.meta.env.MODE == 'development' ? '/sysapi' : ''
///获取url
export function GetSysfunctionUrlByObj(data: any) {
  return request({
    url: api + '/api/mp/Sysfunction/GetSysfunctionUrlByObj',
    data,
  })
}

///获取详情
export function GetSysfunctionResList(data: any) {
  return request({
    url: api + '/api/mp/Sysfunction/GetSysfunctionResList',
    data,
  })
}

//更新
export function UpdateSysfunctionRes(data: any) {
  return request({
    url: api + '/api/mp/Sysfunction/UpdateSysfunctionRes',
    data,
  })
}

//更新
export function GetSysfuncCategoryList(data: any) {
  return request({
    url: api + '/api/mp/Sysfunction/GetSysfuncCategoryList',
    data,
  })
}
