# 券模板变更通知任务（RuleChangeNotifyTask）V2 接入设计

> 日期：2026-08-11
> 范围：`mc-cardvoucher-mp-service` 的 `CardVoucherRuleV2Service`、`mc-cardvoucher-mp-repository` 的 `RuleChangeNotifyTaskRepository`、`mc-cardvoucher-mp-website` 的 `ImportController`
> 背景：券模板发生变更时，需写入 `RuleChangeNotifyTask`（初始 `TaskStatus=1 待执行`），由异步任务读取后通知各渠道。

---

## 1. 目标

在 MP 后台 V2 券模板相关的以下 7 类操作**成功后**，各插入一条 `RuleChangeNotifyTask`：

1. 券模板编辑（`modify`）—— 仅「直接更新主表」分支
2. 内部券库存调整（`adjustStock`）
3. 减少第三方券库存（`lessenStoreCount`）
4. 导入第三方券码（加库存）（`ImportController.importThirdVCode`）
5. 券模板删除（`delete`）
6. 券模板启用 / 停用（`enable` / `disable` → `updateRuleStatus`）
7. 券模板审核通过（`approveAudit`）

---

## 2. 已确认决策

| 决策项 | 结论 |
|---|---|
| 目标 Service | 仅 V2（`CardVoucherRuleV2Service`），V1 已有老写法不改 |
| 审核范围 | 仅审核通过 `approveAudit`；submit/revoke/reject 不发通知 |
| 内部券库存 | 独立库存调整 `adjustStock`（三方券在该方法内被拒绝） |
| 三方券库存 | 减少 → `lessenStoreCount`；增加 → 导入券码 `importThirdVCode` |
| 导入触发条件 | 返回结果 `successCount > 0`（有导入成功的券码）才写通知 |
| 导入 NodeID 取值 | 按 `cvrid` 查 `CardVoucherRuleV2` 取 `createNodeId` |
| nodeID 写入 | 新增基于 `nodeID` 的 `add` 重载（现有 `add(groupID,mallID,...)` 保留不动） |
| 事务边界 | 方案A：service 层业务成功后顺序写入，**不强制同事务**（贴合 C# 老逻辑，异步任务可重试） |
| 编辑草稿分支 | 仅「直接更新主表」分支发通知；覆盖草稿 / 创建草稿分支不发 |

---

## 3. Repository 改动

文件：`mc-cardvoucher-mp-repository/.../couponcenter/RuleChangeNotifyTaskRepository.java`

新增基于 `nodeID` 的 `add` 重载（现有 `add(groupID,mallID,cvrID,cvrNo)` 保留）：

```java
public RuleChangeNotifyTask add(long nodeID, long cvrID, String cvrNo) {
    RuleChangeNotifyTask entity = new RuleChangeNotifyTask();
    entity.setNodeID(nodeID);
    entity.setPlatformType(1); // PLATFORMTYPE_VALUE = 1
    entity.setPlatformID(cvrID);
    entity.setPlatformRuleNo(cvrNo);
    entity.setTaskStatus(1);
    entity.setCreateTime(LocalDateTime.now());
    entity.setUpdateTime(LocalDateTime.now());
    return add(entity);
}
```

- `NodeID` 取券模板 `createNodeId`；`PlatformID` 取 `id`；`PlatformRuleNo` 取 `ruleNo`。
- `RuleChangeNotifyTask` 表位于 `coupon_center` 数据源（`CouponCenterBaseRepository`）。

---

## 4. Service 改动

文件：`mc-cardvoucher-mp-service/.../basic/CardVoucherRuleV2Service.java`

### 4.1 注入

```java
@Autowired
private RuleChangeNotifyTaskRepository ruleChangeNotifyTaskRepository;
```

### 4.2 各插入点（成功后、return 前）

统一调用：`ruleChangeNotifyTaskRepository.add(<createNodeId>, <id>, <ruleNo>)`

| 方法 | 位置 | 取值来源 |
|---|---|---|
| `modify` | 「直接更新主表」else 分支，`modifyExistingRule` 成功后 | `existing` |
| `adjustStock` | 增/减库存成功（`affected>0`），末尾 return 前 | `ruleForPerm` |
| `lessenStoreCount` | `lessenStoreCountInTx` 成功返回后、success 前 | `rule` |
| `delete` | `updateOne` 之后 | `existing` |
| `updateRuleStatus` | `updateOne` 之后（覆盖 enable/disable） | `existing` |
| `approveAudit` | `auditService.approve` 成功后 | `existing` |

### 4.3 新增供 Controller 调用的方法（导入三方券码）

```java
public void notifyThirdVCodeImported(long cvrId) {
    CardVoucherRuleV2 rule = cvrV2Repository.getById(cvrId);
    if (rule == null) return;
    ruleChangeNotifyTaskRepository.add(rule.getCreateNodeId(), rule.getId(), rule.getRuleNo());
}
```

---

## 5. Controller 改动

文件：`mc-cardvoucher-mp-website/.../controller/ImportController.java`

1. 注入 `CardVoucherRuleV2Service cvrV2Service`（当前未注入）。
2. `importThirdVCode` 返回前，`successCount > 0` 时调用 `cvrV2Service.notifyThirdVCodeImported(cvrid)`。

---

## 6. 不改动项

- V1 `CardVoucherRuleService`（含 line 781 老写法）不动。
- `RuleChangeNotifyTaskRepository.add(groupID,mallID,cvrID,cvrNo)` 保留。
- `add`（新建）、`copy`（复制）不加通知。
- `submitAudit` / `revokeAudit` / `rejectAudit` 不加通知。
- `modify` 的覆盖草稿 / 创建草稿分支不加通知。

---

## 7. 验证

1. 编译通过：`mvn -pl mc-cardvoucher-mp-service,mc-cardvoucher-mp-website -am clean compile -DskipTests`
2. 手工路径：7 类操作各落 1 条通知任务（`NodeID/PlatformID/PlatformRuleNo` 正确、`TaskStatus=1`）；
   编辑草稿分支不写、adjustStock/lessenStoreCount 失败不写、导入全失败不写、导入部分成功写。
