# LLM Wiki — mallcoo.weapp.mall

> 面向 AI agent 的项目知识库。**事实优先、按需加载**。
> 生成日期 2026-09-11 · 基准 commit `469a2be66` · 所有结论均经命令实测，与既有文档冲突时**以本目录为准**。

## 这是什么项目（30 秒版）

微信小程序**多租户白标平台**。一份代码库产出 **200 个商场目录**（其中 197 个含 `config/route.js`、178 个含 `ext.json`）的定制小程序。

```
Mall/(标准版基座, git 子模块)  ─┐
custom/定制通用文件夹/          ─┼─ gulp 合并 ──> dist/ ──> 微信开发者工具
custom/{商场名}/                ─┘
```

- **微信开发者工具打开的是 `dist/`**，改源码后必须构建才生效。
- **合并优先级**：`custom/{商场}/` > `custom/定制通用文件夹/` > `Mall/`
- **当前构建目标**由 `.env.local` 的 `MALL` 字段决定（现值：`新天地V3`）。

## 三条绝对红线

| # | 红线 | 原因 |
|---|---|---|
| 1 | **AI 不执行任何构建命令**（`gulp` / `build` / `release` / `clean` / `ext` / `iconfont` / `tsc` 不带 `--noEmit`） | 会清空并重写开发者正在调试的 `dist/`；且需 Node 14 + 交互式确认 |
| 2 | **不直接修改 `Mall/`** | 它是 git 子模块，所有定制走 `custom/` 覆盖 |
| 3 | **写 `import` 前先 `ls` 确认目标文件** | 目录层级不一致，凭感觉写路径必然 `module is not defined` |

## 按需加载路由表

| 文件 | 什么时候读 | 关键词 |
|---|---|---|
| [00-facts.md](00-facts.md) | **每次开工先读**。版本约束、命令表、当前上下文、数字速查 | Node 14、`.env.local`、npm scripts、规模统计 |
| [01-architecture.md](01-architecture.md) | 需要理解"我的文件会去 dist 的哪里" | 三层合并、目录映射表、`extra/` vs `extraComponents/` vs `extra/utils/` |
| [02-build-pipeline.md](02-build-pipeline.md) | 构建行为异常、要改构建脚本、要知道某个 task 干了什么 | gulpfile / gulpfile2 / `bin/a.js` / `bin/` 脚本 / 构建钩子 `act` |
| [03-mall-baseline.md](03-mall-baseline.md) | 要复用基座组件、找标准页面路径、查 utils 函数 | 67 个组件、29 个分包、`utils/` 全表、`template/*CCode` |
| [04-custom-layer.md](04-custom-layer.md) | **做商场定制开发的主战场** | 商场目录结构、`config/` 三件套、通用层能力清单、`_variables.scss` |
| [05-routing.md](05-routing.md) | 新增/覆盖页面、页面跳转、找跳转链接 | `route.js` 字段语义、`goRoutePage`、`routeConfig` 合并算法 |
| [06-runtime.md](06-runtime.md) | 要挂生命周期钩子、发接口请求、加埋点 | `struts` 配置驱动、`invokeAPI`、`customStruts.js`、埋点链路 |
| [07-conventions.md](07-conventions.md) | **写任何代码前读**。硬性编码规范 | `mc-image`、禁 `<text>`、禁 `gap`、命名、ESM import |
| [08-recipes.md](08-recipes.md) | 有明确任务要落地时直接照做 | 新增组件 / 新增页面 / 新建商场 / 复用功能 的分步清单 |
| [09-pitfalls.md](09-pitfalls.md) | **卡住了就读这个**。53 条反直觉陷阱，按 A 构建 / B 运行时 / C 命名组件 / D 门禁 / E 零散 分组 | 静默失败、命名坑、文档漂移 |
| [10-tooling.md](10-tooling.md) | 要做质量校验、要用 skill/MCP | 无测试、lint 覆盖 0.14%、`wxa audit`、28 个 skills、MCP 工具 |
| [11-mall-customization-graph.md](11-mall-customization-graph.md) | **查哪个商场定制了什么**：首页/个人中心/功能模块/组件/分包全景 | 178 商场、69 首页定制、61 个人中心定制、按集团归类、定制深度分级 |

## 最短决策路径

```
任务是"给某商场加个组件"      → 07 + 08(§1) + 04(§3 通用层已有能力，别重复造)
任务是"给某商场加个页面"      → 07 + 08(§2) + 05(必须改 route.js，否则页面不进 dist)
任务是"改跳转/找链接"         → 05
任务是"复用别的商场的功能"    → 08(§4) + 01(优先级)
任务是"新建一个商场"          → 08(§3) + 04
任务是"排查构建/合并异常"     → 02 + 09
任务是"校验我改得对不对"      → 10(只有 wxa audit 可信) + 09
任务是"查某商场定制了什么"    → 11(定制图谱：首页/个人中心/组件/功能模块)
不知道从哪查代码              → 03(基座地图) + 04(定制层地图)
```

## 与仓库其它文档的关系

| 文档 | 定位 | 可信度 |
|---|---|---|
| **本目录 `wiki/`** | 面向 AI 的事实库，全部实测 | ✅ 权威 |
| `.joycode/rules/` | 硬性编码规范（人工维护） | ✅ 权威（规范层） |
| `AGENTS.md` / `CLAUDE.md` | 项目入口约定 | ⚠️ 有过时项，见 [09 P10](09-pitfalls.md) |
| `WIKI.md` | 面向人的项目百科 | ⚠️ 结构性描述可参考，细节以本目录为准 |
| `.claude/docs/01~05` | 早期 AI 文档 | ⚠️ 被本目录取代 |
| `build/README.md` | gulpfile2 说明 | ❌ 路径别名等大段内容**在代码中不存在** |
