# 识别元数据查询页面 — 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在 mp 管理后台新增两个元数据查询接口（分页列表 + 字段明细），并在 mc-model-web 前端新增"识别记录"列表页与字段明细抽屉。

**Architecture:** mp 模块按扁平结构自建 Repository（继承 mp `BaseRepository`），Controller → Service → Repository 三层，复用现有 `BasePageRequest` 分页基类和 `useModelPage` 前端分页 composable。

**Tech Stack:** Spring Boot + MongoDB + MapStruct（后端）；Vue 3 + Element Plus + TypeScript（前端）

**Spec:** `docs/superpowers/specs/2026-08-06-metadata-query-design.md`

## Global Constraints

- 前端项目位于 `../mc-model-web`，与本仓库同级
- mp 模块包结构：`com.jd.mallcoo.mp.controller/service/repository/contract/objmapping/`
- Service 层返回原始领域对象，失败抛 `BizException`；Controller 只用 `BizResultUtil.success()` 包裹
- 查询必须加 `biz_status = BizStatusEnum.NORMAL.getCode()` 过滤
- **offset 分页**（`pageIndex/pageSize` + `skip/limit`，`_id` 降序）；先 `super.count(query)` 拿真实 totalCount，`totalCount > 0` 才 `skip/limit` 查当前页——**新增接口不引入 lastId 游标逻辑**（`BasePageRequest` 保留 `lastId` 字段但不使用）
- 所有操作禁止 git 自动提交，提交前需开发者确认

---

## 文件结构

```
mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/
├── contract/
│   ├── MetadataPageListRequest.java          ← 新建：分页查询请求
│   └── vo/
│       ├── MetadataVo.java                     ← 新建：列表响应
│       └── MetadataFieldVo.java               ← 新建：字段明细响应
├── repository/
│   ├── MetadataRepository.java                 ← 新建：主表只读查询
│   └── MetadataFieldRepository.java           ← 新建：字段表只读查询
├── service/
│   └── MetadataService.java                   ← 新建：业务编排
├── controller/
│   └── MetadataController.java                ← 新建：接口入口
└── objmapping/
    └── MetadataMapping.java                   ← 新建：Entity → Vo 映射

mc-model-web/src/
├── apis/model/
│   └── metadata.ts                           ← 新建：前端 API 调用
├── apis/model/types.ts                       ← 修改：追加识别状态枚举
└── views/model/metadata/
    └── index.vue                             ← 新建：列表页 + 字段明细抽屉
```

---

### Task 1: Request DTO — `MetadataPageListRequest`

**Files:**
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/MetadataPageListRequest.java`

**Interfaces:**
- Produces: `MetadataPageListRequest` — 继承 `BasePageRequest`（含 `lastId`, `prePageIndex`, `pageIndex`, `pageSize`），新增 8 个过滤字段

- [ ] **Step 1: 编写 MetadataPageListRequest**

```java
package com.jd.mallcoo.mp.contract;

import com.jd.mallcoo.mp.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 识别元数据分页查询请求
 *
 * @author mallcoo
 */
public class MetadataPageListRequest extends BasePageRequest {

    /** 订单号（精确匹配） */
    @Schema(description = "订单号")
    private String orderNo;

    /** 商场ID */
    @Schema(description = "商场ID")
    private Long mallId;

    /** 识别状态：1-成功 2-失败 3-部分失败 */
    @Schema(description = "识别状态：1-成功 2-失败 3-部分失败")
    private Integer status;

    /** 方案ID */
    @Schema(description = "方案ID")
    private Long planId;

    /** 路由ID（有值时触发两步查询） */
    @Schema(description = "路由ID")
    private Long routeId;

    /** 创建时间起始（yyyy-MM-dd HH:mm:ss） */
    @Schema(description = "创建时间起始")
    private String startTime;

    /** 创建时间截止（yyyy-MM-dd HH:mm:ss） */
    @Schema(description = "创建时间截止")
    private String endTime;

    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }

    public Long getMallId() { return mallId; }
    public void setMallId(Long mallId) { this.mallId = mallId; }

    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }

    public Long getPlanId() { return planId; }
    public void setPlanId(Long planId) { this.planId = planId; }

    public Long getRouteId() { return routeId; }
    public void setRouteId(Long routeId) { this.routeId = routeId; }

    public String getStartTime() { return startTime; }
    public void setStartTime(String startTime) { this.startTime = startTime; }

    public String getEndTime() { return endTime; }
    public void setEndTime(String endTime) { this.endTime = endTime; }
}
```

- [ ] **Step 2: 编译验证**

```bash
cd mc-model-engine-mp && mvn -T 1C -DskipTests compile
```
预期：BUILD SUCCESS（仅编译 mp 模块）

---

### Task 2: Vo — `MetadataVo` + `MetadataFieldVo`

**Files:**
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/MetadataVo.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/vo/MetadataFieldVo.java`

