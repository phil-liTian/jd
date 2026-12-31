# StarChase 小星星打卡小程序 - 后端接口文档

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

### 状态码说明

| code | 说明 |
|------|------|
| 200 | 成功 |
| 400 | 请求参数错误 |
| 401 | 未授权（token 无效或过期、密码错误） |
| 404 | 资源不存在 |
| 500 | 服务器内部错误 |

---

## 一、认证模块

### 1.1 微信小程序登录

**接口地址**: `POST /api/auth/login`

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

### 1.2 刷新 Token

**接口地址**: `POST /api/auth/refresh-token`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| refreshToken | string | 是 | 刷新令牌 |

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
  },
  "message": "token刷新成功"
}
```

### 1.3 退出登录

**接口地址**: `POST /api/auth/logout`

**Header 要求**:

```
Authorization: Bearer <token>
```

**响应示例**:

```json
{
  "code": 200,
  "data": null,
  "message": "退出登录成功"
}
```

---

## 二、用户模块

### 2.1 获取用户信息

**接口地址**: `GET /api/users`

**Query 参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "id": 10001,
    "name": "小明",
    "avatar": "https://example.com/avatar.png",
    "totalStars": 256,
    "todayStars": 12,
    "weekStars": 68,
    "monthStars": 280,
    "streak": 5,
    "bestStreak": 15,
    "lastCheckinDate": "2026-04-24"
  },
  "message": "获取成功"
}
```

### 2.2 更新用户信息

**接口地址**: `PUT /api/users`

**Query 参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| name | string | 否 | 用户名称 |
| avatar | string | 否 | 头像URL |

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "success": true,
    "userId": 10001
  },
  "message": "更新成功"
}
```

### 2.3 获取用户徽章列表

**接口地址**: `GET /api/users/badges`

**Query 参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "badges": [
      {
        "id": "badge_early_sleep",
        "name": "早睡小达人",
        "description": "连续早睡7天",
        "icon": "🌙",
        "earnedAt": "2026-04-20"
      }
    ],
    "totalBadges": 3,
    "availableBadges": 3
  },
  "message": "获取成功"
}
```

---

## 三、打卡模块

### 3.1 打卡

**接口地址**: `POST /api/checkin`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| habitType | string | 是 | 习惯类型 (early_sleep, reading, exercise, housework) |
| userId | number | 是 | 用户ID |
| duration | number | 否 | 时长（分钟） |
| isVoice | boolean | 否 | 是否语音打卡 |

**请求示例**:

```json
{
  "habitType": "exercise",
  "userId": 10001,
  "duration": 30,
  "isVoice": false
}
```

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "habitType": "exercise",
    "starsEarned": 4,
    "totalStars": 260,
    "todayStars": 16,
    "streak": 6,
    "message": "运动让你更强壮！你是最棒的！",
    "badgeUnlocked": null
  },
  "message": "打卡成功"
}
```

### 3.2 获取今日打卡状态

**接口地址**: `GET /api/checkin/today`

**Query 参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "early_sleep": true,
    "reading": false,
    "exercise": true,
    "housework": false,
    "totalCompleted": 2,
    "totalHabits": 4,
    "todayStars": 16,
    "streak": 6
  },
  "message": "获取成功"
}
```

### 3.3 获取打卡历史记录

**接口地址**: `GET /api/checkin/history`

**Query 参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |
| limit | number | 否 | 返回记录数，默认7 |

**响应示例**:

```json
{
  "code": 200,
  "data": [
    {
      "id": 1,
      "user_id": 10001,
      "habit_type": "exercise",
      "duration": 30,
      "stars_earned": 4,
      "completed_at": "2026-04-24T10:30:00.000Z",
      "checkin_date": "2026-04-24"
    }
  ],
  "message": "获取成功"
}
```

### 3.4 获取习惯列表

**接口地址**: `GET /api/checkin/habits`

**Query 参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |

**响应示例**:

```json
{
  "code": 200,
  "data": [
    {
      "type": "early_sleep",
      "name": "早睡",
      "icon": "🌙",
      "description": "每天按时睡觉",
      "stars": 3
    },
    {
      "type": "reading",
      "name": "阅读",
      "icon": "📚",
      "description": "每天阅读书籍",
      "stars": 3
    },
    {
      "type": "exercise",
      "name": "运动",
      "icon": "⚽",
      "description": "每天运动锻炼",
      "stars": 3
    },
    {
      "type": "housework",
      "name": "家务",
      "icon": "🧹",
      "description": "帮助家人做家务",
      "stars": 3
    }
  ],
  "message": "获取成功"
}
```

