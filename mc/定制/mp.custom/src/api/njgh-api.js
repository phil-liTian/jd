import { request } from '@/utils/request'
const baseUrlV3 = process.env.VUE_APP_CustomV3

export function getHomePageConfig(data) {
  return request({
    url: baseUrlV3 + '/NJGH/GetHomePageConfig',
    data
  })
}

export function saveHomePageConfig(data) {
  return request({
    url: baseUrlV3 + '/NJGH/SaveHomePageConfig',
    data
  })
}

export function getMuralSpaceConfig(data) {
  return request({
    url: baseUrlV3 + '/NJGH/GetMuralSpaceConfig',
    data
  })
}

export function switchMuralSpaceDisplayType(data) {
  return request({
    url: baseUrlV3 + '/NJGH/SwitchMuralSpaceDisplayType',
    data
  })
}

export function saveMuralSpaceRichText(data) {
  return request({
    url: baseUrlV3 + '/NJGH/SaveMuralSpaceRichText',
    data
  })
}

export function saveMuralSpaceImageItems(data) {
  return request({
    url: baseUrlV3 + '/NJGH/SaveMuralSpaceImageItems',
    data
  })
}

// ========== 壁画空间配置（多展区模型） ==========

// 获取壁画空间展区列表
export function getMuralSpaceList(data) {
  return request({
    url: baseUrlV3 + '/NJGH/GetMuralSpaceList',
    data
  })
}

// 获取壁画空间展区详情（按 id）
export function getMuralSpaceDetail(data) {
  return request({
    url: baseUrlV3 + '/NJGH/GetMuralSpaceDetail',
    data
  })
}

// 保存壁画空间展区（新增/更新）
export function saveMuralSpaceScene(data) {
  return request({
    url: baseUrlV3 + '/NJGH/SaveMuralSpaceScene',
    data
  })
}

// 删除壁画空间展区
export function deleteMuralSpaceScene(data) {
  return request({
    url: baseUrlV3 + '/NJGH/DeleteMuralSpaceScene',
    data
  })
}

// ========== 参观预约配置 ==========

export function getReservationConfig(data) {
  return request({
    url: baseUrlV3 + '/NJGH/GetReservationConfig',
    data
  })
}

export function saveReservationColumn(data) {
  return request({
    url: baseUrlV3 + '/NJGH/SaveReservationColumn',
    data
  })
}

export function deleteReservationColumn(data) {
  return request({
    url: baseUrlV3 + '/NJGH/DeleteReservationColumn',
    data
  })
}

export function saveReservationTicket(data) {
  return request({
    url: baseUrlV3 + '/NJGH/SaveReservationTicket',
    data
  })
}

export function deleteReservationTicket(data) {
  return request({
    url: baseUrlV3 + '/NJGH/DeleteReservationTicket',
    data
  })
}

export function saveReservationTimeSlot(data) {
  return request({
    url: baseUrlV3 + '/NJGH/SaveReservationTimeSlot',
    data
  })
}

export function deleteReservationTimeSlot(data) {
  return request({
    url: baseUrlV3 + '/NJGH/DeleteReservationTimeSlot',
    data
  })
}

export function saveReservationPageConfig(data) {
  return request({
    url: baseUrlV3 + '/NJGH/SaveReservationPageConfig',
    data
  })
}

// ========== 预约订单管理 ==========

export function getReservationOrderList(data) {
  return request({
    url: baseUrlV3 + '/NJGH/GetReservationOrderList',
    data
  })
}

// 根据子单ID获取码列表（UCode），入参 SubOrderId
export function getSubOrderCodeList(data) {
  return request({
    url: baseUrlV3 + '/NJGH/GetSubOrderCodeList',
    data
  })
}

// ========== 门票核销记录 ==========

export function getTicketVerificationLogList(data) {
  return request({
    url: baseUrlV3 + '/NJGH/GetTicketVerificationLogList',
    data
  })
}

// ========== 语音讲解配置（列表模型） ==========

// 获取语音讲解点位列表
export function listAudioGuideConfig(data) {
  return request({
    url: baseUrlV3 + '/NJGH/GetAudioGuideList',
    data
  })
}

// 获取语音讲解点位详情
export function getAudioGuideConfigDetail(data) {
  return request({
    url: baseUrlV3 + '/NJGH/GetAudioGuideDetail',
    data
  })
}

// 保存语音讲解点位（新增或更新）
export function saveAudioGuideConfig(data) {
  return request({
    url: baseUrlV3 + '/NJGH/SaveAudioGuideConfig',
    data
  })
}

// 删除语音讲解点位
export function deleteAudioGuideConfig(data) {
  return request({
    url: baseUrlV3 + '/NJGH/DeleteAudioGuideConfig',
    data
  })
}