**Interfaces:**
- Produces: `MetadataVo`（独立类，不继承 BaseDTO，避免审计字段 @NotNull 约束冲突）; `MetadataFieldVo`（独立类）

- [ ] **Step 1: 编写 MetadataVo**

```java
package com.jd.mallcoo.mp.contract.vo;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 识别元数据列表响应
 *
 * @author mallcoo
 */
public class MetadataVo {

    /** 主键 */
    @Schema(description = "ID")
    private Long id;

    /** 订单号 */
    @Schema(description = "订单号")
    private String orderNo;

    /** 商场ID */
    @Schema(description = "商场ID")
    private Long mallId;

    /** 来源类型：1-photobonus 2-评估 */
    @Schema(description = "来源类型：1-photobonus 2-评估")
    private Integer sourceType;

    /** 原始图片地址 */
    @Schema(description = "原始图片地址")
    private String imageUrl;

    /** 方案ID快照 */
    @Schema(description = "方案ID快照")
    private Long planId;

    /** 方案版本快照 */
    @Schema(description = "方案版本快照")
    private String planVersion;

    /** 能力域快照JSON */
    @Schema(description = "能力域快照JSON")
    private String capabilitySnapshots;

    /** 识别状态：1-成功 2-失败 3-部分失败 */
    @Schema(description = "识别状态：1-成功 2-失败 3-部分失败")
    private Integer status;

    /** 错误码（成功时为null） */
    @Schema(description = "错误码")
    private String errorCode;

    /** 创建时间 */
    @Schema(description = "创建时间")
    private String createTime;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }

    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }

    public Long getMallId() { return mallId; }
    public void setMallId(Long mallId) { this.mallId = mallId; }

    public Integer getSourceType() { return sourceType; }
    public void setSourceType(Integer sourceType) { this.sourceType = sourceType; }

    public String getImageUrl() { return imageUrl; }
    public void setImageUrl(String imageUrl) { this.imageUrl = imageUrl; }

    public Long getPlanId() { return planId; }
    public void setPlanId(Long planId) { this.planId = planId; }

    public String getPlanVersion() { return planVersion; }
    public void setPlanVersion(String planVersion) { this.planVersion = planVersion; }

    public String getCapabilitySnapshots() { return capabilitySnapshots; }
    public void setCapabilitySnapshots(String capabilitySnapshots) { this.capabilitySnapshots = capabilitySnapshots; }

    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }

    public String getErrorCode() { return errorCode; }
    public void setErrorCode(String errorCode) { this.errorCode = errorCode; }

    public String getCreateTime() { return createTime; }
    public void setCreateTime(String createTime) { this.createTime = createTime; }
}
```

- [ ] **Step 2: 编写 MetadataFieldVo**

```java
package com.jd.mallcoo.mp.contract.vo;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 识别元数据字段明细响应
 *
 * @author mallcoo
 */
public class MetadataFieldVo {

    /** 主键 */
    @Schema(description = "ID")
    private Long id;

    /** 关联主表ID */
    @Schema(description = "关联主表ID")
    private Long metadataId;

    /** 订单号（冗余） */
    @Schema(description = "订单号")
    private String orderNo;

    /** 方案ID快照 */
    @Schema(description = "方案ID快照")
    private Long planId;

    /** 路由ID */
    @Schema(description = "路由ID")
    private Long routeId;

    /** 版本ID */
    @Schema(description = "版本ID")
    private Long modelVersionId;

    /** 字段编码 */
    @Schema(description = "字段编码")
    private Integer fieldCode;

    /** 识别结果值 */
    @Schema(description = "识别结果值")
    private String value;

    /** 字段识别状态 */
    @Schema(description = "字段识别状态")
    private Integer status;

    /** 字段错误码 */
    @Schema(description = "字段错误码")
    private String errorCode;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }

    public Long getMetadataId() { return metadataId; }
    public void setMetadataId(Long metadataId) { this.metadataId = metadataId; }

    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }

    public Long getPlanId() { return planId; }
    public void setPlanId(Long planId) { this.planId = planId; }

    public Long getRouteId() { return routeId; }
    public void setRouteId(Long routeId) { this.routeId = routeId; }

    public Long getModelVersionId() { return modelVersionId; }
    public void setModelVersionId(Long modelVersionId) { this.modelVersionId = modelVersionId; }

    public Integer getFieldCode() { return fieldCode; }
    public void setFieldCode(Integer fieldCode) { this.fieldCode = fieldCode; }

    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }

    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }

    public String getErrorCode() { return errorCode; }
    public void setErrorCode(String errorCode) { this.errorCode = errorCode; }
}
```

