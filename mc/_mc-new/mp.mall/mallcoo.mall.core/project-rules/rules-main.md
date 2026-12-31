# Mallcoo Mall Core 项目规则导航

## 项目概述
Mallcoo Mall Core是一个基于.NET 6.0的商场管理系统，采用分层架构设计，包含Web应用、后台作业、业务逻辑、数据访问等多个模块。

## 项目架构

### 表现层
- [Mc.Mall.MP.WebSite](Mc.Mall.MP.WebSite.md) - 商场管理后台Web站点，提供微信公众号接口和后台管理界面

### 应用层
- [DayuechengShopJob](DayuechengShopJob.md) - 大悦城商店数据导出作业，处理Excel导出任务
- [Mc.Mall.MP.Job](Mc.Mall.MP.Job.md) - 后台作业服务，处理二维码生成、PDF转换等定时任务
- [Mallcoo.Mall.Task.MP](Mallcoo.Mall.Task.MP.md) - 任务处理项目，处理后台定时任务和作业
- [Mallcoo.Mall.Job.Service](Mallcoo.Mall.Job.Service.md) - 作业服务项目，为后台作业提供共享服务支持

### 业务逻辑层
- [Mc.Mall.MP.Business](Mc.Mall.MP.Business.md) - 业务逻辑层，处理所有业务逻辑和规则
- [Mc.BI.Library](Mc.BI.Library.md) - 业务智能库，提供BI数据聚合和统计分析

### 数据访问层
- [Mc.Mall.MP.Repository](Mc.Mall.MP.Repository.md) - 数据访问层，负责所有数据库操作和外部服务调用
- [Mc.Mall.SharedRepository](Mc.Mall.SharedRepository.md) - 共享数据访问层，提供跨项目共享的Repository实现
- [Mallcoo.Mall.Repository](Mallcoo.Mall.Repository.md) - Repository数据访问层，为系统提供数据访问支持
- [Mallcoo.Mall.BaseRepository](Mallcoo.Mall.BaseRepository.md) - 基础Repository层，提供MongoDB数据访问的基础实现

### 缓存层
- [Mc.Mall.Cache](Mc.Mall.Cache.md) - 缓存层，提供系统的缓存管理和缓存数据访问

### 实体层
- [Mc.Mall.GeneralEntity](Mc.Mall.GeneralEntity.md) - 通用实体层，定义系统中的通用实体模型
- [Mc.Mall.SPEntity](Mc.Mall.SPEntity.md) - 存储过程实体层，定义系统中特定的数据模型和实体

### 视图模型层
- [Mc.Mall.ViewModel](Mc.Mall.ViewModel.md) - 视图模型层，定义系统中使用的视图模型和数据传输对象

### 枚举层
- [Mc.Mall.Enum](Mc.Mall.Enum.md) - 枚举定义层，定义系统中所有枚举类型

## 技术栈
- **框架**: .NET 6.0 / .NET Standard 2.1
- **数据库**: MongoDB
- **缓存**: Redis (Raven.CacheClient)
- **Web框架**: ASP.NET Core MVC
- **后台服务**: Worker Service
- **序列化**: MessagePack
- **文档生成**: iText7, PdfSharpCore
- **浏览器自动化**: PuppeteerSharp

## 项目依赖关系图
```
Mc.Mall.MP.WebSite (Web应用)
    └── Mc.Mall.MP.Business (业务层)
        ├── Mc.Mall.MP.Repository (数据访问)
        │   ├── Mc.Mall.Cache (缓存层)
        │   └── Mc.Mall.SPEntity (实体)
        ├── Mc.Mall.SharedRepository (共享数据访问)
        ├── Mc.Mall.GeneralEntity (通用实体)
        └── Mc.Mall.ViewModel (视图模型)
            └── Mc.Mall.SPEntity

DayuechengShopJob (后台作业)
    ├── Mc.Mall.MP.Repository (数据访问)
    └── Mc.Mall.SPEntity (实体)

Mc.Mall.MP.Job (后台作业)
    └── Mallcoo.Mall.Job.Service (作业服务)
        └── Mallcoo.Mall.Repository (数据访问)
            └── Mallcoo.Mall.BaseRepository (基础数据访问)

Mallcoo.Mall.Task.MP (任务处理)
    └── 无依赖

Mc.BI.Library (业务智能)
    ├── Mc.Mall.Cache (缓存层)
    └── Mc.Mall.MP.Repository (数据访问)
```

## 开发规范总览

### 命名规范
1. **Repository类**: 以Repo结尾
2. **Business类**: 以Business结尾
3. **Cache类**: 以Cache结尾
4. **ViewModel**: 以ViewModel结尾
5. **Request**: 以Request结尾
6. **Response**: 以Response结尾
7. **DTO**: 以DTO结尾

### 层级职责
1. **表现层**: 处理HTTP请求，返回响应，不包含业务逻辑
2. **业务层**: 处理业务逻辑，数据验证，流程编排
3. **数据访问层**: 数据库CRUD操作，缓存操作
4. **实体层**: 定义数据模型，不包含业务逻辑
5. **缓存层**: 缓存管理，缓存读写

### 通用规范
1. 使用依赖注入管理服务生命周期
2. 所有数据库操作要有异常处理
3. 使用枚举代替魔法数字
4. 为公共方法和属性提供注释
5. 遵循单一职责原则
6. 保持代码简洁和可维护性
7. 合理使用缓存提高性能
8. 使用日志记录关键操作

## 快速开始
1. 选择对应的项目查看详细规则
2. 了解项目的职责和依赖关系
3. 遵循项目特定的开发规范
4. 参考架构图理解项目间的依赖

## 维护说明
- 每个项目的规则文件包含该项目的概述、技术栈、核心职责、关键组件和开发规范
- 修改项目时请遵循对应项目的开发规范
- 添加新功能时请更新对应项目的规则文件
- 保持架构文档与代码实现的一致性