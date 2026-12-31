# Gooze VBen API 接口文档

## 目录

- [认证接口](#认证接口)
- [素材管理](#素材管理)
- [API管理](#api管理)
- [字典管理](#字典管理)
- [菜单管理](#菜单管理)
- [日志管理](#日志管理)
- [角色管理](#角色管理)
- [用户管理](#用户管理)

---

## 认证接口

### 登录

- **URL**: `POST /system/auth/login`
- **分组**: Public
- **请求参数**:

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| username | string | 是 | 用户名 |
| password | string | 是 | 密码 |

- **响应参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 用户ID |
| password | string | 密码 |
| realName | string | 真实姓名 |
| roles | []string | 角色列表 |
| username | string | 用户名 |
| accessToken | string | 访问令牌 |

### 登出

- **URL**: `POST /system/auth/logout`
- **分组**: Public
- **请求参数**:

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| withCredentials | bool | 否 | 是否携带凭证 |

---

## 素材管理

### 添加素材

- **URL**: `POST /material/add`
- **分组**: Auth
- **请求参数**:

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| name | string | 是 | 素材名称 |
| resource | multipart.FileHeader | 是 | 资源文件 |
| description | string | 否 | 描述 |
| status | int64 | 是 | 状态 |
| type | string | 是 | 类型(image/audio/video) |

### 素材列表

- **URL**: `GET /material/list`
- **分组**: Auth
- **请求参数**:

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| page | int64 | 否 | 页码 |
| pageSize | int64 | 否 | 每页数量 |
| keyword | string | 否 | 关键词 |
| status | int64 | 否 | 状态 |
| type | string | 否 | 类型(image/audio/video) |

- **响应参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| total | int64 | 总数 |
| items | any | 列表项 |

### 素材详情:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 素材ID |
| name | string | 素材名称 |
| resource | string | 资源路径 |
| description | string | 描述 |
| status | int64 | 状态 |
| createTime | int64 | 创建时间 |

### 更新素材

- **URL**: `POST /material/update/:id`
- **分组**: Auth
- **请求参数**: 同添加素材

### 删除素材

- **URL**: `DELETE /material/delete/:id`
- **分组**: Auth
- **路径参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 素材ID |

---

## API管理

### 添加API

- **URL**: `POST /api/add`
- **分组**: Auth
- **请求参数**:

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| parentId | int64 | 否 | 父级ID |
| description | string | 否 | 描述 |
| method | string | 否 | 请求方法 |
| path | string | 否 | API路径 |

### API列表

- **URL**: `GET /api/list`
- **分组**: Auth
- **请求参数**:

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| page | int64 | 否 | 页码 |
| pageSize | int64 | 否 | 每页数量 |
| description | string | 否 | 描述 |
| path | string | 否 | 路径 |
| onlyParent | bool | 否 | 仅父级 |

- **响应参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| total | int64 | 总数 |
| items | []ApiInfoResp | 列表 |

### API详情:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | API ID |
| parentId | int64 | 父级ID |
| description | string | 描述 |
| method | string | 请求方法 |
| path | string | API路径 |
| createdAt | int64 | 创建时间 |
| children | []ApiInfoResp | 子级 |

### 更新API

- **URL**: `PUT /api/update/:id`
- **分组**: Auth
- **路径参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | API ID |

- **请求参数**: 同添加API

### 删除API

- **URL**: `DELETE /api/delete/:id`
- **分组**: Auth
- **路径参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | API ID |

---

## 字典管理

### 添加字典

- **URL**: `POST /dict/add`
- **分组**: Auth
- **请求参数**:

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| dictName | string | 否 | 字典名称 |
| dictType | string | 否 | 字典类型 |
| itemKey | string | 否 | 键 |
| itemValue | string | 否 | 值 |
| sort | int64 | 否 | 排序 |
| remark | string | 否 | 备注 |
| status | int64 | 否 | 状态 |

### 字典列表

- **URL**: `GET /dict/list`
- **分组**: Auth
- **请求参数**:

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| page | int64 | 否 | 页码 |
| pageSize | int64 | 否 | 每页数量 |
| dictName | string | 否 | 字典名称 |
| dictType | string | 否 | 字典类型 |
| status | int64 | 否 | 状态 |

- **响应参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| total | int64 | 总数 |
| items | []DictInfoResp | 列表 |

### 字典详情:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 字典ID |
| dictName | string | 字典名称 |
| dictType | string | 字典类型 |
| itemKey | string | 键 |
| itemValue | string | 值 |
| sort | int64 | 排序 |
| remark | string | 备注 |
| status | int64 | 状态 |
| createdAt | int64 | 创建时间 |

### 更新字典

- **URL**: `PUT /dict/update/:id`
- **分组**: Auth
- **路径参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 字典ID |

- **请求参数**: 同添加字典

### 删除字典

- **URL**: `DELETE /dict/delete/:id`
- **分组**: Auth
- **路径参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 字典ID |

---

## 菜单管理

### 获取路由

- **URL**: `GET /menu/router`
- **分组**: Auth
- **响应参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| total | int64 | 总数 |
| items | []RouterResp | 路由列表 |

#### RouterResp:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| meta | RouterMetaResp | 元信息 |
| name | string | 名称 |
| path | string | 路径 |
| component | string | 组件 |
| children | []RouterResp | 子路由 |

#### RouterMetaResp:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| icon | string | 图标 |
| sort | int64 | 排序 |
| title | string | 标题 |
| affixTab | bool | 固定标签 |

### 菜单树

- **URL**: `GET /menu/tree`
- **分组**: Auth
- **请求参数**:

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| page | int64 | 否 | 页码 |
| pageSize | int64 | 否 | 每页数量 |
| name | string | 否 | 名称 |
| status | int64 | 否 | 状态 |

### 添加菜单

- **URL**: `POST /menu/add`
- **分组**: Auth
- **请求参数**:

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| id | int64 | 否 | 菜单ID |
| status | int64 | 否 | 状态 |
| type | string | 否 | 类型 |
| path | string | 否 | 路径 |
| name | string | 否 | 名称 |
| routeName | string | 否 | 路由名称 |
| component | string | 否 | 组件 |
| meta | MenuMeta | 否 | 元信息 |
| parentId | int64 | 否 | 父级ID |
| children | []MenuInfo | 否 | 子菜单 |
| perm | string | 否 | 权限标识 |
| createdAt | int64 | 否 | 创建时间 |

#### MenuMeta:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| authority | []string | 权限 |
| affixTab | int64 | 固定标签 |
| hideChildrenInMenu | int64 | 隐藏子菜单 |
| hideInBreadcrumb | int64 | 隐藏面包屑 |
| hideInMenu | int64 | 隐藏菜单 |
| hideInTab | int64 | 隐藏标签 |
| icon | string | 图标 |
| keepAlive | int64 | 保活 |
| sort | int64 | 排序 |
| name | string | 名称 |

### 更新菜单

- **URL**: `PUT /menu/update/:id`
- **分组**: Auth
- **路径参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 菜单ID |

- **请求参数**: 同添加菜单

### 菜单详情

- **URL**: `GET /menu/info/:id`
- **分组**: Auth
- **路径参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 菜单ID |

### 删除菜单

- **URL**: `DELETE /menu/delete/:id`
- **分组**: Auth
- **路径参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 菜单ID |

---

## 日志管理

### 日志列表

- **URL**: `GET /record/list`
- **分组**: Auth
- **请求参数**:

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| page | int64 | 否 | 页码 |
| pageSize | int64 | 否 | 每页数量 |
| username | string | 否 | 用户名 |
| createTime | []string | 否 | 创建时间范围 |

- **响应参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| total | int64 | 总数 |
| items | []RecordInfoResp | 列表 |

#### RecordInfoResp:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 日志ID |
| username | string | 用户名 |
| userId | int64 | 用户ID |
| description | string | 描述 |
| method | string | 请求方法 |
| path | string | 请求路径 |
| statusCode | int64 | 状态码 |
| elapsed | string | 耗时 |
| msg | string | 消息 |
| request | string | 请求内容 |
| response | string | 响应内容 |
| platform | string | 平台 |
| ip | string | IP地址 |
| address | string | 地址 |
| createdAt | int64 | 创建时间 |

### 删除日志

- **URL**: `DELETE /record/delete/:id`
- **分组**: Auth
- **路径参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 日志ID |

---

## 角色管理

### 添加角色

- **URL**: `POST /role/add`
- **分组**: Auth
- **请求参数**:

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| name | string | 否 | 角色名称 |
| code | string | 否 | 角色代码 |
| sort | int64 | 否 | 排序 |
| remark | string | 否 | 备注 |
| status | int64 | 否 | 状态 |

### 角色列表

- **URL**: `GET /role/list`
- **分组**: Auth
- **请求参数**:

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| page | int64 | 否 | 页码 |
| pageSize | int64 | 否 | 每页数量 |
| name | string | 否 | 角色名称 |
| status | int64 | 否 | 状态 |

- **响应参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| total | int64 | 总数 |
| items | []RoleInfoResp | 列表 |

### 角色详情

- **URL**: `GET /role/info/:id`
- **分组**: Auth
- **路径参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 角色ID |

#### RoleInfoResp:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 角色ID |
| name | string | 角色名称 |
| code | string | 角色代码 |
| sort | int64 | 排序 |
| remark | string | 备注 |
| status | int64 | 状态 |
| createdAt | int64 | 创建时间 |
| authId | []int64 | 权限ID列表 |
| apiId | []int64 | API ID列表 |

### 更新角色

- **URL**: `PUT /role/update/:id`
- **分组**: Auth
- **路径参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 角色ID |

- **请求参数**: 同添加角色

### 分配角色权限

- **URL**: `PUT /role/assign/:id`
- **分组**: Auth
- **路径参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 角色ID |

- **请求参数**:

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| authId | []int64 | 是 | 权限ID列表 |
| apiId | []int64 | 是 | API ID列表 |

### 删除角色

- **URL**: `DELETE /role/delete/:id`
- **分组**: Auth
- **路径参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 角色ID |

---

## 用户管理

### 当前用户信息

- **URL**: `GET /user/info`
- **分组**: Auth
- **响应参数**:

#### UserInfoResp:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 用户ID |
| realName | string | 真实姓名 |
| roles | []string | 角色列表 |
| username | string | 用户名 |
| nickname | string | 用户昵称 |
| mobile | string | 手机号 |
| gender | int64 | 性别(1-男 2-女 0-保密) |
| email | string | 邮箱 |
| avatar | string | 头像 |
| status | int64 | 状态(1-禁用, 2-正常) |
| remark | string | 备注 |
| lastLoginTime | int64 | 最后登录时间 |
| lastLoginIp | string | 最后登录IP |
| roleId | int64 | 角色ID |
| roleName | string | 角色名称 |
| permissions | []string | 权限列表 |
| createdAt | int64 | 创建时间 |

### 添加用户

- **URL**: `POST /user/add`
- **分组**: Auth
- **请求参数**:

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| username | string | 是 | 用户名(2-16位) |
| password | string | 否 | 密码 |
| nickname | string | 是 | 昵称(2-16位) |
| status | int64 | 否 | 状态 |
| roleId | int64 | 是 | 角色ID |
| mobile | string | 否 | 手机号 |
| email | string | 否 | 邮箱 |
| remark | string | 否 | 备注 |

### 用户列表

- **URL**: `GET /user/list`
- **分组**: Auth
- **请求参数**:

| 参数名 | 类型 | 必填 | 说明 |
|--------|------|------|------|
| page | int64 | 否 | 页码 |
| pageSize | int64 | 否 | 每页数量 |
| username | string | 否 | 用户名 |
| status | int64 | 否 | 状态 |

- **响应参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| total | int64 | 总数 |
| items | []UserInfoResp | 列表 |

### 更新用户

- **URL**: `PUT /user/update/:id`
- **分组**: Auth
- **路径参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 用户ID |

- **请求参数**: 同添加用户

### 删除用户

- **URL**: `DELETE /user/delete/:id`
- **分组**: Auth
- **路径参数**:

| 参数名 | 类型 | 说明 |
|--------|------|------|
| id | int64 | 用户ID |

---

## 通用响应格式

### CommonListResp

```json
{
  "total": 100,
  "items": []
}
```

### 状态码说明

| 状态码 | 说明 |
|--------|------|
| 200 | 成功 |
| 400 | 请求参数错误 |
| 401 | 未授权 |
| 403 | 禁止访问 |
| 404 | 资源不存在 |
| 500 | 服务器内部错误 |

---

## 公共请求参数

### 分页参数

| 参数名 | 类型 | 说明 |
|--------|------|------|
| page | int64 | 页码，默认1 |
| pageSize | int64 | 每页数量，默认10 |

### 通用过滤参数

| 参数名 | 类型 | 说明 |
|--------|------|------|
| keyword | string | 关键词搜索 |
| status | int64 | 状态筛选 |