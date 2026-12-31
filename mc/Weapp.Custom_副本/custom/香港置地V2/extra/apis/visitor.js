import instance from './instance'
import { customV3BaseUrl } from './apiConfig'

const STORAGE_KEY = 'hkl-visitor-invitations'
const OFFICE_IDENTITY_URI = `${customV3BaseUrl}/zhongHuan/officeIdentity/getCurrent`
const CREATE_INVITATION_URI = `${customV3BaseUrl}/zhongHuan/visitorInvitation/create`
const GET_INVITATION_DETAIL_URI = `${customV3BaseUrl}/zhongHuan/visitorInvitation/getDetail`

export async function getCurrentOfficeIdentity () {
  const mallId = Number((getApp().globalData || {}).mallId)
  if (!Number.isInteger(mallId) || mallId <= 0) {
    throw new Error('商场信息无效')
  }
  const res = await instance(OFFICE_IDENTITY_URI, { mallId }, true, {
    mallIdKey: 'mallId',
    noShowLoading: true,
  })
  const detail = res && res.d
  if (!res || res.m !== 1 || !detail || detail.bizCode !== 1) {
    throw new Error((detail && detail.msg) || '办公身份获取失败')
  }
  const data = detail.data || {}
  return {
    authenticated: !!data.authenticated,
    employeeId: data.employeeId || null,
    name: data.name || null,
    officeBuildingId: data.officeBuildingId || null,
    officeBuildingName: data.officeBuildingName || '',
    floor: data.floor || '',
  }
}

function getScopedKey () {
  const { mallId = '' } = getApp().globalData || {}
  return `${STORAGE_KEY}-${mallId}`
}

function readLocalList () {
  const value = wx.getStorageSync(getScopedKey())
  if (!value) return []
  try {
    const list = typeof value === 'string' ? JSON.parse(value) : value
    return Array.isArray(list) ? list : []
  } catch {
    return []
  }
}

function writeLocalList (list) {
  wx.setStorageSync(getScopedKey(), JSON.stringify(list || []))
}

export async function createVisitorInvitation (payload) {
  const mallId = Number((getApp().globalData || {}).mallId)
  if (!Number.isInteger(mallId) || mallId <= 0) {
    throw new Error('商场信息无效')
  }
  const visitor = (payload.visitors || [])[0] || {}
  const requestData = {
    mallId,
    visitorName: String(visitor.name || '').trim(),
    visitorPhone: String(visitor.phone || '').trim(),
    visitStartTime: payload.visitStartTime,
    visitEndTime: payload.visitEndTime,
  }
  if (payload.reason) requestData.visitPurpose = payload.reason
  if (payload.invitationUrl) requestData.invitationUrl = payload.invitationUrl
  const res = await instance(CREATE_INVITATION_URI, requestData, true, {
    mallIdKey: 'mallId',
    noShowLoading: true,
  })
  const detail = res && res.d
  if (!res || res.m !== 1 || !detail || detail.bizCode !== 1) {
    throw new Error((detail && detail.msg) || '创建访客邀请失败')
  }
  const responseData = detail.data || {}
  const invitationId = responseData.invitationId || detail.invitationId
  if (!invitationId) throw new Error('创建成功但未返回邀请编号')
  const createdAt = new Date().toISOString()
  const invitation = {
    ...payload,
    visitors: [visitor],
    id: String(invitationId),
    invitationId: String(invitationId),
    inviteCode: '',
    qrCodeUrl: '',
    status: 'pending',
    createdAt,
  }
  const list = [invitation].concat(readLocalList())
  writeLocalList(list)
  return invitation
}

export function getVisitorInvitations () {
  const list = readLocalList().slice().sort((a, b) => {
    if (a.visitDate !== b.visitDate) return String(a.visitDate).localeCompare(String(b.visitDate))
    if (a.status === b.status) return String(b.createdAt).localeCompare(String(a.createdAt))
    return a.status === 'pending' ? -1 : 1
  })
  return Promise.resolve(list)
}

export async function getVisitorInvitation (id) {
  const mallId = Number((getApp().globalData || {}).mallId)
  if (!Number.isInteger(mallId) || mallId <= 0) {
    throw new Error('商场信息无效')
  }
  const invitationId = String(id || '').trim()
  if (!/^\d+$/.test(invitationId) || /^0+$/.test(invitationId)) {
    throw new Error('邀请编号无效')
  }
  const res = await instance(GET_INVITATION_DETAIL_URI, {
    mallId,
    invitationId,
  }, true, {
    mallIdKey: 'mallId',
    noShowLoading: true,
  })
  const detail = res && res.d
  if (!res || res.m !== 1 || !detail || detail.bizCode !== 1) {
    throw new Error((detail && detail.msg) || '邀请记录不存在或无权查看')
  }
  const data = detail.data || {}
  return {
    id: String(data.invitationId || invitationId),
    invitationId: String(data.invitationId || invitationId),
    inviterName: data.inviterName || '',
    visitors: [{
      name: data.visitorName || '',
      phone: data.visitorPhone || '',
    }],
    visitArea: data.visitAreaName || '',
    reason: data.visitPurpose || '',
    visitStartTime: data.visitStartTime || '',
    visitEndTime: data.visitEndTime || '',
    qrCode: data.qrCode || '',
    qrCodeUrl: data.qrCode || '',
  }
}
