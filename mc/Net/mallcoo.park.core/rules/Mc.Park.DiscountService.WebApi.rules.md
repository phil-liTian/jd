# Mc.Park.DiscountService.WebApi Rules

## 项目概述
折扣服务Web API项目，提供折扣服务的HTTP接口，处理折扣计算与权益相关请求

## 依赖项目
- Mc.Park.Discount.Service
- Mc.Park.DiscountService.HostCore
- Mc.Park.Service.ContractModel

## 主要功能模块
1. API接口
   - Controllers/ - 折扣服务API控制器
   - Config/ - 应用配置
   - Extensions/ - 服务扩展

2. 请求处理
   - Filter/ - 请求过滤与授权
   - Util/ - 工具类

3. 服务实现
   - DiscountCore/ - 折扣核心功能
   - StandardService/ - 标准服务实现
   - ThirdService/ - 第三方服务集成

## 核心类
- [Program.cs](file:///Mc.Park.DiscountService.WebApi/Program.cs) - 应用入口与服务配置
- Controllers目录下的折扣服务API控制器
- DiscountCore目录下的折扣核心实现

## 配置文件
- appsettings.json - 基础配置
- appsettings.Development.json - 开发环境配置
- appsettings.test.json - 测试环境配置
- appsettings.product.json - 生产环境配置
- NLog.config - 日志配置