- [ ] **Step 3: 编译验证**

```bash
cd mc-model-engine-mp && mvn -T 1C -DskipTests compile
```
预期：BUILD SUCCESS

---

### Task 3: Repository — `MetadataRepository` + `MetadataFieldRepository`

**Files:**
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/repository/MetadataRepository.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/repository/MetadataFieldRepository.java`

**Interfaces:**
- Consumes: `MetadataPageListRequest`（来自 Task 1）
- Produces: `getPageList(MetadataPageListRequest, List<Long>): Pager<MRecognitionMetadata>` — 主表 offset 分页（skip/limit + 真实 count）；`getByMetadataId(Long): List<MRecognitionMetadataField>` — 字段表按 metadataId 查询；`getMetadataIdsByRouteId(Long): List<Long>` — routeId 反查 metadataId 集合

- [ ] **Step 1: 编写 MetadataRepository**

```java
package com.jd.mallcoo.mp.repository;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.mp.contract.MetadataPageListRequest;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadata;
import com.jd.mallcoo.mp.repository.base.BaseRepository;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

/**
 * 识别元数据主表 Repository（mp 模块只读查询）
 *
 * @author mallcoo
 */
@Repository
public class MetadataRepository extends BaseRepository<MRecognitionMetadata, Long> {

    private static final DateTimeFormatter FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    /**
     * 分页查询识别元数据列表（offset 分页，_id 降序；先 count 后查数据）
     *
     * @param request        分页查询请求
     * @param metadataIdSet  routeId 反查的 metadataId 集合（可为 null，null 时跳过该过滤）
     */
    public Pager<MRecognitionMetadata> getPageList(MetadataPageListRequest request, List<Long> metadataIdSet) {
        Query query = buildPageQuery(request, metadataIdSet);
        long totalCount = super.count(query);
        Pager<MRecognitionMetadata> pager = new Pager<>(request.getPageIndex(), request.getPageSize());
        if (totalCount > 0) {
            query.with(Sort.by(Sort.Direction.DESC, "_id"));
            query.skip((long) (request.getPageIndex() - 1) * request.getPageSize());
            query.limit(request.getPageSize());
            pager.setData(super.getList(query));
            pager.setTotalCount(totalCount);
        }
        return pager;
    }

    /**
     * 构建查询条件（不含 sort/skip/limit，供 getPageList 与 count 共用）
     */
    private Query buildPageQuery(MetadataPageListRequest request, List<Long> metadataIdSet) {
        Query query = generateNormalQuery();
        if (request.getOrderNo() != null) {
            query.addCriteria(Criteria.where("order_no").is(request.getOrderNo()));
        }
        if (request.getMallId() != null) {
            query.addCriteria(Criteria.where("mall_id").is(request.getMallId()));
        }
        if (request.getStatus() != null) {
            query.addCriteria(Criteria.where("status").is(request.getStatus()));
        }
        if (request.getPlanId() != null) {
            query.addCriteria(Criteria.where("plan_id").is(request.getPlanId()));
        }
        if (request.getStartTime() != null && request.getEndTime() != null) {
            LocalDateTime start = LocalDateTime.parse(request.getStartTime(), FORMATTER);
            LocalDateTime end = LocalDateTime.parse(request.getEndTime(), FORMATTER);
            query.addCriteria(new Criteria().andOperator(
                    Criteria.where("create_time").gte(start),
                    Criteria.where("create_time").lte(end)
            ));
        }
        if (metadataIdSet != null && !metadataIdSet.isEmpty()) {
            query.addCriteria(Criteria.where("_id").in(metadataIdSet));
        }
        return query;
    }
}
```

- [ ] **Step 2: 编写 MetadataFieldRepository**

```java
package com.jd.mallcoo.mp.repository;

import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadataField;
import com.jd.mallcoo.mp.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 识别元数据字段表 Repository（mp 模块只读查询）
 *
 * @author mallcoo
 */
@Repository
public class MetadataFieldRepository extends BaseRepository<MRecognitionMetadataField, Long> {

