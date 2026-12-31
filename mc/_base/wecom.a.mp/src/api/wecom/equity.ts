import request from '@/utils/request'
const api = '/api/enterprisewx'

// =========权益投放==========

// 权益投放列表
export function getEquityInvestmentListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/equityInvestment/list',
    data,
  })
}

// 停止权益投放
export function stopEquityInvestmentApi(data: any): Promise<unknown> {
  return request({
    url: api + '/equityInvestment/stopInvestment',
    data,
  })
}

// 权益投放详情
export function getEquityInvestmentDetailApi(data: any): Promise<unknown> {
  return request({
    url: api + '/equityInvestment/detail',
    data,
  })
}

// 新增、修改权益投放
export function addEquityInvestmentApi(data: any): Promise<unknown> {
  return request({
    url: api + '/equityInvestment/save',
    data,
  })
}
