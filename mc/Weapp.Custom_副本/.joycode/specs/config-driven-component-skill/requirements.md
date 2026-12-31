# Requirements Document

## Introduction

本规约将"珠光集团配置接入 SOP"固化为一个可复用的 skill,命名为 `config-driven-component`,用于指导微信小程序定制项目快速接入配置中心(V2 configList2),实现"后台可视化配置 → 小程序读取配置 → 组件动态渲染"的标准化流程。

该 skill 将作为项目级技能放置在 `.joycode/skills/config-driven-component/` 目录下,包含完整的使用指南、脚本模板、案例代码与联调清单。

## Requirements

### Requirement 1 - Skill 结构与文档完整性

**User Story:** 作为开发者,需要一个结构完整的 skill 目录,以便快速查阅配置接入的完整流程。

#### Acceptance Criteria

1. skill 目录必须位于 `.joycode/skills/config-driven-component/`,包含 `SKILL.md`、`scripts/`、`examples/` 三个核心部分。
2. `SKILL.md` 必须包含以下章节:
   - 概述与适用场景
   - 配置后台地址与路由说明
   - V2 configList2 数据结构规范(tabs/configItems/configValues)
   - saveConfig/saveValue 接口调用示例
   - getCustomConfig 读取与解析示例
   - 组件改造模板(至少包含 3 种典型场景)
   - 降级容错最佳实践
   - 联调验证清单
3. `scripts/` 目录必须包含 4 个模板文件:init-config-template.js、save-value-template.js、verify-config.js、integration-checklist-template.md。
4. `examples/zhuguang-case/` 必须包含珠光集团完整案例的代码片段(switchMall/memberCard/activity)。

### Requirement 2 - 配置初始化脚本模板

**User Story:** 作为开发者,需要一个可复制的配置初始化脚本模板,以便快速为新的定制项目创建配置结构。

#### Acceptance Criteria

1. `init-config-template.js` 必须使用 Node 内置 `https` 模块,无第三方依赖。
2. 脚本顶部必须包含清晰的占位符注释:`HOST`、`PATH`、`MALL_ID`、`KEY`、`COOKIE`、`configItems`、`configValues`。
3. `configItems` 结构必须符合 V2 规范,包含至少 1 个 Tab 与 1 个 configItem,且给出 list/image/select 三种类型的示例。
4. 脚本必须显式传入 `MallID` 字段覆盖自动注入。
5. 脚本执行成功后打印 HTTP 状态与响应体,失败时打印错误并 exit(1)。

### Requirement 3 - 默认值写入脚本模板

**User Story:** 作为开发者,需要一个默认值写入脚本模板,因为 saveConfig 首次只写结构,默认值需单独调用 saveValue。

#### Acceptance Criteria

1. `save-value-template.js` 必须调用 `/api/customv3/CustomPage/saveValue` 接口。
2. `configValuesJson` 必须与 `init-config-template.js` 中的结构一致。
3. 脚本顶部包含相同的占位符注释,便于开发者快速修改。
4. 执行成功后打印响应,失败 exit(1)。

### Requirement 4 - 配置读取验证脚本

**User Story:** 作为开发者,需要一个验证脚本,确认配置已成功写入且字段齐全。

#### Acceptance Criteria

1. `verify-config.js` 必须调用 `/api/customv3/CustomPage/getConfig` 接口。
2. 脚本必须解析 `configItemsJson` 与 `configValuesJson`,打印 Tab 数量、字段列表与值类型。
3. 脚本必须包含验收检查逻辑,对比期望字段与实际字段,缺失时 exit(2)。
4. 全部字段齐全时 exit(0)。

### Requirement 5 - 组件改造模板文档

**User Story:** 作为开发者,需要在 SKILL.md 中看到三种典型组件的改造模板,以便直接复制代码。

#### Acceptance Criteria

1. 必须包含 **switchMall 场景**(商场 Logo 列表配置):
   - 配置结构:list 类型,子项含 mallId(input) + logo(image)
   - 读取方式:getZhuguangHomeConfig → 匹配 mallId 合并到 mall.Image
   - 降级策略:保留原始 mallInfoList,不报错
2. 必须包含 **memberCard 场景**(会员卡背景图配置):
   - 配置结构:image 类型
   - 读取方式:getZhuguangHomeConfig → setData bgImage → wxml style 绑定
   - 降级策略:scss 默认渐变兜底
3. 必须包含 **activity 场景**(动态 Tab + 多取数源配置):
   - 配置结构:list 类型,子项含 label(input) + sourceType(select)
   - 读取方式:getZhuguangHomeConfig → 覆盖 tabs → 按 sourceType 路由到不同 API
   - 降级策略:DEFAULT_TABS + DEFAULT_LIST_MAP 兜底
   - UI 复用规则:promotion 与 gift 共用三列小卡片,coupon/activity/sns 各自独立

### Requirement 6 - 降级容错最佳实践

**User Story:** 作为开发者,需要在 SKILL.md 中看到降级容错的代码规范,避免线上事故。

#### Acceptance Criteria

1. 必须明确禁止在配置读取失败时使用 `wx.showToast` 等用户可感知的报错。
2. 必须推荐使用 `console.warn` 记录错误日志。
3. 必须提供"先渲染默认数据,再异步合并配置"的模式示例(避免空列表)。
4. 必须说明 `getCustomConfig` 的 `isSavePromise` 缓存机制(5s 内多组件共享请求)。

### Requirement 7 - 联调验证清单模板

**User Story:** 作为开发者,需要一个联调验证清单模板,确保接入后功能正常。

#### Acceptance Criteria

1. `integration-checklist-template.md` 必须包含:
   - 自动化验证结果表(语法/依赖/接口/降级)
   - 真机核对清单(按组件分类,每个检查点可勾选)
   - 配置变更即时生效验证
   - 降级容错验证(拦截 getConfig 返回 500)
   - 已知限制说明
2. 模板必须使用 Markdown checkbox 格式 `- [ ]`,便于开发者逐项核对。

### Requirement 8 - 珠光集团完整案例

**User Story:** 作为开发者,需要参考珠光集团的完整实施案例,理解 SOP 的实际应用。

#### Acceptance Criteria

1. `examples/zhuguang-case/` 必须包含:
   - `switchMall.js` — switchMall 组件改造后的 index.js 核心代码片段
   - `memberCard.js` — memberCard 组件改造后的 index.js 核心代码片段
   - `activity.js` — activity 组件改造后的 index.js 核心代码片段
   - `activity.wxml` — activity 组件 wxml 核心结构片段
   - `README.md` — 案例说明,包含配置 key、MallID、后台地址
2. 每个代码片段必须包含关键注释,说明改造点与配置字段映射关系。