    /**
     * 按主表 ID 查询字段明细列表
     */
    public List<MRecognitionMetadataField> getByMetadataId(Long metadataId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("metadata_id").is(metadataId));
        return super.getList(query);
    }

    /**
     * 按路由 ID 查询去重后的 metadata_id 集合（用于 routeId 两步查询）
     */
    public List<Long> getMetadataIdsByRouteId(Long routeId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("route_id").is(routeId));
        List<MRecognitionMetadataField> fields = super.getList(query);
        return fields.stream()
                .map(MRecognitionMetadataField::getMetadataId)
                .distinct()
                .collect(Collectors.toList());
    }
}
```

- [ ] **Step 3: 编译验证**

```bash
cd mc-model-engine-mp && mvn -T 1C -DskipTests compile
```
预期：BUILD SUCCESS

---

### Task 4: MapStruct — `MetadataMapping`

**Files:**
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/objmapping/MetadataMapping.java`

**Interfaces:**
- Consumes: `MRecognitionMetadata`（实体）, `MRecognitionMetadataField`（实体）, `MetadataVo`, `MetadataFieldVo`（来自 Task 2）
- Produces: `toVo(MRecognitionMetadata): MetadataVo`, `toVoList(List<MRecognitionMetadata>): List<MetadataVo>`, `toFieldVo(MRecognitionMetadataField): MetadataFieldVo`, `toFieldVoList(List<MRecognitionMetadataField>): List<MetadataFieldVo>`

- [ ] **Step 1: 编写 MetadataMapping**

```java
package com.jd.mallcoo.mp.objmapping;

import com.jd.mallcoo.mp.contract.vo.MetadataFieldVo;
import com.jd.mallcoo.mp.contract.vo.MetadataVo;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadata;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadataField;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * 识别元数据 MapStruct 映射
 *
 * @author mallcoo
 */
@Mapper
public interface MetadataMapping {

    MetadataMapping INSTANCE = Mappers.getMapper(MetadataMapping.class);

    MetadataVo toVo(MRecognitionMetadata entity);

    List<MetadataVo> toVoList(List<MRecognitionMetadata> entities);

    MetadataFieldVo toFieldVo(MRecognitionMetadataField entity);

    List<MetadataFieldVo> toFieldVoList(List<MRecognitionMetadataField> entities);
}
```

> **注意**：`MRecognitionMetadata` 的 `createTime` 是 `LocalDateTime`，`MetadataVo` 的 `createTime` 是 `String`。MapStruct 会自动调用 `LocalDateTime.toString()` 转换，无需额外配置。

- [ ] **Step 2: 编译验证**

```bash
cd mc-model-engine-mp && mvn -T 1C -DskipTests compile
```
预期：BUILD SUCCESS

---

### Task 5: Service — `MetadataService`

**Files:**
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/service/MetadataService.java`

**Interfaces:**
- Consumes: `MetadataPageListRequest`（Task 1）, `MetadataRepository.getPageList`（Task 3）, `MetadataFieldRepository.getMetadataIdsByRouteId`（Task 3）, `MetadataFieldRepository.getByMetadataId`（Task 3）, `MetadataMapping`（Task 4）
- Produces: `getPageList(MetadataPageListRequest): Pager<MetadataVo>` — 分页列表（含 routeId 两步查询）；`getFieldDetail(Long metadataId): List<MetadataFieldVo>` — 字段明细

- [ ] **Step 1: 编写 MetadataService**

```java
package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.mp.contract.MetadataPageListRequest;
import com.jd.mallcoo.mp.contract.vo.MetadataFieldVo;
import com.jd.mallcoo.mp.contract.vo.MetadataVo;
import com.jd.mallcoo.mp.objmapping.MetadataMapping;
import com.jd.mallcoo.mp.repository.MetadataFieldRepository;
import com.jd.mallcoo.mp.repository.MetadataRepository;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadata;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadataField;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.Collections;
import java.util.List;

/**
 * 识别元数据查询服务
 *
 * @author mallcoo
 */
@Service
public class MetadataService {

    private static final Logger logger = LoggerFactory.getLogger(MetadataService.class);

    @Autowired
    private MetadataRepository metadataRepository;
    @Autowired
    private MetadataFieldRepository metadataFieldRepository;

