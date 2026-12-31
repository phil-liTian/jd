# 券码导出功能实施计划

> 实施时使用 `subagent-driven-development` 或 `executing-plans`，按任务顺序执行并逐项验证。

**目标：** 新增 MP 端券码异步导出任务创建接口，以及 TS 端批量发券、记录券码并回置 `UserExportTask` 的长任务流程。

**设计依据：** `docs/superpowers/specs/2026-08-14-coupon-code-export-design.md`

**不在本期：** Excel 生成、OSS 上传、`IExportService` 与 export-hostweb 触发端点。

---

## 关键约束

- 两张新表位于 `Coupon_Ext`；`PutInChannel` 初始化记录位于 `Coupon`。
- `CouponCodeExportTask.TaskStatus` 复用 `TaskStatusEnum`：Wait / Handling / Success。
- 新渠道枚举名为 `CouponChangeChannelV2.CouponCodeExport`，与旧的 `Coupon_CodeExport(57, "券码添加")` 严格区分。
- `SendCouponService.NO_USER_CHANNELS` 删除旧 `Coupon_CodeExport`，加入新 `CouponCodeExport`。
- MP 权限匹配仅使用 `CardVoucherRuleOrg` 中 `OrgType=Send` 且 `Selected=true` 的节点。
- 单次导出上限 1,000,000 张；发券每批 20 张；单条失败最多重试 3 次。
- Handling 任务 60 分钟无心跳才可恢复；生成明细和每批发券后都刷新心跳。
- 任务抢占必须使用带原状态条件的原子 UPDATE，避免并发重复执行。
- 百万级明细必须批量写入，禁止逐条执行一百万次 INSERT。
- 发券结束仅把 `UserExportTask` 回置 Queue，不设置 `ExportEndTime`。

---

## Task 1：枚举、渠道白名单与 DDL

**修改文件：**

- `mc-cardvoucher-enum/src/main/java/com/jd/mallcoo/cardvoucher/enums/Basic/CouponChangeChannelV2.java`
- `mc-cardvoucher-enum/src/main/java/com/jd/mallcoo/cardvoucher/enums/Task/ExportTaskType.java`
- `mc-coupon-api-service/src/main/java/com/jd/mallcoo/cardvoucher/coupon/api/service/send/SendCouponService.java`
- `docs/ddl/coupon_ext.sql`
- `docs/ddl/coupon.sql`

**新增文件：**

- `mc-cardvoucher-enum/src/main/java/com/jd/mallcoo/cardvoucher/enums/Task/CouponCodeExportSendResult.java`
- `mc-cardvoucher-enum/src/main/java/com/jd/mallcoo/cardvoucher/enums/Task/CouponCodeExportDetailState.java`

**实施项：**

- [ ] 新增 `CouponChangeChannelV2.CouponCodeExport`，使用未占用 code 79，描述为“券码导出”。
- [ ] 新增 `ExportTaskType.CouponCodeExport`，使用未占用 code 19；不复用遗留 15/16。
- [ ] 新增任务发放结果枚举：未开始、全部成功、部分成功、全部失败。
- [ ] 新增明细状态枚举：未发送、发送成功、发送失败。
- [ ] 调整 `NO_USER_CHANNELS`，删除旧 `Coupon_CodeExport` 并加入新 `CouponCodeExport`。
- [ ] 在 `coupon_ext.sql` 新增 `CouponCodeExportTask` 与 `CouponCodeExportDetail`。
- [ ] 任务表字段使用 `RuleID`、`MpUserID`；明细表字段使用 `BusinessID`。
- [ ] 为任务状态/心跳、明细任务/状态/重试建立查询索引；`TraceID` 建唯一索引。
- [ ] 在 `coupon.sql` 增加 `PutInChannel` 幂等初始化 SQL，渠道值为 79、类型 Standard、状态 Normal。

**验证：**

