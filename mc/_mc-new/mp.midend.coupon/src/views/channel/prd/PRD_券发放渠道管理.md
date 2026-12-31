# PRD：券发放渠道管理

## 1. 概述

### 1.1 背景

为支撑券发放业务的精细化管理，需要在 CRM 系统中新增「投放渠道管理」功能模块，用于维护券发放的渠道配置信息，支持渠道的新增、编辑、查询、启用/禁用等操作。

### 1.2 目标

- 提供统一的券发放渠道管理界面
- 支持渠道的全生命周期管理（创建、编辑、状态变更）
- 支持按条件筛选查询渠道列表

### 1.3 实现位置

| 层         | 文件                                                                                                                    |
| ---------- | ----------------------------------------------------------------------------------------------------------------------- |
| Entity     | `mc-cardvoucher-entity/src/main/java/com/jd/mallcoo/cardvoucher/entity/basic/PutInChannel.java`                         |
| Mapper     | `mc-cardvoucher-mp-repository/src/main/java/com/jd/mallcoo/cardvoucher/mp/repository/mapper/PutInChannelMapper.java`    |
| Repository | `mc-cardvoucher-mp-repository/src/main/java/com/jd/mallcoo/cardvoucher/mp/repository/basic/PutInChannelRepository.java` |
| Service    | `mc-cardvoucher-mp-service/src/main/java/com/jd/mallcoo/cardvoucher/mp/service/basic/PutInChannelService.java`          |
| Controller | `mc-cardvoucher-mp-website/src/main/java/com/jd/mallcoo/cardvoucher/mp/website/controller/ChannelController.java`       |
| DDL        | `docs/ddl/coupon.sql` 的 `PutInChannel` 表                                                                              |

> 与「投放渠道管理」（基于 `UseChannel` + `ChannelController`）同处一个 `ChannelController`，但走各自独立的实体与接口，互不影响，详见 `docs/PRD-投放渠道管理.md`。

---

## 2. 功能说明

### 2.1 渠道列表页

#### 2.1.1 页面布局

- 顶部操作区：「+ 新增」按钮
- 查询区域：支持按条件筛选
- 数据表格：展示渠道列表数据

#### 2.1.2 查询条件

| 字段     | 类型       | 说明                   |
| -------- | ---------- | ---------------------- |
| 渠道编号 | 文本输入框 | 模糊匹配               |
| 渠道名称 | 文本输入框 | 模糊匹配               |
| 状态     | 下拉选择   | 选项：全部、冻结、正常 |

点击「查询」按钮触发列表数据刷新。

#### 2.1.3 列表字段

| 字段         | 说明                                                    |
| ------------ | ------------------------------------------------------- |
| 编号         | 数据自增 ID                                             |
| 渠道编号     | 系统生成，格式：QD + 年月日 + 序号（如 QD202604290001） |
| 渠道名称     | 渠道名称文本                                            |
| 渠道类型     | 标准 / 定制                                             |
| 组织架构节点 | 定制渠道展示节点 ID 列表；标准渠道为空                  |
| 描述         | 渠道描述信息                                            |
| 最后修改人   | 最后一次修改的操作人                                    |
| 最后修改时间 | 最后一次修改的时间，格式 `yyyy-MM-dd HH:mm:ss`          |
| 状态         | 正常 / 冻结                                             |
| 操作         | 编辑、启用/禁用                                         |

> 原「对应商场ID」字段已舍弃，改用「组织架构节点」对应实体的 `NodeIDList`。

#### 2.1.4 操作说明

| 操作 | 说明                                 |
| ---- | ------------------------------------ |
| 编辑 | 跳转到编辑页面，修改渠道信息         |
| 禁用 | 将状态为「正常」的渠道变更为「冻结」 |
| 启用 | 将状态为「冻结」的渠道变更为「正常」 |

---

### 2.2 新增/编辑渠道页

#### 2.2.1 页面标题

- 所属模块标题：「投放渠道」

#### 2.2.2 表单字段

