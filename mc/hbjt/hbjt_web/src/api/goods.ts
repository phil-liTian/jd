import request from '@/service';

/**
 * @description: 创建商品
 * @date: 2023-07-28 15:58:41
 * @params:
 */
export function createGoods(query:any) {
  return request({
    url: '/goodsManage/saveRepastGoods',
    method: 'post',
    data: query,
  });
}

/**
 * @description: 获取商品列表
 * @date: 2023-07-29 10:49:53
 * @params:
 */
export function getRepastGoodsList(query:any) {
  return request({
    url: '/goodsManage/getRepastGoodsList',
    method: 'post',
    data: query,
  });
}

/**
 * @description: 获取商品分类
 * @date: 2023-07-29 11:13:34
 * @params:
 */
export function etGoodsCategoryList(query:any) {
  return request({
    url: '/goodsCategory/getGoodsCategoryList',
    method: 'post',
    data: query,
  });
}

/**
 * @description: 提交审核
 * @date: 2023-07-29 11:13:34
 * @params:
 */
export function comeUpForReview(query:any) {
  return request({
    url: '/goodsManage/comeUpForReview',
    method: 'get',
    params: query,
  });
}

/**
 * @description: 审核记录
 * @date: 2023-07-29 11:13:34
 * @params:
 */
export function getReviewRecord(query:any) {
  return request({
    url: '/goodsManage/getReviewRecord',
    method: 'get',
    params: query,
  });
}

/**
 * @description: 详情
 * @date: 2023-07-29 15:30:36
 * @params:
 */
export function getInfoById(query:any) {
  return request({
    url: '/goodsManage/getInfoById',
    method: 'get',
    params: query,
  });
}

/**
 * @description: 详情
 * @date: 2023-07-29 15:30:36
 * @params:
 */
export function repastUpOrDown(query:any) {
  return request({
    url: '/goodsManage/repastUpOrDown',
    method: 'get',
    params: query,
  });
}

/**
 * @description: 更新
 * @date: 2023-07-29 16:38:27
 * @params:
 */
export function updateRepastGoods(query:any) {
  return request({
    url: '/goodsManage/updateRepastGoods',
    method: 'post',
    data: query,
  });
}

/**
 * @description: 更新库存
 * @date: 2023-07-29 16:38:27
 * @params:
 */
export function updateRepastInventory(query:any) {
  return request({
    url: '/goodsManage/updateRepastInventory',
    method: 'get',
    params: query,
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
