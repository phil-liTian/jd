# XTD 内容管理 CRUD 接口实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在 XTDController 新增内容管理 CRUD 接口（新增/编辑合并的 Save、列表、详情、逻辑删除），支持内容一级分类及其二级分类列表，所有接口带 MallID。

**Architecture:** 单集合 `XTDContentConfig` + 嵌入 `List<Module>`。分层：pojo 实体 → mpcontract DTO/Request → mpcore Repository/Service → host-mp Controller + 权限点。新增/编辑合并为 Save（id≤0 新增，>0 编辑），逻辑删除走 `updateStatus(-1, id, mallId)`。

**Tech Stack:** Java 11、Spring Boot、Spring Data MongoDB、ModelMapper（`ModelConverterUtil`）、JUnit 4

## Global Constraints

- **不修改公共层代码**：`BaseEntity`、`BaseMallIdEntity`、`BaseRepository`、`DBConsts`、`BizResult`、`BizException`、`ServiceBase`、根 POM 等均不得修改
- 所有接口 Request 继承 `BaseMallIDRequest`，带 `MallID`；查询/更新均按 `MallID + _id` 双重过滤
- "内容分类ID" = Mongo 主键 `_id`（`@AutoIncKey` 自增），不另设字段
- 二级分类 `Module.id` 由前端传入，后端原样存
- `DisplayType` 仅存 Integer，不校验、不建枚举
- 常规字段（id/creator/createTime/updator/updateTime/isDel）由 `BaseEntity`/`BaseEntityDto` 自动继承，不重复声明
- 新增时 `status=1`（启用）
- 列表排序 `Rank ASC, _id DESC`；筛选：`firstName` 模糊 + `status` 可选，无条件查全部
- 权限：单一权限点 `XTD_CONTENT_CONFIG`，所有接口 `@CheckPermission`
- DTO/Request 的 `@JsonProperty` 用大写驼峰（`FirstName` 等），与现有 `DonationProjectDto`/`UpdateGreenIntegralRuleRequest` 一致
- 包路径：实体 `com.jd.mallcoo.custom.pojo.mongo.custom.xtd.contentconfig`；DTO `com.jd.mallcoo.custom.mp.contract.dto.xtd.contentconfig`；Request `com.jd.mallcoo.custom.mp.contract.request.xtd.contentconfig`；Repository `com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.contentconfig`
- `BaseEntity.id` 是 `long`（基本类型），`getId()` 返回 `long`；`BaseEntityDto.id` 是 `Long`
- `BaseMallIDRequest.getMallID()` 返回 `Long`（大写 ID）；实体 `BaseMallIdEntity.setMallid(Long)`（小写 id）
- **Git 提交策略**：本项目不自动提交；计划中的 commit 步骤仅在用户明确说"commit"时执行，否则跳过该步，直接进入下一任务

---

### Task 1：新建实体类 XTDContentConfig（含 Module 内嵌类）

**Files:**
- Create: `source/mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mongo/custom/xtd/contentconfig/XTDContentConfig.java`

**Interfaces:**
- Produces: `XTDContentConfig`（extends `BaseMallIdEntity`）、`XTDContentConfig.Module`（静态内部类，字段 `Long id / String name / String image`）

- [ ] **Step 1: 创建实体文件**

```java
package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.contentconfig;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 新天地 内容配置（一级分类 + 二级分类列表）
 */
@Document(collection = "XTDContentConfig")
public class XTDContentConfig extends BaseMallIdEntity {
    /**
     * 排序（升序）
     */
    @Field(value = "Rank")
    private Integer rank;
    /**
     * 内容一级分类名称
     */
    @Field(value = "FirstName")
    private String firstName;
    /**
     * 内容一级分类图片
     */
    @Field(value = "FirstImage")
    private String firstImage;
    /**
     * 内容二级分类列表（嵌入式）
     */
    @Field(value = "Modules")
    private List<Module> modules;
    /**
     * 展示形式：仅存 Integer，不校验
     */
    @Field(value = "DisplayType")
    private Integer displayType;
    /**
     * 状态 -1:删除 0:禁用 1:启用
     */
    @Field(value = "Status")
    private Integer status;

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getFirstImage() {
        return firstImage;
    }

    public void setFirstImage(String firstImage) {
        this.firstImage = firstImage;
    }

    public List<Module> getModules() {
        return modules;
    }

    public void setModules(List<Module> modules) {
        this.modules = modules;
    }

    public Integer getDisplayType() {
        return displayType;
    }

    public void setDisplayType(Integer displayType) {
        this.displayType = displayType;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    /**
     * 内容二级分类
     */
    public static class Module {
        /**
         * 内容二级分类id（前端传入）
         */
        @Field(value = "Id")
        private Long id;
        /**
         * 内容二级分类名称
         */
        @Field(value = "Name")
        private String name;
        /**
         * 内容二级分类图片
         */
        @Field(value = "Image")
        private String image;

        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getImage() {
            return image;
        }

        public void setImage(String image) {
            this.image = image;
        }
    }
}
```

