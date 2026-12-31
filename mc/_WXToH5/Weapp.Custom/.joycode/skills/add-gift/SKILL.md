---
name: add-gift
description: 新增或编辑 mallcoo 后台积分换礼（UpdateGift 接口）。触发词：新增积分换礼、添加换礼、创建礼品、新建礼品。用户必须提供券ID（CardVoucherID），其余字段有默认值。
---

# 新增/编辑积分换礼

## Overview

调用 mallcoo 后台 `UpdateGift` 接口，新增或编辑积分换礼礼品。

**核心约束**：
- **券ID（CardVoucherID / --card-voucher-id）必须由用户提供**，不得假设或硬编码
- Cookie 需从浏览器复制，包含登录态
- 默认对测试环境 `mp-t.mallcoo.cn`，生产环境需显式指定 `--base-url https://mp.mallcoo.cn`

## 触发时机

- 用户说"新增积分换礼"、"添加换礼"、"创建礼品"、"新建礼品"
- 用户提供了 UpdateGift 相关参数要求新建换礼

## 必填信息（先向用户确认）

| 参数 | 说明 | 示例 |
| --- | --- | --- |
| `--card-voucher-id` | **券ID**，必须用户提供 | `1213077` |
| `--name` | 礼品名称 | `新人专属礼包` |
| `--gift-category-id` | 礼品分类ID | `130` |
| `--online-time` | 上架时间 | `2026-07-15 00:00:00` |
| `--offline-time` | 下架时间 | `2026-07-31 00:00:00` |
| `--exchange-start-time` | 兑换开始时间 | `2026-07-08 00:00:00` |
| `--exchange-end-time` | 兑换结束时间 | `2026-07-30 00:00:00` |
| `--cookie` | 浏览器 Cookie（含登录态） | `mp_session=xxx; DEV_T_ACCOUNT_IDENTITY=yyy` |

## 可选参数（有默认值，可不提供）

| 参数 | 默认值 | 说明 |
| --- | --- | --- |
| `--mall-id` | `10232` | 商场ID |
| `--id` | `0` | 礼品ID，0=新增，非0=编辑 |
| `--bonus` | `0` | 所需积分 |
| `--stock-count` | `10` | 库存数量 |
| `--max-change-count` | `1` | 每人最多兑换次数 |
| `--single-ex-count` | `20` | 单次兑换上限 |
| `--pay-type` | `0` | 支付类型（0=全积分） |
| `--express-type` | `0` | 配送类型（0=自提） |
| `--order-rank` | `0` | 排序权重 |
| `--gift-type` | `1` | 礼品类型（1=CRM礼品） |
| `--exchange-method` | `到店兑换` | 兑换方式 |
| `--voucher-count` | `1` | 券数量 |
| `--photo` | 空 | 主图 OSS key |
| `--cover-photo` | 空 | 相册图 OSS key |
| `--content` | 空 | 礼品详情 HTML |
| `--exchange-desc` | `<p><br></p>` | 兑换说明 HTML |
| `--base-url` | `https://mp-t.mallcoo.cn` | 后台域名 |

## 使用流程

### 步骤 1：向用户确认必填参数

```
请提供以下信息：
1. 券ID（CardVoucherID）：?
2. 礼品名称：?
3. 礼品分类ID：?
4. 上架时间（格式 YYYY-MM-DD HH:mm:ss）：?
5. 下架时间：?
6. 兑换开始时间：?
7. 兑换结束时间：?
8. Cookie（从浏览器开发者工具 Network 请求头复制）：?
```

### 步骤 2：调用脚本

```bash
python3 .joycode/skills/add-gift/scripts/add_gift.py \
  --cookie "mp_session=xxx; DEV_T_ACCOUNT_IDENTITY=yyy" \
  --name "测试礼品" \
  --gift-category-id 130 \
  --gift-category-name "优享好物" \
  --online-time "2026-07-15 00:00:00" \
  --offline-time "2026-07-31 00:00:00" \
  --exchange-start-time "2026-07-08 00:00:00" \
  --exchange-end-time "2026-07-30 00:00:00" \
  --card-voucher-id 1213077 \
  --voucher-name "测试券" \
  --bonus 100 \
  --stock-count 50 \
  --mall-id 10232
```

### 步骤 3：检查响应

- `[SUCCESS]` → 礼品创建成功，告知用户
- `[FAILED]` → 打印错误原因，让用户确认 Cookie 是否过期或参数是否正确

## 参数说明

### 请求 body 字段映射

| 脚本参数 | 接口字段 | 说明 |
| --- | --- | --- |
| `--name` | `Name` | 礼品名称 |
| `--bonus` | `Bonus` | 所需积分 |
| `--stock-count` | `StockCount` | 库存 |
| `--max-change-count` | `MaxChangeCount` | 每人兑换上限 |
| `--gift-category-id` | `GiftCategoryID` | 分类ID |
| `--online-time` | `OnlineTime` | 上架时间 |
| `--offline-time` | `OfflineTime` | 下架时间 |
| `--exchange-start-time` | `ExchangeStartTime` | 兑换开始时间 |
| `--exchange-end-time` | `ExchangeEndTime` | 兑换结束时间 |
| `--pay-type` | `PayType` | 0=全积分 |
| `--express-type` | `ExpressType` | 0=自提 |
| `--cover-photo` | `Photos[0]` | 相册首图 |
| `--photo` | `Photo` | 主图 |

### VoucherCoupons 数组字段映射

| 脚本参数 | 接口字段 | 说明 |
| --- | --- | --- |
| `--card-voucher-id` | `ID` | **券ID，必须用户提供** |
| `--rule-no` | `RuleNo` | 券规则号 |
| `--voucher-name` | `Name` | 券名称 |
| `--voucher-count` | `Count` | 券数量 |
| `--lock-count` | `LockCount` | 锁定库存 |
| `--store-count` | `StoreCount` | 门店库存 |
| `--yxq` | `YXQ` | 有效期描述 |

## 环境切换

| 环境 | base-url |
| --- | --- |
| 测试（默认） | `https://mp-t.mallcoo.cn` |
| 生产 | `https://mp.mallcoo.cn` |

## Common Mistakes

- 忘记提供 `--cookie` → 接口返回 401 或重定向
- Cookie 过期 → 重新从浏览器复制
- 券ID 填错 → 务必让用户确认 CardVoucherID
- 时间格式错误 → 必须是 `YYYY-MM-DD HH:mm:ss`，含空格
- 忘记填 `--gift-category-id` → 此字段必填，需用户提供分类ID
