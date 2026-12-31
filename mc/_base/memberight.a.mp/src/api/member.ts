import request from '@/utils/request'
import qs from 'qs'
import {
  DataInfo,
  getPrivacySettingInfo,
  savePrivacyFieldsInfo,
  savePrivacyAgreementInfo,
  memberConfiguresListInfo,
  memberConfiguresUpdateSortNo,
  memberConfiguresUpdateBizStatus,
  memberCards,
} from '@/typedec/member'
import config from '@/utils/config'
const api = '/api/memberight'
// const api_ims = process.env.NODE_ENV === 'development' ? '/api_ims' : process.env.VUE_APP_LOCAL_IMS
const api_ims = config.imsNewUrl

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

export function getMemberList(data: memberConfiguresListInfo): Promise<unknown> {
  return request({
    url: api + '/memberprivilege/getPage',
    data,
  })
}

export function updateSortNo(data: memberConfiguresUpdateSortNo): Promise<unknown> {
  return request({
    url: api + '/memberprivilege/updateSortNo',
    data,
  })
}

export function updateBizStatus(data: memberConfiguresUpdateBizStatus): Promise<unknown> {
  return request({
    url: api + '/memberprivilege/updateBizStatus',
    data,
  })
}

export function getMemberCards(data: memberCards): Promise<unknown> {
  return request({
    url: api + '/memberprivilege/getMemberCardConfigs',
    data,
  })
}

export function saveMember(data: any): Promise<unknown> {
  return request({
    url: api + '/memberprivilege/insertOrUpdate',
    data,
  })
}

export function getMemberData(data: any): Promise<unknown> {
  return request({
    url: api + '/memberprivilege/getById',
    data,
  })
}

export function getPrivilegeStyles(data: any): Promise<unknown> {
  return request({
    url: api + '/memberprivilege/getActivedPrivilegeStyle',
    data,
  })
}

export function savePrivilegeStyles(data: any): Promise<unknown> {
  return request({
    url: api + '/memberprivilege/updatePrivilegeStyle',
    data,
  })
}

export function getUnusedMemberPrivilegeNo(data: any): Promise<unknown> {
  return request({
    url: api + '/memberprivilege/getUnusedMemberPrivilegeNo',
    data,
  })
}

export function getActivityList(data: any): Promise<unknown> {
  return request({
    url: '/api/mp/Sysfunction/SysfunctionList',
    data,
  })
}

// const qs = (data: any) => {
//   const ret: FormData = new FormData()
//   for (const it in data) {
//     ret.append(encodeURIComponent(it), encodeURIComponent(data[it]))
//   }
//   return ret
// }
export function GetIMSProjectID(data: any): Promise<unknown> {
  return request({
    url: `${api_ims}/api/ims/v3/home/getProjectIdByMallID?mallID=${data.mallID}`,
    data: {},
    method: 'get',
  })
}

export function EnablePlan(data: any, data1: any): Promise<unknown> {
  return request(
    {
      url: `${api_ims}/api/ims/marketingPlanGroup/enableAutoPlan`,
      data,
    },
    data1
  )
}

export function GetPlanList(data: any, data1: any): Promise<unknown> {
  return request(
    {
      url: `${api_ims}/api/ims/marketingPlanGroup/getPlanGroupList`,
      data,
    },
    data1
  )
}

export function DisablePlans(data: any, data1: any): Promise<unknown> {
  return request(
    {
      url: `${api_ims}/api/ims/marketingPlanGroup/enableAutoPlan`,
      data,
    },
    data1
  )
}

export function getMemberCardConfigEquitySetting(data: any): Promise<unknown> {
  return request({
    url: api + '/memberprivilege/getMemberCardConfigEquitySetting',
    data,
  })
}

export function memberCardConfigEquitySettingSave(data: any): Promise<unknown> {
  return request({
    url: api + '/memberprivilege/memberCardConfigEquitySettingSave',
    data,
  })
}
