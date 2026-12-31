import request from '@/utils/request'
import { ElMessage } from 'element-plus'
const requestNew = async (data: any) => {
  //包一下  错误提示
  const r: any = await request(data)
  console.log(r,'r')
  if (r?.d?.bizCode !== 1) {
    ElMessage.error(r?.d?.msg || '操作失败')
    return Promise.reject(r)
  }
  if (r instanceof Blob) {
    return r
  }
  return Promise.resolve(r.d)
}
// 新增/编辑体验活动
export function saveExperienceActivity(data: any) {
  return requestNew({
    url: '/api/paas-custom/experience/saveExperienceActivity',
    data,
  })
}

//体验活动详情
export function getActivityDetail(data: any) {
  return requestNew({
    url: '/api/paas-custom/experience/getExperienceActivityDetail',
    data,
  })
}
//活动列表
export function getExperienceActivityList(data: any) {
  return requestNew({
    url: '/api/paas-custom/experience/getExperienceActivityList',
    data,
  })
}
//c查询 投放项目 下拉
export function innerList(data: any, id: string) {
  return request({
    url: '/api/pmsn/organization/project/innerList/' + id,
    params: data,
    method: 'get',
  })
}
//新增 编辑口令
export function saveExperiencePassword(data: any) {
  return requestNew({
    url: '/api/paas-custom/experience/saveExperiencePassword',
    data,
  })
}

//口令列表
export function getExperiencePasswordList(data: any) {
  return requestNew({
    url: '/api/paas-custom/experience/getExperiencePasswordList',
    data,
  })
}

//体验口令操作
export function operateExperiencePassword(data: any) {
  return requestNew({
    url: '/api/paas-custom/experience/operateExperiencePassword',
    data,
  })
}

//修改体验活动状态
export function updateExperienceActivityStatus(data: any) {
  return requestNew({
    url: '/api/paas-custom/experience/updateExperienceActivityStatus',
    data,
  })
}
//兑换记录列表
export function getExchangeRecordList(data: any) {
  return requestNew({
    url: '/api/paas-custom/experience/getExchangeRecordList',
    data,
  })
}

// 下载小程序码
export function getPathWxaCode(data: any) {
  return request({
    url: '/api/paas-custom/experience/getPathWxaCode',
    data,
  })
}

// 导出兑换记录
export function downloadExchangeRecord(data: any) {
  return requestNew({
    url: '/api/paas-custom/experience/downloadExchangeRecord',
    params: data,
    method: 'get',
    responseType: 'blob',
  })
}

// 导出有效口令
export function downloadOffRecord(data: any) {
  return requestNew({
    url: '/api/paas-custom/experience/downloadExperiencePassword',
    params: data,
    method: 'get',
    // responseType: 'blob',
  })
}

// 获取小程序appid
export function acquireWxMiniAppList(data: any) {
  return request({
    url: '/api/paas-custom/experience/acquireWxMiniAppList',
    data,
  })
}
// 获取商场卡级
export function getMemberCardConfig(data:any) {
  return request({
    url: '/api/paas-custom/experience/getMemberCardConfig',
    data
  })
}
// 导出兑换码
export function downloadExperienceRedemption(data:any) {
  return requestNew({
    url: '/api/paas-custom/experience/downloadExperienceRedemption',
    method: 'get',
    // responseType: 'blob',
    params:data
  })
}


export function generateRedemptionCodes() {
  return request({
    url: '/api/paas-custom/experience/generateRedemptionCodes',
    data:{count:50}
  })
}

