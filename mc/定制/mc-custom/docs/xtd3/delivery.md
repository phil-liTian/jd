# 新天地V3 定制功能交付文档

> **功能分支**：`feature/xtd-login-auth`
> **交付日期**：2025-09
> **涉及仓库**：mc-custom（后端）、mp.custom（MP后台前端）、Weapp.Custom（小程序C端）

---

## 一、功能总览

| # | 功能模块                   | 后端  | MP后台前端  | 小程序C端   | 说明                                       |
| - | -------------------------- | ----- | ----------- | ----------- | ------------------------------------------ |
| 1 | 社区身份认证               | ✅    | ✅          | ✅          | 三种认证类型，闭环提交→审核→打标签→通知    |
| 2 | MP后台审核增强             | ✅    | ✅          | —           | 审核通过打标签+通知，驳回通知              |
| 3 | 消息中心&标签对接指南      | ✅    | —           | —           | Wiki 文档                                  |
| 4 | 服务管理改造               | ✅    | ✅          | ❌ 待开发   | 新建表，去掉关联Content模块，新增服务项    |

---

## 二、Git 分支信息

| 仓库                   | 分支                           | 最新Commit    | 说明                              |
| ---------------------- | ------------------------------ | ------------- | --------------------------------- |
| mc-custom              | `feature/xtd-login-auth`     | `6428bdf237` | 全部后端代码 + 设计文档           |
| mp.custom              | `feature/xtd-community-auth` | `fdb23156`   | MP审核页面+服务管理+积分兑换页面  |
| Weapp.Custom (Desktop) | `feature/xtd-login-auth`     | `b672ce628`  | C端认证页面；服务/积分页面待开发  |

---

## 三、功能一：社区身份认证

### 3.1 功能说明

C端用户提交三种社区身份认证（瑞安业主/瑞安办公/周边办公），MP后台审核，审核通过自动打会员标签并发消息通知。

### 3.2 C端页面

小程序路径（subpackage: `views/communityAuth`）：

| 页面     | C端URL                                                         | 页面文件                               | 说明                         |
| -------- | -------------------------------------------------------------- | -------------------------------------- | ---------------------------- |
| 认证主页 | `https://m.mallcoo.cn/a/custom/10232/communityAuth`          | `views/communityAuth/index/index`    | 展示3种认证类型卡片+当前状态 |
| 认证表单 | `https://m.mallcoo.cn/a/custom/10232/communityAuth/form`     | `views/communityAuth/form/index`     | 填写认证信息并提交           |
| 楼宇选择 | `https://m.mallcoo.cn/a/custom/10232/communityAuth/building` | `views/communityAuth/building/index` | 选择办公楼宇                 |
| 申请历史 | `https://m.mallcoo.cn/a/custom/10232/communityAuth/history`  | `views/communityAuth/history/index`  | 查看历史申请记录             |

> mallId=10232 为新天地商场ID

### 3.3 C端接口（5个）

> Controller: `Xtd3IdentityAuthController`
> 路径前缀: `/Xtd3IdentityAuth`
> Base URL: `api/customv3/Xtd3IdentityAuth`

| 接口                    | 说明                     | 请求参数                                                                   |
| ----------------------- | ------------------------ | -------------------------------------------------------------------------- |
| `POST /GetStatusList` | 获取所有认证类型状态列表 | BaseUserIdRequest（MallID, UserId）                                        |
| `POST /GetStatus`     | 获取单个认证类型状态     | AuthType（ruianOwner/ruianOffice/nearbyOffice）                            |
| `POST /Submit`        | 提交认证申请             | AuthType, CompanyName, OfficeBuilding, CardImage（UserName/Mobile由后端从Token获取） |
| `POST /GetDetail`     | 获取认证详情             | AuthType                                                                   |
| `POST /GetHistory`    | 获取申请历史列表         | BaseUserIdRequest                                                          |

**认证状态**：0=未认证 1=审核中 2=已认证 3=已驳回

**业务规则**：

- 每次提交插入新记录（保留历史）
- 同一用户同一认证类型，审核中(1)/已认证(2)不允许重复提交
- 被驳回(3)后可重新提交
- 解除认证后状态回退为未认证(0)，可重新提交

### 3.4 MP后台页面

