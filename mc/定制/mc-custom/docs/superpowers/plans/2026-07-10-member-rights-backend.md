# 会员权益管理 后端实现计划（mc-custom）

> **面向 AI 代理的工作者：** 必需子技能：使用 superpowers:subagent-driven-development（推荐）或 superpowers:executing-plans 逐任务实现此计划。步骤使用复选框（`- [ ]`）语法来跟踪进度。
>
> **本计划范围：** 仅 mc-custom 后端（POJO + DTO + Service + Controller + 权限点 + 索引文档）。mp.custom 前端与 Weapp.Custom 小程序各有独立计划，且依赖本计划全部完成并编译重启通过后方可启动。

**目标：** 为新天地 V3 实现会员权益管理后端，包含权益分类 CRUD、权益 CRUD（含卡级-图片多对多关联）、卡级背景图全局配置 CRUD，以及 C 端「我的权益」聚合查询接口。

**架构：** 遵循 mc-custom 分层（POJO → mpcontract/contract DTO → mpcore/core Service → host-mp/host-api Controller），MongoDB 4 集合，卡级字典复用会员体系（`clientUser.getMemberCardConfig`），不维护卡级字典。权益↔卡级多对多，图片随卡级存关联表。

**技术栈：** Java 8+ / Spring Boot / MongoDB / Swagger

**项目缩写：** XTD3（新天地 V3）

**设计规格：** `mp.custom/docs/superpowers/specs/2026-07-10-member-rights-management-design.md`

**参考模板：** 光环宠物 `GHPet` 系列（`GHPetMpController` / `GHPetMpService` / `GHPetBreed` / `GHQueryPetListRequest` / `GHMpPetListResponse`），不复用星动权益（xingdong）。

**卡级标识约定（关键）：**
- `CardLevelID` 统一存 `MemberCardConfigModel.code`（String，卡级编码）。
- 卡级字典来自 `clientUser.getMemberCardConfig(GetMemberCardConfigRequest(mallID))`，每项含 `id`(配置主键 long)/`title`(名称)/`cardLevel`(等级数字 int)/`code`(编码 String)/`photo`/`isDefault`。
- C 端当前用户卡级：`getMallcard(request)` → `GetMallCardResponse.CardLevel`(int)，在卡级字典里按 `cardLevel` 字段匹配取其 `code`。
- C 端切换卡级：前端传 `cardLevelId`（即 `code`），后端按 `code` 过滤 `Xtd3RightsCardLevel.CardLevelID`。
- C 端返回的 `currentCardLevel`/`cardLevels` 的 `id` 字段 = 卡级 `code`，`name` = `title`。

---

## 文件结构

| 文件 | 职责 |
|------|------|
| `mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mongo/custom/xtd3/Xtd3RightsCategory.java` | 权益分类实体 |
| `mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mongo/custom/xtd3/Xtd3Rights.java` | 权益主表实体 |
| `mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mongo/custom/xtd3/Xtd3RightsCardLevel.java` | 权益-卡级关联实体（图片随卡级） |
| `mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mongo/custom/xtd3/Xtd3CardLevelBg.java` | 卡级背景图全局配置实体 |
| `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/Xtd3QueryCategoryListRequest.java` | 分类列表查询 Request |
| `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/Xtd3SaveCategoryRequest.java` | 分类保存 Request |
| `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/Xtd3ChangeStatusRequest.java` | 通用状态切换 Request（分类/权益共用） |
| `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/Xtd3DeleteRequest.java` | 通用删除 Request（分类用） |
| `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/Xtd3QueryRightsPageRequest.java` | 权益分页查询 Request |
| `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/Xtd3SaveRightsRequest.java` | 权益保存 Request（含卡级-图片列表） |
| `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/Xtd3GetRightsRequest.java` | 权益详情 Request |
| `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/Xtd3SaveCardLevelBgRequest.java` | 卡级背景图保存 Request |
| `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/response/xtd3/Xtd3CategoryListResponse.java` | 分类列表 Response |
| `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/response/xtd3/Xtd3RightsPageResponse.java` | 权益分页 Response |
| `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/response/xtd3/Xtd3RightsDetailResponse.java` | 权益详情 Response（编辑回显） |
| `mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/response/xtd3/Xtd3CardLevelBgResponse.java` | 卡级背景图列表 Response |
| `mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/request/xtd3/Xtd3GetMyRightsRequest.java` | C 端我的权益 Request |
| `mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/response/xtd3/Xtd3MyRightsResponse.java` | C 端我的权益 Response |
| `mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/service/custom/XTD3MpService.java` | 后台 Service |
| `mc-custom-core/src/main/java/com/jd/mallcoo/custom/core/service/custom/XTD3Service.java` | C 端 Service |
| `mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/controller/XTD3MpController.java` | 后台 Controller |
| `mc-custom-host-api/src/main/java/com/jd/mallcoo/custom/host/open/web/controller/XTD3Controller.java` | C 端 Controller |
| `mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/core/PermissionList.java` | 追加 4 个权限常量 |
| `mc-custom/docs/db/Xtd3RightsCategory.md` | 分类集合索引文档 |
| `mc-custom/docs/db/Xtd3Rights.md` | 权益集合索引文档 |
| `mc-custom/docs/db/Xtd3RightsCardLevel.md` | 关联集合索引文档 |
| `mc-custom/docs/db/Xtd3CardLevelBg.md` | 背景图集合索引文档 |

---

## 任务 1：POJO 实体类

**文件：**
- 创建：`mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mongo/custom/xtd3/Xtd3RightsCategory.java`
- 创建：`mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mongo/custom/xtd3/Xtd3Rights.java`
- 创建：`mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mongo/custom/xtd3/Xtd3RightsCardLevel.java`
- 创建：`mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mongo/custom/xtd3/Xtd3CardLevelBg.java`

- [ ] **步骤 1：创建 Xtd3RightsCategory**

```java
package com.jd.mallcoo.custom.pojo.mongo.custom.xtd3;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 新天地V3 权益分类（全局字典）
 */
@Document(collection = "Xtd3RightsCategory")
public class Xtd3RightsCategory extends BaseMallIdEntity {

    /** 分类名称 */
    @Field(value = "Name")
    private String name;

    /** 分类 icon 图片地址 */
    @Field(value = "Icon")
    private String icon;

    /** 排序 */
    @Field(value = "Sort")
    private Integer sort;

    /** 状态：1启用 0停用 */
    @Field(value = "Status")
    private Integer status = 1;

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getIcon() { return icon; }
    public void setIcon(String icon) { this.icon = icon; }
    public Integer getSort() { return sort; }
    public void setSort(Integer sort) { this.sort = sort; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
}
```

- [ ] **步骤 2：创建 Xtd3Rights**

```java
package com.jd.mallcoo.custom.pojo.mongo.custom.xtd3;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 新天地V3 权益主表
 */
@Document(collection = "Xtd3Rights")
public class Xtd3Rights extends BaseMallIdEntity {

    /** 权益名称 */
    @Field(value = "Name")
    private String name;

    /** 状态：1启用 0停用 */
    @Field(value = "Status")
    private Integer status = 1;

    /** 展示期限类型：1长期 2时间段 */
    @Field(value = "DisplayType")
    private Integer displayType;

    /** 起始时间（DisplayType=1 时为空） */
    @Field(value = "StartTime")
    private LocalDateTime startTime;

    /** 结束时间（DisplayType=1 时为空） */
    @Field(value = "EndTime")
    private LocalDateTime endTime;

    /** 权重（C 端降序排序） */
    @Field(value = "Weight")
    private Integer weight;

    /** 类型：1海报 2月月领券 */
    @Field(value = "Type")
    private Integer type;

    /** 调整地址（跳转链接） */
    @Field(value = "RedirectUrl")
    private String redirectUrl;

    /** 所属权益分类 ID */
    @Field(value = "CategoryID")
    private Long categoryID;

    /** 关联会员优惠（Type=2 时必填） */
    @Field(value = "MemberPromotionID")
    private String memberPromotionID;

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public Integer getDisplayType() { return displayType; }
    public void setDisplayType(Integer displayType) { this.displayType = displayType; }
    public LocalDateTime getStartTime() { return startTime; }
    public void setStartTime(LocalDateTime startTime) { this.startTime = startTime; }
    public LocalDateTime getEndTime() { return endTime; }
    public void setEndTime(LocalDateTime endTime) { this.endTime = endTime; }
    public Integer getWeight() { return weight; }
    public void setWeight(Integer weight) { this.weight = weight; }
    public Integer getType() { return type; }
    public void setType(Integer type) { this.type = type; }
    public String getRedirectUrl() { return redirectUrl; }
    public void setRedirectUrl(String redirectUrl) { this.redirectUrl = redirectUrl; }
    public Long getCategoryID() { return categoryID; }
    public void setCategoryID(Long categoryID) { this.categoryID = categoryID; }
    public String getMemberPromotionID() { return memberPromotionID; }
    public void setMemberPromotionID(String memberPromotionID) { this.memberPromotionID = memberPromotionID; }
}
```

- [ ] **步骤 3：创建 Xtd3RightsCardLevel**

```java
package com.jd.mallcoo.custom.pojo.mongo.custom.xtd3;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 新天地V3 权益-卡级关联（多对多，图片随卡级）
 */
@Document(collection = "Xtd3RightsCardLevel")
public class Xtd3RightsCardLevel extends BaseMallIdEntity {

    /** 权益 ID */
    @Field(value = "RightsID")
    private Long rightsID;

    /** 卡级编码（MemberCardConfigModel.code） */
    @Field(value = "CardLevelID")
    private String cardLevelID;

    /** 该卡级下权益图片 */
    @Field(value = "Image")
    private String image;

    public Long getRightsID() { return rightsID; }
    public void setRightsID(Long rightsID) { this.rightsID = rightsID; }
    public String getCardLevelID() { return cardLevelID; }
    public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
    public String getImage() { return image; }
    public void setImage(String image) { this.image = image; }
}
```

- [ ] **步骤 4：创建 Xtd3CardLevelBg**