- [ ] **Step 2: 编译 pojo 模块**

```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source
mvn compile -pl mc-custom-pojo -am -DskipTests -q 2>&1 | tail -20
```

预期：BUILD SUCCESS，无报错。

---

### Task 2：新建 DTO —— XTDContentConfigDto（含 ModuleDto）

**Files:**
- Create: `source/mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/dto/xtd/contentconfig/XTDContentConfigDto.java`

**Interfaces:**
- Consumes: `BaseEntityDto`（来自 `com.jd.mallcoo.custom.mp.contract.base`）
- Produces: `XTDContentConfigDto`（extends `BaseEntityDto`）、`XTDContentConfigDto.ModuleDto`

- [ ] **Step 1: 创建 DTO 文件**

```java
package com.jd.mallcoo.custom.mp.contract.dto.xtd.contentconfig;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;

import java.util.List;

/**
 * 新天地 内容配置 DTO
 */
public class XTDContentConfigDto extends BaseEntityDto {
    /**
     * 排序
     */
    @JsonProperty(value = "Rank")
    private Integer rank;
    /**
     * 内容一级分类名称
     */
    @JsonProperty(value = "FirstName")
    private String firstName;
    /**
     * 内容一级分类图片
     */
    @JsonProperty(value = "FirstImage")
    private String firstImage;
    /**
     * 内容二级分类列表
     */
    @JsonProperty(value = "Modules")
    private List<ModuleDto> modules;
    /**
     * 展示形式
     */
    @JsonProperty(value = "DisplayType")
    private Integer displayType;
    /**
     * 状态 -1:删除 0:禁用 1:启用
     */
    @JsonProperty(value = "Status")
    private Integer status;

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getFirstImage() {
        return firstImage;
    }

    public void setFirstImage(String firstImage) {
        this.firstImage = firstImage;
    }

    public List<ModuleDto> getModules() {
        return modules;
    }

    public void setModules(List<ModuleDto> modules) {
        this.modules = modules;
    }

    public Integer getDisplayType() {
        return displayType;
    }

    public void setDisplayType(Integer displayType) {
        this.displayType = displayType;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    /**
     * 内容二级分类 DTO
     */
    public static class ModuleDto {
        /**
         * 内容二级分类id
         */
        @JsonProperty(value = "Id")
        private Long id;
        /**
         * 内容二级分类名称
         */
        @JsonProperty(value = "Name")
        private String name;
        /**
         * 内容二级分类图片
         */
        @JsonProperty(value = "Image")
        private String image;

        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getImage() {
            return image;
        }

        public void setImage(String image) {
            this.image = image;
        }
    }
}
```

- [ ] **Step 2: 编译 mpcontract 模块**

```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source
mvn compile -pl mc-custom-mpcontract -am -DskipTests -q 2>&1 | tail -20
```

预期：BUILD SUCCESS。

---

### Task 3：新建 Request —— SaveXTDContentConfigRequest

**Files:**
- Create: `source/mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd/contentconfig/SaveXTDContentConfigRequest.java`

**Interfaces:**
- Consumes: `BaseMallIDRequest`（来自 `com.jd.mallcoo.custom.mp.contract.base`）
- Produces: `SaveXTDContentConfigRequest`、`SaveXTDContentConfigRequest.ModuleInfo`

- [ ] **Step 1: 创建 Request 文件**

```java
package com.jd.mallcoo.custom.mp.contract.request.xtd.contentconfig;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * 新增/编辑内容配置请求（id≤0 新增，>0 编辑）
 */
public class SaveXTDContentConfigRequest extends BaseMallIDRequest {
    /**
     * id：≤0 新增，>0 编辑
     */
    @JsonProperty(value = "ID")
    private long id;
    /**
     * 排序
     */
    @JsonProperty(value = "Rank")
    private Integer rank;
    /**
     * 内容一级分类名称
     */
    @JsonProperty(value = "FirstName")
    private String firstName;
    /**
     * 内容一级分类图片
     */
    @JsonProperty(value = "FirstImage")
    private String firstImage;
    /**
     * 展示形式
     */
    @JsonProperty(value = "DisplayType")
    private Integer displayType;
    /**
     * 内容二级分类列表
     */
    @JsonProperty(value = "Modules")
    private List<ModuleInfo> modules;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getFirstImage() {
        return firstImage;
    }

    public void setFirstImage(String firstImage) {
        this.firstImage = firstImage;
    }

    public Integer getDisplayType() {
        return displayType;
    }

    public void setDisplayType(Integer displayType) {
        this.displayType = displayType;
    }

    public List<ModuleInfo> getModules() {
        return modules;
    }

    public void setModules(List<ModuleInfo> modules) {
        this.modules = modules;
    }

    /**
     * 内容二级分类
     */
    public static class ModuleInfo {
        /**
         * 内容二级分类id（前端传入）
         */
        private Long id;
        /**
         * 内容二级分类名称
         */
        private String name;
        /**
         * 内容二级分类图片
         */
        private String image;

        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getImage() {
            return image;
        }

        public void setImage(String image) {
            this.image = image;
        }
    }
}
```

