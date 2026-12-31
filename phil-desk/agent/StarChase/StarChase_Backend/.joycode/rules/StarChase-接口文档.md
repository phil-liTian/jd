# StarChase 小星星打卡小程序 - 接口文档

## 通用响应结构

所有接口均返回以下 JSON 结构：

```json
{
  "code": 200,
  "data": {},
  "message": "success"
}
```

| 字段 | 类型 | 说明 |
|------|------|------|
| code | number | 状态码，200 表示成功 |
| data | object | 响应数据主体 |
| message | string | 描述信息 |

---

## 一、用户模块

### 1.1 登录（微信授权）

**接口地址**: `POST /api/login`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| code | string | 是 | 微信登录 code，用于获取 openId |
| userInfo | object | 否 | 用户基本信息（可选，包含 nickname, avatarUrl） |

**请求示例**:

```json
{
  "code": "微信登录code",
  "userInfo": {
    "nickname": "小明",
    "avatarUrl": "https://example.com/avatar.png"
  }
}
```

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "userId": 10001,
    "isNewUser": true,
    "name": "小明"
  },
  "message": "登录成功"
}
```

**响应参数说明**:

| 参数 | 类型 | 说明 |
|------|------|------|
| token | string | 用户令牌，后续接口需在 Header 中携带 |
| userId | number | 用户唯一 ID |
| isNewUser | boolean | 是否新用户（首次登录） |
| name | string | 用户名称（如果未设置则为"小星星"） |

**Header 要求**:

登录成功后，后续所有接口需在请求 Header 中携带 token：

```
Authorization: Bearer <token>
```

---

### 1.2 获取用户信息

**接口地址**: `GET /api/userinfo`

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "name": "小明",
    "todayStars": 12,
    "totalStars": 256,
    "weekStars": 68,
    "streak": 5
  },
  "message": "获取成功"
}
```

---

## 二、首页模块

### 2.1 获取首页数据

**接口地址**: `GET /api/home`

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "greeting": "早安",
    "userName": "小明",
    "todayStars": 12,
    "weekStars": 68,
    "streak": 5,
    "starbotGreeting": "今天也要加油哦！",
    "habits": [
      {
        "id": 1,
        "icon": "🌙",
        "title": "早睡打卡",
        "description": "21:00 前完成",
        "stars": 3,
        "color": "sleep",
        "checked": false,
        "progress": 85
      }
    ]
  },
  "message": "获取成功"
}
```

### 2.2 打卡

**接口地址**: `POST /api/checkin`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| habitId | number | 是 | 习惯 ID |
| isVoice | boolean | 否 | 是否语音打卡 |

**请求示例**:

```json
{
  "habitId": 1,
  "isVoice": false
}
```

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "habitId": 1,
    "stars": 3,
    "todayStars": 15,
    "totalStars": 259,
    "starbotResponse": "太棒啦！继续保持哦！"
  },
  "message": "打卡成功"
}
```

---

## 三、星星仓库模块

### 3.1 获取成就列表

**接口地址**: `GET /api/achievements`

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "totalStars": 256,
    "aiAchievements": [
      {
        "id": 7,
        "icon": "🤖",
        "title": "StarBot好朋友",
        "unlocked": true,
        "description": "与StarBot对话100次",
        "type": "ai"
      }
    ],
    "basicAchievements": [
      {
        "id": 1,
        "icon": "🌙",
        "title": "早睡小达人",
        "unlocked": true,
        "description": "连续7天早睡",
        "type": "basic"
      }
    ]
  },
  "message": "获取成功"
}
```

### 3.2 获取奖励列表

**接口地址**: `GET /api/rewards`

**响应示例**:

```json
{
  "code": 200,
  "data": [
    {
      "stars": 50,
      "title": "多看15分钟动画片",
      "icon": "📺"
    },
    {
      "stars": 100,
      "title": "吃一次冰淇淋",
      "icon": "🍦"
    }
  ],
  "message": "获取成功"
}
```

### 3.3 兑换奖励

**接口地址**: `POST /api/redeem`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| stars | number | 是 | 消耗星星数量 |
| rewardTitle | string | 是 | 奖励名称 |

**请求示例**:

```json
{
  "stars": 100,
  "rewardTitle": "吃一次冰淇淋"
}
```

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "remainingStars": 156,
    "rewardTitle": "吃一次冰淇淋",
    "redeemTime": "2026-04-24 10:30:00"
  },
  "message": "兑换成功"
}
```

