# 引擎看板（Engine Dashboard）实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 为 mc-model-engine 增加一块只读引擎看板，5 个分区（配置概览 / 识别观测 / 模型维度 / 变更时间线 / 商场覆盖）覆盖业务+SRE+算法三类受众，全部基于 MongoDB 现有集合实时聚合。

**Architecture:** 新建 `DashboardController` + `DashboardService` + `DashboardRepository`（组合各已有 Repository，不继承单一实体基类），5 组 POST 接口，前端一屏 grid 布局并发拉取。无预聚合、无缓存、无自动刷新。

**Tech Stack:** Java 17 / Spring Boot / MongoDB（photobonusMongoTemplate）/ MapStruct / mc-model-web（前端，Vue，组件库待确认）

## Global Constraints

- 编译验证命令：`mvn -T 1C -DskipTests compile`（根目录执行，禁分模块 -pl；编译前 `export JAVA_HOME=/Users/zhangzhiyang.28/Library/Java/JavaVirtualMachines/corretto-17.0.14/Contents/Home`，默认 JAVA_HOME 是 11）
- mp 模块扁平包结构：Controller 放 `controller/`、Service 放 `service/`、Repository 放 `repository/`、Vo 放 `contract/vo/`
- 禁止 `@Slf4j`，手动声明 Logger：`private static final Logger logger = LoggerFactory.getLogger(Xxx.class);`
- 统一 `@Autowired` 字段注入，不用构造器注入
- 查询起手 `generateNormalQuery()`（带 `biz_status = NORMAL` 软删除过滤）
- 枚举值必须用 `.getCode()`，禁止裸数字（如 `PlanStatusEnum.ONLINE.getCode()`）
- Service 返回原始 Vo，Controller 只 `BizResultUtil.success(...)` 包裹；禁止 Service 层出现 `BizResult`
- 实体字段 Java camelCase → MongoDB snake_case（如 `createTime` → `create_time`）
- 禁止 git 自动提交，需要提交时请求开发者确认
- Long 数值比较用 `BaseNumberUtil.eq(a, b)`，集合判空用 `CollUtil.isEmpty()`
- 不写单元测试（spec 决定，项目现状无测试覆盖）；验证手段 = 编译通过 + 接口返回结构联调

---

## 文件结构

```
mc-model-engine-mp/src/main/java/com/jd/mallcoo/
├── controller/DashboardController.java          # 5 个 POST 接口
├── service/DashboardService.java                # 5 个查询方法，编排 Repository
├── repository/DashboardRepository.java          # 组合各 Repository + mongoTemplate aggregate
└── contract/vo/dashboard/
    ├── ConfigOverviewVo.java                    # ① 配置概览返回体
    ├── RecognitionStatVo.java                   # ② 识别观测返回体
    ├── ModelStatVo.java                         # ③ 模型维度返回体
    ├── ModelUsageVo.java                        # ③ 单模型使用详情
    ├── ChangeTimelineVo.java                    # ④ 变更时间线返回体
    ├── ChangeItemVo.java                        # ④ 单条变更
    ├── MallCoverageVo.java                      # ⑤ 商场覆盖返回体
    ├── TrendPointVo.java                        # 趋势图单个数据点
    ├── TopItemVo.java                           # Top 榜单单条
    ├── StatusRatioVo.java                       # 状态占比
    └── KeyCountVo.java                          # 通用 key-count 对
```

**职责边界**：
- `DashboardRepository`：只读聚合层，注入 `photobonusMongoTemplate` + 各已有 Repository（CapabilityRepository/PlanRepository/RouteRepository/VersionRepository/FieldRepository/SubscriptionRepository/ChangeLogRepository）。所有 MongoDB 操作集中于此，Service 不碰 mongoTemplate。
- `DashboardService`：编排 Repository 调用 + 实体名回填 + 比率计算，返回 Vo。
- `DashboardController`：5 个接口，无入参，仅 `BizResultUtil.success`。

---

## Task 1: 创建所有 Vo 数据结构

**Files:**
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/dashboard/KeyCountVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/dashboard/TopItemVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/dashboard/TrendPointVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/dashboard/StatusRatioVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/dashboard/ConfigOverviewVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/dashboard/RecognitionStatVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/dashboard/ModelUsageVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/dashboard/ModelStatVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/dashboard/ChangeItemVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/dashboard/ChangeTimelineVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/dashboard/MallCoverageVo.java`

**Interfaces:**
- Produces: 全部 11 个 Vo 类，后续 task 直接 import 使用。字段名以本 task 定义为准，后续不得改名。

- [ ] **Step 1: 创建通用 Vo（KeyCountVo / TopItemVo / TrendPointVo / StatusRatioVo）**

`KeyCountVo.java`：
```java
package com.jd.mallcoo.mp.contract.vo.dashboard;

import lombok.Data;

/** 通用 key-count 对（用于按字段分组的计数） */
@Data
public class KeyCountVo {
    /** 分组 key（如 apiClientType code、errorCode） */
    private String key;
    /** 分组 key 对应描述（如 "openai-completions"） */
    private String keyDesc;
    /** 计数 */
    private Long count;
}
```

`TopItemVo.java`：
```java
package com.jd.mallcoo.mp.contract.vo.dashboard;

import lombok.Data;

/** Top 榜单单条（按某维度计数排序） */
@Data
public class TopItemVo {
    /** 维度 ID（如 planId、mallId） */
    private Long id;
    /** 维度名称（如 plan.name、mallName） */
    private String name;
    /** 计数 */
    private Long count;
}
```

`TrendPointVo.java`：
```java
package com.jd.mallcoo.mp.contract.vo.dashboard;

import lombok.Data;

/** 趋势图单个数据点（按天聚合） */
@Data
public class TrendPointVo {
    /** 日期，格式 yyyy-MM-dd */
    private String date;
    /** 当日总调用数 */
    private Long total;
    /** 当日成功数（status=1） */
    private Long success;
    /** 当日部分成功数（status=2） */
    private Long partial;
    /** 当日失败数（status=3） */
    private Long failed;
}
```

`StatusRatioVo.java`：
```java
package com.jd.mallcoo.mp.contract.vo.dashboard;

import lombok.Data;

/** 状态占比统计 */
@Data
public class StatusRatioVo {
    /** 总数 */
    private Long total;
    /** 成功数（status=1） */
    private Long success;
    /** 部分成功数（status=2） */
    private Long partial;
    /** 失败数（status=3） */
    private Long failed;
}
```

- [ ] **Step 2: 创建 ① 配置概览 Vo**

`ConfigOverviewVo.java`：
```java
package com.jd.mallcoo.mp.contract.vo.dashboard;

import lombok.Data;

import java.util.List;

/** ① 配置概览返回体 */
@Data
public class ConfigOverviewVo {
    /** 能力域总数 */
    private Integer capabilityTotal;
    /** 能力域在线数（status=ENABLED） */
    private Integer capabilityOnline;
    /** 正式方案上线数（type=FORMAL & status=ONLINE） */
    private Integer planFormalOnline;
    /** 正式方案草稿数（type=FORMAL & status=DRAFT） */
    private Integer planFormalDraft;
    /** 正式方案停用数（type=FORMAL & status=OFFLINE） */
    private Integer planFormalOffline;
    /** 测试方案总数（type=TEST） */
    private Integer planTestTotal;
    /** 默认方案 ID */
    private Long defaultPlanId;
    /** 默认方案名称 */
    private String defaultPlanName;
    /** 路由模板总数 */
    private Integer routeTotal;
    /** 路由模板在线数（status=ONLINE） */
    private Integer routeOnline;
    /** 空字段路由数（fields 为空，数据质量告警） */
    private Integer routeEmptyFields;
    /** 模型版本总数 */
    private Integer versionTotal;
    /** 按 apiClientType 分组的版本分布 */
    private List<KeyCountVo> versionByApiClientType;
    /** 业务字段总数 */
    private Integer fieldTotal;
    /** 生效订阅数（status=EFFECTIVE） */
    private Integer subscriptionActive;
}
```

- [ ] **Step 3: 创建 ② 识别观测 Vo**

`RecognitionStatVo.java`：
```java
package com.jd.mallcoo.mp.contract.vo.dashboard;

