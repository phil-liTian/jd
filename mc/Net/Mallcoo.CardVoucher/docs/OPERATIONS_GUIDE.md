# OPERATIONS_GUIDE — 运行假设与待验证清单

## 文档定位

覆盖本地启动、环境配置、服务存活与通用验证套路；不覆盖业务规则、业务状态机、业务接口语义（见各领域知识库）。路由由根 `AGENTS.md` 承担。

## 验证结论摘要

| 验证项 | 命令/动作 | 结果 | 证据 | 结论 |
|---|---|---|---|---|
| build（最小） | `dotnet build source\Mc.CardVoucher.Shared\Mc.CardVoucher.Enum\Mc.CardVoucher.Enum.csproj` | 成功 | 0 错误 / 4 个 CS1591 XML 注释警告 / 约 37s / SDK 6.0.201 | 最小编译验证可用 |
| start/health/请求 | 未执行 | — | — | 全部为静态推断，低置信度 |

## 站点/进程启动矩阵（静态推断，端口由 Apollo 下发）

| 站点 | 项目 | 启动命令 | 硬依赖（test 默认） | 置信度 |
|------|------|---------|--------------------|--------|
| couponmc | `source/Mc.Coupon.API/Mc.Coupon.API.HostWeb/` | `dotnet run --project source/Mc.Coupon.API/Mc.Coupon.API.HostWeb` | Apollo（AppId=mc.coupon.config，MetaServer http://apollometa.service-t.mallcoo.cn/）、MongoDB、Redis、ES、Kafka tracing | 低（命令正确，依赖连通性未验证） |
| coupon.mp | `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/` | `dotnet run --project source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite` | Apollo、MongoDB、MySQL | 低 |
| ts-couponmc | `source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.HostWeb/` | `dotnet run --project source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.HostWeb` | Apollo、MongoDB、Doris、ES | 低 |
| ts-mpsend | `source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.MpSend.HostWeb/` | `dotnet run --project source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.MpSend.HostWeb` | Apollo、MongoDB | 低 |
| C端 api | `source/Mc.CardVoucher.ClientApp/Mc.CardVoucher.ClientApp.WebSite/` | `dotnet run --project source/Mc.CardVoucher.ClientApp/Mc.CardVoucher.ClientApp.WebSite` | Apollo、MongoDB | 低 |
| 导出服务 | `source/Mc.CardVoucher.MP/Mc.CardVoucher.Export.HostWeb/` | `dotnet run --project source/Mc.CardVoucher.MP/Mc.CardVoucher.Export.HostWeb` | Apollo、MongoDB、ES/Doris | 低 |

遗留（不启动）：`Mc.CardVoucher.Service/`、`*.HostWins/`（.NET 4.5）已废弃。

## 本地启动前检查

- SDK：安装 .NET 6（已确认本机有 6.0.201 与 9.0.314）
- 配置：各 HostWeb 的 `appsettings.json` 为 test 环境默认值（内含 test MongoDB/Redis 连接串与 Apollo FAT MetaServer）；本地调试用 `appsettings.Development.json`
- Apollo：Env=FAT（test）；端口与生产连接串运行时下发，仓库内没有
- 依赖中间件（test）：MongoDB（stand-t.mongo:29003/29004）、Redis、Elasticsearch（独立卡券集群）、Doris、MySQL、RabbitMQ、Kafka（tracing）

## 存活验证

待验证。候选方式：启动后看控制台日志的 Apollo 拉取成功记录与监听端口输出；HTTP 服务可 curl 首页/健康端点（具体路径待运行确认）。

## 常见启动失败信号

| 现象 | 优先怀疑 | 验证方式 | 证据来源 |
|------|---------|---------|---------|
| Apollo 拉取失败 | 本机无法访问 test MetaServer（内网域名） | ping/nslookup apollometa.service-t.mallcoo.cn | appsettings.json（低置信） |
| MongoDB 连接失败 | test 集群仅内网可达 | telnet master-t.stand.mongo 29003 | appsettings.json（低置信） |

## 通用改动验证套路

- 改动验证靠 test 环境（用户确认）：本地编译通过后按团队既有流程发布到 test，观察各服务日志
- 编译验证：`dotnet build source\<solution 名>.sln`

## 未确认项

- 各服务实际监听端口（Apollo 下发，待运行确认）
- 日志文件路径与日志级别入口
- 首页/健康检查端点
- test 环境发布流程（部署系统编码如 Couponmc_Service 已在 appsettings 出现，流程本身待补充）

<!-- 生成于 2026-09-15 doc-init；验证状态：仅最小构建已实测，其余待运行验证 -->
