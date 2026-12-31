# Skills 优化计划表（文档修订已落实）

<!-- @user: 刘勇 -->

> 本表记录原计划的执行和复核结果。范围仅限 Skill 文档及其引用资料，不包含运行时代码或 `wxa` 实现。

## 优先级图例
- **P0** 幻觉 / 事实错误 ｜ **P1** 与 wxa 工具脱节 ｜ **P2** 冗余/冲突 ｜ **P3** 联动/可选

## 计划表

| # | Skill | 问题（证据） | 优化方案 | 优先级 | 状态 |
|---|---|---|---|---|---|
| 1 | common-components | `mc-popup`、`memberQrcode` 位于共享层 `extraComponents/`，部分参考的注册路径仍带源码前缀 | 同步 Skill 和引用资料，按 `dist/` 根路径注册 | P0 | 文档已修订 |
| 2 | common-utils-helper | 运行时不含 `custom/定制通用文件夹/` 源码前缀，页面层级不固定 | 主文档及引用资料按具体调用位置给出导入示例，核对行为模块的导出 | P0 | 文档已修订 |
| 3 | create-project | 定制模版没有 `ext.json`；`bin/setExtJson.js` 只用本地映射改写已有 `dist/ext.json` | 区分初始化模版和共享层，请开发者提供或确认商场源配置，不让 Agent 执行 `npm run ext` | P0 | 文档已修订 |
| 4 | create-custom-component | scaffold 生成四件套和模板，不写映射；单目录 audit 不查映射 | 保留工具入口，补生成物校正和映射、注册的人工核对步骤 | P1 | 文档已修订 |
| 5 | create-page | scaffold 的四件套目录与路由占位不一致；audit 不查路由 | 说明如何对齐目录与路由，分别核对 H5 `rule` 和小程序页面入口 | P1 | 文档已修订 |
| 6 | common-components | `status` 的组件清单只覆盖 `extra/components/` | 用 `status` 初筛，另查 `extraComponents/` 和 `Mall/components/` | P1 | 文档已修订 |
| 7 | common-utils-helper | 查函数存在无具体命令 | 加 grep -rn 明确命令 + 路由指向 wxa status | P1 | ✅ 完成 |
| 8 | feature-reuse | `sharedComponents` 不是完整依赖清单 | 用 `status` 初筛，再按最终位置核对 JS、JSON、WXML、SCSS 依赖 | P1 | 文档已修订 |
| 9 | weapp-developer-tools | 旧 `workflows/` 与独立 Skill 不完全一致 | 独立 Skill 优先，旧文档仅供参考，根据任务选择 `wxa` 命令 | P2 | 文档已修订 |
| 10 | publish-miniprogram | 发布前构建指引未明确区分人和 Agent；发布入口也会构建 | 构建及带构建的上传入口由开发者执行，上传成功后衔接 `release-history-tracker` | P3 | 文档已修订 |
| 11 | route-link-finder | `status` 可列商场目标路径，但不含匹配 `rule` | 用 `status` 初筛，回查定制路由源码及全局 `routeConfig.js` | P3 | 文档已修订 |
| 12 | 多个 | 部分 `description` 为英文 | 暂不批量翻译，保留原触发词 | P3 | 跳过；未做触发效果评测 |

## 无需改动（质量高 / 自成体系）
- 有脚本且完善：query-trace-logs、release-history-tracker、add-gift、add-promotion、figma-to-component、config-driven-component
- 不在本次修订范围：project-structure-analyzer、relay-to-component
- 已优化：custom-dev-agent（工具优先版）

## 执行总结
- 原计划的 9 个 Skill 均已核对；补修事实错误、引用示例和 `wxa` 的能力边界。
- 已知的组件和页面 scaffold 问题以文档校正步骤覆盖，生成器本身未修复。
- 核验依据：组件入口、工具导出、`bin/wxa.js`、`bin/setExtJson.js`、路由样本和构建配置；只做静态检查，不执行构建或发布。
