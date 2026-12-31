# Mc.Mall.ClientApp.ActivityEntity 项目规则

## 项目概述
Mc.Mall.ClientApp.ActivityEntity 是促销活动的实体层项目，负责定义和管理促销活动相关的数据实体类。

## 项目职责
- 定义促销活动领域模型和实体类
- 继承和扩展基础的SPEntity实体
- 提供促销签到（PromotionSign）等核心实体

## 技术规范
- 框架：.NET 6.0
- 依赖：Mc.Mall.SPEntity (v2.3.2-release)
- 使用隐式引用启用（ImplicitUsings）

## 开发规则

### 1. 实体定义规则
- 所有实体类应继承自 Mc.Mall.Entity 的基础实体类
- 使用MongoDB相关的实体基类，如 PromotionSign
- 保持实体类的轻量级，不包含业务逻辑

### 2. 命名规范
- 实体类使用 PascalCase 命名
- 遵循领域驱动设计（DDD）原则命名实体
- 实体类名应清晰表达其代表的业务对象

### 3. 依赖管理
- 仅依赖基础的实体框架包
- 不引用其他业务层项目
- 避免循环依赖

### 4. 代码规范
- 使用 .NET 6.0 的特性
- 启用隐式引用
- 保持代码简洁，专注于数据结构定义

## 重要提示
- 本项目不包含任何业务逻辑实现
- 实体类仅用于数据传输和持久化
- 修改实体类时需考虑对Repository和Service层的影响