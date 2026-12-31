# Tag 推送报告 — `release_20260825_base_1`

> 任务：参考 `customer57_vs_customer37_diff.md` 列出的 24 个缺失项目，在本地仓库的当前分支上打 tag `release_20260825_base_1` 并推送到远程。
> 执行日期：2026-08-25
> 工作目录：`/Users/litian.phil/mc/_base`

## 概览

| 项 | 数量 |
|----|------|
| diff 文档列出的缺失项目 | 24 |
| 本地存在 git 仓库 | 22 |
| 本地缺失（未克隆） | 2 |
| Tag 已存在且本地/远程 SHA 一致 | **22** |
| 本次新创建的 tag | 0 |
| 本次推送的 tag | 0 |
| 失败 | 0 |

**结论**：22 个本地仓库在执行前已经具备 `release_20260825_base_1` tag，且远程 `origin` 已存在相同 SHA 的 tag，无需重复创建或推送。本地与远程 tag SHA 完全一致。

## 仓库与 tag 详情

下表列出 24 个项目。仓库目录名与 diff 文档中 `projectCode` 不完全相同（已映射），见"备注"列。

| # | projectCode | 本地仓库目录 | 业务线 | 当前分支 | HEAD（短） | tag 提交时间 | 本地 SHA | 远程 SHA | 状态 |
|---|-------------|--------------|--------|----------|-----------|--------------|----------|----------|------|
| 1 | `catcoupon.a.mp` | `catcoupon.a.mp` | 猫管家发券 | `master_base` | d4a1f08 | 2026-04-07 | d4a1f08035 | d4a1f08035 | 已同步 |
| 2 | `commpage.a.mp` | `commpage.a.mp` | 前端资源 | `master_base` | 5801de8 | 2025-07-10 | 5801de8e69 | 5801de8e69 | 已同步 |
| 3 | `cougethub.a.mp` | `cougethub.a.mp` | 领券中心 | `master_base` | f899921 | 2026-06-09 | f899921c6f | f899921c6f | 已同步 |
| 4 | `custom.a.mp` | `custom.mpm` | 定制平台 | `master_base` | e7b9bc46 | 2025-10-21 | e7b9bc46c2 | e7b9bc46c2 | 已同步 |
| 5 | `diagnoseassistant.a.mp` | **本地缺失** | 前端资源 | — | — | — | — | — | 未克隆 |
| 6 | `gift.a.mp` | `gift.a.mp` | 积分换礼 | `master_base` | 831ed99 | 2026-04-11 | 831ed99678 | 831ed99678 | 已同步 |
| 7 | `giftbag.a.mp` | **本地缺失** | 大礼包 | — | — | — | — | — | 未克隆 |
| 8 | `mallcoopay.a.mp` | `mallcoopay.a.mp` | 前台站点 | `master_base` | e535e41 | 2026-08-24 | e535e41466 | e535e41466 | 已同步 |
| 9 | `mdocs.a.mp` | `mdocs.a.mp` | 文档中心 | `master_base` | 40d928b | 2025-11-04 | 40d928b30c | 40d928b30c | 已同步 |
| 10 | `mp.a.mp` | `mp.a.mp` | mp通用功能 | `master_base` | 4aa8e6d | 2026-08-06 | 4aa8e6d624 | 4aa8e6d624 | 已同步 |
| 11 | `mpv-coupon.a.mp` | `mpv-coupon.a.mp` | 中台券基准版 | `master_base` | 35eefd2 | 2026-08-25 | 35eefd2e22 | 35eefd2e22 | 已同步 |
| 12 | `msg-cdp.a.mp` | `msg-cdp.mpm` | 消息中心 | `master_base` | 9ebd382 | 2026-03-24 | 9ebd38297f | 9ebd38297f | 已同步 |
| 13 | `opapp.a.mp` | `opapp.a.mp` | opservice | `master_base` | 0962455 | 2025-12-29 | 09624557a4 | 09624557a4 | 已同步 |
| 14 | `paas-custom.a.mp` | `paas-custom.a.mp` | 定制平台 | `master_base` | ac2b0f09 | 2026-02-10 | ac2b0f09d9 | ac2b0f09d9 | 已同步 |
| 15 | `park.a.mp` | `park.a.mp` | 前台站点 | `master_base` | 992d50c | 2026-07-07 | 992d50c514 | 992d50c514 | 已同步 |
| 16 | `pay.a.mp` | `mp.pay` | 前台站点 | `master_base` | e6ca181 | 2026-08-24 | e6ca181fb0 | e6ca181fb0 | 已同步 |
| 17 | `publicpage.a.mp` | `publicpage.a.mp` | 前端资源 | `master_base` | bef489f | 2025-07-14 | bef489f270 | bef489f270 | 已同步 |
| 18 | `serviceconfig.a.mp` | `serviceconfig.a.mp` | 前台站点 | `master_base` | aa036f0 | 2025-03-06 | aa036f0a46 | aa036f0a46 | 已同步 |
| 19 | `shopping.a.mp` | `mpshoppingvue3` | 电商 | `master_base` | a3e8559 | 2026-08-24 | a3e85593e5 | a3e85593e5 | 已同步 |
| 20 | `transfer.a.mp` | `transfer.a.mp` | 付款中心 | `master_base` | 3fd3b3c | 2026-06-16 | 3fd3b3c76d | 3fd3b3c76d | 已同步 |
| 21 | `vip.a.mp` | `vip.a.mp` | 付费会员 | `master_base` | 16b4bc9 | 2026-06-08 | 16b4bc9c9c | 16b4bc9c9c | 已同步 |
| 22 | `vpay.a.mp` | `vpay.a.mp` | 前台站点 | `master_base` | 75c9881 | 2026-04-08 | 75c9881b1b | 75c9881b1b | 已同步 |
| 23 | `wecom.a.mp` | `wecom.a.mp` | 前台站点 | `master_base` | 14514c1 | 2026-08-24 | 14514c15c0 | 14514c15c0 | 已同步 |
| 24 | `coupon.a.mp` | `coupon.a.mp` | 前端资源 | `master_base` | 5b9dfe7 | 2026-06-26 | 5b9dfe7bde | 5b9dfe7bde | 已同步 |

