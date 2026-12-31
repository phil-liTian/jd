import request from '@/utils/request'
const api = '/api/enterprisewx'

// 项目企微账号配置管理

// 账号充值
export function configAdd(data: any): Promise<unknown> {
  return request({
    url: api + '/accountConfig/add',
    data,
  })
}

// 创建账号配置
export function configCreate(data: any): Promise<unknown> {
  return request({
    url: api + '/accountConfig/save',
    data,
  })
}

// 获取账号配置列表
export function getConfigList(data: any): Promise<unknown> {
  return request({
    url: api + '/accountConfig/getList',
    data,
  })
}

// 获取充值记录
export function getConfigOperateList(data: any): Promise<unknown> {
  return request({
    url: api + '/accountConfig/getOperateList',
    data,
  })
}

// 账号退还
export function configReback(data: any): Promise<unknown> {
  return request({
    url: api + '/accountConfig/reback',
    data,
  })
}

// 获取项目账号配置数据
export function configGetByMallId(data: any): Promise<unknown> {
  return request({
    url: api + '/accountConfig/getByMallId',
    data,
  })
}

// 获取项目账号配置数据
export function configGetById(data: any): Promise<unknown> {
  return request({
    url: api + '/accountConfig/getById',
    data,
  })
}

// 导出账单记录
export function downloadOperateListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/accountConfig/downloadOperateList',
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
    responseType: 'blob',
  })
}

// 获取集团下的项目
export function getMallBriListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/accountConfig/getMallBriList',
    params: data,
  })
}

// 获取集团列表
export function getGroupBriListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/accountConfig/groupBriList',
    data,
  })
}

// 获取集团下的小程序列表
export function getGroupLiteAppsApi(data: any): Promise<unknown> {
  return request({
    url: api + '/accountConfig/getWxMiniAppList',
    data,
  })
}

// 获取集团下已绑定的项目
export function getExistMallBriListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/accountConfig/getExistMallBriList',
    data,
  })
}

// 客户数据全量同步
export function fullSyncCustomerApi(data: any): Promise<unknown> {
  return request({
    url: api + '/qywx/fullSyncCustomer',
    params: data,
  })
}

// 客户群数据全量同步
export function fullSyncGroupApi(data: any): Promise<unknown> {
  return request({
    url: api + '/qywx/fullSyncGroup',
    params: data,
  })
}

// 客户标签数据全量同步
export function fullSyncTagApi(data: any): Promise<unknown> {
  return request({
    url: api + '/qywx/fullSyncTag',
    params: data,
  })
}

// 企业通讯录全量数据同步
export function fullSyncUserApi(data: any): Promise<unknown> {
  return request({
    url: api + '/qywx/fullSyncUser',
    params: data,
  })
}

// 保存密钥
export function saveAccountSecretApi(data: any): Promise<unknown> {
  return request({
    url: api + '/account/secret/save',
    data,
  })
}

// 删除密钥
export function deleteAccountSecretApi(data: any): Promise<unknown> {
  return request({
    url: api + '/account/secret/delete',
    data,
  })
}

// 账户密钥列表
export function getAccountSecretListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/account/secret/list',
    data,
  })
}
