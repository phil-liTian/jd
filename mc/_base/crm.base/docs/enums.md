# JDEnums 业务枚举使用指南

- 适用范围：`crm.base` 微前端基座及其消费方
- 出口：模块联邦 `./JDEnums` → `src/enums/index.ts`
- 维护者：新增业务枚举时，请同步更新本文档

## 1. 设计原则

- `src/enums/` 仅承载**对后端枚举的 TS 映射**，与后端 Java 枚举名、取值严格一致，请勿随意调整
- 枚举成员采用 **PascalCase**（如 `CouponType.Vouchers`），与后端枚举一一对应，便于跨端搜索与对照
- 每个枚举提供三件套：枚举本体、中文标签映射、下拉选项数组
- HTTP 框架级枚举（`ResultEnum` / `RequestEnum` / `ContentTypeEnum`）不放此处，仍由 `src/http/enum.ts` 维护

## 2. 目录结构

```
src/enums/
├── coupon.ts   # CouponType + CouponTypeLabel + CouponTypeOptions
└── index.ts    # 统一 re-export
```

新增其他业务枚举（如券状态、会员类型等）按 `<topic>.ts` 追加，并在 `index.ts` 中 `export * from './<topic>'`。

## 3. 枚举清单

### 3.1 CouponType 券类型

- 对应后端：`com.mallcoo.coupon.enums.CouponType`
- 取值范围：0–7

| 值 | 枚举名 | 中文标签 |
|----|--------|----------|
| 0 | `None` | 无意义的（占位，防止序列化报错，不应出现在业务中） |
| 1 | `Vouchers` | 代金券 |
| 2 | `DiscountCoupon` | 折扣券 |
| 3 | `ExchangeVoucher` | 兑换券 |
| 4 | `Coupon` | 优惠券 |
| 5 | `ParkingTicket` | 停车券 |
| 6 | `BuyCoupons` | 团购券 |
| 7 | `EntranceVoucher` | 入场券 |

**导出物**

| 名称 | 类型 | 说明 |
|------|------|------|
| `CouponType` | `enum` | 枚举本体，业务逻辑判断用 |
| `CouponTypeLabel` | `Record<CouponType, string>` | 枚举值 → 中文标签，UI 展示用 |
| `CouponTypeOptions` | `{ label: string; value: CouponType }[]` | 下拉选项数组，已过滤 `None`，可直接喂给 `el-select` 等 |

## 4. 引用方式

### 4.1 基座内部（crm.base）

```ts
import { CouponType, CouponTypeLabel, CouponTypeOptions } from '@/enums';
```

### 4.2 其他微前端应用（通过模块联邦）

```ts
// 异步引用
const { CouponType, CouponTypeLabel, CouponTypeOptions } = await import('remoteApp/JDEnums');
```

```ts
// 类型引入（需在 d.ts 中声明模块，例如 declare module 'remoteApp/JDEnums'）
import type { CouponType } from 'remoteApp/JDEnums';
```

## 5. 典型用法

### 5.1 下拉选择器

```vue
<template>
  <el-select v-model="form.type" placeholder="请选择券类型">
    <el-option
      v-for="item in CouponTypeOptions"
      :key="item.value"
      :label="item.label"
      :value="item.value"
    />
  </el-select>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import { CouponType, CouponTypeOptions } from 'remoteApp/enums';

const form = ref<{ type: CouponType | undefined }>({ type: undefined });
</script>
```

### 5.2 根据枚举值展示中文标签

```vue
<template>
  <el-table-column label="券类型">
    <template #default="{ row }">
      {{ CouponTypeLabel[row.type as CouponType] }}
    </template>
  </el-table-column>
</template>

<script setup lang="ts">
import { CouponType, CouponTypeLabel } from '@/enums';
</script>
```

### 5.3 业务逻辑分支判断

```ts
import { CouponType } from '@/enums';

function canApplyDiscount(type: CouponType): boolean {
  return [CouponType.Vouchers, CouponType.DiscountCoupon, CouponType.Coupon].includes(type);
}
```

### 5.4 反向查找（标签 → 值，用于后端返回字符串的场景）

```ts
import { CouponType, CouponTypeLabel } from '@/enums';

function parseCouponType(label: string): CouponType | undefined {
  const entry = (Object.entries(CouponTypeLabel) as [string, string][])
    .find(([, v]) => v === label);
  return entry ? (Number(entry[0]) as CouponType) : undefined;
}
```

## 6. 维护守则

1. **新增枚举**：在 `src/enums/` 下新建 `<topic>.ts`，导出 `枚举本体` + `Label 映射` + `Options 数组` 三件套，并在 `index.ts` 中 re-export
2. **更新文档**：在本文档「3. 枚举清单」中追加小节，列出取值表与导出物
3. **取值对齐**：枚举值必须与后端 Java 枚举严格一致，禁止前端单方面调整取值或顺序
4. **命名风格**：保持 PascalCase，与后端枚举名一一对应
5. **占位值处理**：类似 `CouponType.None` 这种"为防止序列化报错"的占位值，**不放入** `Options` 数组，但需保留在枚举本体与 `Label` 映射中

## 7. 相关入口

- 模块联邦入口：`vite.config.ts` 中 `federation.exposes['./JDEnums']`
- 设计文档：`docs/superpowers/specs/2026-07-16-coupon-type-design.md`