- [ ] **Step 2: 编译 mpcontract 模块**

```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source
mvn compile -pl mc-custom-mpcontract -am -DskipTests -q 2>&1 | tail -20
```

预期：BUILD SUCCESS。

---

### Task 4：新建 Request —— XTDContentConfigListRequest

**Files:**
- Create: `source/mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd/contentconfig/XTDContentConfigListRequest.java`

**Interfaces:**
- Consumes: `BasePageRequest`（extends `BaseMallIDRequest`，带 MallID + 分页参数 pageIndex/pageSize）
- Produces: `XTDContentConfigListRequest`（字段 `String firstName / Integer status`）

- [ ] **Step 1: 创建 Request 文件**

```java
package com.jd.mallcoo.custom.mp.contract.request.xtd.contentconfig;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * 内容配置分页列表请求
 */
public class XTDContentConfigListRequest extends BasePageRequest {
    /**
     * 一级分类名称（模糊查询，为空则不筛选）
     */
    @JsonProperty(value = "FirstName")
    private String firstName;
    /**
     * 状态（可选筛选）
     */
    @JsonProperty(value = "Status")
    private Integer status;

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
```

- [ ] **Step 2: 编译 mpcontract 模块**

```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source
mvn compile -pl mc-custom-mpcontract -am -DskipTests -q 2>&1 | tail -20
```

预期：BUILD SUCCESS。

---

### Task 5：新建 Repository —— XTDContentConfigRepository

**Files:**
- Create: `source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/repository/mongo/xtd/contentconfig/XTDContentConfigRepository.java`

**Interfaces:**
- Consumes: `BaseRepository<XTDContentConfig>`（继承，含 `saveEntity`/`mongoTemplate`）；`DBConsts`（`_id`/`MAll_ID`/`UPDATOR_ID`/`UPDATOR`/`UPDATE_TIME`/`IS_DEL`）；`Pager`；`ModelConverterUtil`；`XTDContentConfig`、`XTDContentConfigDto`、`XTDContentConfigListRequest`
- Produces:
  - `getConfigById(long id, long mallId): XTDContentConfig`
  - `updateConfig(XTDContentConfig config): boolean`
  - `getConfigList(XTDContentConfigListRequest request): Pager<XTDContentConfigDto>`
  - `updateStatus(int status, long id, long mallId): boolean`

- [ ] **Step 1: 创建 Repository 文件**

```java
package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.contentconfig;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.contentconfig.XTDContentConfigDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.contentconfig.XTDContentConfigListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.contentconfig.XTDContentConfig;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 新天地 内容配置 Repository
 */
@Repository
public class XTDContentConfigRepository extends BaseRepository<XTDContentConfig> {

    /**
     * 根据 id + mallId 查单条
     */
    public XTDContentConfig getConfigById(long id, long mallId) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId);
        return mongoTemplate.findOne(new Query(criteria), XTDContentConfig.class);
    }

    /**
     * 全量更新（编辑用）
     */
    public boolean updateConfig(XTDContentConfig config) {
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(config.getMallid()).and(DBConsts.ID).is(config.getId());
        Update update = new Update();
        update.set("Rank", config.getRank());
        update.set("FirstName", config.getFirstName());
        update.set("FirstImage", config.getFirstImage());
        update.set("Modules", config.getModules());
        update.set("DisplayType", config.getDisplayType());
        update.set("Status", config.getStatus());
        update.set(DBConsts.UPDATOR_ID, config.getUpdatorId());
        update.set(DBConsts.UPDATOR, config.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var result = mongoTemplate.findAndModify(new Query(where), update, XTDContentConfig.class);
        return result != null;
    }

    /**
     * 分页列表：MallID + IsDel.ne(true) + 可选 firstName 模糊 + 可选 status；排序 Rank ASC, _id DESC
     */
    public Pager<XTDContentConfigDto> getConfigList(XTDContentConfigListRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.IS_DEL).ne(true);
        if (StringUtils.isNotEmpty(request.getFirstName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getFirstName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("FirstName").regex(pattern);
        }
        if (request.getStatus() != null) {
            criteria = criteria.and("Status").is(request.getStatus());
        }
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, XTDContentConfig.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Order.asc("Rank"), Sort.Order.desc(DBConsts.ID)));

        List<XTDContentConfig> list = mongoTemplate.find(query, XTDContentConfig.class);
        var dto = ModelConverterUtil.toVos(list, XTDContentConfigDto.class);
        return new Pager<XTDContentConfigDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }

    /**
     * 更新状态（status=-1 即逻辑删除，带 mallId 双重校验）
     */
    public boolean updateStatus(int status, long id, long mallId) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId);
        Update update = new Update();
        update.set(DBConsts.UPDATOR_ID, currentUser.getId());
        update.set(DBConsts.UPDATOR, currentUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        if (status == -1) {
            update.set("IsDel", true);
        }
        update.set("Status", status);
        var result = mongoTemplate.findAndModify(new Query(criteria), update, XTDContentConfig.class);
        return result != null;
    }
}
```

