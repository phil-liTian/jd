<!--
 * @Author: phil
 * @Date: 2026-08-25 20:41:29
-->
# 环境变量映射清单（CM_DOMAIN）

来源接口：`https://midendpub.mallcoo.cn/api/kubeenvvar?customerId=57&pageSize=1000`
数据采集时间：2026-08-25
客户：demo（customerId=57）

## CM_DOMAIN（19 条）—— 域名

| 变量名 | 常量值 | 描述 |
|---|---|---|
| `CM_DOMAIN_ALARM` | `monitor-alarm-base.mallcoo.net` | 告警中心 |
| `CM_DOMAIN_APOLLO` | `apollo-base.mallcoo.net` | Apollo 管理后台 |
| `CM_DOMAIN_BIOPENAPI` | `biopenapi-service-base.mallcoo.net` | BI 报表数据输出 / CDH 业务回调 |
| `CM_DOMAIN_BMP` | `bmp-base.mallcoo.net` | bi 后台 |
| `CM_DOMAIN_CALLBACK_OPENAPI` | `openapi20-base.mallcoo.net` | openapi20 回调 |
| `CM_DOMAIN_DOLPHIN` | `dolphinscheduler-base.mallcoo.net` | Dolphin 调度后台 |
| `CM_DOMAIN_DORIS` | `doris-manager-base.mallcoo.net` | Doris 管理后台 |
| `CM_DOMAIN_ELASTALERT` | `monitor-elastalert-base.mallcoo.net` | ElastAlert 告警 |
| `CM_DOMAIN_IMAGE` | `i1-base.mallcoo.net` | 图片站点 |
| `CM_DOMAIN_M` | `m-base.mallcoo.net` | 小程序域名 |
| `CM_DOMAIN_MP` | `mp-base.mallcoo.net` | 管理后台入口 |
| `CM_DOMAIN_OPENAPI` | `openapi-base.mallcoo.net` | 开放平台 |
| `CM_DOMAIN_OSS` | `oss-base.mallcoo.net` | 导出文件下载域名 |
| `CM_DOMAIN_RES` | `mpres-base.mallcoo.net` | 静态资源站点 |
| `CM_DOMAIN_TELEPATHY` | `telepathy-base.mallcoo.net` | kafka connect 接口 |
| `CM_DOMAIN_TRACING` | `tracing-base.mallcoo.net` | tracing 控制台 |
| `CM_DOMAIN_TSP` | `monitor-tsp-base.mallcoo.net` | 任务调度管理后台 |
| `CM_DOMAIN_UPLOAD` | `upload3-base.mallcoo.net` | 文件上传接口 |
| `CM_DOMAIN_VIDEO` | `v1-base.mallcoo.net` | 视频站点 |

## 替换注意事项

1. **环境差异**：当前值为 **base 环境**（customerId=57），与 test 环境（customerId=37，域名 `-midend-t.mallcoo.net`）和生产环境不同，替换时需按目标环境取对应 `customerId` 的配置
2. **description 全空**：本批接口返回的 `description` 字段全部为空，表中描述为根据命名规律推断，替换前建议与 Owner 确认
3. **CM_DOMAIN_BMP**：base 环境新增（test 环境无），对应 bi 后台；test 环境原为 `CM_DOMAIN_BIMP`，命名有差异，替换时注意区分
4. **CM_DOMAIN_DOLPHIN / DORIS / ELASTALERT**：base 环境新增的内部服务域名，test 环境无对应项
5. **CM_DOMAIN_HUIAPI / TUANAPI / CATCOUPONMP / COUPONMP / INCENTIVEMP / PAYMP / SHOPPINGMP / TRANSFERMP / TUANMP / USERMP / VIPMP / LITEAPPMP / INVITEMP**：test 环境细分的子后台域名，base 环境未提供，可能合并到 `CM_DOMAIN_MP` 或单独管理，替换前需确认
