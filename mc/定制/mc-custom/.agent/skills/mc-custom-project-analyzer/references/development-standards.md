# Development Standards

This document provides complete coding conventions and best practices for the mc-customJava project.

## Project Features

### Multi-Mall Customization
每个商场有独立的Controller，支持商场定制化开发
- 示例: XingHeController, TaikooMpController, BahqController

### Template-Based Configuration
支持定制模板配置，灵活控制页面展示
- 模板按商场名称分目录管理
- 支持多版本控制
- 支持模块化配置

### Multi-Environment Support
dev、test、simulation、product环境配置

### Layered Architecture
Controller-Service-Repository分层清晰

### Permission Management
基于注解的权限管理系统

---

## File Creation Guidelines

### General Principles

**新建文件时，需要参考当前其他项目的实现方式，保持一致性**

---

### DTO/Request/Response Organization

**规则**: 按项目/商场名称分目录存储，区分C端和B端契约层

#### C端契约层 - mc-custom-contract

**DTO数据传输对象**
```
Path: source/mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/dto/

目录示例:
├── advertise/        # 广告相关
├── bandao/           # 半岛商场
├── bjgm/             # 北京国贸
├── cddyc/            # 成都大悦城
├── comm/             # 通用
├── community/        # 社区服务
└── {project-name}/   # 其他项目
```

**Request请求对象**
```
Path: source/mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/request/

目录示例:
├── bahq/             # 八号公馆
├── brand/            # 品牌相关
├── community/        # 社区
├── gh/               # 国豪
├── hj/               # 汇聚
├── xinghe/           # 星河
└── {project-name}/   # 其他项目
```

**Response响应对象**
```
Path: source/mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/response/

目录示例:
├── advertise/        # 广告相关
├── bahq/             # 八号公馆
├── bandao/           # 半岛
├── bjgm/             # 北京国贸
├── cddyc/            # 成都大悦城
├── community/        # 社区
├── gh/               # 国豪
├── henglong/         # 恒隆
├── hj/               # 汇聚
├── xinghe/           # 星河
├── xingheCZK/        # 星河储值卡
├── xinghePoint/      # 星河积分
├── xtd/              # 新天地
└── {project-name}/   # 其他项目
```

#### B端契约层 - mc-custom-mpcontract

**组织结构与C端类似，专门用于B端后台管理页面接口的契约定义**
```
Path: source/mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mpcontract/

目录结构:
├── dto/{project-name}/
├── request/{project-name}/
└── response/{project-name}/
```

**命名约定**:
- **C端**: `com.jd.mallcoo.custom.contract.{type}.{project-name}`
- **B端**: `com.jd.mallcoo.custom.mpcontract.{type}.{project-name}`
- 类名: `{Feature}DTO`, `{Feature}Request`, `{Feature}Response`

**示例**:
```java
// C端DTO示例
package com.jd.mallcoo.custom.contract.dto.bjgm;

@Data
public class MemberInfoDTO {
    private Long memberId;
    private String memberName;
    private Integer level;
}

// B端DTO示例
package com.jd.mallcoo.custom.mpcontract.dto.bjgm;

@Data
public class MemberManageDTO {
    private Long memberId;
    private String memberName;
    private String manageLevel;
}
```

---

### Controller Organization

**规则**: 按接口类型(B端后台、C端API)划分

#### B端/M后台 Controller
```
Path: source/mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/controller/

特点:
- 按商场命名Controller类
- 使用B端用户体系
- 66个定制Controller

示例类名:
- XingHeController          # 星河商场
- TaikooMpController        # 太古商场
- BahqController            # 八号公馆
- BjgmController            # 北京国贸
```

**命名约定**:
- 类名: `{MallName}Controller` 或 `{MallName}MpController`
- 包名: `com.jd.mallcoo.custom.host.mp.controller`
- 路径前缀: `/mall/{mall-code}`

**示例**:
```java
package com.jd.mallcoo.custom.host.mp.controller;

@RestController
@RequestMapping("/mall/xinghe")
@Slf4j
public class XingHeController {
    
    @Autowired
    private MemberMpService memberMpService;
    
    @PostMapping("/member/manage")
    public Result<MemberManageResponse> manageMember(@RequestBody MemberManageRequest request) {
        // B端业务逻辑
    }
}
```

---

