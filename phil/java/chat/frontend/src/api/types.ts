// 与 docs/wiki/api.md、database.md 对齐的前端类型

export interface User {
  id: number
  username: string
  tag: string
  nickname: string
  avatar?: string
  status?: number // 0离线 1在线
}

export interface Friend {
  id: number
  nickname: string
  avatar?: string
  remark?: string
  status?: number
}

export interface FriendRequest {
  id: number
  fromId: number
  fromName: string
  fromAvatar?: string
  message?: string
  status: number // 0待处理 1同意 2拒绝
  createdAt: string
}

export interface Group {
  id: number
  name: string
  avatar?: string
  ownerId: number
  notice?: string
  inviteCode?: string
  memberCount: number
}

export interface GroupMember {
  userId: number
  nickname: string
  avatar?: string
  role: number // 0成员 1管理员 2群主
}

export type MsgType = 1 | 2 | 3 | 4 // 1文本 2图片 3文件 4语音

export interface Attachment {
  fileName: string
  fileUrl: string
  fileSize: number
  mimeType?: string
  width?: number | null
  height?: number | null
}

export interface Message {
  id: number
  senderId: number
  senderName: string
  senderAvatar?: string
  type: MsgType
  content?: string
  attachments?: Attachment[]
  createdAt: string
}

// 会话列表项：聚合单聊+群聊
export interface Conversation {
  type: 'single' | 'group'
  id: number // 单聊=对端 userId，群聊=groupId
  name: string
  avatar?: string
  lastMsg: string
  lastTime: string
  unread: number
}

// 统一响应包裹
export interface ApiResult<T> {
  code: number
  msg: string
  data: T
}

// 登录返回
export interface LoginResult {
  token: string
  user: { id: number; nickname: string; avatar?: string }
}
