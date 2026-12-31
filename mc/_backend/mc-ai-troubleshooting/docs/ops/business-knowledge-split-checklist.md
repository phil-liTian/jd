# 业务排障文档拆分清单（方案 A）

适用：任意 `businessCode`（park / user_center / coupon / …）

## 输入

- [ ] 主流程 Markdown
- [ ] 经验事例 Markdown（可多份）
- [ ] FAQ / 设计如此 Markdown（可多份）

## 拆分产出

| 产出 | 写入位置 | 长度 |
|---|---|---|
| 排查决策树（先查什么、缺参、plugin、数据源优先级） | 配置页 → 系统提示词后缀 `systemPromptSuffix` | 800～1500 字 |
| 状态/错误码/边界摘要（`##` 分节） | 配置页 → 业务规则文档 `businessRulesMd` | ≤2000 字 |
| 长流程 + 完整事例 + FAQ 切段 | 该业务独立 Dify Dataset | 每段 300～800 字 |
| 专有接口说明 | 插件页 `mc_business_plugin` 描述与必填参数 | 描述可读即可 |

## 配置页路径

1. 打开前端「业务配置」（`/a/troubleshooting/config`）→ 编辑目标业务
2. **基本信息**：填 `知识库ID`（`difyDatasetId`）、`业务规则文档`
3. **提示词** Tab：填 `系统提示词后缀`
4. 保存（走 `PATCH /api/config/business/{id}`，Redis Pub/Sub 生效）
5. 「插件」页（`/a/troubleshooting/plugins`）核对该 `businessTag` 下插件描述/参数

## 禁止

- [ ] 不把业务剧本写进全局「系统设置 → Agent 提示词」
- [ ] 不多个业务共用同一个 Dify Dataset ID
- [ ] 不把整份长文贴进 suffix

## 验收（每业务至少 5 问）

- [ ] 少无效数据源 / 少重复 ask_user
- [ ] 设计如此类能命中 rules 或 Dify
- [ ] 换业务后 MEMORY/提示词不出现他业务长文
