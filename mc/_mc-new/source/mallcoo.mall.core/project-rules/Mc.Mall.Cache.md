# Mc.Mall.Cache 项目规则

## 项目概述
缓存层项目，提供系统的缓存管理和缓存数据访问。

## 项目类型
- **框架**: .NET Standard 2.1 类库
- **层级**: 缓存层

## 核心职责
- 缓存数据管理
- 缓存读取和写入
- 缓存失效策略
- 缓存数据封装

## 技术栈
- MsgPack.Cli: MessagePack序列化
- Raven.CacheClient: Raven缓存客户端
- Mallcoo.AspNetCore: 核心框架
- Mc.CacheEntity: 缓存实体

## 项目依赖
```
Mc.Mall.Enum
```

## 核心缓存类
- CacheBase: 缓存基类
- CacheThemeBase: 主题缓存基类
- IndexPageCache: 首页缓存
- IndexPageJsonCache: 首页JSON缓存
- MallCardSettingCache: 商场卡设置缓存
- PageThemeCache: 页面主题缓存
- PromotionCache: 促销缓存
- PromotionCacheBase: 促销缓存基类
- UserCenterSettingCache: 用户中心设置缓存

## 目录结构
- MpIndex/: 微信公众号首页缓存
- UserCenter/: 用户中心缓存

## 开发规范
1. 缓存类命名以Cache结尾
2. 所有缓存类应继承CacheBase或相关基类
3. 缓存键要有统一的命名规范
4. 设置合理的缓存过期时间
5. 缓存更新时要有失效策略
6. 使用MsgPack进行序列化提高性能
7. 缓存读写操作要有异常处理
8. 避免缓存雪崩和缓存穿透
9. 热点数据要设置合适的缓存策略
10. 缓存操作要有日志记录