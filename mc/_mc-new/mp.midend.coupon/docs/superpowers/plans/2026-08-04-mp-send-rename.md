# mpSend Full Rename Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Fully rename remaining `batch-issue` / `BatchIssue*` identifiers to `mpSend` / `MpSend*` across APIs, types, routes, constants, CSS, and tests.

**Architecture:** Mechanical rename with no compatibility aliases. Keep page paths `/mpSend/List` and `/mpSend/Detail`. Keep backend HTTP contracts unchanged. AutoImport and typed-router artifacts regenerate via build/dev.

**Tech Stack:** Vue 3.5, TypeScript 5.9, Vitest, unplugin-vue-router, pnpm AutoImport

## Global Constraints

- No old-name re-exports (`BatchIssue*`, `@/apis/batch-issue`, `@/types/batch-issue`).
- Do not change backend URLs or request/response field names (`MPPICRID`, `PutInInfoList`, etc.).
- Do not change page paths `/mpSend/List`, `/mpSend/Detail`.
- Do not git commit (repo rule: user commits).
- Spec: `docs/superpowers/specs/2026-08-04-mp-send-rename-design.md`

## File Structure

| File                                                | Responsibility                              |
| --------------------------------------------------- | ------------------------------------------- |
| `src/types/mpSend.ts`                               | Domain DTOs (renamed from `batch-issue.ts`) |
| `src/apis/mpSend/index.ts`                          | HTTP wrappers + transforms                  |
| `src/apis/mpSend/__tests__/index.spec.ts`           | API unit tests                              |
| `src/views/mpSend/constants.ts`                     | Put-in state enums/maps                     |
| `src/views/mpSend/List.vue`                         | List + editor; route name `MpSendList`      |
| `src/views/mpSend/Detail.vue`                       | Detail page; route name `MpSendDetail`      |
| `src/views/mpSend/__tests__/*`                      | Page/constant tests                         |
| `typed-router.d.ts` / `src/types/auto-imports.d.ts` | Regenerated artifacts                       |

---

### Task 1: Rename types + API module

**Files:**

- Move: `src/types/batch-issue.ts` → `src/types/mpSend.ts`
- Move: `src/apis/batch-issue/` → `src/apis/mpSend/`
- Modify: all identifiers inside those files per mapping below
- Modify: `src/apis/mpSend/__tests__/index.spec.ts` imports/describe/names

**Interfaces:**

- Produces: `@/types/mpSend` exports `MpSend*` types; `@/apis/mpSend` exports `listMpSends`, `saveMpSend`, `importMpSendRecipients`, `removeMpSendCoupon`, `joinMpSendQueue`, `getMpSendRule`, `getCouponRuleState`, `getMpSendCouponCount`, `listMpSendDetails`, `exportMpSendDetails`, `removeMpSendRecipient`, `removeAllMpSendRecipients`, `removeMpSendPutInCoupon`

**Rename map (apply everywhere in moved files):**

Types: `BatchIssueListParams`→`MpSendListParams`, `BatchIssueTask`→`MpSendTask`, `BatchIssueListResult`→`MpSendListResult`, `BatchIssueCoupon`→`MpSendCoupon`, `BatchIssueRecipient`→`MpSendRecipient`, `ImportBatchIssueRecipientsParams`→`ImportMpSendRecipientsParams`, `ImportedBatchIssueRecipient`→`ImportedMpSendRecipient`, `SaveBatchIssueParams`→`SaveMpSendParams`, `BatchIssueRule`→`MpSendRule`, `BatchIssueDetailParams`→`MpSendDetailParams`, `BatchIssueDetail`→`MpSendDetail`, `BatchIssueDetailResult`→`MpSendDetailResult`, `ExportBatchIssueParams`→`ExportMpSendParams`

Functions: `listBatchIssues`→`listMpSends`, `saveBatchIssue`→`saveMpSend`, `importBatchIssueRecipients`→`importMpSendRecipients`, `removeBatchIssueCoupon`→`removeMpSendCoupon`, `joinBatchIssueQueue`→`joinMpSendQueue`, `getBatchIssueRule`→`getMpSendRule`, `getBatchIssueCouponCount`→`getMpSendCouponCount`, `listBatchIssueDetails`→`listMpSendDetails`, `exportBatchIssueDetails`→`exportMpSendDetails`, `removeBatchIssueRecipient`→`removeMpSendRecipient`, `removeAllBatchIssueRecipients`→`removeAllMpSendRecipients`, `removeBatchIssuePutInCoupon`→`removeMpSendPutInCoupon` (`getCouponRuleState` unchanged)

- [ ] **Step 1: Move files (PowerShell)**

```powershell
Move-Item "src/types/batch-issue.ts" "src/types/mpSend.ts"
Move-Item "src/apis/batch-issue" "src/apis/mpSend"
```

