---
name: add-promotion
description: 新增或编辑 mallcoo 后台优惠活动（DoMallPromEdit 接口）。触发词：新增优惠、创建活动、添加优惠、新建优惠活动。用户必须提供券ID（CardVoucherID），其余字段有默认值。
---

# 新增/编辑优惠活动

## Overview

调用 mallcoo 后台 `DoMallPromEdit` 接口，批量或单次新增/编辑优惠活动（Promotion）。

**核心约束**：
- **券ID（CardVoucherID）必须由用户提供**，不得假设或硬编码
- Cookie 需从浏览器复制，包含登录态
- 默认对测试环境 `mp-t.mallcoo.cn`，生产环境需显式指定 `--base-url https://mp.mallcoo.cn`

## 触发时机

- 用户说"新增优惠"、"创建活动"、"添加优惠"、"新建优惠活动"
- 用户提供了 curl 命令或接口参数要求批量建优惠

## 必填信息（先向用户确认）

在调用脚本前，必须从用户处获取以下信息：

| 参数 | 说明 | 示例 |
| --- | --- | --- |
| `--card-voucher-id` | **券ID**，必须用户提供 | `1213077` |
| `--name` | 活动名称 | `新人专属礼包` |
| `--start-time` | 开始时间 | `2026-07-01 00:00:00` |
| `--end-time` | 结束时间 | `2026-07-31 23:59:59` |
| `--category-id` | 一级分类ID | `837` |
| `--sub-category-id` | 二级分类ID | `2768` |
| `--cookie` | 浏览器 Cookie（含登录态） | `ASP.NET_SessionId=xxx; ...` |

## 可选参数（有默认值，可不提供）

| 参数 | 默认值 | 说明 |
| --- | --- | --- |
| `--mall-id` | `10232` | 商场ID |
| `--id` | `0` | 活动ID，0=新增，非0=编辑 |
| `--available` | `100` | 可领取总数量 |
| `--use-number` | `1` | 每人可领数量 |
| `--per-day-limit` | `1` | 每日领取上限 |
| `--rank` | `0` | 排序权重 |
| `--sub-title` | 空 | 副标题 |
| `--photo` | 空 | 封面图 key |
| `--pact` | 空 | 活动说明/协议 |
| `--base-url` | `https://mp-t.mallcoo.cn` | 后台域名 |

## 使用流程

### 步骤 1：向用户确认必填参数

```
请提供以下信息：
1. 券ID（CardVoucherID）：?
2. 活动名称：?
3. 开始时间（格式 YYYY-MM-DD HH:mm:ss）：?
4. 结束时间（格式 YYYY-MM-DD HH:mm:ss）：?
5. 一级分类ID：?
6. 二级分类ID：?
7. Cookie（从浏览器开发者工具 Network 请求头复制）：?
```

### 步骤 2：调用脚本

```bash
python3 .joycode/skills/add-promotion/scripts/add_promotion.py \
  --cookie "ASP.NET_SessionId=xxx; .ASPXAUTH=yyy" \
  --name "新人专属礼包" \
  --start-time "2026-07-01 00:00:00" \
  --end-time "2026-07-31 23:59:59" \
  --category-id 837 \
  --category-name "新人礼包" \
  --sub-category-id 2768 \
  --sub-category-name "包包" \
  --card-voucher-id 1213077 \
  --available 500 \
  --mall-id 10232
```

### 步骤 3：检查响应

- `[SUCCESS]` → 活动创建成功，告知用户
- `[FAILED]` → 打印错误原因，让用户确认 Cookie 是否过期或参数是否正确

## 参数说明

### postData 字段映射

| 脚本参数 | 接口字段 | 说明 |
| --- | --- | --- |
| `--name` | `Name` | 活动标题 |
| `--sub-category-id` | `SubCategoryID` | 二级分类（字符串） |
| `--category-id` | `CategoryID` | 一级分类（数字） |
| `--start-time` | `StartTime` | 开始时间 |
| `--end-time` | `EndTime` | 结束时间 |
| `--photo` | `Photo` | 封面图 OSS key |
| `--pact` | `Pact` + `strArticle` | 活动说明文本 |

### rewardPlanData 字段映射

| 脚本参数 | 接口字段 | 说明 |
| --- | --- | --- |
| `--card-voucher-id` | `CardVoucherID` | **券ID，必须用户提供** |
| `--available` | `Available` | 库存数量 |
| `--use-number` | `UseNumber` | 每人领取上限 |
| `--per-day-limit` | `PerDayLimite` | 每日上限 |
| `--card-voucher-type-id` | `CardVoucherTypeID` | 券类型（默认4） |
| `--reward-title` | `RewardTitle` | 奖励标题 |

## 环境切换

| 环境 | base-url |
| --- | --- |
| 测试（默认） | `https://mp-t.mallcoo.cn` |
| 生产 | `https://mp.mallcoo.cn` |

## Common Mistakes

- 忘记提供 `--cookie` → 接口会返回 401 或重定向到登录页
- Cookie 过期 → 重新从浏览器复制
- 券ID 填错 → 接口可能创建成功但券无效，务必让用户确认 CardVoucherID
- 时间格式错误 → 必须是 `YYYY-MM-DD HH:mm:ss`，中间有空格
