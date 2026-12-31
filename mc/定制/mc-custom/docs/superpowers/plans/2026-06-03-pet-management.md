# 宠物管理后端服务 实现计划

> **面向 AI 代理的工作者：** 必需子技能：使用 superpowers:subagent-driven-development（推荐）或 superpowers:executing-plans 逐任务实现此计划。步骤使用复选框（`- [ ]`）语法来跟踪进度。

**目标：** 为光环集团商场实现宠物管理后端服务，包含品种维护、宠物CRUD、标签自动化、服务协议管理

**架构：** 遵循 mc-custom 现有分层架构（Controller → Service → DAO），API 层服务小程序端，MPAPI 层服务后台管理端。标签逻辑在 Service 层通过 ThirdApi 调用标签服务实现。

**技术栈：** Java 8+ / Spring Boot / MyBatis / MySQL / Swagger

**项目缩写：** GH（光环）

**参考规范：** `.joycode/rules/api-interface-rules.md`

---

## 文件结构

### 数据层
| 文件 | 职责 |
|------|------|
| `mc-custom-pojo/src/.../entity/GHPetBreed.java` | 品种实体 |
| `mc-custom-pojo/src/.../entity/GHPetInfo.java` | 宠物信息实体 |
| `mc-custom-pojo/src/.../entity/GHPetTagConfig.java` | 标签配置实体 |
| `mc-custom-pojo/src/.../entity/GHPetAgreement.java` | 服务协议实体 |
| `mc-custom-pojo/src/.../mapper/GHPetBreedMapper.java` | 品种 Mapper |
| `mc-custom-pojo/src/.../mapper/GHPetInfoMapper.java` | 宠物信息 Mapper |
| `mc-custom-pojo/src/.../mapper/GHPetTagConfigMapper.java` | 标签配置 Mapper |
| `mc-custom-pojo/src/.../mapper/GHPetAgreementMapper.java` | 协议 Mapper |
| `mc-custom-pojo/src/.../mapper/xml/GHPetBreedMapper.xml` | 品种 SQL |
| `mc-custom-pojo/src/.../mapper/xml/GHPetInfoMapper.xml` | 宠物信息 SQL |
| `mc-custom-pojo/src/.../mapper/xml/GHPetTagConfigMapper.xml` | 标签配置 SQL |
| `mc-custom-pojo/src/.../mapper/xml/GHPetAgreementMapper.xml` | 协议 SQL |

### Contract 层（DTO）
| 文件 | 职责 |
|------|------|
| `mc-custom-contract/src/.../request/gh/GHSavePetRequest.java` | 保存宠物请求 |
| `mc-custom-contract/src/.../request/gh/GHDeletePetRequest.java` | 删除宠物请求 |
| `mc-custom-contract/src/.../response/gh/GHPetListResponse.java` | 宠物列表响应 |
| `mc-custom-contract/src/.../response/gh/GHPetBreedListResponse.java` | 品种列表响应 |
| `mc-custom-contract/src/.../response/gh/GHPetAgreementResponse.java` | 协议响应 |
| `mc-custom-mpcontract/src/.../request/gh/GHQueryPetListRequest.java` | 后台查询宠物请求 |
| `mc-custom-mpcontract/src/.../request/gh/GHSaveBreedRequest.java` | 保存品种请求 |
| `mc-custom-mpcontract/src/.../request/gh/GHDeleteBreedRequest.java` | 删除品种请求 |
| `mc-custom-mpcontract/src/.../request/gh/GHSavePetTagConfigRequest.java` | 保存标签配置请求 |
| `mc-custom-mpcontract/src/.../request/gh/GHSaveAgreementRequest.java` | 保存协议请求 |
| `mc-custom-mpcontract/src/.../request/gh/GHImportPetsRequest.java` | 批量导入请求 |
| `mc-custom-mpcontract/src/.../response/gh/GHMpPetListResponse.java` | 后台宠物列表响应 |
| `mc-custom-mpcontract/src/.../response/gh/GHMpBreedListResponse.java` | 后台品种列表响应 |
| `mc-custom-mpcontract/src/.../response/gh/GHPetTagConfigResponse.java` | 标签配置响应 |
| `mc-custom-mpcontract/src/.../response/gh/GHMpAgreementResponse.java` | 后台协议响应 |

### Service 层
| 文件 | 职责 |
|------|------|
| `mc-custom-core/src/.../service/custom/GHService.java` | 光环 C端业务逻辑 |
| `mc-custom-mpcore/src/.../service/custom/GHMpService.java` | 光环后台业务逻辑 |

