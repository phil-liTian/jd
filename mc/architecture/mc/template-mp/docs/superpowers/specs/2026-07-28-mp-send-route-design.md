# mp-send 路由改名设计

## 目标

将后台发券页面的路由前缀从 `/batch-send` 改为 `/mp-send`，并使页面目录与领域知识目录保持同名。

## 变更

- `src/views/batch-send/` 重命名为 `src/views/mp-send/`，由文件路由自动生成 `/mp-send/List` 与 `/mp-send/Detail`。
- 更新列表页跳转地址及对应测试断言。
- `docs/knowledge/batch-issue/` 重命名为 `docs/knowledge/mp-send/`，同步修正领域知识索引。
- 保留 `batch-issue` API、类型和业务标识；它们描述批量发券业务模型，不与页面 URL 绑定。
- 重新生成 `typed-router.d.ts`。

## 验证

- 运行后台发券相关单元测试。
- 运行类型检查。
- 确认仓库中不再存在 `/batch-send` 路由引用，生成路由包含 `/mp-send/List` 与 `/mp-send/Detail`。