```java
package com.jd.mallcoo.custom.pojo.mongo.custom.xtd3;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 新天地V3 卡级背景图全局配置
 */
@Document(collection = "Xtd3CardLevelBg")
public class Xtd3CardLevelBg extends BaseMallIdEntity {

    /** 卡级编码（MemberCardConfigModel.code） */
    @Field(value = "CardLevelID")
    private String cardLevelID;

    /** 卡级背景图 */
    @Field(value = "BackgroundImage")
    private String backgroundImage;

    public String getCardLevelID() { return cardLevelID; }
    public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
    public String getBackgroundImage() { return backgroundImage; }
    public void setBackgroundImage(String backgroundImage) { this.backgroundImage = backgroundImage; }
}
```

- [ ] **步骤 5：编译验证 POJO**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom/source
mvn compile -pl mc-custom-pojo -q
```
预期：BUILD SUCCESS，无编译错误。

- [ ] **步骤 6：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom
git add source/mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mongo/custom/xtd3/
git commit -m "feat(xtd3): 新增会员权益管理 4 个 MongoDB 实体类"
```

---

## 任务 2：后台 Request DTO（mpcontract）

**文件：**
- 创建：`mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/Xtd3QueryCategoryListRequest.java`
- 创建：`mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/Xtd3SaveCategoryRequest.java`
- 创建：`mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/Xtd3ChangeStatusRequest.java`
- 创建：`mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/Xtd3DeleteRequest.java`
- 创建：`mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/Xtd3QueryRightsPageRequest.java`
- 创建：`mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/Xtd3SaveRightsRequest.java`
- 创建：`mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/Xtd3GetRightsRequest.java`
- 创建：`mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/Xtd3SaveCardLevelBgRequest.java`

- [ ] **步骤 1：创建 Xtd3QueryCategoryListRequest**

```java
package com.jd.mallcoo.custom.mp.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class Xtd3QueryCategoryListRequest extends BaseMallIDRequest {

    @JsonProperty("Name")
    @ApiModelProperty(value = "分类名称（精确匹配，可选）")
    private String name;

    @JsonProperty("Status")
    @ApiModelProperty(value = "状态：1启用 0停用，可选")
    private Integer status;

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
}
```

- [ ] **步骤 2：创建 Xtd3SaveCategoryRequest**

```java
package com.jd.mallcoo.custom.mp.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class Xtd3SaveCategoryRequest extends BaseMallIDRequest {

    @JsonProperty("ID")
    @ApiModelProperty(value = "分类ID，0表示新增")
    private Long id;

    @JsonProperty("Name")
    @ApiModelProperty(value = "分类名称")
    private String name;

    @JsonProperty("Icon")
    @ApiModelProperty(value = "分类icon图片地址")
    private String icon;

    @JsonProperty("Sort")
    @ApiModelProperty(value = "排序")
    private Integer sort;

    @JsonProperty("Status")
    @ApiModelProperty(value = "状态：1启用 0停用")
    private Integer status;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getIcon() { return icon; }
    public void setIcon(String icon) { this.icon = icon; }
    public Integer getSort() { return sort; }
    public void setSort(Integer sort) { this.sort = sort; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
}
```

- [ ] **步骤 3：创建 Xtd3ChangeStatusRequest（分类/权益共用）**

```java
package com.jd.mallcoo.custom.mp.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class Xtd3ChangeStatusRequest extends BaseMallIDRequest {

    @JsonProperty("ID")
    @ApiModelProperty(value = "记录ID")
    private Long id;

    @JsonProperty("Status")
    @ApiModelProperty(value = "目标状态：1启用 0停用")
    private Integer status;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
}
```

- [ ] **步骤 4：创建 Xtd3DeleteRequest（分类用）**

```java
package com.jd.mallcoo.custom.mp.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class Xtd3DeleteRequest extends BaseMallIDRequest {

    @JsonProperty("ID")
    @ApiModelProperty(value = "分类ID")
    private Long id;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
}
```

- [ ] **步骤 5：创建 Xtd3QueryRightsPageRequest**

```java
package com.jd.mallcoo.custom.mp.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class Xtd3QueryRightsPageRequest extends BaseMallIDRequest {

    @JsonProperty("Name")
    @ApiModelProperty(value = "权益名称（精确匹配，可选）")
    private String name;

    @JsonProperty("Status")
    @ApiModelProperty(value = "状态：1启用 0停用，可选")
    private Integer status;

    @JsonProperty("DisplayType")
    @ApiModelProperty(value = "展示期限类型：1长期 2时间段，可选")
    private Integer displayType;

    @JsonProperty("CardLevelID")
    @ApiModelProperty(value = "卡级编码，可选（按卡级筛选适配权益）")
    private String cardLevelID;

    @JsonProperty("CategoryID")
    @ApiModelProperty(value = "所属分类ID，可选")
    private Long categoryID;

    @JsonProperty("PageIndex")
    @ApiModelProperty(value = "页码，从1开始")
    private Integer pageIndex;

    @JsonProperty("PageSize")
    @ApiModelProperty(value = "每页条数")
    private Integer pageSize;

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public Integer getDisplayType() { return displayType; }
    public void setDisplayType(Integer displayType) { this.displayType = displayType; }
    public String getCardLevelID() { return cardLevelID; }
    public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
    public Long getCategoryID() { return categoryID; }
    public void setCategoryID(Long categoryID) { this.categoryID = categoryID; }
    public Integer getPageIndex() { return pageIndex; }
    public void setPageIndex(Integer pageIndex) { this.pageIndex = pageIndex; }
    public Integer getPageSize() { return pageSize; }
    public void setPageSize(Integer pageSize) { this.pageSize = pageSize; }
}
```

- [ ] **步骤 6：创建 Xtd3SaveRightsRequest（含卡级-图片列表）**

```java
package com.jd.mallcoo.custom.mp.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class Xtd3SaveRightsRequest extends BaseMallIDRequest {

    @JsonProperty("ID")
    @ApiModelProperty(value = "权益ID，0表示新增")
    private Long id;

    @JsonProperty("Name")
    @ApiModelProperty(value = "权益名称")
    private String name;

    @JsonProperty("Status")
    @ApiModelProperty(value = "状态：1启用 0停用")
    private Integer status;

    @JsonProperty("DisplayType")
    @ApiModelProperty(value = "展示期限类型：1长期 2时间段")
    private Integer displayType;

    @JsonProperty("StartTime")
    @ApiModelProperty(value = "起始时间（DisplayType=1 时为空）")
    private LocalDateTime startTime;

    @JsonProperty("EndTime")
    @ApiModelProperty(value = "结束时间（DisplayType=1 时为空）")
    private LocalDateTime endTime;

    @JsonProperty("Weight")
    @ApiModelProperty(value = "权重（C 端降序排序）")
    private Integer weight;

    @JsonProperty("Type")
    @ApiModelProperty(value = "类型：1海报 2月月领券")
    private Integer type;

    @JsonProperty("RedirectUrl")
    @ApiModelProperty(value = "调整地址（跳转链接）")
    private String redirectUrl;

    @JsonProperty("CategoryID")
    @ApiModelProperty(value = "所属权益分类ID")
    private Long categoryID;

    @JsonProperty("MemberPromotionID")
    @ApiModelProperty(value = "关联会员优惠（Type=2 时必填）")
    private String memberPromotionID;

    @JsonProperty("CardLevels")
    @ApiModelProperty(value = "卡级-图片关联列表，至少一条")
    private List<CardLevelItem> cardLevels;

    public static class CardLevelItem {
        @JsonProperty("CardLevelID")
        @ApiModelProperty(value = "卡级编码")
        private String cardLevelID;

        @JsonProperty("Image")
        @ApiModelProperty(value = "该卡级下权益图片")
        private String image;

        public String getCardLevelID() { return cardLevelID; }
        public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
        public String getImage() { return image; }
        public void setImage(String image) { this.image = image; }
    }

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public Integer getDisplayType() { return displayType; }
    public void setDisplayType(Integer displayType) { this.displayType = displayType; }
    public LocalDateTime getStartTime() { return startTime; }
    public void setStartTime(LocalDateTime startTime) { this.startTime = startTime; }
    public LocalDateTime getEndTime() { return endTime; }
    public void setEndTime(LocalDateTime endTime) { this.endTime = endTime; }
    public Integer getWeight() { return weight; }
    public void setWeight(Integer weight) { this.weight = weight; }
    public Integer getType() { return type; }
    public void setType(Integer type) { this.type = type; }
    public String getRedirectUrl() { return redirectUrl; }
    public void setRedirectUrl(String redirectUrl) { this.redirectUrl = redirectUrl; }
    public Long getCategoryID() { return categoryID; }
    public void setCategoryID(Long categoryID) { this.categoryID = categoryID; }
    public String getMemberPromotionID() { return memberPromotionID; }
    public void setMemberPromotionID(String memberPromotionID) { this.memberPromotionID = memberPromotionID; }
    public List<CardLevelItem> getCardLevels() { return cardLevels; }
    public void setCardLevels(List<CardLevelItem> cardLevels) { this.cardLevels = cardLevels; }
}
```

- [ ] **步骤 7：创建 Xtd3GetRightsRequest**

```java
package com.jd.mallcoo.custom.mp.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class Xtd3GetRightsRequest extends BaseMallIDRequest {

    @JsonProperty("ID")
    @ApiModelProperty(value = "权益ID")
    private Long id;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
}
```

- [ ] **步骤 8：创建 Xtd3SaveCardLevelBgRequest（批量保存）**

```java
package com.jd.mallcoo.custom.mp.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class Xtd3SaveCardLevelBgRequest extends BaseMallIDRequest {

    @JsonProperty("List")
    @ApiModelProperty(value = "卡级背景图列表")
    private List<CardLevelBgItem> list;

    public static class CardLevelBgItem {
        @JsonProperty("CardLevelID")
        @ApiModelProperty(value = "卡级编码")
        private String cardLevelID;

        @JsonProperty("BackgroundImage")
        @ApiModelProperty(value = "卡级背景图")
        private String backgroundImage;

        public String getCardLevelID() { return cardLevelID; }
        public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
        public String getBackgroundImage() { return backgroundImage; }
        public void setBackgroundImage(String backgroundImage) { this.backgroundImage = backgroundImage; }
    }

    public List<CardLevelBgItem> getList() { return list; }
    public void setList(List<CardLevelBgItem> list) { this.list = list; }
}
```

