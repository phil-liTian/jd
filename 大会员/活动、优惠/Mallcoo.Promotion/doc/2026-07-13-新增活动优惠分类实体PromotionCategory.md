# 新增活动优惠分类实体 PromotionCategory

**日期：** 2026-07-13
**分支：** 2026
**修改模块：** 活动实体（Mc.Promotion.ActivityEntity）

## 修改原因

`PromotionOrder` 同级目录下缺少与 `Mc.Mall.Entity.PromotionCategory` 对应的活动优惠分类实体，需新增 `PromotionCategory` 实体类，便于后续在活动模块中以继承方式扩展分类字段，保持与 `Promotion`、`PromotionOrder`、`PromotionSign` 一致的实体组织方式。

## 修改内容

在 `Mc.Promotion.ActivityEntity` 命名空间下新增 `PromotionCategory` 实体类，继承自 `Mc.Mall.Entity.PromotionCategory`，并标注 `[Serializable]` 与 `[BsonIgnoreExtraElements]` 特性。新增 `IsOpenActFilterTag` 字段，表示活动筛选项标签开关，默认 `false`。

```csharp
/// <summary>
/// 活动优惠分类
/// </summary>
[Serializable]
[BsonIgnoreExtraElements]
public class PromotionCategory : Mc.Mall.Entity.PromotionCategory
{
    /// <summary>
    /// 活动筛选项标签开关
    /// </summary>
    public bool IsOpenActFilterTag { get; set; } = false;
}
```

## 涉及文件

- `source-net6/Mc.Promotion.Entity/Mc.Promotion.ActivityEntity/PromotionCategory.cs`（新增）
  - 与 `PromotionOrder.cs`、`Promotion.cs`、`PromotionSign.cs` 同级目录

## 测试建议

- 编译 `Mc.Promotion.ActivityEntity` 项目，确认新增实体可正常引用 `Mc.Mall.Entity.PromotionCategory` 基类。
- 后续如需扩展分类字段，可在该实体内追加属性，并配合仓储层（`PromotionCategoryRepo`）使用。
