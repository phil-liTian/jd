# V2 减少第三方 VCode 库存接口设计

日期：2026-08-11  
状态：已确认

## 背景

V1 `CardVoucherController.lessenstorecount` 用于减少第三方券码库存：逻辑删除未使用的 `ThirdPartyVCode`，并同步扣减券模板库存。

V2 侧已有 `adjuststock`，但明确拒绝三方券码模板（`isThirdVCode=true`）。三方券码库存需独立接口，与导入对称。

V2 三方码导入（coupon-api `thirdVCodeBatchAdd`）已按 `RuleNo`/`CVRID` 写入，不再依赖 `MallID`。因此 V2 减少库存不能复用强依赖 `MallID` 的 V1 删除路径。

## 目标

在 `CardVoucherV2Controller` 下新增减少第三方 VCode 库存接口，业务逻辑对齐 V1 `lessenStoreCount`，入参与数据访问适配 V2（`ruleNo`、无 `MallID`）。

## 非目标

- 不修改 V1 `lessenstorecount`
- 不修改 `adjuststock` 对三方模板的拒绝逻辑
- 不新增 coupon-api 对外接口
- 不实现「按指定 VCode 列表删除」，仍按导入时间倒序批量取未使用码

## 接口约定

| 项 | 约定 |
|---|---|
| 路径 | `POST /CardVoucher/V2/lessenstorecount` |
| 权限 | `@CheckPermission("CardVoucherModule")` |
| 入参 | JSON body：`{ "ruleNo": string, "count": int }` |
| 出参 | `BizResult<Integer>`，`data` = 实际成功扣减数量 |
| `count` | 服务端 `Math.abs(count)`，且必须 ≥ 1 |

请求 DTO：新建 `LessenStoreCountV2Request`（`ruleNo` + `count`）。

## 核心流程

1. 参数校验：`ruleNo` 非空、`count >= 1`
2. 按 `ruleNo` 查询 `CardVoucherRuleV2`；不存在 → 失败「券模板不存在」
3. 校验 `isThirdVCode == true`；否则 → 失败「仅第三方券码模板支持此操作」
4. 组织权限：`checkOrgPermission(createNodeId)`（与 `adjuststock` 一致）
5. 校验 `storeOverCount >= count`；不足 → 失败「库存不足，扣减失败」
6. 查询未使用三方码：`CVRID` + `State=Normal` + `UseState=Normal`，按 `ImportTime` 倒序取 `count` 条（**不按 MallID 过滤**）
7. 可用条数 `< count` → 失败（文案对齐 `Code.DataIsLessThanTheNumberOfDeleted`：「当前数据的数量小于需要被删除的数量」）
8. 逐条逻辑删除；`successCount = count - failureList.size()`
9. 库存扣减：`StoreCount` 与 `StoreOverCount` 同时减 `successCount`（原子 SQL，`WHERE StoreOverCount >= successCount`）；可复用现有 `reduceStock(ruleNo, quantity)`
10. 返回 `successCount`

并发控制：方法级 `@DistributedLock(key = "#req.ruleNo")`，与 `adjuststock` 一致。

## 错误处理

| 场景 | 处理 |
|---|---|
| 参数非法 | 失败，明确错误信息 |
| 模板不存在 | 失败 |
| 非三方模板 | 失败 |
| 无组织权限 | 失败（沿用 `checkOrgPermission`） |
| 剩余库存不足 | 失败「库存不足，扣减失败」 |
| 可删三方码不足 | 失败「当前数据的数量小于需要被删除的数量」 |
| 部分删除失败 | 按实际 `successCount` 扣库存并返回该数量（对齐 V1） |

## 改动清单

| 层 | 文件 | 改动 |
|---|---|---|
| Contract | 新建 `LessenStoreCountV2Request` | `ruleNo` + `count` |
| Controller | `CardVoucherV2Controller` | 新增 `lessenstorecount` |
| Service | `CardVoucherRuleV2Service` | 新增 `lessenStoreCount` |
| Service | `ThirdPartyVCodeService`（MP） | 按 CVRID 分页查询、无 MallID 逻辑删除封装 |
| Repository | `ThirdPartyVCodeRepository`（MP） | 按 CVRID 查未使用码；按 CVRID+VCode 逻辑删除（不强制 MallID） |
| Repository | `CardVoucherRuleV2Repository` + `CardVoucherRuleV2SqlMapper` | 复用现有 `reduceStock(ruleNo, quantity)` |

## 与现有能力的边界

- `adjuststock`：仅内部券码模板增减库存；继续拒绝三方模板
- 本接口：仅三方券码模板；删未使用码 + 两边扣库存
- V1 `lessenstorecount`：保持不变，仍走 `id` + `mallID`

## 验证要点

1. 三方模板、库存与可删码充足 → 码被逻辑删除、两边库存减少、返回成功数
2. 非三方模板 → 拒绝
3. `storeOverCount` 不足 → 拒绝，不删码
4. 可删码数量不足 → 拒绝，不扣库存
5. `ruleNo` 不存在 → 拒绝
6. 部分删除失败 → 仅按成功数扣库存并返回该数
