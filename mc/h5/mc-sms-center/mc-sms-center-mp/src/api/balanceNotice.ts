import request from '@/utils/request'
const api = '/api/smscenter'

/**
 * @Author: lxq
 * @Date: 2023-05-17
 * @Desc: 余额提醒配置
 */
export function getSmsBalanceNoticePage(data: object): Promise<unknown> {
  return request({
    url: api + '/SmsBalanceNotice/GetSmsBalanceNoticePage',
    data,
  })
}

/**
 * @Author: lxq
 * @Date: 2023-05-17
 * @Desc: 更新余额提醒配置状态
 */
export function updateSmsBalanceNoticeStatus(data: object): Promise<unknown> {
  return request({
    url: api + '/SmsBalanceNotice/UpdateSmsBalanceNoticeStatus',
    data,
  })
}

/**
 * @Author: lxq
 * @Date: 2023-05-17
 * @Desc: 通知配置-更新
 */
export function updateBalanceNotice(data: object): Promise<unknown> {
  return request({
    url: api + '/SmsBalanceNotice/UpdateBalanceNotice',
    data,
  })
}

/**
 * @Author: lxq
 * @Date: 2023-05-17
 * @Desc: 通知配置-更新
 */
export function getBalanceNotice(data: object): Promise<unknown> {
  return request({
    url: api + '/SmsBalanceNotice/GetBalanceNotice',
    data,
  })
}

/**
 * @Author: lxq
 * @Date: 2023-05-17
 * @Desc: 获取商场配置
 */
export function getAllGroupMallList(data: object): Promise<unknown> {
  return request({
    url: api + '/SmsBalanceNotice/GetAllGroupMallList',
    data,
  })
}