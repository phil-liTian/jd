import request from '@/utils/request'
const api = '/api/msg2'

export function GetChannels(data: any): Promise<unknown> {
  return request({
    url: api + '/channel/getChannels',
    data,
  })
}

export function GetUsefulEvent(data: any): Promise<unknown> {
  return request({
    url: api + '/InitiativePush/getUsefulEvent',
    data,
  })
}

export function GetEventAllConfig(data: any): Promise<unknown> {
  return request({
    url: api + '/sendConfig/getEventAllConfig',
    data,
  })
}

export function SaveSendConfig(data: any): Promise<unknown> {
  return request({
    url: api + '/sendConfig/saveSendConfig',
    data,
  })
}