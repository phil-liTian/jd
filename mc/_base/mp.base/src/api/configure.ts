import request from '@/utils/request_midend'
const api = '/api/base'

/**
 * @Author: xm
 * @Desc: 获取业态列表
 */
export function getCategoryList(data: object): Promise<unknown> {
  return request({
    url: api + '/category/all/list',
    data,
  })
}
/**
 * @Author: xm
 * @Desc: 删除业态
 */
export function deleteCategory(params: { id: number }): Promise<unknown> {
  return request({
    url: api + '/category/delete',
    params,
  })
}

/**
 * @Author: xm
 * @Desc: 导出业态列表
 */
export function exportList(data: object): Promise<unknown> {
  return request({
    url: api + '/category/export',
    data,
  })
}

/**
 * @Author: xm
 * @Desc: 查询单个业态
 */
export function select(params: { id: any }): Promise<unknown> {
  return request({
    method: 'get',
    url: api + '/category/get',
    params,
  })
}

/**
 * @Author: xm
 * @Desc: 新增业态
 */
export function insert(data: object): Promise<unknown> {
  return request({
    url: api + '/category/insert',
    data,
  })
}
/**
 * @Author: xm
 * @Desc: 分页查询业态
 */
export function getPageList(data: object): Promise<unknown> {
  return request({
    url: api + '/category/list/page',
    data,
  })
}
/**
 * @Author: xm
 * @Desc: 更新业态
 */
export function update(data: object): Promise<unknown> {
  return request({
    url: api + '/category/update',
    data,
  })
}
/**
 * @Author: xm
 * @Desc: 更新状态
 */
export function updateStatus(data: object): Promise<unknown> {
  return request({
    url: api + '/category/update/status',
    data,
  })
}
/**
 * @Author: xm
 * @Desc: 导入业态
 */
export function upload(data: object): Promise<unknown> {
  return request({
    url: api + '/category/upload',
    data,
  })
}

/**
 * @Author: xm
 * @Desc: 修改权重
 */
export function updateWeight(params: { id: any, weight: any }): Promise<unknown> {
  return request({
    url: api + '/category/update/weight',
    params,
  })
}
/**
 * @Author: xm
 * @Desc: 配置全局图标
 */
 export function updateMainIcon(data: object): Promise<unknown> {
  return request({
    url: api + '/category/update/main/icon',
    data,
  })
}



//地图管理
/**
 * @Author: xm
 * @Desc: 查询街区
 */
export function getBlockList(params: { projectId: number }): Promise<unknown> {
  return request({
    method: 'get',
    url: '/api/base/map/block/list',
    params,
  })
}
/**
 * @Author: xm
 * @Desc: 保存街区
 */
export function saveBlock(data: object): Promise<unknown> {
  return request({
    url: 'api/base/map/block/save',
    data,
  })
}
/**
 * @Author: xm
 * @Desc: 查询指定街区楼层
 */
export function blockFloorList(params: { projectId: number; blockID: number }): Promise<unknown> {
  return request({
    method: 'get',
    url: '/api/base/map/blockfloor/list',
    params,
  })
}
/**
 * @Author: xm
 * @Desc: 保存街区楼层信息
 */
export function saveBlockFloor(data: object): Promise<unknown> {
  return request({
    url: '/api/base/map/blockfloor/save',
    data,
  })
}

/**
 * @Author: xm
 * @Desc: 查询楼层
 */
export function floorList(params: { projectId: number }): Promise<unknown> {
  return request({
    method: 'get',
    url: '/api/base/map/floor/list',
    params,
  })
}

/**
 * @Author: xm
 * @Desc: 保存楼层信息
 */
export function saveFloor(data: object): Promise<unknown> {
  return request({
    url: '/api/base/map/floor/save',
    data,
  })
}