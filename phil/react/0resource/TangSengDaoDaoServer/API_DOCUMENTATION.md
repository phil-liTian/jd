# 唐僧叨叨 TangSengDaoDaoServer API 文档

## 概述

本文档详细描述了唐僧叨叨服务端暴露的所有 RESTful API 接口。接口遵循 OpenAPI 规范（Swagger 2.0），所有需要认证的接口需要在请求头中携带 `token`。

**基础信息：**
- 基础路径: `/v1`
- 主机: `api.botgate.cn`
- 协议: `https`
- 认证方式: Header Token (`token`)

---

## 目录

1. [用户模块 (user)](#1-用户模块)
2. [好友模块 (friend)](#2-好友模块)
3. [群组模块 (group)](#3-群组模块)
4. [消息模块 (message)](#4-消息模块)
5. [会话模块 (conversation)](#5-会话模块)
6. [频道模块 (channel)](#6-频道模块)
7. [文件模块 (file)](#7-文件模块)
8. [通用模块 (common)](#8-通用模块)
9. [举报模块 (report)](#9-举报模块)
10. [机器人模块 (robot)](#10-机器人模块)
11. [搜索模块 (search)](#11-搜索模块)
12. [OpenAPI 模块 (openapi)](#12-openapi-模块)
13. [后台管理 API](#13-后台管理-api)

---

## 1. 用户模块

### 用户注册与登录

#### 注册用户
```
POST /user/register
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| zone | string | 是 | 区号 |
| phone | string | 是 | 手机号 |
| code | string | 是 | 验证码 |
| password | string | 否 | 密码 |
| name | string | 是 | 昵称 |
| invite_code | string | 否 | 邀请码 |
| flag | int | 否 | 设备标记 0.APP 1.PC |
| device | object | 否 | 设备信息 |

#### 获取注册验证码
```
POST /user/sms/registercode
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| zone | string | 是 | 区号 |
| phone | string | 是 | 手机号 |

#### 用户登录
```
POST /user/login
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| username | string | 是 | 用户名 |
| password | string | 是 | 密码 |
| device | object | 否 | 设备信息 |

#### 微信登录
```
POST /user/wxlogin
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| code | string | 是 | 微信授权码 |
| flag | int | 否 | 登录设备标识 0.APP 1.PC |
| device | object | 否 | 设备信息 |

#### GitHub 登录
```
GET /user/oauth/github
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| code | string | 是 | GitHub 授权码 |
| state | string | 是 | 状态参数 |

#### Gitee 登录
```
GET /user/oauth/gitee
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| code | string | 是 | Gitee 授权码 |
| state | string | 是 | 状态参数 |

### 用户信息

#### 获取用户信息
```
GET /user/info/{uid}
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| uid | string | 是 | 用户ID |

#### 更新用户信息
```
PUT /user/info
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| name | string | 否 | 昵称 |
| avatar | string | 否 | 头像 |
| sex | int | 否 | 性别 |
| email | string | 否 | 邮箱 |

#### 修改密码
```
POST /user/password
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| old_password | string | 是 | 旧密码 |
| new_password | string | 是 | 新密码 |

#### 绑定手机号
```
POST /user/phone/bind
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| zone | string | 是 | 区号 |
| phone | string | 是 | 手机号 |
| code | string | 是 | 验证码 |

### 设备管理

#### 获取设备列表
```
GET /user/devices
```
**响应参数：**
| 参数 | 类型 | 说明 |
|------|------|------|
| device_id | string | 设备ID |
| device_name | string | 设备名称 |
| last_online | int | 最后在线时间 |
| online | int | 是否在线 |

#### 删除设备
```
DELETE /user/devices/{device_id}
```

### 设置相关

#### 获取设置
```
GET /user/setting
```

#### 更新设置
```
PUT /user/setting
```

### 其他

#### 登出
```
POST /user/logout
```

#### 注销账号
```
DELETE /user/destroy
```

---

## 2. 好友模块

### 好友申请

#### 申请加好友
```
POST /friend/apply
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| to_uid | string | 是 | 目标用户UID |
| remark | string | 否 | 备注 |
| vercode | string | 否 | 验证码 |

#### 申请列表
```
GET /friend/apply
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| page_index | int | 是 | 页码 |
| page_size | int | 是 | 每页数量 |

#### 删除申请记录
```
DELETE /friend/apply/{to_uid}
```

#### 确认加好友
```
POST /friend/sure
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| token | string | 是 | 收到申请的token |

### 好友管理

#### 同步好友
```
GET /friend/sync
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| limit | int | 是 | 同步数量 |
| version | int | 是 | 同步版本号 |

#### 搜索好友
```
GET /friend/search
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| keyword | string | 是 | 搜索关键字 |

#### 修改好友备注
```
PUT /friend/remark
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| uid | string | 是 | 好友UID |
| remark | string | 是 | 备注名 |

#### 删除好友
```
DELETE /friends/{uid}
```

### 黑名单

#### 获取黑名单
```
GET /friend/blacklist
```

#### 添加黑名单
```
POST /friend/blacklist
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| uid | string | 是 | 用户UID |

#### 移除黑名单
```
DELETE /friend/blacklist/{uid}
```

---

## 3. 群组模块

### 群组操作

#### 创建群聊
```
POST /group/create
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| name | string | 是 | 群名称 |
| members | array | 是 | 成员UID数组 |
| member_names | array | 否 | 成员名称数组 |

#### 获取群详情
```
GET /groups/{group_no}
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| group_no | string | 是 | 群编号 |

#### 更新群信息
```
PUT /groups/{group_no}
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| name | string | 否 | 群名称 |
| notice | string | 否 | 群公告 |
| remark | string | 否 | 群备注 |

#### 退出群聊
```
POST /group/quit/{group_no}
```

#### 解散群聊（仅群主）
```
DELETE /groups/{group_no}
```

### 群成员管理

#### 获取群成员列表
```
GET /groups/{group_no}/members
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| group_no | string | 是 | 群编号 |
| keyword | string | 否 | 搜索关键字 |
| page_index | int | 是 | 页码 |
| page_size | int | 是 | 每页数量 |

#### 添加群成员
```
POST /groups/{group_no}/members
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| members | array | 是 | 成员UID数组 |

#### 移除群成员
```
DELETE /groups/{group_no}/members
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| members | array | 是 | 成员UID数组 |

### 群设置

#### 设置群管理员
```
POST /groups/{group_no}/manager
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| uid | string | 是 | 用户UID |
| action | int | 是 | 操作 1.添加 0.移除 |

#### 群全员禁言
```
PUT /groups/{group_no}/forbidden/{on}
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| group_no | string | 是 | 群编号 |
| on | int | 是 | 1.禁言 0.解禁 |

#### 设置我在群昵称
```
PUT /groups/{group_no}/nickname
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| nickname | string | 是 | 群内昵称 |

#### 保存到通讯录
```
POST /groups/{group_no}/save
```

#### 群黑名单

##### 获取群黑名单
```
GET /groups/{group_no}/blacklist
```

##### 添加群黑名单
```
POST /groups/{group_no}/blacklist
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| uid | string | 是 | 用户UID |

##### 移除群黑名单
```
DELETE /groups/{group_no}/blacklist/{uid}
```

### 邀请相关

#### 获取邀请详情
```
GET /group/invites/{invite_no}
```

#### 确认邀请
```
POST /group/invite/sure
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| auth_code | string | 是 | 授权码 |

### 其他

#### 获取禁言时常列表
```
GET /group/forbidden_times
```

#### 获取我保存的群列表
```
GET /group/my
```

---

## 4. 消息模块

### 消息操作

#### 删除消息
```
DELETE /message
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| message_id | string | 是 | 消息ID |
| channel_id | string | 是 | 频道ID |
| channel_type | int | 是 | 频道类型 |
| message_seq | int | 否 | 消息序号 |

#### 双向删除消息
```
DELETE /message/mutual
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| message_id | string | 是 | 消息ID |
| channel_id | string | 是 | 频道ID |
| channel_type | int | 是 | 频道类型 |
| message_seq | int | 否 | 消息序号 |

#### 撤回消息
```
POST /message/revoke
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| message_id | string | 是 | 消息ID |
| client_msg_no | string | 是 | 客户端消息编号 |
| channel_id | string | 是 | 频道ID |
| channel_type | int | 是 | 频道类型 |

#### 编辑消息
```
POST /message/edit
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| channel_id | string | 是 | 频道ID |
| channel_type | int | 是 | 频道类型 |
| message_id | string | 是 | 消息ID |
| content_edit | string | 是 | 编辑后的内容 |

#### 清除某频道消息
```
POST /message/offset
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| channel_id | string | 是 | 频道ID |
| channel_type | int | 是 | 频道类型 |
| message_seq | int | 是 | 消息序号 |

### 已读状态

#### 标记消息已读
```
POST /message/readed
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| channel_id | string | 是 | 频道ID |
| channel_type | int | 是 | 频道类型 |
| message_ids | array | 是 | 已读消息ID数组 |

#### 语音消息已读
```
PUT /message/voicereaded
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| message_id | string | 是 | 消息ID |
| channel_id | string | 是 | 频道ID |
| channel_type | int | 是 | 频道类型 |
| message_seq | int | 是 | 消息序号 |

### 消息同步

#### 同步频道消息
```
POST /message/channel/sync
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| channel_id | string | 是 | 频道ID |
| channel_type | int | 是 | 频道类型 |
| login_uid | string | 是 | 登录用户UID |
| device_uuid | string | 是 | 设备唯一编号 |
| start_message_seq | int | 否 | 开始序号 |
| end_message_seq | int | 否 | 结束序号 |
| limit | int | 否 | 每次同步数量限制 |
| pull_mode | int | 否 | 拉取模式 0:向下 1:向上 |

#### 同步消息扩展
```
POST /message/extra/sync
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| channel_id | string | 是 | 频道ID |
| channel_type | int | 是 | 频道类型 |
| extra_version | int | 是 | 扩展版本号 |
| source | string | 否 | 操作源 |
| limit | int | 否 | 数据限制 |

### 其他

#### 搜索消息
```
POST /message/search
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| uid | string | 否 | 限定某个用户的消息 |
| channel_id | string | 否 | 频道ID |
| channel_type | int | 否 | 频道类型 |
| content_type | int | 否 | 消息正文类型 |
| keyword | string | 否 | 关键字 |

#### 发送正在输入
```
POST /message/typing
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| channel_id | string | 是 | 频道ID |
| channel_type | int | 是 | 频道类型 |

#### 同步敏感词
```
GET /message/sync/sensitivewords
```

#### 同步违禁词
```
GET /message/prohibit_words/sync
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| version | string | 是 | 违禁词版本号 |

---

## 5. 会话模块

#### 同步离线最近会话
```
POST /conversation/sync
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| version | int | 是 | 当前会话最大版本号 |
| last_msg_seqs | string | 否 | 所有会话最后消息序列号 |
| msg_count | int | 否 | 每个会话消息数量 |
| device_uuid | string | 是 | 设备UUID |

#### 同步离线会话回执
```
POST /conversation/syncack
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| cmd_version | int | 是 | cmd版本 |
| device_uuid | string | 是 | 设备UUID |

#### 同步会话扩展
```
POST /conversation/extra/sync
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| version | int | 是 | 版本号 |

#### 删除最近会话
```
DELETE /conversations/{channel_id}/{channel_type}
```

#### 更新会话扩展
```
POST /conversations/{channel_id}/{channel_type}/extra
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| browse_to | int | 否 | 预览位置 |
| keep_message_seq | int | 否 | 保持位置的messageSeq |
| keep_offset_y | int | 否 | Y的偏移量 |
| draft | string | 否 | 草稿 |

---

## 6. 频道模块

#### 获取频道资料
```
GET /channels/{channel_id}/{channel_type}
```

#### 设置频道消息定时删除
```
POST /channels/{channel_id}/{channel_type}/message/autodelete
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| msg_auto_delete | int | 是 | 定时删除时间(秒) |

#### 清空频道消息
```
POST /channels/{channel_id}/{channel_type}/message/clear
```

---

## 7. 文件模块

#### 获取文件上传路径
```
GET /file/upload
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| path | string | 是 | 文件保存路径 |
| type | string | 是 | 文件类型 |

**type 可选值：**
- `momentcover` - 动态封面
- `moment` - 动态
- `sticker` - 贴图
- `chat` - 聊天
- `report` - 举报
- `common` - 通用
- `chatbg` - 聊天背景
- `workplaceappicon` - 工作台APP图标
- `workplacebanner` - 工作台横幅

#### 上传文件
```
POST /file/upload
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| file | file | 是 | 文件 |
| signature | int | 否 | 是否返回文件签名 |

#### 获取文件
```
GET /file/preview/{path}
```

#### 组合头像
```
POST /file/compose/{path}
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| imgs | array | 是 | 图片URL数组（最多9张） |

---

## 8. 通用模块

#### 获取最新版本
```
GET /common/appversion/{os}/{version}
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| os | string | 是 | 平台 android/ios |
| version | string | 是 | 当前版本号 |

#### 添加最新版本（管理）
```
POST /common/appversion
```

#### PC版本更新检查
```
GET /common/updater/{os}/{version}
```

#### 聊天背景列表
```
GET /common/chatbg
```

#### App模块列表
```
GET /common/appmodule
```

#### 应用设置
```
GET /common/appconfig
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| version | string | 否 | 版本号 |

#### 国家及地区列表
```
GET /common/countries
```

---

## 9. 举报模块

#### 获取举报分类
```
GET /report/categories
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| lang | string | 否 | 语言 en |

#### 获取举报页面
```
GET /report/html
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| mode | string | 是 | 主题模式 light/dark |

#### 提交举报
```
POST /reports
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| channel_id | string | 是 | 被举报频道ID |
| channel_type | int | 是 | 频道类型 |
| category_no | string | 是 | 举报分类编号 |
| imgs | array | 否 | 举报图片 |
| remark | string | 否 | 举报说明 |

---

## 10. 机器人模块

#### 同步机器人菜单
```
GET /robot/sync
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| version | int | 是 | 同步版本号 |
| username | string | 是 | 机器人名称 |

#### 机器人行内搜索
```
POST /robot/inline_query
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| offset | string | 否 | 搜索偏移位置 |
| query | string | 是 | 关键字 |
| username | string | 是 | 机器人名称 |
| channel_id | string | 是 | 频道ID |
| channel_type | int | 是 | 频道类型 |

### 机器人回调 API

#### 获取事件
```
GET /robots/{robot_id}/{app_key}/events
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| robot_id | string | 是 | 机器人ID |
| app_key | string | 是 | 应用Key |
| limit | int | 是 | 数量 |

```
POST /robots/{robot_id}/{app_key}/events
```

#### 事件确认
```
POST /robots/{robot_id}/{app_key}/events/{event_id}/ack
```

#### 响应 inlineQuery
```
POST /robots/{robot_id}/{app_key}/answerInlineQuery
```

#### 发送消息
```
POST /robots/{robot_id}/{app_key}/sendMessage
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| channel_id | string | 是 | 频道ID |
| channel_type | int | 是 | 频道类型 |
| setting | int | 否 | 消息设置 |
| payload | object | 是 | 消息正文 |

#### 输入中
```
POST /robots/{robot_id}/{app_key}/typing
```

#### 流式消息
##### 开启流式消息
```
POST /robots/{robot_id}/{app_key}/stream/start
```
##### 结束流式消息
```
POST /robots/{robot_id}/{app_key}/stream/end
```

---

## 11. 搜索模块

#### 全局搜索
```
POST /search/global
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| only_message | int | 否 | 1.只返回消息 0.返回好友、群、消息 |
| keyword | string | 是 | 搜索关键字 |
| channel_id | string | 否 | 频道ID |
| channel_type | int | 否 | 频道类型 |
| from_uid | string | 否 | 发送者UID |
| content_type | array | 否 | 指定消息类型 |
| page | int | 否 | 页码 |
| limit | int | 否 | 每页数量 |
| start_time | int | 否 | 开始时间戳 |
| end_time | int | 否 | 结束时间戳 |

---

## 12. OpenAPI 模块

#### 获取授权 authcode
```
GET /openapi/authcode
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| app_id | string | 是 | 申请的app_id |

#### 获取 access_token
```
GET /openapi/access_token
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| authcode | string | 是 | 授权code |
| app_key | string | 是 | 应用key |

#### 获取用户信息
```
GET /openapi/userinfo
```
**请求参数：**
| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| access_token | string | 是 | access_token |

---

## 13. 后台管理 API

### 用户管理

#### 管理员登录
```
POST /manager/login
```

#### 添加用户
```
POST /manager/user/add
```

#### 用户列表
```
GET /manager/user/list
```

#### 封禁用户列表
```
GET /manager/user/disablelist
```

#### 解禁/封禁用户
```
PUT /manager/user/liftban/{uid}/{status}
```

#### 用户好友列表
```
GET /manager/user/friends
```

#### 用户黑名单
```
GET /manager/user/blacklist
```

#### 在线设备信息
```
GET /manager/user/online
```

#### 添加管理员
```
POST /manager/user/admin
```

#### 管理员列表
```
GET /manager/user/admin
```

#### 删除管理员
```
DELETE /manager/user/admin
```

### 群组管理

#### 群列表
```
GET /manager/group/list
```

#### 封禁群列表
```
GET /manager/group/disablelist
```

#### 封禁/解禁群
```
PUT /manager/group/liftban/{groupNo}/{status}
```

#### 群全员禁言
```
PUT /manager/groups/{group_no}/forbidden/{on}
```

#### 群成员管理
```
GET /manager/groups/{group_no}/members
DELETE /manager/groups/{group_no}/members
```

#### 群黑名单
```
GET /manager/groups/{group_no}/members/blacklist
```

### 消息管理

#### 发送消息
```
POST /manager/message/send
```

#### 代发消息
```
POST /manager/message/sendfriends
```

#### 给所有用户发消息
```
POST /manager/message/sendall
```

#### 消息记录
```
GET /manager/message/record
```

#### 单聊聊天记录
```
GET /manager/message/message/recordpersonal
```

#### 违禁词管理
```
GET /manager/message/prohibit_words
POST /manager/message/prohibit_words
DELETE /manager/message/prohibit_words
```

### 应用配置管理

#### 获取App配置
```
GET /manager/common/appconfig
POST /manager/common/appconfig
```

#### App模块管理
```
GET /manager/common/appmodule
POST /manager/common/appmodule
PUT /manager/common/appmodule
DELETE /manager/common/{sid}/appmodule
```

### 举报管理

#### 举报列表
```
GET /manager/report/list
```

---

## 通用响应格式

```json
{
  "status": 0,
  "msg": "success"
}
```

| status | 说明 |
|--------|------|
| 0 | 成功 |
| 非0 | 失败，msg包含错误信息 |

---

## 认证方式

除公开接口外，所有接口需要在请求头中携带 `token`:

```
Header: token <your_token_here>
```

---

*文档生成时间: 2026-05-27*