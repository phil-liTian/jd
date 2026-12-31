# Mc.DiscountCore.Repository Rules

## 项目概述
折扣核心模块的数据访问层，提供折扣相关数据的仓储实现

## 依赖项目
- Mc.DiscountCore.BaseRepository
- Mc.Park.Entity
- Mc.Park.Enum

## 主要功能模块
1. 折扣数据管理
   - 折扣规则设置仓储（DiscountRuleSettingRepo）
   - 折扣设置仓储（DiscountSettingRepo）
   - 折扣权益仓储（DiscountMallRightsRepo）

2. 资格认证相关
   - 资格折扣仓储（Qualification/目录下实现）
   - 自增序列仓储（AutoIncrementedRepo）

## 核心类
- [DiscountRuleSettingRepo](file:///Mc.DiscountCore.Repository/DiscountRuleSettingRepo.cs) - 折扣规则设置数据访问
- [DiscountSettingRepo](file:///Mc.DiscountCore.Repository/DiscountSettingRepo.cs) - 折扣设置数据访问
- [DiscountMallRightsRepo](file:///Mc.DiscountCore.Repository/DiscountMallRightsRepo.cs) - 折扣权益数据访问
- [AutoIncrementedRepo](file:///Mc.DiscountCore.Repository/AutoIncrementedRepo.cs) - 自增序列管理

## 项目结构
- Qualification/ - 资格折扣相关仓储实现
- 各类折扣相关仓储类文件