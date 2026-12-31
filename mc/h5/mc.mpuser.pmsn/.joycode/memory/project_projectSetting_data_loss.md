---
name: projectSetting 数据丢失修复
description: projectSetting.vue 权限保存静默丢失数据的根因、两层兜底方案、nodeExists 漏查集团树的隐患修复
type: project
---

# projectSetting.vue 权限数据静默丢失修复

## 根因(待后端确认)

`getInnerGroupList`(organization/group/innerList/)只返回 221 个集团,该账号已选的 44 个集团中 34 个不在其中(权限过滤还是停用未知)。这些集团下的项目在 UI 树上无法回显,提交时被 `getGroupIds` 遍历不到而静默丢弃。

**Why:** UI 无法展示 ≠ 用户取消,直接丢弃会导致权限数据越改越少。
**How to apply:** 任何"提交时收集勾选状态"的组件,都要考虑入参数据中有部分无法在 UI 回显的情况,需兜底合并。

## 两层兜底(已实施)

1. **兜底 ①(集团数据)**: `initialOrgNodes` 初始快照 + `unmatchedGroupCodes`,提交时把不可展示集团的原始选中数据合并回 orgIds/codes。
2. **兜底 ②(项目数据)**: 原 mallIdList 中未勾选的项目,递归查树判断节点是否存在——不存在(无法展示)则合并保留;存在(用户可勾选/取消)视为主动取消,不合并。

## 兜底 ② 的隐患修复(用户发现)

原 `nodeExists` 只查单项目树 projectTree。场景:项目 X 在集团 A 树下勾选,用户在集团 A 取消勾选 X,但 X 不在单项目树(如不属于当前城市)→ 被误判"不可展示"→ 合并回来,取消失效。
修复:nodeExists 同时查 projectTree(按 id 匹配)和 groupList[].node(已加载集团树,按 orgType==3 节点的 code 匹配)。懒加载闭环:用户能取消某项目说明其集团树已加载,必能查到。

## 其他修复

- 预加载循环 findIndex=-1 防护(原代码抛 TypeError 被空 catch 吞掉,中断所有后续预加载)。
- 恢复被注释的 `$emit("saveOrgSelect")`。

## 状态

- 保留精简日志 `[ProjectSetting] 提交对比` + 兜底 warn,供测试环境对比,验证后可清理。
- 后端待确认 innerList 缺 34 个集团的原因。
