# TangSengDaoDao API 文档

## 概述

本文档列出 TangSengDaoDao 服务端的所有 RESTful API 接口。

**基础路径**: `/v1`

**认证方式**: 除特别标注外，所有需要认证的接口需要在请求头中携带 `token`

---

## 健康检查

### 健康状态检查

- **路径**: `GET /v1/health`
- **认证**: 无需认证
- **描述**: 检查服务健康状态，包括数据库和 Redis 连接状态
- **响应示例**:

```json
{
  "status": "up",
  "db": "up",
  "redis": "up"
}
```

---

## 用户模块 (User)

### 公开接口

| 方法 | 路径 | 描述 |
|------|------|------|
| POST | `/v1/user/register` | 用户注册 |
| POST | `/v1/user/login` | 用户登录 |
| POST | `/v1/user/usernamelogin` | 用户名登录 |
| POST | `/v1/user/usernameregister` | 用户名注册 |
| POST | `/v1/user/pwdforget_web3` | 通过 Web3 公钥重置密码 |
| GET | `/v1/user/web3verifytext` | 获取验证字符串 |
| POST | `/v1/user/web3verifysign` | 验证签名 |
| POST | `/v1/user/sms/forgetpwd` | 获取忘记密码验证码 |
| POST | `/v1/user/pwdforget` | 重置登录密码 |
| GET | `/v1/user/search` | 搜索用户 |
| GET | `/v1/users/:uid/avatar` | 获取用户头像 |
| GET | `/v1/users/:uid/im` | 获取用户所在 IM 节点信息 |
| GET | `/v1/user/loginuuid` | 获取扫描用的登录 UUID |
| GET | `/v1/user/loginstatus` | 获取登录状态 |
| POST | `/v1/user/sms/registercode` | 获取注册短信验证码 |
| POST | `/v1/user/login_authcode/:auth_code` | 通过认证码登录 |
| POST | `/v1/user/sms/login_check_phone` | 发送登录设备验证验证码 |
| POST | `/v1/user/login/check_phone` | 登录验证设备手机号 |
| GET | `/v1/user/thirdlogin/authcode` | 第三方授权码获取 |
| GET | `/v1/user/thirdlogin/authstatus` | 第三方认证状态 |
| GET | `/v1/user/github` | GitHub 认证页面 |
| GET | `/v1/user/oauth/github` | GitHub 登录 |
| GET | `/v1/user/gitee` | Gitee 认证页面 |
| GET | `/v1/user/oauth/gitee` | Gitee 登录 |

### 需认证接口

| 方法 | 路径 | 描述 |
|------|------|------|
| GET | `/v1/users/:uid` | 根据 UID 查询用户信息 |
| POST | `/v1/users/:uid/avatar` | 上传用户头像 |
| PUT | `/v1/users/:uid/setting` | 更新用户设置 |
| POST | `/v1/user/device_token` | 注册用户设备 |
| DELETE | `/v1/user/device_token` | 卸载用户设备 |
| POST | `/v1/user/device_badge` | 上传设备红点数量 |
| GET | `/v1/user/grant_login` | 授权登录 |
| PUT | `/v1/user/current` | 修改用户信息 |
| GET | `/v1/user/qrcode` | 我的二维码 |
| PUT | `/v1/user/my/setting` | 更新我的设置 |
| POST | `/v1/user/blacklist/:uid` | 添加黑名单 |
| DELETE | `/v1/user/blacklist/:uid` | 移除黑名单 |
| GET | `/v1/user/blacklists` | 黑名单列表 |
| POST | `/v1/user/chatpwd` | 设置聊天密码 |
| POST | `/v1/user/lockscreenpwd` | 设置锁屏密码 |
| PUT | `/v1/user/lock_after_minute` | 设置多久后锁屏 |
| DELETE | `/v1/user/lockscreenpwd` | 关闭锁屏密码 |
| GET | `/v1/user/customerservices` | 客服列表 |
| DELETE | `/v1/user/destroy/:code` | 注销用户 |
| POST | `/v1/user/sms/destroy` | 获取注销账号短信验证码 |
| PUT | `/v1/user/updatepassword` | 修改登录密码 |
| POST | `/v1/user/web3publickey` | 上传 Web3 公钥 |
| POST | `/v1/user/quit` | 退出登录 |
| GET | `/v1/user/devices` | 用户登录设备列表 |
| DELETE | `/v1/user/devices/:device_id` | 删除登录设备 |
| GET | `/v1/user/devices/:device_id` | 查询某个登录设备 |
| GET | `/v1/user/online` | 用户在线列表 |
| POST | `/v1/user/online` | 获取指定的 UID 在线状态 |
| POST | `/v1/user/pc/quit` | 退出 PC 登录 |
| POST | `/v1/user/maillist` | 添加通讯录 |
| GET | `/v1/user/maillist` | 获取通讯录列表 |
| GET | `/v1/user/reddot/:category` | 获取用户红点 |
| DELETE | `/v1/user/reddot/:category` | 清除红点 |

