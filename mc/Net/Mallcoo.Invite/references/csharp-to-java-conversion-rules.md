# C# 到 Java 转换规则

本文档总结了从 C# (.NET) 转换到 Java 的规范和规则，确保代码一致性和可维护性。

---

## 1. 基本规则

### 1.1 包命名规范

- C# 命名空间 `Mc.Invite.ClientApp.Service.ContractModel.Invite` 
- Java 包名 `com.jd.mallcoo.invitelease.api.contract.base.invite`
- 对应关系：`Mc.Invite` → `com.jd.mallcoo.invitelease`

### 1.2 文件命名

- C# 类名 `InvitedUserRequest.cs`
- Java 类名 `InvitedUserRequest.java`
- 保持相同，仅改变扩展名

---

## 2. 类型映射

### 2.1 基本类型映射

| C# 类型 | Java 类型 | 说明 |
|---------|-----------|------|
| `long` | `Long` | 长整型 |
| `int` | `Integer` | 整型 |
| `bool` / `bool?` | `Boolean` | 布尔型 |
| `string` | `String` | 字符串 |
| `DateTime` | `String` | 日期时间，使用字符串格式 |
| `long?` | `Long` | 可空长整型 |
| `int?` | `Integer` | 可空整型 |
| `bool?` | `Boolean` | 可空布尔型 |

### 2.2 集合类型映射

| C# 类型 | Java 类型 | 示例 |
|---------|-----------|------|
| `List<T>` | `List<T>` | `List<InviteRewardRecordModel>` |
| `IEnumerable<T>` | `List<T>` | 通常转换为 `List<T>` |

### 2.3 枚举类型映射

**规则**：在 DTO 和 Entity 中使用 `Integer` 类型存储枚举值

| C# 枚举 | Java 类型 | 示例 |
|----------|-----------|------|
| `InviteStatus` | `Integer` | `private Integer status;` |
| `InviteActivityType?` | `Integer` | `private Integer activityType;` |
| `RewardType?` | `Integer` | `private Integer type;` |

**原因**：使用 Integer 可以处理可空情况，并与前端/数据库交互更灵活

---

## 3. 注解使用规范

### 3.1 @JsonProperty 注解

**目的**：保持 Java 字段名与 C# 属性名大小写一致

```java
import com.fasterxml.jackson.annotation.JsonProperty;

public class Example {
    @JsonProperty("MallID")        // 使用 C# 的 PascalCase 命名
    private Long mallID;

    @JsonProperty("UserID")
    private Long userID;
}
```

**注意事项**：
- `@JsonProperty` 的值必须与 C# 属性名完全一致（包括大小写）
- 即使 Java 字段名使用 camelCase，JSON 序列化时仍使用 PascalCase

### 3.2 @Schema 注解

**目的**：API 文档描述

```java
import io.swagger.v3.oas.annotations.media.Schema;

@Schema(description = "商场ID")
private Long mallID;
```

**使用位置**：
- 类级别：描述整个类
- 字段级别：描述字段含义

### 3.3 @Data 注解

**目的**：使用 Lombok 自动生成 getter/setter

```java
import lombok.Data;

@Data
@Schema(description = "请求模型")
public class RequestModel {
    @JsonProperty("MallID")
    private Long mallID;
    
    @JsonProperty("Name")
    private String name;
}
```

**注意事项**：
- 使用 `@Data` 后，不需要手动编写 getter/setter
- 但有自定义逻辑的方法需要保留（如 `getSearchKey()`）

---

## 4. 代码结构转换

### 4.1 类定义

**C# 示例**：
```csharp
public class InvitedUserRequest : RequestModel, ISearchKey
{
    public long MallID { get; set; }
    
    public string GetSearchKey() 
    {
        return $"mid:{MallID}";
    }
}
```

**Java 示例**：
```java
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "被邀请用户请求")
public class InvitedUserRequest {
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;
    
    // 保留自定义方法
    public String getSearchKey() {
        return "mid:" + mallID;
    }
}
```

### 4.2 继承关系

**C# 示例**：
```csharp
public class InvitedUserResponse : ResponseModel<InvitedUserModel>
{
}
```

**Java 示例**：
```java
public class InvitedUserResponse extends ResponseModel<InvitedUserModel> {
}
```

### 4.3 Region 注释转换

**C#**：
```csharp
#region 标准邀请新增字段
public string Photo { get; set; }
#endregion
```

**Java**：
```java
//region 标准邀请新增字段
@Schema(description = "邀请活动 头图")
private String photo;
//endregion
```

**规则**：将 `#region` 改为 `//region`，将 `#endregion` 改为 `//endregion`

---

## 5. 特殊字段处理

### 5.1 带别名的属性

**C# 示例**：
```csharp
[JsonPropertyName("mallId")]
public long MallID { get; set; }

[JsonPropertyName("uId")]
public long UID 
{
    get => BeInvitedUserId;
    set => BeInvitedUserId = value;
}
```

**Java 示例**：
```java
@JsonProperty("mallId")
private Long mallID;

@JsonProperty("uId")
private Long uID;

// 保留属性映射逻辑
public Long getUID() {
    return beInvitedUserId;
}

public void setUID(Long uID) {
    this.beInvitedUserId = uID;
}
```

### 5.2 接口方法实现

**C# 示例**：
```csharp
public class Request : ISearchKey
{
    public string GetSearchKey() => $"mid:{MallID}";
}
```

