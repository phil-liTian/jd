import request from '@/service';

/**
 * diy页面
 */

/**
 * 分页条件查询数据
 * @param query
 */
export function getList(query: any) {
  return request({
    url: '/diyPageManage/getList',
    method: 'get',
    params: query,
  });
}

/**
 * 分页条件查询数据
 * @param data
 */
export function getAdvertisingList(data: any) {
  return request({
    url: '/advertisingManagement/advertisingList',
    method: 'post',
    data,
  });
}

/**
 * 资讯 下拉框数据
 */
export function getCrowdList() {
  return request({
    url: '/informationManage/selectCrowdList',
    method: 'get',
  });
}
/**
 * 服务排序 数据
 */
export function getServiceList(data: any) {
  return request({
    url: '/serviceCategory/getCategoryList',
    method: 'post',
    data,
  });
}

/**
 * 保存自定义
 * @param data
 */
export function saveDiyInfo(data: any) {
  return request({
    url: '/diyPageManage/saveDiyInfo',
    method: 'post',
    data,
  });
}

/**
 * 编辑时根据id查询
 * @param query
 */
export function getListById(query: any) {
  return request({
    url: '/diyPageManage/getListById',
    method: 'get',
    params: query,
  });
}

/**
 * 根据id更新
 * @param data
 */
export function upDateById(data: any) {
  return request({
    url: '/diyPageManage/upDateById',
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
    url: '/diyPageManage/del',
    method: 'get',
    params: query,
  });
}
