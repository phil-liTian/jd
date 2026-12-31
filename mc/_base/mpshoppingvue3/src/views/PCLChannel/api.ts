import request from '@/utils/request'

const API_BASE = '/api/shopping/ProductChannel'

export function getChannelListAPI(data: any) {
  return request({
    url: `${API_BASE}/GetListForPCL`,
    method: 'post',
    data,
  })
}

export function addUpdateChannelAPI(data: any) {
  return request({
    url: `${API_BASE}/AddUpdateEntity`,
    method: 'post',
    data,
  })
}

export function deleteChannelAPI(id: number, status: number) {
  return request({
    url: `/PCLChannels/DeleteChannel`,
    method: 'post',
    data: { id, status },
  })
}

export function getVOPAccountBalanceAPI(type: number) {
  return request({
    url: `/PCLChannel/VopAccountBalance?type=${type}`,
    method: 'post',
  })
}

export function getSettlementBalanceListAPI(channelID: number) {
  return request({
    url: `/PCLChannel/SettlementBalanceList`,
    method: 'post',
    data: { ChannelID: channelID },
  })
}

export function getDeliverTemplatesAPI(data: any) {
  return request({
    url: `/PCLChannel/GetDeliverTemplates`,
    method: 'post',
    data,
  })
}

export function getDeliverTemplatesForGroupAPI(data: any) {
  return request({
    url: `/PCLChannel/GetDeliverTemplatesForGroup`,
    method: 'post',
    data,
  })
}
