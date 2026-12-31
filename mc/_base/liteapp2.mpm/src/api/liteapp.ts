import request from '@/utils/request'
import { DataInfo, getPrivacySettingInfo, savePrivacyFieldsInfo, savePrivacyAgreementInfo } from '@/typedec/liteapp'
const api = '/api/liteapp2'

/**
 * @Author: fdb
 * @Date: 2021-11-29 19:50:51
 * @Desc: 获取隐私协议列表
 */
export function getPrivacySettingList(data: DataInfo): Promise<unknown> {
  return request({
    url: api + '/setting/getPrivacySettingList',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2021-11-29 20:53:54
 * @Desc: 获取单个隐私配置
 */
export function getPrivacySetting(data: getPrivacySettingInfo): Promise<unknown> {
  return request({
    url: api + '/setting/getPrivacySetting',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2021-11-30 14:04:22
 * @Desc: 保存隐私字段
 * @Params: 保存隐私字段
 */
export function savePrivacyFields(data: savePrivacyFieldsInfo): Promise<unknown> {
  return request({
    url: api + '/setting/savePrivacyFields',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2021-11-30 19:50:39
 * @Desc: 保存隐私协议
 */
export function savePrivacyAgreement(data: savePrivacyAgreementInfo): Promise<unknown> {
  return request({
    url: api + '/setting/savePrivacyAgreement',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2021-11-30 17:26:43
 * @Desc: 获取隐私协议内容
 * @Params: 获取隐私协议内容
 */
export function getPrivacyAgreementContent(data: { fileUrl: string }): Promise<unknown> {
  return request({
    url: api + '/setting/getPrivacyAgreementContent',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2021-11-30 21:16:21
 * @Desc: 获取项目用户协议
 */
export function getMallUserAgreement(data: { mallId: number }): Promise<unknown> {
  return request({
    url: api + '/setting/getMallUserAgreement',
    data,
  })
}
