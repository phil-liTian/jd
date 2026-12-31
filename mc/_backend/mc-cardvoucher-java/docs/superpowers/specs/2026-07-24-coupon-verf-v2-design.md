# CouponVerfV2 核销明细分页与导出设计

## 目标

在 MP 后台新增 `CouponVerfV2Controller`，提供券核销明细分页查询与导出，复用券明细 V2 的 Service / DTO / 导出任务链路。

## 已确认决策

| 项 | 决策 |
|---|---|
| useState | 服务端强制 `UseCouponState.Used.getCode()`，覆盖入参 |
| 权限 | 本期不加 `@CheckPermission` |
| 导出任务 | 复用 `ExportTaskType.CardVoucherInfoList` |
| 路由 | `/couponverf/v2`（`/list`、`/export`） |
| 排序 | 与券明细一致：`ORDER BY ID DESC` |
| 实现方式 | Controller 强制 useState 后直接调 `CardVoucherInfoV2Service.getList` / `export` |

## 接口

- `POST /couponverf/v2/list` → `BizResult<CardVoucherInfoV2ListResponse>`
- `POST /couponverf/v2/export` → `BizResult<?>`

入参：`CardVoucherInfoV2ListRequest`  
出参：与 `CardVoucherInfoV2Controller` 的 list/export 一致

## 非范围

- 不改 Mapper / Repository / Export 异步任务实现
- 不新增 ExportTaskType
- 不做 OperatorTime 排序
- 不做手机号脱敏补强（与现有 InfoV2 list 行为一致）