- [ ] 执行 `mvn -pl mc-cardvoucher-enum,mc-coupon-api-service -am test -DskipTests`，期望 `BUILD SUCCESS`。
- [ ] 检查两张新表位于 `USE Coupon_Ext` 后；渠道初始化位于 `Coupon` DDL。

---

## Task 2：实体与 Mapper 注册

**新增文件：**

- `mc-cardvoucher-entity/src/main/java/com/jd/mallcoo/cardvoucher/entity/task/CouponCodeExportTask.java`
- `mc-cardvoucher-entity/src/main/java/com/jd/mallcoo/cardvoucher/entity/task/CouponCodeExportDetail.java`
- `mc-cardvoucher-mp-repository/src/main/java/com/jd/mallcoo/cardvoucher/mp/repository/mapper/CouponCodeExportTaskMapper.java`
- `mc-cardvoucher-ts-repository/src/main/java/com/jd/mallcoo/cardvoucher/ts/repository/mapper/CouponCodeExportTaskMapper.java`
- `mc-cardvoucher-ts-repository/src/main/java/com/jd/mallcoo/cardvoucher/ts/repository/mapper/CouponCodeExportDetailMapper.java`

**修改文件：**

- `mc-cardvoucher-ts-hostweb/src/test/java/com/jd/mallcoo/cardvoucher/ts/hostweb/MapperRegistrationTest.java`

**实施项：**

- [ ] 实体字段和 `docs/ddl/coupon_ext.sql` 逐项一致，主键使用自增 Long。
- [ ] MP 与 TS Mapper 均显式路由 `DynamicDsConst.COUPON_EXT`。
- [ ] TS 明细 Mapper 提供批量多值 INSERT，单批建议 500 条。
- [ ] 将两个新 TS Mapper 加入 `MapperRegistrationTest`。

**验证：**

- [ ] 执行 `mvn -pl mc-cardvoucher-ts-hostweb -Dtest=MapperRegistrationTest test`。
- [ ] 执行 `mvn -pl mc-cardvoucher-mp-repository,mc-cardvoucher-ts-repository -am test -DskipTests`。

---

## Task 3：MP 仓储与接口合同

**新增文件：**

- `mc-cardvoucher-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/contract/dto/mp/couponcodeexport/CouponCodeExportCreateRequest.java`
- `mc-cardvoucher-contractmodel/src/main/java/com/jd/mallcoo/cardvoucher/contract/dto/mp/couponcodeexport/CouponCodeExportCreateResponse.java`
- `mc-cardvoucher-mp-repository/src/main/java/com/jd/mallcoo/cardvoucher/mp/repository/task/CouponCodeExportTaskRepository.java`
- `mc-cardvoucher-mp-repository/src/test/java/com/jd/mallcoo/cardvoucher/mp/repository/task/CouponCodeExportTaskRepositoryTest.java`

**实施项：**

- [ ] 入参仅含 `ruleID` 与 `exportCount`；出参返回新任务 ID。
- [ ] 仓储继承 `MPExtCardVoucherBaseRepository`。
- [ ] 提供按 `RuleID` 查询 Wait/Handling 在途任务的方法。
- [ ] 提供新增任务方法，并确保插入后回填自增主键。

**测试：**

- [ ] 验证在途查询同时包含 Wait 和 Handling，不包含 Success。
- [ ] 执行 `mvn -pl mc-cardvoucher-mp-repository -Dtest=CouponCodeExportTaskRepositoryTest test`。

---

## Task 4：MP 创建任务服务与 Controller

**新增文件：**

- `mc-cardvoucher-mp-service/src/main/java/com/jd/mallcoo/cardvoucher/mp/service/couponcodeexport/CouponCodeExportService.java`
- `mc-cardvoucher-mp-service/src/test/java/com/jd/mallcoo/cardvoucher/mp/service/couponcodeexport/CouponCodeExportServiceTest.java`
- `mc-cardvoucher-mp-website/src/main/java/com/jd/mallcoo/cardvoucher/mp/website/controller/CouponCodeExportController.java`

