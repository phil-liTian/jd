# 开放平台各服务代码分支约定

> 记录时间：2026-08-05

各开放平台相关服务在不同部署环境对应的代码分支约定如下。

| 服务 / 域名 | 对应项目 | 测试环境分支 | 生产环境分支 |
|-------------|----------|--------------|--------------|
| `open.mp`（管理后台） | `Mc.OpenPlatform.MP.*`（WebSite / Service / Repository / TaskService 等） | `master` | `master` |
| `open.service.mallcoo.cn` | `Mc.Openplatform.Service.WebApi` | `develop` | `master` |
| `openapi10.mallcoo.cn` | `Mc.OpenPlatform.ClientApp.*`（WebApi / WebSite / Service 等） | `develop` | `master` |

## 注意事项

- **`open.mp` 的测试环境与生产环境均使用 `master` 分支**，与其他服务不同（其他服务测试用 `develop`、生产用 `master`）。
- 部署 / 合并 / 切分支时需特别注意此差异，避免将 open.mp 的测试改动误带到生产，或误将其他服务的 `develop` 分支约定套用到 open.mp。
- 配置中心地址（`config.service.mallcoo.cn`）：**已于 2026-08-05 从所有项目中去除依赖**，改为统一从本地 `appsettings.*.json` 读取配置，不再调用 `Mc.Config.Service.Client` 配置中心。上述地址仅作历史记录参考：
  - 测试 / 预发：`http://config.service-t.mallcoo.cn/`（部分项目测试分支为 `develop`）
  - 生产：`http://config.service.mallcoo.cn/`
