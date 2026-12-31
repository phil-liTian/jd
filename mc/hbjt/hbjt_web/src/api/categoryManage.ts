import request from '@/service';

/**
 * 分页条件查询数据
 * @param data
 */
export function getList(data: any) {
  return request({
    url: '/goodsCategory/getGoodsCategoryList',
    method: 'post',
    data,
  });
}
export function getCategoryLevelOptions(query:any) {
  return request({
    url: '/memberCenter/getSelectInfo',
    method: 'get',
    params: query,
  });
}

export function addOrUpdateCategory(data: any) {
  return request({
    url: '/goodsCategory/addOrUpdateCategory',
    method: 'post',
    data,
  });
}

export function getOneGoodsCategory(query:any) {
  return request({
    url: '/goodsCategory/getOneGoodsCategory',
    method: 'get',
    params: query,
  });
}

export function deleteCategory(query:any) {
  return request({
    url: '/goodsCategory/deleteGoodsCategory',
    method: 'get',
    params: query,
  });
}

/**
 * 删除前触发是否存在该品类商品验证
 * @param query
 */
export function checkDelete(query:any) {
  return request({
    url: '/goodsCategory/checkDelete',
    method: 'get',
    params: query,
  });
}

export function sort(query:any) {
  return request({
    url: '/goodsCategory/sort',
    method: 'get',
    params: query,
  });
}
