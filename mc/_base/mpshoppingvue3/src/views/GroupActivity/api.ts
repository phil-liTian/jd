import request from '@/utils/request'

/**
 * 获取拼团活动列表
 * POST /api/shopping/GroupActivity/GetList
 */
export function GroupActivityGetListAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/GroupActivity/GetList',
    method: 'post',
    data
  })
}

/**
 * 删除拼团活动
 * POST /api/shopping/GroupActivity/Delete
 */
export function GroupActivityDeleteAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/GroupActivity/Delete',
    method: 'post',
    data
  })
}

/**
 * 上线/下线拼团活动
 * POST /api/shopping/GroupActivity/Online
 */
export function GroupActivityOnlineAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/GroupActivity/Online',
    method: 'post',
    data
  })
}

/**
 * 修改拼团活动权重
 * POST /api/shopping/GroupActivity/ChangeRank
 */
export function GroupActivityChangeRankAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/GroupActivity/ChangeRank',
    method: 'post',
    data
  })
}

/**
 * 保存拼团配置
 * POST /api/shopping/GroupActivity/SaveSetting
 */
export function GroupActivitySaveSettingAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/GroupActivity/SaveSetting',
    method: 'post',
    data
  })
}

/**
 * 获取拼团配置
 * POST /api/shopping/GroupActivity/GetSetting
 */
export function GroupActivityGetSettingAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/GroupActivity/GetSetting',
    method: 'post',
    data
  })
}

/**
 * 导出拼团活动
 * POST /api/shopping/GroupActivity/Export
 */
export function GroupActivityExportAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/GroupActivity/Export',
    method: 'post',
    data
  })
}

/**
 * 获取拼团活动详情
 * POST /api/shopping/GroupActivity/GetDetail
 */
export function GroupActivityGetDetailAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/GroupActivity/GetDetail',
    method: 'post',
    data
  })
}

/**
 * 保存拼团活动
 * POST /api/shopping/GroupActivity/Save
 */
export function GroupActivitySaveAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/GroupActivity/Save',
    method: 'post',
    data
  })
}

/**
 * 获取商品列表
 * POST /api/shopping/GroupActivity/GetGroupProductAndSpecList
 */
export function GetGroupProductAndSpecListAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/GroupActivity/GetGroupProductAndSpecList',
    method: 'post',
    data
  })
}