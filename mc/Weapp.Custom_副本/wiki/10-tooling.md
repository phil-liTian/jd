# 10 · 工具链与质量门禁

> 基准：2026-09-11 · commit `469a2be66`。本篇所有命令均实测过可用性。
> 相关：[00-facts.md](00-facts.md) 命令速查 · [07-conventions.md](07-conventions.md) 规范 · [09-pitfalls.md](09-pitfalls.md) §D 门禁陷阱

---

## 1. npm scripts 全表（25 条，实测）

### 1.1 ✅ agent 可执行（只读 / 不产出构建物）

| 命令 | 实际执行 | 说明 |
|---|---|---|
| `npm run wxa` | `node bin/wxa.js` | **首选工具**，见 §2 |
| `npm run check` | `node checkTrackConfig` | 校验当前商场 `route.js` 的 `meta.businessSrc`，**只读** |
| `npm run bin:local` | `node bin/mall_list.js` | 遍历 `custom/` 回写 `.env.local` 的 `list` 字段（**会改 `.env.local`**，但该文件不入库） |
| `npm run lint` | `eslint --debug custom/杭州复地活力广场` | 只查一个商场，见 §3 |

### 1.2 ❌ agent 禁止执行（构建类，[红线 1](07-conventions.md)）

| 命令 | 实际执行 |
|---|---|
| `npm run gulp` | `gulp scripts` |
| `npm run gulp:dev` | `gulp scripts --mode=development` |
| `npm run gulp:ts` / `gulp:ts:dev` | `gulp ts` / `gulp ts --mode=development` |
| `npm run build` | `gulp build` |
| `npm run release` | `gulp release`（交互式确认） |
| `npm run toolrelease` | `gulp toolrelease` |
| `npm run iconfont` | `gulp iconfont` |
| `npm run clean` | `rimraf ./dist && mkdir dist` |
| `npm run ext` | `node ./bin/setExtJson.js`（拉取并写 `ext.json`） |
| **`:2` 系列**（7 条） | `gulp2` / `gulp:ts2` / `gulp:dev2` / `gulp:ts:dev2` / `build2` / `release2` / `iconfont2` / `toolrelease2`，全部 `--gulpfile gulpfile2.js` |

### 1.3 ⚠️ 存在但不该用

| 命令 | 原因 |
|---|---|
| `npm test` | `echo "Error: no test specified" && exit 1` —— **项目没有测试** |
| `npm run prettier` | `prettier --write custom/杭州复地活力广场` —— **Prettier 已安装（v1.16.4）且能跑，但与 ESLint 三处硬冲突**，跑完会引入 error。见 §4 |
| `npm run lint:write` | `eslint --debug ... --fix` —— 会批量改文件，基线 1101 error，`--fix` 的改动量不可控 |

---

## 2. `bin/wxa.js` —— 唯一的定制开发专用工具

这是把「本项目的隐性约定」下沉成确定性 CLI 的工具，**优先用它而不是凭记忆手写**。

```
node bin/wxa.js status                        当前商场真实上下文
node bin/wxa.js audit [--path <dir>]          扫描违规
node bin/wxa.js scaffold component <name>     生成合规组件骨架
node bin/wxa.js scaffold page <feature>       生成合规页面骨架

开关: --json  --dry-run  --mall <商场名>  --key <配置key>  --page home|user|custom
```

### 2.1 `status` —— 每个任务开始前先跑

输出：当前 `MALL`、商场目录已有内容、**`sharedComponents`（共享层已有组件/工具清单）**。

> `sharedComponents` 是防重复引入的关键：共享层已有的（`mc-image` / `mc-confirm` / `getDataByTemplate2` / `extraUtils/*` …）**一律不要复制到商场目录**。

### 2.2 `scaffold` —— 避开 import 路径地雷

```bash
node bin/wxa.js scaffold component customSwiperPeek --page home --key "商场-小程序-首页-轮播组件"
node bin/wxa.js scaffold page smartFindCar
```

生成的骨架**import 相对路径已固化**，不用自己数 `../`（这是 [P8](09-pitfalls.md) 的高频事故点）。
先加 `--dry-run` 看会写哪些文件。

### 2.3 `audit` —— 落盘后必跑

```bash
node bin/wxa.js audit --path custom/{商场}/extra/components/{name}
```

断言项：

