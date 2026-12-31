import request from '@/utils/request'

const api = '/api/shopping/SCActivity/'

// 获取补差活动列表
export function SCActivityGetListAPI(data: any): Promise<any> {
  return request({
    url: api + 'GetList',
    data,
  })
}

// 导出补差活动
export function SCActivityExportAPI(data: any): Promise<any> {
  return request({
    url: api + 'Export',
    data,
  })
}

// 获取补差引用列表
export function SCActivityGetRefListAPI(data: any): Promise<any> {
  return request({
    url: api + 'GetSCRefList',
    data,
  })
}

// 获取补差活动详情
export function SCActivityGetDetailAPI(data: any): Promise<any> {
  return request({
    url: api + 'GetDetail',
    data,
  })
}

// 保存补差活动
export function SCActivitySaveAPI(data: any): Promise<any> {
  return request({
    url: api + 'Save',
    data,
  })
}

// 上线
export function SCActivityOnlineAPI(data: any): Promise<any> {
  return request({
    url: api + 'Online',
    data,
  })
}

// 下线
export function SCActivityOfflineAPI(data: any): Promise<any> {
  return request({
    url: api + 'Offline',
    data,
  })
}

// 删除
export function SCActivityDeleteAPI(data: any): Promise<any> {
  return request({
    url: api + 'Delete',
    data,
  })
}

// 获取补差商户列表
export function SCActivityGetRefShopListAPI(data: any): Promise<any> {
  return request({
    url: api + 'GetRefShopList',
    data,
  })
}