**Java 示例**：
```java
public class Request {
    public String getSearchKey() {
        return "mid:" + mallID;
    }
}
```

**注意**：Java 不需要显式实现接口，直接提供方法即可

---

## 6. 字段命名规范

### 6.1 命名冲突处理

当 C# 字段名与 Java 关键字冲突时，使用小写开头：

| C# 字段 | Java 字段 | 说明 |
|---------|-----------|------|
| `class` | `className` | 避免 class 关键字 |
| `interface` | `interfaceName` | 避免 interface 关键字 |

### 6.2 常见命名转换

| C# | Java | 说明 |
|-----|------|------|
| `ID` | `iD` | 避免全大写 |
| `UID` | `uID` | 保持可读性 |

---

## 7. Import 语句规范

### 7.1 标准导入

```java
// Jackson 序列化
import com.fasterxml.jackson.annotation.JsonProperty;

// Swagger 文档
import io.swagger.v3.oas.annotations.media.Schema;

// Lombok 简化
import lombok.Data;

// 基类
import com.jd.mallcoo.invitelease.api.contract.base.ResponseModel;

// 集合类
import java.util.List;
```

### 7.2 导入顺序

1. `com.fasterxml.jackson` - Jackson 注解
2. `com.jd.mallcoo.invitelease` - 项目内部类
3. `io.swagger.v3.oas.annotations` - Swagger 注解
4. `lombok` - Lombok 注解
5. `java.util` - JDK 工具类

---

## 8. 完整示例

### 8.1 Request 类示例

```java
package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "邀请历史请求")
public class InvitedHistoryRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("UID")
    @Schema(description = "用户ID")
    private Long uID;

    @JsonProperty("PageIndex")
    @Schema(description = "页码")
    private Integer pageIndex;

    @JsonProperty("PageSize")
    @Schema(description = "每页大小")
    private Integer pageSize;

    @JsonProperty("ActivityType")
    @Schema(description = "活动类型")
    private Integer activityType;

    // 保留自定义方法，不被 @Data 覆盖
    public String getSearchKey() {
        return "mid:" + mallID + ",uid:" + uID;
    }
}
```

### 8.2 Response 类示例

```java
package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.api.contract.base.ResponseModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

public class InvitedHistoryResponse extends ResponseModel<InvitedHistoryModel> {
}

@Data
@Schema(description = "邀请历史模型")
class InvitedHistoryModel {
    @JsonProperty("InviteCount")
    @Schema(description = "每次奖励所需邀请人数")
    private Integer inviteCount;

    @JsonProperty("LimitCount")
    @Schema(description = "最大奖励次数")
    private Integer limitCount;

    @JsonProperty("RewardCount")
    @Schema(description = "已奖励次数")
    private Long rewardCount;

    @JsonProperty("List")
    @Schema(description = "列表")
    private List<InvitedHistoryItemModel> list;
}
```

### 8.3 模型类示例

```java
@Data
@Schema(description = "邀请历史项模型")
class InvitedHistoryItemModel {
    @JsonProperty("InviteNo")
    @Schema(description = "邀请编号")
    private String inviteNo;

    @JsonProperty("Name")
    @Schema(description = "姓名")
    private String name;

    @JsonProperty("RewardStatus")
    @Schema(description = "奖励状态")
    private Integer rewardStatus;
}
```

---

## 9. 常见问题和解决方案

### 9.1 重复方法

**问题**：使用 `@Data` 后，与手动定义的 getter/setter 冲突

**解决**：
- 保留 `@Data` 注解
- 只保留需要特殊逻辑的方法（如 `getSearchKey()`）
- 删除其他手动定义的 getter/setter

### 9.2 字段名映射

**问题**：C# 字段名与实际 JSON 字段名不一致

**解决**：使用 `@JsonProperty` 指定实际 JSON 字段名

```java
@JsonProperty("ActualJsonFieldName")
private String actualFieldName;
```

### 9.3 枚举处理

**问题**：前端传回枚举值时，Java 枚举类型可能无法解析

**解决**：使用 `Integer` 类型接收枚举值，在业务层进行转换

---

## 10. 转换检查清单

转换完成后，检查以下项目：

- [ ] 所有字段都有 `@JsonProperty` 注解
- [ ] `@JsonProperty` 的值与 C# 属性名大小写一致
- [ ] 所有类都有 `@Schema` 注解
- [ ] 所有字段都有 `@Schema` 注解
- [ ] 使用 `@Data` 注解替代手写 getter/setter
- [ ] 保留需要自定义逻辑的方法
- [ ] 将 `#region` / `#endregion` 改为 `//region` / `//endregion`
- [ ] 枚举类型转换为 `Integer`
- [ ] DateTime 类型转换为 `String`
- [ ] Import 语句按规范排序
- [ ] 没有编译错误

---

## 11. 自动化转换提示

如果需要编写自动化转换脚本，可以参考以下逻辑：

1. 解析 C# 文件，提取类、属性、方法
2. 根据 类型映射表转换类型
3. 添加标准注解（@JsonProperty, @Schema, @Data）
4. 转换继承关系（: → extends）
5. 转换 region 注释（#region → //region）
6. 生成 getter/setter（或使用 Lombok 的 @Data）
7. 保留自定义方法逻辑

---

**文档维护**：本规则文档应随着项目需求变化而更新