| 页面         | MP后台URL                                                                            | 文件                                                 | 权限点        |
| ------------ | ------------------------------------------------------------------------------------ | ---------------------------------------------------- | ------------- |
| 认证审核列表 | `https://c.mp-t.mallcoo.cn:8084/a/custom/xtd/communityAuth/auditList?mallid=10232` | `src/views/custom/xtd/communityAuth/auditList.vue` | XTD3AuthAudit |

**页面功能**：

- 筛选条件：审核状态、关键词（OR联合匹配用户名/手机号/公司）
- 表格列：用户名、手机号(脱敏)、公司、楼宇、状态、申请时间、审核时间
- 审核操作弹窗：通过/驳回（驳回需填写原因）
- 解除认证：仅已认证记录可操作
- 详情弹窗：查看完整认证信息

### 3.5 MP后台接口（4个）

> Controller: `Xtd3IdentityAuthMpController`
> 权限点: `XTD3AuthAudit`

| 接口                                 | 说明                                         |
| ------------------------------------ | -------------------------------------------- |
| `POST /Xtd3IdentityAuth/QueryPage` | 审核列表分页查询（状态/关键词筛选）           |
| `POST /Xtd3IdentityAuth/Audit`     | 审核操作（通过/驳回）                         |
| `POST /Xtd3IdentityAuth/GetDetail` | 认证详情                                     |
| `POST /Xtd3IdentityAuth/Revoke`    | 解除认证（仅已认证可操作）                    |

### 3.6 审核增强逻辑

**审核通过**：

1. 更新记录状态为已认证(2)
2. 打会员标签 — `BIClient.UserTag_Import`
   - tagGroup=`新天地V3`
   - tagName = 瑞安业主 / 瑞安办公 / 周边办公（按认证类型）
3. 异步发送消息通知 — `MessageCenterClient.sendMessage`
   - Module=`custombusiness`
   - Event=`oneXtdAuthSuccess`
   - Parameters: time, userName

**审核驳回**：

1. 更新记录状态为已驳回(3)，记录驳回原因
2. 异步发送消息通知
   - Event=`oneXtdAuthReject`
   - Parameters: time, userName, rejectReason

**解除认证**：

1. 更新记录状态为未认证(0)
2. 删除会员标签 — `BIClient.UserTag_Delete`
3. 异步发送消息通知 — Event=`oneXtdAuthRevoke`

> 打标签和发消息失败仅记录日志，不影响审核主流程。

### 3.7 数据表

**MongoDB Collection: `Xtd3WhiteCollarAuth`**

| 字段           | 类型          | 说明                                          |
| -------------- | ------------- | --------------------------------------------- |
| _id            | long          | 主键自增                                      |
| MallID         | Long          | 商场ID                                        |
| UserID         | Long          | 用户ID                                        |
| AuthType       | String        | 认证类型（遗留字段，仍用于打标签）             |
| UserName       | String        | 用户名（从Token自动获取）                      |
| Mobile         | String        | 手机号（从Token自动获取）                      |
| CompanyName    | String        | 公司名称                                      |
| OfficeBuilding | String        | 办公楼宇                                      |
| CardImage      | String        | 名片图片URL                                   |
| Status         | Integer       | 0=未认证 1=审核中 2=已认证 3=已驳回           |
| RejectReason   | String        | 驳回原因                                      |
| ApplyTime      | LocalDateTime | 申请时间                                      |
| AuditTime      | LocalDateTime | 审核时间                                      |

---

## 四、功能二：身份认证页（登录开卡）

### 4.1 功能说明

新天地V3 小程序自定义登录/开卡页面，替代默认登录页。支持微信快捷登录、手机号登录、微信开卡、黑名单拦截。

### 4.2 C端页面

| 页面         | 小程序路径                   | 文件                            | 说明                     |
| ------------ | ---------------------------- | ------------------------------- | ------------------------ |
| 登录/开卡页  | `/pages/identity/identity` | `pages/identity/identity.js`  | 自定义登录页（替代默认） |
| 微信开卡逻辑 | -                            | `pages/identity/wxcard.js`    | 微信商圈开卡流程         |
| 黑名单拦截   | -                            | `pages/identity/blacklist.js` | 黑名单弹窗处理           |

**配置**（`config/ext.json`）：

```json
{
  "authPageRoute": "/pages/identity/identity",
  "identity": { "authGetUserInfo": true }
}
```

---

## 五、功能三：服务管理改造

### 5.1 功能说明