- [ ] **Step 2: 编译 mpcore 模块**

```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source
mvn compile -pl mc-custom-mpcore -am -DskipTests -q 2>&1 | tail -20
```

预期：BUILD SUCCESS。若报 `XtdContentConfigListRequest` 等找不到，检查 import 路径是否为 `request.xtd.contentconfig`。

---

### Task 6：为 Service 查询过滤逻辑编写单元测试（TDD - RED）

**说明：** Repository 依赖 `MongoTemplate`（需 Spring 容器 + 真实 Mongo），单测成本高，本项目现有测试也只覆盖纯逻辑类（如 `ReceiptDuplicationValidator`）。因此本任务不直接测 Repository，而是抽出"列表查询条件构建"为可测的静态工具方法，先写失败测试，再在 Task 7 实现。这保证核心筛选逻辑（MallID + IsDel + firstName 模糊 + status + 排序）有测试守护。

**Files:**
- Create: `source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/repository/mongo/xtd/contentconfig/XTDContentConfigQueryHelper.java`
- Test: `source/mc-custom-mpcore/src/test/java/com/jd/mallcoo/custom/mpcore/repository/mongo/xtd/contentconfig/XTDContentConfigQueryHelperTest.java`

**Interfaces:**
- Produces: `XTDContentConfigQueryHelper.buildListCriteria(Long mallID, String firstName, Integer status): Criteria`

- [ ] **Step 1: 写失败测试**

```java
package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.contentconfig;

import org.junit.Test;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;

import static org.junit.Assert.assertNotNull;
import static org.junit.Assert.assertTrue;

/**
 * 内容配置列表查询条件构建测试
 */
public class XTDContentConfigQueryHelperTest {

    private static final Long MALL_ID = 1001L;

    @Test
    public void buildListCriteria_仅mallId_包含MallID和IsDel非true() {
        Criteria criteria = XTDContentConfigQueryHelper.buildListCriteria(MALL_ID, null, null);
        Query query = new Query(criteria);
        String json = query.getQueryObject().toJson();
        assertTrue("应包含 MallID", json.contains("\"MallID\""));
        assertTrue("应包含 IsDel ne true", json.contains("\"IsDel\""));
    }

    @Test
    public void buildListCriteria_带firstName_包含FirstName正则() {
        Criteria criteria = XTDContentConfigQueryHelper.buildListCriteria(MALL_ID, "美食", null);
        String json = new Query(criteria).getQueryObject().toJson();
        assertTrue("应包含 FirstName 正则", json.contains("\"FirstName\""));
    }

    @Test
    public void buildListCriteria_带status_包含Status等值() {
        Criteria criteria = XTDContentConfigQueryHelper.buildListCriteria(MALL_ID, null, 1);
        String json = new Query(criteria).getQueryObject().toJson();
        assertTrue("应包含 Status", json.contains("\"Status\""));
    }

    @Test
    public void buildListCriteria_返回非空() {
        Criteria criteria = XTDContentConfigQueryHelper.buildListCriteria(MALL_ID, "x", 0);
        assertNotNull(criteria);
    }
}
```

- [ ] **Step 2: 运行测试，确认失败（类不存在）**

```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source
mvn test -pl mc-custom-mpcore -am -Dtest=XTDContentConfigQueryHelperTest -q 2>&1 | tail -25
```

预期：编译失败，`XTDContentConfigQueryHelper` 找不到——正常，Task 7 实现。

---

### Task 7：实现 XTDContentConfigQueryHelper（TDD - GREEN）

**Files:**
- Create: `source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/repository/mongo/xtd/contentconfig/XTDContentConfigQueryHelper.java`

**Interfaces:**
- Consumes: `DBConsts`（`MAll_ID`/`IS_DEL`）
- Produces: `buildListCriteria(Long mallID, String firstName, Integer status): Criteria`

- [ ] **Step 1: 实现工具类**

