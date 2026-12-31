# 新天地V3 社区身份认证 — 需求与设计文档

> **最后更新**：2026-09-22
> **分支**：`feature/xtd-login-auth`

---

## 一、需求概述

新天地V3 社区身份认证模块，用于周边办公用户提交身份认证申请，后台审核通过后获得认证身份及相关权益。

### 核心流程

```
C端用户提交申请 → 后台审核（通过/驳回） → 认证身份 + 会员标签 + 消息通知
                     ↓ 解除认证
                取消认证身份 + 删会员标签 + 消息通知
```

### 认证状态流转

```
                  提交申请
   未认证(0) ──────────────→ 审核中(1)
                               │
                    ┌──────────┼──────────┐
                    │ 审核通过   │ 审核驳回  │
                    ↓          ↓          │
              已认证(2)    已驳回(3)      │
                    │                     │
                    │ 解除认证             │
                    └─────→ 已解除(4) ←───┘
                             (可重新提交)
```

| 状态值 | 状态名 | 说明 |
|--------|--------|------|
| 0 | 未认证 | 初始状态 |
| 1 | 审核中 | 已提交申请，等待审核 |
| 2 | 已认证 | 审核通过，拥有认证身份 |
| 3 | 已驳回 | 审核未通过，可重新提交 |
| 4 | 已解除 | 曾已认证后被后台解除，可重新提交 |

> **C端注意**：状态 4（已解除）对C端表现为 0（未认证），允许用户重新提交申请。

---

## 二、关键设计决策

### 1. 移除"认证类型"概念
- **旧设计**：3种认证类型（ruianOwner=瑞安业主, ruianOffice=瑞安办公, nearbyOffice=周边办公），每种独立审核
- **新设计**：只有一种认证，不再区分类型
- **遗留**：`AUTH_TYPE_TAG_MAP` / `AUTH_TYPE_TEXT_MAP` 仍保留用于审核通过时打会员标签

### 2. C端不传用户名和手机号
- **旧设计**：C端表单要求用户填写姓名、手机号
- **新设计**：C端不传 `UserName`/`Mobile`，后端从登录 Token 自动获取
- **实现**：`Xtd3IdentityAuthService.submit()` 调用 `getCurrUser(request, false)` 获取 `UserCModel`，填充 `userName`（`getUserName()`）和 `mobile`（`getMobile()`）

### 3. 字段命名统一为 UserName
- `RealName`（姓名）→ `UserName`（用户名），数据源是 `UserCModel.getUserName()`

### 4. 搜索改为单关键词 OR 联合查询
- **旧设计**：按姓名/手机号/公司分别搜索（AND）
- **新设计**：一个 `Keyword` 字段 OR 联合匹配 `UserName`/`Mobile`/`CompanyName`
- **实现**：MongoDB `orOperator` + `Pattern.compile(kw, CASE_INSENSITIVE)` 正则匹配

### 5. B端手机号脱敏
- 后端 `convertToItem()` 中 `maskMobile()` 返回 `138****5678` 格式
- 前端 `maskMobile()` 双重脱敏

### 6. 移除工号和备注字段
- `EmployeeNo`（工号）和 `Remark`（备注）从实体、DTO、前端全部移除

### 7. "已拒绝"改文案为"已驳回"
- 前端标签、下拉选项 + 后端 `STATUS_TEXT_MAP` 统一为"已驳回"

### 8. 写后读走主节点
- 审核/解除认证前读取记录使用 `findByIdFromPrimary()`，避免主从延迟读到旧状态
- 详见 [MongoDB 主从延迟规范](../db/mongodb-read-preference-guide.md)

---

## 三、数据模型

### Mongo 集合：Xtd3WhiteCollarAuth

| 字段 | 类型 | Mongo Field | 说明 |
|------|------|-------------|------|
| id | Long | `_id` | 主键 |
| userID | Long | `UserID` | 用户 ID |
| mallid | Long | `MallID` | 商场 ID |
| authType | String | `AuthType` | 认证类型（遗留，仍用于打标签） |
| userName | String | `UserName` | 用户名（从 Token 获取） |
| mobile | String | `Mobile` | 手机号（从 Token 获取） |
| companyName | String | `CompanyName` | 公司名称 |
| officeBuilding | String | `OfficeBuilding` | 办公楼宇 |
| cardImage | String | `CardImage` | 名片图片 URL |
| status | Integer | `Status` | 认证状态：0/1/2/3 |
| rejectReason | String | `RejectReason` | 驳回原因 |
| applyTime | DateTime | `ApplyTime` | 申请时间 |
| auditTime | DateTime | `AuditTime` | 审核时间 |
| createTime | DateTime | `CreateTime` | 创建时间 |
| updateTime | DateTime | `UpdateTime` | 更新时间 |
| isDel | Boolean | `IsDel` | 软删除 |