- [ ] **步骤 9：编译验证 Request DTO**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom/source
mvn compile -pl mc-custom-mpcontract -am -q
```
预期：BUILD SUCCESS。

- [ ] **步骤 10：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom
git add source/mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/xtd3/
git commit -m "feat(xtd3): 新增会员权益后台 8 个 Request DTO"
```

---

## 任务 3：后台 Response DTO（mpcontract）

**文件：**
- 创建：`mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/response/xtd3/Xtd3CategoryListResponse.java`
- 创建：`mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/response/xtd3/Xtd3RightsPageResponse.java`
- 创建：`mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/response/xtd3/Xtd3RightsDetailResponse.java`
- 创建：`mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/response/xtd3/Xtd3CardLevelBgResponse.java`

- [ ] **步骤 1：创建 Xtd3CategoryListResponse**

```java
package com.jd.mallcoo.custom.mp.contract.response.xtd3;

import java.util.List;

public class Xtd3CategoryListResponse {

    private List<CategoryItem> list;

    public List<CategoryItem> getList() { return list; }
    public void setList(List<CategoryItem> list) { this.list = list; }

    public static class CategoryItem {
        private Long id;
        private String name;
        private String icon;
        private Integer sort;
        private Integer status;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public String getIcon() { return icon; }
        public void setIcon(String icon) { this.icon = icon; }
        public Integer getSort() { return sort; }
        public void setSort(Integer sort) { this.sort = sort; }
        public Integer getStatus() { return status; }
        public void setStatus(Integer status) { this.status = status; }
    }
}
```

- [ ] **步骤 2：创建 Xtd3RightsPageResponse**

```java
package com.jd.mallcoo.custom.mp.contract.response.xtd3;

import java.util.List;

public class Xtd3RightsPageResponse {

    private List<RightsItem> list;
    private Integer total;
    private Integer pageIndex;
    private Integer pageSize;

    public List<RightsItem> getList() { return list; }
    public void setList(List<RightsItem> list) { this.list = list; }
    public Integer getTotal() { return total; }
    public void setTotal(Integer total) { this.total = total; }
    public Integer getPageIndex() { return pageIndex; }
    public void setPageIndex(Integer pageIndex) { this.pageIndex = pageIndex; }
    public Integer getPageSize() { return pageSize; }
    public void setPageSize(Integer pageSize) { this.pageSize = pageSize; }

    public static class RightsItem {
        private Long id;
        private String name;
        private Integer status;
        private Integer displayType;
        private String startTime;
        private String endTime;
        private Integer weight;
        private Integer type;
        private String redirectUrl;
        private Long categoryID;
        private String categoryName;
        private String memberPromotionID;
        /** 卡级编码列表（多 tag 展示用） */
        private List<String> cardLevels;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public Integer getStatus() { return status; }
        public void setStatus(Integer status) { this.status = status; }
        public Integer getDisplayType() { return displayType; }
        public void setDisplayType(Integer displayType) { this.displayType = displayType; }
        public String getStartTime() { return startTime; }
        public void setStartTime(String startTime) { this.startTime = startTime; }
        public String getEndTime() { return endTime; }
        public void setEndTime(String endTime) { this.endTime = endTime; }
        public Integer getWeight() { return weight; }
        public void setWeight(Integer weight) { this.weight = weight; }
        public Integer getType() { return type; }
        public void setType(Integer type) { this.type = type; }
        public String getRedirectUrl() { return redirectUrl; }
        public void setRedirectUrl(String redirectUrl) { this.redirectUrl = redirectUrl; }
        public Long getCategoryID() { return categoryID; }
        public void setCategoryID(Long categoryID) { this.categoryID = categoryID; }
        public String getCategoryName() { return categoryName; }
        public void setCategoryName(String categoryName) { this.categoryName = categoryName; }
        public String getMemberPromotionID() { return memberPromotionID; }
        public void setMemberPromotionID(String memberPromotionID) { this.memberPromotionID = memberPromotionID; }
        public List<String> getCardLevels() { return cardLevels; }
        public void setCardLevels(List<String> cardLevels) { this.cardLevels = cardLevels; }
    }
}
```

- [ ] **步骤 3：创建 Xtd3RightsDetailResponse（编辑回显，含卡级-图片列表）**

```java
package com.jd.mallcoo.custom.mp.contract.response.xtd3;

import java.time.LocalDateTime;
import java.util.List;

public class Xtd3RightsDetailResponse {

    private Long id;
    private String name;
    private Integer status;
    private Integer displayType;
    private LocalDateTime startTime;
    private LocalDateTime endTime;
    private Integer weight;
    private Integer type;
    private String redirectUrl;
    private Long categoryID;
    private String memberPromotionID;
    private List<CardLevelImage> cardLevels;

    public static class CardLevelImage {
        private String cardLevelID;
        private String image;

        public String getCardLevelID() { return cardLevelID; }
        public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
        public String getImage() { return image; }
        public void setImage(String image) { this.image = image; }
    }

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public Integer getDisplayType() { return displayType; }
    public void setDisplayType(Integer displayType) { this.displayType = displayType; }
    public LocalDateTime getStartTime() { return startTime; }
    public void setStartTime(LocalDateTime startTime) { this.startTime = startTime; }
    public LocalDateTime getEndTime() { return endTime; }
    public void setEndTime(LocalDateTime endTime) { this.endTime = endTime; }
    public Integer getWeight() { return weight; }
    public void setWeight(Integer weight) { this.weight = weight; }
    public Integer getType() { return type; }
    public void setType(Integer type) { this.type = type; }
    public String getRedirectUrl() { return redirectUrl; }
    public void setRedirectUrl(String redirectUrl) { this.redirectUrl = redirectUrl; }
    public Long getCategoryID() { return categoryID; }
    public void setCategoryID(Long categoryID) { this.categoryID = categoryID; }
    public String getMemberPromotionID() { return memberPromotionID; }
    public void setMemberPromotionID(String memberPromotionID) { this.memberPromotionID = memberPromotionID; }
    public List<CardLevelImage> getCardLevels() { return cardLevels; }
    public void setCardLevels(List<CardLevelImage> cardLevels) { this.cardLevels = cardLevels; }
}
```

- [ ] **步骤 4：创建 Xtd3CardLevelBgResponse**

```java
package com.jd.mallcoo.custom.mp.contract.response.xtd3;

import java.util.List;

public class Xtd3CardLevelBgResponse {

    private List<CardLevelBgItem> list;

    public List<CardLevelBgItem> getList() { return list; }
    public void setList(List<CardLevelBgItem> list) { this.list = list; }

    public static class CardLevelBgItem {
        /** 卡级编码 */
        private String cardLevelID;
        /** 卡级名称（来自会员体系，便于展示） */
        private String cardLevelName;
        private String backgroundImage;

        public String getCardLevelID() { return cardLevelID; }
        public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
        public String getCardLevelName() { return cardLevelName; }
        public void setCardLevelName(String cardLevelName) { this.cardLevelName = cardLevelName; }
        public String getBackgroundImage() { return backgroundImage; }
        public void setBackgroundImage(String backgroundImage) { this.backgroundImage = backgroundImage; }
    }
}
```

- [ ] **步骤 5：编译验证 Response DTO**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom/source
mvn compile -pl mc-custom-mpcontract -am -q
```
预期：BUILD SUCCESS。

- [ ] **步骤 6：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom
git add source/mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/response/xtd3/
git commit -m "feat(xtd3): 新增会员权益后台 4 个 Response DTO"
```

---

## 任务 4：C 端 DTO（contract）

**文件：**
- 创建：`mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/request/xtd3/Xtd3GetMyRightsRequest.java`
- 创建：`mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/response/xtd3/Xtd3MyRightsResponse.java`

- [ ] **步骤 1：创建 Xtd3GetMyRightsRequest**

```java
package com.jd.mallcoo.custom.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class Xtd3GetMyRightsRequest extends BaseUserIdRequest {

    @JsonProperty("CardLevelID")
    @ApiModelProperty(value = "卡级编码，可选（用户切换卡级时传；不传默认当前用户卡级）")
    private String cardLevelID;

    public String getCardLevelID() { return cardLevelID; }
    public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
}
```

- [ ] **步骤 2：创建 Xtd3MyRightsResponse**

```java
package com.jd.mallcoo.custom.contract.response.xtd3;

import java.util.List;

public class Xtd3MyRightsResponse {

    /** 当前用户卡级（id=卡级编码 code，name=卡级名称 title） */
    private CardLevel currentCardLevel;
    /** 可切换的卡级列表 */
    private List<CardLevel> cardLevels;
    /** 当前卡级背景图 */
    private String selectedCardLevelBg;
    /** 分类列表（带 icon，按 sort） */
    private List<Category> categories;

    public static class CardLevel {
        private String id;
        private String name;

        public String getId() { return id; }
        public void setId(String id) { this.id = id; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
    }

    public static class Category {
        private Long id;
        private String name;
        private String icon;
        private Integer sort;
        /** 该分类下、按当前卡级过滤的权益（按 weight 降序） */
        private List<Rights> rights;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public String getIcon() { return icon; }
        public void setIcon(String icon) { this.icon = icon; }
        public Integer getSort() { return sort; }
        public void setSort(Integer sort) { this.sort = sort; }
        public List<Rights> getRights() { return rights; }
        public void setRights(List<Rights> rights) { this.rights = rights; }
    }

    public static class Rights {
        private Long id;
        private String name;
        /** 类型：1海报 2月月领券 */
        private Integer type;
        /** 该卡级下的权益图片 */
        private String image;
        /** 调整地址 */
        private String redirectUrl;
        private Integer weight;
        /** 展示期限类型：1长期 2时间段 */
        private Integer displayType;
        private String startTime;
        private String endTime;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public Integer getType() { return type; }
        public void setType(Integer type) { this.type = type; }
        public String getImage() { return image; }
        public void setImage(String image) { this.image = image; }
        public String getRedirectUrl() { return redirectUrl; }
        public void setRedirectUrl(String redirectUrl) { this.redirectUrl = redirectUrl; }
        public Integer getWeight() { return weight; }
        public void setWeight(Integer weight) { this.weight = weight; }
        public Integer getDisplayType() { return displayType; }
        public void setDisplayType(Integer displayType) { this.displayType = displayType; }
        public String getStartTime() { return startTime; }
        public void setStartTime(String startTime) { this.startTime = startTime; }
        public String getEndTime() { return endTime; }
        public void setEndTime(String endTime) { this.endTime = endTime; }
    }

    public CardLevel getCurrentCardLevel() { return currentCardLevel; }
    public void setCurrentCardLevel(CardLevel currentCardLevel) { this.currentCardLevel = currentCardLevel; }
    public List<CardLevel> getCardLevels() { return cardLevels; }
    public void setCardLevels(List<CardLevel> cardLevels) { this.cardLevels = cardLevels; }
    public String getSelectedCardLevelBg() { return selectedCardLevelBg; }
    public void setSelectedCardLevelBg(String selectedCardLevelBg) { this.selectedCardLevelBg = selectedCardLevelBg; }
    public List<Category> getCategories() { return categories; }
    public void setCategories(List<Category> categories) { this.categories = categories; }
}
```

