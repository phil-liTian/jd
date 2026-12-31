# Mallcoo.Mall.Repository 项目规则

## 项目概述
Repository数据访问层项目，为系统提供数据访问支持。

## 项目类型
- **框架**: .NET Standard 2.1 类库
- **层级**: 数据访问层

## 核心职责
- 数据访问实现
- 继承BaseRepository
- 提供特定业务的数据访问

## 技术栈
- 无特定技术栈

## 项目依赖
```
Mallcoo.Mall.BaseRepository
```

## 开发规范
1. 所有Repository继承自BaseRepository
2. 使用基础Repository提供的通用方法
3. 实现特定业务的数据访问逻辑
4. 保持与BaseRepository的一致性
5. 遵循Repository命名规范
6. 数据访问要有异常处理
7. 合理使用索引优化查询