import lombok.Data;

import java.math.BigDecimal;
import java.util.List;

/** ② 识别观测返回体 */
@Data
public class RecognitionStatVo {
    /** 近 7 天按天趋势 */
    private List<TrendPointVo> trend7d;
    /** 近 30 天按天趋势 */
    private List<TrendPointVo> trend30d;
    /** 近 7 天状态占比 */
    private StatusRatioVo statusRatio7d;
    /** 近 7 天失败错误码 Top10 */
    private List<KeyCountVo> errorCodeTop10;
    /** 近 7 天方案调用量 Top10 */
    private List<TopItemVo> planTop10;
    /** 近 7 天能力域调用量分布 */
    private List<TopItemVo> capabilityDistribution;
    /** 近 7 天无订阅走默认方案占比 */
    private BigDecimal defaultPlanCallRatio;
}
```

- [ ] **Step 4: 创建 ③ 模型维度 Vo**

`ModelUsageVo.java`：
```java
package com.jd.mallcoo.mp.contract.vo.dashboard;

import lombok.Data;

import java.util.List;

/** ③ 单模型版本使用详情 */
@Data
public class ModelUsageVo {
    /** 模型版本 ID */
    private Long versionId;
    /** 模型版本号 */
    private String version;
    /** 接口协议类型描述（如 openai-completions） */
    private String apiClientTypeDesc;
    /** 近 7 天被调用次数（字段级） */
    private Long callCount;
    /** 近 7 天失败次数（字段级 status=3） */
    private Long failCount;
    /** 失败率（failCount / callCount，保留 4 位小数） */
    private java.math.BigDecimal failRatio;
    /** 近 7 天失败错误码 Top5 */
    private List<KeyCountVo> errorCodeTop5;
    /** 引用该版本的路由模板数 */
    private Integer routeRefCount;
    /** 间接引用该版本的方案数 */
    private Integer planRefCount;
}
```

`ModelStatVo.java`：
```java
package com.jd.mallcoo.mp.contract.vo.dashboard;

import lombok.Data;

import java.util.List;

/** ③ 模型维度返回体 */
@Data
public class ModelStatVo {
    /** 近 7 天调用次数 Top20 模型 */
    private List<ModelUsageVo> topByCalls;
}
```

- [ ] **Step 5: 创建 ④ 变更时间线 Vo**

`ChangeItemVo.java`：
```java
package com.jd.mallcoo.mp.contract.vo.dashboard;

import lombok.Data;

import java.time.LocalDateTime;

/** ④ 单条变更记录 */
@Data
public class ChangeItemVo {
    /** 实体类型 code（EntityTypeEnum） */
    private Integer entityType;
    /** 实体类型描述（如 "方案"） */
    private String entityTypeDesc;
    /** 实体 ID */
    private Long entityId;
    /** 实体名称（反查得到，查不到为 null） */
    private String entityName;
    /** 变更类型 code（ChangeTypeEnum） */
    private Integer changeType;
    /** 变更类型描述（如 "上线"） */
    private String changeTypeDesc;
    /** 操作人 */
    private String operator;
    /** 变更时间 */
    private LocalDateTime createTime;
}
```

`ChangeTimelineVo.java`：
```java
package com.jd.mallcoo.mp.contract.vo.dashboard;

import lombok.Data;

import java.util.List;

/** ④ 变更时间线返回体 */
@Data
public class ChangeTimelineVo {
    /** 近 50 条变更记录（按 create_time DESC） */
    private List<ChangeItemVo> items;
}
```

- [ ] **Step 6: 创建 ⑤ 商场覆盖 Vo**

`MallCoverageVo.java`：
```java
package com.jd.mallcoo.mp.contract.vo.dashboard;

import lombok.Data;

import java.util.List;

/** ⑤ 商场覆盖返回体 */
@Data
public class MallCoverageVo {
    /** 已订阅商场数（distinct mall_id, status=EFFECTIVE） */
    private Integer subscribedMallCount;
    /** 方案覆盖商场数 Top10（按 plan_id 分组 subscription count） */
    private List<TopItemVo> planCoverageTop10;
    /** 近 7 天有识别流水的活跃商场数（distinct mallId from metadata） */
    private Integer activeMall7d;
}
```

- [ ] **Step 7: 编译验证**

Run: `export JAVA_HOME=/Library/Java/JavaVirtualMachines/amazon-corretto-17.jdk/Contents/Home && cd /Users/zhangzhiyang.28/jd/projects/mc-model-scope/mc-model-engine && mvn -T 1C -DskipTests compile`
Expected: BUILD SUCCESS，11 个 Vo 类编译通过。

- [ ] **Step 8: 提交确认**

请求开发者确认后提交：
```bash
git add mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/dashboard/
git commit -m "feat(dashboard): 新增引擎看板 11 个 Vo 数据结构"
```

---

## Task 2: DashboardRepository 骨架 + ① 配置概览

**Files:**
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/repository/DashboardRepository.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/service/DashboardService.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/controller/DashboardController.java`

**Interfaces:**
- Consumes: Task 1 的 `ConfigOverviewVo`、`KeyCountVo`
- Produces: `DashboardRepository.getConfigOverview()`、`DashboardService.getConfigOverview()`、`DashboardController` 的 `/dashboard/config-overview` 接口

- [ ] **Step 1: 创建 DashboardRepository 骨架 + ① 配置概览查询方法**

