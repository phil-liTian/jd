---
name: config-driven-component
description: Use when integrating backend-configurable component data in WeChat mini-programs, generating config via Python scripts, or converting existing components to config-driven patterns
---

# 配置驱动组件

## Overview

后台可视化配置组件数据，小程序读取并渲染。核心数据流：后台填写 → `saveConfig` 写入 → `getConfig` 读取 → 组件渲染。

`configValuesJson` 键名直接用 `configItem.key`，**不加 Tab 名称前缀**。读取后 `JSON.parse` 得到平铺对象，组件直接 `cfg.bgImage`、`cfg.list` 取值。`instance` 的 `isSavePromise: true` 在 5s 内对同一 key 只发一次请求，多组件不需自行缓存。

## When to Use

**适用：**
- 需要后台可视化维护的组件数据（Logo 列表、背景图、动态 Tab）
- 全新接入配置中心 V2
- 已有 key，需改造现有组件读取配置
- 配置读取失败需要降级容错

**不适用：**
- 纯静态页面（无后台配置需求）
- V1 配置中心（`addMallExtentionConfig`，不支持分类类型）

## 本地化 vs SaaS 差异

| 能力 | SaaS 后台 (mpCustom) | 本地化 (weapp 读取侧) |
|------|----------------------|------------------------|
| `required` 必填 | 保存时校验、空值标红阻断 | 忽略，不影响读取 |
| `imageCheck` 图片宽高 | 上传时实时校验精确宽高 | 忽略，读到的就是已上传路径 |
| `multiple` 多选分类 | category-* 可开多选，值存为 `["父id|子id",...]` 数组 | **单选仍为字符串**，多选为数组，需分别处理 |
| `hidden` 隐藏项 | 填值界面不渲染、不参与必填校验 | 读到的是空值（未填），按需忽略 |
| `list` / `group` 嵌套 | 支持无限递归 | **不支持**自动渲染多层，需业务自行遍历 |

> `required` / `imageCheck` / `hidden` 对本地化读取透明；`multiple` 改变分类类型的值形态（字符串 vs 数组）；多层 `list` / `group` 嵌套需自行处理。详见 `workflows/config-items-reference.md`。

## 决策树

```
需要配置驱动组件？
├── 全新接入（第一次）→ workflows/generate-config.md
├── 已有 key，改造组件 → workflows/component-templates.md
├── 不确定 configItem 类型 → workflows/config-items-reference.md
└── 配置读取失败 / 降级策略 → workflows/fallback-patterns.md
```

## configItem 类型速查

15 种类型（10 基础 + 5 分类选择）。完整说明见 `workflows/config-items-reference.md`。

### 基础类型

| # | type | 说明 | 读取值形态 |
|---|------|------|-----------|
| 1 | `input` | 文本输入 | `string`；`supportLink:true` 时为 `{url,...}` |
| 2 | `image` | 图片上传 | URL `string`；`supportLink:true` 时为 `{url,link}` |
| 3 | `color` | 颜色选择 | 十六进制 `string`，如 `"#f7f7f7"` |
| 4 | `link` | 链接选择器 | `{Url,...}` 对象，**可能为 null** |
| 5 | `list` | 列表（多项数组） | `array`，每项由 `children` 定义 |
| 6 | `group` | 字段组合（单对象） | `{}` 对象，字段由 `children` 定义 |
| 7 | `select` | 下拉选择 | `string`，值为 `options[].value` |
| 8 | `radio-group` | 单选按钮组 | `string`，同 select |
| 9 | `richtext` | 富文本 | HTML `string` |
| 10 | `datetime` | 日期时间 | `string`，如 `"2024-06-01 10:00:00"` |

> `list` 与 `group` 均通过 `children` 定义子项，支持递归嵌套。区别：list → 数组（多项），group → 单对象（一组字段）。

### 分类选择类型（V2 专属）

| type | 说明 | 存储格式 |
|------|------|---------|
| `category-article` | 文章分类 | `"父id|子id"` |
| `category-activity` | 活动分类 | `"父id|子id"` |
| `category-promotion` | 优惠券分类 | `"父id|子id"` |
| `category-tuan` | 团购分类 | `"父id"` （平铺，仅一级） |
| `category-gift` | 礼品分类 | `"父id"` （平铺，仅一级） |

> 仅 V2（configList2）支持。读取时按 `|` 拆分 ID 调用对应列表接口。**`multiple: true` 时存储为数组 `["父id|子id", ...]`，单选仍为字符串。**

## 文件索引

| 文件 | 内容 | 何时读取 |
|------|------|---------|
| `workflows/generate-config.md` | 完整生成配置流程 | 全新接入时 |
| `workflows/component-templates.md` | 组件改造代码模板 | 改造组件时 |
| `workflows/config-items-reference.md` | 15 种 configItem 类型参考 | 不确定字段类型时 |
| `workflows/fallback-patterns.md` | 降级容错 + 验证清单 | 处理异常时 |
| `scripts/init-config-template.py` | saveConfig 脚本模板 | 复制到项目 temp/ 后执行 |
| `scripts/save-value-template.py` | saveValue 脚本模板 | saveConfig 之后执行 |
| `scripts/verify-config.py` | 验证配置已写入 | 执行后验证 |
| `examples/zhuguang-case/` | 珠光集团完整案例 | 参考实现细节 |

## 配置后台地址

| 环境 | 地址 |
|------|------|
| 正式 | `https://custom.mp.mallcoo.cn` |
| 测试 | `https://custom.mp-t.mallcoo.cn` |

路由：`/a/custom/common/ConfigList2/index`（查看所有配置）

## 脚本使用规范

**单 key 单脚本原则：** 一个配置 key = 一个脚本（`init-{configKey}-config.py`）。同一 key 下所有配置项合并进同一脚本，一次 fetch → 全部 merge → 一次回写。新增配置项时在同一脚本内追加，不新建脚本。

> `saveConfig`/`saveValue` 对同一 key 整体覆盖写入，多脚本会互相踩踏。

**执行流程：**
1. 复制模板 → `custom/{项目}/temp/init-{configKey}-config.py`
2. 修改占位符（COOKIE、MALL_ID、KEY 等）
3. 执行脚本初始化配置
4. 同理执行 save-value、verify-config

## Common Mistakes

- **saveConfig 覆盖生产值**：重复执行 `saveConfig` 会覆盖已有配置值，生产环境慎用
- **多脚本写同一 key**：会互相踩踏，务必合并为单脚本
- **configValuesJson 加 Tab 前缀**：键名直接用 `configItem.key`，不加 Tab 名
- **读取配置用 `ready()` / `onLoad()`**：应使用 `lifetimes.attached()`
- **配置失败弹 Toast**：应 `console.warn` + 静默降级，禁止用户可感知报错
- **多选分类值形态混淆**：`multiple: true` 的 category-* 存为数组 `["父id|子id", ...]`，单选为字符串；读取侧须按值形态分别处理或统一归一为数组
