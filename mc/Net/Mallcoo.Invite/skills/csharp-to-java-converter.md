# C# 到 Java 转换 Skill

## Skill 概述

本 Skill 提供从 C# (.NET) 代码到 Java 代码的转换能力，特别针对 DTO 和 Contract 模型类。

## 能力范围

### 1. 基础转换

- ✅ 类型系统转换（C# 基本类型 → Java 基本类型）
- ✅ 枚举类型转换（C# enum → Java Integer）
- ✅ 集合类型转换（C# List → Java List）
- ✅ 可空类型处理（C# T? → Java 包装类型）

### 2. 注解处理

- ✅ @JsonProperty 注解添加（保持字段名大小写一致）
- ✅ @Schema 注解添加（API 文档支持）
- ✅ @Data 注解应用（Lombok 简化代码）
- ✅ 自定义方法保留（如 getSearchKey() 等）

### 3. 代码结构转换

- ✅ 类定义转换（C# class → Java class）
- ✅ 继承关系转换（C# : → Java extends）
- ✅ 属性转换（C# { get; set; } → Java private 字段）
- ✅ 接口实现处理（C# ISearchKey → Java 方法）

### 4. 特殊语法转换

- ✅ Region 注释转换（#region → //region）
- ✅ 字符串插值转换（C# $"" → Java + 操作符）
- ✅ 属性别名处理（JsonPropertyName → @JsonProperty）

### 5. 包和导入管理

- ✅ 包名转换（C# namespace → Java package）
- ✅ Import 语句规范化
- ✅ 类引用路径修正

## 使用方式

### 作为 AI 助手使用

当需要转换 C# 代码到 Java 时，可以直接引用本 Skill：

```
用户任务：将 C# 类转换为 Java 类
参考 Skill：references/skills/csharp-to-java-converter.md
遵循规则：references/csharp-to-java-conversion-rules.md
```

### 执行转换流程

1. **分析源文件**
   - 读取 C# 源文件
   - 识别类、属性、方法、继承关系
   - 记录特殊注解和属性

2. **应用转换规则**
   - 类型映射：根据 csharp-to-java-conversion-rules.md 进行类型转换
   - 注解添加：添加 @JsonProperty、@Schema、@Data
   - 结构转换：转换为 Java 类结构

3. **生成目标代码**
   - 创建 Java 类定义
   - 添加必要的导入语句
   - 保留注释和文档

4. **验证结果**
   - 检查编译错误
   - 验证字段映射完整性
   - 确认注解正确性

## 支持的转换场景

### 场景 1：简单 DTO 类

**输入**：
```csharp
public class UserRequest
{
    public long MallID { get; set; }
    public string Name { get; set; }
}
```

**输出**：
```java
@Data
@Schema(description = "用户请求")
public class UserRequest {
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;
}
```

### 场景 2：带继承的响应类

**输入**：
```csharp
public class UserResponse : ResponseModel<UserModel>
{
}
```

**输出**：
```java
public class UserResponse extends ResponseModel<UserModel> {
}
```

### 场景 3：复杂嵌套模型

**输入**：
```csharp
public class ActivityModel
{
    public string Name { get; set; }
    public List<RewardModel> RewardList { get; set; }
}
```

**输出**：
```java
@Data
@Schema(description = "活动模型")
class ActivityModel {
    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    @JsonProperty("RewardList")
    @Schema(description = "奖励列表")
    private List<RewardModel> rewardList;
}
```

### 场景 4：带接口实现的类

**输入**：
```csharp
public class SearchRequest : ISearchKey
{
    public long MallID { get; set; }
    
    public string GetSearchKey()
    {
        return $"mid:{MallID}";
    }
}
```

**输出**：
```java
@Data
@Schema(description = "搜索请求")
public class SearchRequest {
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    // 保留自定义方法
    public String getSearchKey() {
        return "mid:" + mallID;
    }
}
```

### 场景 5：带属性别名的类

**输入**：
```csharp
[JsonPropertyName("mallId")]
public long MallID { get; set; }
```

**输出**：
```java
@JsonProperty("mallId")
@Schema(description = "商场ID")
private Long mallID;
```

## 限制和注意事项

### 当前限制

1. **不支持自动生成枚举类**
   - 枚举值转换为 Integer
   - 需要手动创建 Java 枚举类（如需要）

2. **复杂属性逻辑**
   - 属性的 get/set 包含复杂逻辑时，需要手动处理
   - 简单的属性映射可自动转换

3. **自定义特性**
   - 除标准注解外的 C# Attribute 需要手动处理
   - 如：DataContract、DataMember 等

### 最佳实践建议

1. **批量转换**
   - 一次转换相关的一组文件
   - 保持命名和风格一致

2. **验证转换结果**
   - 使用 IDE 编译检查
   - 运行单元测试验证
   - 与前端团队确认字段映射

3. **版本管理**
   - 保留转换规则文档的最新版本
   - 记录特殊处理的场景
   - 维护常见问题 FAQ

## 更新历史

### v1.0 (2024-02-26)
- 初始版本
- 支持基础类型转换
- 支持标准注解添加
- 支持 14 个 Invite 相关类的转换

## 相关资源

- **转换规则文档**：references/csharp-to-java-conversion-rules.md
- **枚举转换规则**：references/enum-conversion.md
- **项目转换示例**：java-invite-lease/mc-invite-lease/mc-invite-lease-api-contract/src/main/java/com/jd/mallcoo/invitelease/api/contract/base/invite/

## 反馈和改进

如遇到转换问题或需要新功能，请更新本文档和对应的规则文档。