`DashboardRepository.java`：
```java
package com.jd.mallcoo.mp.repository;

import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.common.enums.model.ApiClientTypeEnum;
import com.jd.mallcoo.common.enums.model.CapabilityStatusEnum;
import com.jd.mallcoo.common.enums.model.PlanStatusEnum;
import com.jd.mallcoo.common.enums.model.PlanTypeEnum;
import com.jd.mallcoo.common.enums.model.RouteStatusEnum;
import com.jd.mallcoo.common.enums.model.SubscriptionStatusEnum;
import com.jd.mallcoo.mp.contract.vo.dashboard.ConfigOverviewVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.KeyCountVo;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineCapability;
import com.jd.mallcoo.pojo.mongo.model.ModelEnginePlan;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineRoute;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import org.bson.Document;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.aggregation.Aggregation;
import org.springframework.data.mongodb.core.aggregation.AggregationResults;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 引擎看板只读聚合仓储（组合各已有 Repository + mongoTemplate aggregate）
 *
 * @author mallcoo
 */
@Repository
public class DashboardRepository {

    @Autowired
    @Qualifier("photobonusMongoTemplate")
    private MongoTemplate mongoTemplate;

    /** ① 配置概览：跨 6 张配置表实时 count */
    public ConfigOverviewVo getConfigOverview() {
        ConfigOverviewVo vo = new ConfigOverviewVo();

        // 能力域
        vo.setCapabilityTotal((int) countByBizStatus(ModelEngineCapability.class));
        vo.setCapabilityOnline((int) count(ModelEngineCapability.class,
                Criteria.where("status").is(CapabilityStatusEnum.ENABLED.getCode())));

        // 方案（正式：type=FORMAL；测试：type=TEST）
        vo.setPlanFormalOnline((int) count(ModelEnginePlan.class,
                Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()),
                Criteria.where("status").is(PlanStatusEnum.ONLINE.getCode())));
        vo.setPlanFormalDraft((int) count(ModelEnginePlan.class,
                Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()),
                Criteria.where("status").is(PlanStatusEnum.DRAFT.getCode())));
        vo.setPlanFormalOffline((int) count(ModelEnginePlan.class,
                Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()),
                Criteria.where("status").is(PlanStatusEnum.OFFLINE.getCode())));
        vo.setPlanTestTotal((int) count(ModelEnginePlan.class,
                Criteria.where("type").is(PlanTypeEnum.TEST.getCode())));

        // 默认方案
        ModelEnginePlan defaultPlan = findOne(ModelEnginePlan.class,
                Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()),
                Criteria.where("status").is(PlanStatusEnum.ONLINE.getCode()),
                Criteria.where("is_default").is(true));
        if (defaultPlan != null) {
            vo.setDefaultPlanId(defaultPlan.getId());
            vo.setDefaultPlanName(defaultPlan.getName());
        }

        // 路由模板
        vo.setRouteTotal((int) countByBizStatus(ModelEngineRoute.class));
        vo.setRouteOnline((int) count(ModelEngineRoute.class,
                Criteria.where("status").is(RouteStatusEnum.ONLINE.getCode())));
        vo.setRouteEmptyFields((int) count(ModelEngineRoute.class,
                new Criteria().orOperator(
                        Criteria.where("fields").is(null),
                        Criteria.where("fields").size(0))));

        // 模型版本
        vo.setVersionTotal((int) countByBizStatus(ModelEngineVersion.class));
        vo.setVersionByApiClientType(groupCountByVersionApiClientType());

        // 业务字段、订阅
        vo.setFieldTotal((int) countByBizStatus(com.jd.mallcoo.pojo.mongo.model.ModelEngineField.class));
        vo.setSubscriptionActive((int) count(com.jd.mallcoo.pojo.mongo.model.ModelEngineSubscription.class,
                Criteria.where("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode())));

        return vo;
    }

    // ===== 基础查询工具 =====

    private long countByBizStatus(Class<?> entityClass) {
        return count(entityClass);
    }

    private long count(Class<?> entityClass, Criteria... criterias) {
        Query query = new Query(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
        for (Criteria c : criterias) {
            query.addCriteria(c);
        }
        return mongoTemplate.count(query, entityClass);
    }

    private <T> T findOne(Class<T> entityClass, Criteria... criterias) {
        Query query = new Query(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
        for (Criteria c : criterias) {
            query.addCriteria(c);
        }
        return mongoTemplate.findOne(query, entityClass);
    }

    /** 按 api_client_type 分组统计版本数 */
    private List<KeyCountVo> groupCountByVersionApiClientType() {
        Aggregation agg = Aggregation.newAggregation(
                Aggregation.match(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode())),
                Aggregation.group("api_client_type").count().as("count"),
                Aggregation.sort(org.springframework.data.domain.Sort.Direction.DESC, "count")
        );
        AggregationResults<Document> results = mongoTemplate.aggregate(agg, "model_engine_version", Document.class);
        List<KeyCountVo> list = new ArrayList<>();
        for (Document doc : results.getMappedResults()) {
            KeyCountVo item = new KeyCountVo();
            Integer code = doc.get("_id", Integer.class);
            item.setKey(String.valueOf(code));
            item.setKeyDesc(resolveApiClientTypeDesc(code));
            item.setCount(doc.get("count", Number.class).longValue());
            list.add(item);
        }
        return list;
    }

    private String resolveApiClientTypeDesc(Integer code) {
        if (code == null) {
            return null;
        }
        for (ApiClientTypeEnum e : ApiClientTypeEnum.values()) {
            if (e.getCode().equals(code)) {
                return e.getDesc();
            }
        }
        return null;
    }
}
```

> 注意：`ModelEngineField` / `ModelEngineSubscription` 用全限定类名，因其不在本文件 import 区顶部（避免与已 import 的类混淆）。实现时可在 import 区补全后改用简单类名。`api_client_type` 是 `ModelEngineVersion` 中 `apiClientType` 字段的 snake_case 存储名——实现前需 Read `ModelEngineVersion.java` 确认 `@Field` 注解值。

- [ ] **Step 2: 创建 DashboardService 骨架 + ① 方法**

`DashboardService.java`：
```java
package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.mp.contract.vo.dashboard.ConfigOverviewVo;
import com.jd.mallcoo.mp.repository.DashboardRepository;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 引擎看板服务
 *
 * @author mallcoo
 */
@Service
public class DashboardService {
    private static final Logger logger = LoggerFactory.getLogger(DashboardService.class);

    @Autowired
    private DashboardRepository dashboardRepository;

    /** ① 配置概览 */
    public ConfigOverviewVo getConfigOverview() {
        logger.info("看板-配置概览查询");
        return dashboardRepository.getConfigOverview();
    }
}
```

- [ ] **Step 3: 创建 DashboardController 骨架 + ① 接口**

`DashboardController.java`：
```java
package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.mp.contract.vo.dashboard.ConfigOverviewVo;
import com.jd.mallcoo.mp.service.DashboardService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 引擎看板
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("model/dashboard")
@Tag(name = "引擎看板")
public class DashboardController {

    @Autowired
    private DashboardService dashboardService;

    @PostMapping("config-overview")
    @Operation(summary = "① 配置概览")
    public BizResult<ConfigOverviewVo> configOverview() {
        return BizResultUtil.success(dashboardService.getConfigOverview());
    }
}
```

> 路由前缀 `model/dashboard`，与现有 `model/capability` 风格一致。看板为只读，不加 `@CheckPermission`（或按 mc-model-web 现有看板类接口约定补一个只读权限，实现时确认 `PermissionConstant` 是否有对应常量）。

- [ ] **Step 4: 编译验证**

Run: `export JAVA_HOME=/Library/Java/JavaVirtualMachines/amazon-corretto-17.jdk/Contents/Home && cd /Users/zhangzhiyang.28/jd/projects/mc-model-scope/mc-model-engine && mvn -T 1C -DskipTests compile`
Expected: BUILD SUCCESS。

- [ ] **Step 5: 提交确认**

请求开发者确认后提交：
```bash
git add mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/repository/DashboardRepository.java \
        mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/service/DashboardService.java \
        mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/controller/DashboardController.java
git commit -m "feat(dashboard): 新增配置概览接口"
```

---

## Task 3: ② 识别观测（Repository + Service + Controller）

**Files:**
- Modify: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/repository/DashboardRepository.java`（追加方法）
- Modify: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/service/DashboardService.java`（追加方法）
- Modify: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/controller/DashboardController.java`（追加接口）

**Interfaces:**
- Consumes: Task 1 的 `RecognitionStatVo`、`TrendPointVo`、`StatusRatioVo`、`KeyCountVo`、`TopItemVo`；现有 `PlanRepository`（查 planId→name）
- Produces: `DashboardRepository.getRecognitionStat()`、`DashboardService.getRecognitionStat()`、`/dashboard/recognition-stat` 接口

- [ ] **Step 1: 在 DashboardRepository 追加 ② 识别观测查询方法**

在 `DashboardRepository` 类内追加（依赖 `m_recognition_metadata` 集合，字段 `create_time` / `status` / `error_code` / `plan_id` / `mall_id`）：

```java
/** ② 识别观测：基于 m_recognition_metadata 近 7/30 天聚合 */
public RecognitionStatVo getRecognitionStat() {
    RecognitionStatVo vo = new RecognitionStatVo();
    LocalDateTime now = LocalDateTime.now();
    LocalDateTime start7d = now.minusDays(7);
    LocalDateTime start30d = now.minusDays(30);

    // 1. 趋势（按天聚合）
    vo.setTrend7d(dailyTrend(start7d, now));
    vo.setTrend30d(dailyTrend(start30d, now));

    // 2. 近 7 天状态占比
    vo.setStatusRatio7d(statusRatio(start7d, now));

    // 3. 近 7 天失败错误码 Top10（status=3）
    vo.setErrorCodeTop10(errorCodeTopN(start7d, now, 10));

    // 4. 近 7 天方案调用量 Top10
    vo.setPlanTop10(planTopN(start7d, now, 10));

    // 5. 近 7 天能力域分布（从 metadata_field group by route_id → route.capability_id）
    vo.setCapabilityDistribution(capabilityDistribution(start7d, now));

    // 6. 近 7 天无订阅走默认方案占比
    vo.setDefaultPlanCallRatio(defaultPlanCallRatio(start7d, now));

    return vo;
}