### Controller 层
| 文件 | 职责 |
|------|------|
| `mc-custom-host-api/src/.../controller/GHController.java` | C端接口 |
| `mc-custom-host-mp/src/.../controller/GHMpController.java` | 后台接口 |

---

> **注意：** 数据库表无需手动创建，系统会根据实体类自动建表。

## 任务 1：实体类与 Mapper

**文件：**
- 创建：`mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/entity/GHPetBreed.java`
- 创建：`mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/entity/GHPetInfo.java`
- 创建：`mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/entity/GHPetTagConfig.java`
- 创建：`mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/entity/GHPetAgreement.java`
- 创建：`mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mapper/GHPetBreedMapper.java`
- 创建：`mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mapper/GHPetInfoMapper.java`
- 创建：`mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mapper/GHPetTagConfigMapper.java`
- 创建：`mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mapper/GHPetAgreementMapper.java`
- 创建：对应 XML Mapper 文件

- [ ] **步骤 1：创建品种实体**

```java
package com.jd.mallcoo.custom.pojo.entity;

import lombok.Data;
import java.util.Date;

@Data
public class GHPetBreed {
    private Long id;
    private Long mallId;
    private String name;
    private String type;
    private Integer sort;
    private Integer status;
    private Date createTime;
    private Date updateTime;
}
```

- [ ] **步骤 2：创建宠物信息实体**

```java
package com.jd.mallcoo.custom.pojo.entity;

import lombok.Data;
import java.util.Date;

@Data
public class GHPetInfo {
    private Long id;
    private Long mallId;
    private Long userId;
    private String name;
    private Long breedId;
    private String breedName;
    private String type;
    private String gender;
    private Date birthday;
    private String avatar;
    private Integer status;
    private Date createTime;
    private Date updateTime;
}
```

- [ ] **步骤 3：创建标签配置实体**

标签 ID 从研发配置（Key: `GH_Pet_TagId`）读取，DB 表只存 `isEnable` 开关。

```java
package com.jd.mallcoo.custom.pojo.entity;

import lombok.Data;
import java.util.Date;

@Data
public class GHPetTagConfig {
    private Long id;
    private Long mallId;
    private Integer isEnable;
    private Date createTime;
    private Date updateTime;
}
```

- [ ] **步骤 4：创建协议实体**

```java
package com.jd.mallcoo.custom.pojo.entity;

import lombok.Data;
import java.util.Date;

@Data
public class GHPetAgreement {
    private Long id;
    private Long mallId;
    private String title;
    private String content;
    private Integer status;
    private Date createTime;
    private Date updateTime;
}
```

- [ ] **步骤 5：创建品种 Mapper 接口**

```java
package com.jd.mallcoo.custom.pojo.mapper;

import com.jd.mallcoo.custom.pojo.entity.GHPetBreed;
import org.apache.ibatis.annotations.Param;
import java.util.List;

public interface GHPetBreedMapper {
    List<GHPetBreed> selectByMallIdAndType(@Param("mallId") Long mallId, @Param("type") String type);
    GHPetBreed selectById(@Param("id") Long id);
    int insert(GHPetBreed record);
    int update(GHPetBreed record);
    int deleteById(@Param("id") Long id);
}
```

- [ ] **步骤 6：创建宠物信息 Mapper 接口**

```java
package com.jd.mallcoo.custom.pojo.mapper;

import com.jd.mallcoo.custom.pojo.entity.GHPetInfo;
import org.apache.ibatis.annotations.Param;
import java.util.List;

public interface GHPetInfoMapper {
    List<GHPetInfo> selectByUserId(@Param("mallId") Long mallId, @Param("userId") Long userId);
    List<GHPetInfo> selectByMallId(@Param("mallId") Long mallId, @Param("keyword") String keyword,
                                    @Param("offset") int offset, @Param("limit") int limit);
    int countByMallId(@Param("mallId") Long mallId, @Param("keyword") String keyword);
    int countByUserId(@Param("mallId") Long mallId, @Param("userId") Long userId);
    GHPetInfo selectById(@Param("id") Long id);
    int insert(GHPetInfo record);
    int update(GHPetInfo record);
    int softDelete(@Param("id") Long id);
    int batchInsert(@Param("list") List<GHPetInfo> list);
}
```

- [ ] **步骤 7：创建标签配置和协议 Mapper 接口**

