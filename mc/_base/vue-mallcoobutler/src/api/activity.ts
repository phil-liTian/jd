import request from '@/utils/request_shopping'

//查询活动分类列表
export function getCategoryList(data: any): Promise<unknown> {
  return request({
    url: '/api/hui/Activity/GetCategoryList',
    data,
  })
}
//查询活动列表
export function getActivityList(data: any): Promise<unknown> {
  return request({
    url: '/api/hui/Activity/GetActivityList',
    data,
  })
}
//查询活动详情
export function getActInfo(data: any): Promise<unknown> {
  return request({
    url: '/api/hui/Activity/GetActInfo',
    data,
  })
}
//上线活动
export function onLineActivity(data: any): Promise<unknown> {
  return request({
    url: '/api/hui/Activity/OnLineActivity',
    data,
  })
}
//下线活动
export function offLineActivity(data: any): Promise<unknown> {
  return request({
    url: '/api/hui/Activity/OffLineActivity',
    data,
  })
}
//活动删除
export function delActivity(data: any): Promise<unknown> {
  return request({
    url: '/api/hui/Activity/DelActivity',
    data,
  })
}
//活动删除
export function activityRegister(data: any): Promise<unknown> {
  return request({
    url: '/api/hui/Activity/ActivityRegister',
    data,
  })
}
//报名记录列表
export function getSignList(data: any): Promise<unknown> {
  return request({
    url: '/api/hui/Activity/GetSignList',
    data,
  })
}
//活动订单列表
export function getOrderList(data: any): Promise<unknown> {
  return request({
    url: '/api/hui/Activity/GetOrderList',
    data,
  })
}
//获取积分兑换比例
export function getBonusScaler(data: any): Promise<unknown> {
  return request({
    url: '/api/hui/Activity/GetBonusScaler',
    data,
  })
}

//查询会员卡等级
export function getMemberCard(data: any): Promise<unknown> {
  return request({
    url: '/api/hui/Activity/GetCardMemberList',
    data,
  })
}