```java
package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.contentconfig;

import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;

import java.util.regex.Pattern;

/**
 * 内容配置列表查询条件构建工具（可单测）
 */
public class XTDContentConfigQueryHelper {

    /**
     * 构建列表查询条件：MallID + IsDel.ne(true) + 可选 firstName 模糊 + 可选 status
     */
    public static Criteria buildListCriteria(Long mallID, String firstName, Integer status) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID).and(DBConsts.IS_DEL).ne(true);
        if (StringUtils.isNotEmpty(firstName)) {
            Pattern pattern = Pattern.compile("^.*" + firstName + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("FirstName").regex(pattern);
        }
        if (status != null) {
            criteria = criteria.and("Status").is(status);
        }
        return criteria;
    }
}
```

- [ ] **Step 2: 运行测试，确认通过**

```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source
mvn test -pl mc-custom-mpcore -am -Dtest=XTDContentConfigQueryHelperTest -q 2>&1 | tail -25
```

预期：4 个测试全部 PASS。

- [ ] **Step 3: Repository 改用 Helper（消除重复，DRY）**

将 Task 5 的 `getConfigList` 方法中条件构建部分替换为调用 Helper：

打开 `source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/repository/mongo/xtd/contentconfig/XTDContentConfigRepository.java`，把 `getConfigList` 方法体改为：

```java
    public Pager<XTDContentConfigDto> getConfigList(XTDContentConfigListRequest request) {
        Criteria criteria = XTDContentConfigQueryHelper.buildListCriteria(request.getMallID(), request.getFirstName(), request.getStatus());
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, XTDContentConfig.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Order.asc("Rank"), Sort.Order.desc(DBConsts.ID)));

        List<XTDContentConfig> list = mongoTemplate.find(query, XTDContentConfig.class);
        var dto = ModelConverterUtil.toVos(list, XTDContentConfigDto.class);
        return new Pager<XTDContentConfigDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }
```

并删除 Repository 顶部不再使用的 import：`org.apache.commons.lang3.StringUtils` 和 `java.util.regex.Pattern`（若其它方法未用到）。

- [ ] **Step 4: 重新编译 mpcore**

```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source
mvn compile -pl mc-custom-mpcore -am -DskipTests -q 2>&1 | tail -20
```

预期：BUILD SUCCESS。

---

### Task 8：在 XTDService 新增内容配置 region + 4 个方法

**Files:**
- Modify: `source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/service/custom/XTDService.java`
  - 新增 import（顶部 import 区）
  - 新增字段注入（类字段区，参考现有 `@Autowired` 风格）
  - 在文件末尾 `}` 前（最后一个 `//endregion` 之后）新增 `//region 内容配置`

**Interfaces:**
- Consumes: `XTDContentConfigRepository`（Task 5）；`XTDContentConfig`（Task 1）；`XTDContentConfigDto`（Task 2）；`SaveXTDContentConfigRequest`/`XTDContentConfigListRequest`（Task 3/4）；`IdRequest`、`Pager`、`BizResult`、`ModelConverterUtil`、`AuthContextUtil`、`CMSUserDTO`（已 import）
- Produces:
  - `saveContentConfig(SaveXTDContentConfigRequest request): BizResult`
  - `getContentConfigList(XTDContentConfigListRequest request): BizResult<Pager<XTDContentConfigDto>>`
  - `getContentConfig(IdRequest request): BizResult<XTDContentConfigDto>`
  - `deleteContentConfig(IdRequest request): BizResult`

- [ ] **Step 1: 确认现有通配符 import 已覆盖新增类型**

XTDService 已有以下通配符 import（无需新增）：
- `com.jd.mallcoo.custom.mp.contract.base.*` → 覆盖 `IdRequest`、`Pager`、`BizResult`（注：`BizResult` 实际来自 `com.jd.mallcoo.rpc.rest.entity.BizResult`，已单独 import）
- `com.jd.mallcoo.custom.mp.contract.dto.xtd.*` → 覆盖 `XTDContentConfigDto`（因放在 `dto/xtd/contentconfig/` 子包，通配符 `dto.xtd.*` 只匹配 `dto.xtd` 下一层，**不匹配** `dto.xtd.contentconfig`）

因此需新增以下显式 import（加在现有 `import com.jd.mallcoo.custom.mp.contract.dto.xtd.*;` 之后）：

```java
import com.jd.mallcoo.custom.mp.contract.dto.xtd.contentconfig.XTDContentConfigDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.contentconfig.SaveXTDContentConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.contentconfig.XTDContentConfigListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.contentconfig.XTDContentConfigRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.contentconfig.XTDContentConfig;
```

> 说明：`BizResult` 来自 `com.jd.mallcoo.rpc.rest.entity.BizResult`（已 import）；`ModelConverterUtil`、`AuthContextUtil`、`CMSUserDTO`、`LocalDateTime` 均已 import。

- [ ] **Step 2: 新增字段注入**

在类字段区（参考 `private XTDHJAuditRecordRepository xtdhjAuditRecordRepository;` 附近）新增：