| 字段       | 类型       | 必填 | 说明                                               |
| ---------- | ---------- | ---- | -------------------------------------------------- |
| 渠道名称   | 文本输入框 | 是   | 渠道的名称，全局唯一                               |
| 枚举对应值 | 数字输入框 | 是   | 枚举数字值，如：18；全局唯一                       |
| 类别       | 下拉选择   | 是   | 选项：标准(1)、定制(2)                             |
| 定制节点ID | 文本输入框 | 否   | 定制渠道时填写组织架构节点 ID，多个用英文 `,` 分隔 |
| 描述       | 文本输入框 | 否   | 渠道的描述信息                                     |

> 原「定制商场ID」字段已舍弃，改用「定制节点ID」对应实体的 `NodeIDList`。

#### 2.2.3 操作按钮

- **保存**：校验必填字段后提交表单，成功后返回列表页
- **返回**：取消操作，返回列表页

#### 2.2.4 业务规则

- 当「类别」选择「定制」时，「定制节点ID」字段需填写对应的组织架构节点 ID
- 当「类别」选择「标准」时，「定制节点ID」字段可不填
- 「渠道名称」在系统中需唯一，不可重复
- 「枚举对应值」在系统中需唯一，不可重复
- 渠道编号由系统自动生成（`QD + yyyyMMdd + 序号`），前端不可编辑
- 新建后状态默认为「正常」
- 编辑模式下不可修改 `id`、`createID`、`createName`、`createTime`，由后端保留原值

---

## 3. 状态流转

```
正常 <——> 冻结
```

- 正常 → 冻结：点击「禁用」操作
- 冻结 → 正常：点击「启用」操作

---

## 4. 接口文档

### 4.1 接口列表

Controller 路径前缀：`/Channel/`

| 接口                            | 方法 | 鉴权                     | 说明                                                     |
| ------------------------------- | ---- | ------------------------ | -------------------------------------------------------- |
| `/Channel/PutInChannelListView` | POST | `CV_PUT_IN_CHANNEL_LIST` | 列表分页查询，返回 `BizResult<PutInChannelListResponse>` |
| `/Channel/PutInChannelEdit`     | GET  | `CV_PUT_IN_CHANNEL_EDIT` | 新增/编辑页面数据                                        |
| `/Channel/PostPutInChannelEdit` | POST | `CV_PUT_IN_CHANNEL_EDIT` | 新增/编辑提交                                            |
| `/Channel/PutInChannelDisable`  | POST | `CV_PUT_IN_CHANNEL_EDIT` | 启用/禁用渠道                                            |

### 4.2 通用响应结构

所有接口统一返回 `Result<T>`（`com.jd.mallcoo.cardvoucher.contract.dto.Result`）：

| 字段      | 类型   | 说明                         |
| --------- | ------ | ---------------------------- |
| `code`    | int    | 返回代码，见 §5.3            |
| `message` | string | 返回描述                     |
| `data`    | object | 返回数据（泛型 T）           |
| `count`   | long   | 当前条件下数据数量（分页用） |

成功响应示例：

```json
{ "code": 1, "message": "成功", "data": null, "count": null }
```

失败响应示例：

```json
{ "code": 3, "message": "渠道名称重复", "data": null, "count": null }
```

---

### 4.3 `PutInChannelListView` 列表分页查询

- **方法**：`POST /Channel/PutInChannelListView`
- **鉴权**：`CV_PUT_IN_CHANNEL_LIST`
- **入参**：`PutInChannelListRequest`（JSON Body，含分页参数）

#### 请求参数（Body 字段）

| 参数        | 类型   | 必填 | 默认 | 说明                            |
| ----------- | ------ | ---- | ---- | ------------------------------- |
| `channelNo` | string | 否   | -    | 渠道编号，精确匹配              |
| `name`      | string | 否   | -    | 渠道名称，精确匹配              |
| `state`     | int    | 否   | -    | 状态，精确匹配（见 §5.2 State） |
| `pageIndex` | int    | 否   | 1    | 当前页码                        |
| `pageSize`  | int    | 否   | 20   | 每页数量                        |