```java
// GHPetTagConfigMapper.java
package com.jd.mallcoo.custom.pojo.mapper;

import com.jd.mallcoo.custom.pojo.entity.GHPetTagConfig;
import org.apache.ibatis.annotations.Param;

public interface GHPetTagConfigMapper {
    GHPetTagConfig selectByMallId(@Param("mallId") Long mallId);
    int insertOrUpdate(GHPetTagConfig record);
}

// GHPetAgreementMapper.java
package com.jd.mallcoo.custom.pojo.mapper;

import com.jd.mallcoo.custom.pojo.entity.GHPetAgreement;
import org.apache.ibatis.annotations.Param;

public interface GHPetAgreementMapper {
    GHPetAgreement selectByMallId(@Param("mallId") Long mallId);
    int insertOrUpdate(GHPetAgreement record);
}
```

- [ ] **步骤 8：创建对应 XML Mapper（品种、宠物、标签配置、协议各一个）**

每个 XML 实现对应接口的 SQL，放在 `mc-custom-pojo/src/main/resources/mapper/` 目录。

- [ ] **步骤 9：Commit**

```bash
git add mc-custom-pojo/
git commit -m "feat(GH): 添加宠物管理实体类与 Mapper"
```

---

## 任务 2：Contract 层（Request/Response DTO）

**文件：**
- 创建：`mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/request/gh/GHSavePetRequest.java`
- 创建：`mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/request/gh/GHDeletePetRequest.java`
- 创建：`mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/response/gh/GHPetListResponse.java`
- 创建：`mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/response/gh/GHPetBreedListResponse.java`
- 创建：`mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/response/gh/GHPetAgreementResponse.java`
- 创建：MP Contract 对应文件

- [ ] **步骤 1：创建 C 端 Request**

```java
// GHSavePetRequest.java
package com.jd.mallcoo.custom.contract.request.gh;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import lombok.Data;
import lombok.EqualsAndHashCode;

@Data
@EqualsAndHashCode(callSuper = true)
public class GHSavePetRequest extends BaseUserIdRequest {
    private Long id;           // 编辑时传
    private String name;       // 宠物昵称
    private Long breedId;      // 品种ID
    private String breedName;  // 品种名称
    private String type;       // 类型：dog/cat/other
    private String gender;     // 性别：boy/girl
    private String birthday;   // 生日 yyyy-MM-dd
    private String avatar;     // 头像URL
}

// GHDeletePetRequest.java
package com.jd.mallcoo.custom.contract.request.gh;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import lombok.Data;
import lombok.EqualsAndHashCode;

@Data
@EqualsAndHashCode(callSuper = true)
public class GHDeletePetRequest extends BaseUserIdRequest {
    private Long petId;
}
```

- [ ] **步骤 2：创建 C 端 Response**

```java
// GHPetListResponse.java
package com.jd.mallcoo.custom.contract.response.gh;

import lombok.Data;
import java.util.List;

@Data
public class GHPetListResponse {
    private List<PetItem> list;

    @Data
    public static class PetItem {
        private Long id;
        private String name;
        private String breedName;
        private String type;
        private String gender;
        private String birthday;
        private String avatar;
        private Integer status;
        private String createTime;
    }
}

// GHPetBreedListResponse.java
package com.jd.mallcoo.custom.contract.response.gh;

import lombok.Data;
import java.util.List;

@Data
public class GHPetBreedListResponse {
    private List<BreedItem> list;

    @Data
    public static class BreedItem {
        private Long id;
        private String name;
        private String type;
        private Integer sort;
    }
}

// GHPetAgreementResponse.java
package com.jd.mallcoo.custom.contract.response.gh;

import lombok.Data;

@Data
public class GHPetAgreementResponse {
    private String title;
    private String content;
}
```

- [ ] **步骤 3：创建 MP 端 Request**

