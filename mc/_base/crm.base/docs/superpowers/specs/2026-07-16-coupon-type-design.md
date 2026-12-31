# 券类型枚举（CouponType）暴露设计

- 日期：2026-07-16
- 范围：`crm.base` 微前端基座
- 状态：已确认，待实现

## 1. 背景与目标

后端 Java 存在券类型枚举 `CouponType`，取值从 0 到 7，对应代金券、折扣券、兑换券等多种券类型。前端目前没有统一的枚举定义，存在以下问题：

- 各组件硬编码数字字面量（如 `1`、`2`），语义不清
- 中文标签散落在各处，修改时容易遗漏
- 其他微前端应用如需使用同类枚举，只能复制粘贴

本次目标：新增 `src/enums/` 目录作为"对外暴露的业务枚举"集中承载点，首个枚举为 `CouponType`，并通过模块联邦以 `JDEnums` 入口暴露给其他微前端。

## 2. 需求

- 取值与后端 `CouponType` 严格一致（0–7）
- 同时暴露枚举本体与中文标签映射，UI 可直接使用
- 通过 federation `./JDEnums` 入口供其他应用消费
- 文件结构可扩展，未来新增其他业务枚举无需重新组织

## 3. 不做的事（YAGNI）

- 不迁移 `src/http/enum.ts`：HTTP 框架级枚举（ResultEnum / RequestEnum / ContentTypeEnum），与业务枚举职责不同
- 不迁移 `src/api/crm/index.ts` 中的 `BusinessType`：避免改动扩散到业务 API 文件；如后续需要统一对外暴露，再单独评估
- 不提供 `getCouponTypeLabel(value)` 查找函数：`CouponTypeLabel[value]` 已足够，避免过度抽象
- 不引入 `as const` 对象方案：保持与项目现有 `enum` 风格一致

## 4. 目录结构

```
src/enums/
├── coupon.ts      # CouponType 枚举 + CouponTypeLabel 映射
└── index.ts       # 统一 re-export
```

未来新增其他业务枚举（如券状态、其他业务枚举）按 `<topic>.ts` 追加，并在 `index.ts` 中 re-export。

## 5. 文件设计

### 5.1 `src/enums/coupon.ts`

```ts
/**
 * 券类型枚举
 * 取值与后端 CouponType 保持严格一致，请勿随意调整
 */
export enum CouponType {
  /** 无意义的，防止某些序列化工具在序列化时报错 */
  None = 0,
  /** 代金券 */
  Vouchers = 1,
  /** 折扣券 */
  DiscountCoupon = 2,
  /** 兑换券 */
  ExchangeVoucher = 3,
  /** 优惠券 */
  Coupon = 4,
  /** 停车券 */
  ParkingTicket = 5,
  /** 团购券 */
  BuyCoupons = 6,
  /** 入场券 */
  EntranceVoucher = 7,
}

/**
 * 券类型 → 中文标签
 * 用于 UI 直接展示，避免散落在各组件中硬编码
 */
export const CouponTypeLabel: Record<CouponType, string> = {
  [CouponType.None]: '无意义的',
  [CouponType.Vouchers]: '代金券',
  [CouponType.DiscountCoupon]: '折扣券',
  [CouponType.ExchangeVoucher]: '兑换券',
  [CouponType.Coupon]: '优惠券',
  [CouponType.ParkingTicket]: '停车券',
  [CouponType.BuyCoupons]: '团购券',
  [CouponType.EntranceVoucher]: '入场券',
};
```

### 5.2 `src/enums/index.ts`

```ts
export * from './coupon';
```

## 6. 命名风格说明

枚举成员采用 **PascalCase**（如 `Vouchers`、`DiscountCoupon`），与后端 Java 枚举名一一对应，便于跨端对照与排查。

这与项目内现有的 `BusinessType`（SCREAMING_SNAKE_CASE）风格不同。权衡：

- 跨端一致性收益更大：后端 `CouponType.Vouchers` ↔ 前端 `CouponType.Vouchers`，搜索与对照零成本
- 本目录专门承担"对后端枚举的 TS 映射"职责，内部风格自洽即可，不强制与项目其他枚举一致

## 7. 模块联邦暴露

在 `vite.config.ts` 的 `federation.exposes` 中新增一行：

```ts
'./JDEnums': './src/enums/index.ts',
```

其他微前端应用通过 `import('crm-base/JDEnums')` 即可获取 `CouponType` 与 `CouponTypeLabel`。

与现有 `JDHttp` / `JDTable` / `JDForm` / `JDUtils` / `JDHooks` 等入口的命名模式一致。

## 8. 影响面

- 新增 2 个文件：`src/enums/coupon.ts`、`src/enums/index.ts`
- 修改 1 个文件：`vite.config.ts`（新增 1 行 exposes 配置）
- 不修改任何现有组件 / API / 工具代码
- 不影响构建产物结构（federation 会自动处理新入口）
- 不影响其他微前端应用的现有引用

## 9. 验证

- `vue-tsc -b` 类型检查通过
- `vite build` 构建通过
- 构建产物 `dist/assets/remoteEntry.js` 中包含 `JDEnums` 入口
- 其他微前端应用 `import('crm-base/JDEnums')` 可正常获取 `CouponType` 与 `CouponTypeLabel`
