# 新天地V3 社区身份认证 — 改动记录

## 分支
`feature/xtd-login-auth`

## 需求
1. C端 Submit 接口自动从登录 Token 获取用户手机号和用户名（C端不传这两个字段）
2. B端 QueryPage 返回时手机号脱敏（`138****5678`）
3. 移除"认证类型"概念（不再有 ruianOwner/ruianOffice/nearbyOffice 区分）
4. 搜索改为：一个关键词输入框，OR 联合匹配用户名/手机号/公司三个字段
5. 字段命名统一为 `UserName`（用户名），不叫 `RealName`（姓名）
6. B端移除工号（EmployeeNo）和备注（Remark）字段

---

## 改动文件清单

### 后端（mc-custom/source）

#### 1. Mongo 实体 — `mc-custom-pojo/.../xtd3auth/Xtd3WhiteCollarAuth.java`
- `RealName`/`realName` → `UserName`/`userName`（`@Field("UserName")`）
- 保留 `EmployeeNo`/`Remark` 字段（MongoDB 中存储，但 B端不返回）

#### 2. C端 Service — `mc-custom-core/.../Xtd3IdentityAuthService.java`
- `submit()` 方法：调用 `getCurrUser(request, false)` 根据登录 Token 查询用户信息，自动填充 `UserCModel.getUserName()` → `auth.setUserName()`、`UserCModel.getMobile()` → `auth.setMobile()`
- 新增 import: `com.jd.mallcoo.custom.core.client.user.dto.UserCModel`
- `getDetail`/`getStatus` 等返回 `response.setUserName(auth.getUserName())`

#### 3. C端 Request DTO — `mc-custom-contract/.../xtd3auth/Xtd3AuthSubmitRequest.java`
- `RealName`/`realName` → `UserName`/`userName`（`@JsonProperty("UserName")`）

#### 4. C端 Response DTO — `mc-custom-contract/.../xtd3auth/Xtd3AuthStatusResponse.java`
- `realName`/`getRealName` → `userName`/`getUserName`（`@JsonProperty("userName")`）

#### 5. B端 Request DTO — `mc-custom-mpcontract/.../xtd3auth/Xtd3AuthQueryPageRequest.java`
- 移除字段：`authType`、`realName`、`mobile`、`companyName`
- 保留字段：`Status`（审核状态）、`Keyword`（搜索关键词）

#### 6. B端 Response DTO — `mc-custom-mpcontract/.../xtd3auth/Xtd3AuthQueryPageResponse.java`
- `AuthItem` 移除字段：`authType`、`authTypeText`、`employeeNo`、`remark`
- `realName` → `userName`

#### 7. B端 Service — `mc-custom-mpcore/.../Xtd3IdentityAuthMpService.java`
- **queryPage()**：单个 `Keyword` 用 `orOperator` 对 `UserName` / `Mobile` / `CompanyName` 做 OR 联合模糊匹配
- **convertToItem()**：移除 `authType`/`authTypeText`/`employeeNo`/`remark` 赋值；`userName` 从 `auth.getUserName()` 获取；`mobile` 调用 `maskMobile()` 脱敏
- **新增 maskMobile()**：`前3位 + **** + 后4位`

### 前端（mp.custom）

#### 8. API 层 — `src/api/xtd3-auth-api.js`
- `queryAuthPage` 的 `.then()` 做响应字段映射：`d.data.list` → `d.data.data`、`d.data.total` → `d.data.totalCount`

#### 9. 视图 — `src/views/custom/xtd/communityAuth/auditList.vue`
- **搜索区**：单个"关键词"输入框（placeholder="姓名/手机号/公司"），绑定 `searchData.Keyword`
- **表格列**：移除"认证类型"列；姓名列绑定 `row.userName`
- **审核弹窗**：移除"认证类型"行；姓名绑定 `auditForm.userName`
- **详情弹窗**：移除"认证类型"行、移除"工号"行、移除"备注"行；姓名绑定 `detailData.userName`
- **searchData**：`{ Keyword, Status, MallID }`
- **maskMobile()**：前端手机号脱敏
- `cardImage` 用 `formatImgUrl()` 包裹
- 行内样式替换为 CSS 类

---

## 数据流

### C端提交
```
小程序 → Token(Header) → BaseController.initUserId() → LoginUtil.setUserId()
→ BaseUserIdRequest.setUserId() → getCurrUser(request) → UserCModel{userName, mobile}
→ Xtd3WhiteCollarAuth{UserName, Mobile} → MongoDB
```

### B端查询
```
后台 → QueryPage{Keyword, Status, MallID}
→ MongoTemplate: Criteria.where("MallID").is(mallID)
  .and("IsDel").ne(true)
  [.and("Status").is(status)]
  [.orOperator(UserName regex, Mobile regex, CompanyName regex)]
→ convertToItem: maskMobile(mobile) → 前端显示 138****5678
```

---

## 2026-09-22: 增加解除认证功能 + 消息通知对接

### 改动
1. **消息通知事件标签更新**
   - 审核通过：`oneXtdAuthSuccess`（参数: time, userName）
   - 审核驳回：`oneXtdAuthReject`（参数: time, userName, rejectReason）
   - 解除认证：`oneXtdAuthRevoke`（参数: time, userName）

2. **解除认证功能**（新增）
   - 后端 Service: `Xtd3IdentityAuthMpService.revoke()` — 仅对已认证(status=2)记录操作
     - 状态改为未认证(status=0)
     - 删除会员标签（`biClient.UserTag_Delete`）
     - 异步发消息通知用户
   - 后端 Request DTO: `Xtd3AuthRevokeRequest`（ID + MallID）
   - 后端 Controller: `POST /Xtd3IdentityAuth/Revoke`
   - 前端 API: `revokeAuth()`
   - 前端按钮: 已认证记录显示"解除认证"按钮，点击弹确认框

3. **文案调整**
   - "已拒绝" → "已驳回"（前端标签、下拉选项 + 后端 STATUS_TEXT_MAP）

4. **消息中心事件配置**
   - 测试环境(mallId=10232): moduleId=41, eventId=406(成功)/407(驳回)
   - 生产环境(mallId=13373): moduleId=25, eventId=408(成功)/409(驳回)
   - 注意: 测试和生产的 moduleId 不同！

5. **文档**
   - 新增 `mc-custom/docs/message-center-event-guide.md` — 消息中心事件配置指南
