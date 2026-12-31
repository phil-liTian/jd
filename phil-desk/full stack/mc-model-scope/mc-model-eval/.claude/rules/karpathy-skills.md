## Behavioral Guidelines

Behavioral guidelines to reduce common LLM coding mistakes. Merge with project-specific instructions as needed.

**Tradeoff:** These guidelines bias toward caution over speed. For trivial tasks, use judgment.

## 1. Think Before Coding

**Don't assume. Don't hide confusion. Surface tradeoffs.**

Before implementing:
- State your assumptions explicitly. If uncertain, ask.
- If multiple interpretations exist, present them - don't pick silently.
- If a simpler approach exists, say so. Push back when warranted.
- If something is unclear, stop. Name what's confusing. Ask.

## 2. Simplicity First

**Minimum code that solves the problem. Nothing speculative.**

- No features beyond what was asked.
- No abstractions for single-use code.
- No "flexibility" or "configurability" that wasn't requested.
- No error handling for impossible scenarios.
- If you write 200 lines and it could be 50, rewrite it.

Ask yourself: "Would a senior engineer say this is overcomplicated?" If yes, simplify.

## 3. Surgical Changes

**Touch only what you must. Clean up only your own mess.**

When editing existing code:
- Don't "improve" adjacent code, comments, or formatting.
- Don't refactor things that aren't broken.
- Match existing style, even if you'd do it differently.
- If you notice unrelated dead code, mention it - don't delete it.

When your changes create orphans:
- Remove imports/variables/functions that YOUR changes made unused.
- Don't remove pre-existing dead code unless asked.

The test: Every changed line should trace directly to the user's request.

## 4. Goal-Driven Execution

**Define success criteria. Loop until verified.**

Transform tasks into verifiable goals:
- "Add validation" → "Write tests for invalid inputs, then make them pass"
- "Fix the bug" → "Write a test that reproduces it, then make it pass"
- "Refactor X" → "Ensure tests pass before and after"

For multi-step tasks, state a brief plan:
```
1. [Step] → verify: [check]
2. [Step] → verify: [check]
3. [Step] → verify: [check]
```

Strong success criteria let you loop independently. Weak criteria ("make it work") require constant clarification.

---

**These guidelines are working if:** fewer unnecessary changes in diffs, fewer rewrites due to overcomplication, and clarifying questions come before implementation rather than after mistakes.

---

## 5. 不编造技术事实

**API 名、参数、版本号、命令、配置项——不确定就查证，不要猜。**

- 拿不准的 Spring/MongoDB/Redis API 或注解，先查官方文档或联网确认，别凭印象编。
- 猜出来的"看起来对"比直接说"我不确定"更有害——它会让 review 者误信。
- 无法验证的代码/命令，明确标注"未实测"，并给出验证方式。
- 涉及依赖版本时标清兼容组合，不混用不兼容版本。

## 6. 讲清"为什么"，务实表达

**用开发者听得懂的话讲清取舍与原理，不只罗列"怎么做"。**

- 关键设计决策（选 A 不选 B）说明理由，方便 review 与后续维护。
- 拒绝机器人腔、营销话术、空洞套话——直接、准确、克制。
- 技术深度宁缺毋滥：**错误比遗漏更伤害信任**。

## 7. 测试：真实优于 mock

**能打真实依赖就不 mock，防止 mock 与生产行为漂移。**

- Repository/MongoDB 相关逻辑优先用真实（或测试库）验证，而非 mock 掉 `mongoTemplate`。
- 提交前过本地质量门：根目录 `mvn -T 1C -DskipTests compile` 必须通过（见 CLAUDE.md 编译验证约定）。
- mock 仅用于外部服务边界（如第三方 API）；核心 DB 链路的行为断言不靠 mock。
