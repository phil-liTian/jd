---
name: publish-miniprogram
description: 发布微信小程序版本到体验版/正式版，并创建模板供后续多商场分发使用。
---

# Publish Mini-Program

## 发布前（必做）

```bash
npm run build        # 完整构建到 dist/（legacy）或 npm run build2
```
确认 `dist/` 为最新代码（微信开发者工具已验证渲染），再发布。

## 步骤

1. **发布小程序** — `weapp-publish-mcp publish_mini_program`

   ```json
   {
     "projectName": "恒隆集团v2",
     "mallId": 12799,
     "submoduleTag": "std2.80.0.dropmobile",
     "version": "DZ.2.80.0.HLJT.366",
     "description": "基于std2.80.0.dropmobile升级",
     "environment": "production"
   }
   ```

   等待构建和上传完成，确认返回 `"小程序上传成功"` 消息。

2. **创建模板** — `mp-mcp createTemplate`

   ```json
   {
     "configId": 46,
     "template_id": "DZ.2.80.0.HLJT.366",
     "env": "production",
     "miniAppType": 1,
     "versionType": 1,
     "isTrial": false
   }
   ```

   `template_id` 必须与步骤 1 的 `version` **完全一致**。

## 参数说明

**publish_mini_program：**

| 参数 | 说明 |
|------|------|
| `projectName` | 项目名称，用于生成 `.env.local` 的 MALL 字段 |
| `mallId` | 商场 ID |
| `submoduleTag` | Mall 子模块 tag |
| `version` | 版本号，格式：`DZ.{主}.{次}.{补丁}.{项目缩写}.{构建号}` |
| `environment` | `"production"` 或 `"dev"` |

**createTemplate：**

| 参数 | 说明 |
|------|------|
| `configId` | 默认 `46` |
| `template_id` | 与发布 version 一致 |
| `versionType` | `1` = 定制，`2` = 标准 |

## 注意事项

- 必须先发布成功才能创建模板
- 生产环境 `"production"`，开发 `"dev"`
- 版本号格式：`DZ.{主}.{次}.{补丁}.{项目缩写}.{构建号}`
- **发布成功后记录迭代**：用 `/skill:release-history-tracker` 把本次发布信息写入 `release/<项目名>.md`（脚本：`python3 .joycode/skills/release-history-tracker/scripts/record_release.py`，参数来源见该 skill，可在发布后自动调用）
