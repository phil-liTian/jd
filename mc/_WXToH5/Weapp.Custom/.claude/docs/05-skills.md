# Skills 框架

本项目已安装 superpowers-zh 技能框架（位于 `.claude/skills/`）。

## 使用原则

- 收到功能需求时，先用 `brainstorming` skill 分析需求
- 多步骤任务用 `writing-plans` 制定计划
- 声称完成前用 `verification-before-completion` 验证

## 常用组件

### memberQrcode — 二维码展示

JSON 注册 + WXML 放置 + `selectComponent('#memberQrcode').openQrcode()`，禁止自行实现。

### mc-image — 图片组件

引入路径：`/extra/components/mc-image/index`，必须用 `<view>` 包裹。
