# Module Details

This document provides detailed information about each module in the mc-customJava project.

## C端API接口层

### mc-custom-host-api - C端对外接口

**Path**: `source/mc-custom-host-api`

**职责**: 对外C端API接口入口层（面向C端用户：消费者）

**包含内容**:
- C端API接口定义

**特点**:
- 采用C端用户体系
- 与mp后台接口使用不同的用户认证和权限体系

---

### mc-custom-core - C端API接口核心业务

**Path**: `source/mc-custom-core/src/main/java/com/jd/mallcoo/custom/core`

**职责**: C端API接口核心业务逻辑

**包含内容**:
- Service(13个)
- Repository
- Config
- Annotation
- Client

**说明**: 存放各模块通用的业务逻辑，不区分特定项目或商场

---

### mc-custom-contract - C端API接口契约层

**Path**: `source/mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract`

**职责**: C端接口定义、请求响应对象、数据传输对象

**包含内容**:

#### Base基础类 (46个)
- 路径: `source/mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/base/`
- 说明: 存放基础契约类，如基础请求、响应、分页对象等

#### DTO数据传输对象
- 路径: `source/mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/dto/`
- 目录结构: 按项目/商场名称分目录存储
- 示例目录: advertise(广告)、bandao(半岛)、bjgm(北京国贸)、cddyc(成都大悦城)、comm(通用)、community(社区)等
- 说明: 存放各业务领域的数据传输对象，后续可根据需求添加新的项目目录

#### Request请求对象
- 路径: `source/mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/request/`
- 目录结构: 按项目/商场名称分目录存储
- 示例目录: bahq、brand(品牌)、community(社区)、gh(国豪)、hj(汇聚)、xinghe(星河)等
- 说明: 存放各项目的请求参数对象，后续可根据需求添加新的项目目录

#### Response响应对象
- 路径: `source/mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/response/`
- 目录结构: 按项目/商场名称分目录存储
- 示例目录: advertise(广告)、bahq(八号公馆)、bandao(半岛)、bjgm(北京国贸)、cddyc(成都大悦城)、community(社区)、gh(国豪)、henglong(恒隆)、hj(汇聚)、xinghe(星河)、xingheCZK(星河储值卡)、xinghePoint(星河积分)、xtd(新天地)等
- 说明: 存放各项目的响应结果对象，后续可根据需求添加新的项目目录

> **注意**: dto、request、response三个目录均采用按项目/商场名称分目录的组织方式，便于新增项目时的代码管理和维护

## B端后台管理接口层

### mc-custom-host-mp - B端后台管理页面接口

**Path**: `source/mc-custom-host-mp`

**职责**: B端后台管理页面接口入口层（面向B端用户：商场管理员、商户）

**包含内容**:
- 66个Controller（各商场定制Controller）
- 全局异常处理
- 配置类
- 拦截器

**特点**:
- 包含大量商场定制化Controller（如TaikooMpController、XingHeController等）
- 采用B端用户体系
- 按商场名称命名Controller类

**示例Controller**: XingHeController, TaikooMpController, BahqController等

---

### mc-custom-mpcore - B端后台管理页核心业务

**Path**: `source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore`

**职责**: B端后台管理页特定业务逻辑

**包含内容**:
- Service(6个)
- Repository
- Config
- Client
- Utils(10个)

**说明**: 存放B端后台管理页特有的业务逻辑和工具类

---

### mc-custom-mpcontract - B端后台管理页面接口契约层

**Path**: `source/mc-custom-mpcontract`

**职责**: B端接口定义、请求响应对象、数据传输对象（按项目分目录）

**说明**: 存放B端后台管理页面特有的契约定义，组织结构与mc-custom-contract类似

## 公共服务层

---

### mc-custom-common - 公共工具

**Path**: `source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common`

**职责**: 通用工具类和组件、枚举定义

**包含内容**:

#### Utils工具类 (18个)
- 路径: `source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common/utils/`
- 说明: 存放通用工具类，如日期处理、字符串处理、加密解密等

#### Enums枚举定义 (17个)
- 路径: `source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common/enums/`
- 说明: 存放项目通用枚举定义，包括各种状态码、类型定义等

#### Annotations注解
- 路径: `source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common/annotation/`
- 说明: 存放自定义注解

#### AOP切面
- 路径: `source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common/aop/`
- 说明: 存放AOP切面配置

#### Exception异常
- 路径: `source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common/exception/`
- 说明: 存放自定义异常类

#### Thread线程
- 路径: `source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common/thread/`
- 说明: 存放线程相关工具

---

### mc-custom-common - 公共工具

**Path**: `source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common`

**职责**: 通用工具类和组件、枚举定义

**包含内容**:

#### Utils工具类 (18个)
- 路径: `source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common/utils/`
- 说明: 存放通用工具类，如日期处理、字符串处理、加密解密等

#### Enums枚举定义 (17个)
- 路径: `source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common/enums/`
- 说明: 存放项目通用枚举定义，包括各种状态码、类型定义等

#### Annotations注解
- 路径: `source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common/annotation/`
- 说明: 存放自定义注解

#### AOP切面
- 路径: `source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common/aop/`
- 说明: 存放AOP切面配置

#### Exception异常
- 路径: `source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common/exception/`
- 说明: 存放自定义异常类

#### Thread线程
- 路径: `source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common/thread/`
- 说明: 存放线程相关工具

### mc-custom-pojo - 数据对象

**Path**: `source/mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo`

**职责**: 实体类定义

**包含内容**:
- mysql - MySQL数据库实体类
- mongo - MongoDB数据库实体类

**说明**: 存放所有数据库表对应的实体类

---

## 定时任务服务层

### mc-custom-host-service - 服务端服务

**Path**: `source/mc-custom-host-service`

**职责**: 服务端业务服务

**说明**: 提供服务端业务服务实现

---

### mc-custom-host-task - 定时任务服务

**Path**: `source/mc-custom-host-task`

**职责**: 定时任务服务

**说明**: 提供定时任务相关的业务服务

---

### mc-custom-taskcore - 定时任务核心逻辑

**Path**: `source/mc-custom-taskcore`

**职责**: 任务核心逻辑

**说明**: 存放任务相关的核心业务逻辑

---

### mc-auto - 自动化模块

**Path**: `source/mc-auto`

**职责**: 自动化相关功能

**说明**: 提供自动化相关的功能支持

---

### mc-contract - 契约模块

**Path**: `source/mc-contract`

**职责**: 契约定义

**说明**: 提供契约相关的定义

---

### mc-custom-third-core - 第三方集成

**Path**: `source/mc-custom-third-core`

**职责**: 第三方服务集成

**说明**: 存放第三方服务集成的相关代码

---

### mc-custom-mpcontract - 小程序契约

**Path**: `source/mc-custom-mpcontract`

**职责**: 小程序端契约定义

**说明**: 存放小程序端特有的契约定义