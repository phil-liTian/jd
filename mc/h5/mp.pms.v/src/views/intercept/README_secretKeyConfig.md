# 密钥管理后台页面使用说明

## 功能概述
密钥管理后台提供了对API密钥配置的管理功能，包括密钥的增删改查、状态管理等。

## 页面结构

### 1. 密钥配置列表页面 (`secretKeyConfigList.vue`)
- **路径**: `/a/pms2/intercept/secretKeyConfigList`
- **功能**:
  - 分页查询密钥配置列表
  - 支持多条件筛选（客户端类型、应用ID、客户端版本号、公钥）
  - 提供编辑和上下线操作
  - 二次确认弹窗确保操作安全

#### 筛选条件
- **客户端类型**: 字符串枚举（WX-微信小程序，ALI-支付宝小程序，DY-抖音小程序，H5，OTHER-其他）
- **应用ID**: 应用唯一标识
- **客户端版本号**: 如 v1.2.0
- **公钥**: 密钥对的公钥部分

#### 列表字段
- ID
- 客户端类型
- 应用ID
- 客户端版本号
- 公钥（鼠标悬停显示完整内容）
- 状态（正常/体验版/已删除）
- 更新时间
- 操作人
- 操作（查看/编辑、上线/下线）

### 2. 密钥配置编辑页面 (`secretKeyConfigEdit.vue`)
- **路径**: `/a/pms2/intercept/secretKeyConfigEdit?id={id}`
- **功能**:
  - 新增密钥配置
  - 编辑现有密钥配置
  - 自动生成公钥和私钥
  - 表单字段校验

#### 表单字段
- **客户端类型**: 必填，字符串枚举值（WX-微信小程序，ALI-支付宝小程序，DY-抖音小程序，H5，OTHER-其他）
- **应用ID**: 必填，应用唯一标识
- **客户端版本号**: 必填，如 v1.2.0
- **公钥**: 必填，可自动生成32位UUID
- **私钥**: 必填，可自动生成32位UUID
- **状态**: 必填（正常/体验版/已删除）
- **描述**: 可选，文本描述

#### 只读模式（查看模式）
当配置处于上线状态时：
- 列表页显示"查看"按钮而非"编辑"按钮
- 所有表单字段不可编辑
- 不显示"提交"按钮，只显示"返回"按钮
- 自动生成按钮不可用
- 页面标题显示为"密钥配置查看"

#### 自动生成密钥功能
- 点击"自动生成"按钮可生成32位GUID（标准UUID v4格式去掉连字符）
- 生成算法：使用标准UUID v4格式，移除所有'-'字符
- 公钥和私钥分别独立生成，确保安全性
- 只读模式下自动生成按钮不可用
- 示例：生成的GUID格式如 `a1b2c3d4e5f6...`（32位十六进制字符）

## API接口

### 1. 获取密钥配置列表分页
```typescript
// API: /api/liteappintercept/apifs/getListPage
import { getSecretKeyListPage } from '@/api/intercept/secretKeyConfig'
```

### 2. 获取密钥配置详情
```typescript
// API: /api/liteappintercept/apifs/getDetailById
import { getSecretKeyDetailById } from '@/api/intercept/secretKeyConfig'
```

### 3. 新增/更新密钥配置
```typescript
// API: /api/liteappintercept/apifs/addorupdate
import { addOrUpdateSecretKey } from '@/api/intercept/secretKeyConfig'
```

### 4. 密钥配置上线
```typescript
// API: /api/liteappintercept/apifs/online
import { onlineSecretKey } from '@/api/intercept/secretKeyConfig'
```

### 5. 密钥配置下线
```typescript
// API: /api/liteappintercept/apifs/offline
import { offlineSecretKey } from '@/api/intercept/secretKeyConfig'
```

## 路由配置

