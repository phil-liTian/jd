---
name: update-changelog
description: '从 git 历史、GitHub 发布和代码差异更新 docs/CHANGELOG.md。在以下情况使用：编写发布说明、同步最新更新日志条目、总结新标签，或保持更新日志措辞简洁一致。'
argument-hint: '描述目标，例如：仅最新版本'
---

# 更新更新日志

从仓库证据而不是猜测来更新 `docs/CHANGELOG.md`。

## 使用时机

- 为 `docs/CHANGELOG.md` 添加最新发布条目
- 将更新日志文本与 GitHub Releases 同步
- 从 git 历史或代码差异总结最新标签

## 默认规则

- 保持措辞简洁
- 除非用户明确要求回填更早的发布，否则只添加最新缺失的版本
- 优先使用 GitHub 来源，尤其是 Releases 和标签元数据
- 当发布只有几个清晰条目时，跳过 `Features` / `Improvements` / `Bug Fixes` 标题

## 步骤

### 1. 阅读本地风格

- 打开 `docs/CHANGELOG.md`
- 匹配现有的语气、项目符号风格、章节顺序和日期格式

### 2. 确定目标发布

- 读取根目录 `package.json` 版本并与更新日志顶部条目进行比较
- 找到目标版本的先前标签
- 如果最新版本已经有文档，停止并报告不需要更新更新日志

### 3. 收集证据

按顺序优先使用这些来源：

1. GitHub 发布说明

```bash
GH_PAGER=cat gh release view v<version> --repo <owner>/<repo> --json tagName,name,publishedAt,body
```

2. 标签日期

```bash
git log -1 --format=%cs v<version>
```

3. 标签之间的提交历史

```bash
git --no-pager log --format='%h %s' --no-merges v<previous>..v<version>
```

4. 当提交主题模糊时，查看差异范围

```bash
git --no-pager diff --name-only v<previous>..v<version>
git --no-pager diff --stat v<previous>..v<version>
```

5. 只有当用户可见更改仍然不清晰时，才直接读取修改的文件

### 4. 提炼属于更新日志的内容

包含：

- 用户可见的功能
- 重要的行为变更
- 提高可靠性、兼容性或开发体验的错误修复
- 只有当小型文档更新实质性更改了支持的设置或入门指南时才包含

除非明确要求，否则排除：

- 纯粹的版本提升
- 常规的依赖更新
- 没有可见影响的内部重构
- 机械性格式化噪音

### 5. 选择结构

- 如果发布有 1 到 3 个清晰要点，直接在版本标题下写入扁平项目符号
- 如果发布有几个不同条目，使用简短标题，例如 `### Features`、`### Improvements` 和 `### Bug Fixes`
- 当分类会使条目更长或更嘈杂时，不要强制分类

### 6. 写入条目

- 只添加或更新请求的发布条目
- 保持项目符号简短具体
- 复用附近条目中的项目术语
- 避免营销语言
- 不要逐字复制嘈杂的 GitHub 发布文本

### 7. 验证

- 检查日期、版本号和标签边界
- 确保 Markdown 结构与附近条目匹配
- 确认除非请求，否则没有添加中间版本

## 完成检查

- 最新请求的版本已记录
- 措辞简洁且与周围更新日志保持一致
- 条目有 GitHub 发布、git 历史或代码差异证据支持
- 低信息量的内部更改已被排除