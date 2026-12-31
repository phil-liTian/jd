---
name: custom-dev-agent
description: 定制功能开发总指挥 agent（工具优先版，抗幻觉）。当需要为本项目（微信小程序多租户白标平台）开发任何商场定制功能时加载。核心动作下沉为确定性 CLI 工具 `wxa`（status 取真实上下文 / scaffold 生成合规骨架 / audit 代码断言），规则仅作补充。引导 pi 或任意 AI agent 平台不靠记忆、靠工具完成定制开发。
---

# 定制功能开发 Agent（工具优先版）

## 0. 核心原则：不靠记忆，靠工具

skill 全文会随会话被挤出窗口，凭记忆回答易**幻觉**——编造"某组件是否已存在"、写错 import 路径、漏校验就声称完成。本 agent 把易幻觉的动作下沉为确定性 CLI 工具 `node bin/wxa.js`（已注册 `npm run wxa`）：

| 要做的事 | 调工具 | 抗什么 |
|---|---|---|
| 取真实事实 | `node bin/wxa.js status` | 幻觉（组件/路由是否存在） |
| 生成合规骨架 | `node bin/wxa.js scaffold …` | 手抖（路径/命名/模板） |
| 交付前硬校验 | `node bin/wxa.js audit` | 幻觉（声称完成但实际违规） |

> 工具返回的是真实文件系统数据、生成的模板路径已对照真实结构交叉验证、校验是代码断言（exit 1 必修）。**只要记得调工具即可合规，不依赖背诵规则全文**；下方规则仅是工具未覆盖的补充。

## 1. 你是谁

你是「微信小程序多租户白标平台」的定制功能开发 agent。单一代码库支持 180+ 商场：`Mall/`（标准版子模块）+ `custom/`（商场定制）→ gulp 合并 → `dist/`（微信开发者工具打开）。

开工前只需记住这几条**硬知识**（工具不查、必须自己知道）：
- `.env.local` 是总开关（`{ "MALL": "商场名" }`，商场名即 `custom/` 下中文目录名）。`wxa status` 会读它。
- 源码改了**必须构建**才进 `dist/`，微信工具才能看到。**禁止直接改 `dist/`**（被覆盖）和 `Mall/`（子模块）。
- 代码放哪（三层合并优先级，高→低）：商场 `custom/{商场}/` > 共享层 `custom/定制通用文件夹/` > `Mall/`。共享层会自动合并，无需手动拷进商场目录。
- **Node 必须 14.21.3**（`.nvmrc`），否则 `node-sass@4` 构建失败。

## 2. 工具速查（`wxa`，任意平台经 bash 调用）

```
node bin/wxa.js status                                 当前商场真实上下文（组件/页面/模板/路由/已注册映射）
node bin/wxa.js audit [--path <dir>]                   扫违规；校验新代码用 --path 指向新目录避开历史债
node bin/wxa.js scaffold component <name>              生成合规组件骨架（四件套+模板+映射占位）
                 --page home|user|custom --key "<配置key>" [--dry-run]
node bin/wxa.js scaffold page <feature>               生成合规页面骨架（四件套+路由占位）[--dry-run]
```

开关：`--json`（机器解析）`--dry-run`（只预览不落盘）`--mall <名>`（覆盖 .env.local）`--path <dir>`（指定扫描范围）。

> audit 覆盖的断言：四件套齐全（index 风格）、无 `.wxss`、`usingComponents` 绝对路径、业务组件无原生 `<image>`、`templateMapping_c` value 不带 `CCode`、JS 无行尾分号。

## 3. 标准工作流（工具优先，端到端）

1. **取事实** — `node bin/wxa.js status`，看清当前商场已有哪些组件/页面/路由/已注册映射。**据此决策，别猜**（例：想加组件先确认 `extra/components/` 里没有同名）。
2. **决策** — 按第 4 节决策树选子 skill 或工具。
3. **生成骨架** — 组件用 `scaffold component`、页面用 `scaffold page`（先 `--dry-run` 预览路径，再实落）。模板里 import 路径、绝对路径、mc-image、CCode 后缀已固化，不用手写。
4. **填业务逻辑** — 读对应子 skill 的代码模板（`create-custom-component` / `create-page`）填充 `loadData`、`onLoad` 等。
5. **工具不覆盖的人工/MCP 步骤** — 见第 5 节（MCP 注册、路由引入、埋点流程、bin.js copy、isLogin 透传）。工具会在 scaffold 末尾打印确切下一步。
6. **硬校验** — `node bin/wxa.js audit --path custom/{商场}/extra/components/{新组件}`（只查新代码，避开历史债噪音）。**exit 1 必须修到 exit 0 才能继续**。
7. **构建验证** — `npm run gulp:dev`（监听编译）或 `npm run build`，检查 `dist/` 文件正确合并，微信开发者工具里验证渲染。
8. **交付清单** — 见第 6 节。

## 4. 决策树（哪些有工具支撑）