```java
// GHQueryPetListRequest.java
package com.jd.mallcoo.custom.mp.contract.request.gh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import lombok.Data;
import lombok.EqualsAndHashCode;

@Data
@EqualsAndHashCode(callSuper = true)
public class GHQueryPetListRequest extends BaseMallIDRequest {
    private String keyword;    // 搜索关键字（手机号/宠物名）
    private Integer pageIndex; // 页码，从1开始
    private Integer pageSize;  // 每页条数，默认20
}

// GHSaveBreedRequest.java
package com.jd.mallcoo.custom.mp.contract.request.gh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import lombok.Data;
import lombok.EqualsAndHashCode;

@Data
@EqualsAndHashCode(callSuper = true)
public class GHSaveBreedRequest extends BaseMallIDRequest {
    private Long id;       // 编辑时传
    private String name;   // 品种名称
    private String type;   // 类型：dog/cat/other
    private Integer sort;  // 排序值
}

// GHDeleteBreedRequest.java
package com.jd.mallcoo.custom.mp.contract.request.gh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import lombok.Data;
import lombok.EqualsAndHashCode;

@Data
@EqualsAndHashCode(callSuper = true)
public class GHDeleteBreedRequest extends BaseMallIDRequest {
    private Long id;
}

// GHSavePetTagConfigRequest.java
// tagId 由研发配置（GH_Pet_TagId）管理，此处仅配置开关
package com.jd.mallcoo.custom.mp.contract.request.gh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import lombok.Data;
import lombok.EqualsAndHashCode;

@Data
@EqualsAndHashCode(callSuper = true)
public class GHSavePetTagConfigRequest extends BaseMallIDRequest {
    private Integer isEnable;
}

// GHSaveAgreementRequest.java
package com.jd.mallcoo.custom.mp.contract.request.gh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import lombok.Data;
import lombok.EqualsAndHashCode;

@Data
@EqualsAndHashCode(callSuper = true)
public class GHSaveAgreementRequest extends BaseMallIDRequest {
    private String title;
    private String content;
}

// GHImportPetsRequest.java
package com.jd.mallcoo.custom.mp.contract.request.gh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import lombok.Data;
import lombok.EqualsAndHashCode;
import java.util.List;

@Data
@EqualsAndHashCode(callSuper = true)
public class GHImportPetsRequest extends BaseMallIDRequest {
    private List<PetImportItem> list;

    @Data
    public static class PetImportItem {
        private String userName;
        private String phone;
        private String petName;
        private String breedName;
        private String type;
        private String gender;
    }
}
```

- [ ] **步骤 4：创建 MP 端 Response**

```java
// GHMpPetListResponse.java
package com.jd.mallcoo.custom.mp.contract.response.gh;

import lombok.Data;
import java.util.List;

@Data
public class GHMpPetListResponse {
    private List<MpPetItem> list;
    private Integer total;
    private Integer pageIndex;
    private Integer pageSize;

    @Data
    public static class MpPetItem {
        private Long id;
        private Long userId;
        private String userName;
        private String phone;
        private String petName;
        private String breedName;
        private String type;
        private String gender;
        private String avatar;
        private String createTime;
    }
}

// GHMpBreedListResponse.java
package com.jd.mallcoo.custom.mp.contract.response.gh;

import lombok.Data;
import java.util.List;

@Data
public class GHMpBreedListResponse {
    private List<BreedItem> dogList;
    private List<BreedItem> catList;
    private List<BreedItem> otherList;

    @Data
    public static class BreedItem {
        private Long id;
        private String name;
        private String type;
        private Integer sort;
    }
}

// GHPetTagConfigResponse.java
package com.jd.mallcoo.custom.mp.contract.response.gh;

import lombok.Data;

@Data
public class GHPetTagConfigResponse {
    private Long tagId;
    private Integer isEnable;
}

// GHMpAgreementResponse.java
package com.jd.mallcoo.custom.mp.contract.response.gh;

import lombok.Data;

@Data
public class GHMpAgreementResponse {
    private String title;
    private String content;
    private Integer status;
}
```

- [ ] **步骤 5：Commit**

```bash
git add mc-custom-contract/ mc-custom-mpcontract/
git commit -m "feat(GH): 添加宠物管理 Request/Response DTO"
```

---

## 任务 3：C 端 Service 层

**文件：**
- 创建：`mc-custom-core/src/main/java/com/jd/mallcoo/custom/core/service/custom/GHService.java`

- [ ] **步骤 1：实现 GHService**

