# PRD：投放渠道管理

## 1. 概述

### 1.1 背景

为支撑券投放业务的渠道配置需求，需要在 中台 系统中新增「投放渠道管理」功能模块，用于维护投放渠道的基础信息，支持渠道的新增、编辑、查询等操作。

### 1.2 目标

- 提供投放渠道的统一管理界面
- 支持渠道的新增和查询
- 区分标准渠道和定制渠道，定制渠道关联特定组织架构节点
- 复用 `UseChannel` 实体与表（原「核销渠道」表已扩展为通用「渠道」用途）

### 1.3 实现位置

| 层         | 文件                                                                                                                               |
| ---------- | ---------------------------------------------------------------------------------------------------------------------------------- |
| Entity     | `mc-cardvoucher-entity/.../basic/UseChannel.java`                                                                                  |
| Mapper     | `mc-cardvoucher-mp-repository/.../mapper/UseChannelMapper.java`                                                                    |
| Repository | `mc-cardvoucher-mp-repository/.../basic/UseChannelRepository.java`                                                                 |
| Service    | `mc-cardvoucher-mp-service/.../basic/UseChannelService.java`                                                                       |
| Controller | `mc-cardvoucher-mp-website/.../controller/ChannelController.java`                                                                  |
| 列表 DTO   | `mc-cardvoucher-contractmodel/.../mp/rule/UseChannelListRequest.java`、`UseChannelListResponse.java`、`UseChannelListItemDTO.java` |
| DDL        | `docs/ddl/coupon.sql` 的 `UseChannel` 表                                                                                           |

---

## 2. 功能说明

### 2.1 投放渠道列表页

#### 2.1.1 页面布局

- 顶部操作区：「+ 新增」按钮
- 查询区域：按渠道名称筛选
- 数据表格：展示渠道列表数据

#### 2.1.2 查询条件

| 字段     | 类型       | 说明     |
| -------- | ---------- | -------- |
| 渠道名称 | 文本输入框 | 模糊匹配 |

点击「查询」按钮触发列表数据刷新。

#### 2.1.3 列表字段

| 字段         | 说明                                                                 |
| ------------ | -------------------------------------------------------------------- |
| 编号         | 数据自增 ID                                                          |
| 渠道名称     | 渠道名称文本                                                         |
| 渠道类型     | 标准 / 定制                                                          |
| 组织架构节点 | 定制渠道展示节点 ID 列表（数字数组，如 `[1001,1002]`）；标准渠道为空 |
| 描述         | 渠道描述信息                                                         |
| 创建人       | 创建人名称                                                           |
| 创建时间     | 创建时间，格式 `yyyy-MM-dd HH:mm:ss`                                 |
| 最后修改人   | 最后一次修改的操作人                                                 |
| 最后修改时间 | 最后一次修改的时间，格式 `yyyy-MM-dd HH:mm:ss`                       |

#### 2.1.4 操作说明

- 列表仅展示数据，无额外操作列
- 通过「+ 新增」按钮跳转到新增页面

---

### 2.2 新增/编辑投放渠道页

#### 2.2.1 页面标题

- 新增：「新增 投放渠道」
- 编辑：「编辑 投放渠道」

#### 2.2.2 表单字段

| 字段       | 类型       | 必填 | 说明                                               |
| ---------- | ---------- | ---- | -------------------------------------------------- |
| 渠道名称   | 文本输入框 | 是   | 渠道的名称，全局唯一                               |
| 枚举对应值 | 数字输入框 | 是   | 枚举数字值，全局唯一                               |
| 类别       | 下拉选择   | 是   | 选项：标准(1)、定制(2)                             |
| 定制节点ID | 文本输入框 | 否   | 定制渠道时填写组织架构节点 ID，多个用英文 `,` 分隔 |
| 描述       | 文本输入框 | 否   | 渠道的描述信息                                     |

> ⚠️ 原「定制商场ID」字段已舍弃，改用「定制节点ID」对应实体的 `NodeIDList`。

#### 2.2.3 操作按钮

- **保存**：校验必填字段后提交表单，成功后返回列表页
- **返回**：取消操作，返回列表页

#### 2.2.4 业务规则

- 当「类别」选择「定制」时，「定制节点ID」字段需填写对应的组织架构节点 ID
- 当「类别」选择「标准」时，「定制节点ID」字段可不填
- 「渠道名称」在系统中需唯一，不可重复
- 「枚举对应值」在系统中需唯一，不可重复
- 编辑模式下不可修改 `id`、`createID`、`createName`、`createTime`，由后端保留原值

---

## 3. 接口设计

### 3.1 实际接口实现

Controller 路径前缀：`/Channel/`

