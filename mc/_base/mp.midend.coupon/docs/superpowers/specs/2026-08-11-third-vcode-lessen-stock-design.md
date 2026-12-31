# 第三方券可用库存仅可减少 — 设计

## 目标

在券模板列表（`couponTemplate/List`）中，允许第三方券（`isThirdVCode === true`）点击「可用库存」进行调整；调整**仅支持减少、不支持新增**，调用 `POST /CardVoucher/V2/lessenstorecount`。非第三方券逻辑保持不变。

## 不做

- 不改变非三方券的 `adjuststock` 增/减能力与入参。
- 不做批量减库存、编辑页库存改动。
- 不改菜单 / 路由。

## 决策摘要

| 项         | 结论                                                                             |
| ---------- | -------------------------------------------------------------------------------- |
| 可点条件   | `ruleStatus !== DELETED`（三方与非三方一致）                                     |
| 弹窗       | 复用现有「更新库存」弹窗                                                         |
| 三方弹窗   | 隐藏「新增」，强制「减少」                                                       |
| 三方接口   | `POST /api/mpv-coupon/CardVoucher/V2/lessenstorecount`，body `{ ruleNo, count }` |
| 非三方接口 | 仍为 `CardVoucher/V2/adjuststock`，`{ ruleNo, quantity, adjustType }`            |
| 减少数量   | `min=1`；若存在可用库存则 `max = storeOverCount`                                 |

## 现状

- 可用库存列：仅 `!isThirdVCode && ruleStatus !== DELETED` 可点（`List.vue`）。
- 弹窗：调整方式「新增 / 减少」+ 数量，提交 `adjustStock`。

## 交互

1. 列表「可用库存」：非删除状态均可点（含三方）；删除状态仍为纯文本。
2. 打开弹窗时：
   - 非三方：默认 `adjustType = 1`（新增），展示「新增」「减少」。
   - 三方：强制 `adjustType = 2`（减少），隐藏「新增」单选项。
3. 确认提交：
   - 非三方 → `adjustStock`。
   - 三方 → `lessenThirdVCodeStoreCount({ ruleNo, count: quantity })`。
4. 成功后提示、关弹窗、刷新列表；失败 `ElMessage.error`。

## 接口

**减少第三方 VCode 库存（V2）**

- Path: `POST /CardVoucher/V2/lessenstorecount`
- Body: `{ ruleNo: string; count: number }`（`count` 为正整数）
- 响应：现有双层解包；`bizCode === 1` 成功（`data` 为 integer，前端可忽略）

在 `src/apis/couponTemplate/index.ts` 新增：

```ts
export function lessenThirdVCodeStoreCount(data: {
  ruleNo: string;
  count: number;
}): Promise<number> {
  return couponPost('CardVoucher/V2/lessenstorecount', data);
}
```

## 代码改动面

| 文件                                                                          | 改动                                                                     |
| ----------------------------------------------------------------------------- | ------------------------------------------------------------------------ |
| `src/views/couponTemplate/List.vue`                                           | 可点条件；弹窗按 `isThirdVCode` 隐藏新增；提交分支；打开时重置三方为减少 |
| `src/apis/couponTemplate/index.ts`                                            | 新增 `lessenThirdVCodeStoreCount`                                        |
| `src/apis/couponTemplate/__tests__/`（若已有 stock 测则扩展，否则补最小用例） | 断言三方走 lessen 路径 / 非三方仍 adjust                                 |
| `docs/knowledge/coupon-template/coupon-list-logic.md`                         | 记录可用库存可点规则与三方仅减                                           |

## 验收

1. 非删除的三方券：可用库存可点 → 弹窗无「新增」、只能减少 → 成功后列表刷新。
2. 删除状态的三方券：可用库存不可点。
3. 非三方券：增/减与现网一致，仍调 `adjuststock`。
4. 减少数量不能小于 1；有可用库存时不能超过可用库存。