```java
package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.request.gh.GHSavePetRequest;
import com.jd.mallcoo.custom.contract.request.gh.GHDeletePetRequest;
import com.jd.mallcoo.custom.contract.response.gh.GHPetListResponse;
import com.jd.mallcoo.custom.contract.response.gh.GHPetBreedListResponse;
import com.jd.mallcoo.custom.contract.response.gh.GHPetAgreementResponse;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.entity.*;
import com.jd.mallcoo.custom.pojo.mapper.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.text.SimpleDateFormat;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 光环集团宠物管理 C端服务
 * 提供宠物CRUD、品种查询、协议查询等功能
 */
@Service
public class GHService extends ServiceBase {

    @Autowired
    private GHPetInfoMapper petInfoMapper;
    @Autowired
    private GHPetBreedMapper petBreedMapper;
    @Autowired
    private GHPetTagConfigMapper petTagConfigMapper;
    @Autowired
    private GHPetAgreementMapper petAgreementMapper;

    /**
     * 获取品种列表
     */
    public GHPetBreedListResponse getBreedList(BaseMallIDRequest request) {
        List<GHPetBreed> breeds = petBreedMapper.selectByMallIdAndType(
            request.getMallID(), null);
        GHPetBreedListResponse response = new GHPetBreedListResponse();
        response.setList(breeds.stream().map(b -> {
            GHPetBreedListResponse.BreedItem item = new GHPetBreedListResponse.BreedItem();
            item.setId(b.getId());
            item.setName(b.getName());
            item.setType(b.getType());
            item.setSort(b.getSort());
            return item;
        }).collect(Collectors.toList()));
        return response;
    }

    /**
     * 获取当前会员宠物列表
     */
    public GHPetListResponse getPetList(BaseUserIdRequest request) {
        List<GHPetInfo> pets = petInfoMapper.selectByUserId(
            request.getMallID(), request.getUserID());
        GHPetListResponse response = new GHPetListResponse();
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
        response.setList(pets.stream().map(p -> {
            GHPetListResponse.PetItem item = new GHPetListResponse.PetItem();
            item.setId(p.getId());
            item.setName(p.getName());
            item.setBreedName(p.getBreedName());
            item.setType(p.getType());
            item.setGender(p.getGender());
            item.setBirthday(p.getBirthday() != null ? new SimpleDateFormat("yyyy-MM-dd").format(p.getBirthday()) : null);
            item.setAvatar(p.getAvatar());
            item.setStatus(p.getStatus());
            item.setCreateTime(sdf.format(p.getCreateTime()));
            return item;
        }).collect(Collectors.toList()));
        return response;
    }

    /**
     * 保存宠物（新增或编辑）
     * 新增时自动触发标签逻辑
     */
    public Boolean savePet(GHSavePetRequest request) {
        GHPetInfo pet = new GHPetInfo();
        pet.setMallId(request.getMallID());
        pet.setUserId(request.getUserID());
        pet.setName(request.getName());
        pet.setBreedId(request.getBreedId());
        pet.setBreedName(request.getBreedName());
        pet.setType(request.getType());
        pet.setGender(request.getGender());
        pet.setAvatar(request.getAvatar());
        if (request.getBirthday() != null) {
            try {
                pet.setBirthday(new SimpleDateFormat("yyyy-MM-dd").parse(request.getBirthday()));
            } catch (Exception ignored) {}
        }

        if (request.getId() != null) {
            pet.setId(request.getId());
            petInfoMapper.update(pet);
        } else {
            pet.setStatus(1);
            petInfoMapper.insert(pet);
            // 新增宠物 → 打标签
            addPetTag(request.getMallID(), request.getUserID());
        }
        return true;
    }

    /**
     * 删除宠物
     * 删除后检查会员名下宠物数量，为0时删除标签
     */
    public Boolean deletePet(GHDeletePetRequest request) {
        GHPetInfo pet = petInfoMapper.selectById(request.getPetId());
        if (pet == null || !pet.getUserId().equals(request.getUserID())) {
            throw new BizException(0, "宠物不存在");
        }
        petInfoMapper.softDelete(request.getPetId());

        // 检查剩余宠物数量
        int remainCount = petInfoMapper.countByUserId(request.getMallID(), request.getUserID());
        if (remainCount == 0) {
            removePetTag(request.getMallID(), request.getUserID());
        }
        return true;
    }

    /**
     * 获取服务协议
     */
    public GHPetAgreementResponse getAgreement(BaseMallIDRequest request) {
        GHPetAgreement agreement = petAgreementMapper.selectByMallId(request.getMallID());
        if (agreement == null) {
            throw new BizException(0, "协议未配置");
        }
        GHPetAgreementResponse response = new GHPetAgreementResponse();
        response.setTitle(agreement.getTitle());
        response.setContent(agreement.getContent());
        return response;
    }

    /**
     * 为会员添加宠物标签
     * isEnable 从 DB 读取，tagId 从研发配置（Key: GH_Pet_TagId）读取
     */
    private void addPetTag(Long mallId, Long userId) {
        GHPetTagConfig config = petTagConfigMapper.selectByMallId(mallId);
        if (config == null || config.getIsEnable() != 1) return;
        Long tagId = getExtConfig(mallId, "GH_Pet_TagId",
            v -> v == null || v.isBlank() ? null : Long.parseLong(v.trim()));
        if (tagId == null) return;
        try {
            var mallcard = getCurrUserCardByUserId(userId, mallId);
            addMemberTag(mallId, mallcard.getMallcardId(), tagId);
        } catch (Exception ignored) {}
    }

    /**
     * 为会员删除宠物标签
     * isEnable 从 DB 读取，tagId 从研发配置（Key: GH_Pet_TagId）读取
     */
    private void removePetTag(Long mallId, Long userId) {
        GHPetTagConfig config = petTagConfigMapper.selectByMallId(mallId);
        if (config == null || config.getIsEnable() != 1) return;
        Long tagId = getExtConfig(mallId, "GH_Pet_TagId",
            v -> v == null || v.isBlank() ? null : Long.parseLong(v.trim()));
        if (tagId == null) return;
        try {
            var mallcard = getCurrUserCardByUserId(userId, mallId);
            removeMemberTag(mallId, mallcard.getMallcardId(), tagId);
        } catch (Exception ignored) {}
    }
}
```

