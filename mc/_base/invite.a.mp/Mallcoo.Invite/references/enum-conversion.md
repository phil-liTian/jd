# Enum 转换规则

本文档定义了从 C# (.NET) 到 Java 的 Enum 转换标准规则。

---

## 📋 基础结构

### 核心规则

1. **使用 `Integer` 类型**：在 DTO 和 Entity 中使用 `Integer` 类型存储枚举值
2. **枚举值 PascalCase**：保持与 C# 一致的命名风格
3. **实现 `CommonEnum` 接口**：统一枚举接口
4. **保留原始编号**：包括间隙、负数、大间隔

---

## 🔄 转换模式

### C# Enum

```csharp
public enum PrizeType : int
{
    [Description("实物")]
    Product = 1,
    
    [Description("虚拟商品")]
    VirtualProduct = 2,
    
    [Description("券")]
    Coupon = 3,
    
    [Description("积分")]
    Bonus = 4
}
```

### Java Enum

```java
public enum PrizeType implements CommonEnum {
    
    Product(1, "实物"),
    VirtualProduct(2, "虚拟商品"),
    Coupon(3, "券"),
    Bonus(4, "积分");
    
    private final int code;
    private final String desc;
    
    PrizeType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
    
    @Override
    public int getCode() {
        return code;
    }
    
    @Override
    public String getDesc() {
        return desc;
    }
}
```

---

## 📋 必需元素

### 字段定义

| 字段 | 类型 | 说明 |
|-----|------|------|
| `code` | `int` | 枚举编号（与 C# 底层值一致） |
| `desc` | `String` | 枚举描述 |

### 必需方法

| 方法 | 返回类型 | 说明 |
|-----|---------|------|
| `getCode()` | `int` | 获取枚举编号 |
| `getDesc()` | `String` | 获取枚举描述 |
---

## 📦 在 DTO/Entity 中使用

### DTO 中使用 Integer

```java
@JsonProperty("PrizeType")
private Integer prizeType;  // 注意：使用 Integer，而非枚举类型
```

### Entity 中使用 Integer

```java
@Field("PrizeType")
private Integer prizeType;  // 注意：使用 Integer，而非枚举类型
```

---

## ⚠️ 常见陷阱

| 问题 | 错误示例 | 正确示例 |
|------|----------|----------|
| 使用枚举类型 | `private PrizeType prizeType;` | `private Integer prizeType;` |
| UPPER_CASE | `PRODUCT` | `Product` |
| 修改编号 | `Product(1, ...)` → `Product(2, ...)` | 保留原始编号 |
| 缺少实现 CommonEnum | `public enum PrizeType` | `public enum PrizeType implements CommonEnum` |

---

## 📚 完整示例

### C# 多个 Enum

```csharp
public enum ActionType : int
{
    None = 0,
    Win = 1,
    Received = 2
}

public enum Status : int
{
    Offline = 0,
    Online = 1
}
```

### Java 多个 Enum

```java
public enum ActionType implements CommonEnum {
    None(0, "无"),
    Win(1, "中奖"),
    Received(2, "已领取");
    
    private final int code;
    private final String desc;
    
    ActionType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
    
    @Override
    public int getCode() { return code; }
    
    @Override
    public String getDesc() { return desc; }
}

public enum Status implements CommonEnum {
    Offline(0, "下架"),
    Online(1, "上架");
    
    private final int code;
    private final String desc;
    
    Status(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
    
    @Override
    public int getCode() { return code; }
    
    @Override
    public String getDesc() { return desc; }
}
```

---

## 📝 CommonEnum 接口

```java
public interface CommonEnum {
    int getCode();
    String getDesc();
    
    static <T extends Enum<T> & CommonEnum> T getEnum(int code, Class<T> enumClass) {
        for (T e : enumClass.getEnumConstants()) {
            if (e.getCode() == code) {
                return e;
            }
        }
        return null;
    }
}
```

---

## 🎯 Flag Enum 处理

**C# Flag Enum**:
```csharp
[Flags]
public enum Permissions
{
    Read = 1,
    Write = 2,
    Delete = 4,
    ReadWrite = Read | Write
}
```

**Java 处理**:
```java
// 使用 EnumSet 或位运算
public enum Permissions {
    READ(1),
    WRITE(2),
    DELETE(4);
    
    private final int code;
    
    Permissions(int code) {
        this.code = code;
    }
    
    public int getCode() { return code; }
}
```

---

**文档维护：** 本文档包含 Enum 转换的核心规则，确保枚举值一致性。
