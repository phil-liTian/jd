import { request_pms,request_survey } from '@/utils/request'

// 领取奖励列表
export function getReceiveList(data) {
  return request_survey({
    url: '/Survey/getReceiveList',
    data,
  })
}

// 获取问卷列表
export function getSurveyList(data) {
  return request_survey({
    url: '/Survey/getSurveyList',
    data,
  })
}

// 查询账号信息
export function getUserInfo(data) {
  return request_survey({
    url: '/Survey/getUserInfo',
    data,
  })
}

// 刷新问卷数据
export function refreshOrderList(data) {
  return request_survey({
    url: '/Survey/refreshOrderList',
    data,
  })
}

// 创建账号
export function registerAccount(data) {
  return request_survey({
    url: '/Survey/registerAccount',
    data,
  })
}

//设置奖励
export function setSurveyPrize(data) {
  return request_survey({
    url: '/Survey/setSurveyPrize',
    data,
  })
}

//获取设置奖励详情
export function getSurveyPrizeInfo(data) {
  return request_survey({
    url: '/Survey/getSurveyPrizeInfo',
    data,
  })
}

//领取奖励详情
export function getReceivePrizeDetail(data) {
  return request_survey({
    url: '/Survey/getReceivePrizeDetail',
    data,
  })
}

//获取解绑列表
export function getUnbindingList(data) {
  return request_survey({
    url: '/Operate/getUnbindingList',
    data,
  })
}

//解绑动作-确认解绑
export function addUnbindingConfirm(data) {
  return request_survey({
    url: '/Operate/addUnbindingConfirm',
    data,
  })
}

//解绑动作-查询
export function getUnbindingSelect(data) {
  return request_survey({
    url: '/Operate/getUnbindingSelect',
    data,
  })
}

//领奖重试
export function getRewardRetry(data) {
  return request_survey({
    url: '/Survey/getRewardRetry',
    data,
  })
}

//更新企业成员列表
export function refreshEntMemberList(data) {
  return request_survey({
    url: '/Operate/refreshEntMemberList',
    data,
  })
}

// 获取商场下拉列表
export function getMallList(data) {
  return request_pms({
    url: '/service/getMallBriList',
    data,
  })
}