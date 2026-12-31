# api-reference 待办清单 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在 `docs/api-reference-todo.md` 中生成一份可被 `extract-api-calls` skill 遍历执行的待办清单，列出 15 个尚未沉淀 api-reference 文档的 views 子模块。

**Architecture:** 单一 Markdown 文件 + 三态复选框状态机。每条待办自包含输入路径与输出文件名，skill 按"找下一条 `[ ]` → 置 `[~]` → 调用 extract-api-calls → 置 `[x]`"的循环执行。

**Tech Stack:** Markdown、`extract-api-calls` skill（位于 `.joycode/skills/extract-api-calls/`）

## Global Constraints

- 项目根目录：`/Users/litian.phil/mc/Mallcoo.Weapp.Mall`
- 所有自然语言输出使用中文
- 待办清单文件路径固定为 `docs/api-reference-todo.md`
- 模块命名严格按 `views/` 下的目录名（驼峰/小写敏感），不能改写
- 状态标记三态：`[ ]` 未开始 / `[~]` 进行中 / `[x]` 已完成
- 待办顺序：字母序 a-z
- 提交由用户执行，skill 不调用 git commit / git push
- 已有 18 份 `*-api-reference.md` 文档不在本次范围内，不修改

---

### Task 1: 创建待办清单文件

**Files:**
- Create: `docs/api-reference-todo.md`

**Interfaces:**
- Consumes: spec `docs/superpowers/specs/2026-08-06-api-reference-todo-design.md` 中"待办清单文件结构"章节
- Produces: `docs/api-reference-todo.md`，供后续 `extract-api-calls` skill 读取与遍历

- [ ] **Step 1: 写入清单文件**

写入以下完整内容到 `docs/api-reference-todo.md`：

```markdown
# api-reference 文档补全待办

> 目标：补全 views/* 下尚未沉淀 api-reference 文档的模块。
> 执行 skill：extract-api-calls
> 状态标记：[ ] 未开始 / [~] 进行中 / [x] 已完成
> 执行约定：一次只处理一条；处理时把 [ ] 改为 [~]，完成后改为 [x] 并提交。

## 待办清单

- [ ] incentive — 输入 `views/incentive/` → 输出 `docs/incentive-api-reference.md`
- [ ] invoicecenter — 输入 `views/invoicecenter/` → 输出 `docs/invoicecenter-api-reference.md`
- [ ] lipstickmachine — 输入 `views/lipstickmachine/` → 输出 `docs/lipstickmachine-api-reference.md`
- [ ] lottery — 输入 `views/lottery/` → 输出 `docs/lottery-api-reference.md`
- [ ] mallcoopay — 输入 `views/mallcoopay/` → 输出 `docs/mallcoopay-api-reference.md`
- [ ] oauth — 输入 `views/oauth/` → 输出 `docs/oauth-api-reference.md`
- [ ] park — 输入 `views/park/` → 输出 `docs/park-api-reference.md`
- [ ] payment — 输入 `views/payment/` → 输出 `docs/payment-api-reference.md`
- [ ] payvip — 输入 `views/payvip/` → 输出 `docs/payvip-api-reference.md`
- [ ] promotion — 输入 `views/promotion/` → 输出 `docs/promotion-api-reference.md`
- [ ] shop — 输入 `views/shop/` → 输出 `docs/shop-api-reference.md`
- [ ] shopping — 输入 `views/shopping/` → 输出 `docs/shopping-api-reference.md`
- [ ] storedCard — 输入 `views/storedCard/` → 输出 `docs/storedCard-api-reference.md`
- [ ] user — 输入 `views/user/` → 输出 `docs/user-api-reference.md`
- [ ] withdraw — 输入 `views/withdraw/` → 输出 `docs/withdraw-api-reference.md`

## 执行说明

每条待办执行步骤：
1. 读取本文件，找到第一条 `[ ]` 标记的模块
2. 将该条状态改为 `[~]`
3. 调用 extract-api-calls skill，目标文件夹为该条「输入」路径，输出文件为该条「输出」路径
4. skill 完成后，将该条状态改为 `[x]`
5. 提交（由用户执行）

## 边界处理

- 如果 skill 执行失败（如某模块没有任何接口调用）：不置为 `[x]`，保留 `[~]`，并在下方「异常记录」段落追加一行记录原因，等人工裁决
- 如果输出文件已存在（如别人已手动生成）：跳过并置为 `[x]`，不覆盖
- 模块命名大小写敏感：`storedCard` 是驼峰、`oauth` 是小写，必须严格按 `views/` 下的目录名传递给 skill

## 异常记录

（无）
```

- [ ] **Step 2: 校验文件已生成且非空**

Run: `rtk ls docs/api-reference-todo.md && wc -l docs/api-reference-todo.md`
Expected: 文件存在，行数约 40 行

- [ ] **Step 3: 校验清单条目数与排序**

Run: `grep -c '^- \[ \]' docs/api-reference-todo.md && grep '^- \[ \]' docs/api-reference-todo.md | head -1 && grep '^- \[ \]' docs/api-reference-todo.md | tail -1`
Expected: 15 条；第一条是 `incentive`；最后一条是 `withdraw`

- [ ] **Step 4: 校验所有「输出」路径对应的 docs 文件均不存在**

Run:
```bash
for mod in incentive invoicecenter lipstickmachine lottery mallcoopay oauth park payment payvip promotion shop shopping storedCard user withdraw; do
  if [ -f "docs/${mod}-api-reference.md" ]; then
    echo "已存在（不应出现）: docs/${mod}-api-reference.md"
  fi
done
echo "检查完毕"
```
Expected: 仅输出"检查完毕"，无任何"已存在"行

- [ ] **Step 5: 通知用户提交**

向用户输出：
> 已生成 `docs/api-reference-todo.md`，包含 15 条待办。请自行 `git add docs/api-reference-todo.md docs/superpowers/ && git commit`。后续可用 `/loop 处理 docs/api-reference-todo.md 中的下一条 [ ] 待办` 自驱执行。

---

## Self-Review

**1. Spec coverage**：
- spec §1（文件位置与命名）→ Task 1 Step 1 写入路径 ✅
- spec §2（清单文件结构）→ Task 1 Step 1 内容完整复刻骨架，含执行说明与边界处理 ✅
- spec §3（skill 执行接口契约）→ Task 1 Step 1 「执行说明」与「边界处理」段落承载 ✅
- spec §4（边界、风险与验收）→ Task 1 Step 1 「边界处理」段落 + Step 4 验收检查 ✅

**2. Placeholder scan**：无 TBD/TODO/「适当处理」等占位符，所有步骤含可执行命令 ✅

**3. Type consistency**：15 个模块名在 spec、清单文件、Step 4 检查脚本中完全一致（含大小写）✅

---

## Execution Handoff

Plan complete and saved to `docs/superpowers/plans/2026-08-06-api-reference-todo.md`.

Two execution options:

1. **Subagent-Driven (recommended)** - 我为每个 task 派一个 fresh subagent，task 间做 review
2. **Inline Execution** - 在当前会话里用 executing-plans 批量执行，带检查点

哪种？