    /**
     * 分页查询识别元数据列表
     */
    public Pager<MetadataVo> getPageList(MetadataPageListRequest request) {
        // 1. routeId 两步查询：先从字段表反查 metadataId 集合
        List<Long> metadataIdSet = null;
        if (request.getRouteId() != null) {
            metadataIdSet = metadataFieldRepository.getMetadataIdsByRouteId(request.getRouteId());
            if (metadataIdSet.isEmpty()) {
                Pager<MetadataVo> emptyPager = new Pager<>(request.getPageIndex(), request.getPageSize());
                return emptyPager;
            }
        }
        // 2. 主表分页查询
        Pager<MRecognitionMetadata> entityPager = metadataRepository.getPageList(request, metadataIdSet);
        Pager<MetadataVo> voPager = new Pager<>(request.getPageIndex(), request.getPageSize());
        if (entityPager.getTotalCount() > 0) {
            List<MetadataVo> voList = MetadataMapping.INSTANCE.toVoList(entityPager.getData());
            voPager.setData(voList);
            voPager.setTotalCount(entityPager.getTotalCount());
        }
        return voPager;
    }

    /**
     * 查询字段明细列表
     */
    public List<MetadataFieldVo> getFieldDetail(Long metadataId) {
        if (metadataId == null) {
            throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST.getCode(), "metadataId 不能为空");
        }
        List<MRecognitionMetadataField> fields = metadataFieldRepository.getByMetadataId(metadataId);
        return MetadataMapping.INSTANCE.toFieldVoList(fields);
    }
}
```

- [ ] **Step 2: 编译验证**

```bash
cd mc-model-engine-mp && mvn -T 1C -DskipTests compile
```
预期：BUILD SUCCESS

---

### Task 6: Request DTO + Controller — `MetadataFieldDetailRequest` + `MetadataController`

**Files:**
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/contract/MetadataFieldDetailRequest.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/controller/MetadataController.java`

**Interfaces:**
- Consumes: `MetadataService.getPageList` / `MetadataService.getFieldDetail`（Task 5）
- Produces: `MetadataFieldDetailRequest`（含 `metadataId` 字段）；`POST /model/metadata/pageList` → `BizResult<Pager<MetadataVo>>`; `POST /model/metadata/fieldDetail` → `BizResult<List<MetadataFieldVo>>`

- [ ] **Step 1: 编写 MetadataFieldDetailRequest**

> **为什么用包装类**：前端 `modelPost` 统一以 JSON body 传参（`{ "metadataId": 123 }`）。Spring `@RequestBody Long metadataId` 无法解析 JSON 对象的字段，必须用包装类接收。

```java
package com.jd.mallcoo.mp.contract;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;

/**
 * 识别元数据字段明细查询请求
 *
 * @author mallcoo
 */
public class MetadataFieldDetailRequest {

    /** 主表ID */
    @NotNull(message = "metadataId 不能为空")
    @Schema(description = "主表ID", required = true)
    private Long metadataId;

    public Long getMetadataId() { return metadataId; }
    public void setMetadataId(Long metadataId) { this.metadataId = metadataId; }
}
```

- [ ] **Step 2: 编写 MetadataController**

```java
package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.mp.contract.MetadataFieldDetailRequest;
import com.jd.mallcoo.mp.contract.MetadataPageListRequest;
import com.jd.mallcoo.mp.contract.vo.MetadataFieldVo;
import com.jd.mallcoo.mp.contract.vo.MetadataVo;
import com.jd.mallcoo.mp.service.MetadataService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.utils.PermissionConstant;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 识别元数据管理
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("model/metadata")
@Tag(name = "识别元数据管理")
public class MetadataController {

    @Autowired
    private MetadataService metadataService;

    @PostMapping("pageList")
    @Operation(summary = "分页查询识别元数据列表")
    @CheckPermission(PermissionConstant.MODEL_METADATA_LIST)
    public BizResult<Pager<MetadataVo>> pageList(@RequestBody MetadataPageListRequest request) {
        return BizResultUtil.success(metadataService.getPageList(request));
    }

    @PostMapping("fieldDetail")
    @Operation(summary = "查询识别元数据字段明细")
    @CheckPermission(PermissionConstant.MODEL_METADATA_LIST)
    public BizResult<List<MetadataFieldVo>> fieldDetail(@RequestBody @Validated MetadataFieldDetailRequest request) {
        return BizResultUtil.success(metadataService.getFieldDetail(request.getMetadataId()));
    }
}
```

- [ ] **Step 3: 编译验证**

```bash
cd mc-model-engine-mp && mvn -T 1C -DskipTests compile
```
预期：BUILD SUCCESS

---

### Task 7: 权限常量确认（无需改动）

**Files:** 无

`PermissionConstant.MODEL_METADATA_LIST = "MODEL_METADATA_LIST"` 已存在于 `mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/utils/PermissionConstant.java`（元数据查询注释块下）。Task 6 的 `@CheckPermission(PermissionConstant.MODEL_METADATA_LIST)` 直接引用即可，本任务无代码改动。

