import request from '@/utils/request'
const api = '/api/smscenter'

/**
 * @Author: lxq
 * @Date: 2023-05-17
 * @Desc: 模拟发送
 */
export function send(data: object): Promise<unknown> {
  return request({
    url: api + '/SmsTools/Send',
    data,
  })
}