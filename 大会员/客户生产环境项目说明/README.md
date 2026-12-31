# 客户生产环境项目说明 · 入口

五个客户（湖北交投、湖北联投、南充CRM、南宁产融、自贡CDP）生产环境项目清单的统一入口。

在线明细以 JoySpace 表格为准，可筛选、可分享；`客户生产环境项目说明/` 下的同名 md 是离线副本，内容一一对应。表格与 md 都含「编译类型」（取自应用接口的 `vsVersion`：Java、.NET、Vue、Ext JS、Node.js、HTML）；表格里它是最后一列（H 列），md 里排在「类型」后面。数据日期 2026-12-22（Asia/Shanghai）；Git 分支复核 2026-12-24，来源为 Midend 生产环境的 `/api/app`（`isDel=false&isK8s=true`）与生产发布记录 `/api/deployapply`。

## JoySpace 在线清单

| 客户 | customerId | 发布 code | 项目数 | 有成功生产发布 | 无成功生产发布 | 无权限或仓库不存在 | 分支待核实 | 有 Git 仓库 | 在线表格 |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| 交投 | 28 | `hbci` | 256 | 250 | 6 | 0 | 10 | 122 | https://joyspace.jd.com/sheets/fQdkZcZ955f2xmVClJcc |
| 联投 | 33 | `hubeiliantou` | 273 | 263 | 10 | 0 | 10 | 123 | https://joyspace.jd.com/sheets/K07G0BmyAf76g7Bkd5zk |
| 南充 | 62 | `nanchongcrmprod` | 79 | 64 | 15 | 0 | 1 | 43 | https://joyspace.jd.com/sheets/s2VDbb9XcEe55oc7s3no |
| 南宁 | 45 | `nanningprod` | 176 | 155 | 21 | 0 | 3 | 89 | https://joyspace.jd.com/sheets/Mc7Htyp0UOSZVkr0XNNb |
| 自贡 | 31 | `zigongcdp` | 82 | 70 | 12 | 0 | 0 | 47 | https://joyspace.jd.com/sheets/dEildFpRrn72xTIxqeJZ |
| 合计 | — | — | 866 | 802 | 64 | 0 | 24 | 424 | — |

## 离线明细文档

| 客户 | 文档 |
| --- | --- |
| 湖北交投 | [湖北交投.md](湖北交投.md) |
| 湖北联投 | [湖北联投.md](湖北联投.md) |
| 南充CRM | [南充CRM生产.md](南充CRM生产.md) |
| 南宁产融 | [南宁产融生产.md](南宁产融生产.md) |
| 自贡CDP | [自贡cdp.md](自贡cdp.md) |

五客户横向对比与口径说明见 [../五个客户生产环境项目说明.md](../五个客户生产环境项目说明.md)。

## 每份表格的结构

1. 第 1 行：标题与数据日期。
2. 第 2 行：汇总，项目总数 / 有成功生产发布 / 无成功生产发布 / 无权限或仓库不存在 / 分支待核实 / Git 仓库数。
3. 第 3 行：分支口径的注解。
4. 第 4 行：表头 `业务线 | 项目名称 | Git 地址 | 发布 tag | 对应分支 | commitId | 项目情况 | 编译类型`，其中「编译类型」在 H 列。
5. 明细区：按业务线和项目名排序，一个应用一行；一条 Git 仓库对应多个应用时会重复出现，因为各应用的最新生产发布可能不同。
6. 尾部：空一行后单列「无成功生产发布的项目」，把只有失败记录或从未发过生产的项目集中罗列，便于跟进。

2026-12-24 Git 权限全量开通后，原 357 个受限项目已全部完成核验，本次无权限或仓库不存在项目为 0。Git 地址未配置的中间件项目保留在原业务线内，在「项目情况」列标注「Git 地址未配置」。

## 分支口径

- 发布记录里的 `branch` 字段常存的是 Git tag，表中「发布 tag」照原样呈现，不当成生产分支。
- 「对应分支」分别标注：分支当前 tip 指向该发布提交；分支历史包含该提交（包含候选，可能多个）；同名发布分支已删除或超出可读历史；发布提交超出可读历史、无法确定来源分支（待核实）。Git 地址未配置时单独标注。
- `tagNames` 是应用分类标签，与发布版本无关。

取数与核验流程见 [../mallcoo-release-lookup/SKILL.md](../mallcoo-release-lookup/SKILL.md)。本文档不含 Cookie 或登录凭据。