- [ ] **Step 1: 确认常量存在**

```bash
grep -n 'MODEL_METADATA_LIST' mc-model-engine-mp/src/main/java/com/jd/mallcoo/mp/utils/PermissionConstant.java
```
预期：输出 `public static final String MODEL_METADATA_LIST = "MODEL_METADATA_LIST";`

---

### Task 8: 前端 API — `metadata.ts` + types 枚举追加

**Files:**
- Create: `mc-model-web/src/apis/model/metadata.ts`
- Modify: `mc-model-web/src/apis/model/types.ts`

**Interfaces:**
- Produces: `metadataPageList`, `metadataFieldDetail` 两个 API 函数；`RECOGNITION_STATUS`, `recognitionStatusMap`, `recognitionStatusTagType` 枚举

- [ ] **Step 1: 在 types.ts 追加识别状态枚举**

在 `mc-model-web/src/apis/model/types.ts` 末尾追加：

```ts
/** 识别状态 */
export const RECOGNITION_STATUS = { SUCCESS: 1, FAILED: 2, PARTIAL: 3 } as const;
export const recognitionStatusMap: Record<number, string> = {
  1: '成功', 2: '失败', 3: '部分失败',
};
export const recognitionStatusTagType: Record<number, 'success' | 'danger' | 'warning'> = {
  1: 'success', 2: 'danger', 3: 'warning',
};
```

- [ ] **Step 2: 编写 metadata.ts**

```ts
/*
 * 识别元数据查询 API
 */
import { modelPost } from './index';
import type { PageReq, Pager } from './types';

export interface MetadataPageReq extends PageReq {
  orderNo?: string;
  mallId?: number;
  status?: number;
  planId?: number;
  routeId?: number;
  startTime?: string;
  endTime?: string;
}

export interface MetadataVo {
  id: number;
  orderNo: string;
  mallId: number;
  sourceType: number;
  imageUrl: string;
  planId: number;
  planVersion: string;
  capabilitySnapshots: string;
  status: number;
  errorCode?: string;
  createTime: string;
}

export interface MetadataFieldVo {
  id: number;
  metadataId: number;
  orderNo: string;
  planId: number;
  routeId: number;
  modelVersionId: number;
  fieldCode: number;
  value?: string;
  status: number;
  errorCode?: string;
}

export const metadataPageList = (req: MetadataPageReq): Promise<Pager<MetadataVo>> =>
  modelPost<Pager<MetadataVo>>('/model/metadata/pageList', req);

export const metadataFieldDetail = (metadataId: number): Promise<MetadataFieldVo[]> =>
  modelPost<MetadataFieldVo[]>('/model/metadata/fieldDetail', { metadataId });
```

- [ ] **Step 3: 验证 TypeScript 编译**

```bash
cd mc-model-web && npx tsc --noEmit
```
预期：无类型错误

---

### Task 9: 前端页面 — `views/model/metadata/index.vue`

**Files:**
- Create: `mc-model-web/src/views/model/metadata/index.vue`

**Interfaces:**
- Consumes: `metadataPageList`, `metadataFieldDetail`（Task 8）; `recognitionStatusMap`, `recognitionStatusTagType`（Task 8）; `useModelPage`（现有 composable）; `planPageList`, `routePageList`（现有 API，用于下拉选项加载）

- [ ] **Step 1: 编写 index.vue 模板**

