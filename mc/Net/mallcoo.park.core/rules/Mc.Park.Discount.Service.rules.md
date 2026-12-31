# Mc.Park.Discount.Service Rules

## 项目概述
折扣服务核心项目，提供各类停车折扣规则的实现，支持多种折扣类型与业务场景

## 依赖项目
- Mc.Park.Entity
- Mc.Park.Enum
- Mc.Park.Cache
- Mc.Park.BaseRepository
- Mc.DiscountCore.Repository

## 主要功能模块
1. 折扣服务基础
   - [BaseDiscountService](file:///Mc.Park.Discount.Service/BaseDiscountService.cs) - 折扣服务基类
   - [IDiscountService](file:///Mc.Park.Discount.Service/IDiscountService.cs) - 折扣服务接口

2. 具体折扣实现
   - 商场类折扣（WUYUE, WUSHANG, IFS等）
   - 会员类折扣（HgyMemberDiscountService, IBCMMemberDiscountService等）
   - 优惠券类折扣（BFCCouponDiscountService, HLCCouponDiscountService等）
   - 特殊场景折扣（新能源、绿色出行等）

3. 辅助功能
   - Common/ - 通用工具与辅助类
   - Util/ - 折扣计算工具
   - Qualification/ - 资格验证相关

## 核心类
- [BaseDiscountService](file:///Mc.Park.Discount.Service/BaseDiscountService.cs) - 所有折扣服务的基类
- [IDiscountService](file:///Mc.Park.Discount.Service/IDiscountService.cs) - 折扣服务标准接口
- [HgyMemberDiscountService](file:///Mc.Park.Discount.Service/HgyMemberDiscountService.cs) - 华冠会员折扣
- [IfcDiscountService](file:///Mc.Park.Discount.Service/IfcDiscountService.cs) - IFC商场折扣
- [XtdDiscountService](file:///Mc.Park.Discount.Service/XtdDiscountService.cs) - 新天地折扣

## 项目结构
- 按折扣类型划分的目录（BJGM, Cinema, HJ, WUYUE等）
- 通用功能目录（Common, Util, Qualification等）
- 基础接口与基类文件