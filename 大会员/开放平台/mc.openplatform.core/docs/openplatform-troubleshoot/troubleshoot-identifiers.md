# 排障数据源（默认全部关闭）

四类标准日志的接口地址由平台统一提供，这里不写 URL。下表「已对上的线索」来自当前代码，可以拿去和研发核对。`bizName`、`systemId`、`appName`、操作日志业务 ID、集合名都还不能当正式标识填进已启用配置。对不上就保持关闭。

| 数据源 | 已对上的线索 | 还不能填 |
|---|---|---|
| 业务日志 | Kafka 连接名 `OpenPlateformKafka`，topic `OpenApiLog`。MP 后台接口日志查 ES，索引 `openapilog` + `yyyyMM`（例 `openapilog202612`），type `openapilog`。Mongo 库名 `OpenPlatform_Ext`。ClientApp 请求日志配置键 `MongoDB_MP_OpenPlatform_Log`。鉴权失败日志配置键 `MongoDB_MP_OpenPlatform_Ext`。 | `bizName`、助手要求的索引模式正式值。集合名代码未写死。topic `OpenPlatformLog` 没有调用方，不要配。 |
| 链路追踪 | 入口 `openapi10.mallcoo.cn`，项目 `Mc.OpenPlatform.ClientApp.WebApi`，过滤器 `OpenAuthCheck`。鉴权 RPC 到 Service 的 `CheckOpenAuth` / `CheckAPIAuthority`。 | 各系统的 `systemId` 和职责名称。 |
| 集中式日志 | 鉴权异常的 NLog 记录器名是 `OpenAuthCheck`。 | `appName`。记录器名不是应用名。 |
| 操作日志 | 会改变鉴权结果的配置：应用及状态、是否永久、开始结束时间、公钥及是否临时、公钥绑定的 AppID、接口配置、角色与接口权限、开发者状态、商场列表。 | 操作日志业务 ID。 |
| 专有插件 | 本期不做。标准日志的标识对齐之后，如果仍查不到调用日志，再单独提 HTTP 插件。 |  |
| 向量数据 | 本期不录入。助手只能从清单里选接口和表，集合名未写死，不猜测表名。已知方法只有鉴权入口 `CheckOpenAuth`、`CheckAPIAuthority`。 | 接口路径清单、数据表名、各自用来查什么。 |

## 后缀里已写的排查顺序

数据源打开之后按这个顺序，不必再改后缀：先用返回码和知识下结论；有 AppID 或公钥、路径、时间再查业务日志；怀疑配置被改过再查操作日志；偶发或整链没有调用日志再查链路和集中式日志。

## 和研发核对时要问清的四件事

1. 业务日志的 `bizName` 填什么，索引模式是不是 `openapilog*` 或 `openapilog{yyyyMM}`。
2. ClientApp.WebApi 和 Service 鉴权各自的 `systemId`。
3. 集中式日志的 `appName` 是发布名还是别的名字。
4. 应用、公钥、接口权限、开发者状态对应的操作日志业务 ID。
