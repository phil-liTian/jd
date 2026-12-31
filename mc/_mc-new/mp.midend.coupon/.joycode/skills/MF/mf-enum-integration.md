---
name: mf-enum-integration
description: >
  接入模块联邦(MF)远端枚举的标准指南。当用户需要从 crm.base 基座消费指定类型的业务枚举
  （如 CouponType、券状态、会员类型等）时使用此 skill，按既定流程完成类型声明、引用和使用�
  当用户提到接入 MF 枚举、使用远端枚举、从 remoteApp 引入枚举、模块联邦枚举时应激活此 skill。
---

# MF 枚举接入指南

- 适用范围：通过模块联邦消费 `crm.base` 基座 `./JDEnums` 导出的业务枚举
- 触发场景：当用户需要在当前项目中接入/使用 MF 远端提供的指定类型枚举时
- 前置依赖：`vite.config.ts` 已配置 `remotes.remoteApp`

## 1. 接入流程

按以下步骤完成指定枚举类型的接入：

### 步骤 1：声明模块类型（`src/types/remoteApp.d.ts`）

在类型声明文件中追加 `remoteApp/JDEnums` 模块声明（如已存在则跳过）：

```ts
declare module 'remoteApp/JDEnums' {
  // 枚举本体
  export enum <EnumName> {
    <Member1> = <value1>,
    <Member2> = <value2>,
    // ...
  }
  // 中文标签映射
  export const <EnumName>Label: Record<<EnumName>, string>;
  // 下拉选项数组（已过滤占位值）
  export const <EnumName>Options: Array<{ label: string; value: <EnumName> }>;
}
```

**命名约定**：

- 枚举名：PascalCase，与后端 Java 枚举类名一致（如 `CouponType`）
- 标签映射：`<EnumName>Label`
- 选项数组：`<EnumName>Options`

### 步骤 2：在视图/业务文件中引用

#### 异步引用（推荐用于按需加载）

```ts
const { <EnumName>, <EnumName>Label, <EnumName>Options } = await import('remoteApp/JDEnums');
```

#### 静态类型引入（用于类型注解）

```ts
import type { <EnumName> } from 'remoteApp/JDEnums';
```

### 步骤 3：典型用法

#### 下拉选择器

```vue
<template>
  <el-select v-model="form.type" placeholder="请选择">
    <el-option
      v-for="item in <EnumName>Options"
      :key="item.value"
      :label="item.label"
      :value="item.value"
    />
  </el-select>
</template>

<script setup lang="ts">
  import { ref } from 'vue';
  import { <EnumName>, <EnumName>Options } from 'remoteApp/JDEnums';

  const form = ref<{ type: <EnumName> | undefined }>({ type: undefined });
</script>
```

#### 表格列标签展示

```vue
<template>
  <el-table-column label="类型">
    <template #default="{ row }">
      {{ <EnumName>Label[row.type as <EnumName>] }}
    </template>
  </el-table-column>
</template>

<script setup lang="ts">
import { <EnumName>, <EnumName>Label } from 'remoteApp/JDEnums';
</script>
```

#### 业务逻辑判断

```ts
import { <EnumName> } from 'remoteApp/JDEnums';

function isSomeCondition(type: <EnumName>): boolean {
  return [<EnumName>.<Member1>, <EnumName>.<Member2>].includes(type);
}
```

## 2. 可接入的枚举类型

参照 `enum.md` 中「枚举清单」部分，当前已提供的枚举类型包括：

| 枚举名       | 说明          | 三件套                                                 |
| ------------ | ------------- | ------------------------------------------------------ |
| `CouponType` | 券类型（0-7） | `CouponType` / `CouponTypeLabel` / `CouponTypeOptions` |

> 新增枚举由基座侧维护，消费端只需声明类型并引用即可。

## 3. 注意事项

1. **不要本地定义重复枚举**：既然基座已通过 MF 暴露枚举，消费端不应在 `src/enums/` 或 `constants.ts` 中重复定义同一枚举的数值映射
2. **类型声明必须同步**：`remoteApp.d.ts` 中的枚举成员/取值必须与基座实际导出严格一致，跟随基座版本更新
3. **占位值处理**：`Options` 数组已在基座侧过滤占位值（如 `CouponType.None`），消费端直接使用无需二次过滤
4. **模块加载时机**：异步 `import()` 方式在运行时才加载远端模块，适合非首屏场景；首屏关键路径建议在入口预加载
5. **开发环境 remoteApp 地址**：确保 `vite.config.ts` 中 `remotes.remoteApp` 指向正确的基座地址（本地开发 / 测试环境 / 生产环境）

## 4. 完整接入检查清单

- [ ] `src/types/remoteApp.d.ts` 已声明 `remoteApp/JDEnums` 模块及所需枚举类型
- [ ] 业务代码中通过 `import` 或 `await import()` 从 `remoteApp/JDEnums` 引用
- [ ] 未在本地重复定义同一枚举的数值常量
- [ ] TypeScript 编译无错误
- [ ] 开发环境可正常从远端加载枚举值
