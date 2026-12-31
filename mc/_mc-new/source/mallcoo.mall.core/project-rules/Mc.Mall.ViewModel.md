# Mc.Mall.ViewModel 项目规则

## 项目概述
视图模型层项目，定义系统中使用的视图模型和数据传输对象。

## 项目类型
- **框架**: .NET Standard 2.1 类库
- **层级**: 视图模型层

## 核心职责
- 定义视图模型
- 定义数据传输对象(DTO)
- 定义请求和响应模型

## 技术栈
- Mc.ClientUser.Enum: 用户中心枚举
- Raven.Rpc.IContractModel: RPC契约模型

## 项目依赖
```
Mc.Mall.SPEntity
```

## 核心模型类

### 活动相关
- ActivitySessionViewModel: 活动会话视图模型

### 协议相关
- AgreementConfirmViewModel: 协议确认视图模型
- CustomAgreementViewModel: 自定义协议视图模型
- GroupAgreementConfirmViewModel: 集团协议确认视图模型

### 优惠券相关
- CouponDetailViewModel: 优惠券详情视图模型

### 促销相关
- OperationViewModel: 运营视图模型

### PQR相关
- PQRTSubscribeModel: PQRT订阅模型

### 集团相关
- GroupProjectRequest: 集团项目请求
- GroupProjectResponse: 集团项目响应
- ProjectMallGroupRequest: 项目商场组请求

### 系统相关
- MaintenanceRequestModel: 运维请求模型
- MaintenanceResponseModel: 运维响应模型
- MaintenanceViewModel: 运维视图模型

### 其他
- InterfaceDataModel: 接口数据模型
- MallInit2Request: 商场初始化请求
- PrmotionSignExportModel: 促销签到导出模型
- SearchMallQAViewModel: 搜索商场问答视图模型
- ShopDataModel: 商店数据模型
- SysfuncCategoryVM: 系统功能分类视图模型
- SysFuncOptionVM: 系统功能选项视图模型
- UseSysFucntionVM: 使用系统功能视图模型
- VoucherBonusViewModel: 代金券红包视图模型

## 目录结构
- ActivityDTO/: 活动数据传输对象
- PQR/: PQR相关模型

## 开发规范
1. 视图模型命名以ViewModel结尾
2. 请求模型命名以Request结尾
3. 响应模型命名以Response结尾
4. 数据传输对象命名以DTO结尾
5. 模型属性使用PascalCase命名
6. 为模型属性提供注释说明
7. 使用数据注解进行验证
8. 保持模型的轻量级
9. 避免在视图模型中包含业务逻辑
10. 实现IValidatableObject接口进行复杂验证