- [ ] **步骤 3：编译验证 C 端 DTO**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom/source
mvn compile -pl mc-custom-contract -am -q
```
预期：BUILD SUCCESS。

- [ ] **步骤 4：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom
git add source/mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/request/xtd3/Xtd3GetMyRightsRequest.java
git add source/mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/response/xtd3/Xtd3MyRightsResponse.java
git commit -m "feat(xtd3): 新增 C 端我的权益 Request/Response DTO"
```

---

## 任务 5：权限点注册（PermissionList 常量 + 双环境平台注册）

> **说明：** 权限点必须先在权限平台注册（测试 + 生产双环境），再在 `PermissionList.java` 加常量、Controller 加 `@CheckPermission`。平台注册走 `permission-management` skill（位于 `mc-custom/.joycode/skills/permission-management/SKILL.md`，`.claude/skills/permission-management` 为软链接）。若 skill 不可用，按 `~/.claude/rules/ecc/common/permission.md` 手动流程注册。

**文件：**
- 修改：`mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/core/PermissionList.java`

- [ ] **步骤 1：权限平台注册（测试环境）**

调用 `permission-management` skill，向用户索取测试环境 Cookie（mp-t.mallcoo.cn，siteId=76），注册以下 4 个权限点：

| name（code） | desc |
|------|------|
| `XTD3RightsView` | 会员权益-列表查看 |
| `XTD3RightsManage` | 会员权益-增删改 |
| `XTD3RightsCategoryManage` | 权益分类-增删改 |
| `XTD3RightsGlobalConfigManage` | 全局配置-增删改 |

记录返回的测试环境权限点 ID。

- [ ] **步骤 2：权限平台注册（生产环境）**

用生产环境 Cookie（mp.mallcoo.cn，siteId=76），重复步骤 1 注册同样 4 个权限点。记录返回的生产环境权限点 ID。把两套 ID 都记录到 skill 的「已注册权限点记录」中。

- [ ] **步骤 3：在 PermissionList 追加常量**

打开 `mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/core/PermissionList.java`，在 `GH_PET_AGREEMENT_EDIT` 常量后（约 650 行之后）追加：

```java
    public static final String XTD3_RIGHTS_VIEW = "XTD3RightsView";
    public static final String XTD3_RIGHTS_MANAGE = "XTD3RightsManage";
    public static final String XTD3_RIGHTS_CATEGORY_MANAGE = "XTD3RightsCategoryManage";
    public static final String XTD3_RIGHTS_GLOBAL_CONFIG_MANAGE = "XTD3RightsGlobalConfigManage";
```

- [ ] **步骤 4：编译验证**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom/source
mvn compile -pl mc-custom-host-mp -am -q
```
预期：BUILD SUCCESS。

- [ ] **步骤 5：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom
git add source/mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/core/PermissionList.java
git commit -m "feat(xtd3): 注册会员权益管理 4 个权限点常量"
```

---

## 任务 6：后台 Service（XTD3MpService）

**文件：**
- 创建：`mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/service/custom/XTD3MpService.java`

- [ ] **步骤 1：创建 XTD3MpService 骨架 + 权益分类 CRUD**

```java
package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3.*;
import com.jd.mallcoo.custom.mp.contract.response.xtd3.*;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3.Xtd3CardLevelBg;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3.Xtd3Rights;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3.Xtd3RightsCardLevel;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3.Xtd3RightsCategory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 新天地V3 会员权益管理后台服务
 */
@Service
public class XTD3MpService extends ServiceBase {

    private static final DateTimeFormatter DTF = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    @Autowired
    private MongoTemplate mongoTemplate;

    // ============ 权益分类 ============

    /**
     * 分类列表（分页/筛选）
     */
    public Xtd3CategoryListResponse queryCategoryList(Xtd3QueryCategoryListRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and("IsDel").ne(true);
        if (request.getName() != null && !request.getName().isEmpty()) {
            criteria.and("Name").is(request.getName());
        }
        if (request.getStatus() != null) {
            criteria.and("Status").is(request.getStatus());
        }
        Query query = new Query(criteria).with(Sort.by(Sort.Direction.ASC, "Sort"));
        List<Xtd3RightsCategory> list = mongoTemplate.find(query, Xtd3RightsCategory.class);

        Xtd3CategoryListResponse response = new Xtd3CategoryListResponse();
        response.setList(list.stream().map(c -> {
            Xtd3CategoryListResponse.CategoryItem item = new Xtd3CategoryListResponse.CategoryItem();
            item.setId(c.getId());
            item.setName(c.getName());
            item.setIcon(c.getIcon());
            item.setSort(c.getSort());
            item.setStatus(c.getStatus());
            return item;
        }).collect(Collectors.toList()));
        return response;
    }

    /**
     * 新增/编辑分类
     */
    public Boolean saveCategory(Xtd3SaveCategoryRequest request) {
        if (request.getName() == null || request.getName().trim().isEmpty()) {
            throw new BizException(0, "分类名称不能为空");
        }
        if (request.getId() != null && request.getId() > 0) {
            Query query = new Query(Criteria.where("_id").is(request.getId()));
            Update update = new Update()
                    .set("Name", request.getName())
                    .set("Icon", request.getIcon())
                    .set("Sort", request.getSort() != null ? request.getSort() : 0)
                    .set("Status", request.getStatus() != null ? request.getStatus() : 1)
                    .set("UpdateTime", LocalDateTime.now());
            mongoTemplate.updateFirst(query, update, Xtd3RightsCategory.class);
        } else {
            Xtd3RightsCategory category = new Xtd3RightsCategory();
            category.setName(request.getName());
            category.setIcon(request.getIcon());
            category.setSort(request.getSort() != null ? request.getSort() : 0);
            category.setStatus(request.getStatus() != null ? request.getStatus() : 1);
            defaualVal(category, request);
            mongoTemplate.insert(category);
        }
        return true;
    }

    /**
     * 分类启用/停用
     */
    public Boolean changeCategoryStatus(Xtd3ChangeStatusRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException(0, "ID不能为空");
        }
        Query query = new Query(Criteria.where("_id").is(request.getId()));
        Update update = new Update()
                .set("Status", request.getStatus())
                .set("UpdateTime", LocalDateTime.now());
        mongoTemplate.updateFirst(query, update, Xtd3RightsCategory.class);
        return true;
    }

    /**
     * 分类删除（软删除）
     */
    public Boolean deleteCategory(Xtd3DeleteRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException(0, "ID不能为空");
        }
        Query query = new Query(Criteria.where("_id").is(request.getId()));
        Update update = new Update().set("IsDel", true).set("UpdateTime", LocalDateTime.now());
        mongoTemplate.updateFirst(query, update, Xtd3RightsCategory.class);
        return true;
    }
}
```

- [ ] **步骤 2：在 XTD3MpService 追加权益分页查询方法**

在类内追加：

