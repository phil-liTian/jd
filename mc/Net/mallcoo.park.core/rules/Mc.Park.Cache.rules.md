# Mc.Park.Cache Rules

## 项目概述
缓存管理项目，提供停车系统的各类缓存实现，包括用户令牌、折扣信息、支付数据等缓存功能

## 依赖项目
- Mc.Park.CacheEntity
- Mc.Park.Entity
- Mc.Park.Enum

## 主要功能模块
1. 缓存基础
   - [CacheBase](file:///Mc.Park.Cache/CacheBase.cs) - 缓存基类实现
   - [DiscountCacheBase](file:///Mc.Park.Cache/DiscountCacheBase.cs) - 折扣缓存基类

2. 业务缓存
   - [ParkLoginTokenCache](file:///Mc.Park.Cache/ParkLoginTokenCache.cs) - 停车登录令牌缓存
   - [ParkDiscountCache](file:///Mc.Park.Cache/ParkDiscountCache.cs) - 停车折扣缓存
   - [ParkPayCache](file:///Mc.Park.Cache/ParkPayCache.cs) - 停车支付缓存
   - [QualificationDiscountCache](file:///Mc.Park.Cache/QualificationDiscountCache.cs) - 资格折扣缓存

## 核心类
- [CacheBase](file:///Mc.Park.Cache/CacheBase.cs) - 所有缓存的基类
- [ParkLoginTokenCache](file:///Mc.Park.Cache/ParkLoginTokenCache.cs) - 管理用户登录令牌缓存
- [ParkDiscountCache](file:///Mc.Park.Cache/ParkDiscountCache.cs) - 管理折扣相关缓存数据
- [ParkPayCache](file:///Mc.Park.Cache/ParkPayCache.cs) - 管理支付相关缓存数据

## 使用场景
- 提高系统性能，减少数据库访问
- 存储高频访问数据，如用户令牌、折扣规则等
- 实现分布式缓存策略