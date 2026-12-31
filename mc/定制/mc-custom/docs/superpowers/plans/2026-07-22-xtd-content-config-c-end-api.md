# XTD 内容配置 C 端详情接口 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在 C 端（小程序）`mc-custom-host-api` 的 `XTDController` 新增 `POST /XTD/ContentConfig/Get` 接口，入参 `MallID` + `id`，返回该内容配置详情（仅启用且未删除），不校验登录。

**Architecture:** C 端依赖链不含 `mpcontract`/`mpcore`，无法复用 MP 端的 Repository/DTO/Service。在 C 端分层内新建：contract 层 DTO、core 层 Repository（直读 MP 写入的同一 `XTDContentConfig` Mongo 集合，带 `Status=1 AND IsDel≠true` 过滤）+ Service 方法、host-api 层 Controller 端点（无登录校验）。入参复用 C 端 `contract.base.IdRequest`（已带 `MallID`+`id`）。

**Tech Stack:** Java 11 / Spring Boot / MyBatis / MongoTemplate / Maven 多模块 / ModelMapper（`ModelConverterUtil`）

## Global Constraints

- **不修改任何公共层代码**：`BaseEntity`/`BaseMallIdEntity`/`BaseRepository`/`DBConsts`/`BizResult`/`BizException`/`ServiceBase`/根 POM/`BaseDto` 等均不得改；MP 端已有代码也不改。
- **Maven source root：** `/Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source`（注意 CLAUDE.md 中的 `/Users/liuyong84/...` 是其他开发机的路径，不适用本机）。
- **Java 版本：** 11（根 POM `maven.compiler.source/target=11`）。
- **命名/JSON：** DTO 字段用大写 Pascal `@JsonProperty`（`ID/Rank/FirstName/FirstImage/DisplayType/Modules`，Module 用 `Id/Name/Image`），与 MP 版一致。
- **Mongo 常量：** 用 `DBConsts.ID="_id"`、`DBConsts.MAll_ID="MallID"`、`DBConsts.IS_DEL="IsDel"`，不要硬编码字符串字面量。
- **错误处理：** 用 `new BizResult<>(0, "内容配置不存在")`，不抛 `BizException`。
- **登录：** Controller 方法**不加** `@UserLoginValidate`，不加权限点。
- **测试约定（项目惯例，覆盖 skill 默认 TDD）：** C 端 `mc-custom-core` 无 `src/test` 目录，CLAUDE.md 明确「不强制单测，验证以本地编译 + 启动 + 接口联调为准」。故每个任务以 **Maven 编译** 为验证门，最终以 **启动 + Postman** 做接口联调。
- **Git 提交策略：** 未经用户明确指示不得 `git commit`/`git push`；可在用户批准后 `git add` 暂存。本计划中的 commit 步骤在执行时需等用户确认后再操作。

---

## File Structure

| 模块 | 文件 | 责任 | 操作 |
|------|------|------|------|
| mc-custom-contract | `contract/dto/xtd/contentconfig/XTDContentConfigDto.java` | C 端展示 DTO（含 ModuleDto 内嵌类），不继承 BaseDto | 新增 |
| mc-custom-core | `core/repository/mongo/xtd/contentconfig/XTDContentConfigRepository.java` | 读 `XTDContentConfig` 集合，`getConfigById(id, mallId)` 带 `Status=1 && IsDel≠true` | 新增 |
| mc-custom-core | `core/service/custom/XTDService.java` | 注入上 Repository，新增 `getContentConfig(IdRequest)` 返回 `BizResult<XTDContentConfigDto>` | 修改 |
| mc-custom-host-api | `host/open/web/controller/XTDController.java` | 新增 `/ContentConfig/Get` 端点（无登录校验），委托 Service | 修改 |

依赖顺序：Task 1 (contract DTO) → Task 2 (core Repository) → Task 3 (core Service) → Task 4 (host-api Controller + 联调)。

---

### Task 1: 新增 C 端 DTO `XTDContentConfigDto`

**Files:**
- Create: `mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/dto/xtd/contentconfig/XTDContentConfigDto.java`

**Interfaces:**
- Produces: `com.jd.mallcoo.custom.contract.dto.xtd.contentconfig.XTDContentConfigDto`（含公共静态内嵌类 `ModuleDto`），字段：`Long id, Integer rank, String firstName, String firstImage, Integer displayType, List<ModuleDto> modules`；`ModuleDto` 字段：`Long id, String name, String image`。供 Task 3 Service 返回类型与 Task 4 Controller 泛型使用。

- [ ] **Step 1: 创建 DTO 文件**

写入以下完整内容：

