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
    url: '/advertisingManagement/getList',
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
    url: '/advertisingManagement/saveOrUpdate',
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
    url: '/advertisingManagement/del',
    method: 'get',
    params: query,
  });
}

/* 获取投放位置树数据 */
export function shopTreeList(data:any) {
  return request({
    url: '/advertisingManagement/shopTreeList',
    method: 'post',
    data,
  });
}

/* 投放广告 */
export function saveAdvertisingPut(data:any) {
  return request({
    url: '/advertisingManagement/saveAdvertisingPut',
    method: 'post',
    data,
  });
}

/* 投放单个广告 */
export function savePutOne(query:any) {
  return request({
    url: '/advertisingManagement/savePutOne',
    method: 'get',
    params: query,
  });
}

/* 检查投放广告 */
export function checkPut(data:any) {
  return request({
    url: '/advertisingManagement/checkPut',
    method: 'post',
    data,
  });
}

/* 检查投放广告 */
export function getPutList(data:any) {
  return request({
    url: '/advertisingManagement/getPutList',
    method: 'get',
    params: data,
  });
}

/* 获取投放列表 */
export function getALLDataList(data:any) {
  return request({
    url: '/advertisingManagement/getALLDataList',
    method: 'get',
    params: data,
  });
}

/* 左右移动 */
export function ortBy(data:any) {
  return request({
    url: '/advertisingManagement/sortBy',
    method: 'get',
    params: data,
  });
}
/* 左右移动 */
export function getDiyPutList(data:any) {
  return request({
    url: '/diyPageManage/getDiyPutList',
    method: 'get',
    params: data,
  });
}
