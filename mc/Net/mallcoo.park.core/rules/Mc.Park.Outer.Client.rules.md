# Mc.Park.Outer.Client Rules

## 项目概述
外部系统客户端项目，提供与外部服务（如BI系统、商城服务等）交互的客户端功能

## 主要功能模块
1. 外部服务通信
   - BI/ - BI系统相关客户端
   - MallServiceTwo/ - 商城服务V2客户端
   - [StandardThirdModel](file:///Mc.Park.Outer.Client/StandardThirdModel.cs) - 标准第三方模型

## 核心类
- [StandardThirdModel](file:///Mc.Park.Outer.Client/StandardThirdModel.cs) - 第三方服务数据模型
- BI目录下的BI系统交互类
- MallServiceTwo目录下的商城服务交互类

## 使用场景
- 与外部BI系统进行数据交互
- 对接商城服务V2接口
- 处理外部系统集成相关业务