> 旧版 GET + Query 参数已废弃，分页参数与查询条件统一并入 Body。

#### 请求示例

```json
{
  "channelNo": "QD20260731001",
  "name": "标准",
  "state": 3,
  "pageIndex": 1,
  "pageSize": 10
}
```

#### 响应数据 `data` 结构

```json
{
  "bizCode": 1,
  "data": {
    "list": [
      {
        "id": 12,
        "channelNo": "QD20260731001",
        "name": "标准渠道-官网",
        "channelEnumValue": 18,
        "channelType": 1,
        "nodeIDList": null,
        "desc": "标准业务渠道",
        "state": 3,
        "createName": "张三",
        "createTime": "2026-07-31 10:00:00",
        "updateName": "李四",
        "updateTime": "2026-07-31 14:30:00"
      }
    ],
    "total": 1
  }
}
```

---

### 4.4 `PutInChannelEdit` 新增/编辑页面数据

- **方法**：`GET /Channel/PutInChannelEdit`
- **鉴权**：`CV_PUT_IN_CHANNEL_EDIT`

#### 请求参数（Query）

| 参数    | 类型 | 必填 | 说明                |
| ------- | ---- | ---- | ------------------- |
| `picid` | long | 是   | 0=新增，>0=编辑回显 |

#### 响应数据 `data` 结构

```json
{
  "code": 1,
  "message": "成功",
  "data": {
    "Title": "新增",
    "picModel": null
  },
  "count": null
}
```

`picid > 0` 时：

```json
{
  "data": {
    "Title": "编辑",
    "picModel": {/* PutInChannel 实体，见 §6 */}
  }
}
```

---

### 4.5 `PostPutInChannelEdit` 新增/编辑提交

- **方法**：`POST /Channel/PostPutInChannelEdit`
- **鉴权**：`CV_PUT_IN_CHANNEL_EDIT`
- **Content-Type**：`application/json`

#### 请求体 `PutInChannel`（JSON Body）

| 字段                                 | 类型     | 必填 | 新增时   | 编辑时 | 说明                                                |
| ------------------------------------ | -------- | ---- | -------- | ------ | --------------------------------------------------- |
| `id`                                 | long     | 是   | `0`      | `>0`   | 主键；0 走新增，>0 走编辑                           |
| `channelNo`                          | string   | 否   | 不传     | 原值   | 渠道编号（新增由后端生成）                          |
| `name`                               | string   | 是   | 必填     | 必填   | 渠道名称，全局唯一                                  |
| `channelEnumValue`                   | int      | 是   | 必填     | 必填   | 枚举对应值，全局唯一                                |
| `channelType`                        | int      | 是   | 必填     | 必填   | 渠道类型（见 §5.1 ChannelType）                     |
| `mallIDList`                         | long[]   | 否   | -        | -      | 商场ID列表（已废弃，保留兼容）                      |
| `nodeIDList`                         | object[] | 否   | -        | -      | 组织架构节点列表（Custom 时使用），元素 `{name,id}` |
| `desc`                               | string   | 否   | -        | -      | 描述                                                |
| `state`                              | int      | 否   | 后端置 3 | 原值   | 状态（见 §5.2 State）                               |
| `createID`/`createName`/`createTime` | -        | -    | 后端补   | 原值   | 创建审计字段（前端不传）                            |
| `updateID`/`updateName`/`updateTime` | -        | -    | 后端补   | 后端补 | 修改审计字段（前端不传）                            |

#### 请求示例

新增：

```json
{
  "id": 0,
  "name": "标准渠道-官网",
  "channelEnumValue": 18,
  "channelType": 1,
  "mallIDList": null,
  "nodeIDList": null,
  "desc": "标准业务渠道"
}
```

编辑：

