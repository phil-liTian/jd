import request from '@/utils/request'
const api = '/api/smscenter'

/**
 * @Author: lxq
 * @Date: 2023-05-17
 * @Desc: 获取短信配置列表
 */
export function getSmsSettingPage(data: object): Promise<unknown> {
  return request({
    url: api + '/SmsSetting/GetSmsSettingPage',
    data,
  })
}

/**
 * @Author: lxq
 * @Date: 2023-05-17
 * @Desc: 获取短信配置详情
 */
export function getSmsSetting(data: object): Promise<unknown> {
  return request({
    url: api + '/SmsSetting/GetSmsSetting',
    data,
  })
}

/**
 * @Author: lxq
 * @Date: 2023-05-17
 * @Desc: 更新短信配置
 */
export function updateSmsSetting(data: object): Promise<unknown> {
  return request({
    url: api + '/SmsSetting/UpdateSmsSetting',
    data,
  })
}

/**
 * @Author: lxq
 * @Date: 2023-05-17
 * @Desc: 更新短信配置状态
 */
export function updateSmsSettingStatus(data: object): Promise<unknown> {
  return request({
    url: api + '/SmsSetting/UpdateSmsSettingStatus',
    data,
  })
}

/**
 * @Author: lxq
 * @Date: 2023-11-29
 * @Desc: 快捷配置
 */
export function updateShortcutSmsSetting(data: object): Promise<unknown> {
  return request({
    url: api + '/SmsSetting/UpdateShortcutSmsSetting',
    data,
  })
}