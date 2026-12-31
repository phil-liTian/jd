# Mc.Promotion.MP - 管理后台平台项目规则

## 项目概述
Mc.Promotion.MP是营销活动的管理后台平台，提供给商场运营人员使用，用于管理商场促销活动、活动场次、订单等功能。

## 项目结构
```
Mc.Promotion.MP/
├── Mc.Promotion.Cache/              # 缓存层
├── Mc.Promotion.MP.Business/        # 业务逻辑层
├── Mc.Promotion.MP.Repository/      # 数据访问层
├── Mc.Promotion.MP.WebSite/         # Web前端界面（ASP.NET Core MVC）
└── Mc.PromotionMPl.ViewModel/       # 视图模型
```

## 核心功能模块

### 1. 活动管理 (Controllers/ActivityController.cs)
- 活动创建、编辑、删除
- 活动场次管理
- 活动报名管理
- 活动订单管理
- 活动退款管理

### 2. 促销活动管理 (Controllers/PromotionController.cs)
- 促销活动分类管理
- 促销活动创建和编辑
- 促销活动配置
- 促销活动复制功能

### 3. 活动周期管理 (Controllers/ActivityCycleController.cs)
- 活动周期场次配置
- 周期性活动管理
- 活动周期限制规则

### 4. 优惠配置 (Controllers/PpreferentialConfigController.cs)
- 优惠券抵扣配置
- 优惠规则设置

## 开发规范

### Controller规范
- 所有Controller继承自BaseController
- 使用[CheckLogin]和[CheckPermission]特性进行权限控制
- 返回JsonResult或View
- 使用Filter/BasicAttribute进行全局异常处理

### Repository规范
- 所有Repository继承自BaseRepository或实现仓储接口
- Repository位于Mc.Promotion.MP.Repository目录下
- MPHui子目录包含特定于活动汇的仓储
- 使用RepositoryContainer进行仓储注入

### Business规范
- 业务逻辑位于Mc.Promotion.MP.Business目录
- Business类负责复杂的业务逻辑处理
- Coupon子目录包含优惠券相关业务

### 缓存规范
- 使用PromotionCache和PromotionCacheBase进行缓存操作
- 缓存键名需要统一管理

### 工具类规范
- Util目录包含通用工具类
- NpoiHelper用于Excel导入导出
- Pager用于分页处理
- PermissionList定义权限列表

## 数据模型
- 使用Mc.Mall.Entity作为实体层
- 使用Mc.PromotionMPl.ViewModel作为视图模型
- Models目录包含特定Controller的模型

## 前端视图
- Views目录存放Razor视图
- 使用@Html辅助方法生成前端元素
- 静态资源位于wwwroot目录

## 权限管理
- 使用Filter/CheckPermissionAttribute进行权限验证
- PermissionList.cs定义所有权限点
- 权限格式：模块:操作（如：Promotion:Edit）

## 注意事项
1. 所有操作需要记录日志到MallBase_OPLog表
2. 敏感数据需要进行脱敏处理（使用DesensitizationModel）
3. Excel导入使用提供的模板文件（Templet目录）
4. 活动场次支持Excel批量导入

## 技术栈
- ASP.NET Core 6.0 MVC
- MongoDB（用于部分数据存储）
- Redis（缓存）
- NPOI（Excel处理）
- NLog（日志）