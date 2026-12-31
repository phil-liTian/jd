import type {
  ApiResult, Conversation, Friend, Group, GroupMember, Message,
} from './types'

// —— 假数据 ——
const me = { id: 1, nickname: 'Phil', avatar: '', tag: '1234' }

const friends: Friend[] = [
  { id: 2, nickname: '李小明', status: 1 },
  { id: 3, nickname: '王芳', status: 0 },
  { id: 4, nickname: '张伟', status: 1 },
]

const groups: Group[] = [
  { id: 10, name: '前端小组', ownerId: 1, memberCount: 4, inviteCode: 'abc123', notice: '每周一例会' },
]

const groupMembers: GroupMember[] = [
  { userId: 1, nickname: 'Phil', role: 2 },
  { userId: 2, nickname: '李小明', role: 0 },
  { userId: 4, nickname: '张伟', role: 0 },
  { userId: 3, nickname: '王芳', role: 0 },
]

const conversations: Conversation[] = [
  { type: 'group', id: 10, name: '前端小组', lastMsg: '李小明：新版本原型图传群里了', lastTime: '10:24', unread: 3 },
  { type: 'single', id: 2, name: '李小明', lastMsg: '下午的会几点开始？', lastTime: '10:02', unread: 5 },
  { type: 'single', id: 3, name: '王芳', lastMsg: '[文件] 配色规范_v2.pdf', lastTime: '昨天', unread: 0 },
  { type: 'single', id: 4, name: '张伟', lastMsg: '[图片]', lastTime: '昨天', unread: 0 },
]

const groupMsgs: Message[] = [
  { id: 1, senderId: 2, senderName: '李小明', type: 1, content: '大家早，新版本原型图传群里了，帮忙看看交互 👀', createdAt: '10:24' },
  { id: 2, senderId: 3, senderName: '王芳', type: 3, createdAt: '10:26',
    attachments: [{ fileName: '配色规范_v2.pdf', fileUrl: '#', fileSize: 2516582, mimeType: 'application/pdf' }] },
  { id: 3, senderId: 4, senderName: '张伟', type: 2, createdAt: '10:31',
    attachments: [{ fileName: 'shot.png', fileUrl: 'data:image/svg+xml;utf8,' + encodeURIComponent(
      "<svg xmlns='http://www.w3.org/2000/svg' width='240' height='150'><defs><linearGradient id='g' x1='0' y1='0' x2='1' y2='1'><stop offset='0' stop-color='#5865f2'/><stop offset='1' stop-color='#07c160'/></linearGradient></defs><rect width='240' height='150' fill='url(#g)'/><text x='50%' y='50%' fill='white' font-size='16' text-anchor='middle' dominant-baseline='middle'>效果图</text></svg>"),
      fileSize: 0, mimeType: 'image/svg+xml' }] },
  { id: 4, senderId: 1, senderName: 'Phil', type: 1, content: '很棒！下午 3 点开会对齐细节 🎉', createdAt: '10:35' },
]

const singleMsgs: Record<number, Message[]> = {
  2: [
    { id: 11, senderId: 2, senderName: '李小明', type: 1, content: '下午的会几点开始？', createdAt: '10:02' },
    { id: 12, senderId: 1, senderName: 'Phil', type: 1, content: '3 点，会议室 A', createdAt: '10:05' },
  ],
}

const ok = <T,>(data: T): ApiResult<T> => ({ code: 0, msg: 'ok', data })
const err = (msg: string): ApiResult<never> => ({ code: 1, msg, data: undefined as never })

// 占位二维码图（后端就绪后返回真实公众号二维码 URL）
const qrcodeUrl = 'data:image/svg+xml;utf8,' + encodeURIComponent(
  "<svg xmlns='http://www.w3.org/2000/svg' width='160' height='160'><rect width='160' height='160' fill='#07c160'/><text x='50%' y='45%' fill='white' font-size='14' text-anchor='middle'>公众号二维码</text><text x='50%' y='62%' fill='white' font-size='12' text-anchor='middle'>测试验证码 8888</text></svg>")
// ponytail: mock 约定测试验证码为 8888，接后端后此校验由后端负责
const VALID_CODE = '8888'

// —— handler 注册表，key 为 api.md 的接口路径 ——
export const mockHandlers: Record<string, (body: any) => ApiResult<unknown>> = {
  '/auth/login': (b) => ok({ token: 'mock-token-' + Date.now(), user: { id: me.id, nickname: b?.username || me.nickname } }),
  '/auth/register': (b) =>
    b?.code === VALID_CODE ? ok({ id: 99, username: b?.username, tag: '0001' }) : err('验证码错误或未关注公众号'),
  '/auth/wechat/qrcode': () => ok({ qrcodeUrl }),
  '/auth/logout': () => ok(null),
  '/user/me': () => ok(me),
  '/conversation/list': () => ok(conversations),
  '/friend/list': () => ok(friends),
  '/group/list': () => ok(groups),
  '/group/members': () => ok(groupMembers),
  '/message/single': (b) => ok(singleMsgs[b?.peerId] ?? []),
  '/message/group': () => ok(groupMsgs),
  '/message/single/read': () => ok(null),
  '/friend/request': () => ok(null),
  '/group/create': (b) => ok({ id: 99, name: b?.name, inviteCode: 'new999' }),
  '/group/join': () => ok(null),
}
