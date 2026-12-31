# Mc.Mall.GeneralEntity 项目规则

## 项目概述
通用实体层项目，定义系统中的通用实体模型。

## 项目类型
- **框架**: .NET Standard 2.1 类库
- **层级**: 实体层（通用）

## 核心职责
- 定义通用实体类
- 定义数据模型
- 提供基础实体抽象

## 技术栈
- MongoDB.Bson: MongoDB Bson支持
- Repository.IEntity: Repository实体接口

## 项目依赖
```
Mc.Mall.Enum
```

## 核心实体类
- Mall: 商场实体
- MallConfig: 商场配置实体
- MallCard: 商场卡实体
- MemberCardConfig: 会员卡配置实体
- User: 用户实体
- UserToken: 用户令牌实体
- UserSNSInfo: 用户社交信息实体
- ProjectConfig: 项目配置实体
- Shop: 商店实体
- MallFloorPlan: 商场平面图实体
- MallFloorPlanBak: 商场平面图备份实体
- Holiday: 节假日实体
- ProductModule: 产品模块实体
- ProductPackage: 产品包实体
- GroupMall: 集团商场实体
- VCodeInfo: 验证码信息实体
- VCodeImage: 验证码图片实体
- AppSetting: 应用设置实体

## 目录结构
- CMSUser/: CMS用户实体
- Common/: 公共实体
- Pay/: 支付实体
- WeiXin/: 微信实体

## 开发规范
1. 实体类命名使用名词单数形式
2. 实体属性使用PascalCase命名
3. 所有实体应继承基础实体接口
4. 实体属性必须有注释说明
5. 实体类使用Bson特性进行MongoDB映射
6. 避免在实体中包含业务逻辑
7. 只定义属性和构造函数
8. 实体应保持简单和不可变性
9. 使用枚举类型代替魔法数字