| 接口                          | 方法 | 入参                                             | 说明                                                                       |
| ----------------------------- | ---- | ------------------------------------------------ | -------------------------------------------------------------------------- |
| `/Channel/UseChannelListView` | POST | `UseChannelListRequest`（JSON Body，含分页参数） | 列表分页查询，按 `name` 模糊匹配，返回 `BizResult<UseChannelListResponse>` |
| `/Channel/UseChannelEdit`     | GET  | `ucid`（0=新增，>0=编辑回显）                    | 新增/编辑页面数据                                                          |
| `/Channel/PostUseChannelEdit` | POST | `UseChannel`（JSON Body）                        | 新增/编辑提交（`id=0` 走新增，`id>0` 走编辑）                              |

### 3.2 入参示例

**列表查询** `POST /Channel/UseChannelListView`

```json
{
  "name": "标准",
  "pageIndex": 1,
  "pageSize": 10
}
```

**列表响应**

```json
{
  "bizCode": 1,
  "data": {
    "list": [
      {
        "id": 12,
        "name": "定制渠道-华东区",
        "channelEnumValue": 19,
        "channelType": 2,
        "nodeIDList": [1001, 1002, 1003],
        "desc": "修改描述",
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

**编辑回显** `GET /Channel/UseChannelEdit?ucid=12`

**新增提交** `POST /Channel/PostUseChannelEdit`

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

**编辑提交** `POST /Channel/PostUseChannelEdit`

```json
{
  "id": 12,
  "name": "定制渠道-华东区",
  "channelEnumValue": 19,
  "channelType": 2,
  "mallIDList": null,
  "nodeIDList": [1001, 1002, 1003],
  "desc": "修改描述"
}
```

### 3.3 校验与错误码

| 场景           | 返回                                              |
| -------------- | ------------------------------------------------- |
| 渠道名称重复   | `code=ParameterError`，`message="渠道名称重复"`   |
| 枚举对应值重复 | `code=ParameterError`，`message="枚举对应值重复"` |
| 解析数据失败   | `code=Failure`，`message="解析数据失败"`          |

### 3.4 鉴权

- 列表查询：`@CheckPermission(PermissionList.CV_PUT_IN_CHANNEL_LIST)`
- 新增/编辑：`@CheckPermission(PermissionList.CV_PUT_IN_CHANNEL_EDIT)`

---

## 4. 数据模型

对应数据库表 `UseChannel`（DDL 见 `docs/ddl/coupon.sql`）。

| 字段             | 类型         | 说明                                                                    |
| ---------------- | ------------ | ----------------------------------------------------------------------- |
| id               | BIGINT(AUTO) | 主键                                                                    |
| Name             | VARCHAR(255) | 渠道名称                                                                |
| ChannelEnumValue | INT          | 枚举对应值                                                              |
| ChannelType      | INT          | 渠道类型：1=Standard，2=Custom                                          |
| MallIDList       | JSON         | 商场ID集合（已废弃，保留兼容；新数据用 NodeIDList）                     |
| NodeIDList       | JSON         | 组织架构节点ID集合（Custom 类型时使用），元素为 Long，如 `[1001, 1002]` |
| Desc             | TEXT         | 描述                                                                    |
| CreateID         | BIGINT       | 创建人ID（后端补）                                                      |
| CreateName       | VARCHAR(255) | 创建人名称（后端补）                                                    |
| CreateTime       | DATETIME     | 创建时间（后端补）                                                      |
| UpdateID         | BIGINT       | 最后修改人ID（后端补）                                                  |
| UpdateName       | VARCHAR(255) | 最后修改人名称（后端补）                                                |
| UpdateTime       | DATETIME     | 最后修改时间（后端补）                                                  |

> ✅ 不含 `ChannelNo`（渠道编号）与 `State`（状态）字段。原 PRD 中的「编号」「启用/禁用」能力随这两个字段一并撤掉。

---

## 5. 非功能性需求

- 列表支持分页，默认每页 20 条（`pageSize` 未传时后端默认 20，`pageIndex` 未传时默认 1）
- 查询支持按渠道名称模糊搜索
- 操作需要相应权限控制

---

## 6. 与「券发放渠道管理」的区别

| 对比项     | 投放渠道管理（本模块）                           | 券发放渠道管理                            |
| ---------- | ------------------------------------------------ | ----------------------------------------- |
| 实体       | `UseChannel`（复用核销渠道表）                   | `PutInChannel`（独立表）                  |
| 查询条件   | 仅渠道名称                                       | 渠道编号、渠道名称、状态                  |
| 列表字段   | 编号、名称、类型、节点ID、描述、创建/修改人/时间 | 含渠道编号、最后修改人/时间、状态、操作列 |
| 状态管理   | 无状态流转                                       | 支持正常/冻结状态切换                     |
| 渠道编号   | 无                                               | 系统生成 `QD+yyyyMMdd+序号`               |
| 操作       | 新增、编辑、查询                                 | 新增、编辑、启用/禁用                     |
| Controller | `ChannelController` (`/Channel/`)                | `ChannelController` (`/Channel/`)         |
