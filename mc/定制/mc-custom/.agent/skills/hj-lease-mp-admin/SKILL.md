---
name: hj-lease-mp-admin
description: 荟聚物品租借MP后台管理接口集成Skill。支持荟聚(HuiJu)商场的物品租借功能后台管理，包括：(1) 物品配置管理 - 查询租借物品列表、获取物品详情、修改物品状态、上传更新物品；(2) 订单管理 - 查询租借订单、管理员操作遗失、管理员操作归还、导出订单、查看订单日志。支持通过配置环境域名和Cookie鉴权来实现接口调用。当用户需要操作荟聚物品租借后台功能时使用此Skill，如查询订单、上架下架物品、导出数据等。
---

# 荟聚物品租借 MP后台管理

## 概述

本Skill提供荟聚商场物品租借功能的MP后台接口集成，用于管理租借物品和订单。

## 接口基础信息

- **基础路径**: `/HJLease`
- **模块**: mc-custom-host-mp
- **Controller**: `HuiJuLeaseController`
- **Service**: `HuiJuLeaseService`

## 环境配置

### 环境域名

| 环境 | 域名 |
|------|------|
| 开发环境 | https://mp-t.mallcoo.cn/api/customv3 |
| 测试环境 | https://mp-t.mallcoo.cn/api/customv3 |
| 正式环境 | https://mp.mallcoo.cn/api/customv3 |

### 完整接口地址

```
{环境域名}/HJLease/{接口名称}
```

例如：
- 测试环境: `https://mp-t.mallcoo.cn/api/customv3/HJLease/GetLeaseOrderList`
- 正式环境: `https://mp.mallcoo.cn/api/customv3/HJLease/GetLeaseOrderList`

## 鉴权配置

### Cookie鉴权

MP后台接口需要在HTTP请求头中携带Cookie进行鉴权：

```
Cookie: mp_session={session_id}
```

其中 `mp_session` 的值从MP后台登录后获取。

### 请求头示例

```http
POST /HJLease/GetLeaseOrderList HTTP/1.1
Host: test-mp.example.com
Content-Type: application/json
Cookie: mp_session=FDFF0D7956CA3721F77E34FA513BC0897B47522357919A4EC2E8EF85F68F85233C9678A50FF9E1CC14608FD5488B478DC1CCE25A73506FC5

{"pageIndex": 1, "pageSize": 20}
```

## 功能模块

### 1. 物品配置

| 接口 | 路径 | 方法 | 权限 | 功能 |
|------|------|------|------|------|
| GetLeaseItemList | /GetLeaseItemList | POST | HJ_LEASE_LIST | 查询租借物品列表 |
| GetLeaseItemDetail | /GetLeaseItemDetail | POST | HJ_LEASE_LIST | 获取物品详情 |
| ChangeLeaseItemStatus | /ChangeLeaseItemStatus | POST | HJ_LEASE_ITEM | 修改物品状态(上架/下架/删除) |
| UpdateLeaseItem | /UpdateLeaseItem | POST | HJ_LEASE_ITEM | 保存/更新物品详情 |

### 2. 订单管理

| 接口 | 路径 | 方法 | 权限 | 功能 |
|------|------|------|------|------|
| GetLeaseOrderList | /GetLeaseOrderList | POST | HJ_LEASE_ITEM_ORDER | 获取租借订单列表 |
| LossByAdmin | /LossByAdmin | POST | HJ_LEASE_ITEM_ORDER_LOSS | 管理员-操作物品遗失 |
| RemandByAdmin | /RemandByAdmin | POST | HJ_LEASE_ITEM_ORDER_REMAND | 管理员-操作归还结单 |
| ExportLeaseOrderList | /ExportLeaseOrderList | GET | HJ_LEASE_ITEM_ORDER_EXPORT | 导出订单列表 |
| GetLeaseOrderLogs | /GetLeaseOrderLogs | POST | HJ_LEASE_ITEM_ORDER | 获取订单日志 |

## 核心参数说明

### 物品查询 (GetLeaseItemListRequest)
- `title`: 物品名称(模糊查询)
- `status`: 物品状态 (1=上架, 2=下架)
- `pageIndex`: 页码 (从1开始，不能为0)
- `pageSize`: 每页条数

### 物品更新 (UpdateLeaseItemRequest)
- `id`: 物品ID (新增为0)
- `mallID`: 商场ID
- `deviceType`: 物品类型 (1=车, 2=雨伞, 3=轮椅, 4=柜子, 5=纸巾机)
- `title`: 活动标题
- `image`: 图片
- `itemDes`: 物品介绍
- `rentalTerms`: 租借协议
- `usageInstructions`: 使用说明
- `feeDescription`: 费用说明
- `returnType`: 租借方式 (0=无需归还, 1=需要归还)
- `billingType`: 计费方式 (0=免费租借, 1=收费租借)
- `serviceType`: 服务费方式 (0=按次, 1=按时长, 2=分柜按时计费)
- `depositAmountConfigs`: 押金配置
- `serviceChargeList`: 服务费配置
- `allowMemberLimit`: 是否允许会员抵扣
- `allowDeductionPoints`: 是否设置积分抵扣
- `status`: 状态 (1=上架, 2=下架)

