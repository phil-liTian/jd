import request from '@/utils/request'
import type { GetListRequest, GetListResponse, OnlineRequest, DeleteRequest, ExportRequest, ApiResponse } from './etypes'

// 勋章优惠相关接口

/**
 * 获取勋章活动列表
 */
export const getMedalList = (data: GetListRequest) => {
  return request({
    url: '/api/shopping/MemberActivity/GetMedals',
    method: 'post',
    data,
  })
}

/**
 * 勋章活动上线/下线
 */
export const onlineMedal = (data: OnlineRequest) => {
  return request({
    url: '/api/shopping/MemberActivity/Online',
    method: 'post',
    data,
  })
}

/**
 * 删除勋章活动
 */
export const deleteMedal = (data: DeleteRequest) => {
  return request({
    url: '/api/shopping/MemberActivity/DelActivity',
    method: 'post',
    data,
  })
}

/**
 * 导出勋章活动
 */
export const exportMedal = (data: ExportRequest) => {
  return request({
    url: '/api/shopping/MemberActivity/Export',
    method: 'post',
    data,
  })
}

// 会员权益优惠相关接口

/**
 * 获取会员权益活动列表
 */
export const getMemberList = (data: GetListRequest) => {
  return request({
    url: '/api/shopping/MemberActivity/GetListForMemberAct',
    method: 'post',
    data,
  })
}

/**
 * 会员权益活动上线/下线
 */
export const onlineMember = (data: OnlineRequest) => {
  return request({
    url: '/api/shopping/MemberActivity/OnlineForMemberAct',
    method: 'post',
    data,
  })
}

/**
 * 删除会员权益活动
 */
export const deleteMember = (data: DeleteRequest) => {
  return request({
    url: '/api/shopping/MemberActivity/DeleteForMemberAct',
    method: 'post',
    data,
  })
}

/**
 * 导出会员权益活动
 */
export const exportMember = (data: ExportRequest) => {
  return request({
    url: '/api/shopping/MemberActivity/ExportForMemberAct',
    method: 'post',
    data,
  })
}