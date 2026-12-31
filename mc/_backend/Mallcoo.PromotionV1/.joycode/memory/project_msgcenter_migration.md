---
name: 消息中心1.0弃用迁移
description: 项目已弃用 Service_MessageCenter（1.0），消息推送统一改用 MessageCenter2（2.0）
type: project
---

消息中心 1.0（`Service_MessageCenter`，`msg.service.mallcoo.cn` 包，命名空间 `Mc.MessageCenter.*`，含 `AppPushConsumerService` / `TemplateMessageService`）已在 source-net6 下全部注释下线，推送逻辑统一迁移到 2.0（`Service_MessageCenter2`，`msg2.dispatcher.mallcoo.cn`，命名空间 `Mc.MessageCenter2.Client.Std.MessageService`）。

**Why:** 产品与消息研发在 2025-03-14 前后确认去除 1.0 主动推送，改为订阅模式；模板消息与 App 推送消费均迁移至 2.0。

**How to apply:** 若后续涉及消息推送或 App 未读消息相关改动，应使用 `MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync` 等 2.0 接口，不要重新启用 1.0 的 `TemplateMessageService` / `AppPushConsumerService`。AppPMCService 已整体注释，其返回值为占位 `Code=-1, Message="Service_MessageCenter已弃用"`。