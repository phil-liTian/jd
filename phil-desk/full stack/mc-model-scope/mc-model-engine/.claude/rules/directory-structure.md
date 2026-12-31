# Directory Structure

## 模块结构

```
mc-model-engine-common    # 工具/异常/注解/常量/通用枚举
mc-model-engine-pojo      # 实体定义（mongo + mysql）
mc-model-engine-mp        # 管理后台（扁平结构）
mc-model-engine-service   # 内部服务（controller/client/config/repository）
mc-model-engine-task      # 定时任务（controller/config/repository）
```

## Contract-Core-Host 三层

| 层 | 放什么 |
|----|--------|
| `*-contract` | DTO / Request / Response，无业务逻辑 |
| `*-core` | Service / Repository / Mapper，业务逻辑 |
| `*-host` | Controller / Config，入口层，只调 Service |

> **mc-model-engine-mp 例外**：mc-model-engine-mp 模块沿用扁平包结构（`controller/` `service/` `repository/` `contract/` `objmapping/` `utils/` `config/` `advice/`），不强制 host/core/contract 三层拆分。新增配置域代码按扁平包组织：Controller 放 `controller/`、Service 放 `service/`、Repository 放 `repository/`、Request/Vo 放 `contract/`（含 `contract/vo/` 子包）、MapStruct 放 `objmapping/`。

> **service/task 模块**：当前仅含 `TestController`（健康检查）、`client/`（外部调用）、`repository/`、`config/`、`advice/`，无独立 service 业务包；新增业务代码按扁平包组织在 `service/` 根包下。

## 各模块实际包名（生成代码必须对照）

| 模块 | 根包 | controller | service | repository | contract |
|------|------|------------|---------|------------|----------|
| mp | `com.jd.mallcoo` | `com.jd.mallcoo.controller` | `com.jd.mallcoo.service` | `com.jd.mallcoo.repository` | `com.jd.mallcoo.contract` |
| service | `com.jd.mallcoo.service` | `...service.controller` | `...service` | `...service.repository` | `...service.contract` |
| task | `com.jd.mallcoo.task` | `...task.controller` | — | `...task.repository` | — |

Repository 内子包：`repository/base/`（BaseRepository）

## 公共包位置

```
com.jd.mallcoo.pojo.mongo.base/    # BaseEntity
com.jd.mallcoo.pojo.mongo.biz/     # 业务实体
com.jd.mallcoo.pojo.mongo.model/   # ModelEngine* 配置域实体（ModelEngineCapability/ModelEnginePlan/ModelEngineRoute 等）
com.jd.mallcoo.pojo.mysql.base/    # MySQL BaseEntity
com.jd.mallcoo.pojo.mysql.typehandler/  # MyBatis TypeHandler
com.jd.mallcoo.common.constant/     # RedisKeyConstant、SymbolConstant
com.jd.mallcoo.common.enums/        # CodeEnum、BizStatusEnum 等通用枚举
com.jd.mallcoo.common.enums.model/  # CapabilityStatusEnum、PlanStatusEnum 等业务枚举
com.jd.mallcoo.common.utils/        # BizResultUtil、Opt、AsyncUtil、TryUtil 等工具
com.jd.mallcoo.common.exception/    # BizException
com.jd.mallcoo.common.config/       # 线程池/序列化等配置
```

## 命名约定

| 类型 | 规则 | 示例 |
|------|------|------|
| Controller | `{Entity}Controller` | `PlanController` |
| Service | `{Entity}Service` | `PlanService` |
| Repository | `{Entity}Repository` | `PlanRepository` |
| Request DTO | `{Action}{Entity}Request` | `PlanSaveRequest` / `PlanPageListRequest` |
| Response DTO | `{Entity}Vo` | `PlanVo` |
| 实体 | `ModelEngine{Entity}` | `ModelEnginePlan` |
| Mapper | `{Entity}Mapping` | `PlanMapping` |
| Enum | `{Purpose}StatusEnum` / `{Purpose}TypeEnum` | `PlanStatusEnum` / `ChangeTypeEnum` |

## 新功能创建顺序

1. `pojo`：实体（mongo 放 `pojo/mongo/model/`，对应业务枚举加在 `common/enums/model/`）
2. `mp/contract/`：Request / Vo
3. `mp/repository/`：Repository（继承 `repository/base/BaseRepository`）
4. `mp/service/`：Service
5. `mp/controller/`：Controller（只调 Service）
6. `mp/objmapping/`：MapStruct Mapper（需要时）

## ❌ 禁止

- Controller 含业务逻辑
- DTO 放 pojo 模块
- 跨模块循环依赖
- 绕过 Repository 直接操作 MongoDB
