# Excel 导出字段转换规则

## 📋 适用场景

当需要为现有的 Java DTO 类添加 Excel 导出功能时，遵循本规则进行转换。

---

## 🎯 核心原则

1. **保留原有注解**：所有字段原有的 `@Schema` 注解必须保留
2. **最小化修改**：只添加 Excel 导出相关的字段和注解
3. **字符串类型直接导出**：字符串类型字段直接添加 `@ExcelProperty`，无需额外处理
4. **时间类型需转换**：时间类型字段需要创建对应的字符串字段并实现自动转换
5. **枚举类型需转换**：枚举类型字段需要创建对应的字符串字段并实现自动转换
6. **计算属性**：对于计算属性，在 setter 或 getter 中实现计算逻辑

---

## 📝 必要的导入

```java
import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;
```

---

## 🔧 字段转换规则

### 1. 原始字段添加 @ExcelIgnore

所有原有字段都需要添加 `@ExcelIgnore` 注解，避免被 Excel 导出：

```java
// ✅ 正确
@Schema(description = "邀请活动名称")
@ExcelProperty("邀请活动名称")
private String name;

@Schema(description = "开始时间")
@ExcelIgnore
@JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
private LocalDateTime startTime;

@Schema(description = "状态")
@ExcelIgnore
private Integer status;
```

### 2. 创建对应的导出字段

为需要导出的字段创建对应的字符串类型字段，添加 `@ExcelProperty` 和 `@Schema` 注解：

```java
// ✅ 正确：字符串字段
@ExcelProperty("开始时间")
@Schema(description = "开始时间")
private String startTimeStr;

@ExcelProperty("结束时间")
@Schema(description = "结束时间")
private String endTimeStr;

@ExcelProperty("状态")
@Schema(description = "状态")
private String statusStr;

```

---

## 🔄 不同类型的转换实现

### 1. 时间字段（格式化转换）

```java
// 原始字段
@Schema(description = "开始时间")
@ExcelIgnore
@JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
private LocalDateTime startTime;

// 导出字段
@ExcelProperty("开始时间")
@Schema(description = "开始时间")
private String startTimeStr;

// 在原始字段的 setter 中自动转换
public void setStartTime(LocalDateTime startTime) {
    this.startTime = startTime;
    if(startTime != null){
        this.startTimeStr = DateTimeUtil.getLocalDateTimeToStr(startTime, null);
    }
}
```

### 3. 枚举类型（自动转换为描述）

```java
// 原始字段
@Schema(description = "状态")
@ExcelIgnore
private Integer status;

// 导出字段
@ExcelProperty("状态")
@Schema(description = "状态")
private String statusStr;

// 在原始字段的 setter 中自动转换
public void setStatus(Integer status) {
    this.status = status;
    if(status != null){
        for(InviteStatus inviteStatus : InviteStatus.values()){
            if(inviteStatus.getCode() == status){
                this.statusStr = inviteStatus.getDescription();
                break;
            }
        }
    }
}
```

**枚举类示例**：
```java
public enum InviteStatus {
    NONE(0, "无"),
    OFF_LINE(1, "下线"),
    ON_LINE(2, "上线");

    private final int code;
    private final String description;

    // getters...
}
```

### 4. 计算属性（字符串类型）

计算属性如果是字符串类型，直接使用 `@ExcelProperty`，计算逻辑可以在 setter 或其他方法中实现：

```java
// 字段定义
@Schema(description = "奖励内容文本（计算属性）")
@ExcelProperty("设置奖励")
private String txtRewardContent;

// 计算逻辑可以在 setter 中实现
public void setInviteRewardRuleList(List<InviteRewardRuleModelDto> inviteRewardRuleList) {
    this.inviteRewardRuleList = inviteRewardRuleList;
    
    List<String> rewards = new ArrayList<>();
    if (inviteRewardRuleList != null) {
        for (InviteRewardRuleModelDto x : inviteRewardRuleList) {
            if (Boolean.TRUE.equals(x.getIsRewardBonus())) {
                rewards.add("积分");
            }
            if (Boolean.TRUE.equals(x.getIsRewardCoupon())) {
                rewards.add("券");
            }
            if (Boolean.TRUE.equals(x.getIsRewardGame())) {
                rewards.add("抽奖");
            }
            if (Boolean.TRUE.equals(x.getIsRewardTuan())) {
                rewards.add("团购");
            }
            if (Boolean.TRUE.equals(x.getIsRewardManZeng())) {
                rewards.add("满赠");
            }
        }
    } else {
        if (Boolean.TRUE.equals(isRewardBonus)) {
            rewards.add("积分");
        }
        if (Boolean.TRUE.equals(isRewardCoupon)) {
            rewards.add("券");
        }
        if (Boolean.TRUE.equals(isRewardGame)) {
            rewards.add("抽奖");
        }
    }
    this.txtRewardContent = String.join("+", rewards.stream().distinct().collect(Collectors.toList()));
}
```