改造现有服务管理：新建服务分类表+服务项表，去掉关联已有Content模块的功能。服务项归属服务分类，支持富文本内容。

### 5.2 数据表（新建）

**`Xtd3ServiceCategory`** — 服务分类

| 字段         | 类型          | MongoDB Field | 说明                       |
| ------------ | ------------- | ------------- | -------------------------- |
| _id          | long          | `_id`         | 主键自增                   |
| MallID       | Long          | `MallID`      | 商场ID                     |
| CategoryName | String        | `CategoryName`| 分类名称（限10字）         |
| Image        | String        | `Image`       | 首页展示图 308×308        |
| IsTop        | Boolean       | `IsTop`       | 是否置顶（同商场最多一个） |
| TopImage     | String        | `TopImage`    | 置顶大图 652×200          |
| SortOrder    | long          | `SortOrder`   | 排序权重                   |
| BizStatus    | int           | `BizStatus`   | 1=启用 2=禁用              |
| IsDel        | Boolean       | `IsDel`       | 软删除                     |
| CreateTime   | LocalDateTime | `CreateTime`  | 创建时间                   |
| UpdateTime   | LocalDateTime | `UpdateTime`  | 更新时间                   |

**`Xtd3ServiceItem`** — 服务项

| 字段            | 类型          | MongoDB Field   | 说明               |
| --------------- | ------------- | --------------- | ------------------ |
| _id             | long          | `_id`           | 主键自增           |
| MallID          | Long          | `MallID`        | 商场ID             |
| CategoryId      | long          | `CategoryId`    | 所属分类ID         |
| ItemName        | String        | `ItemName`      | 服务名称（限10字） |
| ThumbnailImage  | String        | `ThumbnailImage`| 列表小图           |
| Description     | String        | `Description`   | 服务说明（限20字） |
| Content         | String        | `Content`       | 富文本内容         |
| SortOrder       | long          | `SortOrder`     | 排序权重           |
| BizStatus       | int           | `BizStatus`     | 1=启用 2=禁用      |
| IsDel           | Boolean       | `IsDel`         | 软删除             |
| CreateTime      | LocalDateTime | `CreateTime`    | 创建时间           |
| UpdateTime      | LocalDateTime | `UpdateTime`    | 更新时间           |

### 5.3 C端接口（2个）

> Controller: `Xtd3ServiceController`
> 路径前缀: `/Xtd3Service`
> Base URL: `api/customv3/Xtd3Service`

| 接口                      | 说明                               | 请求参数                        |
| ------------------------- | ---------------------------------- | ------------------------------- |
| `POST /GetCategoryList` | 查询启用的服务分类列表（带服务项） | BaseUserIdRequest               |
| `POST /GetItemDetail`   | 查询服务项详情（含富文本）         | ItemId                          |

**C端响应 DTO**：

`Xtd3ServiceCategoryListResponse`（分类列表项）：

| 字段         | 类型                        | 说明             |
| ------------ | --------------------------- | ---------------- |
| id           | long                        | 分类ID           |
| categoryName | String                      | 分类名称         |
| image        | String                      | 分类图           |
| isTop        | Boolean                     | 是否置顶         |
| topImage     | String                      | 置顶大图         |
| items        | List\<Xtd3ServiceItemDto\> | 该分类下服务项   |

`Xtd3ServiceItemDto`（服务项简要信息）：

| 字段            | 类型   | 说明     |
| --------------- | ------ | -------- |
| id              | long   | 服务项ID |
| itemName        | String | 服务名称 |
| thumbnailImage  | String | 列表小图 |
| description     | String | 服务说明 |

`Xtd3ServiceItemDetailResponse`（服务项详情）：

| 字段            | 类型   | 说明       |
| --------------- | ------ | ---------- |
| id              | long   | 服务项ID   |
| categoryId      | long   | 分类ID     |
| categoryName    | String | 分类名称   |
| itemName        | String | 服务名称   |
| thumbnailImage  | String | 列表小图   |
| description     | String | 服务说明   |
| content         | String | 富文本内容 |

### 5.4 MP后台接口（11个）

> Controller: `Xtd3ServiceMpController`
> 路径前缀: `/Xtd3Service`