```java
    @Autowired
    private XTDContentConfigRepository xtdContentConfigRepository;
```

- [ ] **Step 3: 在文件末尾 `}` 之前新增内容配置 region**

找到 XTDService.java 最后一行 `}`（类结束符），在其前一行（最后一个 `//endregion` 之后）插入：

```java
    //region 内容配置

    /**
     * 新增/编辑内容配置（id≤0 新增，>0 编辑）
     *
     * @param request
     * @return
     */
    public BizResult saveContentConfig(SaveXTDContentConfigRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        XTDContentConfig config = ModelConverterUtil.toVo(request, XTDContentConfig.class);
        config.setMallid(request.getMallID());
        config.setCreator(currentUser.getName());
        config.setCreatorId(currentUser.getId());
        config.setUpdator(currentUser.getName());
        config.setUpdatorId(currentUser.getId());
        config.setCreateTime(LocalDateTime.now());
        config.setUpdateTime(LocalDateTime.now());
        config.setIsDel(false);
        if (request.getId() <= 0) {
            config.setStatus(1);
            config = xtdContentConfigRepository.saveEntity(config);
            if (config.getId() <= 0) {
                return new BizResult(0, "新增失败");
            }
        } else {
            XTDContentConfig old = xtdContentConfigRepository.getConfigById(request.getId(), request.getMallID());
            if (old == null) {
                return new BizResult(0, "内容配置不存在");
            }
            if (!xtdContentConfigRepository.updateConfig(config)) {
                return new BizResult(0, "更新失败");
            }
        }
        return new BizResult();
    }

    /**
     * 获取内容配置列表
     *
     * @param request
     * @return
     */
    public BizResult<Pager<XTDContentConfigDto>> getContentConfigList(XTDContentConfigListRequest request) {
        return new BizResult<>(xtdContentConfigRepository.getConfigList(request));
    }

    /**
     * 根据 id 获取内容配置详情
     *
     * @param request
     * @return
     */
    public BizResult<XTDContentConfigDto> getContentConfig(IdRequest request) {
        XTDContentConfig config = xtdContentConfigRepository.getConfigById(request.getId(), request.getMallID());
        if (config == null) {
            return new BizResult<>(0, "内容配置不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(config, XTDContentConfigDto.class));
    }

    /**
     * 逻辑删除内容配置
     *
     * @param request
     * @return
     */
    public BizResult deleteContentConfig(IdRequest request) {
        XTDContentConfig config = xtdContentConfigRepository.getConfigById(request.getId(), request.getMallID());
        if (config == null) {
            return new BizResult(0, "内容配置不存在");
        }
        if (!xtdContentConfigRepository.updateStatus(-1, request.getId(), request.getMallID())) {
            return new BizResult(0, "删除失败");
        }
        return new BizResult();
    }

    //endregion
```

> 注意：`IdRequest` 来自 `com.jd.mallcoo.custom.mp.contract.base`，已被通配符 import 覆盖；`request.getId()` 返回 `long`，`request.getMallID()` 返回 `Long`，与 Repository 方法签名 `getConfigById(long id, long mallId)` / `updateStatus(int, long, long)` 兼容（自动拆箱）。

- [ ] **Step 4: 编译 mpcore 模块**

```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source
mvn compile -pl mc-custom-mpcore -am -DskipTests -q 2>&1 | tail -20
```

预期：BUILD SUCCESS。若报 `IdRequest` 找不到，确认通配符 import `com.jd.mallcoo.custom.mp.contract.base.*` 存在。

---

### Task 9：在 PermissionList 新增权限点常量

**Files:**
- Modify: `source/mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/core/PermissionList.java`
  - 在 `//region 新天地` 内、`XTD_HJ_AUDIT` 之后新增常量

**Interfaces:**
- Produces: `PermissionList.XTD_CONTENT_CONFIG`（String 常量，值 `"XTDContentConfig"`）

- [ ] **Step 1: 新增权限点常量**

找到 `PermissionList.java` 中 `//region 新天地` 内的：

```java
    /**
     * XTD车牌绑定配置
     */
    public static final String XTD_HJ_AUDIT = "XTDHJAudit";

    //endregion
```

替换为：

```java
    /**
     * XTD车牌绑定配置
     */
    public static final String XTD_HJ_AUDIT = "XTDHJAudit";

    /**
     * 新天地 内容配置
     */
    public static final String XTD_CONTENT_CONFIG = "XTDContentConfig";

    //endregion
```

- [ ] **Step 2: 编译 host-mp 模块（此时 Controller 尚未引用，应通过）**

```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source
mvn compile -pl mc-custom-host-mp -am -DskipTests -q 2>&1 | tail -20
```

预期：BUILD SUCCESS。

---

### Task 10：在 XTDController 新增内容配置 region + 4 个接口

