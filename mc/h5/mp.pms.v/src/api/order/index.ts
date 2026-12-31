import request from '@/utils/request'

// 合同订单分页列表
export function getPagerList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/getPagerList',
    data,
  })
}

// 查询子订单列表
export function getItemPagerList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/item/getPagerList',
    data,
  })
}

// 操作记录
export function getHistoryList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/opHistory/getHistoryList',
    data,
  })
}

// 查询主订单附属子订单列表
export function getByOrder(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/item/getByOrder',
    data,
  })
}

// 终验确认
export function orderConfirmCheck(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/confirmCheck',
    data,
  })
}

// 上线确认
export function orderConfirmOnLine(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/confirmOnLine',
    data,
  })
}

// 开通确认
export function orderConfirmOpen(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/confirmOpen',
    data,
  })
}

// 延期上线
export function orderDelayOnLine(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/delayOnLine',
    data,
  })
}

// 导出子订单列表检验
export function getPagerListCount(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/item/getPagerListCount',
    data,
  })
}

// 导出子订单列表
export function getPagerListExport(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/item/getPagerListExport',
    data,
  })
}

//填写计收周期
export function maintPeriod(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/item/maintPeriod',
    data,
  })
}

//主订单作废
export function orderMainDisable(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/disable',
    data,
  })
}

//子订单作废
export function ordeItemDisable(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/item/disable',
    data,
  })
}

//查询合同列表
export function getContractPagerList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/contract/getPagerList',
    data,
  })
}

//查询合同下拉列表
export function getContractDownList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/contract/getDownList',
    data,
  })
}

//查询商场关联的合同列表
export function getContractListByMall(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/contract/getListByMall',
    data,
  })
}

//查询合同详情
export function getContractDetail(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/contract/getDetail',
    data,
  })
}

//保存合同
export function contractSave(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/contract/save',
    data,
  })
}

//更新订单时间
export function orderItemUpdateTime(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/order/item/updateTime',
    data,
  })
}

//主订单分页列表
export function orderOnlinegetPagerList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/online/getPagerList',
    data,
  })
}

//主订单分页列表导出
export function orderOnlineExport(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/online/export',
    data,
  })
}

//导出主订单列表校验
export function orderOnlinegetPagerListCount(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/online/getPagerListCount',
    data,
  })
}

//子订单分页列表
export function orderOnlineItemgetPagerList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/online/item/getPagerList',
    data,
  })
}

//子订单分页列表导出
export function orderOnlineItemExport(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/online/item/export',
    data,
  })
}

//导出子订单列表校验
export function orderOnlineItemgetPagerListCount(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/online/item/getPagerListCount',
    data,
  })
}