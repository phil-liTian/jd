# API 接口集成规范

## 触发条件

当需要为后台管理系统添加新的 API 接口定义时使用，包括：
- 新增 API 文件
- 添加接口方法
- 对接后端 MPAPI 接口

## 文件位置

```
src/api/custom/{商场缩写}/{功能模块}.js
```

示例：`src/api/custom/gh/pet.js`

## 接口定义模板

```javascript
import request from '@/utils/request'

/**
 * 查询列表
 * @param {Object} data - { keyword, pageIndex, pageSize }
 */
export function queryList(data) {
  return request({
    url: '/{缩写}/QueryList',
    method: 'post',
    data
  })
}

/**
 * 获取详情
 * @param {Object} data - { id }
 */
export function getDetail(data) {
  return request({
    url: '/{缩写}/GetDetail',
    method: 'post',
    data
  })
}

/**
 * 保存（新增/编辑）
 * @param {Object} data - 实体数据
 */
export function saveItem(data) {
  return request({
    url: '/{缩写}/SaveItem',
    method: 'post',
    data
  })
}

/**
 * 删除
 * @param {Object} data - { id }
 */
export function deleteItem(data) {
  return request({
    url: '/{缩写}/DeleteItem',
    method: 'post',
    data
  })
}
```

## 规范要求

### 请求方式
- **统一使用 POST 方法**（即使是查询接口）
- 使用 `@/utils/request` 封装的 axios 实例

### URL 格式
- 格式：`/{项目缩写}/{Pascal方法名}`
- 与后端 mc-custom 的 MPAPI Controller 路径一致
- 示例：`/GH/QueryPetList`、`/GH/SaveBreed`

### 响应处理
```javascript
// 标准响应格式
{ m: 1, e: '', d: { bizCode: 0, msg: '', data: T } }

// 在页面中使用
const res = await apiMethod(params)
if (res.d) {
  // res.d 即业务数据
}
```

### 参数说明
- `mallID` 由 request 拦截器自动注入，无需手动传
- 分页参数统一使用 `pageIndex`（从1开始）和 `pageSize`
- 搜索参数使用 `keyword`

### 导出函数命名
| 操作 | 命名前缀 | 示例 |
|------|---------|------|
| 列表查询 | `query` / `get...List` | `queryPetList` |
| 单条查询 | `get` | `getDetail` |
| 保存 | `save` | `saveBreed` |
| 删除 | `delete` | `deleteBreed` |
| 配置获取 | `get...Config` | `getPetTagConfig` |
| 配置保存 | `save...Config` | `savePetTagConfig` |
| 导入 | `import` | `importPets` |
| 导出 | `export` | `exportOrders` |