**C# 原代码转换示例**：
```csharp
// C# 原始代码
public string txtRewardContent
{
    get
    {
        List<string> Rewards = new List<string>();
        if (InviteRewardRuleList != null)
        {
            InviteRewardRuleList.ForEach(x =>
            {
                if (x.IsRewardBonus) Rewards.Add("积分");
                if (x.IsRewardCoupon) Rewards.Add("券");
                if (x.IsRewardGame) Rewards.Add("抽奖");
                if (x.IsRewardTuan) Rewards.Add("团购");
                if (x.IsRewardManZeng) Rewards.Add("满赠");
            });
        }
        else
        {
            if (IsRewardBonus) Rewards.Add("积分");
            if (IsRewardCoupon) Rewards.Add("券");
            if (IsRewardGame) Rewards.Add("抽奖");
        }
        return string.Join("+", Rewards.Distinct());
    }
}

// Java 转换后
public String getTxtRewardContent() {
    List<String> rewards = new ArrayList<>();
    if (inviteRewardRuleList != null) {
        for (InviteRewardRuleModelDto x : inviteRewardRuleList) {
            if (Boolean.TRUE.equals(x.getIsRewardBonus())) {
                rewards.add("积分");
            }
            // ... 其他判断
        }
    } else {
        if (Boolean.TRUE.equals(isRewardBonus)) {
            rewards.add("积分");
        }
        // ... 其他判断
    }
    return String.join("+", rewards.stream().distinct().collect(Collectors.toList()));
}
```

---

## ⚠️ 注意事项

### 1. 字段类型与处理方式

| 字段类型 | 是否需要额外字段 | 处理方式 |
|---------|---------------|---------|
| String | ❌ 不需要 | 直接添加 `@ExcelProperty` |
| LocalDateTime | ✅ 需要 | 创建字符串字段，setter 中自动转换 |
| Integer (枚举) | ✅ 需要 | 创建字符串字段，setter 中自动转换 |
| Long | ❌ 不需要 | 添加 `@ExcelIgnore` |
| Boolean | ❌ 不需要 | 添加 `@ExcelIgnore` |
| List | ❌ 不需要 | 添加 `@ExcelIgnore` |

### 2. Boolean 判断使用 Boolean.TRUE.equals()

```java
// ✅ 正确：避免 NPE
if (Boolean.TRUE.equals(x.getIsRewardBonus())) {
    rewards.add("积分");
}

// ❌ 错误：可能导致 NPE
if (x.getIsRewardBonus()) {
    rewards.add("积分");
}
```

### 2. 时间格式工具类

确保项目中存在 `DateTimeUtil` 工具类，包含以下方法：

```java
public static String getLocalDateTimeToStr(LocalDateTime dateTime, String pattern) {
    if (dateTime == null) {
        return null;
    }
    String formatPattern = StringUtils.isBlank(pattern) ? "yyyy-MM-dd HH:mm:ss" : pattern;
    DateTimeFormatter formatter = DateTimeFormatter.ofPattern(formatPattern);
    return dateTime.format(formatter);
}
```

### 3. 枚举类要求

确保枚举类包含以下方法：

```java
public enum InviteStatus {
    NONE(0, "无"),
    OFF_LINE(1, "下线"),
    ON_LINE(2, "上线");

    private final int code;
    private final String description;

    public int getCode() {
        return code;
    }

    public String getDescription() {
        return description;
    }
}
```

---

## 📋 完整示例