## 待处理项（2 个）

以下项目在 `_base` 目录下未找到对应的本地 git 仓库，无法打 tag，需先克隆：

| projectCode | 仓库地址 | 建议 |
|-------------|---------|------|
| `diagnoseassistant.a.mp` | `ssh://git@git.mallcoo.cn:33890/litian/mc.diagnoseassistant.git` | 克隆到 `_base/diagnoseassistant.a.mp` 后执行 `git tag release_20260825_base_1 && git push origin release_20260825_base_1` |
| `giftbag.a.mp` | `ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.PackageSpree.git` | 克隆到 `_base/giftbag.a.mp` 后执行 `git tag release_20260825_base_1 && git push origin release_20260825_base_1` |

## 验证方法

- 本地 tag SHA：`git -C <repo> rev-parse refs/tags/release_20260825_base_1`
- 远程 tag SHA：`git -C <repo> ls-remote --tags origin refs/tags/release_20260825_base_1`
- 二者一致即视为已推送并同步；本次所有 22 个仓库均一致。

## 备注

- 当前分支统一为 `master_base`，所有 22 个仓库的 HEAD 即为该分支最新提交。
- 仓库目录名映射：diff 文档中的 `custom.a.mp` → 本地 `custom.mpm`；`pay.a.mp` → 本地 `mp.pay`；`shopping.a.mp` → 本地 `mpshoppingvue3`；`msg-cdp.a.mp` → 本地 `msg-cdp.mpm`。映射依据为仓库 remote URL 与 diff 文档中列出的 `仓库地址` 字段一致。
- 由于 tag 在执行前已存在且远程同步，本次未对任何仓库做任何写操作（无 `git tag`、无 `git push`），所有仓库保持原状。