| 接口                                       | 说明                             | 权限点            |
| ------------------------------------------ | -------------------------------- | ----------------- |
| `POST /Xtd3Service/GetCategoryList`      | 查询服务分类列表                 | XTD3ServiceView   |
| `POST /Xtd3Service/SaveCategory`         | 新建/编辑服务分类                | XTD3ServiceManage |
| `POST /Xtd3Service/DeleteCategory`       | 删除服务分类（校验是否有服务项） | XTD3ServiceManage |
| `POST /Xtd3Service/ChangeCategoryStatus` | 切换分类启用/禁用                | XTD3ServiceManage |
| `POST /Xtd3Service/ChangeCategoryTop`    | 切换分类置顶                     | XTD3ServiceManage |
| `POST /Xtd3Service/SortCategory`         | 拖拽排序分类                     | XTD3ServiceManage |
| `POST /Xtd3Service/GetItemList`          | 分页查询服务项列表               | XTD3ServiceView   |
| `POST /Xtd3Service/SaveItem`             | 新建/编辑服务项                  | XTD3ServiceManage |
| `POST /Xtd3Service/DeleteItem`           | 删除服务项                       | XTD3ServiceManage |
| `POST /Xtd3Service/ChangeItemStatus`     | 切换服务项启用/禁用              | XTD3ServiceManage |
| `POST /Xtd3Service/SortItem`             | 拖拽排序服务项                   | XTD3ServiceManage |

**MP请求/响应 DTO**：

`Xtd3ServiceCategoryRequest`（分类新建/编辑）：

| 字段         | 类型    | 说明           |
| ------------ | ------- | -------------- |
| id           | Long    | 编辑时传       |
| categoryName | String  | 分类名称       |
| image        | String  | 分类图         |
| isTop        | Boolean | 是否置顶       |
| topImage     | String  | 置顶大图       |

`Xtd3ServiceItemRequest`（服务项新建/编辑）：

| 字段            | 类型   | 说明     |
| --------------- | ------ | -------- |
| id              | Long   | 编辑时传 |
| categoryId      | Long   | 分类ID   |
| itemName        | String | 服务名称 |
| thumbnailImage  | String | 列表小图 |
| description     | String | 服务说明 |
| content         | String | 富文本   |

`Xtd3ServiceItemQueryRequest`（服务项分页查询）：

| 字段       | 类型   | 说明       |
| ---------- | ------ | ---------- |
| categoryId | Long   | 分类筛选   |
| keyword    | String | 关键字搜索 |

`Xtd3ServiceSortRequest`（排序）：`List<Long> ids`
`Xtd3ServiceStatusRequest`（状态切换）：`long id`

`Xtd3ServiceCategoryResponse`（分类列表项，含时间字段）
`Xtd3ServiceItemPageResponse`（服务项分页，含 categoryName、时间字段）

### 5.5 MP后台页面

| 页面         | MP后台URL                                                            | 文件                                              | 说明                              |
| ------------ | -------------------------------------------------------------------- | ------------------------------------------------- | --------------------------------- |
| 服务管理入口 | `https://c.mp-t.mallcoo.cn:8084/a/custom/xtd/service?mallid=10232` | `src/views/custom/xtd/service/index.vue`        | Tab切换「服务分类」和「服务项」   |
| 服务分类管理 | （同上Tab）                                                          | `src/views/custom/xtd/service/categoryConfig.vue` | 列表+新建/编辑弹窗+拖拽排序       |
| 服务项管理   | （同上Tab）                                                          | `src/views/custom/xtd/service/itemList.vue`     | 列表+按分类筛选+富文本编辑+排序   |

**MP前端 API 文件**：`src/api/xtd3-service-api.js`（11个函数）

---

## 六、权限点

所属分组：`新天地定制`（测试 groupId=3741，生产 groupId=3490）

| 权限点 Code              | 测试ID | 生产ID | 描述              | 状态      |
| ------------------------ | ------ | ------ | ----------------- | --------- |
| XTD3AuthAudit            | 6036   | 5431   | 社区身份认证-审核 | ✅ 已创建 |
| XTD3ServiceView          | 6037   | 5432   | 服务管理-列表查看 | ✅ 已创建 |
| XTD3ServiceManage        | 6038   | 5433   | 服务管理-增删改   | ✅ 已创建 |

> 权限平台地址：测试 `mp-t.mallcoo.cn`，生产 `mp.mallcoo.cn`

---

## 七、文件清单

### 7.1 后端 — mc-custom（feature/xtd-login-auth）

#### 社区身份认证