**实施项：**

- [ ] 校验 `ruleID` 有效、`exportCount` 在 1 到 1,000,000 之间、当前用户有效。
- [ ] 校验模板存在、已激活、未过有效期、剩余库存足够。
- [ ] 校验模板支持全部渠道或 `sendChannelList` 包含 `CouponCodeExport(79)`。
- [ ] 校验当前用户节点与 `OrgType=Send AND Selected=true` 的模板节点有交集。
- [ ] 校验同一 RuleID 无 Wait/Handling 任务。
- [ ] 使用 `@DSTransactional` 跨 `Coupon` 与 `Coupon_Ext` 创建两条记录，任一步失败均回滚。
- [ ] `UserExportTask` 使用类型 CouponCodeExport、状态 ExportIn、描述“券码异步导出中”、Count=exportCount。
- [ ] `CouponCodeExportTask` 快照 RuleNo、CreateNodeID，状态 Wait，结果未开始。
- [ ] Controller 路径为 `POST /couponcodeexport/v2/create`，复用权限点 `CV_RULE_VCODE_EXPORT`。

**测试：**

- [ ] 覆盖数量超限、模板不存在、未激活、已过期、库存不足、不支持渠道、存在在途任务。
- [ ] 覆盖用户节点不匹配以及节点匹配但 `Selected=false` 两种权限失败。
- [ ] 成功用例断言两表关联 ID、状态、描述、数量、RuleID、MpUserID 和 NodeID。
- [ ] 执行 `mvn -pl mc-cardvoucher-mp-service -Dtest=CouponCodeExportServiceTest test`。
- [ ] 执行 `mvn -pl mc-cardvoucher-mp-website -am test -DskipTests`。

---

## Task 5：TS 仓储与长任务恢复机制

**新增文件：**

- `mc-cardvoucher-ts-repository/src/main/java/com/jd/mallcoo/cardvoucher/ts/repository/taskr/CouponCodeExportTaskRepository.java`
- `mc-cardvoucher-ts-repository/src/main/java/com/jd/mallcoo/cardvoucher/ts/repository/taskr/CouponCodeExportDetailRepository.java`
- `mc-cardvoucher-ts-repository/src/test/java/com/jd/mallcoo/cardvoucher/ts/repository/taskr/CouponCodeExportRepositoryTest.java`

**修改文件：**

- `mc-cardvoucher-ts-repository/src/main/java/com/jd/mallcoo/cardvoucher/ts/repository/taskr/UserExportTaskRepository.java`

**实施项：**

- [ ] 原子抢占一条 Wait 或 Handling 且 60 分钟无心跳的任务。
- [ ] 抢占 UPDATE 必须再次限定候选状态/时间，更新失败视为本次未抢到。
- [ ] 提供任务心跳与完成汇总方法。
- [ ] 按 `ExportCount - count(TaskID)` 补差生成明细。
- [ ] 补差按固定批次多值 INSERT，并在每批完成后刷新任务心跳。
- [ ] 每条明细生成独立的无连字符 UUID 作为 BusinessID 和 TraceID。
- [ ] 每次按 ID 升序取 20 条未发送或失败且 RetryCount<3 的明细。
- [ ] 提供成功回写 VCode、失败原因与重试次数、成功数/最终失败数汇总方法。
- [ ] 为 UserExportTask 增加回置 Queue 方法，同时写成功数量和完成描述，不设置 ExportEndTime。

**测试：**

- [ ] 验证 60 分钟恢复边界和条件更新抢占。
- [ ] 验证明细查询条件、20 条限制、3 次重试上限。
- [ ] 验证 501 条补差分两批写入，不逐条 INSERT。
- [ ] 执行 `mvn -pl mc-cardvoucher-ts-repository -Dtest=CouponCodeExportRepositoryTest test`。

---

## Task 6：TS 发券编排与 Hangfire 入口

**新增文件：**

