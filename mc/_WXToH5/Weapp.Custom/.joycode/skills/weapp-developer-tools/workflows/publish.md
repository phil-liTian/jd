# Workflow: Publish Mini-Program

发布小程序版本并创建模板。

## 步骤

1. **发布小程序** — `weapp-publish-mcp publish_mini_program`

   等待构建和上传完成，确认返回成功消息。

2. **创建模板** — `mp-mcp createTemplate`

   `template_id` 必须与步骤 1 的 `version` 完全一致。

→ 完整参数：Read `workflows/mcp-params.md`

## 示例

```
步骤1: version = "DZ.2.80.0.HLJT.366"
步骤2: template_id = "DZ.2.80.0.HLJT.366"  ← 完全一致
```

## 注意事项

- 版本号格式：`DZ.{主}.{次}.{补丁}.{项目缩写}.{构建号}`
- 生产环境 `"production"`，开发环境 `"dev"`
- 必须先发布成功才能创建模板
