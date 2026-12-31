# DTO Examples - DTO 完整转换示例

**本文档提供完整的 C# 到 Java DTO 转换示例，包含多类型文件拆分、枚举转换、命名转换等场景。**

---

## 示例 1: 基本类型转换

### C# 源码

```csharp
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Mallcoo.Fun.ClientAPI.ContractModel.DTO.API.V1.Member.Param
{
    /// <summary>
    /// 创建会员参数
    /// </summary>
    public class CreateMemberParam
    {
        /// <summary>
        /// 会员ID
        /// </summary>
        [Required]
        [JsonPropertyName("MemberId")]
        public string MemberId { get; set; }

        /// <summary>
        /// 会员名称
        /// </summary>
        [Required]
        [JsonPropertyName("MemberName")]
        public string MemberName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        [Required]
        [JsonPropertyName("Mobile")]
        public string Mobile { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        [JsonPropertyName("Email")]
        public string Email { get; set; }

        /// <summary>
        /// 会员类型
        /// </summary>
        [JsonPropertyName("MemberType")]
        public int MemberType { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        [JsonPropertyName("Bonus")]
        public decimal Bonus { get; set; }

        /// <summary>
        /// 注册日期
        /// </summary>
        [JsonPropertyName("RegisterDate")]
        public DateTime RegisterDate { get; set; }

        /// <summary>
        /// 是否激活
        /// </summary>
        [JsonPropertyName("IsActive")]
        public bool IsActive { get; set; }
    }
}
```

### Java 目标码

```java
package com.jd.mallcoo.fun.api.contract.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.math.BigDecimal;

/**
 * 创建会员参数
 *
 * <p>用于创建新会员</p>
 */
@Data
@Schema(description = "创建会员参数")
public class CreateMemberParam {

    /**
     * 会员ID
     *
     * <p>用户的唯一标识</p>
     */
    @NotNull
    @JsonProperty("MemberId")
    @Schema(description = "会员ID", example = "123456789")
    private String memberId;

    /**
     * 会员名称
     *
     * <p>会员的显示名称</p>
     */
    @NotBlank
    @JsonProperty("MemberName")
    @Schema(description = "会员名称", example = "张三")
    private String memberName;

    /**
     * 手机号
     *
     * <p>会员的手机号码</p>
     */
    @NotBlank
    @JsonProperty("Mobile")
    @Schema(description = "手机号", example = "13800138000")
    private String mobile;

    /**
     * 邮箱
     *
     * <p>会员的电子邮箱</p>
     */
    @JsonProperty("Email")
    @Schema(description = "邮箱", example = "zhangsan@example.com")
    private String email;

    /**
     * 会员类型
     */
    @JsonProperty("MemberType")
    @Schema(description = "会员类型", example = "1")
    private Integer memberType;

    /**
     * 积分
     *
     * <p>会员当前的积分金额</p>
     */
    @JsonProperty("Bonus")
    @Schema(description = "积分", example = "100.50")
    private BigDecimal bonus;

    /**
     * 注册日期
     *
     * <p>会员注册的时间</p>
     */
    @JsonProperty("RegisterDate")
    @Schema(description = "注册日期", example = "2026-01-26T13:00:00")
    private LocalDateTime registerDate;

    /**
     * 是否激活
     *
     * <p>会员账户是否处于激活状态</p>
     */
    @JsonProperty("IsActive")
    @Schema(description = "是否激活", example = "true")
    private Boolean isActive;
}
```

### 转换要点