- `mc-cardvoucher-ts-service/src/main/java/com/jd/mallcoo/cardvoucher/ts/service/couponcodeexport/CouponCodeExportService.java`
- `mc-cardvoucher-ts-service/src/test/java/com/jd/mallcoo/cardvoucher/ts/service/couponcodeexport/CouponCodeExportServiceTest.java`

**修改文件：**

- `mc-cardvoucher-ts-hostweb/src/main/java/com/jd/mallcoo/cardvoucher/ts/hostweb/controller/CouponController.java`

**实施项：**

- [ ] 无可处理任务时返回成功且不调用发券接口。
- [ ] 补齐明细后循环处理，每批最多 20 条，直到无可重试数据。
- [ ] 发券走 RuleNo 路径，NodeID 使用任务快照，changePlatform=Web，changeChannel=CouponCodeExport，allSuccess=false。
- [ ] 不设置 UserID；ThirdPartyID=任务 ID，ThirdPartyItemID=明细 ID。
- [ ] 新表 `BusinessID` 映射到历史 DTO 字段 `bussinessID/BussinessID`，不得修改外部发券合同拼写。
- [ ] 按 TraceID 对应返回结果；code 1 或 638 视为成功并记录 VCode。
- [ ] HTTP 异常、空结果或缺少对应 TraceID 均让该批明细增加一次失败重试。
- [ ] 每批发券完成后刷新心跳；未预期异常保留 Handling，60 分钟后恢复。
- [ ] 汇总全部成功/部分成功/全部失败，任务置 Success，UserExportTask 回置 Queue。
- [ ] Controller 新增 `POST Coupon/v1/CouponCodeExport/Handle`。

**测试：**

- [ ] 覆盖无任务、20 条分批、TraceID 映射、空返回、HTTP 异常、三次重试、心跳刷新。
- [ ] 覆盖部分成功汇总及 UserExportTask 回置 Queue。
- [ ] 执行 `mvn -pl mc-cardvoucher-ts-service -Dtest=CouponCodeExportServiceTest test`。
- [ ] 执行 `mvn -pl mc-cardvoucher-ts-hostweb -am test -DskipTests`。

---

## Task 7：集成验证与文档同步

**修改文件：**

- `docs/MP_MANAGEMENT_KNOWLEDGE_BASE.md`
- `docs/TS_SERVICE_KNOWLEDGE_BASE.md`
- 必要时同步 `docs/superpowers/specs/2026-08-14-coupon-code-export-design.md`

**实施项：**

- [ ] 更新 MP/TS 知识库：接口、表归属、百万上限、批次、重试、心跳恢复及 Excel 延后范围。
- [ ] 确认根 `AGENTS.md` 已导航 design 与 plan 文档。
- [ ] 检查实体字段与 DDL 一致，特别是 RuleID、MpUserID、BusinessID。
- [ ] 检查 PutInChannel 值为 79、Standard、Normal。
- [ ] 检查任务抢占为条件 UPDATE，处理期间持续刷新心跳。
- [ ] 检查完成后 UserExportTask 为 Queue，且未设置 ExportEndTime。

**最终验证：**

- [ ] 运行所有新增单测。
- [ ] 执行 `mvn -pl mc-cardvoucher-mp-website,mc-cardvoucher-ts-hostweb,mc-coupon-api-hostweb -am clean package -DskipTests`。
- [ ] 执行 `git diff --check`，期望无输出。
- [ ] 执行 `git status --short`，确认未混入无关文件。

---

## 上线顺序

1. 执行 `Coupon_Ext` 两张新表 DDL。
2. 执行 `Coupon.PutInChannel` 幂等初始化 SQL。
3. 发布 coupon-api、mp-website、ts-hostweb 相关模块。
4. 配置 Hangfire 调用 `POST Coupon/v1/CouponCodeExport/Handle`。

缺少 PutInChannel 记录时，发券接口会返回非法业务渠道；因此数据库脚本必须先于应用发布。
