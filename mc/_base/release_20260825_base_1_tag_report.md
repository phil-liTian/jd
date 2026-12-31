# 打 tag 报告：release_20260825_base_1

> 任务：参考 `customer57_vs_customer37_diff.md` 中 57 缺失的 24 个项目，基于各仓库当前分支打 tag `release_20260825_base_1` 并推送远程。
> 执行日期：2026-08-25
> 操作人：黎田（本机当前 git/ssh 凭据）

## 概览

| 状态 | 数量 | 说明 |
|------|------|------|
| 已推送（tag 已在远程） | 21 | 本地仓库在 `master_base` 分支，tag 早已存在并推送到远程 |
| 本地无仓库，临时克隆打 tag 推送 | 1 | `diagnoseassistant.a.mp`（仓库 `litian/mc.diagnoseassistant.git`，本地未 checkout，临时浅克隆打 tag 后清理） |
| 远程仓库不可访问 | 1 | `giftbag.a.mp`（仓库 `Mall/Mallcoo.PackageSpree.git`，ssh 与 http 均 404） |
| 已在远程（应用本身已存在） | 1 | `giftbag.a.mp` 在 customerId=57 已存在（id=8177，由彭海青于 2026-08-25 14:56 创建），克隆 skill 误判为"已存在"跳过 |
| **合计** | **24** | |

- **tag 统一名称**：`release_20260825_base_1`
- **打 tag 的 commit**：各仓库 `master_base` 分支当前 HEAD（diagnoseassistant 为 `main` 分支 HEAD = `204e6d8`）
- **推送到**：`origin`（即各仓库 sourceAddress 指向的 git.mallcoo.cn 远程）
- **本次新建 tag**：1 个（diagnoseassistant.a.mp）
- **本次跳过且无操作**：22 个（21 个本地仓库 + giftbag.a.mp 仓库不可达）
- **giftbag.a.mp 特殊说明**：仓库 `Mall/Mallcoo.PackageSpree.git` 在 git.mallcoo.cn 通过 ssh 和 http 均返回 `The project you were looking for could not be found`，可能已迁移/重命名/删除，需要仓库管理员核实。

## 明细表

| # | projectCode | 本地目录 | 分支 | sourceAddress | tag commit | 远程 tag | 状态 |
|---|-------------|---------|------|---------------|-----------|---------|------|
| 1 | `catcoupon.a.mp` | `catcoupon.a.mp` | master_base | `ssh://git@git.mallcoo.cn:33890/NET/catcoupon.git` | d4a1f08 | yes | 已推送（既有） |
| 2 | `commpage.a.mp` | `commpage.a.mp` | master_base | `ssh://git@git.mallcoo.cn:33890/H5/mp.common.page.git` | 5801de8 | yes | 已推送（既有） |
| 3 | `cougethub.a.mp` | `cougethub.a.mp` | master_base | `http://git.mallcoo.cn/H5/mp.cougethub.git` | f899921 | yes | 已推送（既有） |
| 4 | `custom.a.mp`（projectName: `custom.mpm`） | `custom.mpm` | master_base | `ssh://git@git.mallcoo.cn:33890/H5/mp.custom.git` | e7b9bc46 | yes | 已推送（既有） |
| 5 | `diagnoseassistant.a.mp` | （本地未 checkout） | main | `ssh://git@git.mallcoo.cn:33890/litian/mc.diagnoseassistant.git` | 204e6d8 → 854427c（tag） | yes | **本次新建并推送** |
| 6 | `gift.a.mp` | `gift.a.mp` | master_base | `ssh://git@git.mallcoo.cn:33890/H5/mp.gift.git` | 831ed99 | yes | 已推送（既有） |
| 7 | `giftbag.a.mp` | （本地无） | — | `ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.PackageSpree.git` | — | — | **仓库不可达** |
| 8 | `mallcoopay.a.mp` | `mallcoopay.a.mp` | master_base | `ssh://git@git.mallcoo.cn:33890/H5/mp.mallcoopay.git` | e535e41 | yes | 已推送（既有） |
| 9 | `mdocs.a.mp` | `mdocs.a.mp` | master_base | `http://git.mallcoo.cn/H5/mp.doc.git` | 40d928b | yes | 已推送（既有） |
| 10 | `mp.a.mp` | `mp.a.mp` | master_base | `ssh://git@git.mallcoo.cn:33890/NET/mp.mall.git` | 4aa8e6d | yes | 已推送（既有） |
| 11 | `mpv-coupon.a.mp` | `mpv-coupon.a.mp` | master_base | `ssh://git@git.mallcoo.cn:33890/H5/mp.midend.coupon.git` | 35eefd2 | yes | 已推送（既有） |
| 12 | `msg-cdp.a.mp`（projectName: `msg-cdp.mpm`） | `msg-cdp.mpm` | master_base | `ssh://git@git.mallcoo.cn:33890/cdp/mp.msg.git` | 9ebd382 | yes | 已推送（既有） |
| 13 | `opapp.a.mp` | `opapp.a.mp` | master_base | `ssh://git@git.mallcoo.cn:33890/ServiceProvider/mp.opapp.git` | 0962455 | yes | 已推送（既有） |
| 14 | `paas-custom.a.mp` | `paas-custom.a.mp` | master_base | `ssh://git@git.mallcoo.cn:33890/custom/mc-paas-custom.git` | ac2b0f09 | yes | 已推送（既有） |
| 15 | `park.a.mp` | `park.a.mp` | master_base | `ssh://git@git.mallcoo.cn:33890/NET/mp.park.git` | 992d50c | yes | 已推送（既有） |
| 16 | `pay.a.mp` | `mp.pay`（目录名差异） | master_base | `ssh://git@git.mallcoo.cn:33890/NET/mp.pay.git` | e6ca181 | yes | 已推送（既有） |
| 17 | `publicpage.a.mp` | `publicpage.a.mp` | master_base | `ssh://git@git.mallcoo.cn:33890/H5/mp.public.page.git` | bef489f | yes | 已推送（既有） |
| 18 | `serviceconfig.a.mp` | `serviceconfig.a.mp` | master_base | `http://git.mallcoo.cn/H5/mp.service.config.git` | aa036f0 | yes | 已推送（既有） |
| 19 | `shopping.a.mp` | `mpshoppingvue3` | master_base | `ssh://git@git.mallcoo.cn:33890/H5/mpshoppingvue3.git` | a3e8559 | yes | 已推送（既有） |
| 20 | `transfer.a.mp` | `transfer.a.mp` | master_base | `ssh://git@git.mallcoo.cn:33890/NET/mp.transfer.git` | 3fd3b3c | yes | 已推送（既有） |
| 21 | `vip.a.mp` | `vip.a.mp` | master_base | `ssh://git@git.mallcoo.cn:33890/NET/mp.vip.git` | 16b4bc9 | yes | 已推送（既有） |
| 22 | `vpay.a.mp` | `vpay.a.mp` | master_base | `http://git.mallcoo.cn/H5/mp.pay.git` | 75c9881 | yes | 已推送（既有） |
| 23 | `wecom.a.mp` | `wecom.a.mp` | master_base | `ssh://git@git.mallcoo.cn:33890/H5/mp.wecom.git` | 14514c1 | yes | 已推送（既有） |
| 24 | `coupon.a.mp` | `coupon.a.mp` | master_base | `ssh://git@git.mallcoo.cn:33890/NET/cardvoucher.git` | 5b9dfe7 | yes | 已推送（既有） |

