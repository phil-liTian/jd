import request from '@/service';

/**
 * 运营端商品管理-商超
 */

/**
 * 分页条件查询数据
 * @param data
 */
export function getList(data: any) {
  return request({
    url: '/goodsManage/getSupermarketList',
    method: 'post',
    data,
  });
}

/**
 * 查询全部类目
 * @param query
 */
export function getAllCategories(query:any) {
  return request({
    url: '/goodsCategory/getAllCategories',
    method: 'get',
    params: query,
  });
}

/**
 * 商品管理-商超-批量上下架
 * @param data
 */
export function batchUpOrDown(data: any) {
  return request({
    url: '/goodsManage/batchUpOrDown',
    method: 'post',
    data,
  });
}

/**
 * 商品管理-商超-查看详情
 * @param data
 */
export function getSupermarketDetail(query: any) {
  return request({
    url: '/goodsManage/getSupermarketDetail',
    method: 'get',
    params: query,
  });
}
