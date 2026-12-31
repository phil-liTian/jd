# 荟聚集团 — 商户图片管理后台接口

## Why

荟聚集团运营后台目前缺少针对「商户图片」的统一管理能力。运营人员需要能够：
1. 从荟聚商场商户列表中选择目标商户；
2. 为所选商户上传对应的图片并将记录入库；
3. 对图片记录进行列表查看，并支持冻结（禁用）或删除操作。

该功能完全属于 B 端运营后台场景，应遵循现有 MPAPI 规范（`HuiJuMpController` + `HuiJuService` + `mpcontract`）。

## What Changes

### 新增后台接口（MPAPI）

在 `HuiJuMpController`（`/HJ` 路由）下新增以下 5 个接口：

| 接口路径 | 说明 |
|---------|------|
| `POST /HJ/Merchant/GetMerchantList` | 读取商户列表（分页，含搜索） |
| `POST /HJ/Merchant/Image/Save` | 上传图片并绑定商户，新记录入库 |
| `POST /HJ/Merchant/Image/PageList` | 查询商户图片记录列表（分页） |
| `POST /HJ/Merchant/Image/UpdateStatus` | 更新记录状态（1=正常, 0=冻结, -1=删除） |

### 新增数据模型

- **MongoDB 文档**：`HJMerchantImage`（存储商户图片记录）
  - 字段：`MallID`、`MerchantID`、`MerchantName`、`ImageUrl`、`Status`（1=正常/0=冻结/-1=删除）、`CreateTime`、`UpdateTime`

### 新增契约类（mpcontract）

- `HJMerchantImagePageRequest`：列表查询请求
- `HJMerchantImageSaveRequest`：保存/上传请求
- `HJMerchantImageStatusRequest`：状态变更请求
- `HJMerchantImageResponse`：响应 DTO

### 新增权限点

在 `PermissionList` 中新增：
- `HJ_MerchantImage`：商户图片管理查看
- `HJ_MerchantImage_Edit`：商户图片管理编辑

## Non-goals

- 不涉及 C 端（小程序）接口
- 不修改商户基础数据，仅读取商户列表
- 不实现图片上传至 CDN 的底层逻辑（复用已有的图片上传工具或直接接受图片 URL）