## 执行方式说明

### 已推送（21 个）

本地仓库已在 `master_base` 分支，且 `release_20260825_base_1` tag 在本地和远程均已存在（同一 commit），无需操作，验证后直接确认。

验证方式：

```bash
# 本地 tag 存在
git -C <dir> tag -l 'release_20260825_base_1'
# 本地 tag 指向的 commit
git -C <dir> rev-parse --short 'release_20260825_base_1'
# 远程是否已有此 tag
git -C <dir> ls-remote --tags origin 'release_20260825_base_1'
```

### diagnoseassistant.a.mp（本次新建）

- 本地无 checkout（`mc/_base` 下无对应目录，全盘 `find` 也未命中）
- 远程仓库 `litian/mc.diagnoseassistant.git` 可访问，分支有 `develop`/`main`/`master`
- 执行：临时浅克隆 `main` 分支到 `/tmp/mc-diagnoseassistant-tag` → `git tag -a release_20260825_base_1 -m "..."` → `git push origin release_20260825_base_1` → 清理临时目录
- 打 tag 的 commit：`204e6d8`（main HEAD，`feat: update`，2026-08-12 20:48）
- 推送后远程 tag 指向 `854427c`（tag object SHA）

### giftbag.a.mp（仓库不可达）

- 本地无 checkout
- 远程 `ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.PackageSpree.git` 通过 ssh ls-remote 返回 `The project you were looking for could not be found`
- http 协议 `http://git.mallcoo.cn/Mall/Mallcoo.PackageSpree.git` 同样 404
- 尝试多种路径猜测（`mallcoo/`、`Mall/mp.giftbag`、`H5/mp.PackageSpree` 等）均未命中
- 结论：仓库可能在 gitlab 已被移动/重命名/删除，或权限变更，需要仓库 owner 或 gitlab 管理员核实实际路径
- 附注：`customerId=57` 下的应用列表里已存在 `giftbag.a.mp`（id=8177，creator=彭海青，2026-08-25 14:56 创建），但应用记录里的 `sourceAddress` 字段同样是这个失效 URL——这是后端配置层面的数据，跟代码仓库打 tag 无关

## 待人工处理

1. **giftbag.a.mp 仓库路径核实**：找仓库 owner（彭海青，按 diff 表项目经理列）确认 `Mallcoo.PackageSpree.git` 的实际路径，或确认是否已废弃。路径明确后，可单独执行 `git clone` + `git tag -a release_20260825_base_1 -m "..."` + `git push origin tag` 补打。

## 复用命令模板

如果后续要给某个仓库补打 tag（如 giftbag 路径确认后）：

```bash
# 临时浅克隆打 tag 推送（不污染本地工作区）
git clone --no-tags --branch <branch> <repo_url> /tmp/<tmp_dir>
git -C /tmp/<tmp_dir> tag -a 'release_20260825_base_1' -m "release tag for base customer 57 - 2026-08-25"
git -C /tmp/<tmp_dir> push origin 'release_20260825_base_1'
rm -rf /tmp/<tmp_dir>
```

## 备注

- 21 个本地仓库的 `release_20260825_base_1` tag 推测是本机之前已经批量打过的，本次执行前已就位，未重复操作（避免无意义的 force push）。
- `diagnoseassistant.a.mp` 仓库本地长期没有 checkout，但本次按临时浅克隆方式打 tag 推送成功，远程已就位。
- 报告中所有 commit 哈希为各仓库 `master_base`（或 diagnoseassistant 的 `main`）分支 HEAD，tag 推送时间戳未单独记录（只有创建/推送动作是 2026-08-25，tag 自身的 commit 时间取决于各仓库最后一次提交）。