### 订单查询 (GetLeaseOrderListRequest)
- `itemTitle`: 物品名称
- `deviceType`: 设备类型
- `orderStatus`: 订单状态
- `deviceNo`: 设备编号
- `orderNo`: 订单编号
- `mobile`: 手机号
- `timeStart`, `timeEnd`: 租借时间范围
- `pageIndex`, `pageSize`: 分页参数

### 订单状态枚举 (LeaseOrderStatusEnum)
| Code | 描述 |
|------|------|
| 1 | 交易完成 |
| 2 | 交易关闭 |
| 3 | 需归还，待支付押金 |
| 4 | 无需归还，待支付费用 |
| 5 | 待出借 |
| 6 | 已出借，待归还 |
| 7 | 已归还，待支付使用费 |
| 8 | 使用费支付中 |
| 9 | 押金退款中 |
| 10 | 押金退款失败 |
| 11 | 遗失 |
| 12 | 异常订单，押金退款失败 |
| 13 | 异常订单，开锁超时 |
| 14 | 无需归还，使用费支付中 |

### 物品类型枚举 (LeaseDeviceTypeEnum)
| Code | 描述 |
|------|------|
| 1 | 车 |
| 2 | 雨伞 |
| 3 | 轮椅 |
| 4 | 柜子 |
| 5 | 纸巾机 |

## 动态配置 Session

### 方式1: 环境变量 (推荐)

```bash
# 设置环境变量
export HJ_LEASE_DOMAIN="https://test-mp.xxx.com"
export HJ_LEASE_SESSION="mp_session=FDFF0D7956CA3721F77E34FA513BC0897B47522357919A4EC2E8EF85F68F85233C9678A50FF9E1CC14608FD5488B478DC1CCE25A73506FC5"

# 调用接口 (无需再传 -d -c 参数)
python api_client.py -a get_lease_order_list -p "{\"order_status\": 6}"
```

### 方式2: 命令行参数

```bash
# 每次调用时传入
python api_client.py -d test -c "mp_session=xxx" -a get_lease_order_list -p "{\"order_status\": 6}"
```

### 方式3: Python代码中配置

```python
from scripts.api_client import HJLeaseAPIClient

# 创建客户端时传入
client = HJLeaseAPIClient(
    domain="https://test-mp.xxx.com",
    cookie="mp_session=FDFF0D7956CA3721F77E34FA513BC0897B47522357919A4EC2E8EF85F68F85233C9678A50FF9E1CC14608FD5488B478DC1CCE25A73506FC5"
)

# 调用接口
result = client.get_lease_order_list(order_status=6, mall_id=1001)
```

### 方式4: OpenClaw对话中动态指定

用户可以直接用自然语言指定:
- "使用测试环境，session为xxx，查询待归还订单"
- "用正式环境的cookie查询物品列表"

## 接口调用示例

### 重要：Windows命令行参数传递问题

在Windows命令行（PowerShell/CMD）中调用API传递JSON参数时，`{}`、`""`等特殊符号会导致解析失败。以下是经过实测验证的解决方案：

#### 方案1：单引号包裹JSON（推荐 ⭐）

PowerShell 和 Bash 环境最简洁有效的方案：

```powershell
# PowerShell/Bash 环境
curl -X POST "https://mp-t.mallcoo.cn/api/customv3/HJLease/GetLeaseItemList" `
  -H "Content-Type: application/json" `
  -H "Cookie: mp_session=FDFF0D7956CA3721F77E34FA513BC0897B47522357919A4EC2E8EF85F68F85233C9678A50FF9E1CC14608FD5488B478DC1CCE25A73506FC5" `
  -d '{"pageIndex":1,"pageSize":20,"mallID":10232}'
```

```bash
# Linux/Mac Bash 环境
curl -X POST 'https://mp-t.mallcoo.cn/api/customv3/HJLease/GetLeaseItemList' \
  -H 'Content-Type: application/json' \
  -H 'Cookie: mp_session=FDFF0D7956CA3721F77E34FA513BC0897B47522357919A4EC2E8EF85F68F85233C9678A50FF9E1CC14608FD5488B478DC1CCE25A73506FC5' \
  -d '{"pageIndex":1,"pageSize":20,"mallID":10232}'