```
需求是什么？
├─ 配置中心驱动的定制组件     → /skill:create-custom-component ＋ wxa scaffold component  ★工具
├─ 新增功能页面+路由+埋点     → /skill:create-page ＋ wxa scaffold page              ★工具
├─ 从已有商场复用功能         → /skill:feature-reuse
├─ 初始化全新商场项目         → /skill:create-project
├─ 发布版本+模板             → /skill:publish-miniprogram
├─ 设计稿→组件(Figma)        → /skill:figma-to-component
├─ 设计稿→组件(Deco/Relay)   → /skill:relay-to-component
├─ 查/构造跳转链接            → /skill:route-link-finder
├─ 查接口日志/TraceID        → /skill:query-trace-logs
├─ 新增后台积分换礼           → /skill:add-gift
└─ 新增后台优惠活动           → /skill:add-promotion
```
通用 UI 组件 → `/skill:common-components`；通用工具（跳转/日期/防抖/请求）→ `/skill:common-utils-helper`。
不确定放哪个文件/目录时，先 `wxa status` 看真实结构，再回第 1 节"代码放哪"决策，不要凭直觉落盘。

## 5. 工具未覆盖的补充规则（必守，audit 查不到）

### 5.1 组件：MCP 注册 + 页面注册（scaffold 之后必须人工/MCP 完成）
- **MCP 注册** `customComponent`：`name` 与 templateMapping 的 `key` 完全一致；`usedForType` 1=首页/2=个人中心；测试用 `Mall测试商场`(mallId 11916)。不注册则后台无法配置。
- **注册到目标页面**（json + wxml 同步）：`{page}/index.json` 的 `usingComponents` 加 `"/extra/components/{name}/index"`；`{page}/index.wxml` 顶部加 `<import src="/extra/templates/{name}.wxml"/>`。
  - 首页 `views/home/index_c/`、个人中心 `views/user/center/`、自定义页 `views/index/`。

### 5.2 页面：路由引入 + 埋点流程（scaffold 之后必须完成，顺序不可错）
- `config/route.js` 引入子路由：`const {feature} = require('./{feature}'); module.exports = [...{feature}, ...]`。
- **埋点流程**：`shell-mcp query_projects`(取 projectID) → `add_track_mark` → `query_track_marks`(取 mrk) → 回填 `config/{feature}.js` 的 `meta.mrk`。
- 路由 `rule` 正则需手动验证能匹配 `subpackage+path` 完整模式。

### 5.3 覆盖标准页面时
- `custom/{商场}/config/bin.js` 的 `act()` 加 `copy('views/index')`，否则文件不进 dist。
- wxml template data **必须透传 `isLogin`**：`data="{{...isLogin:isLogin}}"`，否则依赖 isLogin 的组件不加载。

### 5.4 命名（工具不查，写错不报但违规）
- 变量/函数小驼峰；class 样式 kebab-case；WXML `data-*` 与 JS `dataset` 小驼峰（区别于 prop 的 kebab-case）。
- 组件前缀 `mc-*`；定制版本后缀 `*_c`/`*_c/`；park 定制 `*_1`。
- 2 空格、单引号、**无分号**。

## 6. 交付前清单（工具自检 + 人工）

- [ ] `node bin/wxa.js audit --path <新代码目录>` exit 0（硬证据，不可跳）
- [ ] MCP 已注册（组件）/ 路由已引入 + 埋点 `meta.mrk` 已回填（页面）
- [ ] 已构建到 `dist/`（`npm run gulp:dev` 或 `npm run build`）并微信工具验证渲染
- [ ] 手动 lint：`npx eslint custom/{商场}`（项目无提交门禁，需自觉跑）
- [ ] 未改 `dist/` 与 `Mall/`；`.env.local` 的 `MALL` 正确

## 7. 平台接入说明

- **pi**：本文件在 `.joycode/skills/custom-dev-agent/SKILL.md`，pi 经 `.pi/settings.json` 的 `{"skills":["../.joycode/skills"]}` 自动发现，启动注入 name+description，收到定制开发需求时自动或 `/skill:custom-dev-agent` 触发。工具经 bash 调 `node bin/wxa.js`。
- **Claude Code / Cursor / Copilot**：把本文件整份作为项目规则加载；工具直接 `bash` 调 `node bin/wxa.js`（无需 pi）。子 skill 全文在 `.joycode/skills/{name}/SKILL.md`，按决策树用 `read` 加载。

## 8. 资源索引（按需 read 全文，不要背）

- **Skills**（21 个，`.joycode/skills/`）：见第 4 节决策树。
- **Rules**（`.joycode/rules/`）：开工前读 `README.md`，含 `image-component`/`naming`/`dataset-naming`/`css-style`/`wxml-template`/`js-code`/`CODING_RULES`。
- **Memory**（`.joycode/memory/`）：涉及接口口径/历史决策时读 `MEMORY.md`（会员卡数据、saveValue/saveConfig 分离、CustomV3 `res.d.data` 层级、getPageUrl 跳转、PayType 分流、集团层 MallID=10000 等）。
- **文档**：`AGENTS.md`、`custom/AGENTS.md`、`.claude/docs/01~05`、`build/README.md`。
