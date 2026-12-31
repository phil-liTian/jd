import request from '@/utils/request'

// 获取邀请记录列表
export const getInviteList = (data: any) => {
  return request({
    url: `/api/shopping/InviteRecord/GetList?mallid=${data.mallId}`,
    method: 'post',
    data
  })
}

// 获取邀请记录详情
export const getInviteDetail = (data: any) => {
  return request({
    url: '/api/shopping/InviteRecord/GetInviteDetails',
    method: 'post',
    data
  })
}

// 导出邀请记录
export const exportInviteRecord = (data: any) => {
  return request({
    url: '/api/shopping/InviteRecord/Export',
    method: 'post',
    data
  })
}

// 获取分享配置
export const getShareConfig = (mallId: number) => {
  return request({
    url: `/api/shopping/ShareConfig/Get?mallId=${mallId}`,
    method: 'get'
  })
}

// 保存分享配置
export const saveShareConfig = (data: any) => {
  return request({
    url: '/api/shopping/ShareConfig/Save',
    method: 'post',
    data
  })
}