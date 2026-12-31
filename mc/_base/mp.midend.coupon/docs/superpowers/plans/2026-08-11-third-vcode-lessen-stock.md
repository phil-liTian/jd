# Third-party VCode Stock Decrease Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Allow third-party coupon templates on the list page to decrease available stock via `lessenstorecount`; non-third-party adjust-stock behavior unchanged.

**Architecture:** Reuse the existing「更新库存」dialog in `List.vue`. When `isThirdVCode`, hide「新增」, force decrease, and call a new API wrapper. Non-third continues to call `adjustStock`. Document the clickability rule in knowledge docs.

**Tech Stack:** Vue 3.5, TypeScript 5.9, Element Plus, Vitest, pnpm

## Global Constraints

- Spec: `docs/superpowers/specs/2026-08-11-third-vcode-lessen-stock-design.md`
- Third-party submit path: `POST /api/mpv-coupon/CardVoucher/V2/lessenstorecount` with `{ ruleNo, count }`
- Non-third path remains: `POST /api/mpv-coupon/CardVoucher/V2/adjuststock` with `{ ruleNo, quantity, adjustType }`
- Clickable when `ruleStatus !== DELETED` (same for third and non-third)
- Dialog reuse: hide「新增」for third-party; force decrease
- Quantity: `min=1`; `max = storeOverCount` when available stock is a positive number
- Do not git commit (repo rule: user commits)
- Prefer `npx vitest run <file>` if `pnpm test` hits prepare-hook failures

## File Structure

| File                                                         | Responsibility                              |
| ------------------------------------------------------------ | ------------------------------------------- |
| `src/apis/couponTemplate/index.ts`                           | Add `lessenThirdVCodeStoreCount`            |
| `src/apis/couponTemplate/__tests__/lessenStoreCount.spec.ts` | API unit tests                              |
| `src/views/couponTemplate/List.vue`                          | Clickability, dialog branch, submit routing |
| `docs/knowledge/coupon-template/coupon-list-logic.md`        | Document stock click + third-only-decrease  |

---

### Task 1: API `lessenThirdVCodeStoreCount` + tests

**Files:**

- Modify: `src/apis/couponTemplate/index.ts` (after `adjustStock`)
- Create: `src/apis/couponTemplate/__tests__/lessenStoreCount.spec.ts`

**Interfaces:**

- Produces: `lessenThirdVCodeStoreCount(data: { ruleNo: string; count: number }): Promise<number>`

- [ ] **Step 1: Write the failing test**

Create `src/apis/couponTemplate/__tests__/lessenStoreCount.spec.ts`:

```ts
import { beforeEach, describe, expect, it, vi } from 'vitest';

vi.mock('@/apis/index', () => ({
  defHttp: { post: vi.fn() },
}));

import { defHttp } from '@/apis/index';
import { lessenThirdVCodeStoreCount } from '../index';

describe('lessenThirdVCodeStoreCount', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('POST CardVoucher/V2/lessenstorecount with ruleNo and count', async () => {
    vi.mocked(defHttp.post).mockResolvedValue({
      d: { bizCode: 1, msg: null, data: 5 },
    });

    const result = await lessenThirdVCodeStoreCount({ ruleNo: 'R001', count: 3 });

    expect(defHttp.post).toHaveBeenCalledWith({
      url: '/api/mpv-coupon/CardVoucher/V2/lessenstorecount',
      data: { ruleNo: 'R001', count: 3 },
    });
    expect(result).toBe(5);
  });

  it('bizCode !== 1 throws with msg', async () => {
    vi.mocked(defHttp.post).mockResolvedValue({
      d: { bizCode: 0, msg: '库存不足', data: null },
    });
    await expect(lessenThirdVCodeStoreCount({ ruleNo: 'R001', count: 99 })).rejects.toThrow(
      '库存不足'
    );
  });
});
```

- [ ] **Step 2: Run test to verify it fails**

```powershell
npx vitest run src/apis/couponTemplate/__tests__/lessenStoreCount.spec.ts
```

Expected: FAIL — `lessenThirdVCodeStoreCount` is not exported / not a function.

- [ ] **Step 3: Implement API**

In `src/apis/couponTemplate/index.ts`, immediately after `adjustStock`:

```ts
/** 减少第三方 VCode 库存（V2） */
export function lessenThirdVCodeStoreCount(data: {
  ruleNo: string;
  count: number;
}): Promise<number> {
  return couponPost('CardVoucher/V2/lessenstorecount', data);
}
```

Do not change `adjustStock`.

- [ ] **Step 4: Run test to verify it passes**

```powershell
npx vitest run src/apis/couponTemplate/__tests__/lessenStoreCount.spec.ts
```

Expected: PASS (2 tests).

- [ ] **Step 5: Skip commit** (working-tree only; user commits later)

---

### Task 2: List.vue dialog branch + knowledge

**Files:**

- Modify: `src/views/couponTemplate/List.vue`
- Modify: `docs/knowledge/coupon-template/coupon-list-logic.md`

**Interfaces:**

- Consumes: `lessenThirdVCodeStoreCount` from `@a/couponTemplate` (auto-import or existing pattern alongside `adjustStock`)
- Produces: updated list UX per spec

- [ ] **Step 1: Update available-stock column clickability**

Replace the `v-if` on the stock link (currently `!row.isThirdVCode && row.ruleStatus !== RULE_STATUS.DELETED`) with:

```vue
<el-link
  v-if="row.ruleStatus !== RULE_STATUS.DELETED"
  type="primary"
  :underline="false"
  @click="handleStockDetail(row)"
>{{ row.storeOverCount ?? '-' }}</el-link>
<span v-else>{{ row.storeOverCount ?? '-' }}</span>
```

- [ ] **Step 2: Update dialog — hide「新增」for third-party; bind max**

In the dialog template, change the adjust-type radios and quantity input:

```vue
<el-form-item label="调整方式">
  <el-radio-group v-model="stockForm.adjustType">
    <el-radio v-if="!stockDialogRow?.isThirdVCode" :value="1">新增</el-radio>
    <el-radio :value="2">减少</el-radio>
  </el-radio-group>
</el-form-item>
<el-form-item label="数量">
  <el-input-number
    v-model="stockForm.quantity"
    :min="1"
    :max="stockQuantityMax"
    :step="1"
    controls-position="right"
  />
</el-form-item>
```

Add computed near stock dialog state:

```ts
const stockQuantityMax = computed(() => {
  const over = stockDialogRow.value?.storeOverCount;
  if (typeof over === 'number' && over > 0) return over;
  return undefined;
});
```

- [ ] **Step 3: Open / reset form — force decrease for third-party**

Update `handleStockDetail` and `resetStockForm`:

```ts
function handleStockDetail(row: VoucherListItem) {
  stockDialogRow.value = row;
  stockForm.adjustType = row.isThirdVCode ? 2 : 1;
  stockForm.quantity = 1;
  stockDialogVisible.value = true;
}

function resetStockForm() {
  stockForm.adjustType = stockDialogRow.value?.isThirdVCode ? 2 : 1;
  stockForm.quantity = 1;
}
```

- [ ] **Step 4: Branch submit**

Replace `handleAdjustStock` body:

```ts
async function handleAdjustStock() {
  if (!stockDialogRow.value) return;
  const row = stockDialogRow.value;
  if (stockForm.quantity < 1) {
    ElMessage.warning('数量须为正整数');
    return;
  }
  if (
    typeof row.storeOverCount === 'number' &&
    stockForm.adjustType === 2 &&
    stockForm.quantity > row.storeOverCount
  ) {
    ElMessage.warning('减少数量不能超过可用库存');
    return;
  }
  stockSubmitting.value = true;
  try {
    if (row.isThirdVCode) {
      await lessenThirdVCodeStoreCount({
        ruleNo: row.ruleNo,
        count: stockForm.quantity,
      });
    } else {
      await adjustStock({
        ruleNo: row.ruleNo,
        quantity: stockForm.quantity,
        adjustType: stockForm.adjustType,
      });
    }
    ElMessage.success('库存调整成功');
    stockDialogVisible.value = false;
    fetchList();
  } catch (e: unknown) {
    ElMessage.error(e instanceof Error ? e.message : '库存调整失败');
  } finally {
    stockSubmitting.value = false;
  }
}
```

Ensure `lessenThirdVCodeStoreCount` resolves via AutoImport (same as `adjustStock`). If the script already imports APIs explicitly, add the named import from `@/apis/couponTemplate` or `@a/couponTemplate` to match the file's current style.

- [ ] **Step 5: Update knowledge doc**

Append to `docs/knowledge/coupon-template/coupon-list-logic.md` (after 操作按钮 visible section, or as a new section):

```md
## 可用库存调整

| 券类型     | 可点条件                 | 弹窗               | 接口                                                                 |
| ---------- | ------------------------ | ------------------ | -------------------------------------------------------------------- |
| 非第三方券 | `ruleStatus !== DELETED` | 新增 / 减少        | `CardVoucher/V2/adjuststock`（`ruleNo` / `quantity` / `adjustType`） |
| 第三方券   | `ruleStatus !== DELETED` | 仅减少（隐藏新增） | `CardVoucher/V2/lessenstorecount`（`ruleNo` / `count`）              |

- 删除状态：可用库存为纯文本，不可点。
- 减少数量：`min=1`；有可用库存时不得超过 `storeOverCount`。
- 代码：`List.vue` → `handleStockDetail` / `handleAdjustStock`；API：`adjustStock` / `lessenThirdVCodeStoreCount`。
```

Also update `docs/architecture/coupon-list-logic.md` **only if** it is a real file that mirrors this knowledge doc; CLAUDE.md references `docs/architecture/coupon-list-logic.md` — if missing, knowledge path above is the source of truth already edited in-repo.

- [ ] **Step 6: Verify**

```powershell
npx vitest run src/apis/couponTemplate/__tests__/lessenStoreCount.spec.ts
```

Expected: PASS.

Manual smoke (optional): open list → third-party non-deleted row → click 可用库存 → only「减少」→ confirm calls lessen API.

- [ ] **Step 7: Skip commit**

---

## Self-Review (plan author)

| Spec requirement                  | Task                      |
| --------------------------------- | ------------------------- |
| Third clickable when non-deleted  | Task 2 Step 1             |
| Reuse dialog; hide 新增 for third | Task 2 Step 2–3           |
| lessenstorecount for third        | Task 1 + Task 2 Step 4    |
| Non-third unchanged adjuststock   | Task 2 Step 4 else branch |
| quantity min/max                  | Task 2 Steps 2 & 4        |
| knowledge doc                     | Task 2 Step 5             |

No placeholders. Function name consistent: `lessenThirdVCodeStoreCount`.
