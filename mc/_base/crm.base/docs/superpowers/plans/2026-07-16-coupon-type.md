# 券类型枚举（CouponType）实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 新增 `src/enums/` 目录，承载 `CouponType` 枚举与中文标签映射，并通过模块联邦以 `JDEnums` 入口对外暴露。

**Architecture:** 在 `src/enums/` 下新建 `coupon.ts`（枚举本体 + label 映射）与 `index.ts`（统一 re-export），并在 `vite.config.ts` 的 `federation.exposes` 中追加 `./JDEnums` 入口。不引入测试框架，验证依赖 `vue-tsc -b` 类型检查与 `vite build` 构建。

**Tech Stack:** TypeScript 5.8、Vue 3.5、Vite 4.5、`@phil/vite-plugin-federation` 模块联邦

## Global Constraints

- 枚举成员采用 **PascalCase**（与后端 Java `CouponType` 一一对应）
- 取值严格对齐后端：`None=0, Vouchers=1, DiscountCoupon=2, ExchangeVoucher=3, Coupon=4, ParkingTicket=5, BuyCoupons=6, EntranceVoucher=7`
- 不迁移 `src/http/enum.ts`、不迁移 `src/api/crm/index.ts` 中的 `BusinessType`
- 不提供 `getCouponTypeLabel(value)` 查找函数
- 不引入 `as const` 对象方案，使用 `enum`
- 项目无测试框架，验证方式为 `vue-tsc -b` + `vite build`
- 每个任务结束前必须提交（项目当前分支：`master`）
- 会话规则：禁止执行 `git commit`/`git push`——下面每个任务的 commit 步骤需由**用户手动执行**，实现者只负责 `git add` 暂存并提示用户

---

## File Structure

| 文件 | 责任 | 操作 |
|------|------|------|
| `src/enums/coupon.ts` | 定义 `CouponType` 枚举与 `CouponTypeLabel` 映射 | 新建 |
| `src/enums/index.ts` | 统一 re-export，作为 federation 入口 | 新建 |
| `vite.config.ts` | 在 `federation.exposes` 追加 `./JDEnums` | 修改 |

---

### Task 1: 创建 `src/enums/coupon.ts`

**Files:**
- Create: `src/enums/coupon.ts`

**Interfaces:**
- Produces: `enum CouponType`（0–7）、`const CouponTypeLabel: Record<CouponType, string>`

- [ ] **Step 1: 确认目录不存在**

Run: `ls src/enums 2>&1`
Expected: `ls: src/enums: No such file or directory`

- [ ] **Step 2: 写入 `src/enums/coupon.ts`**

完整内容：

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

- [ ] **Step 3: 类型检查**

Run: `rtk vue-tsc -b`
Expected: 退出码 0，无错误

- [ ] **Step 4: 暂存并请求用户提交**

Run: `rtk git add src/enums/coupon.ts`

然后向用户提示：
> 已暂存 `src/enums/coupon.ts`。请手动执行：
> ```bash
> git commit -m "feat(enums): 新增 CouponType 枚举与中文标签映射"
> ```

---

### Task 2: 创建 `src/enums/index.ts` 作为统一入口

**Files:**
- Create: `src/enums/index.ts`

**Interfaces:**
- Consumes: `CouponType`、`CouponTypeLabel`（来自 Task 1）
- Produces: 模块入口，re-export 全部枚举

- [ ] **Step 1: 写入 `src/enums/index.ts`**

完整内容：

```ts
export * from './coupon';
```

- [ ] **Step 2: 类型检查**

Run: `rtk vue-tsc -b`
Expected: 退出码 0，无错误

- [ ] **Step 3: 暂存并请求用户提交**

Run: `rtk git add src/enums/index.ts`

然后向用户提示：
> 已暂存 `src/enums/index.ts`。请手动执行：
> ```bash
> git commit -m "feat(enums): 新增 enums 模块统一入口 index.ts"
> ```

---

### Task 3: 在 `vite.config.ts` 暴露 `JDEnums` 入口

**Files:**
- Modify: `vite.config.ts:25-37`（`federation.exposes` 对象）

**Interfaces:**
- Consumes: `src/enums/index.ts`（来自 Task 2）
- Produces: 模块联邦入口 `crm-base/JDEnums`，供其他微前端 `import('crm-base/JDEnums')` 使用

- [ ] **Step 1: 读取 `vite.config.ts` 当前 exposes 配置**

Run: `rtk read vite.config.ts`
Expected: 看到 `exposes` 对象包含 `./JDHttp`、`./JDTable`、`./JDForm`、`./JDButton`、`./JDModal`、`./JDPage`、`./JDMenu`、`./JDHooks`、`./MpLayout`、`./JDUtils`、`./JDProjectSelector`，最后一项是 `'./JDProjectSelector': './src/components/jd-business/jd-project-selector/jd-project-selector.vue'`。

- [ ] **Step 2: 在 exposes 中追加 `./JDEnums`**

定位到 `vite.config.ts` 中这一行（约第 36 行）：

```ts
        './JDProjectSelector': './src/components/jd-business/jd-project-selector/jd-project-selector.vue'
```

将其替换为：

```ts
        './JDProjectSelector': './src/components/jd-business/jd-project-selector/jd-project-selector.vue',
        './JDEnums': './src/enums/index.ts'
```

注意：原行末尾没有逗号，替换后需补逗号；新行末尾不加分号（与现有风格一致）。

- [ ] **Step 3: 类型检查 + 构建验证**

Run: `rtk vue-tsc -b`
Expected: 退出码 0

Run: `rtk vite build`
Expected: 构建成功，输出中可见 `remoteEntry.js`，且无 `JDEnums` 相关报错

- [ ] **Step 4: 验证构建产物包含 JDEnums 入口**

Run: `grep -o 'JDEnums' dist/assets/remoteEntry.js | head -1`
Expected: 输出 `JDEnums`（证明入口已暴露）

如果 `dist/assets/remoteEntry.js` 路径不存在，用 `find dist -name 'remoteEntry.js' -print` 定位后重试。

- [ ] **Step 5: 暂存并请求用户提交**

Run: `rtk git add vite.config.ts`

然后向用户提示：
> 已暂存 `vite.config.ts`。请手动执行：
> ```bash
> git commit -m "feat(federation): 暴露 JDEnums 入口供其他微前端消费"
> ```

---

## Self-Review

**1. Spec coverage：**
- §4 目录结构（`src/enums/coupon.ts` + `index.ts`）→ Task 1 + Task 2 ✓
- §5.1 `coupon.ts` 内容（枚举 + label 映射，取值 0–7，PascalCase）→ Task 1 ✓
- §5.2 `index.ts` re-export → Task 2 ✓
- §7 模块联邦暴露 `./JDEnums` → Task 3 ✓
- §9 验证（`vue-tsc -b` + `vite build` + 产物含 JDEnums）→ Task 3 Step 3/4 ✓
- §3 YAGNI（不迁移 http/enum.ts、不迁移 BusinessType、不加查找函数）→ 计划中均未涉及 ✓

**2. Placeholder scan：** 无 TBD/TODO，所有代码块均为完整可执行内容。

**3. Type consistency：** `CouponType` 与 `CouponTypeLabel` 在 Task 1 定义、Task 2 re-export、Task 3 通过入口暴露，命名与签名一致。`vite.config.ts` 修改保留现有缩进（8 空格）与无分号风格。
