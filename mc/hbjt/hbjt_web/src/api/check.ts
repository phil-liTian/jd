import request from '@/service';

/**
 * @description: 待审核列表
 * @date: 2023-08-03 14:44:36
 * @params:
 */
export function getWaitForReviewList(data: any) {
  return request({
    url: '/auditCenter/getWaitForReviewList',
    method: 'post',
    data,
  });
}

/**
 * @description: 已审核列表
 * @date: 2023-08-03 14:44:44
 * @params:
 */
export function getAuditedList(data: any) {
  return request({
    url: '/auditCenter/getAuditedList',
    method: 'post',
    data,
  });
}

/**
 * @description: 审核详情
 * @date: 2023-08-03 14:44:44
 * @params:
 */
export function getDetail(data: any) {
  return request({
    url: '/auditCenter/getDetail',
    method: 'get',
    params: data,
  });
}

/**
 * @description: 通过审核
 * @date: 2023-08-03 14:44:44
 * @params:
 */
export function updateStatus(data: any) {
  return request({
    url: '/auditCenter/updateStatus',
    method: 'post',
    data,
  });
}
/**
 * @description: 根据type获取全部商品品类
 * @date: 2023-08-01 20:10:01
 * @params:
 */
export function getAllCategories(query:any) {
  return request({
    url: '/goodsCategory/getAllCategories',
    method: 'get',
    params: query,
  });
}
/**
 * 所有店铺
 * @param data
 */
export function getList(data: any) {
  return request({
    url: '/admin/getALLShopSelect',
    method: 'get',
    params: data,
  });
}

/**
 * @description: 审核记录
 * @date: 2023-08-10 19:20:04
 * @params:
 */

export function getReviewRecord(data: any) {
  return request({
    url: '/auditCenter/getReviewRecord',
    method: 'get',
    params: data,
  });
}

/**
 * 所有类型为 餐饮的所属店铺
 * @param data
 */
export function getShopNameList(data: any) {
  return request({
    url: '/admin/getALLShopSelect',
    method: 'get',
    params: data,
  });
}

/**
 * 获取所属类目下拉数据
 * @param data
 */
export function goodsCategoryOptions(data: any) {
  return request({
    url: '/goodsCategory/getCategories',
    method: 'get',
    params: data,
  });
}
