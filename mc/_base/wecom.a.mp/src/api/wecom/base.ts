import request from '@/utils/request'
const api = '/api/enterprisewx'

// 账号管理

// 查询账号管理列表
export function getCorpUserList(data: any): Promise<unknown> {
  return request({
    url: api + '/corpUser/list',
    data,
  })
}

// 角色列表
export function GetCorpUserRole(data: any): Promise<unknown> {
  return request({
    url: api + '/corpUser/roles',
    data,
  })
}

// 更新账号角色
export function CorpUserUpdateRole(data: any): Promise<unknown> {
  return request({
    url: api + '/corpUser/updateRole',
    data,
  })
}

// 激活、续期账号
export function CorpUserActive(data: any): Promise<unknown> {
  return request({
    url: api + '/corpUser/active',
    data,
  })
}

// 更新账号角色
export function CorpUserUpdateStatus(data: any): Promise<unknown> {
  return request({
    url: api + '/corpUser/updateActiveStatus',
    data,
  })
}

// 账号移交
export function TransferCorpUser(data: any): Promise<unknown> {
  return request({
    url: api + '/corpUser/transfer',
    data,
  })
}

// ====================上下游=======================

// 上下游分配客服账号
export function CorpChainAllocate(data: any): Promise<unknown> {
  return request({
    url: api + '/corpChain/allocate',
    data,
  })
}

// 上下游绑定关系
export function CorpChainBind(data: any): Promise<unknown> {
  return request({
    url: api + '/corpChain/bind',
    data,
  })
}

// 查看下游列表
export function CorpChainGetDownstreamList(data: any): Promise<unknown> {
  return request({
    url: api + '/corpChain/getDownstreamList',
    data,
  })
}

// 上下游列表
export function CorpChainList(data: any): Promise<unknown> {
  return request({
    url: api + '/corpChain/list',
    data,
  })
}

// 上下游解绑关系
export function CorpChainUnbind(data: any): Promise<unknown> {
  return request({
    url: api + '/corpChain/unbind',
    data,
  })
}

// 获取分配账号信息
export function getCorpChainInfoApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpChain/getCorpChainInfo',
    params: data,
    method: 'get',
  })
}

// 分配客服账号/批量分配客服账号
export function shareCorpKfAccountApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpChain/shareCorpKfAccount',
    data,
  })
}

// 更新下游通讯录
export function updateCorpChainPersonListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpChain/updateCorpChainPersonList',
    data,
  })
}

// 获取项目下拉列表
export function getMallListApi(data: any): Promise<unknown> {
  return request({
    url: '/api/home/mall/getBriList',
    data,
  })
}

// 获取品牌下拉列表
export function getBrandListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/accountConfig/brandBriList',
    data,
  })
}

// 获取集团下拉列表
export function getGroupListApi(data: any): Promise<unknown> {
  return request({
    url: '/api/home/mall/getBriList',
    data,
  })
}