```json
{
  "id": 12,
  "channelNo": "QD202604290001",
  "name": "定制渠道-华东区",
  "channelEnumValue": 19,
  "channelType": 2,
  "mallIDList": null,
  "nodeIDList": [
    { "name": "华东区", "id": 1001 },
    { "name": "华南区", "id": 1002 },
    { "name": "华北区", "id": 1003 }
  ],
  "desc": "修改描述",
  "state": 3
}
```

#### 响应

```json
{ "code": 1, "message": "成功", "data": null, "count": null }
```

#### 校验与错误码

| 场景           | code | message          |
| -------------- | ---- | ---------------- |
| 渠道名称重复   | 3    | `渠道名称重复`   |
| 枚举对应值重复 | 3    | `枚举对应值重复` |
| 异常           | 2    | `解析数据失败`   |

---

### 4.6 `PutInChannelDisable` 启用/禁用渠道

- **方法**：`POST /Channel/PutInChannelDisable`
- **鉴权**：`CV_PUT_IN_CHANNEL_EDIT`

#### 请求参数（Query / Form）

| 参数    | 类型 | 必填 | 说明                                  |
| ------- | ---- | ---- | ------------------------------------- |
| `picid` | long | 是   | 投放渠道ID，必须 > 0                  |
| `state` | int  | 是   | 目标状态，仅支持 2/3（见 §5.2 State） |

> 调用示例：`POST /Channel/PutInChannelDisable?picid=123&state=2`（禁用）

#### 响应

```json
{ "code": 1, "message": "成功", "data": null, "count": null }
```

#### 校验与错误码

| 场景         | code | message                                                  |
| ------------ | ---- | -------------------------------------------------------- |
| `state` 非法 | 3    | `state 取值非法，仅支持 2=禁用(Freezed)、3=启用(Normal)` |
| `picid<=0`   | 3    | （ParameterError 默认 desc）                             |

#### 业务约定

- 启用/禁用走 `3` ↔ `2` 流转，**不要传 `1`**（Deleted 删除无恢复入口）
- 接口仅修改 `state` + `updateID`/`updateName`/`updateTime`，不动其他字段

---

## 5. 字段枚举说明

### 5.1 ChannelType 渠道类型

枚举类：`com.jd.mallcoo.cardvoucher.enums.Basic.ChannelType`

| 枚举值     | code | 含义             | 说明                                                    |
| ---------- | ---- | ---------------- | ------------------------------------------------------- |
| `None`     | 0    | 无意义           | 占位用，防止序列化报错                                  |
| `Standard` | 1    | 标准（标准业务） | 全商场可见                                              |
| `Custom`   | 2    | 定制（定制业务） | 仅 `NodeIDList` 命中的商场可见（兼容历史 `MallIDList`） |

### 5.2 State 状态

枚举类：`com.jd.mallcoo.cardvoucher.enums.State`

| 枚举值    | code | 含义 | 业务动作                                               |
| --------- | ---- | ---- | ------------------------------------------------------ |
| `None`    | 0    | 占位 | 无意义，不参与流转                                     |
| `Deleted` | 1    | 删除 | 逻辑删除（无恢复入口，`PutInChannelDisable` 接口禁传） |
| `Freezed` | 2    | 冻结 | 禁用（暂停使用，可再启用）                             |
| `Normal`  | 3    | 正常 | 启用 / 新增默认状态                                    |

### 5.3 Client.Code 接口返回码

枚举类：`com.jd.mallcoo.cardvoucher.enums.Client.Code`

本模块涉及的返回码：

| 枚举值           | code | 含义     | 触发场景                                      |
| ---------------- | ---- | -------- | --------------------------------------------- |
| `Success`        | 1    | 成功     | 操作成功                                      |
| `Failure`        | 2    | 失败     | `PostPutInChannelEdit` 异常（"解析数据失败"） |
| `ParameterError` | 3    | 参数错误 | 参数非法/重名/枚举重复/state 非法等           |

完整枚举见 `mc-cardvoucher-enum/src/main/java/com/jd/mallcoo/cardvoucher/enums/Client/Code.java`。

### 5.4 渠道编号生成规则