```java
package com.jd.mallcoo.custom.contract.dto.xtd.contentconfig;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * 新天地 内容配置 DTO（C 端）
 */
public class XTDContentConfigDto {
    /**
     * 内容分类ID（= Mongo 主键 _id）
     */
    @JsonProperty(value = "ID")
    private Long id;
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
    private List<ModuleDto> modules;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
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

    public List<ModuleDto> getModules() {
        return modules;
    }

    public void setModules(List<ModuleDto> modules) {
        this.modules = modules;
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

- [ ] **Step 2: 编译 contract 模块验证**

Run:
```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source && mvn compile -pl mc-custom-contract -q
```
Expected: BUILD SUCCESS（无输出或仅 INFO，退出码 0）

- [ ] **Step 3: 暂存（等待用户批准后提交）**

```bash
git add source/mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/dto/xtd/contentconfig/XTDContentConfigDto.java
```
（按项目 Git Commit Policy，不自动 commit，等用户指示）

---

### Task 2: 新增 C 端 Repository `XTDContentConfigRepository`

**Files:**
- Create: `mc-custom-core/src/main/java/com/jd/mallcoo/custom/core/repository/mongo/xtd/contentconfig/XTDContentConfigRepository.java`

**Interfaces:**
- Consumes: `com.jd.mallcoo.custom.pojo.mongo.custom.xtd.contentconfig.XTDContentConfig`（MP 已建实体，pojo 模块，core 可访问）；`com.jd.mallcoo.custom.core.repository.mongo.BaseRepository`（提供 `mongoTemplate`）；`com.jd.mallcoo.custom.pojo.mongo.base.DBConsts`。
- Produces: `public XTDContentConfig getConfigById(long id, long mallId)` —— 仅返回 `Status=1 && IsDel≠true` 的记录，查不到返回 `null`。供 Task 3 Service 调用。

- [ ] **Step 1: 创建 Repository 文件**

写入以下完整内容：

```java
package com.jd.mallcoo.custom.core.repository.mongo.xtd.contentconfig;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.contentconfig.XTDContentConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 新天地 内容配置 Repository（C 端，只读）
 */
@Repository
public class XTDContentConfigRepository extends BaseRepository<XTDContentConfig> {

    /**
     * 根据 id + mallId 查单条（仅返回启用且未删除的记录）
     *
     * @param id     内容分类ID（= Mongo _id）
     * @param mallId 商场ID
     * @return 命中返回实体；不存在/已禁用/已删除返回 null
     */
    public XTDContentConfig getConfigById(long id, long mallId) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id)
                .and(DBConsts.MAll_ID).is(mallId)
                .and("Status").is(1)
                .and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.findOne(new Query(criteria), XTDContentConfig.class);
    }
}
```

- [ ] **Step 2: 编译 core 模块（含依赖）验证**

Run:
```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source && mvn compile -pl mc-custom-core -am -q
```
Expected: BUILD SUCCESS（退出码 0）

- [ ] **Step 3: 暂存**

```bash
git add source/mc-custom-core/src/main/java/com/jd/mallcoo/custom/core/repository/mongo/xtd/contentconfig/XTDContentConfigRepository.java
```

---

### Task 3: C 端 `XTDService` 新增 `getContentConfig`

**Files:**
- Modify: `mc-custom-core/src/main/java/com/jd/mallcoo/custom/core/service/custom/XTDService.java`
  - 加 import（DTO、Repository、实体）
  - 类字段区注入 `XTDContentConfigRepository`
  - 类末尾（`//endregion` 前最后一行 `}` 之前）新增 `//region 内容配置` + 方法

**Interfaces:**
- Consumes: Task 1 的 `XTDContentConfigDto`、Task 2 的 `XTDContentConfigRepository.getConfigById(long,long)`、`com.jd.mallcoo.custom.contract.base.IdRequest`（已有 `import com.jd.mallcoo.custom.contract.base.*;` 覆盖）、`ModelConverterUtil.toVo(Object, Class)`（已 import）、`BizResult`（已 import）、实体 `XTDContentConfig`。
- Produces: `public BizResult<XTDContentConfigDto> getContentConfig(IdRequest request)`。供 Task 4 Controller 调用。

- [ ] **Step 1: 新增 import**

在 `XTDService.java` 已有的 `import com.jd.mallcoo.custom.contract.dto.xtd.styleinvitenew.*;`（约第 24 行）之后新增三行 import：

```java
import com.jd.mallcoo.custom.contract.dto.xtd.contentconfig.XTDContentConfigDto;
import com.jd.mallcoo.custom.core.repository.mongo.xtd.contentconfig.XTDContentConfigRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.contentconfig.XTDContentConfig;
```

> 用 Edit 工具，old_string 锚定现有 import 行，new_string 在其后追加。`IdRequest` 已被 `contract.base.*` 覆盖，无需单独 import。