```java
    // ============ 权益主表 ============

    /**
     * 权益分页查询
     */
    public Xtd3RightsPageResponse queryRightsPage(Xtd3QueryRightsPageRequest request) {
        int pageIndex = request.getPageIndex() != null ? request.getPageIndex() : 1;
        int pageSize = request.getPageSize() != null ? request.getPageSize() : 20;

        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and("IsDel").ne(true);
        if (request.getName() != null && !request.getName().isEmpty()) {
            criteria.and("Name").is(request.getName());
        }
        if (request.getStatus() != null) {
            criteria.and("Status").is(request.getStatus());
        }
        if (request.getDisplayType() != null) {
            criteria.and("DisplayType").is(request.getDisplayType());
        }
        if (request.getCategoryID() != null && request.getCategoryID() > 0) {
            criteria.and("CategoryID").is(request.getCategoryID());
        }

        // 按卡级筛选：先查关联表得到 RightsID 集合，再 in 过滤
        if (request.getCardLevelID() != null && !request.getCardLevelID().isEmpty()) {
            Query clQuery = new Query(Criteria.where("CardLevelID").is(request.getCardLevelID())
                    .and("IsDel").ne(true));
            List<Xtd3RightsCardLevel> clList = mongoTemplate.find(clQuery, Xtd3RightsCardLevel.class);
            List<Long> rightsIds = clList.stream().map(Xtd3RightsCardLevel::getRightsID)
                    .filter(Objects::nonNull).distinct().collect(Collectors.toList());
            if (rightsIds.isEmpty()) {
                Xtd3RightsPageResponse empty = new Xtd3RightsPageResponse();
                empty.setList(new ArrayList<>());
                empty.setTotal(0);
                empty.setPageIndex(pageIndex);
                empty.setPageSize(pageSize);
                return empty;
            }
            criteria.and("_id").in(rightsIds);
        }

        Query query = new Query(criteria);
        long total = mongoTemplate.count(query, Xtd3Rights.class);
        query.with(Sort.by(Sort.Direction.DESC, "Weight"))
                .skip((long) (pageIndex - 1) * pageSize)
                .limit(pageSize);
        List<Xtd3Rights> list = mongoTemplate.find(query, Xtd3Rights.class);

        // 分类名称映射
        List<Long> categoryIds = list.stream().map(Xtd3Rights::getCategoryID)
                .filter(Objects::nonNull).distinct().collect(Collectors.toList());
        Map<Long, String> categoryNameMap = new HashMap<>();
        if (!categoryIds.isEmpty()) {
            List<Xtd3RightsCategory> cats = mongoTemplate.find(
                    new Query(Criteria.where("_id").in(categoryIds)), Xtd3RightsCategory.class);
            cats.forEach(c -> categoryNameMap.put(c.getId(), c.getName()));
        }

        // 卡级列表映射（按权益 ID 批量查关联）
        List<Long> rightsIds = list.stream().map(Xtd3Rights::getId).collect(Collectors.toList());
        Map<Long, List<String>> cardLevelMap = new HashMap<>();
        if (!rightsIds.isEmpty()) {
            List<Xtd3RightsCardLevel> clAll = mongoTemplate.find(
                    new Query(Criteria.where("RightsID").in(rightsIds).and("IsDel").ne(true)),
                    Xtd3RightsCardLevel.class);
            for (Xtd3RightsCardLevel cl : clAll) {
                cardLevelMap.computeIfAbsent(cl.getRightsID(), k -> new ArrayList<>())
                        .add(cl.getCardLevelID());
            }
        }

        Xtd3RightsPageResponse response = new Xtd3RightsPageResponse();
        response.setList(list.stream().map(r -> {
            Xtd3RightsPageResponse.RightsItem item = new Xtd3RightsPageResponse.RightsItem();
            item.setId(r.getId());
            item.setName(r.getName());
            item.setStatus(r.getStatus());
            item.setDisplayType(r.getDisplayType());
            item.setStartTime(r.getStartTime() != null ? r.getStartTime().format(DTF) : null);
            item.setEndTime(r.getEndTime() != null ? r.getEndTime().format(DTF) : null);
            item.setWeight(r.getWeight());
            item.setType(r.getType());
            item.setRedirectUrl(r.getRedirectUrl());
            item.setCategoryID(r.getCategoryID());
            item.setCategoryName(categoryNameMap.get(r.getCategoryID()));
            item.setMemberPromotionID(r.getMemberPromotionID());
            item.setCardLevels(cardLevelMap.getOrDefault(r.getId(), new ArrayList<>()));
            return item;
        }).collect(Collectors.toList()));
        response.setTotal((int) total);
        response.setPageIndex(pageIndex);
        response.setPageSize(pageSize);
        return response;
    }
```

- [ ] **步骤 3：在 XTD3MpService 追加权益保存方法（含卡级-图片关联全量重写）**

在类内追加：

```java
    /**
     * 新增/编辑权益（含卡级-图片关联列表；月月领券带会员优惠）
     */
    public Boolean saveRights(Xtd3SaveRightsRequest request) {
        if (request.getName() == null || request.getName().trim().isEmpty()) {
            throw new BizException(0, "权益名称不能为空");
        }
        if (request.getType() == null) {
            throw new BizException(0, "类型不能为空");
        }
        // 类型=月月领券时必须选择会员优惠
        if (request.getType() == 2
                && (request.getMemberPromotionID() == null || request.getMemberPromotionID().isEmpty())) {
            throw new BizException(0, "月月领券类型必须选择会员优惠");
        }
        // 卡级-图片关联至少一条
        if (request.getCardLevels() == null || request.getCardLevels().isEmpty()) {
            throw new BizException(0, "至少配置一个卡级-图片关联");
        }

        Long rightsId;
        if (request.getId() != null && request.getId() > 0) {
            rightsId = request.getId();
            Query query = new Query(Criteria.where("_id").is(rightsId));
            Update update = new Update()
                    .set("Name", request.getName())
                    .set("Status", request.getStatus() != null ? request.getStatus() : 1)
                    .set("DisplayType", request.getDisplayType())
                    .set("StartTime", request.getDisplayType() != null && request.getDisplayType() == 1 ? null : request.getStartTime())
                    .set("EndTime", request.getDisplayType() != null && request.getDisplayType() == 1 ? null : request.getEndTime())
                    .set("Weight", request.getWeight() != null ? request.getWeight() : 0)
                    .set("Type", request.getType())
                    .set("RedirectUrl", request.getRedirectUrl())
                    .set("CategoryID", request.getCategoryID())
                    .set("MemberPromotionID", request.getType() == 2 ? request.getMemberPromotionID() : null)
                    .set("UpdateTime", LocalDateTime.now());
            mongoTemplate.updateFirst(query, update, Xtd3Rights.class);
        } else {
            Xtd3Rights rights = new Xtd3Rights();
            rights.setName(request.getName());
            rights.setStatus(request.getStatus() != null ? request.getStatus() : 1);
            rights.setDisplayType(request.getDisplayType());
            rights.setStartTime(request.getDisplayType() != null && request.getDisplayType() == 1 ? null : request.getStartTime());
            rights.setEndTime(request.getDisplayType() != null && request.getDisplayType() == 1 ? null : request.getEndTime());
            rights.setWeight(request.getWeight() != null ? request.getWeight() : 0);
            rights.setType(request.getType());
            rights.setRedirectUrl(request.getRedirectUrl());
            rights.setCategoryID(request.getCategoryID());
            rights.setMemberPromotionID(request.getType() == 2 ? request.getMemberPromotionID() : null);
            defaualVal(rights, request);
            mongoTemplate.insert(rights);
            rightsId = rights.getId();
        }

        // 卡级-图片关联全量重写：先软删旧关联，再插入新关联
        Query oldQuery = new Query(Criteria.where("RightsID").is(rightsId).and("IsDel").ne(true));
        mongoTemplate.updateMulti(oldQuery, new Update().set("IsDel", true).set("UpdateTime", LocalDateTime.now()),
                Xtd3RightsCardLevel.class);
        for (Xtd3SaveRightsRequest.CardLevelItem item : request.getCardLevels()) {
            Xtd3RightsCardLevel cl = new Xtd3RightsCardLevel();
            cl.setRightsID(rightsId);
            cl.setCardLevelID(item.getCardLevelID());
            cl.setImage(item.getImage());
            defaualVal(cl, request);
            mongoTemplate.insert(cl);
        }
        return true;
    }
```

- [ ] **步骤 4：在 XTD3MpService 追加权益状态切换 + 详情回显方法**

在类内追加：

```java
    /**
     * 权益启用/停用
     */
    public Boolean changeRightsStatus(Xtd3ChangeStatusRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException(0, "ID不能为空");
        }
        Query query = new Query(Criteria.where("_id").is(request.getId()));
        Update update = new Update()
                .set("Status", request.getStatus())
                .set("UpdateTime", LocalDateTime.now());
        mongoTemplate.updateFirst(query, update, Xtd3Rights.class);
        return true;
    }

    /**
     * 权益详情（编辑回显，含已配卡级图片）
     */
    public Xtd3RightsDetailResponse getRights(Xtd3GetRightsRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException(0, "ID不能为空");
        }
        Xtd3Rights rights = mongoTemplate.findOne(
                new Query(Criteria.where("_id").is(request.getId()).and("IsDel").ne(true)),
                Xtd3Rights.class);
        if (rights == null) {
            throw new BizException(0, "权益不存在");
        }
        Xtd3RightsDetailResponse response = new Xtd3RightsDetailResponse();
        response.setId(rights.getId());
        response.setName(rights.getName());
        response.setStatus(rights.getStatus());
        response.setDisplayType(rights.getDisplayType());
        response.setStartTime(rights.getStartTime());
        response.setEndTime(rights.getEndTime());
        response.setWeight(rights.getWeight());
        response.setType(rights.getType());
        response.setRedirectUrl(rights.getRedirectUrl());
        response.setCategoryID(rights.getCategoryID());
        response.setMemberPromotionID(rights.getMemberPromotionID());

        List<Xtd3RightsCardLevel> clList = mongoTemplate.find(
                new Query(Criteria.where("RightsID").is(rights.getId()).and("IsDel").ne(true)),
                Xtd3RightsCardLevel.class);
        response.setCardLevels(clList.stream().map(cl -> {
            Xtd3RightsDetailResponse.CardLevelImage ci = new Xtd3RightsDetailResponse.CardLevelImage();
            ci.setCardLevelID(cl.getCardLevelID());
            ci.setImage(cl.getImage());
            return ci;
        }).collect(Collectors.toList()));
        return response;
    }
```

- [ ] **步骤 5：在 XTD3MpService 追加卡级背景图全局配置方法**

在类内追加：

