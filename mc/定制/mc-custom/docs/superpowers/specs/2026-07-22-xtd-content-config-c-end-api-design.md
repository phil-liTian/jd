# XTD 内容配置 C 端详情接口设计文档

**日期：** 2026-07-22
**项目：** 新天地（XTD）定制
**模块：** mc-custom-host-api / mc-custom-core / mc-custom-contract
**分支：** master_XTD_contentConfig_20260721

---

## 背景

MP 端（后台）已实现「新天地内容配置」CRUD（见 `2026-07-21-xtd-content-config-crud-design.md`），写入 Mongo 集合 `XTDContentConfig`。现需在 C 端（小程序）新增一个只读「获取内容配置详情」接口，让消费者读取某条内容配置（一级分类 + 其下二级分类列表）。

C 端与 MP 端分属不同 host 模块、独立部署，C 端依赖链不包含 `mpcontract`/`mpcore`，故无法直接复用 MP 的 Repository/DTO/Service，需在 C 端分层内新建精简实现。

## 需求

- 提供 C 端接口 `POST /XTD/ContentConfig/Get`，入参 `MallID` + `id`，返回内容配置详情。
- **接口不校验登录**（无 `@UserLoginValidate`、无权限点）。
- C 端仅返回**启用且未删除**的记录（`Status=1` 且 `IsDel≠true`），屏蔽后台禁用/已删除的脏数据。

## 关键决策

| 项 | 决定 | 理由 |
|---|---|---|
| 入参 | 复用 C 端 `contract.base.IdRequest`（已 `extends BaseUserIdRequest→BaseMallIDRequest`，带 MallID+id） | 字段刚好满足，无需新建 Request |
| DTO | C 端新建 `XTDContentConfigDto`，不继承 `BaseDto`，仅含展示字段 | C 端无需返回 Creator/Updator/CreateTime/IsDel/Status 等后台字段 |
| 数据源 | C 端 Repository 直读同一 `XTDContentConfig` 集合（MP 写入） | 实体在 `mc-custom-pojo`，core 与 mpcore 均可访问 |
| 状态过滤 | C 端 `getConfigById` 额外加 `Status=1 AND IsDel≠true` | C 端只暴露启用内容，与 MP 后台查看行为区分 |
| 登录/权限 | 不校验登录、不加权限点 | 按需求，内容配置为公开内容 |
| 路径 | `/XTD/ContentConfig/Get`（与 MP 同名） | host-api 与 host-mp 独立部署，全路径相同不冲突 |
| 错误处理 | `new BizResult(code, msg)`，不抛 `BizException` | 对标现有 C 端 XTD Service 风格 |

## 架构

遵循 CLAUDE.md 的 API 分层规范，新增内容仅落在 XTD 模块内，**不修改任何公共层代码**：

```
mc-custom-contract  → C 端 DTO XTDContentConfigDto（含 ModuleDto）
mc-custom-core      → XTDContentConfigRepository（读 XTDContentConfig 集合）+ XTDService 新增 getContentConfig
mc-custom-host-api  → XTDController 新增 /ContentConfig/Get（不加登录校验）
```

## 组件设计

### 1. C 端 DTO `XTDContentConfigDto`

**路径：** `mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/dto/xtd/contentconfig/XTDContentConfigDto.java`

字段与 MP 版对齐（消费端用大写 Pascal 命名），但不继承 `BaseDto`，只保留展示字段：

```java
package com.jd.mallcoo.custom.contract.dto.xtd.contentconfig;

import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.List;

/**
 * 新天地 内容配置 DTO（C 端）
 */
public class XTDContentConfigDto {
    @JsonProperty("ID")
    private Long id;
    @JsonProperty("Rank")
    private Integer rank;
    @JsonProperty("FirstName")
    private String firstName;
    @JsonProperty("FirstImage")
    private String firstImage;
    @JsonProperty("DisplayType")
    private Integer displayType;
    @JsonProperty("Modules")
    private List<ModuleDto> modules;

    public static class ModuleDto {
        @JsonProperty("Id")
        private Long id;
        @JsonProperty("Name")
        private String name;
        @JsonProperty("Image")
        private String image;
        // getter/setter
    }
    // getter/setter
}
```

> `Status`/`IsDel`/`Creator` 等后台字段不返回。

### 2. Request

复用 `com.jd.mallcoo.custom.contract.base.IdRequest`（已带 `MallID` + `id`，`validate()` 校验 `id>=0`）。**不新建 Request 类。**

### 3. C 端 Repository `XTDContentConfigRepository`

**路径：** `mc-custom-core/src/main/java/com/jd/mallcoo/custom/core/repository/mongo/xtd/contentconfig/XTDContentConfigRepository.java`

继承 C 端 `BaseRepository<XTDContentConfig>`（拿 `mongoTemplate`），读同一集合，带状态过滤：