---

## 管理后台模块 (Manager)

### 公开接口

| 方法 | 路径 | 描述 |
|------|------|------|
| POST | `/v1/manager/login` | 管理员登录 |

### 需认证接口

| 方法 | 路径 | 描述 |
|------|------|------|
| POST | `/v1/manager/user/admin` | 添加管理员 |
| GET | `/v1/manager/user/admin` | 查询管理员列表 |
| DELETE | `/v1/manager/user/admin` | 删除管理员 |
| POST | `/v1/manager/user/add` | 添加用户 |
| POST | `/v1/manager/user/resetpassword` | 重置用户密码 |
| GET | `/v1/manager/user/list` | 用户列表 |
| GET | `/v1/manager/user/friends` | 某用户的好友列表 |
| GET | `/v1/manager/user/blacklist` | 用户黑名单列表 |
| GET | `/v1/manager/user/disablelist` | 封禁用户列表 |
| GET | `/v1/manager/user/online` | 用户在线设备信息 |
| PUT | `/v1/manager/user/liftban/:uid/:status` | 解禁或封禁用户 |
| POST | `/v1/manager/user/updatepassword` | 修改用户密码 |
| GET | `/v1/manager/user/devices` | 查看某用户设备列表 |

---

## 会话模块 (Message)

### 需认证接口

| 方法 | 路径 | 描述 |
|------|------|------|
| POST | `/v1/message/sync` | 同步消息 |
| POST | `/v1/message/syncack/:last_message_seq` | 同步消息回执 |
| DELETE | `/v1/message` | 删除消息 |
| DELETE | `/v1/message/mutual` | 双向删除消息 |
| POST | `/v1/message/revoke` | 撤回消息 |
| POST | `/v1/message/offset` | 清除某频道消息 |
| PUT | `/v1/message/voicereaded` | 语音消息设置为已读 |
| POST | `/v1/message/search` | 消息搜索 |
| POST | `/v1/message/typing` | 发送 typing 消息 |
| POST | `/v1/message/channel/sync` | 同步频道消息 |
| POST | `/v1/message/extra/sync` | 同步消息扩展 |
| POST | `/v1/message/readed` | 消息已读 |
| GET | `/v1/message/sync/sensitivewords` | 同步敏感词 |
| POST | `/v1/message/edit` | 消息编辑 |
| POST | `/v1/message/reminder/sync` | 同步提醒 |
| POST | `/v1/message/reminder/done` | 提醒已处理完成 |
| GET | `/v1/message/prohibit_words/sync` | 同步违禁词 |
| POST | `/v1/message/pinned` | 置顶消息 |
| POST | `/v1/message/pinned/sync` | 同步置顶消息 |
| POST | `/v1/message/pinned/clear` | 删除所有置顶消息 |
| GET | `/v1/messages/:message_id/receipt` | 消息回执列表 |
| POST | `/v1/reactions` | 添加或取消回应 |
| POST | `/v1/reaction/sync` | 同步回应 |

### 代发消息

| 方法 | 路径 | 描述 |
|------|------|------|
| POST | `/v1/message/send` | 代发消息 |

---

## 群组模块 (Group)

### 需认证接口

