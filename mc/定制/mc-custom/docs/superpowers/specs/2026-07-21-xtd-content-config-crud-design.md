
# XTD 内容管理 CRUD 接口设计文档

**日期：** 2026-07-21
**项目：** 新天地（XTD）定制
**模块：** mc-custom-host-mp / mc-custom-mpcore / mc-custom-mpcontract / mc-custom-pojo
**分支：** master_XTD_contentConfig_20260721

---

## 背景

新天地（XTD）后台需要在 `XTDController` 中新增一组"内容管理"CRUD 接口，用于管理内容一级分类及其下属的内容二级分类列表。该模块属于 MP 端（后台管理）功能，参考现有 XTD 模块（如 `DonationProject`、`GreenIntegralRule`）的分层与命名规范实现。

## 需求

提供内容管理的 5 类操作（实现为 4 个 Controller 接口，新增/编辑合并为一个 Save）：

1. **新增**：创建一个内容一级分类，可携带其下内容二级分类列表（Save 接口，`id`≤0）
2. **编辑**：修改已存在的内容一级分类及其二级分类列表（Save 接口，`id`>0）
3. **查询列表**：分页查询，支持按一级分类名称模糊查询
4. **根据 id 查单个详情**：根据 Mongo 主键 `_id` 查询单条详情
5. **删除**（逻辑删除）

### 字段说明

一条内容配置（一级分类）包含：

| 字段 | 说明 |
|------|------|
| 内容分类ID（唯一） | = Mongo 主键 `_id`，自增；不另设字段 |
| 排序（Rank） | 升序排序，前端可后续调整顺序 |
| 内容一级分类名称（FirstName） | |
| 内容一级分类图片（FirstImage） | |
| 内容二级分类列表（Modules） | `List<Module>`，嵌入子文档 |
| 展示形式（DisplayType） | 仅存 Integer，不校验，含义由前端约定 |
| 常规必要字段 | id/creator/createTime/updator/updateTime/isDel/bizStatus（由 `BaseEntity` 自动继承） |

`Module`（二级分类）字段：

| 字段 | 说明 |
|------|------|
| 内容二级分类id（Id） | 前端传入，后端原样存储 |
| 内容二级分类图片（Image） | |
| 内容二级分类名称（Name） | |

## 关键决策

| 项 | 决定 | 理由 |
|---|---|---|
| 数据模型 | 单集合 `XTDContentConfig` + 嵌入 `List<Module>` | 对标 `GreenIntegralRule`（嵌入 `List<ShopItemInfo>`），简单且贴合读多写少的内容配置场景 |
| 内容分类ID | = Mongo `_id`（`@AutoIncKey` 自增） | 主键天然唯一，无需额外校验字段，与 `DonationProject` 一致 |
| 二级分类 id | 前端传入，后端原样存 | 后端不感知二级 id 语义 |
| 展示形式 | 仅存 Integer，不校验、不建枚举 | 三种取值含义由前端约定 |
| 所有接口带 MallID | Request 继承 `BaseMallIDRequest`，查询/更新均 `MallID + _id` 双重过滤 | 防止跨商场越权，参考项目"所有接口必须有 mallId"要求 |
| 权限 | 单一权限点 `XTD_CONTENT_CONFIG`，5 个接口统一 `@CheckPermission` | 单一管理模块，无需拆分查看/编辑权限 |
| 新增默认状态 | `status=1`（启用） | 对标 `updateDonationProject` |
| 排序 | 列表按 `Rank ASC, _id DESC` | 排序优先，主键次之；前端可后续调整 Rank 改顺序 |
| 列表筛选 | `firstName` 模糊 + `status` 可选；不带条件默认查全部 | 对标 `DonationProjectRepository.getProjectList` |
| 新增/编辑 | 合并为一个 Save 接口（`id`≤0 新增，`>0` 编辑） | 对标 `updateDonationProject` / `updateGreenMemberQuest` 的统一 upsert 模式 |
| 逻辑删除 | `updateStatus(-1, id, mallId)` → `IsDel=true` | 对标 `DonationProjectRepository.updateStatus`，增加 mallId 维度 |

## 架构

遵循 CLAUDE.md 分层规范，所有新增都在 XTD 模块内，**不修改任何公共层代码**：

```
mc-custom-pojo           → XTDContentConfig（实体，含 Module 内嵌类）
mc-custom-mpcontract     → XTDContentConfigDto / SaveXTDContentConfigRequest / XTDContentConfigListRequest
mc-custom-mpcore         → XTDContentConfigRepository / XTDService 新增方法
mc-custom-host-mp        → XTDController 新增方法 + PermissionList 新增常量
```