- [ ] **步骤 2：Commit**

```bash
git add mc-custom-core/
git commit -m "feat(GH): 实现宠物管理 C端 Service"
```

---

## 任务 4：后台 MP Service 层

**文件：**
- 创建：`mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/service/custom/GHMpService.java`

- [ ] **步骤 1：实现 GHMpService**

```java
package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.request.gh.*;
import com.jd.mallcoo.custom.mp.contract.response.gh.*;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.entity.*;
import com.jd.mallcoo.custom.pojo.mapper.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.text.SimpleDateFormat;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 光环集团宠物管理后台服务
 * 提供品种维护、宠物列表查询、标签配置、协议管理等后台功能
 */
@Service
public class GHMpService extends ServiceBase {

    @Autowired
    private GHPetBreedMapper petBreedMapper;
    @Autowired
    private GHPetInfoMapper petInfoMapper;
    @Autowired
    private GHPetTagConfigMapper petTagConfigMapper;
    @Autowired
    private GHPetAgreementMapper petAgreementMapper;

    /**
     * 分页查询宠物列表
     */
    public GHMpPetListResponse queryPetList(GHQueryPetListRequest request) {
        int pageIndex = request.getPageIndex() != null ? request.getPageIndex() : 1;
        int pageSize = request.getPageSize() != null ? request.getPageSize() : 20;
        int offset = (pageIndex - 1) * pageSize;

        List<GHPetInfo> list = petInfoMapper.selectByMallId(
            request.getMallID(), request.getKeyword(), offset, pageSize);
        int total = petInfoMapper.countByMallId(request.getMallID(), request.getKeyword());

        GHMpPetListResponse response = new GHMpPetListResponse();
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
        response.setList(list.stream().map(p -> {
            GHMpPetListResponse.MpPetItem item = new GHMpPetListResponse.MpPetItem();
            item.setId(p.getId());
            item.setUserId(p.getUserId());
            item.setPetName(p.getName());
            item.setBreedName(p.getBreedName());
            item.setType(p.getType());
            item.setGender(p.getGender());
            item.setAvatar(p.getAvatar());
            item.setCreateTime(sdf.format(p.getCreateTime()));
            return item;
        }).collect(Collectors.toList()));
        response.setTotal(total);
        response.setPageIndex(pageIndex);
        response.setPageSize(pageSize);
        return response;
    }

    /**
     * 获取品种列表（按类型分组）
     */
    public GHMpBreedListResponse getBreedList(BaseMallIDRequest request) {
        List<GHPetBreed> all = petBreedMapper.selectByMallIdAndType(request.getMallID(), null);
        GHMpBreedListResponse response = new GHMpBreedListResponse();
        response.setDogList(filterBreeds(all, "dog"));
        response.setCatList(filterBreeds(all, "cat"));
        response.setOtherList(filterBreeds(all, "other"));
        return response;
    }

    private List<GHMpBreedListResponse.BreedItem> filterBreeds(List<GHPetBreed> all, String type) {
        return all.stream()
            .filter(b -> type.equals(b.getType()))
            .map(b -> {
                GHMpBreedListResponse.BreedItem item = new GHMpBreedListResponse.BreedItem();
                item.setId(b.getId());
                item.setName(b.getName());
                item.setType(b.getType());
                item.setSort(b.getSort());
                return item;
            }).collect(Collectors.toList());
    }

    /**
     * 保存品种（新增或编辑）
     */
    public Boolean saveBreed(GHSaveBreedRequest request) {
        GHPetBreed breed = new GHPetBreed();
        breed.setMallId(request.getMallID());
        breed.setName(request.getName());
        breed.setType(request.getType());
        breed.setSort(request.getSort() != null ? request.getSort() : 0);
        if (request.getId() != null) {
            breed.setId(request.getId());
            petBreedMapper.update(breed);
        } else {
            breed.setStatus(1);
            petBreedMapper.insert(breed);
        }
        return true;
    }

    /**
     * 删除品种
     */
    public Boolean deleteBreed(GHDeleteBreedRequest request) {
        petBreedMapper.deleteById(request.getId());
        return true;
    }

    /**
     * 获取标签配置
     * tagId 从研发配置（Key: GH_Pet_TagId）读取，isEnable 从 DB 读取
     */
    public GHPetTagConfigResponse getTagConfig(BaseMallIDRequest request) {
        GHPetTagConfig config = petTagConfigMapper.selectByMallId(request.getMallID());
        Long tagId = getExtConfig(request.getMallID(), "GH_Pet_TagId",
            v -> v == null || v.isBlank() ? null : Long.parseLong(v.trim()));
        GHPetTagConfigResponse response = new GHPetTagConfigResponse();
        response.setTagId(tagId);
        response.setIsEnable(config != null ? config.getIsEnable() : 0);
        return response;
    }

    /**
     * 保存标签配置
     * 仅保存 isEnable 开关，tagId 通过研发配置管理
     */
    public Boolean saveTagConfig(GHSavePetTagConfigRequest request) {
        GHPetTagConfig config = new GHPetTagConfig();
        config.setMallId(request.getMallID());
        config.setIsEnable(request.getIsEnable());
        petTagConfigMapper.insertOrUpdate(config);
        return true;
    }

    /**
     * 获取协议
     */
    public GHMpAgreementResponse getAgreement(BaseMallIDRequest request) {
        GHPetAgreement agreement = petAgreementMapper.selectByMallId(request.getMallID());
        GHMpAgreementResponse response = new GHMpAgreementResponse();
        if (agreement != null) {
            response.setTitle(agreement.getTitle());
            response.setContent(agreement.getContent());
            response.setStatus(agreement.getStatus());
        }
        return response;
    }

    /**
     * 保存协议
     */
    public Boolean saveAgreement(GHSaveAgreementRequest request) {
        GHPetAgreement agreement = new GHPetAgreement();
        agreement.setMallId(request.getMallID());
        agreement.setTitle(request.getTitle());
        agreement.setContent(request.getContent());
        agreement.setStatus(1);
        petAgreementMapper.insertOrUpdate(agreement);
        return true;
    }

    /**
     * 批量导入宠物
     */
    public Boolean importPets(GHImportPetsRequest request) {
        if (request.getList() == null || request.getList().isEmpty()) {
            throw new BizException(0, "导入数据为空");
        }
        List<GHPetInfo> pets = request.getList().stream().map(item -> {
            GHPetInfo pet = new GHPetInfo();
            pet.setMallId(request.getMallID());
            pet.setName(item.getPetName());
            pet.setBreedName(item.getBreedName());
            pet.setType(item.getType() != null ? item.getType() : "dog");
            pet.setGender(item.getGender());
            pet.setStatus(1);
            return pet;
        }).collect(Collectors.toList());
        petInfoMapper.batchInsert(pets);
        return true;
    }
}
```