- [ ] **Step 2: Rename all identifiers in `src/types/mpSend.ts` and `src/apis/mpSend/**`**

Use search-replace for each mapping above. Update import path in API from `@/types/batch-issue` to `@/types/mpSend`. Update test describe to `'apis/mpSend'`.

- [ ] **Step 3: Update API test expectations to new function names and run**

```powershell
pnpm test -- src/apis/mpSend/__tests__/index.spec.ts
```

Expected: PASS (after views still broken until Task 2–3; if Vitest only loads this file, it should PASS alone).

---

### Task 2: Rename page constants

**Files:**

- Modify: `src/views/mpSend/constants.ts`
- Modify: `src/views/mpSend/__tests__/constants.spec.ts`
- Modify: any imports of these constants in `List.vue` / `Detail.vue` (full view rename in Task 3)

**Interfaces:**

- Produces: `MP_SEND_STATE`, `MP_SEND_STATE_MAP`, `MP_SEND_STATE_OPTIONS`, `MP_SEND_DETAIL_STATES`, `canShowMpSendDetail`

- [ ] **Step 1: Rename constants**

```ts
export const MP_SEND_STATE = {/* same values */} as const;
export const MP_SEND_STATE_MAP = {/* same */};
export const MP_SEND_STATE_OPTIONS = Object.entries(MP_SEND_STATE_MAP).map(/* same */);
export const MP_SEND_DETAIL_STATES = new Set<number>([/* same */]);
export function canShowMpSendDetail(putInState: number): boolean {
  return MP_SEND_DETAIL_STATES.has(putInState);
}
```

- [ ] **Step 2: Update `constants.spec.ts` and run**

```powershell
pnpm test -- src/views/mpSend/__tests__/constants.spec.ts
```

Expected: PASS after List.vue still may fail typecheck until Task 3 updates imports.

---

### Task 3: Update views + route names + CSS

**Files:**

- Modify: `src/views/mpSend/List.vue`
- Modify: `src/views/mpSend/Detail.vue`
- Modify: `src/views/mpSend/__tests__/List.spec.ts`

**Interfaces:**

- Consumes: `@/apis/mpSend`, `@/types/mpSend`, renamed constants
- Produces: route names `MpSendList`, `MpSendDetail`; CSS `.mp-send-list`, `.mp-send-detail`

- [ ] **Step 1: Update List.vue**

- Imports: `@/types/mpSend`, AutoImport/`@/apis/mpSend` function names, constants `MP_SEND_*` / `canShowMpSendDetail`
- `defineOptions({ name: 'MpSendList' })`
- `definePage({ name: 'MpSendList', path: '/mpSend/List', meta: { title: '后台发券' } })`
- Root class `batch-issue-list` → `mp-send-list` (template + style + comments)
- All `BatchIssue*` type usages → `MpSend*`
- All API call names per Task 1 map
- Keep `router.push({ path: '/mpSend/Detail', query: { id: String(row.id) } })`

- [ ] **Step 2: Update Detail.vue** similarly (`MpSendDetail`, `.mp-send-detail`)

- [ ] **Step 3: Update List.spec.ts**

```ts
vi.mock('@/apis/mpSend', () => ({
  getMpSendRule: vi.fn(),
  importMpSendRecipients: vi.fn(),
  joinMpSendQueue: vi.fn(),
  listMpSendDetails: vi.fn(),
  listMpSends: vi.fn(),
  removeAllMpSendRecipients: vi.fn(),
  removeMpSendRecipient: vi.fn(),
  saveMpSend: vi.fn(),
}));
import { getMpSendRule, listMpSendDetails, listMpSends } from '@/apis/mpSend';
describe('MpSendList', () => {
  /* rename mocks/expects */
});
```

- [ ] **Step 4: Run view + API tests**

```powershell
pnpm test -- src/apis/mpSend src/views/mpSend
```

Expected: all PASS

---

### Task 4: Regenerate artifacts + final verification

**Files:**

- Regenerated: `typed-router.d.ts`, `src/types/auto-imports.d.ts`, `.eslintrc-auto-import.json` (via build/dev)

- [ ] **Step 1: Typecheck / build to regenerate**

```powershell
pnpm typecheck
pnpm build
```

Expected: exit 0; `typed-router.d.ts` contains `MpSendList` / `MpSendDetail` and `/mpSend/List` / `/mpSend/Detail`; auto-imports point at `apis/mpSend` with new function names.

- [ ] **Step 2: Stale-name scan**

```powershell
rg "batch-issue|BatchIssue|BATCH_ISSUE|listBatchIssues|@/apis/batch-issue|@/types/batch-issue" --glob "!docs/superpowers/**"
```

Expected: no matches in `src/` (and no matches outside historical docs).

- [ ] **Step 3: Do not commit** — leave changes for the user.
