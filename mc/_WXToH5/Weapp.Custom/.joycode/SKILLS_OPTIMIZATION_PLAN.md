# Skills 优化计划表（执行完毕）

> 基于「工具优先 / 抗幻觉」视角审查全部 21 个 skill。证据来自真实文件系统核实。
> ✅ P0-P3 计划项已全部处理。

## 优先级图例
- **P0** 幻觉 / 事实错误 ｜ **P1** 与 wxa 工具脱节 ｜ **P2** 冗余/冲突 ｜ **P3** 联动/可选

## 计划表

| # | Skill | 问题（证据） | 优化方案 | 优先级 | 状态 |
|---|---|---|---|---|---|
| 1 | common-components | 扩展组件位置错：称 mc-popup 在「定制通用文件夹/extra」，实测共享层仅 mc-confirm/mc-image/mc-switch；mc-popup 只在个别商场；memberQrcode 在 extraComponents/ | 修正真实位置 + 补 mc-switch + 指向 wxa status | P0 | ✅ 完成 |
| 2 | common-utils-helper | import 路径 `../../custom/定制通用文件夹/...` 是源码路径，构建后 dist 不存在（实测真实代码用 `../../extraUtils/extraUtils`） | 改为 dist 路径 + 标注组件/页面两种出发深度 | P0 | ✅ 完成 |
| 3 | create-project | 步骤2/3 矛盾；说「从定制模版复制 ext.json」但定制模版无 ext.json；两个目录用途不清 | 重写：ext.json 用 `npm run ext` 拉取 + 理清两个目录 | P0 | ✅ 完成 |
| 4 | create-custom-component | 手写模板/错误表被 wxa scaffold/audit 覆盖，未引导工具 | 开头加 wxa scaffold + 末尾加 wxa audit | P1 | ✅ 完成 |
| 5 | create-page | 同 #4 | 开头加 wxa scaffold page + 检查清单加 wxa audit | P1 | ✅ 完成 |
| 6 | common-components | 顶部「先查是否已存在」纯靠 grep | 指向 wxa status（随 #1 一起改） | P1 | ✅ 完成 |
| 7 | common-utils-helper | 查函数存在无具体命令 | 加 grep -rn 明确命令 + 路由指向 wxa status | P1 | ✅ 完成 |
| 8 | feature-reuse | 检查定制通用文件夹手动 ls | 加 wxa status（sharedComponents 字段） | P1 | ✅ 完成 |
| 9 | weapp-developer-tools | workflows/(11 文件)与独立 skill 冗余/潜在不一致 | 核对 create-component.md 与 skill 一致后，SKILL 加指引「优先独立 skill」+ 接入 wxa | P2 | ✅ 完成 |
| 10 | publish-miniprogram | 缺发布前 build + 发布后记录联动 | 补「发布前 npm run build」+「发布后 release-history-tracker 记录」 | P3 | ✅ 完成 |
| 11 | route-link-finder | routeConfig.js ~50KB grep 难 | 商场层路由指向 wxa status；全局仍 grep | P3 | ✅ 完成 |
| 12 | 多个 | description 英文（common-components 等） | 中文化 | P3 | ⏭ 评估后跳过：现有触发器已工作，改 frontmatter 反而可能影响触发匹配，收益 < 风险 |

## 无需改动（质量高 / 自成体系）
- 有脚本且完善：query-trace-logs、release-history-tracker、add-gift、add-promotion、figma-to-component、config-driven-component
- 内容准确：project-structure-analyzer、route-link-finder、relay-to-component
- 已优化：custom-dev-agent（工具优先版）

## 执行总结
- 共改 9 个 skill 文件 + 1 个计划表，零运行时风险（仅改文档，不动代码/构建）
- 核心收益：3 处事实错误（幻觉源）修正；5 处规则性 skill 接入 wxa 工具（status 取事实 / scaffold 生成 / audit 校验），把「靠记忆」变「靠工具」
- 验证方式：每处改动均用真实文件系统证据支撑（grep 真实代码、ls 真实目录、package.json scripts）