| 方法 | 路径 | 描述 |
|------|------|------|
| POST | `/v1/group/create` | 创建群聊 |
| GET | `/v1/group/my` | 我保存的群列表 |
| GET | `/v1/group/forbidden_times` | 获取禁言时常列表 |
| POST | `/v1/groups/:group_no/members` | 添加群成员 |
| DELETE | `/v1/groups/:group_no/members` | 移除群成员 |
| GET | `/v1/groups/:group_no/members` | 获取群成员 |
| POST | `/v1/groups/:group_no/members_delete` | 移除群成员 |
| GET | `/v1/groups/:group_no/membersync` | 同步群成员 |
| GET | `/v1/groups/:group_no` | 获取群信息 |
| PUT | `/v1/groups/:group_no/setting` | 修改群设置 |
| PUT | `/v1/groups/:group_no` | 修改群信息 |
| PUT | `/v1/groups/:group_no/members/:uid` | 修改群成员信息 |
| POST | `/v1/groups/:group_no/exit` | 退出群聊 |
| POST | `/v1/groups/:group_no/managers` | 添加群管理员 |
| DELETE | `/v1/groups/:group_no/managers` | 移除群管理员 |
| POST | `/v1/groups/:group_no/forbidden/:on` | 群全员禁言 |
| GET | `/v1/groups/:group_no/qrcode` | 获取群二维码信息 |
| POST | `/v1/groups/:group_no/transfer/:to_uid` | 群主转让 |
| POST | `/v1/groups/:group_no/member/invite` | 群成员邀请 |
| GET | `/v1/groups/:group_no/member/h5confirm` | 获取确认邀请的 H5 页面 |
| POST | `/v1/groups/:group_no/blacklist/:action` | 添加或移除黑名单 |
| POST | `/v1/groups/:group_no/forbidden_with_member` | 禁言或解禁某个群成员 |
| POST | `/v1/groups/:group_no/avatar` | 上传群头像 |
| DELETE | `/v1/groups/:group_no/disband` | 解散群 |

### 公开接口

| 方法 | 路径 | 描述 |
|------|------|------|
| GET | `/v1/groups/:group_no/avatar` | 获取群头像 |
| GET | `/v1/groups/:group_no/detail` | 群详情 |
| GET | `/v1/groups/:group_no/scanjoin` | 扫码加入群 |
| GET | `/v1/group/invites/:invite_no` | 获取邀请详情 |
| POST | `/v1/group/invite/sure` | 确认邀请 |

---

## 频道模块 (Channel)

### 需认证接口

| 方法 | 路径 | 描述 |
|------|------|------|
| GET | `/v1/channel/state` | 获取频道状态 |
| GET | `/v1/channels/:channel_id/:channel_type` | 获取频道信息 |
| POST | `/v1/channels/:channel_id/:channel_type/message/autodelete` | 设置消息定时删除时间 |
| POST | `/v1/channels/:channel_id/:channel_type/message/clear` | 清空频道消息 |

---

## 消息提醒模块 (Conversation)

### 需认证接口

| 方法 | 路径 | 描述 |
|------|------|------|
| GET | `/v1/conversations` | 获取会话列表 |
| POST | `/v1/conversations/sync` | 同步会话 |
| DELETE | `/v1/conversations/:channel_id/:channel_type` | 删除会话 |
| PUT | `/v1/conversations/:channel_id/:channel_type/top` | 设置会话置顶 |
| DELETE | `/v1/conversations/:channel_id/:channel_type/top` | 取消会话置顶 |
| PUT | `/v1/conversations/:channel_id/:channel_type/mute` | 设置会话免打扰 |
| DELETE | `/v1/conversations/:channel_id/:channel_type/mute` | 取消会话免打扰 |
| GET | `/v1/conversations/reminders` | 获取提醒列表 |
| POST | `/v1/conversations/reminders/close` | 关闭提醒 |
| POST | `/v1/conversations/reminders/done` | 完成提醒 |
| POST | `/v1/conversations/reminders/:reminder_id/delay` | 延迟提醒 |

---

## 文件模块 (File)

### 公开接口

| 方法 | 路径 | 描述 |
|------|------|------|
| GET | `/v1/file/preview/*path` | 获取文件 |

### 需认证接口

| 方法 | 路径 | 描述 |
|------|------|------|
| GET | `/v1/file/upload` | 获取上传文件地址 |
| POST | `/v1/file/upload` | 上传文件 |

---

## 机器人模块 (Robot)

### 需认证接口

| 方法 | 路径 | 描述 |
|------|------|------|
| POST | `/v1/robot/sync` | 同步机器人菜单 |
| POST | `/v1/robot/inline_query` | 机器人行内搜索 |

### 机器人 Webhook 接口