```java
    // ============ 卡级背景图全局配置 ============

    /**
     * 全局配置回显（卡级→背景图列表，补齐系统所有卡级）
     */
    public Xtd3CardLevelBgResponse getCardLevelBg(BaseMallIDRequest request) {
        // 取系统所有卡级
        List<MemberCardConfigModel> cardConfigs = getCardLevelConfigList(request.getMallID());
        // 取已配置的背景图
        List<Xtd3CardLevelBg> existList = mongoTemplate.find(
                new Query(Criteria.where("MallID").is(request.getMallID()).and("IsDel").ne(true)),
                Xtd3CardLevelBg.class);
        Map<String, String> bgMap = new HashMap<>();
        for (Xtd3CardLevelBg bg : existList) {
            bgMap.put(bg.getCardLevelID(), bg.getBackgroundImage());
        }

        Xtd3CardLevelBgResponse response = new Xtd3CardLevelBgResponse();
        response.setList(cardConfigs.stream().map(c -> {
            Xtd3CardLevelBgResponse.CardLevelBgItem item = new Xtd3CardLevelBgResponse.CardLevelBgItem();
            item.setCardLevelID(c.getCode());
            item.setCardLevelName(c.getTitle());
            item.setBackgroundImage(bgMap.get(c.getCode()));
            return item;
        }).collect(Collectors.toList()));
        return response;
    }

    /**
     * 保存卡级背景图配置（按卡级编码 upsert）
     */
    public Boolean saveCardLevelBg(Xtd3SaveCardLevelBgRequest request) {
        if (request.getList() == null || request.getList().isEmpty()) {
            throw new BizException(0, "配置列表不能为空");
        }
        for (Xtd3SaveCardLevelBgRequest.CardLevelBgItem item : request.getList()) {
            if (item.getCardLevelID() == null || item.getCardLevelID().isEmpty()) {
                continue;
            }
            Query query = new Query(Criteria.where("MallID").is(request.getMallID())
                    .and("CardLevelID").is(item.getCardLevelID())
                    .and("IsDel").ne(true));
            Xtd3CardLevelBg exist = mongoTemplate.findOne(query, Xtd3CardLevelBg.class);
            if (exist != null) {
                mongoTemplate.updateFirst(
                        new Query(Criteria.where("_id").is(exist.getId())),
                        new Update().set("BackgroundImage", item.getBackgroundImage())
                                .set("UpdateTime", LocalDateTime.now()),
                        Xtd3CardLevelBg.class);
            } else {
                Xtd3CardLevelBg bg = new Xtd3CardLevelBg();
                bg.setCardLevelID(item.getCardLevelID());
                bg.setBackgroundImage(item.getBackgroundImage());
                defaualVal(bg, request);
                mongoTemplate.insert(bg);
            }
        }
        return true;
    }
```

- [ ] **步骤 6：在 XTD3MpService 追加获取卡级字典私有方法**

在类内追加（依赖 `clientUser.getMemberCardConfig`，`clientUser` 已在父类 `ServiceBase` 注入）：

```java
    /**
     * 获取商场卡级字典列表（来自会员体系）
     */
    private List<MemberCardConfigModel> getCardLevelConfigList(Long mallID) {
        var res = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(mallID));
        if (res.getCode() != 1 || res.getData() == null) {
            throw new BizException(res.getCode(), "获取卡级字典失败：" + res.getMessage());
        }
        return res.getData();
    }
```

- [ ] **步骤 7：补充 import**

在 `XTD3MpService.java` 顶部 import 区追加（若 IDE 未自动补全）：

```java
import com.jd.mallcoo.custom.core.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.core.client.user.dto.MemberCardConfigModel;
```

> 注意：若上述包路径编译报错，执行 `grep -rn "class MemberCardConfigModel" source/mc-custom-core/src/main/java` 确认实际包路径后修正 import。

- [ ] **步骤 8：编译验证 Service**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom/source
mvn compile -pl mc-custom-mpcore -am -q
```
预期：BUILD SUCCESS。若 `MemberCardConfigModel` / `GetMemberCardConfigRequest` import 报错，按步骤 7 说明用 grep 定位实际包路径修正。

- [ ] **步骤 9：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom
git add source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/service/custom/XTD3MpService.java
git commit -m "feat(xtd3): 实现会员权益后台 Service（分类/权益/卡级背景图 CRUD）"
```

---

## 任务 7：C 端 Service（XTD3Service）

**文件：**
- 创建：`mc-custom-core/src/main/java/com/jd/mallcoo/custom/core/service/custom/XTD3Service.java`

- [ ] **步骤 1：创建 XTD3Service（GetMyRights 聚合查询）**

```java
package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.request.xtd3.Xtd3GetMyRightsRequest;
import com.jd.mallcoo.custom.contract.response.xtd3.Xtd3MyRightsResponse;
import com.jd.mallcoo.custom.core.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.core.client.user.dto.MemberCardConfigModel;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3.Xtd3CardLevelBg;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3.Xtd3Rights;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3.Xtd3RightsCardLevel;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3.Xtd3RightsCategory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 新天地V3 会员权益 C 端服务
 */
@Service
public class XTD3Service extends ServiceBase {

    private static final DateTimeFormatter DTF = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 我的权益：单接口一次返回全部
     */
    public Xtd3MyRightsResponse getMyRights(Xtd3GetMyRightsRequest request) {
        Long mallID = request.getMallID();

        // 1. 卡级字典
        List<MemberCardConfigModel> cardConfigs = getCardLevelConfigList(mallID);
        if (cardConfigs == null || cardConfigs.isEmpty()) {
            throw new BizException(0, "商场未配置卡级");
        }

        // 2. 当前卡级编码：优先用请求传入的，否则取当前用户卡级
        String currentCode = request.getCardLevelID();
        if (currentCode == null || currentCode.isEmpty()) {
            var mallCard = getMallcard(request);
            if (mallCard == null) {
                throw new BizException(0, "未获取到会员卡信息");
            }
            int userCardLevel = mallCard.getCardLevel();
            currentCode = cardConfigs.stream()
                    .filter(c -> c.getCardLevel() != null && c.getCardLevel() == userCardLevel)
                    .map(MemberCardConfigModel::getCode)
                    .findFirst()
                    .orElse(null);
            if (currentCode == null) {
                throw new BizException(0, "当前会员卡级未在配置中");
            }
        }

        // 3. 可切换卡级列表 + 当前卡级
        Xtd3MyRightsResponse response = new Xtd3MyRightsResponse();
        response.setCardLevels(cardConfigs.stream().map(c -> {
            Xtd3MyRightsResponse.CardLevel cl = new Xtd3MyRightsResponse.CardLevel();
            cl.setId(c.getCode());
            cl.setName(c.getTitle());
            return cl;
        }).collect(Collectors.toList()));
        final String finalCurrentCode = currentCode;
        response.setCurrentCardLevel(cardConfigs.stream()
                .filter(c -> finalCurrentCode.equals(c.getCode()))
                .map(c -> {
                    Xtd3MyRightsResponse.CardLevel cl = new Xtd3MyRightsResponse.CardLevel();
                    cl.setId(c.getCode());
                    cl.setName(c.getTitle());
                    return cl;
                })
                .findFirst()
                .orElse(null));

        // 4. 当前卡级背景图
        Xtd3CardLevelBg bg = mongoTemplate.findOne(
                new Query(Criteria.where("MallID").is(mallID)
                        .and("CardLevelID").is(currentCode)
                        .and("IsDel").ne(true)),
                Xtd3CardLevelBg.class);
        response.setSelectedCardLevelBg(bg != null ? bg.getBackgroundImage() : null);

        // 5. 该卡级下的权益-图片关联（按当前卡级过滤）
        List<Xtd3RightsCardLevel> clList = mongoTemplate.find(
                new Query(Criteria.where("CardLevelID").is(currentCode).and("IsDel").ne(true)),
                Xtd3RightsCardLevel.class);
        Map<Long, String> rightsImageMap = new HashMap<>();
        List<Long> rightsIds = new ArrayList<>();
        for (Xtd3RightsCardLevel cl : clList) {
            rightsImageMap.put(cl.getRightsID(), cl.getImage());
            rightsIds.add(cl.getRightsID());
        }

        // 6. 权益主表（启用、未删、按 weight 降序）
        List<Xtd3Rights> rightsList = new ArrayList<>();
        if (!rightsIds.isEmpty()) {
            rightsList = mongoTemplate.find(
                    new Query(Criteria.where("_id").in(rightsIds)
                            .and("MallID").is(mallID)
                            .and("Status").is(1)
                            .and("IsDel").ne(true))
                            .with(Sort.by(Sort.Direction.DESC, "Weight")),
                    Xtd3Rights.class);
        }
        // 按分类分组
        Map<Long, List<Xtd3Rights>> rightsByCategory = rightsList.stream()
                .filter(r -> r.getCategoryID() != null)
                .collect(Collectors.groupingBy(Xtd3Rights::getCategoryID));

        // 7. 分类列表（启用、未删、按 sort 升序）
        List<Xtd3RightsCategory> categories = mongoTemplate.find(
                new Query(Criteria.where("MallID").is(mallID)
                        .and("Status").is(1)
                        .and("IsDel").ne(true))
                        .with(Sort.by(Sort.Direction.ASC, "Sort")),
                Xtd3RightsCategory.class);

        response.setCategories(categories.stream().map(cat -> {
            Xtd3MyRightsResponse.Category cItem = new Xtd3MyRightsResponse.Category();
            cItem.setId(cat.getId());
            cItem.setName(cat.getName());
            cItem.setIcon(cat.getIcon());
            cItem.setSort(cat.getSort());
            List<Xtd3Rights> catRights = rightsByCategory.getOrDefault(cat.getId(), new ArrayList<>());
            cItem.setRights(catRights.stream().map(r -> {
                Xtd3MyRightsResponse.Rights rItem = new Xtd3MyRightsResponse.Rights();
                rItem.setId(r.getId());
                rItem.setName(r.getName());
                rItem.setType(r.getType());
                rItem.setImage(rightsImageMap.get(r.getId()));
                rItem.setRedirectUrl(r.getRedirectUrl());
                rItem.setWeight(r.getWeight());
                rItem.setDisplayType(r.getDisplayType());
                rItem.setStartTime(r.getStartTime() != null ? r.getStartTime().format(DTF) : null);
                rItem.setEndTime(r.getEndTime() != null ? r.getEndTime().format(DTF) : null);
                return rItem;
            }).collect(Collectors.toList()));
            return cItem;
        }).collect(Collectors.toList()));
        return response;
    }

    /**
     * 获取商场卡级字典列表
     */
    private List<MemberCardConfigModel> getCardLevelConfigList(Long mallID) {
        var res = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(mallID));
        if (res.getCode() != 1 || res.getData() == null) {
            throw new BizException(res.getCode(), "获取卡级字典失败：" + res.getMessage());
        }
        return res.getData();
    }
}
```

> 注意：C 端 `ServiceBase`（`mc-custom-core`）注入的是 `clientuser`（小写 u），与 mpcore 的 `clientUser` 不同。若 `getMallcard(request)` 在当前用户未登录时返回 null，按需求当前卡级取不到则抛异常。`MemberCardConfigModel` / `GetMemberCardConfigRequest` 包路径以 `grep -rn "class MemberCardConfigModel" source/mc-custom-core/src/main/java` 实际结果为准修正 import。