## 组件设计

### 1. 实体 `XTDContentConfig`

**路径：** `mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mongo/custom/xtd/contentconfig/XTDContentConfig.java`

```java
@Document(collection = "XTDContentConfig")
public class XTDContentConfig extends BaseMallIdEntity {
    /** 排序（升序） */
    @Field("Rank")
    private Integer rank;
    /** 内容一级分类名称 */
    @Field("FirstName")
    private String firstName;
    /** 内容一级分类图片 */
    @Field("FirstImage")
    private String firstImage;
    /** 内容二级分类列表（嵌入式） */
    @Field("Modules")
    private List<Module> modules;
    /** 展示形式：仅存 Integer，不校验 */
    @Field("DisplayType")
    private Integer displayType;
    /** 状态 -1:删除 0:禁用 1:启用 */
    @Field("Status")
    private Integer status;

    // getter/setter ...

    /** 内容二级分类 */
    public static class Module {
        /** 内容二级分类id（前端传入） */
        @Field("Id")
        private Long id;
        /** 内容二级分类名称 */
        @Field("Name")
        private String name;
        /** 内容二级分类图片 */
        @Field("Image")
        private String image;
        // getter/setter ...
    }
}
```

继承链 `XTDContentConfig → BaseMallIdEntity → BaseEntity` 自动获得：
- `BaseMallIdEntity`：`MallID`
- `BaseEntity`：`id`（`@AutoIncKey` 自增主键 = 内容分类ID）、`creator/creatorId`、`updator/updatorId`、`createTime/updateTime`、`isDel`、`bizStatus`

> **不修改** `BaseEntity`、`BaseMallIdEntity`、`DBConsts`、`BaseRepository` 等公共类。

### 2. DTO `XTDContentConfigDto`

**路径：** `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/dto/xtd/contentconfig/XTDContentConfigDto.java`

```java
public class XTDContentConfigDto extends BaseEntityDto {
    @JsonProperty("Rank")      private Integer rank;
    @JsonProperty("FirstName") private String firstName;
    @JsonProperty("FirstImage") private String firstImage;
    @JsonProperty("Modules")   private List<ModuleDto> modules;
    @JsonProperty("DisplayType") private Integer displayType;
    @JsonProperty("Status")    private Integer status;

    public static class ModuleDto {
        @JsonProperty("Id")    private Long id;
        @JsonProperty("Name")  private String name;
        @JsonProperty("Image") private String image;
        // getter/setter ...
    }
    // getter/setter ...
}
```

`BaseEntityDto` 已含 `ID / CreatorId / Creator / CreateTime / UpdatorId / Updator / UpdateTime / IsDel`，列表与详情接口自动返回这些常规字段。

### 3. Request

**3.1 `SaveXTDContentConfigRequest`**（新增 + 编辑共用）
**路径：** `mc-custom-mpcontract/.../request/xtd/contentconfig/SaveXTDContentConfigRequest.java`

```java
public class SaveXTDContentConfigRequest extends BaseMallIDRequest {
    /** id：≤0 新增，>0 编辑 */
    @JsonProperty("ID")
    private long id;
    @JsonProperty("Rank")       private Integer rank;
    @JsonProperty("FirstName")  private String firstName;
    @JsonProperty("FirstImage") private String firstImage;
    @JsonProperty("DisplayType") private Integer displayType;
    @JsonProperty("Modules")    private List<ModuleInfo> modules;

    public static class ModuleInfo {
        private Long id;
        private String name;
        private String image;
        // getter/setter ...
    }
    // getter/setter ...
}
```

**3.2 `XTDContentConfigListRequest`**（分页列表）
**路径：** `mc-custom-mpcontract/.../request/xtd/contentconfig/XTDContentConfigListRequest.java`

```java
public class XTDContentConfigListRequest extends BasePageRequest {
    /** 一级分类名称（模糊查询，为空则不筛选） */
    @JsonProperty("FirstName")
    private String firstName;
    /** 状态（可选筛选） */
    @JsonProperty("Status")
    private Integer status;
    // getter/setter ...
}
```

**3.3 详情、删除**：复用现有 `com.jd.mallcoo.custom.mp.contract.base.IdRequest`（已 `extends BaseMallIDRequest`，带 MallID）。

### 4. Repository `XTDContentConfigRepository`

**路径：** `mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/repository/mongo/xtd/contentconfig/XTDContentConfigRepository.java`