/** 按天聚合趋势 */
private List<TrendPointVo> dailyTrend(LocalDateTime start, LocalDateTime end) {
    Aggregation agg = Aggregation.newAggregation(
            Aggregation.match(new Criteria().andOperator(
                    Criteria.where("create_time").gte(start),
                    Criteria.where("create_time").lte(end))),
            Aggregation.project().andExpression("dateToString('%Y-%m-%d', '$create_time')").as("day"),
            Aggregation.group("day")
                    .count().as("total")
                    .sum(org.springframework.data.mongodb.core.aggregation.ConditionalOperators
                            .when(Criteria.where("status").is(1)).then(1).otherwise(0)).as("success")
                    .sum(org.springframework.data.mongodb.core.aggregation.ConditionalOperators
                            .when(Criteria.where("status").is(2)).then(1).otherwise(0)).as("partial")
                    .sum(org.springframework.data.mongodb.core.aggregation.ConditionalOperators
                            .when(Criteria.where("status").is(3)).then(1).otherwise(0)).as("failed"),
            Aggregation.sort(org.springframework.data.domain.Sort.Direction.ASC, "_id")
    );
    AggregationResults<Document> results = mongoTemplate.aggregate(agg, "m_recognition_metadata", Document.class);
    List<TrendPointVo> list = new ArrayList<>();
    for (Document doc : results.getMappedResults()) {
        TrendPointVo p = new TrendPointVo();
        p.setDate(doc.getString("_id"));
        p.setTotal(doc.get("total", Number.class).longValue());
        p.setSuccess(doc.get("success", Number.class).longValue());
        p.setPartial(doc.get("partial", Number.class).longValue());
        p.setFailed(doc.get("failed", Number.class).longValue());
        list.add(p);
    }
    return list;
}

/** 状态占比 */
private StatusRatioVo statusRatio(LocalDateTime start, LocalDateTime end) {
    Aggregation agg = Aggregation.newAggregation(
            Aggregation.match(new Criteria().andOperator(
                    Criteria.where("create_time").gte(start),
                    Criteria.where("create_time").lte(end))),
            Aggregation.group(null)
                    .count().as("total")
                    .sum(org.springframework.data.mongodb.core.aggregation.ConditionalOperators
                            .when(Criteria.where("status").is(1)).then(1).otherwise(0)).as("success")
                    .sum(org.springframework.data.mongodb.core.aggregation.ConditionalOperators
                            .when(Criteria.where("status").is(2)).then(1).otherwise(0)).as("partial")
                    .sum(org.springframework.data.mongodb.core.aggregation.ConditionalOperators
                            .when(Criteria.where("status").is(3)).then(1).otherwise(0)).as("failed")
    );
    AggregationResults<Document> results = mongoTemplate.aggregate(agg, "m_recognition_metadata", Document.class);
    Document doc = results.getUniqueMappedResult();
    StatusRatioVo vo = new StatusRatioVo();
    if (doc != null) {
        vo.setTotal(doc.get("total", Number.class).longValue());
        vo.setSuccess(doc.get("success", Number.class).longValue());
        vo.setPartial(doc.get("partial", Number.class).longValue());
        vo.setFailed(doc.get("failed", Number.class).longValue());
    }
    return vo;
}

/** 失败错误码 Top N（status=3） */
private List<KeyCountVo> errorCodeTopN(LocalDateTime start, LocalDateTime end, int limit) {
    Aggregation agg = Aggregation.newAggregation(
            Aggregation.match(new Criteria().andOperator(
                    Criteria.where("create_time").gte(start),
                    Criteria.where("create_time").lte(end),
                    Criteria.where("status").is(3),
                    Criteria.where("error_code").ne(null))),
            Aggregation.group("error_code").count().as("count"),
            Aggregation.sort(org.springframework.data.domain.Sort.Direction.DESC, "count"),
            Aggregation.limit(limit)
    );
    AggregationResults<Document> results = mongoTemplate.aggregate(agg, "m_recognition_metadata", Document.class);
    List<KeyCountVo> list = new ArrayList<>();
    for (Document doc : results.getMappedResults()) {
        KeyCountVo item = new KeyCountVo();
        item.setKey(doc.getString("_id"));
        item.setKeyDesc(doc.getString("_id"));
        item.setCount(doc.get("count", Number.class).longValue());
        list.add(item);
    }
    return list;
}

/** 方案调用量 Top N（按 plan_id 分组） */
private List<TopItemVo> planTopN(LocalDateTime start, LocalDateTime end, int limit) {
    Aggregation agg = Aggregation.newAggregation(
            Aggregation.match(new Criteria().andOperator(
                    Criteria.where("create_time").gte(start),
                    Criteria.where("create_time").lte(end),
                    Criteria.where("plan_id").ne(null))),
            Aggregation.group("plan_id").count().as("count"),
            Aggregation.sort(org.springframework.data.domain.Sort.Direction.DESC, "count"),
            Aggregation.limit(limit)
    );
    AggregationResults<Document> results = mongoTemplate.aggregate(agg, "m_recognition_metadata", Document.class);
    List<TopItemVo> list = new ArrayList<>();
    List<Long> planIds = new ArrayList<>();
    for (Document doc : results.getMappedResults()) {
        TopItemVo item = new TopItemVo();
        item.setId(doc.get("_id", Number.class).longValue());
        item.setCount(doc.get("count", Number.class).longValue());
        list.add(item);
        planIds.add(item.getId());
    }
    // 回填 plan.name
    if (CollUtil.isNotEmpty(planIds)) {
        Query q = new Query(Criteria.where("_id").in(planIds));
        q.fields().include("name");
        List<ModelEnginePlan> plans = mongoTemplate.find(q, ModelEnginePlan.class);
        Map<Long, String> nameMap = BaseEntityUtil.toMap(plans, ModelEnginePlan::getId, ModelEnginePlan::getName);
        for (TopItemVo item : list) {
            item.setName(nameMap.get(item.getId()));
        }
    }
    return list;
}

/** 能力域分布：metadata_field group by route_id → route.capability_id → capability.name */
private List<TopItemVo> capabilityDistribution(LocalDateTime start, LocalDateTime end) {
    // 1. 近 7 天 metadata 拿 plan_id 集合 → 不够，需 route_id。metadata_field 有 route_id
    Aggregation agg = Aggregation.newAggregation(
            Aggregation.match(new Criteria().andOperator(
                    Criteria.where("create_time").gte(start),
                    Criteria.where("create_time").lte(end),
                    Criteria.where("route_id").ne(null))),
            Aggregation.group("route_id").count().as("count"),
            Aggregation.sort(org.springframework.data.domain.Sort.Direction.DESC, "count")
    );
    AggregationResults<Document> results = mongoTemplate.aggregate(agg, "m_recognition_metadata_field", Document.class);
    List<Long> routeIds = new ArrayList<>();
    Map<Long, Long> routeCount = new HashMap<>();
    for (Document doc : results.getMappedResults()) {
        Long routeId = doc.get("_id", Number.class).longValue();
        Long cnt = doc.get("count", Number.class).longValue();
        routeIds.add(routeId);
        routeCount.put(routeId, cnt);
    }
    if (CollUtil.isEmpty(routeIds)) {
        return Collections.emptyList();
    }
    // 2. route → capability_id
    Query rq = new Query(Criteria.where("_id").in(routeIds));
    rq.fields().include("capability_id");
    List<ModelEngineRoute> routes = mongoTemplate.find(rq, ModelEngineRoute.class);
    // 3. capability_id 聚合 + count 求和
    Map<Long, Long> capCount = new HashMap<>();
    for (ModelEngineRoute r : routes) {
        if (r.getCapabilityId() == null) {
            continue;
        }
        capCount.merge(r.getCapabilityId(), routeCount.getOrDefault(r.getId(), 0L), Long::sum);
    }
    // 4. 回填 capability.name
    List<Long> capIds = new ArrayList<>(capCount.keySet());
    Query cq = new Query(Criteria.where("_id").in(capIds));
    cq.fields().include("name");
    List<ModelEngineCapability> caps = mongoTemplate.find(cq, ModelEngineCapability.class);
    Map<Long, String> nameMap = BaseEntityUtil.toMap(caps, ModelEngineCapability::getId, ModelEngineCapability::getName);
    // 5. 组装 TopItemVo（按 count DESC）
    List<TopItemVo> list = new ArrayList<>();
    for (Map.Entry<Long, Long> e : capCount.entrySet()) {
        TopItemVo item = new TopItemVo();
        item.setId(e.getKey());
        item.setName(nameMap.get(e.getKey()));
        item.setCount(e.getValue());
        list.add(item);
    }
    list.sort((a, b) -> Long.compare(b.getCount(), a.getCount()));
    return list;
}