```
□ 四件套齐全（js/json/wxml/scss）
□ usingComponents 全部绝对路径
□ 无原生 <image> 标签
□ 无 .wxss 文件
□ templateMapping 的 value 不带 CCode
□ 无行尾分号
```

**参数形态是 `--path <dir>`，不是位置参数。exit 0 才算完成。**

---

## 3. ESLint

### 3.1 正确用法

```bash
npx eslint custom/{你改的商场}                    # 整个商场
npx eslint custom/{商场}/extra/components/{name}  # 单个组件（推荐）
```

**不要用 `npm run lint`** —— 它硬编码 `custom/杭州复地活力广场`（9 个文件，占全仓 0.14%），且该目录基线本身就有 **1101 个 error**。

### 3.2 必须记住的 6 条规则

| 规则 | 值 |
|---|---|
| `semi` | `['error','never']` —— **无分号** |
| `quotes` | `['error','single']` |
| `indent` | `['warn', 2]` |
| `eqeqeq` | `error` |
| `camelcase` | `error`，`properties:'always'`，唯一白名单 `ua_page` |
| `comma-dangle` | 数组/对象 `always-multiline`；import/export/function `never` |

`space-before-function-paren` 是 `error` → **`function ()` / `foo () {}` 之间必须有空格**。

`no-unused-vars` 在 JS 侧是 **`off`**，改由 `@typescript-eslint/no-unused-vars: 'error'` 管。
`@typescript-eslint/no-var-requires: 'off'` → 基座里的 `require` 不报错。

全局白名单：`wx App Page getApp Component getCurrentPages Behavior requirePlugin`。用别的全局变量会触发 `no-undef: error`。

完整规则分组见 [07 §4](07-conventions.md)。

---

## 4. ⚠️ Prettier 与 ESLint 三处硬冲突 —— 不要跑

Prettier **已装（devDep `^1.16.4`）、能跑**，但配置与 ESLint 对撞：

| 项 | ESLint | Prettier | 后果 |
|---|---|---|---|
| 引号 | `single` | 未设 `singleQuote`（默认双引号） | 单引号被改成双引号 → ESLint error |
| 尾逗号 | import/export/function `never` | `trailingComma: 'all'` | 给函数参数/import 加尾逗号 → ESLint error |
| 箭头括号 | 无约束 | `arrowParens: 'avoid'` | 去掉单参括号，与既有风格不一致 |

另：`.prettierrc.js` 里 **`trailingComma` 写了两次**（`'es5'` 后又 `'all'`），后者生效。

**结论：agent 不执行 Prettier，格式按 ESLint 规则手写。**
Prettier 配置唯一有用的部分是 `overrides` 声明的 parser 映射（`.wxml`→html / `.wxss`→css / `.wxs`→babel），仅供 IDE 参考。

---

## 5. TypeScript

```bash
npx tsc --noEmit      # ✅ 允许（不产出文件）
tsc                   # ❌ 禁止（会产出 lib/）
```

### 配置真相

| 项 | 值 |
|---|---|
| `strict` | `true` |
| `types` | `["miniprogram-api-typings"]` |
| `include` | **只有 `./custom/**/*` 与 `./@types`** —— `Mall/` 不在检查范围 |
| `tsconfig.lib.json` | extends 主配置，`target: es5`、`outDir: lib`（供库输出） |

**基线就有 47 个 error。** 把它当**相对指标**用（改动前后数量不增即可），不要指望 exit 0。

TS 监听（构建类，禁止 agent 跑）：`npm run gulp:ts`。产物由 `bin/ts.js` 写到 `dest('./')`。

---

## 6. 埋点配置校验 `npm run check`

```bash
npm run check        # = node checkTrackConfig
```

**41 行的只读脚本**，逻辑很窄：

1. 读 `.env.local` 的 `MALL`
2. `require('./custom/{MALL}/config/route.js')`
3. 断言它是**数组**
4. 逐条断言 `typeof route.meta.businessSrc === 'number'`

任一条不满足就 `throw`（带中文提示与 joyspace 文档链接）。全通过打印「恭喜：埋点配置校验通过~~」。

> **实测当前商场基线不通过** —— 有条目缺 `meta.businessSrc`。所以它同样是**相对指标**：确认你新增的路由条目没让它多报新错即可。
> 它**只查 `businessSrc`，不查 `mrk`**。`meta.mrk` 缺失依然是静默失败（[P22](09-pitfalls.md)）。

