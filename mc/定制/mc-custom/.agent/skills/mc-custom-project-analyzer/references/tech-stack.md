# Technical Stack

This document provides comprehensive information about the technology stack used in the mc-customJava project.

## Project Information

**项目名称**: mc-custom（商场定制化服务系统）
**项目类型**: Maven多模块项目
**Java版本**: 11
**Spring Boot版本**: 2.6.6
**构建工具**: Maven

## Core Framework

### Spring Boot
- **Version**: 2.6.6
- **Usage**: 核心应用框架，提供自动配置、依赖注入等功能

### Database Access

#### MyBatis-Plus
- **Version**: 3.4.2
- **Usage**: ORM框架，简化数据库操作，提供CRUD通用接口
- **Features**: 
  - 内置CRUD操作
  - 分页插件
  - 代码生成器
  - 多租户支持

#### Sharding-JDBC
- **Version**: 4.1.1
- **Usage**: 分库分表中间件
- **Features**:
  - 读写分离
  - 分库分表
  - 分布式事务

## Utility Libraries

### Lombok
- **Version**: 1.18.22
- **Usage**: 简化Java代码，通过注解自动生成getter/setter、构造函数等
- **Common Annotations**:
  - @Data: 自动生成getter/setter/toString/equals/hashCode
  - @Slf4j: 自动生成日志对象
  - @Builder: 构建器模式
  - @AllArgsConstructor/@NoArgsConstructor: 全参/无参构造函数

### Hutool
- **Version**: 5.6.3
- **Usage**: Java工具类库，提供丰富的工具方法
- **Common Modules**:
  - hutool-core: 核心工具类
  - hutool-crypto: 加密解密
  - hutool-json: JSON处理
  - hutool-date: 日期时间处理
  - hutool-http: HTTP客户端

### MapStruct
- **Version**: 1.4.2.Final
- **Usage**: 对象映射框架，基于注解的代码生成器
- **Features**:
  - 编译期生成映射代码
  - 类型安全
  - 高性能
  - 支持复杂映射

## Documentation

### Swagger
- **Version**: 2.10.5
- **Usage**: API文档生成和测试工具
- **Features**:
  - 自动生成API文档
  - 在线API测试
  - 接口可视化

## Other Libraries

### EasyExcel
- **Version**: 2.2.8
- **Usage**: Excel读写工具
- **Features**:
  - 轻量级，避免OOM
  - 注解驱动
  - 支持大文件处理

### iText
- **Version**: 5.5.13.2
- **Usage**: PDF生成和处理库
- **Features**:
  - PDF文档创建
  - PDF编辑
  - 表格、图片处理

### Google ZXing
- **Version**: 3.4.1
- **Usage**: 二维码/条形码生成和解析
- **Features**:
  - 支持多种码制（QR Code、Code128等）
  - 二维码生成
  - 条形码识别

## Dependency Management

### Maven BOM
项目使用Maven BOM（Bill of Materials）管理依赖版本：

#### mc-basic-bom
- **Version**: 0.7.0
- **Content**: 基础依赖版本管理

#### mc-framework-bom
- **Version**: 0.0.33
- **Content**: 框架依赖版本管理

**Usage**:
```xml
<dependencyManagement>
    <dependencies>
        <dependency>
            <groupId>com.jd.mallcoo</groupId>
            <artifactId>mc-basic-bom</artifactId>
            <version>0.7.0</version>
            <type>pom</type>
            <scope>import</scope>
        </dependency>
        <dependency>
            <groupId>com.jd.mallcoo</groupId>
            <artifactId>mc-framework-bom</artifactId>
            <version>0.0.33</version>
            <type>pom</type>
            <scope>import</scope>
        </dependency>
    </dependencies>
</dependencyManagement>
```

## Code Generation

### MapStruct配置
使用MapStruct进行对象映射，需要在接口上添加注解：

```java
@Mapper(componentModel = "spring")
public interface UserMapper {
    UserDTO toDTO(User user);
    User toEntity(UserDTO dto);
}
```

### Lombok配置
在pom.xml中添加Lombok依赖：

```xml
<dependency>
    <groupId>org.projectlombok</groupId>
    <artifactId>lombok</artifactId>
    <version>1.18.22</version>
    <scope>provided</scope>
</dependency>
```

## Configuration Files

### Main Configuration
- **Path**: `source/pom.xml`
- **Content**: Maven主配置文件，定义所有模块和依赖

### Environment Configuration
- **Path**: `src/main/prop/*.properties`
- **Content**: 多环境配置文件
- **Environments**:
  - dev: 开发环境
  - test: 测试环境
  - simulation: 仿真环境
  - product: 生产环境

### Log Configuration
- **Path**: `src/main/resources/log4j2-*.xml`
- **Content**: Log4j2日志配置文件
- **Features**:
  - 日志级别控制
  - 日志输出格式
  - 日志文件滚动策略