```java
@Repository
public class XTDContentConfigRepository extends BaseRepository<XTDContentConfig> {

    /** 根据 id + mallId 查单条 */
    XTDContentConfig getConfigById(long id, long mallId);

    /** 全量更新（编辑用） */
    boolean updateConfig(XTDContentConfig config);

    /** 分页列表：MallID + IsDel.ne(true) + 可选 firstName 模糊 + 可选 status；排序 Rank ASC, _id DESC */
    Pager<XTDContentConfigDto> getConfigList(XTDContentConfigListRequest request);

    /** 更新状态（status=-1 即逻辑删除，带 mallId 双重校验） */
    boolean updateStatus(int status, long id, long mallId);
}
```

实现要点（对标 `DonationProjectRepository` + `GreenIntegralRuleRepository`）：
- `getConfigById`：`Criteria.where("_id").is(id).and("MallID").is(mallId)`
- `updateConfig`：`findAndModify`，`where MallID + _id`，`Update.set` 全部业务字段 + Updator/UpdatorID/UpdateTime
- `getConfigList`：
  - `criteria = MallID + IsDel.ne(true)`
  - `firstName` 非空：`Pattern.compile("^.*"+name+".*$", CASE_INSENSITIVE)` 正则匹配 `FirstName`
  - `status` 非空：等值匹配 `Status`
  - 排序 `Sort.by(Sort.Order.asc("Rank"), Sort.Order.desc("_id"))`
  - `ModelConverterUtil.toVos(list, XTDContentConfigDto.class)`
- `updateStatus`：`Criteria MallID + _id`，`status==-1` 时 `update.set("IsDel", true)`，同时 set Updator/UpdateTime

### 5. Service（XTDService 新增 `//region 内容配置`）

注入 `XTDContentConfigRepository`，新增 4 个方法：

```java
@Autowired
private XTDContentConfigRepository xtdContentConfigRepository;

/** 新增/编辑内容配置（id≤0 新增，>0 编辑） */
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
        config.setStatus(1);  // 新增默认启用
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

/** 分页列表 */
public BizResult<Pager<XTDContentConfigDto>> getContentConfigList(XTDContentConfigListRequest request) {
    return new BizResult<>(xtdContentConfigRepository.getConfigList(request));
}

/** 根据 id 查详情 */
public BizResult<XTDContentConfigDto> getContentConfig(IdRequest request) {
    XTDContentConfig config = xtdContentConfigRepository.getConfigById(request.getId(), request.getMallID());
    if (config == null) {
        return new BizResult<>(0, "内容配置不存在");
    }
    return new BizResult<>(ModelConverterUtil.toVo(config, XTDContentConfigDto.class));
}

/** 逻辑删除 */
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
```

### 6. Controller（XTDController 新增 `//region 内容配置`）

新增 4 个方法，全部 `@CheckPermission(PermissionList.XTD_CONTENT_CONFIG)`：

```java
//region 内容配置

/**
 * 新增/编辑内容配置
 */
@ApiOperation("新增/编辑内容配置")
@PostMapping("/ContentConfig/Save")
@CheckPermission(PermissionList.XTD_CONTENT_CONFIG)
public BizResult saveContentConfig(@RequestBody SaveXTDContentConfigRequest request) {
    return xtdService.saveContentConfig(request);
}

/**
 * 获取内容配置列表
 */
@ApiOperation("获取内容配置列表")
@PostMapping("/ContentConfig/GetList")
@CheckPermission(PermissionList.XTD_CONTENT_CONFIG)
public BizResult<Pager<XTDContentConfigDto>> getContentConfigList(@RequestBody XTDContentConfigListRequest request) {
    return xtdService.getContentConfigList(request);
}

/**
 * 获取内容配置详情
 */
@ApiOperation("获取内容配置详情")
@PostMapping("/ContentConfig/Get")
@CheckPermission(PermissionList.XTD_CONTENT_CONFIG)
public BizResult<XTDContentConfigDto> getContentConfig(@RequestBody IdRequest request) {
    return xtdService.getContentConfig(request);
}

/**
 * 删除内容配置（逻辑删除）
 */
@ApiOperation("删除内容配置")
@PostMapping("/ContentConfig/Delete")
@CheckPermission(PermissionList.XTD_CONTENT_CONFIG)
public BizResult deleteContentConfig(@RequestBody IdRequest request) {
    return xtdService.deleteContentConfig(request);
}

//endregion
```

### 7. 权限点

`PermissionList.java` 在 `//region 新天地` 内新增：