---

## 四、C端接口

**Controller**：`Xtd3IdentityAuthController`（mc-custom-host-api，端口 8082）
**基路径**：`/api/customv3`
**登录校验**：所有接口 `ON_DEMAND`（Token 链自动注入 `Header.Token` → `BaseController.initUserId()` → `LoginUtil.setUserId()`）

### 4.1 获取认证状态列表

- **URL**：`POST /Xtd3IdentityAuth/GetStatusList`
- **说明**：返回当前用户所有认证记录的最新状态

**请求**：

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID |

**响应**：`List<Xtd3AuthStatusResponse>`

```json
{
  "m": 1,
  "d": [
    {
      "authType": "nearbyOffice",
      "status": 2,
      "userName": "张三",
      "companyName": "XX公司",
      "officeBuilding": "A座",
      "cardImage": "https://...",
      "applyTime": "2026-09-01 10:00:00",
      "auditTime": "2026-09-02 14:00:00",
      "rejectReason": null
    }
  ]
}
```

### 4.2 获取认证状态

- **URL**：`POST /Xtd3IdentityAuth/GetStatus`

**请求**：

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID |
| AuthType | String | 是 | 认证类型 |

**响应**：`Xtd3AuthStatusResponse`（单个对象）

### 4.3 提交认证申请

- **URL**：`POST /Xtd3IdentityAuth/Submit`
- **说明**：每次提交插入新记录（保留历史）。已有审核中(1)或已认证(2)记录时阻止重复提交。`UserName`/`Mobile` 由后端从 Token 自动填充，C端不传。

**请求**：

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID |
| AuthType | String | 是 | 认证类型 |
| CompanyName | String | 否 | 公司名称 |
| OfficeBuilding | String | 否 | 办公楼宇 |
| CardImage | String | 否 | 名片图片 URL |

> **注意**：`UserName` 和 `Mobile` 不需要前端传，后端从 Token 获取

**响应**：`Xtd3AuthStatusResponse`（返回提交后的最新状态）

### 4.4 获取认证详情

- **URL**：`POST /Xtd3IdentityAuth/GetDetail`

**请求**：

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID |
| AuthType | String | 是 | 认证类型 |

**响应**：`Xtd3AuthStatusResponse`（返回该类型最新一条记录）

### 4.5 获取申请历史

- **URL**：`POST /Xtd3IdentityAuth/GetHistory`

**请求**：

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID |

**响应**：`List<Xtd3AuthStatusResponse>`（按时间倒序）

### Xtd3AuthStatusResponse 字段说明

| 字段 | 类型 | 说明 |
|------|------|------|
| authType | String | 认证类型 |
| status | Integer | 认证状态：0=未认证 1=审核中 2=已认证 3=已驳回 |
| userName | String | 用户名 |
| companyName | String | 公司名称 |
| officeBuilding | String | 办公楼宇 |
| cardImage | String | 名片图片 URL |
| rejectReason | String | 驳回原因（status=3 时有值） |
| applyTime | String | 申请时间 |
| auditTime | String | 审核时间 |

---

## 五、B端接口

**Controller**：`Xtd3IdentityAuthMpController`（mc-custom-host-mp，端口 8081）
**基路径**：`/api/customv3`
**权限点**：`XTD3AuthAudit`（测试 ID=6036，正式 ID=5431）

### 5.1 审核列表分页查询

- **URL**：`POST /Xtd3IdentityAuth/QueryPage`

**请求**：

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID |
| Status | Integer | 否 | 审核状态：1=审核中 2=已认证 3=已驳回 4=已解除 |
| Keyword | String | 否 | 搜索关键词（OR 联合匹配用户名/手机号/公司） |
| PageIndex | Integer | 是 | 页码，从 1 开始 |
| PageSize | Integer | 是 | 每页条数 |