已在 `src/router/modules/intercept.ts` 中添加以下路由：
```typescript
{
  path: 'secretKeyConfigList',
  name: 'secretKeyConfigList',
  meta: {
    title: '密钥配置列表',
    siteId: 124,
    permisstion: ['secretKeyConfigList'],
  },
  component: () => import('@/views/intercept/secretKeyConfigList.vue'),
},
{
  path: 'secretKeyConfigEdit',
  name: 'secretKeyConfigEdit',
  meta: {
    title: '密钥配置编辑',
    siteId: 124,
    permisstion: ['secretKeyConfigEdit'],
  },
  component: () => import('@/views/intercept/secretKeyConfigEdit.vue'),
}
```

## 使用说明

### 查看密钥配置列表
1. 访问 `/a/pms2/intercept/secretKeyConfigList`
2. 使用筛选条件查询特定配置
3. 点击"查看"按钮查看配置详情（上线状态）
4. 点击"编辑"按钮修改配置（下线状态）
5. 点击"上线"/"下线"按钮切换状态（需要二次确认）

### 新增密钥配置
1. 在列表页面点击"新增"按钮
2. 填写必填字段
3. 可点击"自动生成"按钮生成公钥和私钥
4. 提交表单保存配置

### 编辑密钥配置
1. 在列表页面点击"编辑"按钮（仅下线状态显示）
2. 修改需要更新的字段（客户端类型和应用ID不可修改）
3. 提交表单保存更改

### 查看配置详情
1. 在列表页面点击"查看"按钮（仅上线状态显示）
2. 可以查看所有配置信息，但无法编辑
3. 只能点击"返回"按钮回到列表页

## 注意事项
## 数据类型说明

### 入参类型（请求参数）
- **getListPage接口**：
  - `clientType`: Integer类型（数字枚举：1-微信小程序，2-支付宝小程序，3-抖音小程序，4-H5，99-其他）
  - `appId`: String类型
  - `clientVer`: String类型
  - `secretKeyPub`: String类型
  - `pageIndex`: int类型（页码，从1开始）
  - `pageSize`: int类型（每页数据条数）

- **addorupdate接口**：
  - `id`: long类型（主键ID，新增时为0）
  - `clientType`: Integer类型（数字枚举：1-微信小程序，2-支付宝小程序，3-抖音小程序，4-H5，99-其他）
  - `appId`: String类型（必填）
  - `clientVer`: String类型（必填）
  - `secretKeyPub`: String类型（必填）
  - `secretKeyPri`: String类型（必填）

### 出参类型（响应数据）
- **clientType**: String类型（WX-微信小程序，ALI-支付宝小程序，DY-抖音小程序，H5，OTHER-其他）
- **online**: boolean类型（true：已上线，false：未上线）
- **其他字段**: 与入参对应的基本数据类型

## 状态管理说明
- **上线状态判断**：通过 `online` 字段控制，为 `true` 时表示已上线
- **上线操作**：调用 `/api/liteappintercept/apifs/online` 接口
- **下线操作**：调用 `/api/liteappintercept/apifs/offline` 接口
- **状态显示**：根据接口返回的状态值显示对应的状态标签
- **二次确认**：所有状态变更都需要用户二次确认，确保操作安全
- **编辑权限**：只有下线状态（`online: false`）的配置才能编辑

## 权限控制
- **编辑权限**：仅下线状态可编辑，上线状态只能查看
- **查看权限**：所有状态都可查看详情
- **上下线权限**：需要相应权限才能执行上下线操作
- **权限校验**：基于用户角色进行权限控制

## 注意事项
- 客户端类型和应用ID在编辑时不可修改，确保数据一致性
- 公钥和私钥必须为32位字符串，建议使用自动生成功能
- 状态变更需要二次确认，防止误操作
- 权限控制基于用户角色，确保只有授权用户才能操作
- 上下线操作使用独立的API接口，确保操作的原子性和安全性
- 上线状态的配置不允许编辑，只能查看，确保数据安全