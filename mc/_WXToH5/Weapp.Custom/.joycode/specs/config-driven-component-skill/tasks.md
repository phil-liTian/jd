# Implementation Tasks

## Task Overview
- 总任务数:6
- 任务分类:目录创建、SKILL.md 编写、脚本模板编写、案例代码整理

## 目录与结构任务

- [ ] 1. 创建 skill 目录结构
  - 创建 `.agent/skills/config-driven-component/` 目录
  - 创建子目录 `scripts/` 与 `examples/zhuguang-case/`
  - 交付:目录结构符合 design.md §2.5 规范
  - _Requirements: 1.1_

## 核心文档任务

- [ ] 2. 编写 SKILL.md 完整使用指南
  - 按 design.md §2.1 章节规划编写,包含 8 个章节
  - 配置后台说明需包含 3 个路由地址 + 3 个 API 路径
  - 数据结构规范需给出 configItemsJson 与 configValuesJson 完整示例
  - 组件改造模板需包含 3 种场景的配置结构 + 读取代码 + 降级策略
  - 降级容错最佳实践需包含 2 种代码模式示例
  - 交付:SKILL.md 文件,约 300-500 行
  - _Requirements: 1.2 5.1 5.2 5.3 6.1 6.2 6.3 6.4_

## 脚本模板任务

- [ ] 3. 编写 init-config-template.py 配置初始化脚本模板
  - 参考 design.md §2.2,顶部包含 6 个占位符注释
  - configItems 示例包含 2 个 Tab,覆盖 list/image/select 三种类型
  - 显式传入 MallID,打印 HTTP 状态与响应体
  - 交付:scripts/init-config-template.js,约 100-150 行
  - _Requirements: 2.1 2.2 2.3 2.4 2.5_

- [ ] 4. 编写 save-value-template.py 与 verify-config.py 脚本模板
  - save-value-template.js: 调用 saveValue 接口,仅传 key + configValuesJson + MallID
  - verify-config.js: 调用 getConfig 接口,解析并打印 Tab 数量/字段列表/值类型,包含验收检查逻辑
  - 交付:scripts/save-value-template.js (约 60 行) + scripts/verify-config.js (约 80 行)
  - _Requirements: 3.1 3.2 3.3 3.4 4.1 4.2 4.3 4.4_

- [ ] 5. 编写 integration-checklist-template.md 联调验证清单模板
  - 包含自动化验证结果表(语法/依赖/接口/降级)
  - 真机核对清单按组件分类,每个检查点使用 `- [ ]` 格式
  - 包含配置变更即时生效验证 + 降级容错验证 + 已知限制说明
  - 交付:scripts/integration-checklist-template.md,约 50-80 行
  - _Requirements: 7.1 7.2_

## 案例代码任务

- [/] 6. 整理珠光集团完整案例代码片段
  - 从珠光集团项目中提取 switchMall/memberCard/activity 三个组件的核心改造代码
  - 每个代码片段包含关键注释,说明改造点与配置字段映射
  - 编写 README.md 说明案例背景(配置 key、MallID、后台地址)
  - 交付:examples/zhuguang-case/ 下 5 个文件(switchMall.js/memberCard.js/activity.js/activity.wxml/README.md)
  - _Requirements: 8.1 8.2_