---

## 7. 没有的东西（别去找）

| 以为有 | 真相 |
|---|---|
| 测试套件 | **无**。`npm test` 直接 exit 1 |
| pre-commit 门禁 | **无**。`.husky/` 只有 `post-commit` / `post-checkout`（提交**之后**）；`lint-staged` 配置只做 `git add`，不跑 lint |
| 路径别名 `@/*` `@custom/*` `@mall/*` | **不存在**。`build/README.md` 里那 11 个别名、`pathResolver.js`、`tsconfig.paths.json`、`npm run path-config` **全部不存在** |
| CI 流水线校验 | 仓库内无 CI 配置 |

**结论：提交前必须手动跑检查，没有任何自动拦截。**

---

## 8. Agent 可用的校验组合（推荐顺序）

```bash
# 0. 摸清上下文
node bin/wxa.js status

# 1. 项目专用断言（最重要）
node bin/wxa.js audit --path custom/{商场}/{你改的子路径}

# 2. 代码风格
npx eslint custom/{商场}/{你改的子路径}

# 3. 类型（可选，看 error 数是否增加）
npx tsc --noEmit

# 4. 路由埋点配置（改过 route.js 才需要）
npm run check

# 5. 交给开发者
echo "已修改以下文件：... 请手工执行 npm run gulp 或 npm run build"
```

---

## 9. Skills 索引（`.joycode/skills/`，28 个目录，均含 `SKILL.md`）

`weapp-developer-tools` 是**总索引**，不确定用哪个时先看它。

### 9.1 开发主线

| skill | 用途 | 对应配方 |
|---|---|---|
| `weapp-developer-tools` | 总索引，按任务类型导航 | — |
| `custom-dev-agent` | 定制开发总指挥（工具优先、抗幻觉），核心动作下沉到 `wxa` CLI | 全部 |
| `create-custom-component` | 配置中心驱动的定制组件全流程 | [A](08-recipes.md) |
| `create-page` | 新增功能页面（四件套 + 路由 + 埋点） | [B](08-recipes.md) |
| `create-project` | 初始化新商场 | [C](08-recipes.md) |
| `feature-reuse` | 从已有商场复用功能（按需复制原则） | [D](08-recipes.md) |
| `publish-miniprogram` | 发体验版/正式版 + createTemplate | [I](08-recipes.md) |
| `release-history-tracker` | 发布后记录迭代 | [I](08-recipes.md) |

### 9.2 查找与理解

| skill | 用途 |
|---|---|
| `route-link-finder` | 找/拼页面跳转链接（`getPageUrl` / `routeConfig` / H5→小程序换算） |
| `common-components` | 常用 UI 组件用法（弹窗/对话框/loading/图片/表单/导航/购物） |
| `common-utils-helper` | 路由跳转、日期格式化、图片处理、防抖节流、网络请求、数据验证 |
| `project-structure-analyzer` | 项目组织/构建系统/文件合并策略/配置问题 |
| `config-driven-component` | 配置中心数据接入、Python 生成配置、既有组件改造成配置驱动 |

### 9.3 设计稿转代码

| skill | 触发 |
|---|---|
| `figma-to-component` | Figma node ID / URL |
| `relay-to-component` | Deco / Relay / UI2Code / 含 `generateId=` 的 URL |
| `zero-ui-to-code` | Zero / zeroUI 桌面端选中节点 |

### 9.4 后台运营 / 排查

| skill | 用途 | 必填 |
|---|---|---|
| `add-gift` | 新增/编辑积分换礼（`UpdateGift`） | `CardVoucherID` |
| `add-promotion` | 新增/编辑优惠活动（`DoMallPromEdit`） | `CardVoucherID` |
| `query-trace-logs` | 查 tracing.mallcoo.cn 接口日志 | TraceID 或接口名 |

### 9.5 Agent 能力生成（小程序接入 Agent）

| skill | 用途 |
|---|---|
| `wxa-skills-generate` | 分析源码生成 `wx.modelContext` 规范的技能分包（**只做静态生成，完成后必须交棒 validate**） |
| `wxa-skills-validate` | 校验/修复 skills 产物，依托微信开发者工具真机验证 |
| `wxa-skills-eval` | 端到端评测 skill 的意图理解 / 轨迹 / 答案质量 |

### 9.6 流程类

