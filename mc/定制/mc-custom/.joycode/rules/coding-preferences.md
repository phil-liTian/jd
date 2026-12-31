# 编码偏好规则

## 代码简化原则

### 布尔变量使用
- 当需要区分两种状态时，优先使用单个 `boolean` 变量，而非两个布尔变量
- 设置默认值，只在满足特定条件时改变状态
- 避免冗余的 `if-else` 判断

**示例：**
```java
// 推荐：使用单个布尔变量，默认值明确
boolean isOfficeMallId = false;  // 默认为商场MallID
if (dto != null && String.valueOf(request.getMallID()).equals(dto.Office)) {
    isOfficeMallId = true;  // 匹配到办公MallID
}

Integer taskClassification = isOfficeMallId 
        ? TaskClassificationEnum.HUIJU_OFFICE.getCode() 
        : TaskClassificationEnum.GreenLiving.getCode();

// 不推荐：使用两个布尔变量
boolean isOfficeMallId = false;
boolean isMallMallId = false;
if (...) { isOfficeMallId = true; }
if (...) { isMallMallId = true; }

Integer taskClassification = null;
if (isOfficeMallId) {
    taskClassification = ...;
} else if (isMallMallId) {
    taskClassification = ...;
}
if (taskClassification != null) { ... }
```

### 三元运算符
- 对于简单的二选一赋值，优先使用三元运算符，代码更简洁
- 保持可读性，条件复杂时仍使用 `if-else`

**示例：**
```java
// 推荐
Integer taskClassification = isOfficeMallId 
        ? TaskClassificationEnum.HUIJU_OFFICE.getCode() 
        : TaskClassificationEnum.GreenLiving.getCode();

// 当逻辑简单时，三元运算符更清晰