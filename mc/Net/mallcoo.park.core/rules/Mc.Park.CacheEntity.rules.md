# Mc.Park.CacheEntity Rules

## 项目概述
缓存实体项目，定义停车系统中各类缓存数据的实体模型，统一缓存数据结构

## 主要功能模块
1. 缓存实体定义
   - [ICacheKey](file:///Mc.Park.CacheEntity/ICacheKey.cs) - 缓存键接口
   - 各类缓存实体类（如ParkLoginToken_CE、ParkDiscount_CE等）

## 核心类
- [ICacheKey](file:///Mc.Park.CacheEntity/ICacheKey.cs) - 缓存键接口定义
- [ParkLoginToken_CE](file:///Mc.Park.CacheEntity/ParkLoginToken_CE.cs) - 停车登录令牌缓存实体
- [ParkDiscount_CE](file:///Mc.Park.CacheEntity/ParkDiscount_CE.cs) - 停车折扣缓存实体
- [ParkPayCache_CE](file:///Mc.Park.CacheEntity/ParkPayCache_CE.cs) - 停车支付缓存实体
- [Util](file:///Mc.Park.CacheEntity/Util.cs) - 缓存工具类

## 项目结构
- 各类缓存实体类文件（*_CE.cs）
- 缓存键接口与工具类

## 使用场景
- 作为缓存数据的载体，定义缓存数据结构
- 确保缓存数据在各模块间的一致性
- 提供缓存键生成与管理的标准接口