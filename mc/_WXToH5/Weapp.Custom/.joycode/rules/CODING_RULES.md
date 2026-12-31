# Store List 组件编码规范

## 命名规范

### 变量命名
- 使用小驼峰命名法 (camelCase)
- 禁止使用下划线前缀或后缀
- 示例：`categoryName`, `storeList`, `currentIndex`

### 属性命名
- 组件属性使用小驼峰命名法
- 示例：`categoryName`, `categoryId`

### 方法命名
- 使用小驼峰命名法
- 动词开头，描述清楚功能
- 示例：`loadStores`, `refreshList`, `handleCategoryChange`

## 代码风格

### 对象属性
```javascript
// ✅ 正确
const store = {
  categoryName: '餐饮',
  categoryId: '123',
  storeName: '店铺名称'
}

// ❌ 错误
const store = {
  _categoryName: '餐饮',  // 禁止使用下划线
  category_id: '123',     // 禁止使用下划线
  StoreName: '店铺名称'   // 禁止大驼峰
}
```

### 模板变量
```xml
<!-- ✅ 正确 -->
<view wx:if="{{item.categoryName}}">{{item.categoryName}}</view>

<!-- ❌ 错误 -->
<view wx:if="{{item._categoryName}}">{{item._categoryName}}</view>
```

## 组件属性定义
```javascript
properties: {
  // ✅ 正确
  categoryName: {
    type: String,
    value: ''
  },
  categoryId: {
    type: String,
    value: ''
  }
}
```

## 注意事项
1. 保持命名一致性
2. 避免混用命名风格
3. 新添加的字段遵循此规范
4. 修改旧代码时逐步迁移到规范命名