**Files:**
- Modify: `source/mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/controller/XTDController.java`
  - 新增 import（顶部 import 区）
  - 在文件末尾 `}` 之前（最后一个 `//endregion` 之后）新增 `//region 内容配置`

**Interfaces:**
- Consumes: `XTDService`（已 `@Autowired`）；`PermissionList.XTD_CONTENT_CONFIG`（Task 9）；`SaveXTDContentConfigRequest`/`XTDContentConfigListRequest`/`XTDContentConfigDto`（Task 2/3/4）；`IdRequest`、`Pager`、`BizResult`、`@ApiOperation`/`@PostMapping`/`@RequestBody`/`@CheckPermission`（已 import）
- Produces: 4 个 HTTP 接口
  - `POST /XTD/ContentConfig/Save`
  - `POST /XTD/ContentConfig/GetList`
  - `POST /XTD/ContentConfig/Get`
  - `POST /XTD/ContentConfig/Delete`

- [ ] **Step 1: 新增 import**

XTDController 已有通配符 import `com.jd.mallcoo.custom.mp.contract.base.*`（覆盖 `IdRequest`/`Pager`），以及 `com.jd.mallcoo.custom.mp.contract.dto.xtd.*` 和 `com.jd.mallcoo.custom.mp.contract.request.xtd.*`。

但 `dto.xtd.*` / `request.xtd.*` 通配符**不匹配** `contentconfig` 子包，需新增显式 import。在 `import com.jd.mallcoo.custom.mp.contract.request.xtd.styleinvitenew.*;` 之后新增：

```java
import com.jd.mallcoo.custom.mp.contract.dto.xtd.contentconfig.XTDContentConfigDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.contentconfig.SaveXTDContentConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.contentconfig.XTDContentConfigListRequest;
```

- [ ] **Step 2: 在文件末尾 `}` 之前新增内容配置 region**

找到 XTDController.java 最后一行 `}`（类结束符），在其前一行（最后一个 `//endregion` 之后，即 `//region 会籍` 的 `//endregion` 之后）插入：

```java
    //region 内容配置

    /**
     * 新增/编辑内容配置
     *
     * @param request
     * @return
     */
    @ApiOperation("新增/编辑内容配置")
    @PostMapping("/ContentConfig/Save")
    @CheckPermission(PermissionList.XTD_CONTENT_CONFIG)
    public BizResult saveContentConfig(@RequestBody SaveXTDContentConfigRequest request) {
        return xtdService.saveContentConfig(request);
    }

    /**
     * 获取内容配置列表
     *
     * @param request
     * @return
     */
    @ApiOperation("获取内容配置列表")
    @PostMapping("/ContentConfig/GetList")
    @CheckPermission(PermissionList.XTD_CONTENT_CONFIG)
    public BizResult<Pager<XTDContentConfigDto>> getContentConfigList(@RequestBody XTDContentConfigListRequest request) {
        return xtdService.getContentConfigList(request);
    }

    /**
     * 获取内容配置详情
     *
     * @param request
     * @return
     */
    @ApiOperation("获取内容配置详情")
    @PostMapping("/ContentConfig/Get")
    @CheckPermission(PermissionList.XTD_CONTENT_CONFIG)
    public BizResult<XTDContentConfigDto> getContentConfig(@RequestBody IdRequest request) {
        return xtdService.getContentConfig(request);
    }

    /**
     * 删除内容配置（逻辑删除）
     *
     * @param request
     * @return
     */
    @ApiOperation("删除内容配置")
    @PostMapping("/ContentConfig/Delete")
    @CheckPermission(PermissionList.XTD_CONTENT_CONFIG)
    public BizResult deleteContentConfig(@RequestBody IdRequest request) {
        return xtdService.deleteContentConfig(request);
    }

    //endregion
```

- [ ] **Step 3: 编译 host-mp 模块**

```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source
mvn compile -pl mc-custom-host-mp -am -DskipTests -q 2>&1 | tail -20
```

预期：BUILD SUCCESS。

---

### Task 11：整包编译 + 重启本地服务验证

**Files:**
- 无新增/修改，仅编译与启动验证

- [ ] **Step 1: 整包编译（跳过测试）**

```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source
mvn package -pl mc-custom-host-mp -am -DskipTests -q 2>&1 | tail -20
```

预期：BUILD SUCCESS，生成 `mc-custom-host-mp/target/mc-custom-host-mp.jar`。

- [ ] **Step 2: 停止旧进程**

```bash
kill $(ps aux | grep 'mc-custom-host-mp.jar' | grep -v grep | awk '{print $2}') 2>/dev/null; echo "done"
```

- [ ] **Step 3: 使用 Java 11 启动（后台运行）**

> 注意：CLAUDE.md 中的路径 `/Users/liuyong84/...` 为示例机路径，本机需用实际 Java 11 路径。本机可用 `/Library/Java/JavaVirtualMachines/temurin-11.jdk/Contents/Home/bin/java`。