| skill | 用途 |
|---|---|
| `joyspec-superpowers-workflow` | 跨模块/新能力/架构变更时的 spec-before-code 流程 |

### 9.7 知识库自维护（5 个，目录里有但**不在用户可调用清单里**）

这组 skill 维护 `.joycode/memory/` 与 `.joycode/rules/` 自身，与业务开发无关 —— 触发词命中时（例如被用户纠正）才主动调用。
本 wiki 的许多「陷阱」条目就来自这条链路沉淀的经验。

| skill | 用途 |
|---|---|
| `capture-learning` | agent 被纠正/踩坑时，把经验结构化写入 `.joycode/memory/pending/` 待审队列 |
| `reflect` | 会话结束前自动反思，批量生成学习卡进待审队列 |
| `mining-sessions` | 扫历史会话（pi / Claude Code / JC），挖掘重复犯错模式 + 频次报告 |
| `consolidate-knowledge` | 把已审核的学习卡合并进正式 memory/rules 并更新索引 |
| `knowledge-health` | 知识库体检：失效 memory、rules 重叠冲突、skill 覆盖缺口、pending 积压 |

> 这 5 个在 skill 清单里不可见（未注册为 user-invocable），但目录与 `SKILL.md` 真实存在，可直接读取参考。

---

## 10. MCP 工具

配置在项目根 `.mcp.json`（**含明文 cookie/token，不要读取或转述其内容，也不要提交任何包含它的片段**）。

| server | 类型 | 用途 |
|---|---|---|
| `mp-mcp` | stdio（本地 node） | mallcoo 后台操作主力，timeout 180s |
| `deco_mcp` | sse | Deco/Relay 设计稿取数 |

### `mp-mcp` 免确认工具（`autoApprove`）

```
getMallList                  商场列表
customComponent              注册定制组件 ← 配方 A 必用
uploadImage                  上传图片
createMiniProgramTemplate    创建小程序模板
createTemplate               创建模板
removeOldTemplate            删除旧模板
getRemoveOpTemplateId        取待删模板 ID
queryTraceLogs               查接口日志
```

`mp-mcp` 有三套环境 cookie（tracing / dev / product），**环境切换靠 MCP 侧配置，不在代码里**。

### 常用参数备忘

```
测试商场   mallName: "Mall测试商场"    mallId: 11916
usedForType  1 = 首页    2 = 个人中心
```

### 埋点相关（shell-mcp）

```
query_projects     → projectID
add_track_mark     → trackType: "page"（小写）, scope: "CUSTOMIZED", firstModule: 26
query_track_marks  → trackType: "Page"（大写）, scope: "CUSTOMIZED"  → 得到 mrk
```

**注意两个接口的 `trackType` 大小写不同。**

---

## 11. 环境准备（一次性）

```bash
nvm use                                    # 读 .nvmrc → 14.21.3（node-sass@4 硬要求）
git submodule update --init --recursive     # Mall/ 是空子模块
npm install
# 手写 .env.local: { "MALL": "商场名" }
```

四个环境陷阱（详见 [09](09-pitfalls.md) P7~P9）：

1. Node 必须 14.21.3，16+ 会在 `node-sass` 原生编译时失败 —— **头号陷阱**
2. `Mall/` 是子模块且 `.gitmodules` **无 `branch` 字段**
3. `.env.local` 在 `gulpfile.js` **模块加载阶段**就被读，缺失则任何 gulp 命令都崩
4. 微信开发者工具打开的是 **`dist/`**，不是源码目录 —— 源码改动必须构建后才可见

`dist/`、`.env.local`、`node_modules/` 均不提交 git。

---

## 12. 一页速查

```
摸上下文    node bin/wxa.js status
生成骨架    node bin/wxa.js scaffold component|page <name> [--dry-run]
项目断言    node bin/wxa.js audit --path <dir>          ← 唯一要求 exit 0 的门禁
代码风格    npx eslint <path>                          ← 基线有 error，看增量
类型        npx tsc --noEmit                           ← 基线 47 error，看增量
路由埋点    npm run check                              ← 基线不通过，看增量；只查 businessSrc

永不执行    npm run gulp|build|release|clean|ext|iconfont（及 :2 系列）
           npm test / npm run prettier / npm run lint:write
           tsc（不带 --noEmit）/ nvm use 14 && <构建>

收尾        列出改动文件 → 提示开发者手工 npm run gulp 或 npm run build → 停
```