- [ ] **步骤 2：Commit**

```bash
git add mc-custom-mpcore/
git commit -m "feat(GH): 实现宠物管理后台 MpService"
```

---

## 任务 5：C 端 Controller

**文件：**
- 创建：`mc-custom-host-api/src/main/java/com/jd/mallcoo/custom/host/open/web/controller/GHController.java`

- [ ] **步骤 1：实现 GHController**

```java
package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.request.gh.GHSavePetRequest;
import com.jd.mallcoo.custom.contract.request.gh.GHDeletePetRequest;
import com.jd.mallcoo.custom.contract.response.gh.GHPetListResponse;
import com.jd.mallcoo.custom.contract.response.gh.GHPetBreedListResponse;
import com.jd.mallcoo.custom.contract.response.gh.GHPetAgreementResponse;
import com.jd.mallcoo.custom.core.service.custom.GHService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 光环集团宠物管理C端接口
 * 提供宠物列表、品种查询、认证提交、协议查询等功能
 */
@RestController
@RequestMapping("/GH")
@Api(tags = "光环集团宠物管理接口")
public class GHController extends BaseController {

    @Autowired
    private GHService ghService;

    @ApiOperation("获取品种列表")
    @PostMapping("/GetPetBreedList")
    public BizResult<GHPetBreedListResponse> getBreedList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> ghService.getBreedList(x), request);
    }

    @ApiOperation("获取当前会员宠物列表")
    @PostMapping("/GetPetList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GHPetListResponse> getPetList(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> ghService.getPetList(x), request);
    }

    @ApiOperation("添加/编辑宠物")
    @PostMapping("/SavePet")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> savePet(@RequestBody GHSavePetRequest request) {
        return getResult(x -> ghService.savePet(x), request);
    }

    @ApiOperation("删除宠物")
    @PostMapping("/DeletePet")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> deletePet(@RequestBody GHDeletePetRequest request) {
        return getResult(x -> ghService.deletePet(x), request);
    }

    @ApiOperation("获取宠物管理服务协议")
    @PostMapping("/GetPetAgreement")
    public BizResult<GHPetAgreementResponse> getAgreement(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> ghService.getAgreement(x), request);
    }
}
```

