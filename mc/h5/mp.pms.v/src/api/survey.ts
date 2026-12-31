import request from '@/utils/request'

// 领取奖励列表
export function getReceiveList(data: any): Promise<unknown> {
  return request({
    url: '/api/wenjuan/Survey/getReceiveList',
    data,
  })
}

// 获取问卷列表
export function getSurveyList(data: any): Promise<unknown> {
  return request({
    url: '/api/wenjuan/Survey/getSurveyList',
    data,
  })
}

// 查询账号信息
export function getUserInfo(data: any): Promise<unknown> {
  return request({
    url: '/api/wenjuan/Survey/getUserInfo',
    data,
  })
}

// 刷新问卷数据
export function refreshOrderList(data: any): Promise<unknown> {
  return request({
    url: '/api/wenjuan/Survey/refreshOrderList',
    data,
  })
}

// 创建账号
export function registerAccount(data: any): Promise<unknown> {
  return request({
    url: '/api/wenjuan/Survey/registerAccount',
    data,
  })
}

//设置奖励
export function setSurveyPrize(data: any): Promise<unknown> {
  return request({
    url: '/api/wenjuan/Survey/setSurveyPrize',
    data,
  })
}

//获取设置奖励详情
export function getSurveyPrizeInfo(data: any): Promise<unknown> {
  return request({
    url: '/api/wenjuan/Survey/getSurveyPrizeInfo',
    data,
  })
}

//领取奖励详情
export function getReceivePrizeDetail(data: any): Promise<unknown> {
  return request({
    url: '/api/wenjuan/Survey/getReceivePrizeDetail',
    data,
  })
}

//获取解绑列表
export function getUnbindingList(data: any): Promise<unknown> {
  return request({
    url: '/api/wenjuan/Operate/getUnbindingList',
    data,
  })
}

//解绑动作-确认解绑
export function addUnbindingConfirm(data: any): Promise<unknown> {
  return request({
    url: '/api/wenjuan/Operate/addUnbindingConfirm',
    data,
  })
}

//解绑动作-查询
export function getUnbindingSelect(data: any): Promise<unknown> {
  return request({
    url: '/api/wenjuan/Operate/getUnbindingSelect',
    data,
  })
}

//领奖重试
export function getRewardRetry(data: any): Promise<unknown> {
  return request({
    url: '/api/wenjuan/Survey/getRewardRetry',
    data,
  })
}

//更新企业成员列表
export function refreshEntMemberList(data: any): Promise<unknown> {
  return request({
    url: '/api/wenjuan/Operate/refreshEntMemberList ',
    data,
  })
}