- [ ] **Step 2: 注入 Repository 字段**

在类字段区 `@Autowired private AsyncService asyncService;`（约第 146 行）之后新增：

```java
    @Autowired
    private XTDContentConfigRepository xtdContentConfigRepository;
```

- [ ] **Step 3: 新增 `getContentConfig` 方法**

在类末尾的 `    //endregion`（第 3028 行）之前、即最后一个方法 `}` 之后，新增 region 与方法。用 Edit，old_string 锚定文件结尾的：

```java
        return new BizResult();
        //endregion
    }
    //endregion
}
```

new_string 替换为：

```java
        return new BizResult();
        //endregion
    }
    //endregion

    //region 内容配置

    /**
     * 根据 id 获取内容配置详情（C 端：仅启用且未删除）
     *
     * @param request 入参（MallID + id）
     * @return 内容配置详情
     */
    public BizResult<XTDContentConfigDto> getContentConfig(IdRequest request) {
        XTDContentConfig config = xtdContentConfigRepository.getConfigById(request.getId(), request.getMallID());
        if (config == null) {
            return new BizResult<>(0, "内容配置不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(config, XTDContentConfigDto.class));
    }

    //endregion
}
```

> 说明：`ModelConverterUtil.toVo` 为 STRICT 匹配，实体 `id/rank/firstName/firstImage/displayType/modules` 与 DTO 同名属性自动映射，嵌套 `List<Module>` ↔ `List<ModuleDto>` 同名属性亦自动映射。

- [ ] **Step 4: 编译 core 模块验证**

Run:
```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source && mvn compile -pl mc-custom-core -am -q
```
Expected: BUILD SUCCESS（退出码 0）。若报 import 缺失或符号未解析，核对 Step 1/2 是否生效。

- [ ] **Step 5: 暂存**

```bash
git add source/mc-custom-core/src/main/java/com/jd/mallcoo/custom/core/service/custom/XTDService.java
```

---

### Task 4: C 端 `XTDController` 新增 `/ContentConfig/Get` 端点 + 联调

**Files:**
- Modify: `mc-custom-host-api/src/main/java/com/jd/mallcoo/custom/host/open/web/controller/XTDController.java`
  - 加 import（DTO）
  - 文件末尾 `//region 会籍调整` 的 `//endregion` 之后、类结束 `}` 之前，新增 `//region 内容配置` + 方法

**Interfaces:**
- Consumes: Task 3 的 `xtdService.getContentConfig(IdRequest)`；`com.jd.mallcoo.custom.contract.base.IdRequest`（已被 `import com.jd.mallcoo.custom.contract.base.*;` 覆盖）；`BizResult`（已 import，第 16 行）；`@PostMapping`/`@RequestBody`/`@ApiOperation`（已 import）。
- Produces: `POST /XTD/ContentConfig/Get` → `BizResult<XTDContentConfigDto>`。

- [ ] **Step 1: 新增 DTO import**

C 端 Controller 已有 `import com.jd.mallcoo.custom.contract.dto.xtd.styleinvitenew.*;`（第 7 行）。Java 通配符 import 不覆盖子包，需显式加 contentconfig 子包。在其后新增：

```java
import com.jd.mallcoo.custom.contract.dto.xtd.contentconfig.XTDContentConfigDto;
```

- [ ] **Step 2: 新增 Controller 方法**

文件末尾 `//region 会籍调整` 区块的最后一个方法 `updateMemberHjProject` 之后、`    //endregion` 与类结束 `}` 之前新增。用 Edit，old_string 锚定：

```java
    @PostMapping(value = "/UpdateMemberHjProject")
    @ApiOperation("会籍调整")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult updateMemberHjProject(@RequestBody UpdateMemberHjProjectRequest request) throws JsonProcessingException {
        return xtdService.updateMemberHjProject(request);
    }
    //endregion
}
```

new_string 替换为：

```java
    @PostMapping(value = "/UpdateMemberHjProject")
    @ApiOperation("会籍调整")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult updateMemberHjProject(@RequestBody UpdateMemberHjProjectRequest request) throws JsonProcessingException {
        return xtdService.updateMemberHjProject(request);
    }
    //endregion

    //region 内容配置

    /**
     * 获取内容配置详情
     *
     * @param request 入参（MallID + id）
     * @return 返回值
     */
    @PostMapping(value = "/ContentConfig/Get")
    @ApiOperation("获取内容配置详情")
    public BizResult<XTDContentConfigDto> getContentConfig(@RequestBody IdRequest request) {
        return xtdService.getContentConfig(request);
    }

    //endregion
}
```

> 不加 `@UserLoginValidate`（按需求不校验登录）。全路径 `/XTD/ContentConfig/Get`，与 MP 同名；host-api 与 host-mp 独立部署，不冲突。