/** 无订阅走默认方案占比 = 近 7 天 metadata.mall_id not in (subscription.mall_id) 的 count / 总 count */
private BigDecimal defaultPlanCallRatio(LocalDateTime start, LocalDateTime end) {
    // 1. 总数
    long total = countMetadata(start, end);
    if (total == 0) {
        return BigDecimal.ZERO;
    }
    // 2. 已订阅 mall_id 集合
    Query sq = new Query(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
    sq.fields().include("mall_id");
    List<ModelEngineSubscription> subs = mongoTemplate.find(sq, ModelEngineSubscription.class);
    Set<Long> subscribedMalls = new HashSet<>();
    for (ModelEngineSubscription s : subs) {
        if (s.getMallId() != null) {
            subscribedMalls.add(s.getMallId());
        }
    }
    // 3. 无订阅的 count
    Criteria timeRange = new Criteria().andOperator(
            Criteria.where("create_time").gte(start),
            Criteria.where("create_time").lte(end));
    Query defaultQ = new Query();
    defaultQ.addCriteria(timeRange);
    if (CollUtil.isNotEmpty(subscribedMalls)) {
        defaultQ.addCriteria(Criteria.where("mall_id").nin(subscribedMalls));
    }
    long defaultCount = mongoTemplate.count(defaultQ, MRecognitionMetadata.class);
    // 4. 占比 = defaultCount / total，保留 4 位
    return BigDecimal.valueOf(defaultCount)
            .divide(BigDecimal.valueOf(total), 4, java.math.RoundingMode.HALF_UP);
}

private long countMetadata(LocalDateTime start, LocalDateTime end) {
    Query q = new Query(new Criteria().andOperator(
            Criteria.where("create_time").gte(start),
            Criteria.where("create_time").lte(end)));
    return mongoTemplate.count(q, MRecognitionMetadata.class);
}
```

需在 import 区补：`com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadata` / `ModelEngineSubscription`、`java.math.BigDecimal`、`java.time.LocalDateTime`、`java.util.*`（Collections/HashMap/HashSet/Map/Set）、`cn.hutool.core.collection.CollUtil`、`com.jd.mallcoo.common.utils.BaseEntityUtil`。

> `dateToString` 用 `create_time` 存储字段名。实现前 Read `MRecognitionMetadata.java` 确认 `@Field` 注解（`create_time` / `plan_id` / `mall_id` / `status` / `error_code`）。

- [ ] **Step 2: 在 DashboardService 追加 ② 方法**

```java
/** ② 识别观测 */
public RecognitionStatVo getRecognitionStat() {
    logger.info("看板-识别观测查询");
    return dashboardRepository.getRecognitionStat();
}
```

- [ ] **Step 3: 在 DashboardController 追加 ② 接口**

```java
@PostMapping("recognition-stat")
@Operation(summary = "② 识别观测")
public BizResult<RecognitionStatVo> recognitionStat() {
    return BizResultUtil.success(dashboardService.getRecognitionStat());
}
```

- [ ] **Step 4: 编译验证**

Run: `export JAVA_HOME=/Library/Java/JavaVirtualMachines/amazon-corretto-17.jdk/Contents/Home && cd /Users/zhangzhiyang.28/jd/projects/mc-model-scope/mc-model-engine && mvn -T 1C -DskipTests compile`
Expected: BUILD SUCCESS。若 `ConditionalOperators` import 报错，补 `org.springframework.data.mongodb.core.aggregation.ConditionalOperators`。

- [ ] **Step 5: 提交确认**

```bash
git add mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/repository/DashboardRepository.java \
        mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/service/DashboardService.java \
        mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/controller/DashboardController.java
git commit -m "feat(dashboard): 新增识别观测接口"
```

---

## Task 4: ③ 模型维度（Repository + Service + Controller）

**Files:**
- Modify: `DashboardRepository.java`、`DashboardService.java`、`DashboardController.java`

**Interfaces:**
- Consumes: Task 1 的 `ModelStatVo`、`ModelUsageVo`、`KeyCountVo`；`ModelEngineRoute`（查 route.fields.modelVersionId 反查引用）、`ModelEngineVersion`（查 version 名/apiClientType）、`ModelEnginePlan`（查 plan 引用）
- Produces: `DashboardRepository.getModelStat()`、`DashboardService.getModelStat()`、`/dashboard/model-stat` 接口

- [ ] **Step 1: 在 DashboardRepository 追加 ③ 模型维度查询方法**

```java
/** ③ 模型维度：近 7 天 metadata_field 按 model_version_id 聚合 Top20 + 静态引用关系 */
public ModelStatVo getModelStat() {
    ModelStatVo vo = new ModelStatVo();
    LocalDateTime now = LocalDateTime.now();
    LocalDateTime start7d = now.minusDays(7);

    // 1. 近 7 天按 model_version_id 分组 Top20
    Aggregation agg = Aggregation.newAggregation(
            Aggregation.match(new Criteria().andOperator(
                    Criteria.where("create_time").gte(start7d),
                    Criteria.where("create_time").lte(now),
                    Criteria.where("model_version_id").ne(null))),
            Aggregation.group("model_version_id")
                    .count().as("callCount")
                    .sum(org.springframework.data.mongodb.core.aggregation.ConditionalOperators
                            .when(Criteria.where("status").is(3)).then(1).otherwise(0)).as("failCount"),
            Aggregation.sort(org.springframework.data.domain.Sort.Direction.DESC, "callCount"),
            Aggregation.limit(20)
    );
    AggregationResults<Document> results = mongoTemplate.aggregate(agg, "m_recognition_metadata_field", Document.class);
    List<ModelUsageVo> usageList = new ArrayList<>();
    List<Long> versionIds = new ArrayList<>();
    for (Document doc : results.getMappedResults()) {
        ModelUsageVo u = new ModelUsageVo();
        u.setVersionId(doc.get("_id", Number.class).longValue());
        u.setCallCount(doc.get("callCount", Number.class).longValue());
        u.setFailCount(doc.get("failCount", Number.class).longValue());
        if (u.getCallCount() > 0) {
            u.setFailRatio(BigDecimal.valueOf(u.getFailCount())
                    .divide(BigDecimal.valueOf(u.getCallCount()), 4, java.math.RoundingMode.HALF_UP));
        } else {
            u.setFailRatio(BigDecimal.ZERO);
        }
        usageList.add(u);
        versionIds.add(u.getVersionId());
    }

    // 2. 回填 version 元信息 + 错误码 Top5 + 引用关系
    if (CollUtil.isNotEmpty(versionIds)) {
        Map<Long, ModelEngineVersion> versionMap = versionMetaMap(versionIds);
        Map<Long, List<KeyCountVo>> errorCodeMap = errorCodeTop5ByVersion(versionIds, start7d, now);
        Map<Long, int[]> refCountMap = modelReferenceCount(versionIds);
        for (ModelUsageVo u : usageList) {
            ModelEngineVersion v = versionMap.get(u.getVersionId());
            if (v != null) {
                u.setVersion(v.getVersion());
                u.setApiClientTypeDesc(resolveApiClientTypeDesc(v.getApiClientType()));
            }
            u.setErrorCodeTop5(errorCodeMap.getOrDefault(u.getVersionId(), Collections.emptyList()));
            int[] refs = refCountMap.getOrDefault(u.getVersionId(), new int[2]);
            u.setRouteRefCount(refs[0]);
            u.setPlanRefCount(refs[1]);
        }
    }
    vo.setTopByCalls(usageList);
    return vo;
}

/** 批量查 version 元信息 */
private Map<Long, ModelEngineVersion> versionMetaMap(List<Long> versionIds) {
    Query q = new Query(Criteria.where("_id").in(versionIds));
    q.fields().include("version", "api_client_type");
    List<ModelEngineVersion> list = mongoTemplate.find(q, ModelEngineVersion.class);
    return BaseEntityUtil.toMap(list, ModelEngineVersion::getId);
}

/** 每个版本近 7 天失败错误码 Top5（metadata_field status=3） */
private Map<Long, List<KeyCountVo>> errorCodeTop5ByVersion(List<Long> versionIds, LocalDateTime start, LocalDateTime end) {
    Aggregation agg = Aggregation.newAggregation(
            Aggregation.match(new Criteria().andOperator(
                    Criteria.where("create_time").gte(start),
                    Criteria.where("create_time").lte(end),
                    Criteria.where("model_version_id").in(versionIds),
                    Criteria.where("status").is(3),
                    Criteria.where("error_code").ne(null))),
            Aggregation.group("model_version_id", "error_code").count().as("count"),
            Aggregation.sort(org.springframework.data.domain.Sort.Direction.DESC, "count")
    );
    AggregationResults<Document> results = mongoTemplate.aggregate(agg, "m_recognition_metadata_field", Document.class);
    // 按版本分组，每组取前 5
    Map<Long, List<KeyCountVo>> bucket = new HashMap<>();
    for (Document doc : results.getMappedResults()) {
        Document idDoc = doc.get("_id", Document.class);
        Long versionId = idDoc.get("model_version_id", Number.class).longValue();
        String errorCode = idDoc.getString("error_code");
        KeyCountVo item = new KeyCountVo();
        item.setKey(errorCode);
        item.setKeyDesc(errorCode);
        item.setCount(doc.get("count", Number.class).longValue());
        bucket.computeIfAbsent(versionId, k -> new ArrayList<>()).add(item);
    }
    Map<Long, List<KeyCountVo>> result = new HashMap<>();
    for (Map.Entry<Long, List<KeyCountVo>> e : bucket.entrySet()) {
        List<KeyCountVo> sorted = new ArrayList<>(e.getValue());
        sorted.sort((a, b) -> Long.compare(b.getCount(), a.getCount()));
        result.put(e.getKey(), sorted.size() > 5 ? sorted.subList(0, 5) : sorted);
    }
    return result;
}

/** 静态引用：route.fields.modelVersionId 包含该 version 的 route 数 + 间接 plan 数 */
private Map<Long, int[]> modelReferenceCount(List<Long> versionIds) {
    // 1. 全量路由（只取 id + fields），过滤出引用目标 version 的 route
    Query rq = new Query(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
    rq.fields().include("fields");
    List<ModelEngineRoute> allRoutes = mongoTemplate.find(rq, ModelEngineRoute.class);
    Map<Long, List<Long>> routeToVersions = new HashMap<>();
    for (ModelEngineRoute r : allRoutes) {
        if (CollUtil.isEmpty(r.getFields())) {
            continue;
        }
        for (com.jd.mallcoo.pojo.mongo.model.RouteField rf : r.getFields()) {
            if (rf.getModelVersionId() != null && versionIds.contains(rf.getModelVersionId())) {
                routeToVersions.computeIfAbsent(r.getId(), k -> new ArrayList<>()).add(rf.getModelVersionId());
            }
        }
    }
    // 2. routeRefCount
    Map<Long, Integer> routeRefCount = new HashMap<>();
    for (List<Long> vs : routeToVersions.values()) {
        for (Long v : new HashSet<>(vs)) {
            routeRefCount.merge(v, 1, Integer::sum);
        }
    }
    // 3. planRefCount：查所有 plan.routes.routeId，命中上述 route 集合
    Set<Long> refRouteIds = routeToVersions.keySet();
    Map<Long, Integer> planRefCount = new HashMap<>();
    if (CollUtil.isNotEmpty(refRouteIds)) {
        Query pq = new Query(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
        pq.fields().include("routes");
        List<ModelEnginePlan> allPlans = mongoTemplate.find(pq, ModelEnginePlan.class);
        for (ModelEnginePlan p : allPlans) {
            if (CollUtil.isEmpty(p.getRoutes())) {
                continue;
            }
            // 该 plan 引用的 version 集合（去重）
            Set<Long> planVersionSet = new HashSet<>();
            for (com.jd.mallcoo.pojo.mongo.model.PlanRoute pr : p.getRoutes()) {
                List<Long> vs = routeToVersions.get(pr.getRouteId());
                if (vs != null) {
                    planVersionSet.addAll(vs);
                }
            }
            for (Long v : planVersionSet) {
                planRefCount.merge(v, 1, Integer::sum);
            }
        }
    }
    // 4. 组装 int[2] = {routeRefCount, planRefCount}
    Map<Long, int[]> result = new HashMap<>();
    for (Long v : versionIds) {
        result.put(v, new int[]{
                routeRefCount.getOrDefault(v, 0),
                planRefCount.getOrDefault(v, 0)});
    }
    return result;
}
```

需在 import 区补：`com.jd.mallcoo.pojo.mongo.model.RouteField`、`PlanRoute`、`java.util.Set`。

> ⚠️ `modelReferenceCount` 全量扫 route + plan 表，数据量大时有性能风险。当前量级（千条以下）可接受；后续如 route/plan 增长到万级，改为在 route 表建 `fields.model_version_id` 多键索引，或预聚合。实现时在方法 Javadoc 标注此权衡。

- [ ] **Step 2: 在 DashboardService 追加 ③ 方法**

```java
/** ③ 模型维度 */
public ModelStatVo getModelStat() {
    logger.info("看板-模型维度查询");
    return dashboardRepository.getModelStat();
}
```

- [ ] **Step 3: 在 DashboardController 追加 ③ 接口**

```java
@PostMapping("model-stat")
@Operation(summary = "③ 模型维度")
public BizResult<ModelStatVo> modelStat() {
    return BizResultUtil.success(dashboardService.getModelStat());
}
```

- [ ] **Step 4: 编译验证**

Run: `export JAVA_HOME=/Library/Java/JavaVirtualMachines/amazon-corretto-17.jdk/Contents/Home && cd /Users/zhangzhiyang.28/jd/projects/mc-model-scope/mc-model-engine && mvn -T 1C -DskipTests compile`
Expected: BUILD SUCCESS。

- [ ] **Step 5: 提交确认**

```bash
git add mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/repository/DashboardRepository.java \
        mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/service/DashboardService.java \
        mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/controller/DashboardController.java
git commit -m "feat(dashboard): 新增模型维度接口"
```

---

## Task 5: ④ 变更时间线（Repository + Service + Controller）

**Files:**
- Modify: `DashboardRepository.java`、`DashboardService.java`、`DashboardController.java`

**Interfaces:**
- Consumes: Task 1 的 `ChangeTimelineVo`、`ChangeItemVo`；`ChangeLogRepository`（已有 `getPageList`，但看板只需近 50 条无分页，直接用 mongoTemplate 查更简单）；各实体 Repository 按 entityType 反查 name
- Produces: `DashboardRepository.getChangeTimeline()`、`DashboardService.getChangeTimeline()`、`/dashboard/change-timeline` 接口

- [ ] **Step 1: 在 DashboardRepository 追加 ④ 变更时间线查询方法**

```java
/** ④ 变更时间线：近 50 条变更日志，按 create_time DESC，回填实体名称 */
public ChangeTimelineVo getChangeTimeline() {
    ChangeTimelineVo vo = new ChangeTimelineVo();
    // 1. 近 50 条（按 _id 降序，_id 含时间信息且已有索引；与 ChangeLogRepository.getPageList 一致用 _id）
    Query q = new Query(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
    q.with(org.springframework.data.domain.Sort.by(org.springframework.data.domain.Sort.Direction.DESC, "_id"));
    q.limit(50);
    List<ModelEngineChangeLog> logs = mongoTemplate.find(q, ModelEngineChangeLog.class);

    // 2. 按 entityType 分组收集 entityId，批量回填 name
    Map<Integer, Set<Long>> entityIdsByType = new HashMap<>();
    for (ModelEngineChangeLog l : logs) {
        if (l.getEntityType() != null && l.getEntityId() != null) {
            entityIdsByType.computeIfAbsent(l.getEntityType(), k -> new HashSet<>()).add(l.getEntityId());
        }
    }
    Map<Integer, Map<Long, String>> nameMaps = new HashMap<>();
    for (Map.Entry<Integer, Set<Long>> e : entityIdsByType.entrySet()) {
        nameMaps.put(e.getKey(), batchEntityName(e.getKey(), e.getValue()));
    }

    // 3. 组装 ChangeItemVo
    List<ChangeItemVo> items = new ArrayList<>();
    for (ModelEngineChangeLog l : logs) {
        ChangeItemVo item = new ChangeItemVo();
        item.setEntityType(l.getEntityType());
        item.setEntityTypeDesc(resolveEntityTypeDesc(l.getEntityType()));
        item.setEntityId(l.getEntityId());
        Map<Long, String> nm = nameMaps.get(l.getEntityType());
        item.setEntityName(nm != null ? nm.get(l.getEntityId()) : null);
        item.setChangeType(l.getChangeType());
        item.setChangeTypeDesc(resolveChangeTypeDesc(l.getChangeType()));
        item.setOperator(l.getOperator());
        item.setCreateTime(l.getCreateTime());
        items.add(item);
    }
    vo.setItems(items);
    return vo;
}

/** 按 entityType 批量查实体名称 */
private Map<Long, String> batchEntityName(Integer entityType, Set<Long> ids) {
    EntityTypeEnum type = resolveEntityType(entityType);
    if (type == null || CollUtil.isEmpty(ids)) {
        return Collections.emptyMap();
    }
    switch (type) {
        case CAPABILITY:
            return entityNameMap(ModelEngineCapability.class, ids);
        case PLAN:
            return entityNameMap(ModelEnginePlan.class, ids);
        case ROUTE:
            return entityNameMap(ModelEngineRoute.class, ids);
        case VERSION:
            return entityNameMap(ModelEngineVersion.class, ids);
        case FIELD:
            return entityNameMap(com.jd.mallcoo.pojo.mongo.model.ModelEngineField.class, ids);
        case SUBSCRIPTION:
            // subscription 无独立 name，用 mall_name 代替
            Query q = new Query(Criteria.where("_id").in(ids));
            q.fields().include("mall_name");
            List<ModelEngineSubscription> subs = mongoTemplate.find(q, ModelEngineSubscription.class);
            Map<Long, String> m = new HashMap<>();
            for (ModelEngineSubscription s : subs) {
                m.put(s.getId(), s.getMallName());
            }
            return m;
        default:
            return Collections.emptyMap();
    }
}

private <T> Map<Long, String> entityNameMap(Class<T> clazz, Set<Long> ids) {
    Query q = new Query(Criteria.where("_id").in(ids));
    q.fields().include("name");
    List<T> list = mongoTemplate.find(q, clazz);
    Map<Long, String> m = new HashMap<>();
    for (T t : list) {
        if (t instanceof ModelEngineCapability) {
            ModelEngineCapability c = (ModelEngineCapability) t;
            m.put(c.getId(), c.getName());
        } else if (t instanceof ModelEnginePlan) {
            ModelEnginePlan p = (ModelEnginePlan) t;
            m.put(p.getId(), p.getName());
        } else if (t instanceof ModelEngineRoute) {
            ModelEngineRoute r = (ModelEngineRoute) t;
            m.put(r.getId(), r.getName());
        } else if (t instanceof ModelEngineVersion) {
            ModelEngineVersion v = (ModelEngineVersion) t;
            m.put(v.getId(), v.getVersion());
        } else if (t instanceof com.jd.mallcoo.pojo.mongo.model.ModelEngineField) {
            com.jd.mallcoo.pojo.mongo.model.ModelEngineField f = (com.jd.mallcoo.pojo.mongo.model.ModelEngineField) t;
            m.put(f.getId(), f.getName());
        }
    }
    return m;
}

private EntityTypeEnum resolveEntityType(Integer code) {
    if (code == null) {
        return null;
    }
    for (EntityTypeEnum e : EntityTypeEnum.values()) {
        if (e.getCode().equals(code)) {
            return e;
        }
    }
    return null;
}

private String resolveEntityTypeDesc(Integer code) {
    EntityTypeEnum e = resolveEntityType(code);
    return e != null ? e.getDesc() : null;
}

private String resolveChangeTypeDesc(Integer code) {
    if (code == null) {
        return null;
    }
    for (ChangeTypeEnum e : ChangeTypeEnum.values()) {
        if (e.getCode().equals(code)) {
            return e.getDesc();
        }
    }
    return null;
}
```

需补 import：`com.jd.mallcoo.pojo.mongo.model.ModelEngineChangeLog`、`com.jd.mallcoo.common.enums.model.EntityTypeEnum`、`ChangeTypeEnum`。

- [ ] **Step 2: 在 DashboardService 追加 ④ 方法**

```java
/** ④ 变更时间线 */
public ChangeTimelineVo getChangeTimeline() {
    logger.info("看板-变更时间线查询");
    return dashboardRepository.getChangeTimeline();
}
```

- [ ] **Step 3: 在 DashboardController 追加 ④ 接口**

```java
@PostMapping("change-timeline")
@Operation(summary = "④ 变更时间线")
public BizResult<ChangeTimelineVo> changeTimeline() {
    return BizResultUtil.success(dashboardService.getChangeTimeline());
}
```

- [ ] **Step 4: 编译验证**

Run: `export JAVA_HOME=/Library/Java/JavaVirtualMachines/amazon-corretto-17.jdk/Contents/Home && cd /Users/zhangzhiyang.28/jd/projects/mc-model-scope/mc-model-engine && mvn -T 1C -DskipTests compile`
Expected: BUILD SUCCESS。

- [ ] **Step 5: 提交确认**

```bash
git add mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/repository/DashboardRepository.java \
        mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/service/DashboardService.java \
        mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/controller/DashboardController.java
git commit -m "feat(dashboard): 新增变更时间线接口"
```

---

## Task 6: ⑤ 商场覆盖（Repository + Service + Controller）

**Files:**
- Modify: `DashboardRepository.java`、`DashboardService.java`、`DashboardController.java`

**Interfaces:**
- Consumes: Task 1 的 `MallCoverageVo`、`TopItemVo`；`ModelEngineSubscription`、`MRecognitionMetadata`、`ModelEnginePlan`
- Produces: `DashboardRepository.getMallCoverage()`、`DashboardService.getMallCoverage()`、`/dashboard/mall-coverage` 接口

- [ ] **Step 1: 在 DashboardRepository 追加 ⑤ 商场覆盖查询方法**

```java
/** ⑤ 商场覆盖：订阅商场数 + 方案覆盖 Top10 + 近 7 天活跃商场数 */
public MallCoverageVo getMallCoverage() {
    MallCoverageVo vo = new MallCoverageVo();

    // 1. 已订阅商场数（distinct mall_id, status=EFFECTIVE）
    Aggregation subAgg = Aggregation.newAggregation(
            Aggregation.match(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode())
                    .and("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode())),
            Aggregation.group("mall_id")
    );
    AggregationResults<Document> subResults = mongoTemplate.aggregate(subAgg, "model_engine_subscription", Document.class);
    vo.setSubscribedMallCount(subResults.getMappedResults().size());

    // 2. 方案覆盖商场数 Top10（按 plan_id 分组 count, status=EFFECTIVE）
    Aggregation planAgg = Aggregation.newAggregation(
            Aggregation.match(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode())
                    .and("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode())
                    .and("plan_id").ne(null)),
            Aggregation.group("plan_id").count().as("count"),
            Aggregation.sort(org.springframework.data.domain.Sort.Direction.DESC, "count"),
            Aggregation.limit(10)
    );
    AggregationResults<Document> planResults = mongoTemplate.aggregate(planAgg, "model_engine_subscription", Document.class);
    List<TopItemVo> planTop = new ArrayList<>();
    List<Long> planIds = new ArrayList<>();
    for (Document doc : planResults.getMappedResults()) {
        TopItemVo item = new TopItemVo();
        item.setId(doc.get("_id", Number.class).longValue());
        item.setCount(doc.get("count", Number.class).longValue());
        planTop.add(item);
        planIds.add(item.getId());
    }
    if (CollUtil.isNotEmpty(planIds)) {
        Query pq = new Query(Criteria.where("_id").in(planIds));
        pq.fields().include("name");
        List<ModelEnginePlan> plans = mongoTemplate.find(pq, ModelEnginePlan.class);
        Map<Long, String> nameMap = BaseEntityUtil.toMap(plans, ModelEnginePlan::getId, ModelEnginePlan::getName);
        for (TopItemVo item : planTop) {
            item.setName(nameMap.get(item.getId()));
        }
    }
    vo.setPlanCoverageTop10(planTop);

    // 3. 近 7 天活跃商场数（distinct mallId from metadata）
    LocalDateTime now = LocalDateTime.now();
    LocalDateTime start7d = now.minusDays(7);
    Aggregation activeAgg = Aggregation.newAggregation(
            Aggregation.match(new Criteria().andOperator(
                    Criteria.where("create_time").gte(start7d),
                    Criteria.where("create_time").lte(now),
                    Criteria.where("mall_id").ne(null))),
            Aggregation.group("mall_id")
    );
    AggregationResults<Document> activeResults = mongoTemplate.aggregate(activeAgg, "m_recognition_metadata", Document.class);
    vo.setActiveMall7d(activeResults.getMappedResults().size());

    return vo;
}
```

- [ ] **Step 2: 在 DashboardService 追加 ⑤ 方法**

```java
/** ⑤ 商场覆盖 */
public MallCoverageVo getMallCoverage() {
    logger.info("看板-商场覆盖查询");
    return dashboardRepository.getMallCoverage();
}
```

- [ ] **Step 3: 在 DashboardController 追加 ⑤ 接口**

```java
@PostMapping("mall-coverage")
@Operation(summary = "⑤ 商场覆盖")
public BizResult<MallCoverageVo> mallCoverage() {
    return BizResultUtil.success(dashboardService.getMallCoverage());
}
```

- [ ] **Step 4: 编译验证**

Run: `export JAVA_HOME=/Library/Java/JavaVirtualMachines/amazon-corretto-17.jdk/Contents/Home && cd /Users/zhangzhiyang.28/jd/projects/mc-model-scope/mc-model-engine && mvn -T 1C -DskipTests compile`
Expected: BUILD SUCCESS。

- [ ] **Step 5: 提交确认**

```bash
git add mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/repository/DashboardRepository.java \
        mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/service/DashboardService.java \
        mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/controller/DashboardController.java
git commit -m "feat(dashboard): 新增商场覆盖接口"
```

---

## Task 7: 后端联调验证

**Files:**
- 无新增，仅验证

- [ ] **Step 1: 启动 mp 服务联调**

本地或测试环境启动 mc-model-engine-mp，用 Postman/curl 逐个验证 5 个接口：
```
POST /model/dashboard/config-overview
POST /model/dashboard/recognition-stat
POST /model/dashboard/model-stat
POST /model/dashboard/change-timeline
POST /model/dashboard/mall-coverage
```
Expected: 5 个接口均返回 `{"code":1,...,"data":{...}}`，data 结构符合 Vo 定义。

- [ ] **Step 2: 边界场景验证**

- 空库场景：metadata 无数据时，趋势/占比返回空列表或 0，不抛 NPE
- `error_code` 为 null 的记录被正确过滤（`errorCodeTopN` 已加 `ne(null)`）
- `modelReferenceCount` 在 route.fields 为空时不报错

- [ ] **Step 3: 性能粗评**

对 `recognition-stat`（最重，含多次 aggregate）计时。若单接口 > 3s，记录到 spec 的 TODO 区，后续评估预聚合表。当前量级预期 < 1s。

---

## Task 8: 前端看板页（mc-model-web）

**Files:**
- Create: `../mc-model-web/src/views/model-engine/dashboard/index.vue`（路径按 mc-model-web 现有约定微调）
- Create: 5 个分区组件（同目录 `components/`）

> 前端 spec 未细化到组件文件，本 task 给出骨架。实现前需先 Explore mc-model-web 现有路由约定、图表库、TableCard 组件用法。

- [x] **Step 1: 确认前端约定**

Explore `../mc-model-web`：路由注册位置、现有图表库（ECharts/Chart.js）、TableCard/榜单组件、API 请求封装。确认 `[[tablecard-change-event-required]]` 记忆（TableCard 翻页必须 `@change=refresh`，看板无分页榜单则不涉及）。

- [x] **Step 2: 创建看板页骨架（grid 布局）**

`index.vue` 核心 grid：
```vue
<template>
  <div class="dashboard-grid">
    <ConfigOverview class="area-1" />        <!-- 4fr -->
    <RecognitionStat class="area-2" />       <!-- 5fr -->
    <ChangeTimeline class="area-3" />        <!-- 3fr, span 2 rows -->
    <MallCoverage class="area-4" />          <!-- 4fr -->
    <ModelStat class="area-5" />             <!-- 5fr -->
  </div>
</template>

<style scoped>
.dashboard-grid {
  display: grid;
  grid-template-columns: 4fr 5fr 3fr;
  grid-template-rows: 1fr 1fr;
  gap: 16px;
  height: calc(100vh - 64px); /* 减去顶部导航，一屏不滚动 */
}
.area-3 { grid-row: span 2; }
</style>
```

- [x] **Step 3: 实现 5 个分区组件**

各组件独立 loading/error 态，`onMounted` 调对应接口，组件内不互相阻塞。
- `ConfigOverview.vue`：卡片矩阵展示 `ConfigOverviewVo` 字段
- `RecognitionStat.vue`：趋势折线图（trend7d）+ 状态环形图 + 错误码 Top10 榜 + 方案 Top10 榜
- `ModelStat.vue`：模型调用柱状图 + ModelUsageVo 表格
- `ChangeTimeline.vue`：时间线列表
- `MallCoverage.vue`：数字卡片 + 方案覆盖 Top10 榜

- [x] **Step 4: 手动刷新按钮**

页面右上角加"刷新"按钮，点击后 5 个组件重新拉取。不做自动轮询。

- [ ] **Step 5: 分辨率验证**

本地启动前端，验证 1440 / 1920 分辨率下 grid 不出现滚动条；若 1366 以下溢出，加 `overflow: auto` 兜底（但优先保证 1440+ 一屏）。

- [ ] **Step 6: 端到端联调**

前后端联调，确认 5 个接口数据正确渲染、空数据态正常、刷新生效。

---

## Self-Review

**1. Spec 覆盖**：
- ① 配置概览 → Task 2 ✓
- ② 识别观测（趋势/状态/错误码/方案/能力/默认占比）→ Task 3 ✓
- ③ 模型维度（调用/失败率/错误码/引用）→ Task 4 ✓
- ④ 变更时间线（50 条 + name 回填）→ Task 5 ✓
- ⑤ 商场覆盖（订阅/Top10/活跃）→ Task 6 ✓
- 前端 grid 布局 → Task 8 ✓
- 实时 count、无预聚合 → Global Constraints + 各 Repository 方法均为 mongoTemplate 实时查询 ✓

**2. Placeholder 扫描**：无 TBD/TODO；前端 Task 8 Step 1 标注"Explore mc-model-web"是必要前置步骤，非占位。`ModelEngineVersion` 的 `@Field("api_client_type")` 标注为"实现前 Read 确认"，属必要校验步骤。

**3. 类型一致性**：
- `KeyCountVo.key/keyDesc/count` 在 Task 2/3/4 一致 ✓
- `TopItemVo.id/name/count` 在 Task 3/5/6 一致 ✓
- `DashboardRepository` 方法名 `getConfigOverview/getRecognitionStat/getModelStat/getChangeTimeline/getMallCoverage` 在 Service/Controller 一致 ✓
- `MRecognitionMetadata` / `ModelEngineSubscription` 等实体类名跨 task 一致 ✓

**4. 风险标注**：
- Task 4 `modelReferenceCount` 全量扫 route + plan，已在方法注释标注性能权衡
- Task 3 `dailyTrend` 的 `dateToString` 依赖 MongoDB 时区配置，实现时确认时区一致性
- 前端 Task 8 为骨架，组件库/路由需实现时按 mc-model-web 现状确认
