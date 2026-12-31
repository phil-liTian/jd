import { request } from '@/utils/request'
//创建活动
export function activityCreateApi(data) {
  return request({
    url: '/alipay/activityCreate',
    methods: 'post',
    data,
  })
}
//图片上传
export function uploadImageApi(data) {
  return request({
    url: '/alipay/uploadImage',
    methods: 'post',
    data,
  })
}
//修改活动
export function activityModifyApi(data) {
  return request({
    url: '/alipay/activityModify',
    methods: 'post',
    data,
  })
}
//获取所有支付宝商户
export function getShopListApi(data) {
  return request({
    url: '/alipay/getThirdShopList',
    methods: 'post',
    data,
  })
}
//获取所有标签
export function getTagsApi(data) {
  return request({
    url: '/tag/getList',
    methods: 'post',
    data,
  })
}
//上线活动
export function activityOnlineApi(data) {
  return request({
    url: '/alipay/activityOnline',
    methods: 'post',
    data,
  })
}

//查看活动
export function getActivityApi(data) {
  return request({
    url: '/alipay/getActivity',
    methods: 'post',
    data,
  })
}
//查看活动列表
export function getActivityListApi(data) {
  return request({
    url: '/alipay/getActivityList',
    methods: 'post',
    data,
  })
}
//领取记录列表
export function getOrderListApi(data) {
  return request({
    url: '/alipay/getOrderList',
    methods: 'post',
    data,
  })
}
// 调整每日领取限制
export function updateQtyLimitPerUserApi(data) {
  return request({
    url: '/alipay/updateQtyLimitPerUser',
    methods: 'post',
    data,
  })
}
// 调整总库存
export function appendOrdervoucherApi(data) {
  return request({
    url: '/alipay/appendOrdervoucher',
    methods: 'post',
    data,
  })
}
// 修改权重
export function updateWeightApi(data) {
  return request({
    url: '/alipay/updateWeight',
    methods: 'post',
    data,
  })
}
// 调整状态
export function activityUpdateState(data) {
  return request({
    url: '/alipay/activityUpdateState',
    methods: 'post',
    data,
  })
}
