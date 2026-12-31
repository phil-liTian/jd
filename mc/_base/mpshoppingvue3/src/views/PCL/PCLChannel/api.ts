import request from '@/utils/request'

/**
 * 获取渠道列表
 */
export function getChannelList(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/ProductChannel/GetList',
    method: 'post',
    data,
  })
}

/**
 * 获取集团渠道列表
 */
export function getGroupChannelList(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/ProductChannel/GetListForGroup',
    method: 'post',
    data,
  })
}

/**
 * 获取运费模板列表
 */
export function getDeliverTemplates(): Promise<unknown> {
  return request({
    url: '/api/shopping/DeliverTemplate/GetListByTierType',
    method: 'post',
  })
}

/**
 * 获取集团运费模板列表
 */
export function getGroupDeliverTemplates(groupId: string | number): Promise<unknown> {
  return request({
    url: `/api/shopping/DeliverTemplate/GetListByTierTypeForGroup?groupId=${groupId}`,
    method: 'get',
  })
}

/**
 * 新增/编辑渠道
 */
export function addUpdateChannel(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/ProductChannel/AddUpdateEntity',
    method: 'post',
    data,
  })
}

/**
 * 新增/编辑集团渠道
 */
export function addUpdateGroupChannel(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/ProductChannel/AddUpdateEntityForGroup',
    method: 'post',
    data,
  })
}

/**
 * 获取JDVOP账户余额
 */
export function getVopAccountBalance(type: number): Promise<unknown> {
  return request({
    url: `/api/shopping/ProductChannel/GetAccountBalance?type=${type}`,
    method: 'post',
  })
}

/**
 * 获取资金池余额列表
 */
export function getSettlementBalanceList(data: { ChannelID: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/ProductChannel/GetSettlementBalanceList',
    method: 'post',
    data,
  })
}