| 要点 | C# | Java | 说明 |
|------|-----|------|------|
| 命名空间转包名 | `Mallcoo.Fun.ClientAPI.ContractModel.DTO.API.V1.Member.Param` | `com.jd.mallcoo.fun.api.contract.param` | 命名空间层级 → 包名层级 |
| 类名 | `CreateMemberParam` | `CreateMemberParam` | 完全一致 |
| string → String | `string` | `String` | 基本类型映射 |
| int → Integer | `int` | `Integer` | 基本类型映射 |
| decimal → BigDecimal | `decimal` | `BigDecimal` | 金额必须用 BigDecimal |
| DateTime → LocalDateTime | `DateTime` | `LocalDateTime` | 日期必须用 LocalDateTime |
| bool → Boolean | `bool` | `Boolean` | DTO 中用 Boolean |
| [JsonPropertyName] → @JsonProperty | `[JsonPropertyName("MemberId")]` | `@JsonProperty("MemberId")` | JSON 字段名映射 |
| [Required] → @NotNull | `[Required]` | `@NotNull` | 验证注解映射 |
| XML 注释 → JavaDoc | `/// <summary>...</summary>` | `/** ... */` | 文档注释转换 |

---

## 示例 2: 多类型文件拆分

### C# 源码

```csharp
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Mallcoo.Fun.ClientAPI.ContractModel.DTO.API.V1.Lottery
{
    /// <summary>
    /// 兑换抽奖机会参数
    /// </summary>
    public class ExchangeChanceParam
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        [Required]
        [JsonPropertyName("UserID")]
        public long UserID { get; set; }

        /// <summary>
        /// 抽奖ID
        /// </summary>
        [Required]
        [JsonPropertyName("LotteryID")]
        public int LotteryID { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Required]
        [StringLength(50)]
        [JsonPropertyName("Remark")]
        public string Remark { get; set; }
    }

    /// <summary>
    /// 兑换响应
    /// </summary>
    public class ExchangeResponse
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        [JsonPropertyName("Success")]
        public bool Success { get; set; }

        /// <summary>
        /// 剩余次数
        /// </summary>
        [JsonPropertyName("RemainCount")]
        public int RemainCount { get; set; }
    }
}
```

### Java 目标码

**文件 1**: `ExchangeChanceParam.java`

```java
package com.jd.mallcoo.fun.api.contract.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import javax.validation.constraints.Size;

/**
 * 兑换抽奖机会参数
 *
 * <p>用于用户兑换抽奖机会</p>
 */
@Data
@Schema(description = "兑换抽奖机会参数")
public class ExchangeChanceParam {

    /**
     * 用户ID
     *
     * <p>用户的唯一标识</p>
     */
    @NotNull
    @JsonProperty("UserID")
    @Schema(description = "用户ID", example = "123456789")
    private Long userID;

    /**
     * 抽奖ID
     *
     * <p>要兑换的抽奖活动ID</p>
     */
    @NotNull
    @JsonProperty("LotteryID")
    @Schema(description = "抽奖ID", example = "1001")
    private Integer lotteryID;

    /**
     * 备注
     *
     * <p>兑换备注信息</p>
     */
    @NotBlank
    @Size(max = 50)
    @JsonProperty("Remark")
    @Schema(description = "备注", example = "日常兑换")
    private String remark;
}
```

**文件 2**: `ExchangeResponse.java`

```java
package com.jd.mallcoo.fun.api.contract.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 兑换响应
 *
 * <p>兑换抽奖机会的响应结果</p>
 */
@Data
@Schema(description = "兑换响应")
public class ExchangeResponse {

    /**
     * 是否成功
     *
     * <p>兑换是否成功</p>
     */
    @JsonProperty("Success")
    @Schema(description = "是否成功", example = "true")
    private boolean success;

    /**
     * 剩余次数
     *
     * <p>用户剩余的抽奖次数</p>
     */
    @JsonProperty("RemainCount")
    @Schema(description = "剩余次数", example = "5")
    private Integer remainCount;
}
```

### 转换要点

| 要点 | C# | Java | 说明 |
|------|-----|------|------|
| 文件拆分 | 1 个文件包含 2 个类 | 2 个文件，每类 1 个文件 | 多类型文件拆分 |
| 文件命名 | 文件名与类名无关 | 文件名与类名一致 | Java 文件名与类名必须相同 |
| 包名 | 所有类在同一命名空间 | 所有类在同一包下 | 拆分后的类在同一包下 |
| 类型引用 | 直接引用同一文件中的类 | 引用其他文件中的类 | 正常导入其他类 |