| 层         | 文件                                  | 说明                      |
| ---------- | ------------------------------------- | ------------------------- |
| pojo       | `Xtd3WhiteCollarAuth.java`          | 认证实体                  |
| contract   | `Xtd3AuthQueryRequest.java`         | C端查询请求               |
| contract   | `Xtd3AuthSubmitRequest.java`        | C端提交请求               |
| contract   | `Xtd3AuthStatusResponse.java`       | C端状态响应               |
| mpcontract | `Xtd3AuthQueryPageRequest.java`     | MP分页查询请求            |
| mpcontract | `Xtd3AuthAuditRequest.java`         | MP审核请求                |
| mpcontract | `Xtd3AuthGetDetailRequest.java`     | MP详情请求                |
| mpcontract | `Xtd3AuthQueryPageResponse.java`    | MP分页响应                |
| core       | `Xtd3IdentityAuthService.java`      | C端服务（5个方法）        |
| mpcore     | `Xtd3IdentityAuthMpService.java`    | MP服务（含打标签+发消息） |
| host-api   | `Xtd3IdentityAuthController.java`   | C端Controller（5个接口）  |
| host-mp    | `Xtd3IdentityAuthMpController.java` | MP Controller（4个接口）  |
| host-mp    | `PermissionList.java`               | 权限常量（修改）          |

#### 服务管理

| 层         | 文件                                                    | 说明                       |
| ---------- | ------------------------------------------------------- | -------------------------- |
| pojo       | `xtd3service/Xtd3ServiceCategory.java`                | 服务分类实体               |
| pojo       | `xtd3service/Xtd3ServiceItem.java`                    | 服务项实体                 |
| contract   | `xtd3service/Xtd3ServiceItemDetailRequest.java`       | C端服务项详情请求          |
| contract   | `xtd3service/Xtd3ServiceCategoryListResponse.java`    | C端分类列表响应            |
| contract   | `xtd3service/Xtd3ServiceItemDto.java`                 | C端服务项简要DTO           |
| contract   | `xtd3service/Xtd3ServiceItemDetailResponse.java`      | C端服务项详情响应          |
| mpcontract | `xtd3service/Xtd3ServiceCategoryRequest.java`         | MP分类请求                 |
| mpcontract | `xtd3service/Xtd3ServiceItemRequest.java`             | MP服务项请求               |
| mpcontract | `xtd3service/Xtd3ServiceItemQueryRequest.java`        | MP服务项分页请求           |
| mpcontract | `xtd3service/Xtd3ServiceStatusRequest.java`           | MP状态切换请求             |
| mpcontract | `xtd3service/Xtd3ServiceSortRequest.java`             | MP排序请求                 |
| mpcontract | `xtd3service/Xtd3ServiceCategoryResponse.java`        | MP分类响应                 |
| mpcontract | `xtd3service/Xtd3ServiceItemPageResponse.java`        | MP服务项分页响应           |
| core       | `Xtd3ServiceService.java`                             | C端服务管理Service         |
| mpcore     | `Xtd3ServiceMpService.java`                           | MP服务管理Service          |
| host-api   | `Xtd3ServiceController.java`                          | C端服务Controller（2接口） |
| host-mp    | `Xtd3ServiceMpController.java`                        | MP服务Controller（11接口） |

### 7.2 MP后台前端 — mp.custom（feature/xtd-community-auth）

| 文件                                                 | 说明                     |
| ---------------------------------------------------- | ------------------------ |
| `src/api/xtd3-auth-api.js`                         | 认证审核API（4函数：查询/审核/详情/解除）     |
| `src/api/xtd3-service-api.js`                      | 服务管理API（11函数）    |
| `src/views/custom/xtd/communityAuth/auditList.vue` | 审核列表页               |
| `src/views/custom/xtd/service/index.vue`           | 服务管理入口             |
| `src/views/custom/xtd/service/categoryConfig.vue`  | 服务分类管理             |
| `src/views/custom/xtd/service/category.vue`        | 服务分类独立页           |
| `src/router/modules/xtd.js`                        | 路由（含服务管理）       |

### 7.3 小程序C端 — Weapp.Custom（feature/xtd-login-auth）

#### 已完成

