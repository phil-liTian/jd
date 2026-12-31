# Mc.Content.Entity 项目规则

## 项目概述
该项目是内容管理系统的核心实体层，定义了所有业务领域的数据模型和实体类。

## 职责范围
- 定义所有内容相关的数据实体
- 提供MongoDB实体映射
- 实现IAutoIncr接口支持自增ID

## 主要实体类
- **Content.cs** - 内容主实体，包含文章、广告、活动等内容的基础字段
- **Photo.cs** - 图片实体
- **PageLocation.cs** - 页面位置配置
- **Recommend.cs** - 推荐内容实体
- **ServiceModule.cs** - 服务模块实体

## 子模块
- **Ads/** - 广告相关实体
- **Article/** - 文章相关实体
- **CM/** - 内容管理相关实体
- **Sales/** - 销售相关实体
- **Survey/** - 问卷相关实体

## 技术要求
- 使用MongoDB的Bson序列化
- 继承IAutoIncr<long>接口实现自增主键
- 使用[BsonIgnoreExtraElements]特性忽略额外字段
- 使用[Serializable]特性支持序列化

## 修改规则
1. 新增实体时必须继承IAutoIncr<long>
2. 必须添加BsonId特性标注主键
3. 所有公开属性必须有XML文档注释
4. 实体命名应使用业务含义明确的名称