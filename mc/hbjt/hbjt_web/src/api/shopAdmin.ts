import request from '@/service';

/**
 * 分页条件查询数据
 * @param data
 */
export function getList(data: any) {
  return request({
    url: '/admin/shopManagerList',
    method: 'post',
    data,
  });
}

/**
 * 根据id删除记录
 * @param query
 */
export function del(query:any) {
  return request({
    url: '/admin/deleteShopManager',
    method: 'get',
    params: query,
  });
}

/**
 * 添加管理员
 * @param data
 */
export function addShopManager(data: any) {
  return request({
    url: '/admin/addShopManager',
    method: 'post',
    data,
  });
}

/**
 * 修改管理员
 * @param data
 */
export function updateShopManager(data: any) {
  return request({
    url: '/admin/updateShopDeptManager',
    method: 'post',
    data,
  });
}

/**
 * 获取门店树状列表
 * @param data
 */
export function shopTreeList(data: any) {
  return request({
    url: '/admin/shopTreeList',
    method: 'post',
    data,
  });
}

export function selectShopDeptManager(data: any) {
  return request({
    url: '/admin/selectShopDeptManager',
    method: 'get',
    params: data,
  });
}