- [ ] **步骤 2：Commit**

```bash
git add mc-custom-host-api/
git commit -m "feat(GH): 添加宠物管理 C端 Controller"
```

---

## 任务 6：后台 MP Controller

**文件：**
- 创建：`mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/controller/GHMpController.java`

- [ ] **步骤 1：实现 GHMpController**

```java
package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.request.gh.*;
import com.jd.mallcoo.custom.mp.contract.response.gh.*;
import com.jd.mallcoo.custom.mpcore.service.custom.GHMpService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 光环集团宠物管理后台接口
 * 提供品种维护、宠物列表、标签配置、协议管理等后台功能
 */
@RestController
@RequestMapping("/GH")
@Api(tags = "光环集团宠物管理后台接口")
public class GHMpController extends BaseController {

    @Autowired
    private GHMpService ghMpService;

    @ApiOperation("分页查询宠物列表")
    @PostMapping("/QueryPetList")
    public BizResult<GHMpPetListResponse> queryPetList(@RequestBody GHQueryPetListRequest request) {
        return getResult(x -> ghMpService.queryPetList(x), request);
    }

    @ApiOperation("获取品种列表")
    @PostMapping("/GetBreedList")
    public BizResult<GHMpBreedListResponse> getBreedList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> ghMpService.getBreedList(x), request);
    }

    @ApiOperation("保存品种")
    @PostMapping("/SaveBreed")
    public BizResult<Boolean> saveBreed(@RequestBody GHSaveBreedRequest request) {
        return getResult(x -> ghMpService.saveBreed(x), request);
    }

    @ApiOperation("删除品种")
    @PostMapping("/DeleteBreed")
    public BizResult<Boolean> deleteBreed(@RequestBody GHDeleteBreedRequest request) {
        return getResult(x -> ghMpService.deleteBreed(x), request);
    }

    @ApiOperation("获取标签配置")
    @PostMapping("/GetPetTagConfig")
    public BizResult<GHPetTagConfigResponse> getTagConfig(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> ghMpService.getTagConfig(x), request);
    }

    @ApiOperation("保存标签配置")
    @PostMapping("/SavePetTagConfig")
    public BizResult<Boolean> saveTagConfig(@RequestBody GHSavePetTagConfigRequest request) {
        return getResult(x -> ghMpService.saveTagConfig(x), request);
    }

    @ApiOperation("获取协议")
    @PostMapping("/GetAgreement")
    public BizResult<GHMpAgreementResponse> getAgreement(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> ghMpService.getAgreement(x), request);
    }

    @ApiOperation("保存协议")
    @PostMapping("/SaveAgreement")
    public BizResult<Boolean> saveAgreement(@RequestBody GHSaveAgreementRequest request) {
        return getResult(x -> ghMpService.saveAgreement(x), request);
    }

    @ApiOperation("批量导入宠物")
    @PostMapping("/ImportPets")
    public BizResult<Boolean> importPets(@RequestBody GHImportPetsRequest request) {
        return getResult(x -> ghMpService.importPets(x), request);
    }
}
```

- [ ] **步骤 2：Commit**

```bash
git add mc-custom-host-mp/
git commit -m "feat(GH): 添加宠物管理后台 MpController"
```

---