### 3.5 修改习惯星星数

**接口地址**: `PUT /api/checkin/habits/stars`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |
| habitType | string | 是 | 习惯类型 (early_sleep, reading, exercise, housework) |
| stars | number | 是 | 星星数 (1-10) |

**请求示例**:

```json
{
  "userId": 10001,
  "habitType": "reading",
  "stars": 5
}
```

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "habitType": "reading",
    "stars": 5,
    "message": "修改成功"
  },
  "message": "修改成功"
}
```

**错误响应**:

```json
{
  "code": 400,
  "data": null,
  "message": "星星数必须是1-10之间的数字"
}
```

### 3.6 修改习惯信息

**接口地址**: `PUT /api/checkin/habits`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |
| habitType | string | 是 | 习惯类型 (early_sleep, reading, exercise, housework) |
| name | string | 否 | 习惯名称 |
| description | string | 否 | 习惯描述 |
| stars | number | 否 | 星星数 (1-10) |
| isActive | boolean | 否 | 是否启用 |

**请求示例**:

```json
{
  "userId": 10001,
  "habitType": "early_sleep",
  "name": "早睡早起",
  "description": "每天按时睡觉和起床",
  "stars": 5,
  "isActive": true
}
```

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "type": "early_sleep",
    "name": "早睡早起",
    "icon": "🌙",
    "description": "每天按时睡觉和起床",
    "isActive": true,
    "stars": 5,
    "message": "修改成功"
  },
  "message": "修改成功"
}
```

### 3.7 获取奖励列表

**接口地址**: `GET /api/checkin/rewards`

**Query 参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |

**响应示例**:

```json
{
  "code": 200,
  "data": [
    {
      "id": 1,
      "name": "多看15分钟动画片",
      "icon": "📺",
      "starsRequired": 50,
      "description": "多看15分钟动画片"
    },
    {
      "id": 2,
      "name": "吃一次冰淇淋",
      "icon": "🍦",
      "starsRequired": 100,
      "description": "吃一次冰淇淋"
    },
    {
      "id": 3,
      "name": "买一本喜欢的书",
      "icon": "📖",
      "starsRequired": 200,
      "description": "买一本喜欢的书"
    },
    {
      "id": 4,
      "name": "去游乐园",
      "icon": "🎢",
      "starsRequired": 300,
      "description": "去一次游乐园"
    },
    {
      "id": 5,
      "name": "实现一个小愿望",
      "icon": "⭐",
      "starsRequired": 500,
      "description": "实现一个小愿望"
    }
  ],
  "message": "获取成功"
}
```

### 3.8 修改奖励信息

**接口地址**: `PUT /api/checkin/rewards`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |
| rewardId | number | 是 | 奖励ID |
| name | string | 否 | 奖励名称 |
| icon | string | 否 | 奖励图标 |
| starsRequired | number | 否 | 所需星星数 (1-10000) |
| description | string | 否 | 奖励描述 |

**请求示例**:

```json
{
  "userId": 10001,
  "rewardId": 1,
  "name": "多看30分钟动画片",
  "icon": "📺",
  "starsRequired": 80,
  "description": "多看30分钟动画片"
}
```

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "id": 1,
    "name": "多看30分钟动画片",
    "icon": "📺",
    "starsRequired": 80,
    "description": "多看30分钟动画片",
    "message": "修改成功"
  },
  "message": "修改成功"
}
```

### 3.9 兑换奖励

**接口地址**: `POST /api/checkin/rewards/exchange`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | string | 是 | 用户ID |
| rewardId | number | 是 | 奖励ID |

**请求示例**:

```json
{
  "userId": "550e8400-e29b-41d4-a716-446655440000",
  "rewardId": 1
}
```

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "exchangeId": "660e8400-e29b-41d4-a716-446655440001",
    "rewardId": 1,
    "rewardName": "多看15分钟动画片",
    "rewardIcon": "📺",
    "rewardDescription": "多看15分钟动画片",
    "starsSpent": 50,
    "currentStars": 206,
    "status": "pending",
    "message": "兑换成功"
  },
  "message": "兑换成功"
}
```

**错误响应 - 星星数不足**:

```json
{
  "code": 400,
  "data": null,
  "message": "星星数不足，需要 50 颗星星，当前只有 30 颗"
}
```

**错误响应 - 奖励不存在**:

```json
{
  "code": 404,
  "data": null,
  "message": "奖励不存在"
}
```

**错误响应 - 奖励已下架**:

```json
{
  "code": 400,
  "data": null,
  "message": "该奖励已下架"
}
```

**说明**:
- 兑换成功后会扣减用户的星星数
- 每次兑换都会创建一条新的兑换记录
- 支持重复兑换同一个奖励
- 使用用户自定义的奖励设置（如果有）

### 3.10 获取兑换记录

**接口地址**: `GET /api/checkin/rewards/exchanges`

**Query 参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | string | 是 | 用户ID |
| status | string | 否 | 兑换状态筛选 (pending/completed/cancelled) |
| limit | number | 否 | 返回记录数，默认20 |
| offset | number | 否 | 偏移量，默认0 |

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "records": [
      {
        "id": "660e8400-e29b-41d4-a716-446655440001",
        "user_id": "550e8400-e29b-41d4-a716-446655440000",
        "reward_id": 1,
        "stars_spent": 50,
        "status": "pending",
        "reward_name": "多看15分钟动画片",
        "reward_icon": "📺",
        "reward_description": "多看15分钟动画片",
        "created_at": "2026-04-28T10:30:00.000Z",
        "updated_at": "2026-04-28T10:30:00.000Z"
      },
      {
        "id": "660e8400-e29b-41d4-a716-446655440002",
        "user_id": "550e8400-e29b-41d4-a716-446655440000",
        "reward_id": 2,
        "stars_spent": 100,
        "status": "completed",
        "reward_name": "吃一次冰淇淋",
        "reward_icon": "🍦",
        "reward_description": "吃一次冰淇淋",
        "created_at": "2026-04-27T15:20:00.000Z",
        "updated_at": "2026-04-27T16:00:00.000Z"
      }
    ],
    "total": 2,
    "limit": 20,
    "offset": 0
  },
  "message": "获取成功"
}
```

**字段说明**:

| 字段 | 类型 | 说明 |
|------|------|------|
| id | string | 兑换记录ID |
| user_id | string | 用户ID |
| reward_id | number | 奖励ID |
| stars_spent | number | 消耗的星星数 |
| status | string | 兑换状态 (pending-待处理, completed-已完成, cancelled-已取消) |
| reward_name | string | 奖励名称（兑换时的名称） |
| reward_icon | string | 奖励图标（兑换时的图标） |
| reward_description | string | 奖励描述（兑换时的描述） |
| created_at | string | 兑换时间 |
| updated_at | string | 更新时间 |

---

## 四、星星模块

### 4.1 获取星星数

**接口地址**: `GET /api/star/count`

**Query 参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "totalStars": 256,
    "todayStars": 12,
    "weekStars": 68,
    "monthStars": 280,
    "weekCheckinCount": 15,
    "totalCheckinCount": 68
  },
  "message": "success"
}
```

| 字段 | 类型 | 说明 |
|------|------|------|
| totalStars | number | 总星星数 |
| todayStars | number | 今日星星数 |
| weekStars | number | 本周星星数 |
| monthStars | number | 本月星星数 |
| weekCheckinCount | number | 本周打卡次数 |
| totalCheckinCount | number | 总打卡次数 |

### 4.2 获取统计数据

**接口地址**: `GET /api/star/statistics`

**Query 参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |
| period | string | 否 | 统计周期 (week/month/all)，默认week |

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "checkinRecords": [
      {
        "date": "2026-04-24",
        "habits": ["early_sleep", "exercise"]
      }
    ],
    "habitStats": {
      "early_sleep": {
        "name": "早睡",
        "totalDays": 20,
        "completionRate": 85,
        "averageDuration": 0,
        "bestStreak": 10
      }
    },
    "completionRate": 75,
    "bestStreak": 15,
    "currentStreak": 5
  },
  "message": "success"
}
```

### 4.3 修改星星数（支持备注）

**接口地址**: `PUT /api/star/adjust`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |
| amount | number | 是 | 变动数量（正数增加，负数减少） |
| remark | string | 否 | 备注说明 |

**请求示例**:

```json
{
  "userId": 10001,
  "amount": 10,
  "remark": "表现优秀奖励"
}
```

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "userId": 10001,
    "previousStars": 256,
    "amount": 10,
    "currentStars": 266,
    "remark": "表现优秀奖励"
  },
  "message": "修改成功"
}
```

**错误响应 - 星星数不足**:

```json
{
  "code": 400,
  "data": null,
  "message": "星星数不足"
}
```

### 4.4 获取星星变动历史记录

**接口地址**: `GET /api/star/history`

**Query 参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |
| limit | number | 否 | 返回记录数，默认20 |
| offset | number | 否 | 偏移量，默认0 |
| type | string | 否 | 变动类型筛选 (checkin/adjust/bonus/deduct) |

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "records": [
      {
        "id": "uuid-xxx",
        "changeType": "adjust",
        "amount": 10,
        "balance": 266,
        "remark": "表现优秀奖励",
        "createdAt": "2026-04-28T10:30:00.000Z"
      },
      {
        "id": "uuid-yyy",
        "changeType": "checkin",
        "amount": 4,
        "balance": 256,
        "remark": null,
        "createdAt": "2026-04-28T08:00:00.000Z",
          "checkinDetail": {
            "habitType": "exercise",
            "duration": 30,
            "completedAt": "2026-04-28T08:00:00.000Z"
          }
        }
      ],
      "total": 50,
    "limit": 20,
    "offset": 0
  },
  "message": "获取成功"
}
```

**changeType 说明**:

| 值 | 说明 |
|-----|------|
| checkin | 打卡获得 |
| adjust | 手动调整 |
| bonus | 奖励 |
| deduct | 扣除 |

---

## 五、AI 模块

### 5.1 AI 问候

**接口地址**: `POST /api/ai/greeting`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 否 | 用户ID |
| timeOfDay | string | 否 | 时段 (morning/afternoon/evening) |
| weather | string | 否 | 天气情况 |
| lastCheckin | object | 否 | 上次打卡信息 |

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "greeting": "早安，小明！",
    "message": "今天天气很好，记得完成运动任务哦！",
    "suggestions": []
  },
  "message": "success"
}
```

### 5.2 StarBot 对话

**接口地址**: `POST /api/ai/chat`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 否 | 用户ID |
| message | string | 是 | 用户发送的消息 |
| context | object | 否 | 上下文信息 |

**请求示例**:

```json
{
  "userId": 10001,
  "message": "我完成打卡啦"
}
```

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "reply": "太棒啦！你已经连续 5 天坚持了，继续保持！",
    "emotion": "happy",
    "suggestedActions": []
  },
  "message": "success"
}
```

### 5.3 智能提醒

**接口地址**: `POST /api/ai/reminder`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 否 | 用户ID |
| habits | array | 否 | 习惯列表 |

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "message": "小明，还有两个习惯没完成哦，加油！",
    "habits": [
      { "name": "阅读", "completed": false },
      { "name": "做家务", "completed": false }
    ],
    "suggestedTime": "20:00"
  },
  "message": "success"
}
```

### 5.4 获取 AI 建议

**接口地址**: `POST /api/ai/suggestion`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 否 | 用户ID |
| analysisType | string | 否 | 分析类型 |

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "suggestions": [
      {
        "title": "运动优化",
        "content": "运动习惯在周三、周五完成率较低，建议调整为周二、周四。",
        "type": "improvement"
      }
    ]
  },
  "message": "success"
}
```

### 5.5 生成成长报告

**接口地址**: `POST /api/ai/report`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 否 | 用户ID |
| month | number | 否 | 月份 (1-12)，默认当前月 |

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "report": {
      "month": 4,
      "year": 2026,
      "summary": "本月表现优秀！",
      "highlights": ["早睡坚持率提升25%", "累计获得320颗星星"],
      "suggestions": ["建议增加运动时长"]
    }
  },
  "message": "success"
}
```

### 5.6 获取聊天记录

**接口地址**: `GET /api/ai/history`

**Query 参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |

**响应示例**:

```json
{
  "code": 200,
  "data": [
    {
      "role": "user",
      "content": "我完成打卡啦",
      "timestamp": "2026-04-24T10:30:00.000Z"
    }
  ],
  "message": "success"
}
```

---

## 六、设置模块

### 6.1 更新设置

**接口地址**: `POST /api/settings`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |
| parentPassword | string | 否 | 家长密码 |
| habits | array | 否 | 习惯配置列表 |
| rewards | array | 否 | 奖励配置列表 |

**请求示例**:

```json
{
  "userId": 10001,
  "habits": [
    { "type": "early_sleep", "enabled": true, "targetTime": "21:00" }
  ]
}
```

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "success": true,
    "userId": 10001
  },
  "message": "设置已保存"
}
```

### 6.2 获取设置

**接口地址**: `GET /api/settings`

**Query 参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |

**响应示例**:

```json
{
  "code": 200,
  "data": {
    "userId": 10001,
    "habits": [
      {
        "id": 1,
        "type": "early_sleep",
        "name": "早睡",
        "icon": "🌙",
        "enabled": true,
        "targetTime": "21:00",
        "description": "21:00 前完成"
      }
    ],
    "rewards": [
      {
        "id": "reward_1",
        "name": "多看15分钟动画片",
        "icon": "📺",
        "starsRequired": 50,
        "enabled": true
      }
    ]
  },
  "message": "获取成功"
}
```

### 6.3 验证家长密码

**接口地址**: `POST /api/settings/verify-password`

**请求参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | number | 是 | 用户ID |
| password | string | 是 | 家长密码 |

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

---

## 七、成就模块

### 7.1 获取成就列表

**接口地址**: `GET /api/achievements`

**Query 参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | string | 否 | 用户ID（可选） |

**响应示例** (不带userId - 返回所有成就):

```json
{
  "code": 200,
  "data": [
    {
      "id": 1,
      "name": "初出茅庐",
      "description": "累计获得10颗星星",
      "icon": "🌟",
      "type": "basic",
      "condition_type": "total_stars",
      "condition_value": 10,
      "stars_reward": 5
    },
    {
      "id": 6,
      "name": "AI尝鲜者",
      "description": "首次使用AI功能",
      "icon": "🤖",
      "type": "ai",
      "condition_type": "ai_first_use",
      "condition_value": 1,
      "stars_reward": 15
    }
  ],
  "message": "获取成功"
}
```

**响应示例** (带userId - 返回成就及达成状态):

```json
{
  "code": 200,
  "data": [
    {
      "id": 1,
      "name": "初出茅庐",
      "description": "累计获得10颗星星",
      "icon": "🌟",
      "type": "basic",
      "condition_type": "total_stars",
      "condition_value": 10,
      "stars_reward": 5,
      "achieved": true,
      "achieved_at": "2026-04-20T10:30:00.000Z",
      "stars_earned": 5
    },
    {
      "id": 2,
      "name": "小有成就",
      "description": "累计获得50颗星星",
      "icon": "⭐",
      "type": "basic",
      "condition_type": "total_stars",
      "condition_value": 50,
      "stars_reward": 10,
      "achieved": false,
      "achieved_at": null,
      "stars_earned": 0
    }
  ],
  "message": "获取成功"
}
```

### 7.2 获取用户已解锁成就

**接口地址**: `GET /api/achievements/user`

**Query 参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | string | 是 | 用户ID |

**响应示例**:

```json
{
  "code": 200,
  "data": [
    {
      "id": 1,
      "achieved_at": "2026-04-20T10:30:00.000Z",
      "stars_earned": 5,
      "achievement": {
        "id": 1,
        "name": "初出茅庐",
        "description": "累计获得10颗星星",
        "icon": "🌟",
        "type": "basic",
        "condition_type": "total_stars",
        "condition_value": 10
      }
    }
  ],
  "message": "获取成功"
}
```

### 7.3 检查并更新用户成就

**接口地址**: `GET /api/achievements/check`

**说明**: 当用户完成某些操作（如打卡、获得星星等）后调用此接口，系统会自动检查并解锁达成的成就，同时发放奖励星星。

**Query 参数**:

| 参数 | 类型 | 必填 | 说明 |
|------|------|------|------|
| userId | string | 是 | 用户ID |

**响应示例** (有新成就解锁):

```json
{
  "code": 200,
  "data": {
    "newly_unlocked": [
      {
        "id": 2,
        "name": "小有成就",
        "icon": "⭐",
        "description": "累计获得50颗星星",
        "stars_earned": 10
      }
    ],
    "total_stars_earned": 10
  },
  "message": "新成就解锁！"
}
```

**响应示例** (无新成就):

```json
{
  "code": 200,
  "data": {
    "newly_unlocked": [],
    "total_stars_earned": 0
  },
  "message": "暂无新成就"
}
```

---

## 附录：习惯类型说明

| 类型 | 说明 | 基础星星数 |
|------|------|-----------|
| early_sleep | 早睡 | 3 |
| reading | 阅读 | 2 |
| exercise | 运动 | 3 |
| housework | 做家务 | 2 |

---

## 版本历史

| 版本 | 日期 | 说明 |
|------|------|------|
| V1.1 | 2026-04-24 | 初始版本 |