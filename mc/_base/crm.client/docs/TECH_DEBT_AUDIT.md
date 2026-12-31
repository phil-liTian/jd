# 前端技术债量化审计与优化路线图

> 审计时间：2026-09-04 · 基线提交 3af885f · 规模：132 个 .vue + 39 个 .ts，src 约 4.7 万行（pages 约 3.8 万行）
>
> 用途：架构优化 / 技术债偿还 / 大重构前的依据文档。偿还某一项后请更新对应章节状态。

## 总体判断

基础设施（请求封装、自动生成路由、微前端共享依赖处理）质量不错，技术债集中在应用层，三大主线：**API 层零类型 → 复制粘贴体系 → 超大组件**。三者有依赖关系：超大组件由复制粘贴喂养，拆组件前必须先抽公共层。

## ⚠️ 立即处理项（安全）

- **Azure 翻译服务密钥硬编码在源码**：`src/components/EditorI18n.vue`（多语言输入组件的机器翻译功能）。Key 已进 git 历史，应移到环境变量并轮换。

## 一、API 层零类型（收益最大的单点）

- 8 个 API 文件约 **242 个接口函数**，全部是 `(data: any) => 隐式 Promise<any>`，全项目无任何请求体/响应体类型定义；src 下 `any` 共 **813 处**（API 层占 247 处：account 50 / loyalty 48 / equity 44 / level 34 / customer 33 / timing 28 / upload 6）。
- `src/utils/request.ts` 本身无泛型，所有 `config` 参数均为 `any`。
- 后果：TS strict 名存实亡，字段名错误、响应嵌套契约（`{m,e,d:{bizCode}}`）只能靠运行时发现。
- **解法（已验证可行路径）**：后端有标准契约 `../mc-mdcrm/mc-application-cly/docs/api/openapi.json`，用 openapi-typescript 之类生成类型，再给 request 加泛型，一次到位。
- 小一致性瑕疵：`src/api/customer/index.ts` 单文件混用 `/api/clyconfig` 与 `/api/clyops` 两个前缀常量，其余文件均单前缀。

## 二、复制粘贴体系（约 4700–5200 行可合并，占 pages ~13%）

| # | 模式 | 规模 | 落点示例 | 建议 |
|---|------|------|---------|------|
| 1 | 整页/整弹窗克隆（仅差权限码/API/文案） | ~2700 行 | `operation/equity/AddUsageRule.vue` ↔ `AddDistributionRule.vue`；各自 4 个子组件同构；`plan/customer/list.vue` ↔ `plan/loyalty/list.vue` | 参数化（字段名/权限码/API）通用模板，一类规则只留一份实现 |
| 2 | grantTable 克隆（字段前缀 tuc→vgc 机械替换，含注释死代码） | ~200 行 | `operation/level/rule/grantTabs/grantTable.vue` ↔ `operation/account/rule/grantTabs/grantTable.vue` | 同 1，参数化合并 |
| 3 | 树加载三件套（loadTreeData + transformTreeData + 回显坍塌/递归查找） | ~450 行，**3 份，id 拼接规则已分叉**（裸 id vs type-id） | `AddTimingDialog.vue`、`TimingChanceTab.vue`、`AddMainFeatureDialog.vue` | 抽 `composables/useScopeTree.ts`，统一 id 约定 |
| 4 | 值类型/下拉字典逐字复制 | ~140 行 | `valueTypeMap`（AddMainFeatureDialog、TimingChanceTab）、precisionOptions 等（AddNumberDialog、NumberAccountTab） | `constants/` 收敛 |
| 5 | 发布状态机字典 getStatusInfo + statusMap | 5 份，~150–180 行 | plan/customer、plan/loyalty 的 list/edit、operation/equity/list | 收敛常量，消灭文案漂移 |
| 6 | 手写分页样板（共享 `components/Pagination` 仅 3 处使用，17 个页面手写 el-pagination；同页存在两种写法混用） | ~250–350 行 | operation/customer/list.vue 等 | 全量切换共享组件 + 搜索表单 hook |
| 7 | 34 处手写内联校验器（正整数/非负/0-100 近义实现） | ~150–250 行 | `PointExchangeRule.vue` 一处就有 15 个 | `utils/validators.ts` 校验器工厂 |
| 8 | 27 处手写 ElMessageBox.confirm 发布/禁用确认样板 | ~100 行 | plan/equity 各发布流程 | `useConfirmAction` 封装 |
| 9 | 已有轮子不用：`utils/parseTime` 零引用，各页自写 formatTime；`utils/img.ts` 上传函数族零引用 | ~50 行 | plan 两个 edit.vue 的 formatTime 逐字相同 | 删或统一 |
| — | 命名误导：`components/BasicInfoTab.vue` ↔ `components/tabs/BasicInfoTab.vue` 同名不同域 | — | — | 改名防误判 |