```vue
<template>
  <div class="model-metadata-page">
    <FilterBar
      :model="filterForm"
      :query-loading="loading"
      :active-filter-count="activeFilterCount"
      @query="handleQuery"
      @reset="handleReset"
    >
      <el-form-item label="订单号" prop="orderNo">
        <el-input v-model="filterForm.orderNo" placeholder="输入订单号" clearable />
      </el-form-item>
      <el-form-item label="商场ID" prop="mallId">
        <el-input v-model.number="filterForm.mallId" placeholder="输入商场ID" clearable />
      </el-form-item>
      <el-form-item label="方案" prop="planId">
        <el-select v-model="filterForm.planId" placeholder="全部" clearable filterable>
          <el-option v-for="p in planOptions" :key="p.value" :label="p.label" :value="p.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="路由模板" prop="routeId">
        <el-select v-model="filterForm.routeId" placeholder="全部" clearable filterable>
          <el-option v-for="r in routeOptions" :key="r.value" :label="r.label" :value="r.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="识别状态" prop="status">
        <el-select v-model="filterForm.status" placeholder="全部" clearable>
          <el-option v-for="[k, v] in statusEntries" :key="k" :label="v" :value="Number(k)" />
        </el-select>
      </el-form-item>
      <el-form-item label="创建时间" prop="dateRange" class="is-date-span2">
        <el-date-picker
          v-model="dateRange"
          type="daterange"
          range-separator="至"
          start-placeholder="开始日期"
          end-placeholder="结束日期"
          unlink-panels
          value-format="YYYY-MM-DD HH:mm:ss"
        />
      </el-form-item>
    </FilterBar>

    <TableCard
      title="识别记录"
      storage-key="model-metadata"
      :columns="columns"
      :data="data"
      :loading="loading"
      :page="page.pageIndex"
      :size="page.pageSize"
      :total="total"
      fill-height
      show-refresh
      @update:page="onPageChange"
      @update:size="onSizeChange"
      @refresh="refresh"
    >
      <template #default="{ isColVisible }">
        <el-table-column v-if="isColVisible('id')" prop="id" label="ID" width="80" />
        <el-table-column v-if="isColVisible('orderNo')" prop="orderNo" label="订单号" min-width="160" show-overflow-tooltip />
        <el-table-column v-if="isColVisible('mallId')" prop="mallId" label="商场ID" width="100" />
        <el-table-column v-if="isColVisible('sourceType')" label="来源类型" width="100">
          <template #default="{ row }">{{ sourceTypeMap[(row as MetadataVo).sourceType] }}</template>
        </el-table-column>
        <el-table-column v-if="isColVisible('planId')" prop="planId" label="方案ID" width="100" />
        <el-table-column v-if="isColVisible('planVersion')" prop="planVersion" label="方案版本" width="120" />
        <el-table-column v-if="isColVisible('status')" label="识别状态" width="100">
          <template #default="{ row }">
            <el-tag
              :type="recognitionStatusTagType[(row as MetadataVo).status]"
              effect="light"
              size="small"
            >
              {{ recognitionStatusMap[(row as MetadataVo).status] }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column v-if="isColVisible('errorCode')" prop="errorCode" label="错误码" width="120" show-overflow-tooltip />
        <el-table-column v-if="isColVisible('createTime')" prop="createTime" label="创建时间" width="170" />
        <el-table-column label="操作" fixed="right" width="100" align="center">
          <template #default="{ row }">
            <el-button link type="primary" @click="handleDetail(row as MetadataVo)">查看明细</el-button>
          </template>
        </el-table-column>
      </template>
    </TableCard>

    <!-- 字段明细抽屉 -->
    <AppDrawer v-model:visible="drawerVisible" mode="detail" :title="drawerTitle" size="large">
      <el-table :data="fieldData" v-loading="fieldLoading" border stripe size="small">
        <el-table-column prop="routeId" label="路由ID" width="100" />
        <el-table-column prop="modelVersionId" label="版本ID" width="100" />
        <el-table-column prop="fieldCode" label="字段编码" width="100" />
        <el-table-column prop="value" label="识别值" min-width="150" show-overflow-tooltip />
        <el-table-column label="字段状态" width="100">
          <template #default="{ row }">
            <el-tag
              :type="recognitionStatusTagType[(row as MetadataFieldVo).status]"
              effect="light"
              size="small"
            >
              {{ recognitionStatusMap[(row as MetadataFieldVo).status] }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="errorCode" label="错误码" width="120" show-overflow-tooltip />
      </el-table>
    </AppDrawer>
  </div>
</template>
```

- [ ] **Step 2: 编写 script 部分**

