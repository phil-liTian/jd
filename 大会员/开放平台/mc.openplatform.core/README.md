# Mc.OpenPlatform.Core

OpenPlatform开放平台.net 6版本

## 站点映射

| 域名 | 项目 |
|------|------|
| openapi10.mallcoo.cn | Mc.OpenPlatform.ClientApp.WebApi |

## 站点域名补充

| 域名 | 项目 |
|------|------|
| MP后台 | Mc.OpenPlatform.MP.WebSite |

## 变更记录

- 2026-06-02: 在 Mc.OpenPlatform.MP.WebSite 中新增文档平台功能（带实名认证体系）：
  - 新增路由 /Doc/Login、/Doc/Index、/Doc/Auth、/Doc/AuthDetail（不走原有鉴权）
  - 新增路由 /DocUserManage/Index（走原有鉴权，管理员创建文档平台账号）
  - 新增 Entity：DocUser、DocRealName（MongoDB，OpenPlatform库）
  - 新增 Repository：DocUserRepositoryAsync、DocRealNameRepositoryAsync
  - 新增 Service：DocUserService（登录、实名认证、账号管理）
  - Program.cs 增加 Session 支持（AddDistributedMemoryCache + AddSession + UseSession）
  - 前端风格：微信开放平台风格，淡蓝白色主题，独立 Layout，不依赖原有 _Layout.cshtml

- 2026-06-01: 修复全局异常过滤器(ExceptionAttribute)多项问题：
  - 增加 TaskCanceledException/OperationCanceledException 超时拦截
  - 增加 HttpRequestException 网络异常拦截，返回超时业务码
  - 增加 JsonException/FormatException/ArgumentNullException 参数异常拦截，返回参数异常码
  - 补充 ExceptionHandled=true，确保异常不穿透
  - 修复 catch 空吞异常时未设置 Result 和 ExceptionHandled 的问题
  - 新增单元测试项目 Mc.OpenPlatform.ClientApp.WebApi.Tests（14个测试用例全部通过）