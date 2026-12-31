# Mc.MPUserIdentity.Portal 项目规则

## 项目概述
用户门户前端项目，提供用户登录、认证确认等前端页面和API接口。

## 核心职责
- 提供用户登录界面
- 提供认证确认页面
- 处理前端用户认证流程
- 提供前端API接口

## 主要文件结构
```
Mc.MPUserIdentity.Portal.HostWeb/
├── Areas/App/
│   ├── Controllers/
│   │   ├── AuthController.cs - 认证控制器
│   │   └── AuthCheckController.cs - 认证检查控制器
│   └── Views/ - 视图文件
├── assets/ - 静态资源
│   ├── css/ - 样式文件
│   ├── js/ - JavaScript文件
│   ├── img/ - 图片资源
│   └── plugins/ - 第三方插件
└── App_Start/
    └── RouteConfig.cs - 路由配置
```

## 开发规范
1. 前端页面使用Razor视图引擎
2. 静态资源按模块分类管理
3. 使用RequireJS进行模块化加载
4. 遵循响应式设计原则
5. API接口统一返回JSON格式

## 前端开发规范
1. JavaScript使用模块化开发
2. 样式文件使用BEM命名规范
3. 图片资源优化压缩
4. 避免在HTML中直接编写脚本
5. 使用jQuery进行DOM操作

## 安全规范
1. 所有用户输入需要验证和过滤
2. 敏感操作需要CSRF防护
3. 密码传输使用HTTPS
4. 登录状态使用Cookie/Session管理
5. 防止XSS攻击

## 性能优化
1. 静态资源CDN加速
2. 图片懒加载
3. CSS和JS压缩合并
4. 浏览器缓存控制
5. 减少HTTP请求次数

## 响应式设计
1. 支持PC端和移动端
2. 使用Bootstrap框架
3. 媒体查询断点合理设置
4. 触摸事件优化
5. 移动端字体大小适配

## 依赖关系
- 依赖 Mc.MPUserIdentity.AuthService.Client 进行认证
- 使用Bootstrap前端框架
- 使用RequireJS模块加载器
- 使用jQuery库

## 注意事项
- 前端代码要保持可维护性
- 浏览器兼容性考虑
- 用户体验优先
- 错误提示要友好
- 页面加载速度优化