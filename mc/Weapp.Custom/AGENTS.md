# AGENTS.md

多租户微信小程序白标平台。单一代码库支持 180+ 商场定制版本,通过 Gulp 将标准版 `Mall/`(Git 子模块)与 `custom/` 合并输出到 `dist/`。**微信开发者工具始终打开 `dist/` 目录,源码改动需构建后才生效。**

## 必读约束

- ⚠️ **禁止自动构建**：AI agent 不得执行任何 gulp/build/release 等编译命令（含切 Node 版本后构建、绕过交互式确认）。改完源码只告知开发者手工编译，停止等待反馈。详见 `.joycode/rules/no-auto-build.md`。
- **Node 版本:14.21.3** (见 `.nvmrc`)。`node-sass@4`/`gulp-sass@4` 为原生模块,Node 16+ 会构建失败——这是头号环境陷阱。
- **`Mall/` 是 Git 子模块,当前为空**,需先执行 `git submodule update --init --recursive`。**禁止直接修改 `Mall/`**,所有定制通过 `custom/` 覆盖实现。
- **`.env.local` 必需且不提交 git**。构建在 `gulpfile.js` 启动时 `fs.readJsonSync('.env.local')`,缺失即崩溃。格式:`{ "MALL": "商场名" }`(商场名为 `custom/` 下的中文目录名)。
- `dist/`、`.env.local`、`node_modules/` 均不提交。

## 常用命令

| 命令 | 实际行为 |
|------|---------|
| `npm run gulp` | `gulp scripts`——监听 SCSS 变化编译 wxss(生产模式) |
| `npm run gulp:dev` / `gulp:ts` / `gulp:ts:dev` | 开发模式 / TS 监听 / TS 开发模式 |
| `npm run build` / `release` | `gulp build` / `gulp release`——完整构建(交互式确认)→ `dist/` |
| `npm run ext 10232` | 从服务端拉取并更新 `ext.json`(参数为 mallId) |
| `npm run bin:local` | 遍历 `custom/` 把商场列表**回写进 `.env.local`** 的 `list` 字段 |
| `npm run clean` | 清空并重建 `dist/` |
| `npm run check` | `node checkTrackConfig`——检查埋点配置 |
| `npm run iconfont` | SVG 转图标字体 |

⚠️ **`npm run lint` 和 `npm run prettier` 只针对 `custom/杭州复地活力广场` 单个商场目录**(见 `package.json` scripts)。改其他商场需手动指定路径:`npx eslint custom/{商场名}`。

**两套并行构建系统**:legacy `gulpfile.js`(上面这些命令)与模块化 `gulpfile2.js` + `build/tasks/`(对应 `:2` 后缀命令:`gulp2`/`build2`/`release2`/`iconfont2` 等)。新构建逻辑优先放 `build/tasks/`,但 `npm run build/release` 仍走 legacy。

## 校验

- **无测试套件**。`npm test` 直接 `echo Error && exit 1`。
- **无提交前门禁**:`.husky/` 只有 `post-commit`/`post-checkout`,`lint-staged` 配置仅 `git add`(无 lint)。提交前需**手动**跑 lint/typecheck。
- 类型检查范围见下文。

## 构建架构

合并顺序(见 `gulpfile.js` 的 `scripts`/`build`/`release` task):

1. 读 `.env.local` 取商场名
2. 复制 `Mall/` → `dist/`
3. 覆盖合并 `custom/{商场}/` → `dist/`(**会覆盖**同名文件)
4. 合并 `custom/定制通用文件夹/` → `dist/`(**不覆盖**已有文件,即商场优先)
5. 复制分包内 `components/`
6. 合并路由生成 `dist/app.json`
7. 编译 SCSS,注入商场 `_variables.scss` / `extra.scss`
8. 注入 `customapp.js` 到 `dist/app.js`

**优先级**:商场 `extra/` > `定制通用文件夹/extra/` > `Mall/`。通用层会自动合并,无需手动拷到商场目录。

**自定义构建钩子**:商场可放 `custom/{商场}/config/bin.js`,导出 `act`/`act2` 函数,会被注入到构建流水线(同 `custom/定制通用文件夹/config/bin.js`)。

**构建失败门**:`checkLoginVersion` 会对非白名单商场(`恒隆集团v2`/`香港置地`/`荟聚`)检测登录版本不一致并 reject 构建。

## 路由系统

路由规则在 `custom/{商场}/config/route.js`,构建时与标准版 `Mall/utils/route/routeConfig.js` 合并。

| 属性 | 说明 |
|------|------|
| `isHome` | 替换首页 |
| `isNew` | 新增页面(不清空已有页面) |
| `retain` | 保留老页面内容 |
| `subpackage` | 指定分包路径 |
| `auth` | 需登录 |
| `isPark` | park 模块定制(需放 park 同层级路径,命名 `*_1`) |

**关键**:代码相对路径按 `dist/` 中**最终位置**解析,而非源码位置。组件 JSON 中的 `usingComponents` 始终用**绝对路径**(如 `/components/mc-xxx/index`、`/extra/components/xxx/index`),避免相对路径在 dist 层级错乱。

## 代码规范

- 2 空格缩进、单引号、**无分号**(eslint `semi: ['error','never']`)
- 组件前缀 `mc-*`;定制版本后缀 `*_c` / `*_c/`;park 定制用 `*_1`
- eslint 全局变量:`wx`/`App`/`Page`/`getApp`/`Component`/`getCurrentPages`/`Behavior`/`requirePlugin`
- 新商场开发参考 `custom/定制通用文件夹/` 模板

## 类型检查

- `tsconfig.json`:`strict: true`,`types: ["miniprogram-api-typings"]`,**仅 include `./custom/**/*` 与 `./@types`**——`Mall/` 不在 TS 检查范围。
- `tsconfig.lib.json`:extends 主配置,`target: es5`、`outDir: lib`,供库输出。
- 监听 TS:`npm run gulp:ts`。

## 参考文档(深度内容见此,不在此重复)

- 金额展示：修改香港置地V2租借服务的金额、押金免费文案或积分与现金展示时，读取 [rental-money-display](.agents/skills/rental-money-display/SKILL.md)；其他模块明确要求沿用该口径时也可使用。
- `CLAUDE.md` → `.claude/docs/01-overview.md` ~ `05-skills.md`:概述/架构/路由/编码规范/skills
- `build/README.md`:gulpfile2 模块化构建系统详解、路径别名(`@/*`→`dist/`、`@custom/*`、`@mall/*` 等)
- `custom/AGENTS.md`:custom 目录结构与命名约定
- `WIKI.md`:项目百科
- `README.md`:初始化与 route 历史变更
