# mc-custom 项目概览

## 目标

mc-custom 是**商场定制化服务系统**，为各商场（如太古里、星河、北京国贸、成都大悦城、半岛、汇聚、恒隆、新天地等）提供差异化的业务定制能力。系统通过统一的多模块架构，支撑不同商场的会员运营、活动管理、积分系统、停车服务、定制模板、消息推送、广告管理、社区服务等业务场景，目标是在最大化复用通用能力的同时，灵活承载各商场的个性化需求。

## 技术栈

- **语言**: Java 11
- **核心框架**: Spring Boot 2.6.6
- **构建工具**: Maven（多模块）
- **数据库访问**: MyBatis-Plus 3.4.2、Sharding-JDBC 4.1.1
- **数据存储**: MySQL、MongoDB
- **工具库**: Lombok 1.18.22、Hutool 5.6.3、MapStruct 1.4.2.Final
- **API 文档**: Swagger 2.10.5
- **其他**: EasyExcel 2.2.8、iText 5.5.13.2、Google ZXing 3.4.1
- **依赖管理**: mc-basic-bom 0.7.0、mc-framework-bom 0.0.33

## 项目规范

### 代码风格

- **Java 版本**: Java 11，可使用 `var`、`new ArrayList<>() {{ ... }}` 等语法
- **代码简化**: 优先使用 Lombok 简化 POJO；对象映射使用 MapStruct
- **命名约定**:
  - Controller：`项目缩写 + Controller`（C 端）/ `项目缩写 + MpController`（B 端后台）
  - Service：`项目缩写 + Service`
  - Request/Response：`项目缩写 + 功能描述 + Request/Response`
  - API 路径：`/项目缩写/PascalMethodName`，例如 `/CDDYC/GetGiftPackageConfig`
  - Service 方法前缀：`get`（单条查询）/ `query|list`（列表）/ `save` / `update` / `delete` /`is|has|check`（判断）/ `batch + 操作`
- **注释**: 类与公开方法必须含 Javadoc；Controller 方法必须加 `@ApiOperation`
- **异常**: 业务异常统一使用 `BizException(code, msg)`

### 架构模式

- **多模块分层**（Controller → Service → Repository）：
  - **入口层**：
    - `mc-custom-host-api`（C 端，面向消费者小程序/APP）
    - `mc-custom-host-mp`（B 端后台，面向商场管理员/商户运营）
    - `mc-custom-host-service`（内部服务：MQ 消费、定时任务、内部 RPC）
    - `mc-custom-host-task`（定时任务运行宿主）
  - **业务层**：
    - `mc-custom-core`（C 端 + ServiceAPI 共用的通用核心业务）
    - `mc-custom-mpcore`（后台管理专用业务）
    - `mc-custom-taskcore`（任务核心逻辑）
    - `mc-custom-third-core`（第三方系统集成）
  - **契约层**：
    - `mc-custom-contract`（C 端 / ServiceAPI 的 Request / Response / DTO / base）
    - `mc-custom-mpcontract`（后台管理的 Request / Response / DTO）
    - `mc-contract`（通用契约）
  - **数据层**：`mc-custom-pojo`（MySQL / Mongo 实体）
  - **公共层**：`mc-custom-common`（工具类、枚举、注解、AOP、异常、线程）
  - **其他**：`mc-auto`（自动化）

- **接口三分类**：

  | 类型 | Controller | Service | 契约 |
  |------|-----------|---------|------|
  | API（C 端） | `mc-custom-host-api` | `mc-custom-core` | `mc-custom-contract` |
  | MPAPI（B 端后台） | `mc-custom-host-mp` | `mc-custom-mpcore` | `mc-custom-mpcontract` |
  | ServiceAPI（内部） | `mc-custom-host-service` | `mc-custom-core` | `mc-custom-contract`（含 `base.mq`） |

- **包路径前缀**：
  - C 端 Controller：`com.jd.mallcoo.custom.host.open.web.controller`
  - 后台 Controller：`com.jd.mallcoo.custom.host.mp.web.controller`
  - 内部 Controller：`com.jd.mallcoo.custom.host.service.web.controller`
  - 通用 Service：`com.jd.mallcoo.custom.core.service.custom`
  - 后台 Service：`com.jd.mallcoo.custom.mpcore.service.custom`