- [ ] **Step 3: 打包 host-api 模块（含依赖）验证编译**

Run:
```bash
cd /Users/yangbinbin18/Desktop/mcProjectybb/java/mc-custom/source && mvn package -pl mc-custom-host-api -am -DskipTests -q
```
Expected: BUILD SUCCESS（退出码 0）。产物 `mc-custom-host-api/target/mc-custom-host-api.jar` 生成。

- [ ] **Step 4: 暂存**

```bash
git add source/mc-custom-host-api/src/main/java/com/jd/mallcoo/custom/host/open/web/controller/XTDController.java
```

- [ ] **Step 5: 重启本地 host-api 服务并联调**

> ⚠️ CLAUDE.md 的重启命令针对 host-mp 且路径为其他开发机（`/Users/liuyong84/...`），不适用本机。host-api 的端口/profile/Java 路径需用本机实际配置。执行时先与用户确认 host-api 本地端口与 Java 11 路径，再按下方模式重启。

重启模式（端口/Java 路径以本机实际为准，占位用 `<...>` 标注需确认项）：

```bash
# 1. 停旧进程（端口替换为 host-api 实际端口，如 8080/8082）
# 2. 启动
<JAVA11_HOME>/bin/java \
  -jar mc-custom-host-api/target/mc-custom-host-api.jar \
  --server.port=<host-api端口> --spring.profiles.active=dev &
```

若用户已在 IDE 运行 host-api，则只需在 IDE 重启即可，跳过命令行重启。

- [ ] **Step 6: Postman 联调验证**

逐项验证（需先在 MP 端 `ContentConfig/Save` 准备测试数据）：

| # | 场景 | 入参 | 期望结果 |
|---|------|------|----------|
| 1 | 正常（启用记录） | `{ "MallID": <已有商场>, "id": <启用记录的id> }` | Code=1，Data 含 ID/Rank/FirstName/FirstImage/DisplayType/Modules（嵌套 Id/Name/Image） |
| 2 | 禁用记录（Status=0） | id 指向 MP 端设为禁用的记录 | Code=0，Message="内容配置不存在" |
| 3 | 已逻辑删除（IsDel=true） | id 指向已删除记录 | Code=0，Message="内容配置不存在" |
| 4 | 不存在的 id | `{ "MallID": <商场>, "id": 999999999 }` | Code=0，Message="内容配置不存在" |
| 5 | 跨商场越权 | 同一 id 传错误 MallID | Code=0，Message="内容配置不存在"（验证 MallID 双重过滤） |
| 6 | 未登录可访问 | 不带登录态调用 | 正常返回（验证无登录校验） |

全通过则 Task 4 完成。

---

## Self-Review

**1. Spec coverage:**
- C 端 DTO（不继承 BaseDto，仅展示字段）→ Task 1 ✅
- 复用 `contract.base.IdRequest`（不新建 Request）→ Task 4 Step 2 直接用 `IdRequest`，无新建 ✅
- C 端 Repository `getConfigById` 带 `Status=1 && IsDel≠true` 过滤 → Task 2 ✅
- Service `getContentConfig` 返回 `BizResult<XTDContentConfigDto>`，null 返回 `0/"内容配置不存在"` → Task 3 ✅
- Controller `/ContentConfig/Get` 无登录校验 → Task 4 ✅
- 不改公共层、不改 MP 代码 → Global Constraints + 各 Task 均只新增/修改 XTD 模块文件 ✅
- 测试以编译+联调为准（项目惯例）→ 各 Task 编译门 + Task 4 联调 ✅

**2. Placeholder scan:** Task 4 Step 5 的重启命令含 `<JAVA11_HOME>`/`<host-api端口>` 占位 —— 这是本机环境未知项的如实标注，非内容占位；已在步骤中说明需与用户确认，并给出 IDE 重启替代方案。其余步骤均为完整代码/命令。无 TBD/TODO。

**3. Type consistency:**
- DTO 类名 `XTDContentConfigDto` / 内嵌 `ModuleDto`：Task 1 定义 → Task 3 Service 返回类型 → Task 4 Controller 泛型，三者一致 ✅
- Repository 方法 `getConfigById(long id, long mallId)`：Task 2 定义 → Task 3 调用签名一致 ✅
- Service 方法 `getContentConfig(IdRequest)`：Task 3 定义 → Task 4 调用一致 ✅
- 实体字段 `id/rank/firstName/firstImage/displayType/modules` 与 DTO 同名属性匹配（ModelMapper STRICT）✅
- Mongo 常量 `DBConsts.ID/MAll_ID/IS_DEL` 与现有代码一致 ✅

无问题，计划可执行。