---

## 示例 3: 枚举字段转换

### C# 源码

```csharp
namespace Mallcoo.Fun.ClientAPI.ContractModel.DTO.API.V1.Product
{
    /// <summary>
    /// 商品状态
    /// </summary>
    public enum ProductStatus
    {
        /// <summary>
        /// 上架
        /// </summary>
        OnSale = 1,

        /// <summary>
        /// 下架
        /// </summary>
        OffSale = 2,

        /// <summary>
        /// 售罄
        /// </summary>
        SoldOut = 3
    }

    /// <summary>
    /// 商品查询参数
    /// </summary>
    public class ProductQueryParam
    {
        /// <summary>
        /// 商品状态
        /// </summary>
        [JsonPropertyName("Status")]
        public ProductStatus? Status { get; set; }
    }
}
```

### Java 目标码

**枚举类**: `ProductStatus.java`

```java
package com.jd.mallcoo.fun.api.contract.enums;

import lombok.Getter;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 商品状态
 */
@Getter
@Schema(description = "商品状态")
public enum ProductStatus {

    /**
     * 上架
     */
    ON_SALE(1, "上架"),

    /**
     * 下架
     */
    OFF_SALE(2, "下架"),

    /**
     * 售罄
     */
    SOLD_OUT(3, "售罄");

    private final Integer code;
    private final String desc;

    ProductStatus(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public Integer getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }
}
```

**DTO 类**: `ProductQueryParam.java`

```java
package com.jd.mallcoo.fun.api.contract.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商品查询参数
 *
 * <p>用于查询商品列表</p>
 */
@Data
@Schema(description = "商品查询参数")
public class ProductQueryParam {

    /**
     * 商品状态
     *
     * <p>商品的状态</p>
     *
     * <p>枚举类型: ProductStatus</p>
     * <p>枚举值: 1-上架, 2-下架, 3-售罄</p>
     */
    @JsonProperty("Status")
    @Schema(description = "商品状态", example = "1")
    private Integer status;  // ✅ DTO 中使用 Integer，而非枚举类型
}
```

### 转换要点

| 要点 | C# | Java | 说明 |
|------|-----|------|------|
| 枚举类定义 | `enum ProductStatus` | `enum ProductStatus` | 枚举类本身可以转换 |
| DTO 枚举字段 | `public ProductStatus? Status` | `private Integer status` | DTO 中必须用 Integer |
| 枚举注释 | 无注释 | 添加枚举类型和枚举值说明 | Java 注释包含枚举信息 |
| 枚举值命名 | `OnSale` | `ON_SALE` | Java 枚举值用 UPPER_SNAKE_CASE |
| 枚举方法 | 无 | `getCode()`, `getDesc()` | 实现获取代码和描述的方法 |

---

## 📚 更多示例

### 可空类型

| C# | Java |
|-----|------|
| `int?` | `Integer` |
| `long?` | `Long` |
| `bool?` | `Boolean` |
| `decimal?` | `BigDecimal` |

### 集合类型

| C# | Java |
|-----|------|
| `List<string>` | `List<String>` |
| `IEnumerable<int>` | `List<Integer>` |
| `string[]` | `String[]` |

---

## 📚 相关文档

- **[CORE.md](../CORE.md)** - 核心规则（四大铁律、类型映射、注解映射）
- **[quick-lookup.md](../quick-lookup.md)** - AI 速查卡（决策树、优先级表、错误修复）
- **[errors/common-errors.md](../errors/common-errors.md)** - 通用错误诊断库
- **[dto-conversion.md](../dto-conversion.md)** - DTO 转换规则（精简版）

---

**文档版本**: 1.0.0
**最后更新**: 2026-01-26
**用途**: DTO 完整转换示例