```java
/**
 * 新天地 内容配置
 */
public static final String XTD_CONTENT_CONFIG = "XTDContentConfig";
```

## 数据流

**新增/编辑（Save）：**
```
前端 POST /XTD/ContentConfig/Save  (MallID + 业务字段 + Modules)
  → XTDController.saveContentConfig
  → XTDService.saveContentConfig
    → ModelConverterUtil.toVo(req, XTDContentConfig)
    → 补 creator/updator/time/isDel；id≤0 设 status=1
    → id≤0: Repository.saveEntity (insert, @AutoIncKey 生成 _id=内容分类ID)
       >0:  Repository.getConfigById(id, mallId) 校验 → updateConfig(findAndModify, where MallID+_id)
  → return BizResult
```

**列表（GetList）：**
```
前端 POST /XTD/ContentConfig/GetList (MallID + 可选 firstName/status + 分页)
  → Repository.getConfigList
    → criteria: MallID + IsDel.ne(true) [+ firstName regex] [+ status]
    → count + skip/limit + Sort(Rank ASC, _id DESC)
    → ModelConverterUtil.toVos → Pager<XTDContentConfigDto>
```

**详情（Get）：**
```
前端 POST /XTD/ContentConfig/Get (MallID + id)
  → Repository.getConfigById(id, mallId)  // MallID + _id 双重过滤
  → toVo → XTDContentConfigDto (含常规字段)
```

**删除（Delete）：**
```
前端 POST /XTD/ContentConfig/Delete (MallID + id)
  → getConfigById 校验存在
  → updateStatus(-1, id, mallId)  // IsDel=true
```

## 错误处理

统一用 `new BizResult(code, msg)` 返回业务错误（对标现有 XTD Service 风格，不抛 `BizException`）：

| 场景 | code | msg |
|------|------|-----|
| 编辑/详情/删除时记录不存在 | 0 | "内容配置不存在" |
| 新增失败（insert 异常） | 0 | "新增失败" |
| 编辑失败（updateConfig 返回 false） | 0 | "更新失败" |
| 删除失败（updateStatus 返回 false） | 0 | "删除失败" |

权限不足由 `@CheckPermission` 框架层拦截，不在 Service 内处理。

## 测试

按现有项目惯例，不强制单测。验证以本地编译 + 启动 + 接口联调为准（CLAUDE.md 编译重启流程）：

- `mvn package -pl mc-custom-host-mp -am -DskipTests -q` 编译通过
- 启动 mp 服务，逐个接口 Postman 联调：
  - Save（新增）→ 返回成功，Mongo `XTDContentConfig` 集合新增一条，`_id` 自增、`Status=1`、creator/time 已填
  - Save（编辑，带 id）→ 记录更新，二级分类列表整体替换
  - GetList → 分页、模糊、排序符合预期
  - Get → 返回详情含常规字段
  - Delete → `IsDel=true`，列表不再返回

## 改动文件清单

| 模块 | 文件 | 操作 |
|------|------|------|
| mc-custom-pojo | `pojo/mongo/custom/xtd/contentconfig/XTDContentConfig.java` | 新增 |
| mc-custom-mpcontract | `dto/xtd/contentconfig/XTDContentConfigDto.java` | 新增 |
| mc-custom-mpcontract | `request/xtd/contentconfig/SaveXTDContentConfigRequest.java` | 新增 |
| mc-custom-mpcontract | `request/xtd/contentconfig/XTDContentConfigListRequest.java` | 新增 |
| mc-custom-mpcore | `repository/mongo/xtd/contentconfig/XTDContentConfigRepository.java` | 新增 |
| mc-custom-mpcore | `service/custom/XTDService.java` | 修改（新增 region + 4 方法 + 注入） |
| mc-custom-host-mp | `host/mp/web/controller/XTDController.java` | 修改（新增 region + 4 方法） |
| mc-custom-host-mp | `host/mp/web/core/PermissionList.java` | 修改（新增 1 常量） |

**不修改范围：** `BaseEntity`、`BaseMallIdEntity`、`BaseRepository`、`DBConsts`、`BizResult`、`BizException`、`ServiceBase`、根 POM 等公共层代码。

## 非目标（YAGNI）

- 不做二级分类单独的增删改接口（整体随一级文档 Save 替换）
- 不做排序的前端拖拽接口（仅提供 `rank` 字段存储，前端调整后调 Save 即可）
- 不为 `DisplayType` 建枚举类（仅存 Integer）
- 不做物理删除（仅逻辑删除）
- 不做导出功能