#### C端/API Controller
```
Path: source/mc-custom-host-api/src/main/java/com/jd/mallcoo/custom/host/api/controller/

特点:
- 采用C端用户体系
- 与B端后台接口使用不同的用户认证和权限体系
- 面向消费者
```

**命名约定**:
- 类名: `{Feature}Api` 或 `{Feature}ApiController`
- 包名: `com.jd.mallcoo.custom.host.api.controller`
- 路径前缀: `/api`

**示例**:
```java
package com.jd.mallcoo.custom.host.api.controller;

@RestController
@RequestMapping("/api/member")
@Slf4j
public class MemberApiController {
    
    @Autowired
    private MemberService memberService;
    
    @PostMapping("/info")
    public Result<MemberInfoDTO> getMemberInfo() {
        // C端业务逻辑
    }
}
```

---

### Service Organization

**规则**: 区分C端业务(core)和B端业务(mpcore)

#### C端业务 Service
```
Path: source/mc-custom-core/src/main/java/com/jd/mallcoo/custom/core/service/

说明:
- 存放C端API接口通用的业务逻辑
- 不区分特定项目或商场
- Service层包含13个Service
- 面向消费者

示例:
- MemberService
- ActivityService
- PointsService
- ParkingService
```

**命名约定**:
- 接口名: `{Feature}Service`
- 实现类名: `{Feature}ServiceImpl`
- 包名: `com.jd.mallcoo.custom.core.service`

**示例**:
```java
package com.jd.mallcoo.custom.core.service;

public interface MemberService {
    MemberInfoDTO getMemberInfo(Long memberId);
    Boolean updateMemberLevel(Long memberId, Integer level);
}
```

---

#### B端业务 Service
```
Path: source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/service/

说明:
- 存放B端后台管理页特有的业务逻辑
- Service层包含6个Service
- 包含Utils(10个工具类)
- 面向商场管理员和商户
```

**命名约定**:
- 接口名: `{Feature}MpService`
- 实现类名: `{Feature}MpServiceImpl`
- 包名: `com.jd.mallcoo.custom.mpcore.service`

**示例**:
```java
package com.jd.mallcoo.custom.mpcore.service;

public interface MemberMpService {
    MemberManageDTO getMemberManageInfo(Long memberId);
    Boolean updateMemberManageLevel(Long memberId, String level);
}
```

---

### Utilities Organization

**规则**: 放在mc-custom-common模块的utils目录

```
Path: source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common/utils/

说明:
- 存放通用工具类
- 共18个工具类
- 如日期处理、字符串处理、加密解密等

示例:
- DateUtil
- StringUtil
- EncryptUtil
- JsonUtil
```

**命名约定**:
- 类名: `{Feature}Util`
- 包名: `com.jd.mallcoo.custom.common.utils`

**示例**:
```java
package com.jd.mallcoo.custom.common.utils;

public class DateUtil {
    public static String formatDate(Date date, String pattern) {
        // 实现
    }
}
```

---

### Enums Organization

**规则**: 统一放在mc-custom-common模块的enums目录

```
Path: source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common/enums/

说明:
- 存放项目通用枚举定义
- 共17个枚举
- 包括各种状态码、类型定义等

示例:
- MemberLevelEnum
- OrderStatusEnum
- ActivityTypeEnum
- PointsTypeEnum
```

**命名约定**:
- 类名: `{Feature}Enum`
- 包名: `com.jd.mallcoo.custom.common.enums`

**示例**:
```java
package com.jd.mallcoo.custom.common.enums;

@Getter
@AllArgsConstructor
public enum MemberLevelEnum {
    
    NORMAL(1, "普通会员"),
    SILVER(2, "银卡会员"),
    GOLD(3, "金卡会员"),
    PLATINUM(4, "白金会员");
    
    private final Integer code;
    private final String desc;
}
```

---

## Directory Organization Principles

### 核心原则

1. **按功能模块划分，而非按技术层面划分**
   - 例如: member、activity、points等，而不是controller、service等

2. **同一项目的相关代码集中在对应目录下**
   - 星河商场相关的所有代码都在xinghe目录下
   - 北京国贸相关的所有代码都在bjgm目录下

3. **通用代码放在common、core等通用模块中**
   - 所有项目共用的代码放在mc-custom-common
   - 所有项目共用的业务逻辑放在mc-custom-core