```ts
<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue';
import TableCard from '@/components/TableCard.vue';
import FilterBar from '@/components/FilterBar.vue';
import AppDrawer from '@/components/AppDrawer.vue';
import { useModelPage, loadAll } from '@/apis/model';
import { metadataPageList, metadataFieldDetail, type MetadataVo, type MetadataFieldVo } from '@/apis/model/metadata';
import { planPageList } from '@/apis/model/plan';
import { routePageList } from '@/apis/model/route';
import { recognitionStatusMap, recognitionStatusTagType } from '@/apis/model/types';
import type { PlanVo, RouteVo } from '@/apis/model/types';

defineOptions({ name: 'ModelMetadataList' });
definePage({ name: 'ModelMetadataList', meta: { title: '识别记录' } });

// ---- 表格列定义 ----
const columns = [
  { key: 'id', label: 'ID' },
  { key: 'orderNo', label: '订单号' },
  { key: 'mallId', label: '商场ID' },
  { key: 'sourceType', label: '来源类型' },
  { key: 'planId', label: '方案ID' },
  { key: 'planVersion', label: '方案版本' },
  { key: 'status', label: '识别状态' },
  { key: 'errorCode', label: '错误码' },
  { key: 'createTime', label: '创建时间' },
  { key: 'action', label: '操作', locked: true },
];

// ---- 枚举映射 ----
const sourceTypeMap: Record<number, string> = { 1: 'photobonus', 2: '评估' };
const statusEntries = Object.entries(recognitionStatusMap);

// ---- 下拉选项（动态加载） ----
const planOptions = ref<{ value: number; label: string }[]>([]);
const routeOptions = ref<{ value: number; label: string }[]>([]);

onMounted(async () => {
  const [plans, routes] = await Promise.all([
    loadAll(planPageList),
    loadAll(routePageList),
  ]);
  planOptions.value = plans.map((p: PlanVo) => ({ value: p.id, label: `${p.id} · ${p.name}` }));
  routeOptions.value = routes.map((r: RouteVo) => ({ value: r.id, label: `${r.id} · ${r.name}` }));
  refresh();
});

// ---- 列表 ----
const { data, total, loading, page, fetchList, onPageChange, onSizeChange, resetCursor } = useModelPage<MetadataVo>();

const filterForm = reactive<{
  orderNo?: string;
  mallId?: number;
  status?: number;
  planId?: number;
  routeId?: number;
}>({
  orderNo: undefined,
  mallId: undefined,
  status: undefined,
  planId: undefined,
  routeId: undefined,
});

const dateRange = ref<[string, string] | null>(null);
const activeFilterCount = computed(() =>
  (filterForm.orderNo ? 1 : 0) +
  (filterForm.mallId != null ? 1 : 0) +
  (filterForm.status != null ? 1 : 0) +
  (filterForm.planId != null ? 1 : 0) +
  (filterForm.routeId != null ? 1 : 0) +
  (dateRange.value ? 1 : 0)
);

const refresh = () =>
  fetchList(metadataPageList, {
    ...filterForm,
    startTime: dateRange.value?.[0],
    endTime: dateRange.value?.[1],
  });

const handleQuery = () => { resetCursor(); refresh(); };
const handleReset = () => {
  filterForm.orderNo = undefined;
  filterForm.mallId = undefined;
  filterForm.status = undefined;
  filterForm.planId = undefined;
  filterForm.routeId = undefined;
  dateRange.value = null;
  resetCursor();
  refresh();
};

// ---- 字段明细抽屉 ----
const drawerVisible = ref(false);
const drawerTitle = ref('');
const fieldData = ref<MetadataFieldVo[]>([]);
const fieldLoading = ref(false);

const handleDetail = async (row: MetadataVo) => {
  drawerTitle.value = `字段明细 · 订单 ${row.orderNo}`;
  drawerVisible.value = true;
  fieldLoading.value = true;
  try {
    fieldData.value = await metadataFieldDetail(row.id);
  } finally {
    fieldLoading.value = false;
  }
};
</script>
```

- [ ] **Step 3: 编写样式**

```scss
<style scoped lang="scss">
.model-metadata-page {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-height: 0;
  padding: 12px 16px 16px;
  overflow: hidden;
}
</style>
```

- [ ] **Step 4: 验证 TypeScript 编译**

```bash
cd mc-model-web && npx tsc --noEmit
```
预期：无类型错误

---

### Task 10: 全量编译验证 + 集成检查

- [ ] **Step 1: 后端全量编译**

```bash
cd mc-model-engine && mvn -T 1C -DskipTests compile
```
预期：BUILD SUCCESS（全 reactor 编译通过）

- [ ] **Step 2: 前端编译检查**

```bash
cd mc-model-web && npx tsc --noEmit
```
预期：无类型错误

- [ ] **Step 3: 检查清单**

- [ ] Controller 无业务逻辑，所有 DB 操作经 Repository
- [ ] 查询有 `biz_status` 过滤
- [ ] 分页用 offset（`skip/limit` + `_id` 降序），`totalCount` 用相同过滤条件单独 count，不引入 lastId 游标
- [ ] `MetadataVo` / `MetadataFieldVo` 不继承 `BaseDTO`（避免审计字段 @NotNull 冲突）
- [ ] `fieldDetail` 用 `MetadataFieldDetailRequest` 包装类接收 body（前端发 `{ metadataId }`）
- [ ] `PermissionConstant.MODEL_METADATA_LIST` 已存在，Controller 直接引用
- [ ] 前端 `definePage` meta 标题设置正确
- [ ] 前端 `loadAll(planPageList)` / `loadAll(routePageList)` 单参数用法正确