```java
@Repository
public class XTDContentConfigRepository extends BaseRepository<XTDContentConfig> {
    /**
     * 根据 id + mallId 查单条（仅返回启用且未删除的记录）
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

> 与 MP 的 `getConfigById` 唯一差别：多 `.and("Status").is(1).and(DBConsts.IS_DEL).ne(true)`。

### 4. Service（C 端 `XTDService` 新增 `//region 内容配置`）

注入新 repository，新增一个方法（放类末尾）：

```java
@Autowired
private XTDContentConfigRepository xtdContentConfigRepository;

/**
 * 根据 id 获取内容配置详情（C 端：仅启用且未删除）
 */
public BizResult<XTDContentConfigDto> getContentConfig(IdRequest request) {
    XTDContentConfig config = xtdContentConfigRepository.getConfigById(request.getId(), request.getMallID());
    if (config == null) {
        return new BizResult<>(0, "内容配置不存在");
    }
    return new BizResult<>(ModelConverterUtil.toVo(config, XTDContentConfigDto.class));
}
```

> `ModelConverterUtil.toVo`（STRICT 匹配）：实体 `id/rank/firstName/firstImage/displayType/modules` ↔ DTO 同名属性自动映射；嵌套 `List<Module>` ↔ `List<ModuleDto>` 同名属性亦自动映射。

### 5. Controller（C 端 `mc-custom-host-api/XTDController.java` 新增）

文件末尾 `//region 会籍调整` 之后新增 `//region 内容配置`：

```java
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
```

- **不加 `@UserLoginValidate`**（按需求不校验登录）。
- 全路径 `/XTD/ContentConfig/Get`，与 MP 同名；host-api 与 host-mp 独立部署，不冲突。

## 数据流

```
小程序 POST /XTD/ContentConfig/Get  (MallID + id)
  → C端 XTDController.getContentConfig(IdRequest)
  → XTDService.getContentConfig(IdRequest)
    → xtdContentConfigRepository.getConfigById(id, mallId)
        Criteria: _id=id AND MallID=mallId AND Status=1 AND IsDel≠true
        mongoTemplate.findOne → XTDContentConfig（与 MP 同一集合，MP 写入的数据）
    → config==null → return BizResult(0, "内容配置不存在")
    → ModelConverterUtil.toVo(config, XTDContentConfigDto.class)
        嵌套 List<Module> → List<ModuleDto> 自动映射
  → return BizResult(XTDContentConfigDto)
```

## 错误处理

用 `new BizResult(code, msg)` 返回业务错误，不抛 `BizException`：

| 场景 | code | msg |
|------|------|-----|
| 记录不存在 / 已禁用 / 已删除（getConfigById 返回 null） | 0 | "内容配置不存在" |

无登录拦截、无权限点。`IdRequest.validate()` 已在框架层校验 `id>=0`，无需 Service 内重复。

## 测试

按项目惯例不强制单测，验证以本地编译 + 启动 + 接口联调为准：

- `mvn package -pl mc-custom-host-api -am -DskipTests -q` 编译通过
- 启动 host-api 服务，Postman 调 `/XTD/ContentConfig/Get`：
  - 传 MP 端已存在且 `Status=1` 的 `(MallID, id)` → 返回详情，含 Modules 嵌套列表
  - 传 `Status=0`（禁用）的 id → 返回 `0 / "内容配置不存在"`（验证状态过滤生效）
  - 传已逻辑删除的 id → 返回 `0 / "内容配置不存在"`
  - 传不存在的 id → 返回 `0 / "内容配置不存在"`
  - 传错误 MallID（同 id 不同商场）→ 返回 `0 / "内容配置不存在"`（验证 MallID 双重过滤防越权）

## 改动文件清单

| 模块 | 文件 | 操作 |
|------|------|------|
| mc-custom-contract | `dto/xtd/contentconfig/XTDContentConfigDto.java` | 新增 |
| mc-custom-core | `repository/mongo/xtd/contentconfig/XTDContentConfigRepository.java` | 新增 |
| mc-custom-core | `service/custom/XTDService.java` | 修改（注入 repository + 新增 getContentConfig + import） |
| mc-custom-host-api | `host/open/web/controller/XTDController.java` | 修改（新增 region + getContentConfig 方法 + import） |

**不修改范围：** `BaseEntity`、`BaseMallIdEntity`、`BaseRepository`、`DBConsts`、`BizResult`、`BizException`、`ServiceBase`、根 POM、公共层 DTO/基类，以及 MP 端任何已有代码。

## 非目标（YAGNI）

- 不在 C 端做内容配置的列表/新增/编辑/删除接口（后台已在 MP 端实现，C 端只需详情读取）
- 不加登录校验
- 不返回后台管理字段（Creator/Updator/CreateTime/IsDel/Status）