4. **定制化代码按项目名称分目录管理**
   - DTO、Request、Response按项目分目录
   - Controller按商场命名
   - 便于新增项目时的代码管理和维护

---

## Code Style Guidelines

### 注解使用

**Lombok注解**:
```java
@Data                    // 生成getter/setter/toString/equals/hashCode
@Slf4j                   // 生成日志对象
@AllArgsConstructor      // 全参构造函数
@NoArgsConstructor       // 无参构造函数
@Builder                 // 构建器模式
```

**Spring注解**:
```java
@Service                 // Service层
@Repository              // Repository层
@RestController          // Controller层
@RequestMapping          // 请求路径
@Autowired               // 依赖注入
```

**MapStruct注解**:
```java
@Mapper(componentModel = "spring")  // 对象映射接口
```

### 日志规范

```java
@Slf4j
public class MemberServiceImpl {
    
    public MemberInfoDTO getMemberInfo(Long memberId) {
        log.info("查询会员信息, memberId={}", memberId);
        
        try {
            // 业务逻辑
            log.info("查询会员信息成功, memberId={}", memberId);
            return memberInfo;
        } catch (Exception e) {
            log.error("查询会员信息失败, memberId={}", memberId, e);
            throw e;
        }
    }
}
```

### 异常处理

```java
@Service
@Slf4j
public class MemberServiceImpl implements MemberService {
    
    @Override
    public MemberInfoDTO getMemberInfo(Long memberId) {
        if (memberId == null) {
            log.error("会员ID不能为空");
            throw new BusinessException("会员ID不能为空");
        }
        // 业务逻辑
    }
}
```

---

## Package Structure Template

```
com.jd.mallcoo.custom.contract
├── base/                    # 基础契约类
├── dto/
│   ├── {project-name}/     # 项目特定DTO
│   └── comm/               # 通用DTO
├── request/
│   ├── {project-name}/     # 项目特定Request
│   └── comm/               # 通用Request
└── response/
    ├── {project-name}/     # 项目特定Response
    └── comm/               # 通用Response

com.jd.mallcoo.custom.common
├── annotation/             # 自定义注解
├── aop/                    # AOP切面
├── enums/                  # 枚举定义
├── exception/              # 异常类
├── thread/                 # 线程工具
└── utils/                  # 工具类

com.jd.mallcoo.custom.core
├── service/                # 通用业务Service
├── repository/             # 数据访问层
├── config/                 # 配置类
└── client/                 # 外部调用客户端

com.jd.mallcoo.custom.mpcore
├── service/                # 小程序业务Service
├── repository/             # 数据访问层
├── config/                 # 配置类
├── client/                 # 外部调用客户端
└── utils/                  # 小程序工具类

com.jd.mallcoo.custom.host.mp
└── controller/             # B端/M后台Controller

com.jd.mallcoo.custom.host.api
└── controller/             # C端/API Controller

com.jd.mallcoo.custom.pojo
├── mysql/                  # MySQL实体类
└── mongo/                  # MongoDB实体类
```

---

## Development Workflow

### 新增功能开发流程

1. **确定所属模块**
   - 通用功能 → mc-custom-core
   - 小程序功能 → mc-custom-mpcore
   - B端接口 → mc-custom-host-mp
   - C端接口 → mc-custom-host-api

2. **创建契约对象**
   - DTO: `contract/dto/{project-name}/`
   - Request: `contract/request/{project-name}/`
   - Response: `contract/response/{project-name}/`

3. **实现业务逻辑**
   - Service接口和实现类
   - Repository接口（如需要）

4. **创建接口层**
   - B端: `host-mp/controller/{MallName}Controller`
   - C端: `host-api/controller/{Feature}Api`

5. **测试验证**
   - 单元测试
   - 接口测试
   - 集成测试

---

### 新增商场定制流程

1. **创建目录结构**
   ```
   contract/
   ├── dto/{mall-code}/
   ├── request/{mall-code}/
   └── response/{mall-code}/
   ```

2. **创建Controller**
   ```java
   @RestController
   @RequestMapping("/mall/{mall-code}")
   public class {MallName}Controller {
       // 接口实现
   }
   ```

3. **创建DTO/Request/Response**
   - 按功能模块创建相应的契约对象

4. **实现Service逻辑**
   - 复用通用Service或创建新的Service

5. **配置模板**
   - 在模板系统中配置商场特定模板