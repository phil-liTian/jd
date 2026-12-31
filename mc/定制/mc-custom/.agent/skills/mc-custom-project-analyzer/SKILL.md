---
name: mc-custom-project-analyzer
description: "Understand and navigate the mc-customJava project structure, modules, and development guidelines. Use when Claude needs to understand project architecture, locate specific functionality, add new features following project conventions, create new files following directory organization patterns, or work with project-specific modules like mc-custom-core, mc-custom-host-mp, mc-custom-host-api, mc-custom-contract, etc."
---

# MC-Custom Project Analyzer

This skill provides comprehensive knowledge about the mc-customJava商场定制化服务系统 project structure and development conventions.

## Quick Reference

**Project Type**: Maven多模块项目 (Java 11, Spring Boot 2.6.6)
**Entry Points**:

- B端/M后台: `mc-custom-host-mp` (66个定制Controller)
- C端/对外API: `mc-custom-host-api`

**Key Modules**:

- **C端API接口层**: `mc-custom-host-api` (入口), `mc-custom-core` (业务), `mc-custom-contract` (契约)
- **B端后台管理接口层**: `mc-custom-host-mp` (入口), `mc-custom-mpcore` (业务), `mc-custom-mpcontract` (契约)
- **公共服务层**: `mc-custom-common` (工具类、枚举、AOP), `mc-custom-pojo` (实体类: mysql, mongo)
- **定时任务服务层**: `mc-custom-host-service`, `mc-custom-host-task`, `mc-custom-taskcore`

## Module Organization

```
source/
├── mc-custom-host-api/      # C端API接口
├── mc-custom-core/          # C端API接口核心业务
├── mc-custom-contract/      # C端API接口契约层 (dto/request/response按项目分目录)
├── mc-custom-host-mp/       # B端后台管理页面接口 (66个Controller，按商场定制)
├── mc-custom-mpcore/        # B端后台管理页核心业务
├── mc-custom-mpcontract/    # B端后台管理页面接口契约层 (dto/request/response按项目分目录)
├── mc-custom-common/        # 公共工具、枚举、注解、AOP
├── mc-custom-pojo/          # 数据对象 数据库/mongo
├── mc-custom-task/          # 定时任务服务
├── mc-custom-host-service/  # 服务端服务
├── mc-custom-host-task/     # 定时任务服务
└── mc-custom-taskcore/      # 定时任务核心逻辑
```

## Development Guidelines

### File Creation Conventions

**When creating new files, follow these patterns:**

1. **DTO/Request/Response**: Organize by project/mall name in contract layers
   - **C端**: `mc-custom-contract/` (dto/request/response/{project-name}/)
   - **B端**: `mc-custom-mpcontract/` (dto/request/response/{project-name}/)

   Examples: bjgm, cddyc, xinghe, community, etc.

2. **Controller**: Split by interface type
   - **B端/M后台**: `mc-custom-host-mp` (按商场命名: XingHeController, TaikooMpController)
   - **C端/API**: `mc-custom-host-api`

3. **Service**: Distinguish between core and mpcore
   - **C端接口业务**: `mc-custom-core`
   - **B端后台管理页面业务**: `mc-custom-mpcore`

4. **Utilities**: Place in `mc-custom-common/utils/`
5. **Enums**: Unified in `mc-custom-common/enums/`

### Directory Organization Principles

- Organize by functional modules, not technical layers
- Same project code stays in corresponding directory
- Common code in common/core modules
- Customized code by project name

## Architecture Patterns

**Layer Structure**: Controller → Service → Repository

- Each商场 has independent Controller for customization
- Template-based page configuration system
- Annotation-based permission management

**User Systems**:

- B端: Mall administrators and merchants
- C端: Consumers (different auth system)

## Business Domains

Main areas: 会员运营, 活动管理, 积分系统, 停车服务, 定制模板, 消息服务, 广告管理, 社区服务

## Environment Configuration

Multi-environment support: dev, test, simulation, product

- Main config: `source/pom.xml`
- Env configs: `src/main/prop/*.properties`
- Logs: `src/main/resources/log4j2-*.xml`

## Key Technologies

- MyBatis-Plus 3.4.2, Sharding-JDBC 4.1.1
- Lombok 1.18.22, Hutool 5.6.3, MapStruct 1.4.2
- Swagger 2.10.5
- EasyExcel 2.2.8, iText 5.5.13.2, Google ZXing 3.4.1

## References

For detailed information on specific modules, see:

- [Module Details](references/module-details.md) - Complete module descriptions and responsibilities
- [Technical Stack](references/tech-stack.md) - Full technology stack and dependency versions
- [Business Domains](references/business-domains.md) - Detailed business domain analysis
- [Development Standards](references/development-standards.md) - Complete coding conventions and best practices