**响应**：`Xtd3AuthQueryPageResponse`

```json
{
  "m": 1,
  "d": {
    "list": [
      {
        "id": 1001,
        "userId": 500001,
        "userName": "张三",
        "mobile": "138****5678",
        "companyName": "XX公司",
        "officeBuilding": "A座",
        "cardImage": "https://...",
        "status": 1,
        "statusText": "审核中",
        "rejectReason": null,
        "applyTime": "2026-09-01 10:00:00",
        "auditTime": null
      }
    ],
    "total": 1,
    "pageIndex": 1,
    "pageSize": 20
  }
}
```

> **注意**：`mobile` 字段已脱敏（`138****5678`），不含 `authType`/`authTypeText`/`employeeNo`/`remark`

### AuthItem 字段说明

| 字段 | 类型 | 说明 |
|------|------|------|
| id | Long | 认证记录 ID |
| userId | Long | 用户 ID |
| userName | String | 用户名 |
| mobile | String | 手机号（脱敏） |
| companyName | String | 公司名称 |
| officeBuilding | String | 办公楼宇 |
| cardImage | String | 名片图片 URL |
| status | Integer | 审核状态 |
| statusText | String | 状态文本 |
| rejectReason | String | 驳回原因 |
| applyTime | String | 申请时间 |
| auditTime | String | 审核时间 |

### 5.2 审核操作（通过/驳回）

- **URL**：`POST /Xtd3IdentityAuth/Audit`
- **说明**：
  - 审核通过 → 打会员标签（`BIClient.UserTag_Import`）+ 发消息通知
  - 审核驳回 → 发消息通知

**请求**：

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID |
| ID | Long | 是 | 认证记录 ID |
| Status | Integer | 是 | 审核结果：2=通过 3=驳回 |
| RejectReason | String | 否 | 驳回原因（Status=3 时必填） |

**响应**：`Boolean`

### 5.3 认证详情

- **URL**：`POST /Xtd3IdentityAuth/GetDetail`

**请求**：

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID |
| ID | Long | 是 | 认证记录 ID |

**响应**：`Xtd3AuthQueryPageResponse.AuthItem`

### 5.4 解除认证

- **URL**：`POST /Xtd3IdentityAuth/Revoke`
- **说明**：仅对已认证(status=2)记录操作。将状态改为已解除(4)，删除会员标签，发消息通知用户，写操作日志。

**请求**：

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID |
| ID | Long | 是 | 认证记录 ID |

**响应**：`Boolean`

### 5.5 操作日志查询

- **URL**：`POST /Xtd3IdentityAuth/QueryLog`
- **说明**：查询认证操作日志，可按认证记录 ID 筛选。日志记录C端提交、审核通过/驳回、解除认证等全流程操作，包含操作人信息。

**请求**：

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| MallID | Long | 是 | 商场 ID |
| AuthID | Long | 否 | 认证记录 ID，传则查指定记录的操作日志 |
| PageIndex | Integer | 是 | 页码，从 1 开始 |
| PageSize | Integer | 是 | 每页条数 |

**响应**：`Xtd3AuthLogQueryResponse`

```json
{
  "m": 1,
  "d": {
    "list": [
      {
        "id": 1,
        "authId": 1001,
        "userId": 500001,
        "userName": "张三",
        "mobile": "138****5678",
        "companyName": "XX公司",
        "authType": "nearbyOffice",
        "operationType": 1,
        "operationTypeText": "提交申请",
        "operatorType": 1,
        "operatorTypeText": "C端用户",
        "operatorId": 500001,
        "operatorName": "张三",
        "remark": null,
        "operationTime": "2026-09-01 10:00:00"
      }
    ],
    "total": 1,
    "pageIndex": 1,
    "pageSize": 20
  }
}
```

#### 操作类型说明

| 值 | 说明 | 操作人类型 |
|----|------|-----------|
| 1 | 提交申请 | C端用户 |
| 2 | 审核通过 | 后台管理员 |
| 3 | 审核驳回 | 后台管理员 |
| 4 | 解除认证 | 后台管理员 |

---

## 六、操作日志

### 日志集合：Xtd3AuthOperationLog

每次操作自动写入日志，不依赖人工触发：