方法：`CouponBusiness.getPutInChannelRuleNo(String maxRuleNo)`

- 格式：`QD` + `yyyyMMdd` + 4 位序号（从 `0001` 开始）
- 同日新增：序号 = 当前最大序号 + 1
- 跨日新增：序号重置为 `0001`
- 示例：`QD202604290001`、`QD202604290002`

---

## 6. 数据模型

对应数据库表 `PutInChannel`（DDL 见 `docs/ddl/coupon.sql`）。

| 字段               | 类型         | 可空 | 默认 | 说明                                                    |
| ------------------ | ------------ | ---- | ---- | ------------------------------------------------------- |
| `id`               | BIGINT(AUTO) | 否   | -    | 主键                                                    |
| `ChannelNo`        | VARCHAR(64)  | 是   | NULL | 渠道编号（系统生成，`QD + yyyyMMdd + 序号`）            |
| `Name`             | VARCHAR(255) | 是   | NULL | 渠道名称                                                |
| `ChannelEnumValue` | INT          | 否   | 0    | 枚举对应值                                              |
| `ChannelType`      | INT          | 否   | 0    | 渠道类型：1=Standard，2=Custom（见 §5.1）               |
| `MallIDList`       | JSON         | 是   | NULL | 商场ID集合（已废弃，保留兼容；新数据用 NodeIDList）     |
| `NodeIDList`       | JSON         | 是   | NULL | 组织架构节点列表（Custom 类型时使用），元素 `{name,id}` |
| `Desc`             | TEXT         | 是   | NULL | 描述（MySQL 保留字，SQL 中需用反引号 `` `Desc` ``）     |
| `CreateID`         | BIGINT       | 否   | 0    | 创建人ID（后端补）                                      |
| `CreateName`       | VARCHAR(255) | 是   | NULL | 创建人名称（后端补）                                    |
| `CreateTime`       | DATETIME     | 是   | NULL | 创建时间（后端补）                                      |
| `UpdateID`         | BIGINT       | 否   | 0    | 最后修改人ID（后端补）                                  |
| `UpdateName`       | VARCHAR(255) | 是   | NULL | 最后修改人名称（后端补）                                |
| `UpdateTime`       | DATETIME     | 是   | NULL | 最后修改时间（后端补）                                  |
| `State`            | INT          | 否   | 0    | 状态：1=Deleted，2=Freezed，3=Normal（见 §5.2）         |

---

## 7. 非功能性需求

- 列表支持分页，默认每页 20 条（`pageSize` 未传时后端默认 20，`pageIndex` 未传时默认 1）
- 操作需要相应权限控制
- 状态变更操作需二次确认弹窗

---

## 8. 页面原型说明

- **列表页**：顶部新增按钮 + 查询表单 + 数据表格，操作列包含编辑和启用/禁用
- **新增/编辑页**：表单页面，包含渠道基本信息字段，底部保存和返回按钮

---

## 9. 与「投放渠道管理」的区别

| 对比项     | 券发放渠道管理（本模块）                  | 投放渠道管理                                     |
| ---------- | ----------------------------------------- | ------------------------------------------------ |
| 实体       | `PutInChannel`（独立表）                  | `UseChannel`（复用核销渠道表）                   |
| 查询条件   | 渠道编号、渠道名称、状态                  | 仅渠道名称                                       |
| 列表字段   | 含渠道编号、最后修改人/时间、状态、操作列 | 编号、名称、类型、节点ID、描述、创建/修改人/时间 |
| 状态管理   | 支持正常/冻结状态切换                     | 无状态流转                                       |
| 渠道编号   | 系统生成 `QD+yyyyMMdd+序号`               | 无                                               |
| 操作       | 新增、编辑、启用/禁用                     | 新增、编辑、查询                                 |
| Controller | `ChannelController` (`/Channel/`)         | `ChannelController` (`/Channel/`)                |
| PRD 文档   | `docs/PRD_券发放渠道管理.md`（本文档）    | `docs/PRD-投放渠道管理.md`                       |
