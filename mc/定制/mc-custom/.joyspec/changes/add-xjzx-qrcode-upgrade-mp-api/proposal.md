# 新嘉中心(XJZX) - 扫码升级会员等级 MP后台管理接口

## Why

新嘉中心（MallID: 13295）需要实现"扫码升级会员等级"功能：
- 通过生成一次性二维码，用户扫码后自动开卡/升级至指定会员等级
- 需要后台管理系统来配置活动、批量生成二维码、查看参与记录
- 参照已有 .Net 版本 YXC（印象城）的"特邀黑卡"功能进行 Java 版重新实现

业务场景：
1. 扫码者**未开卡** → 开卡后直接升为指定等级
2. 扫码者**已开卡**且等级低于目标等级 → 直接调整为指定等级（低升高）
3. 一次性码：一个码仅关联一个用户，使用后即失效
4. 支持批量生成并导出下载二维码

## What Changes

### 新增后台管理（MPAPI）接口

在 `mc-custom-host-mp` 中新增 `XJZXMpController`，提供以下接口：

| 接口 | 功能 | 路径 |
|------|------|------|
| GetQRUpgradeConfigList | 分页查询活动配置列表 | /XJZX/GetQRUpgradeConfigList |
| GetQRUpgradeConfig | 获取单个活动配置详情 | /XJZX/GetQRUpgradeConfig |
| SaveQRUpgradeConfig | 新增/编辑活动配置 | /XJZX/SaveQRUpgradeConfig |
| UpdateQRUpgradeConfigStatus | 启用/禁用活动 | /XJZX/UpdateQRUpgradeConfigStatus |
| ExportQRCodes | 批量生成并导出二维码 | /XJZX/ExportQRCodes |
| GetQRUpgradeRecordList | 分页查询参与记录列表 | /XJZX/GetQRUpgradeRecordList |
| ExportQRUpgradeRecordExcel | 导出参与记录Excel | /XJZX/ExportQRUpgradeRecordExcel |

### 新增模块涉及

| 模块 | 新增内容 |
|------|---------|
| mc-custom-pojo | XJZXQRUpgradeConfig, XJZXQRUpgradeRecord 实体 |
| mc-custom-mpcontract | Request/Response/Dto 类 |
| mc-custom-mpcore | XJZXService 服务类 + Repository |
| mc-custom-host-mp | XJZXMpController 控制器 |