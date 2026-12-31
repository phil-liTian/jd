# Mc.Park.DiscountService.HostCore Rules

## 项目概述
折扣服务宿主核心项目，提供折扣服务的宿主环境与基础配置

## 主要功能模块
1. 服务配置
   - Config/ - 配置文件与设置
   - Controllers/ - API控制器
   - Filter/ - 请求过滤与拦截

2. 服务实现
   - DiscountCore/ - 折扣核心功能
   - StandardService/ - 标准服务实现
   - ThirdService/ - 第三方服务集成

3. 工具与辅助功能
   - Exceptions/ - 异常处理
   - Util/ - 工具类

## 核心组件
- Controllers目录下的API控制器
- DiscountCore目录下的折扣核心实现
- StandardService目录下的标准服务实现

## 使用场景
- 作为折扣服务的宿主环境
- 提供折扣服务的API端点
- 处理折扣计算与权益管理请求