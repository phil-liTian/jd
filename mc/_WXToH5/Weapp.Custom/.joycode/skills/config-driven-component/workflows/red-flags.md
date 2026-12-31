# 配置驱动组件 - 踩坑实录

配置中心联调、schema 同步、字段映射中遇到的问题。动手前先查这里。

## 1. saveConfig 会用占位默认值覆盖生产真实配置

**现象**：跑 `init-{组件}-config.py` 同步 schema 到生产后，该商场配置中心里原有的真实 Tab 名 / 图片 / 文案被脚本里的占位默认值（如 `本周推荐`、`https://i1.mallcoo.cn/xxx.png`）覆盖。

**根因**：`/api/customv3/CustomPage/saveConfig` 接口的 payload 同时带 `configItemsJson`（schema）和 `configValuesJson`（值），后端整体保存，不区分「只更新 schema 保留值」。

**规避**：
- 跑前先在配置中心 UI 看一眼该 key 是否已有真实数据；有则把脚本 `config_values` 改成真实内容再跑，或先备份。
- 默认先跑测试环境（`mp-t.mallcoo.cn`），验证 schema 生效后再上生产。
- 生产环境属于「影响线上、不可逆」操作，跑前必须与用户确认（见全局 git-workflow / 执行谨慎原则）。

## 2. saveConfig 成功返回 bizCode=1，不是 0

**现象**：响应 `{ m:1, e:"", d:{ bizCode:1, msg:"", data:true } }`。CLAUDE.md 里 customv3 约定写的是 `bizCode:0` 成功，容易误判 1 为失败。

**实际**：saveConfig 接口以 `bizCode:1` + `msg:""` + `data:true` 表示成功。判据看 `m==1` 且 `msg` 为空且 `data` 真值。若 `msg` 非空或 `data` 非 true 才是失败。

**动作**：跑完脚本后，到配置中心 UI 确认新字段（如 `Tag` / `DateIcon`）确实出现，以 UI 为准。

## 3. 设计稿字段多于 schema 时需新增字段并重跑 init

**场景**：Figma 卡片有「日期 + 标题 + tag」三段文本 + 可选 icon，但配置 schema 只有 `Title` / `SubTitle`。

**流程**：
1. 在 init 脚本 `config_items` 的 `children` 里加新字段（input / image / link），`id` 用 `section_id_prefix + N` 且 N 不与已有冲突（31/32/33/34 已占用，从 35 起）。
2. 同步在 `config_values` 默认值里给每个 tab 的 items 加新字段（空字符串）。
3. 更新 `keyDescription` 文案。
4. 用有效 Cookie（生产 / 测试分开）重跑脚本同步。
5. 组件 JS 的 item 映射里加新字段；可选字段（如 icon）空则不渲染：`DateIcon: item.DateIcon ? common.formatImgUrl(item.DateIcon, w, h, 3, 80) : ''`。
6. wxml 里用 `wx:if="{{item.Tag}}"` / `wx:if="{{item.DateIcon}}"` 控制显隐。

**字段命名**：key 用 PascalCase（`Tag` / `DateIcon`），与现有 `ImageUrl` / `JumpUrl` / `Title` / `SubTitle` 一致；配置项 `name` 用中文（「标签」「日期图标」）。

## 4. 生产 vs 测试 Cookie / Host 要配对

| 环境 | HOST | 身份 |
|------|------|------|
| 测试 | `mp-t.mallcoo.cn` | 测试账号 Cookie |
| 生产 | `mp.mallcoo.cn` | 生产 Cookie + `DEV_T_ACCOUNT_IDENTITY` / `_mallcoo_t_dev_token`（dev 身份令牌切换到目标商场） |

生产 Cookie 里的 `DEV_T_ACCOUNT_IDENTITY` 是「在配置中心切换到某个商场身份」的令牌，配合生产 Host 操作目标 MallID。测试和生产 Cookie 不能混用。

## 5. MallID 要对

荟聚商场 MallID = 10228。脚本里 `MALL_ID` 必须与目标商场一致，否则配置写到错误商场。脚本顶部的 `KEY`（如 `HjHomeCustomSection`，驼峰）也要与组件 `getCustomConfig({ key })` 完全一致。

## 6. 一次执行脚本存放在 temp/，不进 scripts/

模板脚本在 `scripts/`，复制到 `custom/{项目}/temp/init-{configKey}-config.py` 改占位符后执行。`temp/` 是一次性初始化脚本位置，不是持久代码；`scripts/` 是模板，不应直接执行。

> ⚠️ 脚本按**配置 key** 命名（`init-{configKey}-config.py`），**不是**按组件名命名。原因见第 9 条：一个 key 只能有一个脚本。

## 6.1 一个配置 key 只能有一个脚本，禁止按配置项/组件拆多脚本

**❌ 错误做法**：一个 configKey（如 `xtdHomeConfig`）下有多个配置项（bottomBar / officeServices / residentServices…），为每个配置项各建一个脚本（`init-office-services-config.py`、`init-resident-services-config.py`…）。

**为什么是坑**：
- `saveConfig` / `saveValue` 对同一 key 是**整体覆盖**写入。多个脚本各自 fetch → merge → 回写同一个 key，后跑的脚本会用自己内存里的旧快照覆盖前一个脚本刚写入的内容，**互相踩踏**。
- 改配置时不知道该改哪个脚本，容易改错脚本（曾发生：应改 `init-xtd-home-config.py` 却改了 `init-resident-services-config.py`）。
- schema id 分散在多脚本，id 冲突难排查。

**✅ 正确做法**：
- **一个 configKey = 一个脚本**，脚本名用 `init-{configKey}-config.py`（如 `init-xtd-home-config.py`）。
- 该 key 下所有配置项（bottomBar / officeServices / residentServices…）的 schema 常量、value 常量、`_merge_xxx()` 合并函数**全部合并进这一个脚本**。
- 主合并入口（如 `merge_bottom_bar()`）依次调用各 `_merge_xxx()`，一次 fetch → 全部 merge → 一次回写。
- 新增配置项时在**同一脚本**内追加常量对 + `_merge_xxx()` + merge 链调用 + dry-run 预览 + 回读校验，不新建脚本。

**发现多脚本时**：把冗余脚本的配置项逻辑合并进主脚本后删除冗余脚本。

## 7. formatImgUrl 的 w/h 是服务端取图尺寸

`common.formatImgUrl(url, width, height, mode, quality)`：width/height 是请求服务端按多大像素取图（控制流量/清晰度），不是显示尺寸。按卡片 rpx 尺寸传（如整图背景卡 480×704）。显示尺寸由组件 CSS 控制。

## 8. 可选配置项「不配置不显示」的写法

- 图片可选：`DateIcon: item.DateIcon ? common.formatImgUrl(item.DateIcon, w, h, 3, 80) : ''`，wxml `wx:if="{{item.DateIcon}}"`。
- 文本可选：`Tag: item.Tag || ''`，wxml `wx:if="{{item.Tag}}"`。
- 整行可选（如日期行）：外层 `wx:if="{{item.SubTitle}}"`，icon 再嵌一层 `wx:if`。