```

#### 方案2：文件传递（最稳定）

将JSON写入文件，通过文件路径传递：

```powershell
# 1. 创建请求文件
@"
{"pageIndex":1,"pageSize":20,"mallID":10232}
"@ | Out-File -FilePath request.json -Encoding UTF8

# 2. 调用接口
curl -X POST "https://mp-t.mallcoo.cn/api/customv3/HJLease/GetLeaseItemList" `
  -H "Content-Type: application/json" `
  -H "Cookie: mp_session=xxx" `
  -d @request.json
```

#### 方案3：使用Python代码直接调用（推荐用于脚本）

避免命令行转义问题，直接编写Python脚本调用：

```python
import requests
import json

# 配置参数
DOMAIN = "https://mp-t.mallcoo.cn/api/customv3"
SESSION = "mp_session=FDFF0D7956CA3721F77E34FA513BC0897B47522357919A4EC2E8EF85F68F85233C9678A50FF9E1CC14608FD5488B478DC1CCE25A73506FC5"
MALL_ID = 10232

# 调用接口
url = f"{DOMAIN}/HJLease/GetLeaseItemList"
headers = {
    "Content-Type": "application/json",
    "Cookie": SESSION
}
data = {"pageIndex": 1, "pageSize": 20, "mallID": MALL_ID}

response = requests.post(url, json=data, headers=headers)
result = response.json()
print(json.dumps(result, ensure_ascii=False, indent=2))
```

#### 方案对比

| 方案 | 环境 | 复杂度 | 可读性 | 推荐度 |
|------|------|--------|--------|--------|
| 单引号包裹 | PowerShell/Bash | 低 | 好 | ⭐⭐⭐⭐⭐ |
| 文件传递 | 全平台 | 中 | 中 | ⭐⭐⭐⭐ |
| Python代码 | 全平台 | 中 | 好 | ⭐⭐⭐⭐ |

**注意**：CMD 环境下双层转义 `\"` 经实测不可用，CMD 对转义字符的处理与预期不同。建议在 PowerShell 环境中使用单引号方案。

### 环境配置示例

```python
# 配置示例
CONFIG = {
    "environment": "test",  # test / prod
    "domains": {
        "test": "https://test-mp.xxx.com",
        "prod": "https://mp.xxx.com"
    },
    "auth": {
        "cookie": "mp_session=FDFF0D7956CA3721F77E34FA513BC0897B47522357919A4EC2E8EF85F68F85233C9678A50FF9E1CC14608FD5488B478DC1CCE25A73506FC5"
    }
}
```

### 查询租借订单 (POST)

```bash
curl -X POST "https://test-mp.xxx.com/HJLease/GetLeaseOrderList" \
  -H "Content-Type: application/json" \
  -H "Cookie: mp_session=FDFF0D7956CA3721F77E34FA513BC0897B47522357919A4EC2E8EF85F68F85233C9678A50FF9E1CC14608FD5488B478DC1CCE25A73506FC5" \
  -d '{"orderStatus": 6, "pageIndex": 1, "pageSize": 20}'
```

### 上架物品 (POST)

```bash
curl -X POST "https://test-mp.xxx.com/HJLease/ChangeLeaseItemStatus" \
  -H "Content-Type: application/json" \
  -H "Cookie: mp_session=xxx" \
  -d '{"id": 123, "mallID": 1001, "status": 1}'
```

### 导出订单列表 (GET)

```bash
curl -X GET "https://test-mp.xxx.com/HJLease/ExportLeaseOrderList?orderStatus=6" \
  -H "Cookie: mp_session=xxx" \
  -o lease_orders.xlsx
```

## 自然语言调用示例

通过配置好环境和鉴权后，可使用如下自然语言调用：

| 用户意图 | 接口 | 参数 |
|---------|------|------|
| "查询所有待归还的订单" | GetLeaseOrderList | {"orderStatus": 6} |
| "上架雨伞租借物品" | ChangeLeaseItemStatus | {"id": 物品ID, "status": 1} |
| "下架雨伞租借物品" | ChangeLeaseItemStatus | {"id": 物品ID, "status": 2} |
| "查看订单日志" | GetLeaseOrderLogs | {"id": 订单ID, "mallID": 商场ID} |
| "导出本月订单" | ExportLeaseOrderList | {"timeStart": "2024-01-01"} |
| "查询物品列表" | GetLeaseItemList | {"pageIndex": 1, "pageSize": 10} |

## 相关文件

- Controller: `source/mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/controller/HuiJuLeaseController.java`
- Service: `source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/service/custom/HuiJuLeaseService.java`
- Request/Response: `source/mc-custom-mpcontract/src/main/java/com/jd/mallcoo/custom/mp/contract/request/hjlease/`
- 枚举: `source/mc-custom-common/src/main/java/com/jd/mallcoo/custom/common/enums/hj/`