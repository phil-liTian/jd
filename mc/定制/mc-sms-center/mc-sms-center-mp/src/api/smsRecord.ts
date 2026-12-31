import request from '@/utils/request'
const api = '/api/smscenter'
/**
 * @Author: lxq
 * @Date: 2023-05-17
 * @Desc: 获取短信日志
 */
export function getSmsSendThirdLogPage(data: object): Promise<unknown> {
    return request({
      url: api + '/SmsSendThirdLog/GetSmsSendThirdLogPage',
      data,
    })
  }