| 文件                                     | 说明                          |
| ---------------------------------------- | ----------------------------- |
| `views/communityAuth/api.js`           | 认证API（5个接口）            |
| `views/communityAuth/index/index.*`    | 认证主页（对接GetStatusList） |
| `views/communityAuth/form/index.*`     | 认证表单（对接Submit）        |
| `views/communityAuth/history/index.*`  | 申请历史（对接GetHistory）    |
| `views/communityAuth/auth.config.js`   | 认证类型配置                  |
| `views/communityAuth/building/index.*` | 楼宇选择页                    |
| `pages/identity/identity.*`            | 自定义登录/开卡页             |
| `pages/identity/wxcard.js`             | 微信开卡逻辑                  |
| `pages/identity/blacklist.js`          | 黑名单拦截                    |
| `config/ext.json`                      | 配置 authPageRoute            |
| `config/communityAuth.js`              | 认证页面路由配置              |
| `config/route.js`                      | 注册路由                      |

#### 待开发（服务C端页面）

| 文件                                      | 说明           |
| ----------------------------------------- | -------------- |
| `views/communityService/api.js`         | C端服务API     |
| `views/communityService/index/index.*`  | 服务分类列表页 |
| `views/communityService/detail/index.*` | 服务项详情页   |

### 7.4 文档

| 文件                                                | 说明                      |
| --------------------------------------------------- | ------------------------- |
| `docs/xtd3/delivery.md`                           | 本交付文档                |
| `docs/xtd3/design/identity-auth-design.md`        | 社区身份认证需求与设计   |
| `docs/xtd3/design/service-management-design.md`   | 服务管理需求与设计       |
| `docs/msg-center/message-center-and-tag-guide.md` | 消息中心&标签对接指南     |
| `docs/msg-center/message-center-event-guide.md`   | 消息中心事件配置指南     |
| `docs/xtd3/api/C端接口明细.md`                    | 会员权益C端接口明细       |
| `docs/xtd3/api/全量接口文档.md`                   | 全量接口文档              |
| `docs/xtd3/权益类型说明.md`                       | 权益类型说明              |

---

## 八、关键依赖接口

### 8.1 消息中心

| 配置                 | 测试环境                                 | 生产环境                               |
| -------------------- | ---------------------------------------- | -------------------------------------- |
| `msg2.service.url` | `http://msg2.dispatcher-t.mallcoo.cn/` | `http://msg2.dispatcher.mallcoo.cn/` |

**调用方式**：

```java
MessageCenterClient.sendMessage(SendMessageRequest)
// Module = "custombusiness"
// Event = "oneXtdAuthSuccess" / "oneXtdAuthReject" / "oneXtdAuthRevoke"
// MallId, Parameters(Map), UserAuth(UserId, UserType=1)
```

> ⚠️ 需在消息中心系统配置事件：`oneXtdAuthSuccess`、`oneXtdAuthReject`、`oneXtdAuthRevoke`，并关联短信模板。详见 [消息中心事件配置指南](../msg-center/message-center-event-guide.md)。

### 8.2 BI 标签

| 配置               | 测试环境                                 | 生产环境                               |
| ------------------ | ---------------------------------------- | -------------------------------------- |
| `bi.service.url` | `http://dataapi.service-t.mallcoo.cn/` | `http://dataapi.service.mallcoo.cn/` |

**调用方式**：

```java
BIClient.UserTag_Import(List<ChangetagModel>)
// MallId, UserId, TagGroup="新天地V3", TagName="瑞安业主"/"瑞安办公"/"周边办公"
```

### 8.3 用户中心积分（服务管理不涉及，留作参考）

| 客户端方法                                      | 用途     | 关键参数                                   |
| ----------------------------------------------- | -------- | ------------------------------------------ |
| `ClientUser.GetBonus(BonusGetRequest)`        | 查询积分 | mallID, userID → TotleBonus               |
| `ClientUser.ModifyVipBonus(BonusPostRequest)` | 加积分   | bonus=正数, bonusAction=2000, refID=幂等键 |

---

## 九、待完成事项

### 9.1 小程序C端（待开发）

- [ ] 服务管理C端页面（分类列表+详情）

### 9.2 配置 & 联调

- [ ] 消息中心配置事件：`oneXtdAuthSuccess`、`oneXtdAuthReject`、`oneXtdAuthRevoke`（测试已配置，生产待配置 Revoke）
- [ ] 连接VPN，本地启动服务测试
- [ ] 端到端联调：C端提交 → MP审核 → 验证标签+通知
