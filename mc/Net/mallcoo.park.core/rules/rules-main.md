# 项目导航文档

## 概述
本文档作为Mallcoo.Park.Core项目的导航文件，汇总了所有子项目的规则文档，帮助开发者快速了解各模块功能和结构。

## 核心服务项目
- [Mallcoo.Park.ParkingSevice](Mallcoo.Park.ParkingSevice.rules.md) - 停车服务核心项目，处理停车相关定时任务与业务逻辑
- [Mc.Park.Service](Mc.Park.Service.rules.md) - 停车系统核心业务服务，实现车辆管理、费用计算等核心逻辑

## 数据访问层
- [Mc.Park.BaseRepository](Mc.Park.BaseRepository.rules.md) - 基础仓储项目，提供通用数据访问层实现
- [Mc.Park.MP.Repository](Mc.Park.MP.Repository.rules.md) - MongoDB仓储实现，处理核心业务数据
- [Mc.Park.Service.Repository](Mc.Park.Service.Repository.rules.md) - 服务层仓储实现，为业务服务提供数据访问支持
- [Mc.DiscountCore.BaseRepository](Mc.DiscountCore.BaseRepository.rules.md) - 折扣核心基础仓储
- [Mc.DiscountCore.Repository](Mc.DiscountCore.Repository.rules.md) - 折扣核心数据访问层

## 客户端与API项目
- [Mc.Park.Client](Mc.Park.Client.rules.md) - 停车系统客户端，提供API调用功能
- [Mc.Park.Service.Client](Mc.Park.Service.Client.rules.md) - 停车服务客户端
- [Mc.Park.Service.Open.Client](Mc.Park.Service.Open.Client.rules.md) - 开放平台服务客户端
- [Mc.DiscountCore.Client](Mc.DiscountCore.Client.rules.md) - 折扣核心模块客户端
- [Mc.MallcooPayOrder.Service.Client](Mc.MallcooPayOrder.Service.Client.rules.md) - 支付订单服务客户端

## Web应用项目
- [Mc.Park.ClientApp.WebApi](Mc.Park.ClientApp.WebApi.rules.md) - 客户端应用Web API
- [Mc.Park.ClientApp.WebSite](Mc.Park.ClientApp.WebSite.rules.md) - 客户端应用网站
- [Mc.Park.ClientAppV2.WebSite](Mc.Park.ClientAppV2.WebSite.rules.md) - 客户端应用V2版本网站
- [Mc.Park.MP.WebSite](Mc.Park.MP.WebSite.rules.md) - 移动端网站
- [Mc.Park.DiscountService.WebApi](Mc.Park.DiscountService.WebApi.rules.md) - 折扣服务Web API

## 契约模型项目
- [Mc.Park.Service.ContractModel](Mc.Park.Service.ContractModel.rules.md) - 停车服务契约模型
- [Mc.Park.Service.Open.ContractModel](Mc.Park.Service.Open.ContractModel.rules.md) - 开放平台服务契约模型
- [Mc.Park.DiscountService.ContractModel](Mc.Park.DiscountService.ContractModel.rules.md) - 折扣服务契约模型
- [Mc.MallcooPayOrder.Service.ContractModel](Mc.MallcooPayOrder.Service.ContractModel.rules.md) - 支付订单服务契约模型
- [Mc.Park.DiscountCore.ContractModel](Mc.Park.DiscountCore.ContractModel.rules.md) - 折扣核心契约模型

## 基础组件项目
- [Mc.Park.Entity](Mc.Park.Entity.rules.md) - 实体模型项目，定义所有业务实体
- [Mc.Park.Enum](Mc.Park.Enum.rules.md) - 枚举类型项目，定义系统枚举
- [Mc.Park.Code](Mc.Park.Code.rules.md) - 代码枚举项目，定义状态码与错误码
- [Mc.Park.Cache](Mc.Park.Cache.rules.md) - 缓存管理项目
- [Mc.Park.CacheEntity](Mc.Park.CacheEntity.rules.md) - 缓存实体项目

## 专项服务项目
- [Mc.Park.Discount.Service](Mc.Park.Discount.Service.rules.md) - 折扣服务核心项目
- [Mc.Park.OrderExportService](Mc.Park.OrderExportService.rules.md) - 订单导出服务
- [Mc.Park.Outer.Client](Mc.Park.Outer.Client.rules.md) - 外部系统客户端

## 服务宿主项目
- [Mc.Park.DiscountService.HostCore](Mc.Park.DiscountService.HostCore.rules.md) - 折扣服务宿主核心