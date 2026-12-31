import request from '@/service';

/**
 * @description: 查询优惠券待审核的列表
 * @date: 2023-08-10 19:42:52
 * @params:
 */
export function getCouponReviewList(data: any) {
  return request({
    url: '/auditCenter/getCouponReviewList',
    method: 'get',
    params: data,
  });
}

/**
 * @description: 已审核列表
 * @date: 2023-08-10 19:43:32
 * @params:
 */
export function getCouponAuditedList(data: any) {
  return request({
    url: '/auditCenter/getCouponAuditedList',
    method: 'post',
    data,
  });
}

/**
 * @description:
 * @date: 2023-08-10 21:10:31
 * @params:
 */
export function getCouponDetail(data: any) {
  return request({
    url: '/auditCenter/getCouponDetail',
    method: 'get',
    params: data,
  });
}

/**
 * @description:审核通过、驳回
 * @date: 2023-08-10 21:10:31
 * @params:
 */
export function updateStatus(data: any) {
  return request({
    url: '/auditCenter/updateCouponStatus',
    method: 'post',
    data,
  });
}

/**
 * @description:审核通过、审核列表
 * @date: 2023-08-10 21:10:31
 * @params:
 */
export function getCouponReviewRecord(data: any) {
  return request({
    url: '/auditCenter/getCouponReviewRecord',
    method: 'get',
    params: data,
  });
}

export function getTableData(data: any) {
  return request({
    url: '/dataCenter/getCheckList',
    method: 'post',
    data,
  });
}