- **DTO/Request/Response 组织**：在 contract / mpcontract 模块下，**按项目（商场）名称分子目录**（例如 `cddyc`、`xinghe`、`bjgm`、`bandao`、`comm` 等），便于多商场定制并行演进。

- **权限控制**:
  - C 端：`@UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)`（按需）
  - 后台：`@CheckPermission(PermissionList.XXX)`（按需）
  - ServiceAPI：通常无需权限校验
  - 注解驱动，按业务需要灵活添加

- **定制模板能力**：系统内置「定制页面模板」配置中心，运营人员可在后台为各商场配置模板/模块/元素/属性，C 端通过 `MallID + templateName` 拉取配置，减少简单配置类需求的研发投入。

### 测试策略

- 测试遵循"按需添加"原则，仅在确有必要时编写测试
- 优先保障关键业务路径（积分、订单、支付、会员、MQ 消费幂等）的可验证性
- 新增/修改业务前，确认本地能跑通现有测试套件

### Git 工作流

- 分支策略与提交约定按团队/各商场项目惯例执行（待补充明确规则）
- 建议：变更需走 JoySpec 流程（`changes/` 提案 → 审批 → 实施 → `archive/`），并与 PR 关联

## 领域上下文

- **B 端 vs C 端用户体系**：MP 后台与 C 端 API 使用**不同**的用户认证与权限体系，跨端调用需注意身份转换
- **多商场定制**：每个商场拥有独立的 Controller / Service / 契约目录，命名以**项目缩写**区分（如 `BFC`、`CDDYC`、`XingHe`、`Taikoo`、`BJGM`、`Bandao`、`HJ`、`GH`、`Henglong`、`XTD`、`BAHQ` 等）
- **核心业务域**：会员运营（积分/等级/权益）、活动管理（促销/优惠券/抽奖）、积分系统（小票积分/兑换）、停车服务、定制模板、站内消息/推送、广告管理、社区/物业
- **接口风格**: 路径与方法名采用 PascalCase（与既有 C 端协议保持一致），区别于一般 RESTful 风格
- **MQ 业务**：内部消息消费走 ServiceAPI，需保障幂等；详见 `md/MQ消息服务优化说明.md`、`md/MQ业务使用报告.md`

## 重要约束

- **新增代码必须遵循**《API 接口开发规范》（见 `md/API接口开发规范.md`）：模块归属、命名、包路径、权限注解、注释、Service 方法前缀
- **多商场目录隔离**：DTO / Request / Response 必须放入对应商场子目录，禁止把定制类堆到根包
- **B 端与 C 端隔离**：后台 (mp/mpcore/mpcontract) 与 C 端 (host-api/core/contract) 不可混用；ServiceAPI 走 host-service
- **属性英文名一旦确定不可随意修改**（定制模板）：会破坏 C 端取值，必须与 C 端开发同步调整
- **多环境配置**：dev / test / simulation / product 共四套环境，配置位于 `src/main/prop/*.properties`、`src/main/resources/log4j2-*.xml`
- **变更管控**：新功能 / 破坏性更改 / 架构调整必须走 JoySpec 提案流程（见 `.joyspec/AGENTS.md`），不在提案获批前进入实现阶段

## 外部依赖

- **猫酷内部 BOM**：`mc-basic-bom`、`mc-framework-bom`（统一依赖版本）
- **第三方 API**：通过 `mc-custom-third-core` 与 `ThirdApi` 客户端封装统一对接（如商场会员卡、第三方身份核验 `identity_check` 等）
- **C 端公网域名**：`https://m.mallcoo.cn/api/customv3/...`
- **B 端后台域名**：`https://mp-t.mallcoo.cn/...`（测试） / 对应正式域名
- **存储服务**：MySQL（业务主库，使用 Sharding-JDBC 分库分表）、MongoDB（半结构化/日志类数据）
- **消息中间件**：MQ（ServiceAPI 接收业务事件，例如开卡/绑卡 `MQOpenOrBindingMallCard`）
- **第三方组件**：iText（PDF）、Google ZXing（二维码）、EasyExcel（Excel 导入导出）