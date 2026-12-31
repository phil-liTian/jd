import request from '@/service';

/**
 * 广告素材管理接口
 */

/**
 * 分页条件查询数据
 * @param data
 */
export function getList(data: any) {
  return request({
    url: '/channel/getList',
    method: 'post',
    data,
  });
}

/**
 * 新增和修改
 * @param data
 */
export function saveOrUpdate(data: any) {
  return request({
    url: '/channel/saveOrUpdate',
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
    url: '/channel/del',
    method: 'get',
    params: query,
  });
}

/**
 * 根据id删除记录
 * @param query
 */
export function sortBy(query:any) {
  return request({
    url: '/channel/sortBy',
    method: 'get',
    params: query,
  });
}

/**
 * 根据id删除记录
 * @param query
 */
export function statusBy(query:any) {
  return request({
    url: '/channel/statusBy',
    method: 'get',
    params: query,
  });
}

/**
 * 根据id删除记录
 * @param query
 */
export function getDiyPutList() {
  return request({
    url: '/diyPageManage/getDiyPutList',
    method: 'get',
  });
}
