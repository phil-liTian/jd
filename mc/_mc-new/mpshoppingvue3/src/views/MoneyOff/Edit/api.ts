import request from '@/utils/request'

// 获取满减活动详情
export const getMoneyOffDetail = (data: { MallID: number; ID: number }) => {
  return request({
    url: '/api/shopping/MoneyOff/GetDetail',
    method: 'post',
    data
  })
}

// 保存满减活动
export const saveMoneyOff = (data: any) => {
  return request({
    url: '/api/shopping/MoneyOff/Save',
    method: 'post',
    data
  })
}

// 上线
export const onlineMoneyOff = (data: { MallID: number; ID: number }) => {
  return request({
    url: '/api/shopping/MoneyOff/Online',
    method: 'post',
    data
  })
}

// 下线
export const offlineMoneyOff = (data: { MallID: number; ID: number }) => {
  return request({
    url: '/api/shopping/MoneyOff/Offline',
    method: 'post',
    data
  })
}

// 删除
export const deleteMoneyOff = (data: { MallID: number; ID: number }) => {
  return request({
    url: '/api/shopping/MoneyOff/Delete',
    method: 'post',
    data
  })
}

// 获取列表
export const getMoneyOffList = (data: any) => {
  return request({
    url: '/api/shopping/MoneyOff/GetList',
    method: 'post',
    data
  })
}

// 导出
export const exportMoneyOff = (data: any) => {
  return request({
    url: '/api/shopping/MoneyOff/Export',
    method: 'post',
    data
  })
}

export const getMoneyOffProductList = (data: {
  MallID: number
  ShopID?: number
  Keyword?: string
  PageIndex: number
  PageSize: number,
  includePCL:boolean,
  includeGroupPCL:boolean,
}) => {
  return request({
    url: `/api/shopping/Product/GetSkuForSelect?mallId=${data.MallID}`,
    method: 'post',
    data
  })
}