- [ ] **步骤 2：编译验证 C 端 Service**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom/source
mvn compile -pl mc-custom-core -am -q
```
预期：BUILD SUCCESS。若 `MemberCardConfigModel` / `GetMemberCardConfigRequest` import 报错，用 grep 定位实际包路径修正。若 `clientuser` 字段名报错，确认 `mc-custom-core/ServiceBase.java` 中字段命名（应为小写 `clientuser`）。

- [ ] **步骤 3：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom
git add source/mc-custom-core/src/main/java/com/jd/mallcoo/custom/core/service/custom/XTD3Service.java
git commit -m "feat(xtd3): 实现 C 端我的权益聚合查询 Service"
```

---

## 任务 8：后台 Controller（XTD3MpController）

**文件：**
- 创建：`mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/controller/XTD3MpController.java`

- [ ] **步骤 1：创建 XTD3MpController（9 个接口）**

```java
package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3.*;
import com.jd.mallcoo.custom.mp.contract.response.xtd3.*;
import com.jd.mallcoo.custom.mpcore.service.custom.XTD3MpService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

/**
 * 新天地V3 会员权益管理后台接口
 */
@RestController
@Api(tags = "新天地V3 会员权益管理后台接口")
public class XTD3MpController extends BaseController {

    @Autowired
    private XTD3MpService xtd3MpService;

    // ============ 权益分类 ============

    @ApiOperation("分类列表")
    @PostMapping("/Xtd3RightsCategory/QueryList")
    @CheckPermission(PermissionList.XTD3_RIGHTS_VIEW)
    public BizResult<Xtd3CategoryListResponse> queryCategoryList(@RequestBody Xtd3QueryCategoryListRequest request) {
        return getResult(x -> xtd3MpService.queryCategoryList(x), request);
    }

    @ApiOperation("新增/编辑分类")
    @PostMapping("/Xtd3RightsCategory/Save")
    @CheckPermission(PermissionList.XTD3_RIGHTS_CATEGORY_MANAGE)
    public BizResult<Boolean> saveCategory(@RequestBody Xtd3SaveCategoryRequest request) {
        return getResult(x -> xtd3MpService.saveCategory(x), request);
    }

    @ApiOperation("分类启用/停用")
    @PostMapping("/Xtd3RightsCategory/ChangeStatus")
    @CheckPermission(PermissionList.XTD3_RIGHTS_CATEGORY_MANAGE)
    public BizResult<Boolean> changeCategoryStatus(@RequestBody Xtd3ChangeStatusRequest request) {
        return getResult(x -> xtd3MpService.changeCategoryStatus(x), request);
    }

    @ApiOperation("分类删除")
    @PostMapping("/Xtd3RightsCategory/Delete")
    @CheckPermission(PermissionList.XTD3_RIGHTS_CATEGORY_MANAGE)
    public BizResult<Boolean> deleteCategory(@RequestBody Xtd3DeleteRequest request) {
        return getResult(x -> xtd3MpService.deleteCategory(x), request);
    }

    // ============ 权益主表 ============

    @ApiOperation("权益分页查询")
    @PostMapping("/Xtd3Rights/QueryPage")
    @CheckPermission(PermissionList.XTD3_RIGHTS_VIEW)
    public BizResult<Xtd3RightsPageResponse> queryRightsPage(@RequestBody Xtd3QueryRightsPageRequest request) {
        return getResult(x -> xtd3MpService.queryRightsPage(x), request);
    }

    @ApiOperation("新增/编辑权益")
    @PostMapping("/Xtd3Rights/Save")
    @CheckPermission(PermissionList.XTD3_RIGHTS_MANAGE)
    public BizResult<Boolean> saveRights(@RequestBody Xtd3SaveRightsRequest request) {
        return getResult(x -> xtd3MpService.saveRights(x), request);
    }

    @ApiOperation("权益启用/停用")
    @PostMapping("/Xtd3Rights/ChangeStatus")
    @CheckPermission(PermissionList.XTD3_RIGHTS_MANAGE)
    public BizResult<Boolean> changeRightsStatus(@RequestBody Xtd3ChangeStatusRequest request) {
        return getResult(x -> xtd3MpService.changeRightsStatus(x), request);
    }

    @ApiOperation("权益详情（编辑回显）")
    @PostMapping("/Xtd3Rights/Get")
    @CheckPermission(PermissionList.XTD3_RIGHTS_VIEW)
    public BizResult<Xtd3RightsDetailResponse> getRights(@RequestBody Xtd3GetRightsRequest request) {
        return getResult(x -> xtd3MpService.getRights(x), request);
    }

    // ============ 卡级背景图全局配置 ============

    @ApiOperation("全局配置回显")
    @PostMapping("/Xtd3CardLevelBg/Get")
    @CheckPermission(PermissionList.XTD3_RIGHTS_GLOBAL_CONFIG_MANAGE)
    public BizResult<Xtd3CardLevelBgResponse> getCardLevelBg(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> xtd3MpService.getCardLevelBg(x), request);
    }

    @ApiOperation("保存卡级背景图配置")
    @PostMapping("/Xtd3CardLevelBg/Save")
    @CheckPermission(PermissionList.XTD3_RIGHTS_GLOBAL_CONFIG_MANAGE)
    public BizResult<Boolean> saveCardLevelBg(@RequestBody Xtd3SaveCardLevelBgRequest request) {
        return getResult(x -> xtd3MpService.saveCardLevelBg(x), request);
    }
}
```

- [ ] **步骤 2：编译验证**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom/source
mvn compile -pl mc-custom-host-mp -am -q
```
预期：BUILD SUCCESS。

- [ ] **步骤 3：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom
git add source/mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/controller/XTD3MpController.java
git commit -m "feat(xtd3): 新增会员权益后台 Controller（9 个接口）"
```

---

## 任务 9：C 端 Controller（XTD3Controller）

**文件：**
- 创建：`mc-custom-host-api/src/main/java/com/jd/mallcoo/custom/host/open/web/controller/XTD3Controller.java`

> 说明：现有 `XTDController` 类名已被占用（`@RequestMapping("XTD")`）。本功能新建 `XTD3Controller`，承载会员权益 C 端接口，路径 `/Xtd3MemberRights/GetMyRights`。

- [ ] **步骤 1：创建 XTD3Controller**

```java
package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.request.xtd3.Xtd3GetMyRightsRequest;
import com.jd.mallcoo.custom.contract.response.xtd3.Xtd3MyRightsResponse;
import com.jd.mallcoo.custom.core.service.custom.XTD3Service;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

/**
 * 新天地V3 会员权益 C 端接口
 */
@RestController
@Api(tags = "新天地V3 会员权益 C 端接口")
public class XTD3Controller extends BaseController {

    @Autowired
    private XTD3Service xtd3Service;

    @ApiOperation("我的权益")
    @PostMapping("/Xtd3MemberRights/GetMyRights")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Xtd3MyRightsResponse> getMyRights(@RequestBody Xtd3GetMyRightsRequest request) {
        return getResult(x -> xtd3Service.getMyRights(x), request);
    }
}
```

- [ ] **步骤 2：编译验证**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom/source
mvn compile -pl mc-custom-host-api -am -q
```
预期：BUILD SUCCESS。

- [ ] **步骤 3：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom
git add source/mc-custom-host-api/src/main/java/com/jd/mallcoo/custom/host/open/web/controller/XTD3Controller.java
git commit -m "feat(xtd3): 新增 C 端我的权益 Controller"
```

---

## 任务 10：索引设计文档

**文件：**
- 创建：`mc-custom/docs/db/Xtd3RightsCategory.md`
- 创建：`mc-custom/docs/db/Xtd3Rights.md`
- 创建：`mc-custom/docs/db/Xtd3RightsCardLevel.md`
- 创建：`mc-custom/docs/db/Xtd3CardLevelBg.md`

- [ ] **步骤 1：创建 Xtd3RightsCategory.md**

````markdown
# Xtd3RightsCategory 索引设计

## 集合说明

新天地V3 权益分类（全局字典），不分卡级，按商场隔离。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| ID | Long | 主键 |
| Name | String | 分类名称 |
| Icon | String | 分类 icon 图片地址 |
| Sort | Integer | 排序 |
| Status | Integer | 状态（1启用 0停用） |
| MallID | Long | 商场 ID |
| IsDel | Boolean | 软删除 |

## 索引列表

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_mallid_isdel | MallID + IsDel | 复合 | 按商场过滤有效记录（高频查询必须） |
| idx_status_isdel | Status + IsDel | 复合 | 按启用状态过滤 |

## 创建语句

```javascript
db.Xtd3RightsCategory.createIndex({ MallID: 1, IsDel: 1 })
db.Xtd3RightsCategory.createIndex({ Status: 1, IsDel: 1 })
```

## 查询场景说明

- 后台列表查询：`MallID + IsDel` 命中 `idx_mallid_isdel`，可选追加 `Name`/`Status` 精确匹配。
- C 端分类列表：`MallID + Status=1 + IsDel` 命中 `idx_mallid_isdel` + `idx_status_isdel`。
````

- [ ] **步骤 2：创建 Xtd3Rights.md**

````markdown
# Xtd3Rights 索引设计

## 集合说明

新天地V3 权益主表，全局字段（图片随卡级存关联表）。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| ID | Long | 主键 |
| Name | String | 权益名称 |
| Status | Integer | 状态（1启用 0停用） |
| DisplayType | Integer | 展示期限类型（1长期 2时间段） |
| StartTime | DateTime | 起始时间 |
| EndTime | DateTime | 结束时间 |
| Weight | Integer | 权重（C 端降序） |
| Type | Integer | 类型（1海报 2月月领券） |
| RedirectUrl | String | 调整地址 |
| CategoryID | Long | 所属分类 ID |
| MemberPromotionID | String | 关联会员优惠（Type=2 时必填） |
| MallID | Long | 商场 ID |
| IsDel | Boolean | 软删除 |

