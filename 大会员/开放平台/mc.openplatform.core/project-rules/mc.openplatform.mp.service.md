# Mc.OpenPlatform.MP.Service 项目规则

## 项目概述
小程序业务服务层，提供小程序相关的业务逻辑服务。

## 主要功能模块
- **Basic**: 基础模块服务（7个文件）
  - 基础业务服务

- **Log**: 日志模块服务（1个文件）
  - 日志服务（APILogService）

- **Shared**: 共享模块服务（1个文件）
  - 共享服务（SPService）

- **Task**: 任务模块服务（1个文件）
  - 任务服务

- **ThirdParty**: 第三方模块服务（2个文件）
  - 第三方平台服务

## 技术栈
- .NET 类库
- 服务模式

## 开发规范
1. 使用服务模式封装业务逻辑
2. 服务类按业务模块分文件夹组织
3. 服务通过依赖注入使用
4. 依赖MP.Repository项目进行数据访问

## 关键说明
- 提供小程序的业务服务
- 与MP.WebSite配合提供API接口
- 所有服务通过ServiceCollectionExtensions注册