```java
package com.jd.mallcoo.invitelease.mp.contract.response;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.invitelease.common.enums.InviteStatus;
import com.jd.mallcoo.invitelease.common.utils.DateTimeUtil;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Schema(description = "邀新活动DTO")
public class InvitingActivityDto {

    // 字符串类型：直接导出
    @Schema(description = "邀请活动名称")
    @ExcelProperty("邀请活动名称")
    private String name;

    @Schema(description = "奖励内容文本（计算属性）")
    @ExcelProperty("设置奖励")
    private String txtRewardContent;
    
    // 时间类型：需要创建字符串字段
    @Schema(description = "开始时间")
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime startTime;
    
    @ExcelProperty("开始时间")
    @Schema(description = "开始时间")
    private String startTimeStr;

    @Schema(description = "结束时间")
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime endTime;
    
    @ExcelProperty("结束时间")
    @Schema(description = "结束时间")
    private String endTimeStr;
    
    // 枚举类型：需要创建字符串字段
    @Schema(description = "状态")
    @ExcelIgnore
    private Integer status;
    
    @ExcelProperty("状态")
    @Schema(description = "状态")
    private String statusStr;
    
    // 其他类型：添加 @ExcelIgnore
    @Schema(description = "商场ID")
    @ExcelIgnore
    private Long mallId;

    @Schema(description = "活动编码")
    @ExcelIgnore
    private String activityNo;

    // Getters and Setters
    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
        if(startTime != null){
            this.startTimeStr = DateTimeUtil.getLocalDateTimeToStr(startTime, null);
        }
    }

    public String getStartTimeStr() {
        return startTimeStr;
    }

    public void setStartTimeStr(String startTimeStr) {
        this.startTimeStr = startTimeStr;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
        if(endTime != null){
            this.endTimeStr = DateTimeUtil.getLocalDateTimeToStr(endTime, null);
        }
    }

    public String getEndTimeStr() {
        return endTimeStr;
    }

    public void setEndTimeStr(String endTimeStr) {
        this.endTimeStr = endTimeStr;
    }

    public void setStatus(Integer status) {
        this.status = status;
        if(status != null){
            for(InviteStatus inviteStatus : InviteStatus.values()){
                if(inviteStatus.getCode() == status){
                    this.statusStr = inviteStatus.getDescription();
                    break;
                }
            }
        }
    }

    public String getStatusStr() {
        return statusStr;
    }

    public void setStatusStr(String statusStr) {
        this.statusStr = statusStr;
    }

    // 计算属性逻辑在 setter 中实现
    public void setInviteRewardRuleList(List<InviteRewardRuleModelDto> inviteRewardRuleList) {
        this.inviteRewardRuleList = inviteRewardRuleList;
        
        List<String> rewards = new ArrayList<>();
        if (inviteRewardRuleList != null) {
            for (InviteRewardRuleModelDto x : inviteRewardRuleList) {
                if (Boolean.TRUE.equals(x.getIsRewardBonus())) {
                    rewards.add("积分");
                }
                if (Boolean.TRUE.equals(x.getIsRewardCoupon())) {
                    rewards.add("券");
                }
                if (Boolean.TRUE.equals(x.getIsRewardGame())) {
                    rewards.add("抽奖");
                }
                if (Boolean.TRUE.equals(x.getIsRewardTuan())) {
                    rewards.add("团购");
                }
                if (Boolean.TRUE.equals(x.getIsRewardManZeng())) {
                    rewards.add("满赠");
                }
            }
        } else {
            if (Boolean.TRUE.equals(isRewardBonus)) {
                rewards.add("积分");
            }
            if (Boolean.TRUE.equals(isRewardCoupon)) {
                rewards.add("券");
            }
            if (Boolean.TRUE.equals(isRewardGame)) {
                rewards.add("抽奖");
            }
        }
        this.txtRewardContent = String.join("+", rewards.stream().distinct().collect(Collectors.toList()));
    }

    public String getTxtRewardContent() {
        return this.txtRewardContent;
    }

    public void setTxtRewardContent(String txtRewardContent) {
        this.txtRewardContent = txtRewardContent;
    }

    // ... 其他 getters 和 setters
}
```

---

## ✅ 检查清单

转换完成后，逐项验证：

- [ ] 字符串字段直接添加 `@ExcelProperty`，无需额外处理
- [ ] 时间字段添加 `@ExcelIgnore`，创建对应的字符串字段并添加 `@ExcelProperty`
- [ ] 枚举字段添加 `@ExcelIgnore`，创建对应的字符串字段并添加 `@ExcelProperty`
- [ ] 其他类型字段（Long、Boolean、List等）添加 `@ExcelIgnore`
- [ ] 时间字段在 setter 中自动转换为 "yyyy-MM-dd HH:mm:ss" 格式
- [ ] 枚举字段在 setter 中自动转换为描述
- [ ] 计算属性在 setter 或 getter 中实现计算逻辑
- [ ] 使用 `Boolean.TRUE.equals()` 避免 NPE
- [ ] 原有 `@Schema` 注解全部保留
- [ ] 原有 `@JsonFormat` 注解全部保留
- [ ] 添加了必要的导入

---

## 📚 相关文档

- **[dto-conversion.md](dto-conversion.md)** - DTO 基础转换规则
- **[CORE.md](CORE.md)** - 核心规则（四大铁律、类型映射、注解映射）
- **[entity-conversion.md](entity-conversion.md)** - 实体类转换规则

---

**文档版本**: 1.0.0
**创建日期**: 2026-02-10
**适用场景**: Java DTO 类 Excel 导出功能转换