---

## 四、数据看板模块

### 4.1 获取周打卡数据

**接口地址**: `GET /api/weekdata`

**响应示例**:

```json
{
  "code": 200,
  "data": [
    {
      "day": "周一",
      "stars": 4,
      "percentage": 100,
      "emoji": "⭐⭐⭐⭐"
    },
    {
      "day": "周二",
      "stars": 3,
      "percentage": 75,
      "emoji": "⭐⭐⭐"
    }
  ],
  "message": "获取成功"
}
```

### 4.2 获取习惯统计

**接口地址**: `GET /api/habitstats`

**响应示例**:

```json
{
  "code": 200,
  "data": [
    {
      "name": "早睡",
      "rate": 85,
      "color": "#87CEEB",
      "icon": "🌙"
    },
    {
      "name": "阅读",
      "rate": 90,
      "color": "#90EE90",
      "icon": "📚"
    }
  ],
  "message": "获取成功"
}
```

---

## 五、家长中心模块

### 5.1 验证密码

**接口地址**: `POST /api/parent/verify`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| password | string | 是 | 家长密码 |

**请求示例**:

```json
{
  "password": "1234"
}
```

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "isUnlocked": true
  },
  "message": "验证成功"
}
```

### 5.2 获取习惯设置

**接口地址**: `GET /api/parent/habits`

**响应示例**:

```json
{
  "code": 200,
  "data": [
    {
      "id": 1,
      "name": "早睡",
      "time": "21:00 前",
      "icon": "🌙",
      "enabled": true
    },
    {
      "id": 2,
      "name": "阅读",
      "time": "30 分钟",
      "icon": "📚",
      "enabled": true
    }
  ],
  "message": "获取成功"
}
```

### 5.3 更新习惯设置

**接口地址**: `PUT /api/parent/habits`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| habits | array | 是 | 习惯设置列表 |

**请求示例**:

```json
{
  "habits": [
    { "id": 1, "name": "早睡", "time": "21:00 前", "enabled": true },
    { "id": 2, "name": "阅读", "time": "30 分钟", "enabled": true }
  ]
}
```

**响应示例**:

```json
{
  "code": 200,
  "data": {},
  "message": "设置更新成功"
}
```

---

## 六、StarBot 模块

### 6.1 发送消息

**接口地址**: `POST /api/starbot/chat`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| message | string | 是 | 用户发送的消息 |

**请求示例**:

```json
{
  "message": "我完成打卡啦"
}
```

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "reply": "太棒啦！🎉 你已经连续 5 天坚持了，离'坚持王者'徽章只差 25 天哦！继续保持！",
    "time": "10:30"
  },
  "message": "获取成功"
}
```

### 6.2 获取快捷回复

**接口地址**: `GET /api/starbot/quickreplies`

**响应示例**:

```json
{
  "code": 200,
  "data": [
    "我完成打卡啦",
    "今天有点累",
    "给我鼓励",
    "我想要建议"
  ],
  "message": "获取成功"
}
```

### 6.3 获取 AI 建议

**接口地址**: `GET /api/starbot/suggestions`

**响应示例**:

```json
{
  "code": 200,
  "data": [
    {
      "title": "🏃 运动优化",
      "content": "运动习惯在周三、周五完成率较低，建议调整为周二、周四。放学后(16:00-17:00)运动效果最好！"
    },
    {
      "title": "📚 阅读提升",
      "content": "阅读时长稳定，可尝试增加阅读类型多样性，如科普、历史等不同类别的书籍。"
    }
  ],
  "message": "获取成功"
}
```

---

## 七、状态码说明

| code | 说明 |
|------|------|
| 200 | 成功 |
| 400 | 请求参数错误 |
| 401 | 未授权（token 无效或过期、密码错误） |
| 404 | 资源不存在 |
| 500 | 服务器内部错误 |

---

## 版本历史

| 版本 | 日期 | 说明 |
|------|------|------|
| V1.0 | 2026-04-23 | 初始版本 |