风险佐证：克隆改名出过事故（grantTable 前缀替换残留）；树回显 id 规则两处已分叉——**越晚收敛越难合并**。

## 三、超大组件（拆之前必须先完成第二部分的公共层抽取）

| 文件 | 行数 | 职责混杂点 |
|------|------|-----------|
| `plan/loyalty/components/AddMainFeatureDialog.vue` | 1864 | 树选择 + 指标参数映射 + 校验 + 回显 + 提交 |
| `plan/loyalty/components/TimingChanceTab.vue` | 1850 | 时机配置全链路，与 AddTimingDialog 共享已分叉的树逻辑 |
| `operation/equity/components/EquityQuotaRuleConfig.vue` | 1462 | 配额规则配置 |
| 500–1200 行档位 | 另有 ~15 个 | 见审计基线 |

拆分顺序：先抽公共层（字典常量 → 校验器 → 树组合函数 → 分页/搜索 hook），再拆组件，避免拆出逻辑副本。

## 四、工程化与卫生

**死依赖（可立即删）**：`vuex`（仅 `src/i18n/index.ts` 一处引用且恒 undefined 的失效路径，项目实际用 Pinia 并经模块联邦共享）、`sass-loader`（Webpack 专用，Vite 零引用）、`terser`、`@vitejs/plugin-legacy`（装了未启用，minify 用 esbuild）、unplugin-vue-components 的 `VantResolver`（项目无 vant 依赖）。

**死文件**：`mock/` 三个 group-scheme-*.html（零引用）、`src/i18n/translate.cjs`、根目录 `.doc-init-*.json`（doc-init 扫描残留）、`.dev-server.log`。

**ESLint 防线放松**（类型防线只剩 vue-tsc）：`eslint.config.js` 关闭了 `no-explicit-any`、`no-unused-vars`（含 TS 版）等。建议恢复 unused-vars（error）、no-explicit-any 以 warn 起步随重构清零。

**绕过请求封装的 3 处裸 axios**（跳过鉴权/错误处理/loading）：`src/api/upload.ts`、`src/components/EditorI18n.vue:308`、`src/components/ElInputI18n.vue:291`。

**构建优化**：无 manualChunks/vendor 分包、无产物分析手段（可装 rollup-plugin-visualizer）；生产无 sourcemap（建议 hidden 模式供错误监控）；`build.target: chrome89` 与 `esbuild.target: es2022` 不一致，且 chrome89 与未启用的 legacy 插件重复预留。

**杂项**：`src/router/index.ts` 守卫混装登录跳转/权限加载/i18n lang 补全三件事且残留 `console.log` 调试日志，宜拆分职责；`stores/index.ts` 用模块级普通变量做并发去重，store 重建后状态可能错乱；TODO/FIXME 仅 5 处，可控。

**i18n 去留（需拍板）**：框架已接线（bootstrap/router/LanguageSelector 引用），但 `src/i18n/locales/*.json` 三个文件全是空 `{}`，UI 文案 119 处硬编码中文；vue-i18n 目前只承载 `getLocalesKey()` 业务数据多语言取值。留则补 locales，弃则拆除空转代码与 vuex 耦合。

## 建议实施顺序

1. **清死物 + 密钥外移轮换**（半天，零风险）——死依赖、死文件、console.log、Azure Key
2. **OpenAPI 生成 API 类型**（收益最大，找回 TS 价值）
3. **抽公共层**：constants/字典 → validators 校验器工厂 → useScopeTree → 共享分页/搜索 hook
4. **合并整页克隆**：规则四连 → 列表/编辑双生子 → grantTable/accountTree
5. **拆超大组件**（基于 3 的成果自然变薄）
6. ESLint 逐条收紧、构建优化（分包/sourcemap/target 统一），随 2–5 同步跟进