## 索引列表

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_mallid_isdel | MallID + IsDel | 复合 | 按商场过滤有效记录（高频查询必须） |
| idx_categoryid_isdel | CategoryID + IsDel | 复合 | 按分类过滤 |
| idx_status_isdel | Status + IsDel | 复合 | 按启用状态过滤 |

## 创建语句

```javascript
db.Xtd3Rights.createIndex({ MallID: 1, IsDel: 1 })
db.Xtd3Rights.createIndex({ CategoryID: 1, IsDel: 1 })
db.Xtd3Rights.createIndex({ Status: 1, IsDel: 1 })
```

## 查询场景说明

- 后台分页：`MallID + IsDel` 命中 `idx_mallid_isdel`，可选 `Name`/`Status`/`DisplayType`/`CategoryID` 精确匹配，按卡级筛选时先查关联表得 `_id` 集合再 `in`。
- C 端：按 `_id in(...) + MallID + Status=1 + IsDel`，命中 `idx_mallid_isdel`。
````

- [ ] **步骤 3：创建 Xtd3RightsCardLevel.md**

````markdown
# Xtd3RightsCardLevel 索引设计

## 集合说明

新天地V3 权益-卡级关联（多对多），图片随卡级存此表。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| ID | Long | 主键 |
| RightsID | Long | 权益 ID |
| CardLevelID | String | 卡级编码（MemberCardConfigModel.code） |
| Image | String | 该卡级下权益图片 |
| MallID | Long | 商场 ID |
| IsDel | Boolean | 软删除 |

## 索引列表

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_rightsid_isdel | RightsID + IsDel | 复合 | 按权益查关联（回显/列表 tag） |
| idx_cardlevelid_isdel | CardLevelID + IsDel | 复合 | 按卡级查权益（C 端/列表筛选） |
| idx_mallid_isdel | MallID + IsDel | 复合 | 按商场过滤 |

## 创建语句

```javascript
db.Xtd3RightsCardLevel.createIndex({ RightsID: 1, IsDel: 1 })
db.Xtd3RightsCardLevel.createIndex({ CardLevelID: 1, IsDel: 1 })
db.Xtd3RightsCardLevel.createIndex({ MallID: 1, IsDel: 1 })
```

## 查询场景说明

- 后台按卡级筛选权益：`CardLevelID + IsDel` 命中 `idx_cardlevelid_isdel`，取 `RightsID` 集合。
- 权益编辑回显 / 列表卡级 tag：`RightsID in(...) + IsDel` 命中 `idx_rightsid_isdel`。
- C 端按卡级取权益图片：`CardLevelID + IsDel` 命中 `idx_cardlevelid_isdel`。
````

- [ ] **步骤 4：创建 Xtd3CardLevelBg.md**

````markdown
# Xtd3CardLevelBg 索引设计

## 集合说明

新天地V3 卡级背景图全局配置。

## 字段说明

| 字段名 | 类型 | 说明 |
|--------|------|------|
| ID | Long | 主键 |
| CardLevelID | String | 卡级编码 |
| BackgroundImage | String | 卡级背景图 |
| MallID | Long | 商场 ID |
| IsDel | Boolean | 软删除 |

## 索引列表

| 索引名 | 字段 | 类型 | 说明 |
|--------|------|------|------|
| idx_cardlevelid_isdel | CardLevelID + IsDel | 复合 | 按卡级取背景图（C 端/保存 upsert） |
| idx_mallid_isdel | MallID + IsDel | 复合 | 按商场过滤（后台回显全量） |

## 创建语句

```javascript
db.Xtd3CardLevelBg.createIndex({ CardLevelID: 1, IsDel: 1 })
db.Xtd3CardLevelBg.createIndex({ MallID: 1, IsDel: 1 })
```

## 查询场景说明

- 后台回显：`MallID + IsDel` 命中 `idx_mallid_isdel`，取全量后按卡级补齐系统卡级。
- C 端取当前卡级背景图：`MallID + CardLevelID + IsDel` 命中 `idx_cardlevelid_isdel`。
- 保存 upsert：`MallID + CardLevelID + IsDel` 定位单条。
````

- [ ] **步骤 5：Commit**

```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom
git add docs/db/Xtd3RightsCategory.md docs/db/Xtd3Rights.md docs/db/Xtd3RightsCardLevel.md docs/db/Xtd3CardLevelBg.md
git commit -m "docs(xtd3): 新增会员权益 4 个集合索引设计文档"
```

---

## 任务 11：全量编译重启验证

- [ ] **步骤 1：停止旧进程**

运行：
```bash
kill $(ps aux | grep 'mc-custom-host-mp.jar' | grep -v grep | awk '{print $2}') 2>/dev/null; echo "done"
```
预期：输出 done（无残留进程或已杀掉）。

- [ ] **步骤 2：全量打包**

运行：
```bash
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom/source
mvn package -pl mc-custom-host-mp -am -DskipTests -q
```
预期：BUILD SUCCESS，生成 `mc-custom-host-mp/target/mc-custom-host-mp.jar`。若编译失败，按报错修正后重新执行。

- [ ] **步骤 3：启动服务（后台运行）**

运行：
```bash
/Users/liuyong84/Library/Java/JavaVirtualMachines/ms-11.0.30/Contents/Home/bin/java \
  -jar /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom/source/mc-custom-host-mp/target/mc-custom-host-mp.jar \
  --server.port=8081 --spring.profiles.active=dev > /tmp/mc-custom-xtd3.log 2>&1 &
```
预期：进程后台启动。

- [ ] **步骤 4：确认启动成功**

运行（等待约 30 秒）：
```bash
sleep 30 && tail -20 /tmp/mc-custom-xtd3.log
```
预期：日志出现 `Started ... in N seconds`，无异常堆栈。若启动失败，看日志排查（常见：端口占用、MongoDB 连接、import 路径）。

- [ ] **步骤 5：接口冒烟验证（后台分类列表）**

运行（需替换有效 Cookie / mallID）：
```bash
curl -X POST 'http://localhost:8081/Xtd3RightsCategory/QueryList' \
  -H 'Content-Type: application/json' \
  -H 'Cookie: <测试环境后台 Cookie>' \
  -d '{"MallID":<商场ID>}'
```
预期：返回 `{"d":{"bizCode":1,"data":{"list":[]}}}` 结构。若返回 `bizCode != 1`，按 msg 排查（权限点未注册会返回无权限）。

- [ ] **步骤 6：接口冒烟验证（C 端我的权益）**

运行（需替换有效用户态 Cookie / mallID / userID）：
```bash
curl -X POST 'http://localhost:8081/Xtd3MemberRights/GetMyRights' \
  -H 'Content-Type: application/json' \
  -H 'Cookie: <C 端用户态 Cookie>' \
  -d '{"MallID":<商场ID>}'
```
预期：返回 `{"d":{"bizCode":1,"data":{"currentCardLevel":{...},"cardLevels":[...],"selectedCardLevelBg":"...","categories":[...]}}}` 结构。

- [ ] **步骤 7：Commit 最终状态标记**

本任务无代码变更，仅验证。若验证中发现 bug 已修复，提交修复；否则跳过 commit。

---

## 自检

**1. 规格覆盖度：**
- 数据模型 4 集合 → 任务 1（POJO）+ 任务 10（索引文档）✓
- 后台 9 接口（分类 QueryList/Save/ChangeStatus/Delete、权益 QueryPage/Save/ChangeStatus/Get、背景图 Get/Save）→ 任务 6（Service）+ 任务 8（Controller）✓
- C 端 1 接口 GetMyRights → 任务 7（Service）+ 任务 9（Controller）✓
- 4 权限点 → 任务 5 ✓
- 卡级字典复用会员体系 → 任务 6/7 `getCardLevelConfigList` ✓
- 多对多 + 图片随卡级 → 任务 6 `saveRights` 全量重写关联、`queryRightsPage` 卡级筛选 ✓
- 分类全局不挂卡级 → 任务 1/6 分类无 CardLevelID 字段 ✓
- 类型=月月领券必选会员优惠 → 任务 6 `saveRights` 校验 ✓
- 权益不删除只状态切换 → 任务 6 无 deleteRights，有 changeRightsStatus ✓；分类可删除 → `deleteCategory` ✓
- 权重降序 → 任务 6 `queryRightsPage`、任务 7 `getMyRights` 均 `Sort.DESC Weight` ✓
- 后端不复用星动 → 全部新建 xtd3 包 ✓

**2. 占位符扫描：** 无 TODO/待定；权限点注册步骤含具体 name/desc；冒烟验证含具体 curl。

**3. 类型一致性：**
- `CardLevelID` 全程 String（POJO/DTO/Service/Response 一致）✓
- `Xtd3SaveRightsRequest.CardLevelItem` / `Xtd3RightsDetailResponse.CardLevelImage` / `Xtd3CardLevelBgResponse.CardLevelBgItem` / `Xtd3SaveCardLevelBgRequest.CardLevelBgItem` 字段名一致（`cardLevelID` + `image`/`backgroundImage`）✓
- 权限常量 `XTD3_RIGHTS_VIEW` 等 → Controller `@CheckPermission(PermissionList.XTD3_RIGHTS_VIEW)` 一致 ✓
- `defaualVal(entity, request)` 签名匹配 `ServiceBase` ✓
- `getMallcard(request)` 签名匹配 `mc-custom-core/ServiceBase` ✓
- `clientUser`（mpcore）vs `clientuser`（core）已在任务 6/7 分别注明 ✓

**遗留确认点（实现时按 grep 定位，不影响计划完整性）：**
- `MemberCardConfigModel` / `GetMemberCardConfigRequest` 的 import 包路径（任务 6 步骤 7、任务 7 步骤 1 已注明兜底方案）。
- `BaseController` 是否在 `com.jd.mallcoo.custom.host.mp.web.controller` 与 `com.jd.mallcoo.custom.host.open.web.controller` 两端均可直接继承（参考 GHPetMpController/GHPetController 均未显式 import BaseController，说明同包可见）✓
