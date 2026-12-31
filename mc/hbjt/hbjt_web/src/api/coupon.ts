import request from '@/service';

/**
 * @description: 根据shopId获取商品列表
 * @date: 2023-08-05 14:51:03
 * @params:
 */

export function getSupermarketList(data: any) {
  return request({
    url: '/coupon/getGoodsList',
    method: 'get',
    params: data,
  });
}

/**
 * @description: 保存优惠券
 * @date: 2023-08-05 14:51:03
 * @params:
 */

export function saveCoupon(data: any) {
  return request({
    url: '/coupon/saveCoupon',
    method: 'post',
    data,
  });
}

/**
 * @description: shopTree
 * @date: 2023-08-05 15:43:56
 * @params:
 */

export function shopTree(data: any) {
  return request({
    url: '/coupon/shopTree',
    method: 'get',
    params: data,
  });
}

/**
 * @description: 获取优惠券列表
 * @date: 2023-08-07 09:34:55
 * @params:
 */
export function getList(data: any) {
  return request({
    url: '/coupon/getList',
    method: 'post',
    data,
  });
}

/**
 * @description: 获取品牌
 * @date: 2023-08-07 15:22:45
 * @params:
 */
export function getGoodsBrandList(data: any) {
  return request({
    url: '/coupon/getGoodsBrandList',
    method: 'get',
    params: data,
  });
}

/**
 * @description: 获取品牌
 * @date: 2023-08-07 15:22:45
 * @params:
 */
export function importPhone(data: any) {
  return request({
    url: '/importData/importPhone',
    method: 'post',
    headers: {
      'Content-Type': 'multipart/form-data',
    },
    data,
  });
}

/**
 * @description: 根据id获取编辑详情
 * @date: 2023-08-08 16:59:12
 * @params:
 */
export function getCouponInfoById(data: any) {
  return request({
    url: '/coupon/getCouponInfoById',
    method: 'get',
    params: data,
  });
}

/**
 * @description: 根据id获取查看的详情
 * @date: 2023-08-08 17:26:41
 * @params:
 */
export function getCouponDetail(data: any) {
  return request({
    url: '/coupon/getCouponDetail',
    method: 'get',
    params: data,
  });
}

/**
 * @description: 提交审核
 * @date: 2023-08-09 09:40:18
 * @params:
 */
export function comeReview(data: any) {
  return request({
    url: '/coupon/comeReview',
    method: 'get',
    params: data,
  });
}

/**
 * @description: 获取审核列表
 * @date: 2023-08-09 10:04:52
 * @params:
 */
export function getReviewRecord(data: any) {
  return request({
    url: '/coupon/getReviewRecord',
    method: 'get',
    params: data,
  });
}

/**
 * @description: 上下架
 * @date: 2023-08-09 10:49:52
 * @params:
 */
export function updateStatus(data: any) {
  return request({
    url: '/coupon/updateStatus',
    method: 'get',
    params: data,
  });
}

/**
 * @description: 优惠券修改
 * @date: 2023-08-09 10:49:52
 * @params:
 */
export function redactCoupon(data: any) {
  return request({
    url: '/coupon/redactCoupon',
    method: 'post',
    data,
  });
}

/**
 * @description: 优惠券Id获取配置信息
 * @date: 2023-08-09 10:49:52
 * @params:
 */
export function getCouponRelevance(data: any) {
  return request({
    url: '/coupon/getCouponRelevance',
    method: 'get',
    params: data,
  });
}

export function getTableData(data: any) {
  return request({
    url: '/coupon/userCouponRecord',
    method: 'post',
    data,
  });
}

// 充电桩优惠券
export function getChargingList(data: any) {
  return request({
    url: '/coupon/getChargingList',
    method: 'post',
    data,
  });
}
// 发放充电桩优惠券
export function sendCard(data: any) {
  return request({
    url: '/coupon/sendCard',
    method: 'post',
    data,
  });
}
// 充电桩券领取核销记录
export function getThreeCouponRecord(data: any) {
  return request({
    url: '/coupon/getThreeCouponRecord',
    method: 'post',
    data,
  });
}