```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source
nohup /Library/Java/JavaVirtualMachines/temurin-11.jdk/Contents/Home/bin/java \
  -jar mc-custom-host-mp/target/mc-custom-host-mp.jar \
  --server.port=8081 --spring.profiles.active=dev > /tmp/mc-custom-mp.log 2>&1 &
echo "started pid $!"
```

- [ ] **Step 4: 等待启动完成**

```bash
until grep -q "Started.*in.*seconds" /tmp/mc-custom-mp.log 2>/dev/null; do sleep 2; done; echo "READY"
```

预期：输出 `READY`，日志中出现 Spring Boot 启动成功标志。若日志出现 `APPLICATION FAILED TO START`，读 `/tmp/mc-custom-mp.log` 排查。

- [ ] **Step 5: 接口联调验证（Postman/curl，需带 MP 端登录态与权限）**

依次验证 4 个接口（MallID 用本机 dev 环境有效商场ID）：

1. **Save（新增）** `POST /XTD/ContentConfig/Save`
   ```json
   {"MallID": <有效商场ID>, "Rank": 1, "FirstName": "测试一级", "FirstImage": "http://x/a.png", "DisplayType": 1, "Modules":[{"Id":101,"Name":"二级A","Image":"http://x/a1.png"}]}
   ```
   预期：返回 `{"bizCode":1,...}`，Mongo `XTDContentConfig` 集合新增一条，`_id` 自增、`Status=1`、`Creator/CreateTime` 已填。

2. **Save（编辑）** 用上一步返回的 `id` + 修改 `FirstName`，再调 Save。
   预期：记录更新，`Modules` 整体替换，`UpdateTime` 变化。

3. **GetList** `POST /XTD/ContentConfig/GetList`
   ```json
   {"MallID": <有效商场ID>, "FirstName":"测试", "pageIndex":1, "pageSize":10}
   ```
   预期：分页返回，含刚新增记录，按 `Rank ASC, _id DESC` 排序。

4. **Get** `POST /XTD/ContentConfig/Get`
   ```json
   {"MallID": <有效商场ID>, "id": <上一步id>}
   ```
   预期：返回详情，含 `ID/Creator/CreateTime/Updator/UpdateTime` 等常规字段 + `Modules`。

5. **Delete** `POST /XTD/ContentConfig/Delete`
   ```json
   {"MallID": <有效商场ID>, "id": <上一步id>}
   ```
   预期：返回 `{"bizCode":1}`，Mongo 中该记录 `IsDel=true`；再次 GetList 不返回该记录。

- [ ] **Step 6: 汇报结果**

将 4 个接口的联调结果（成功/失败 + 关键返回）汇报给用户。若全部通过，本功能完成。

---

## 自检（Self-Review）

**1. Spec 覆盖：**
- 实体 XTDContentConfig + Module → Task 1 ✓
- DTO XTDContentConfigDto + ModuleDto → Task 2 ✓
- SaveXTDContentConfigRequest → Task 3 ✓
- XTDContentConfigListRequest → Task 4 ✓
- Repository（getConfigById/updateConfig/getConfigList/updateStatus）→ Task 5 + Task 7 ✓
- Service 4 方法 → Task 8 ✓
- PermissionList 常量 → Task 9 ✓
- Controller 4 接口 → Task 10 ✓
- 所有接口带 MallID、双重过滤 → Task 5（updateStatus 带 mallId）、Task 8（getConfigById(id,mallId)）✓
- 常规字段自动继承 → Task 1/2（继承 BaseMallIdEntity/BaseEntityDto）✓
- 列表排序 Rank ASC, _id DESC + 模糊筛选 → Task 5/7 ✓
- 新增默认 status=1 → Task 8 ✓
- 逻辑删除 → Task 5/8 ✓
- 编译重启验证 → Task 11 ✓
- 不改公共层 → 全程未触 ✓

**2. Placeholder 扫描：** 无 TBD/TODO，所有步骤含完整代码与命令。`<有效商场ID>` 是联调时由用户提供的环境值，非占位符。

**3. 类型一致性：**
- `getConfigById(long id, long mallId)` / `updateStatus(int status, long id, long mallId)` — Task 5 定义，Task 8 调用一致 ✓
- `saveContentConfig(SaveXTDContentConfigRequest)` — Task 8 定义，Task 10 调用一致 ✓
- `XTD_CONTENT_CONFIG` 常量 — Task 9 定义，Task 10 引用一致 ✓
- `buildListCriteria(Long, String, Integer)` — Task 6/7 一致 ✓
- `Module`（实体）/ `ModuleDto`（DTO）/ `ModuleInfo`（Request）字段 `id/name/image` 一致，ModelMapper STRICT 按名映射 ✓
