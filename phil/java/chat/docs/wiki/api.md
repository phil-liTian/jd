# REST 接口文档

> IM 聊天应用后端。基于 [database.md](./database.md) 的 8 张表设计。
> 前缀统一 `/api`，鉴权用 JWT（登录后 `Authorization: Bearer <token>`）。
> 实时消息推送走 WebSocket，协议待定，见文末占位。

## 约定

- **全部接口统一 `POST`，入参全部放请求体（JSON），路径不带任何参数**。
- 请求/响应体均为 JSON。
- 统一响应包裹：
  ```json
  { "code": 0, "msg": "ok", "data": {...} }
  ```
  `code=0` 成功，非 0 为业务错误码。
- 分页参数在 body 中传：`{ "page": 1, "size": 20 }`（page 从 1 起）。
- 时间字段统一 ISO8601 字符串。

---

## 1. 认证 Auth

| 方法 | 路径 | 说明 | 鉴权 |
|------|------|------|:---:|
| POST | `/api/auth/register` | 注册 | — |
| POST | `/api/auth/login` | 登录，返回 token | — |
| POST | `/api/auth/logout` | 登出 | ✅ |

**POST /api/auth/register**
```json
// req
{ "username": "phil", "nickname": "Phil", "password": "xxx" }
// data
{ "id": 1, "username": "phil", "tag": "1234" }
```

**POST /api/auth/login**
```json
// req
{ "username": "phil", "password": "xxx" }
// data
{ "token": "eyJ...", "user": { "id": 1, "nickname": "Phil", "avatar": "..." } }
```

---

## 2. 用户 User

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `/api/user/me` | 当前用户信息 |
| POST | `/api/user/update` | 修改昵称/头像 |
| POST | `/api/user/search` | 按 用户名#标签 搜索用户 |

**POST /api/user/update**
```json
{ "nickname": "Phil", "avatar": "https://.../a.jpg" }
```

**POST /api/user/search**
```json
{ "keyword": "phil#1234" }
```

---

## 3. 好友 Friend

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `/api/friend/list` | 好友列表 |
| POST | `/api/friend/request` | 发送好友申请 |
| POST | `/api/friend/request/list` | 收到的申请列表 |
| POST | `/api/friend/request/handle` | 处理申请（同意/拒绝） |
| POST | `/api/friend/delete` | 删除好友 |

**POST /api/friend/request**
```json
{ "toId": 2, "message": "我是 Phil" }
```

**POST /api/friend/request/handle**
```json
{ "requestId": 5, "accept": true }   // true 同意 → 双方建立 friendship
```

**POST /api/friend/delete**
```json
{ "friendId": 2 }
```

---

## 4. 群组 Group

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `/api/group/create` | 创建群 |
| POST | `/api/group/list` | 我加入的群列表 |
| POST | `/api/group/detail` | 群详情 |
| POST | `/api/group/join` | 用邀请码加入群 |
| POST | `/api/group/members` | 群成员列表 |
| POST | `/api/group/invite` | 邀请好友入群 |
| POST | `/api/group/member/remove` | 移除成员 / 退群（自己） |
| POST | `/api/group/update` | 改群名/公告（管理员） |

**POST /api/group/create**
```json
// req
{ "name": "前端小组" }
// data
{ "id": 10, "name": "前端小组", "inviteCode": "abc123" }
```

**POST /api/group/detail** · **/members**
```json
{ "groupId": 10 }
```

**POST /api/group/join**
```json
{ "inviteCode": "abc123" }
```

**POST /api/group/invite**
```json
{ "groupId": 10, "userIds": [2, 3] }
```

**POST /api/group/member/remove**
```json
{ "groupId": 10, "userId": 2 }   // userId=自己 即退群
```

**POST /api/group/update**
```json
{ "groupId": 10, "name": "前端小组", "notice": "每周一例会" }
```

---

## 5. 消息 Message（历史拉取）

> 发送走 WebSocket，此处为拉取历史 + 会话列表。

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `/api/conversation/list` | 会话列表（聚合单聊+群聊，含最后一条+未读数） |
| POST | `/api/message/single` | 单聊历史（分页） |
| POST | `/api/message/group` | 群聊历史（分页） |
| POST | `/api/message/single/read` | 标记单聊已读 |

**POST /api/message/single**
```json
{ "peerId": 2, "page": 1, "size": 20 }
```

**POST /api/message/group**
```json
{ "groupId": 10, "page": 1, "size": 20 }
```

**POST /api/message/single/read**
```json
{ "peerId": 2 }
```

**GET /api/conversation/list → data**
```json
[
  { "type": "group", "id": 10, "name": "前端小组", "avatar": "...",
    "lastMsg": "新版本原型图传群里了", "lastTime": "2026-09-16T10:24:00", "unread": 3 },
  { "type": "single", "id": 2, "name": "李小明", "avatar": "...",
    "lastMsg": "下午的会几点开始？", "lastTime": "2026-09-16T10:02:00", "unread": 5 }
]
```

**消息对象结构（单聊/群聊通用返回）**
```json
{
  "id": 1001, "senderId": 2, "senderName": "李小明", "senderAvatar": "...",
  "type": 1,                       // 1文本 2图片 3文件 4语音
  "content": "大家早",
  "attachments": [                 // type≠1 时有
    { "fileName": "配色规范_v2.pdf", "fileUrl": "...", "fileSize": 2516582,
      "mimeType": "application/pdf", "width": null, "height": null }
  ],
  "createdAt": "2026-09-16T10:24:00"
}
```

---

## 6. 文件 File（图片/文件/语音上传）

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `/api/file/upload` | 上传文件，返回 URL + 元信息 |

**POST /api/file/upload**（`multipart/form-data`，字段 `file`）
```json
// data
{ "fileName": "photo.jpg", "fileUrl": "https://.../photo.jpg",
  "fileSize": 204800, "mimeType": "image/jpeg", "width": 800, "height": 600 }
```
> 前端拿到 URL 后，通过 WebSocket 发送带 `attachments` 的消息。

---

## 7. 实时消息 WebSocket（协议待定）

> **占位**：用户此前决定暂缓 WebSocket 协议细节（原生 WS vs STOMP+SockJS）。
> 待定后补充：连接鉴权、发送消息帧、接收推送帧、在线状态、心跳重连。

预期覆盖的事件：
- 发送/接收单聊消息
- 发送/接收群聊消息
- 好友申请通知
- 在线/离线状态变更

---

## 错误码（初版）

| code | 含义 |
|------|------|
| 0 | 成功 |
| 401 | 未登录/token 失效 |
| 403 | 无权限 |
| 404 | 资源不存在 |
| 1001 | 用户名已存在 |
| 1002 | 密码错误 |
| 2001 | 已是好友 / 重复申请 |
| 3001 | 邀请码无效 |
| 4001 | 文件过大 / 类型不支持 |