| 场景 | 操作类型 | 操作人 | 记录内容 |
|------|---------|--------|---------|
| C端提交申请 | 1=提交申请 | C端用户（自动获取 Token 用户信息） | 用户ID、姓名、手机号、公司、认证类型 |
| MP审核通过 | 2=审核通过 | 后台管理员（自动获取登录用户） | 管理员ID、管理员名称 |
| MP审核驳回 | 3=审核驳回 | 后台管理员（自动获取登录用户） | 管理员ID、管理员名称、驳回原因 |
| MP解除认证 | 4=解除认证 | 后台管理员（自动获取登录用户） | 管理员ID、管理员名称 |

> 日志写入失败不影响主流程，仅记录 error 日志。

### 事件配置

| 场景 | Event 标签 | 参数 | 说明 |
|------|-----------|------|------|
| 审核通过 | `oneXtdAuthSuccess` | time, userName | 消息中心通知用户认证成功 |
| 审核驳回 | `oneXtdAuthReject` | time, userName, rejectReason | 消息中心通知用户认证被驳回 |
| 解除认证 | `oneXtdAuthRevoke` | time, userName | 消息中心通知用户认证已解除 |

### 消息中心事件配置

| 环境 | 商场 ID | moduleId | 事件 ID |
|------|---------|----------|---------|
| 测试 | 10232 | 41 | 406(成功) / 407(驳回) |
| 生产 | 13373 | 25 | 408(成功) / 409(驳回) |

> **注意**：测试和生产的 moduleId 不同！详见 [消息中心事件配置指南](../msg-center/message-center-event-guide.md)

### 会员标签

| 场景 | 操作 | 标签组 | 标签名 |
|------|------|--------|--------|
| 审核通过 | 打标签 (`UserTag_Import`) | 新天地V3 | 瑞安业主/瑞安办公/周边办公（按 authType） |
| 解除认证 | 删标签 (`UserTag_Delete`) | 新天地V3 | 同上 |

---

## 七、关键文件索引

### 后端

| 文件 | 说明 |
|------|------|
| `mc-custom-pojo/.../xtd3auth/Xtd3WhiteCollarAuth.java` | Mongo 实体（认证主表） |
| `mc-custom-pojo/.../xtd3auth/Xtd3AuthOperationLog.java` | Mongo 实体（操作日志） |
| `mc-custom-contract/.../xtd3auth/Xtd3AuthSubmitRequest.java` | C端提交请求 DTO |
| `mc-custom-contract/.../xtd3auth/Xtd3AuthStatusResponse.java` | C端状态响应 DTO |
| `mc-custom-core/.../Xtd3IdentityAuthService.java` | C端 Service（submit/getStatus/getStatusList/getDetail，submit时写日志） |
| `mc-custom-host-api/.../Xtd3IdentityAuthController.java` | C端 Controller |
| `mc-custom-mpcontract/.../xtd3auth/Xtd3AuthQueryPageRequest.java` | B端查询请求 DTO |
| `mc-custom-mpcontract/.../xtd3auth/Xtd3AuthQueryPageResponse.java` | B端查询响应 DTO |
| `mc-custom-mpcontract/.../xtd3auth/Xtd3AuthAuditRequest.java` | B端审核请求 DTO |
| `mc-custom-mpcontract/.../xtd3auth/Xtd3AuthRevokeRequest.java` | B端解除认证请求 DTO |
| `mc-custom-mpcontract/.../xtd3auth/Xtd3AuthLogQueryRequest.java` | B端日志查询请求 DTO |
| `mc-custom-mpcontract/.../xtd3auth/Xtd3AuthLogQueryResponse.java` | B端日志查询响应 DTO |
| `mc-custom-mpcore/.../Xtd3IdentityAuthMpService.java` | B端 Service（queryPage/audit/revoke/getDetail/queryLog） |
| `mc-custom-host-mp/.../Xtd3IdentityAuthMpController.java` | B端 Controller |

### 前端

| 文件 | 说明 |
|------|------|
| `mp.custom/src/views/custom/xtd/communityAuth/auditList.vue` | B端审核列表页 |
| `mp.custom/src/api/xtd3-auth-api.js` | B端 API 封装 |
| `Weapp.Custom/custom/新天地V3/views/communityAuth/` | C端小程序认证页 |