| 方法 | 路径 | 描述 |
|------|------|------|
| GET | `/v1/robots/:robot_id/:app_key/events` | 获取事件 |
| POST | `/v1/robots/:robot_id/:app_key/events` | 获取事件 (POST) |
| POST | `/v1/robots/:robot_id/:app_key/events/:event_id/ack` | 事件确认 |
| POST | `/v1/robots/:robot_id/:app_key/answerInlineQuery` | 响应 inlineQuery |
| POST | `/v1/robots/:robot_id/:app_key/sendMessage` | 发送消息 |
| POST | `/v1/robots/:robot_id/:app_key/typing` | 输入中 |
| POST | `/v1/robots/:robot_id/:app_key/stream/start` | 流式消息开启 |
| POST | `/v1/robots/:robot_id/:app_key/stream/end` | 流式消息结束 |

---

## 搜索模块 (Search)

### 需认证接口

| 方法 | 路径 | 描述 |
|------|------|------|
| POST | `/v1/search/global` | 全局搜索 |

---

## 通用模块 (Common)

### 需认证接口

| 方法 | 路径 | 描述 |
|------|------|------|
| POST | `/v1/common/appversion` | 添加 APP 版本 |
| GET | `/v1/common/appversion/list` | 版本列表 |

### 公开接口

| 方法 | 路径 | 描述 |
|------|------|------|
| GET | `/v1/common/countries` | 国家列表 |
| GET | `/v1/common/appconfig` | APP 配置 |
| GET | `/v1/common/updater/:os/:version` | 版本更新检查 |
| GET | `/v1/common/pcupdater/:os` | PC 版本更新检查 |
| GET | `/v1/common/chatbg` | 聊天背景列表 |
| GET | `/v1/common/appmodule` | APP 模块列表 |
| GET | `/v1/common/appversion/:os/:version` | 获取最新版本 |

---

## 工作台模块 (Workplace)

### 需认证接口

| 方法 | 路径 | 描述 |
|------|------|------|
| GET | `/v1/workplace/banner` | 获取横幅 |
| PUT | `/v1/workplace/app/reorder` | 排序 APP |
| GET | `/v1/workplace/app/record` | 查询常用 APP |
| GET | `/v1/workplace/app` | 获取用户添加的 APP |
| POST | `/v1/workplace/apps/:app_id` | 添加 APP |
| DELETE | `/v1/workplace/apps/:app_id` | 删除 APP |
| POST | `/v1/workplace/apps/:app_id/record` | 添加使用记录 |
| DELETE | `/v1/workplace/apps/:app_id/record` | 删除使用记录 |
| GET | `/v1/workplace/category` | 获取分类 |
| GET | `/v1/workplace/categorys/:category_no/app` | 获取某个分类下的应用 |

---

## Webhook 模块 (Webhook)

### 公开接口

| 方法 | 路径 | 描述 |
|------|------|------|
| POST | `/v1/webhook` | Webhook 回调 |
| POST | `/v2/webhook` | Webhook 回调 (V2) |
| POST | `/v1/webhook/message/notify` | IM 消息通知 |
| POST | `/v1/webhook/github` | GitHub Webhook |

---

## 应用模块 (App)

### 公开接口

| 方法 | 路径 | 描述 |
|------|------|------|
| GET | `/v1/apps/:app_id` | 获取应用信息 |

---

## 举报模块 (Report)

### 需认证接口

| 方法 | 路径 | 描述 |
|------|------|------|
| POST | `/v1/report` | 提交举报 |
| GET | `/v1/reports` | 获取举报列表 |
| POST | `/v1/reports/:report_id/handle` | 处理举报 |

---

## 统计模块 (Statistics)

### 需认证接口

| 方法 | 路径 | 描述 |
|------|------|------|
| GET | `/v1/statistics/overview` | 数据概览 |
| GET | `/v1/statistics/users` | 用户统计 |
| GET | `/v1/statistics/messages` | 消息统计 |
| GET | `/v1/statistics/groups` | 群组统计 |

---

## 二维码模块 (QRCode)

### 需认证接口

| 方法 | 路径 | 描述 |
|------|------|------|
| GET | `/v1/qrcode/info` | 获取二维码信息 |

---

## 通用响应格式

### 成功响应

```json
{
  "code": 0,
  "data": {}
}
```

### 错误响应

```json
{
  "code": 1,
  "msg": "错误信息"
}
```

### 分页响应

```json
{
  "code": 0,
  "data": {
    "list": [],
    "count": 100,
    "page": 1,
    "page_size": 20
  }
}
```

---

## 错误码说明

| 错误码 | 说明 |
|--------|------|
| 0 | 成功 |
| 1 | 通用错误 |
| 401 | 未授权 |
| 403 | 禁止访问 |
| 404 | 资源不存在 |
| 500 | 服务器内部错误 |