---
name: release-history-tracker
description: Use when a mini-program release finishes via publish_mini_program and/or createTemplate, and you need to log the iteration locally. Triggers include "记录发布", "发布记录", "迭代记录", "记录本次打包", or right after a successful publish/createTemplate call.
---

# 发布迭代记录

## Overview

每次小程序发布（`publish_mini_program` + `createTemplate`）完成后，把本次发布信息追加记录到**项目根目录 `release/` 下、按项目区分**的历史文件，形成可追溯的迭代日志。

**核心原则**：发布成功后立即记录，一条发布对应一条记录；不同项目各自独立成文件，互不干扰。记录写入本地文件，不依赖任何外部服务。

## When to Use

- 刚用 `publish_mini_program` 打包上传成功后
- 刚用 `createTemplate` 创建模板后
- 用户要求"记录发布/迭代记录/记一下这次打包"时

不适用：未真正发布成功时不要记录。

## 记录字段

| 字段 | 说明 | 来源 |
| --- | --- | --- |
| timestamp | 记录时间 | 脚本自动生成 |
| project | 项目名称 | publish 参数 projectName |
| mallId | 商场ID | publish 参数 mallId |
| submoduleTag | 子模块tag | publish 参数 submoduleTag |
| version | 发布版本号 | publish 参数 version |
| description | 版本描述 | publish 参数 description |
| environment | 环境 | publish 参数 environment |
| configId | 模板配置ID | createTemplate 参数 configId |
| templateStatus | 模板创建结果 | createTemplate 返回，success/failed/skipped |

## 使用流程

发布流程完成后，运行记录脚本（非交互，参数全部经命令行传入）：

```bash
python3 .joycode/skills/release-history-tracker/scripts/record_release.py \
  --project "新天地V2" \
  --mall-id 12799 \
  --submodule-tag std2.79.0 \
  --version DZ.2.79.XTD.542 \
  --description "员工券样式调整" \
  --environment production \
  --config-id 46 \
  --template-status success
```

脚本会按项目写入**项目根目录的 `release/`**（项目名作为文件名，中文保留，非法字符替换为 `_`）：
- `release/json/<项目名>.jsonl`：该项目每行一条 JSON，机器可读、便于追加与解析
- `release/<项目名>.md`：该项目自动重建的 Markdown 表格，人类可读

不同项目分别存放，例如 `release/新天地V2.md`（表格）、`release/json/新天地V2.jsonl`（数据）。

## 查看历史

按项目读取项目根目录 `release/<项目名>.md` 即可看到该项目全部迭代记录表格。

## Quick Reference

| 操作 | 命令 |
| --- | --- |
| 记录一次发布 | `python3 .joycode/skills/release-history-tracker/scripts/record_release.py --project ... --version ...` |
| 查看某项目记录 | 读取 `release/<项目名>.md` |
| 解析某项目记录做统计 | 读取 `release/json/<项目名>.jsonl` |

## Common Mistakes

- 发布还没成功就记录 → 只在 publish/createTemplate 返回成功后记录
- 手动改 `release/<项目名>.md` → 该文件由脚本重建会被覆盖，改数据请改对应 `release/json/<项目名>.jsonl`
- 漏传 `--template-status` → 若本次未创建模板，传 `skipped`；创建失败传 `failed`