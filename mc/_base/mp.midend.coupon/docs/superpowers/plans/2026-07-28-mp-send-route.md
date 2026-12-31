# mp-send Route Rename Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Rename the backend coupon-distribution route prefix and matching domain directories from `batch-send`/`batch-issue` to `mp-send`.

**Architecture:** Keep file-based routing as the single route source. Rename the view directory so `unplugin-vue-router` generates `/mp-send/*`, update direct navigation references, and align the knowledge directory without renaming the existing API and DTO namespace.

**Tech Stack:** Vue 3.5, TypeScript 5.9, unplugin-vue-router, Vitest, pnpm

## Global Constraints

- Preserve route names `BatchIssueList` and `BatchIssueDetail`.
- Preserve `batch-issue` API imports, DTO types, CSS classes, and business identifiers.
- Do not add dependencies or hand-written route modules.
- Do not create a git commit; repository rules require the user to commit.

---

### Task 1: Rename the route and aligned domain directories

**Files:**

- Move: `src/views/batch-send/` → `src/views/mp-send/`
- Modify: `src/views/mp-send/List.vue:95`
- Modify: `src/views/mp-send/__tests__/List.spec.ts:247`
- Move: `docs/knowledge/batch-issue/` → `docs/knowledge/mp-send/`
- Modify: `docs/knowledge/README.md:30-36`
- Generated: `typed-router.d.ts`

**Interfaces:**

- Consumes: file routes generated from `src/views/<domain>/<page>.vue`
- Produces: `/mp-send/List` and `/mp-send/Detail`

- [ ] **Step 1: Change the existing navigation expectation first**

In `src/views/batch-send/__tests__/List.spec.ts`, replace:

```ts
expect(push).toHaveBeenCalledWith({ path: '/batch-send/Detail', query: { id: '1' } });
```

with:

```ts
expect(push).toHaveBeenCalledWith({ path: '/mp-send/Detail', query: { id: '1' } });
```

- [ ] **Step 2: Run the focused test and verify it fails**

Run:

```powershell
pnpm test -- src/views/batch-send/__tests__/List.spec.ts
```

Expected: FAIL because the component still pushes `/batch-send/Detail`.

- [ ] **Step 3: Rename directories and update route references**

Run:

```powershell
Move-Item "src/views/batch-send" "src/views/mp-send"
Move-Item "docs/knowledge/batch-issue" "docs/knowledge/mp-send"
```

In `src/views/mp-send/List.vue`, replace the detail navigation with:

```ts
router.push({ path: '/mp-send/Detail', query: { id: String(row.id) } });
```

In `docs/knowledge/README.md`, use:

```markdown
### mp-send（后台发券域）

后台批量发券任务、发券对象与投放结果管理。

- [PRD](./mp-send/prd.md) - 任务列表、创建编辑与发券结果

**状态**：已沉淀
```

- [ ] **Step 4: Run focused tests**

Run:

```powershell
pnpm test -- src/views/mp-send/__tests__/List.spec.ts src/views/mp-send/__tests__/constants.spec.ts
```

Expected: both test files PASS.

- [ ] **Step 5: Regenerate route types and run static verification**

Run:

```powershell
pnpm build
pnpm typecheck
```

Expected: both commands exit with code 0; `typed-router.d.ts` contains `/mp-send/List` and `/mp-send/Detail`.

- [ ] **Step 6: Check for stale route and domain-directory references**

Search the repository for `batch-send`, `/batch-send`, and `docs/knowledge/batch-issue`.

Expected: no matches except historical design/plan text describing the rename. Existing `batch-issue` API, types, tests, CSS classes, and business identifiers remain unchanged.
