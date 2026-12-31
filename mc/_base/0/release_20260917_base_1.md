# Release 报告 — release_20260917_base_1

> 日期：2026-09-17
> 范围：`mp_sys_projects.md` 中所有**非传递依赖**的 Vue 项目（A 组 9 个 + B 组 9 个，共 18 个仓库）
> 分支：全部为 `master_base`
> Commit message：`chore: bump mp.sys/mp.sys.vue3 to base version`

## 一、版本号变更（A 组，9 个）

已修改 `package.json` 并提交推送。

| 项目 | 依赖包 | 原版本 | 新版本 |
|---|---|---|---|
| commpage.a.mp | mp.sys | ^1.1.4 | ^1.1.5-base |
| custom.mpm | mp.sys | ^1.0.3 | ^1.1.5-base |
| general.a.mp | mp.sys | ^1.1.0 | ^1.1.5-base |
| medal.a.mp | mp.sys | ^1.1.4-beta2.1 | ^1.1.5-base |
| msg2.a.mp | mp.sys | ^1.1.4 | ^1.1.5-base |
| msg-cdp.mpm | mp.sys | ^1.1.4 | ^1.1.5-base |
| gift.a.mp | mp.sys.vue3 | ^1.0.1 | 1.0.2-base |
| mdocs.a.mp | mp.sys.vue3 | ^1.0.1 | 1.0.2-base |
| paas-custom.a.mp | mp.sys.vue3 | ^1.0.1 | 1.0.2-base |

> 注：`mp.sys` 版本保留 `^` 前缀；`mp.sys.vue3` 按指令写精确版本（无 `^`）。paas-custom 的 package.json 位于子目录 `mp-paas-custom/`。

## 二、Tag 与推送结果（18 个仓库）

Tag 名：`release_20260917_base_1`，全部已 push 到 origin。

### A 组（先提交版本号，tag 打在新 commit 上）

| 项目 | 远程仓库 | commit | tag 推送 |
|---|---|---|---|
| commpage.a.mp | H5/mp.common.page | 0b56b93 | ✅ new tag |
| custom.mpm | H5/mp.custom | 77ad8f79 | ✅ new tag |
| general.a.mp | H5/mp.general | d7ba0f9 | ✅ new tag |
| medal.a.mp | H5/mp.medal | c42bb42 | ✅ new tag |
| msg2.a.mp | H5/mp.msg | babd647 | ✅ new tag |
| msg-cdp.mpm | H5/mp.msg（同 msg2 远程） | babd647 | ✅ up-to-date |
| gift.a.mp | H5/mp.gift | e78ff4d | ✅ new tag |
| mdocs.a.mp | H5/mp.doc | d7b8858 | ✅ new tag |
| paas-custom.a.mp | custom/mc-paas-custom | eacedbbc | ✅ new tag |

### B 组（无代码改动，tag 打在当前 HEAD 上）

| 项目 | 远程仓库 | commit | tag 推送 |
|---|---|---|---|
| couponcodeexport.a.mp | H5/mp.couponcode.export | 3a298e8 | ✅ new tag |
| fun.a.mp | H5/mp.fun | 46fec7c | ✅ new tag |
| marketing.a.mp | H5/mp.marketing | 982c511 | ✅ new tag |
| memberight.a.mp | H5/mp.member | c579a59 | ✅ new tag |
| mp.base | cdp/mp.base | f5da562 | ✅ new tag |
| opapp.a.mp | ServiceProvider/mp.opapp | ad04acc | ✅ new tag |
| open2.a.mp | H5/mp.open | 4bdb4a5 | ✅ new tag |
| serviceconfig.a.mp | H5/mp.service.config | f23af84 | ✅ new tag |
| wecom.a.mp | H5/mp.wecom | 4ea1ad3 | ✅ new tag |

## 三、说明与例外

- **msg2.a.mp / msg-cdp.mpm 指向同一远程 `H5/mp.msg.git`**：两者是同一仓库的不同工作副本，生成的 commit（babd647）和 tag 相同。msg2 推送后，msg-cdp 的 push 显示 `Everything up-to-date`，属正常。实际 18 个仓库映射到 17 个不同远程。
- **未包含的项目**：
  - `analysis.a.mp`、`dashboard.a.mp`：传递依赖（mp.msg → mp.sys），非直接依赖，按要求排除。
  - `userriskcontrol.a.mp`：清单标注为仅类型声明、未实际调用，其 `package.json` 无 `mp.sys.vue3` 依赖项，未改版本；本次也未打 tag（属 A 组「仅类型声明」子类，非本次 tag 目标）。
  - 非 Vue 项目（content/coupon/mp.a.mp/user/vip 等 nunjucks 站点）不在清单内。

> 若 `userriskcontrol.a.mp` 也需打 tag，请告知补做。
