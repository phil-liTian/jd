import { request } from './request'
import type { Conversation, Friend, Group, GroupMember, LoginResult, Message, User } from './types'

// 鉴权
export const login = (username: string, password: string) =>
  request<LoginResult>('/auth/login', { username, password })
export const register = (username: string, nickname: string, password: string, code: string) =>
  request<{ id: number; username: string; tag: string }>('/auth/register', { username, nickname, password, code })
export const logout = () => request<null>('/auth/logout')

// 公众号二维码（注册前扫码关注获取验证码）
export const wechatQrcode = () => request<{ qrcodeUrl: string }>('/auth/wechat/qrcode')

// 用户
export const getMe = () => request<User>('/user/me')

// 会话
export const getConversations = () => request<Conversation[]>('/conversation/list')

// 好友
export const getFriends = () => request<Friend[]>('/friend/list')
export const sendFriendRequest = (toId: number, message: string) =>
  request<null>('/friend/request', { toId, message })

// 群组
export const getGroups = () => request<Group[]>('/group/list')
export const getGroupMembers = (groupId: number) =>
  request<GroupMember[]>('/group/members', { groupId })
export const createGroup = (name: string) =>
  request<{ id: number; name: string; inviteCode: string }>('/group/create', { name })
export const joinGroup = (inviteCode: string) =>
  request<null>('/group/join', { inviteCode })

// 消息历史
export const getSingleMessages = (peerId: number, page = 1, size = 20) =>
  request<Message[]>('/message/single', { peerId, page, size })
export const getGroupMessages = (groupId: number, page = 1, size = 20) =>
  request<Message[]>('/message/group', { groupId, page, size })
export const markSingleRead = (peerId: number) =>
  request<null>('/message/single/read', { peerId })

export { uploadFile } from './request'
