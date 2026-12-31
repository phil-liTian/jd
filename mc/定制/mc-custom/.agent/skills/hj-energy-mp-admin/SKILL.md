---
name: hj-energy-mp-admin
description: 荟聚绿能MP后台管理接口集成Skill。支持荟聚(HuiJu)商场的绿能(碳中和/环保)功能后台管理，包括：(1) 分类管理 - 查询任务分类、任务形式；(2) 基础配置 - 查询/更新推广配置、皮肤配置、分享配置、活动攻略、基础规则、联盟商户、GPS半径、树苗配置；(3) 任务配置 - 任务列表、详情、状态、权重管理；(4) 任务进度 - 进度查询、审核列表、导出、审核任务；(5) 兑换订单 - 订单列表及导出；(6) 绿能明细 - 明细查询及导出；(7) 碳明细 - 碳明细查询、导出、发碳重试；(8) 绿能账户 - 账户列表、导出、手动调整绿能。支持通过配置环境域名和Cookie鉴权来实现接口调用。当用户需要操作荟聚绿能后台功能时使用此Skill，如查询任务进度、审核任务、导出数据、管理配置等。
---

# 荟聚绿能 MP后台管理

## 概述

本Skill提供荟聚商场绿能(碳中和/环保)功能的MP后台接口集成，用于管理绿能任务、进度、订单和配置。

## 接口基础信息

- **基础路径**: `/HJEnergy`
- **模块**: mc-custom-host-mp
- **Controller**: `HuiJuEnergyController`
- **Service**: `HuiJuEnergyService`

## 环境配置

### 环境域名

| 环境 | 域名 |
|------|------|
| 开发环境 | https://mp-t.mallcoo.cn/api/customv3 |
| 测试环境 | https://mp-t.mallcoo.cn/api/customv3 |
| 正式环境 | https://mp.mallcoo.cn/api/customv3 |

### 完整接口地址

```
{环境域名}/HJEnergy/{接口名称}
```

例如：
- 测试环境: `https://mp-t.mallcoo.cn/api/customv3/HJEnergy/GetTaskList`
- 正式环境: `https://mp.mallcoo.cn/api/customv3/HJEnergy/GetTaskList`

## 鉴权配置

### Cookie鉴权

MP后台接口需要在HTTP请求头中携带Cookie进行鉴权：

```
Cookie: mp_session={session_id}
```

其中 `mp_session` 的值从MP后台登录后获取。

### 请求头示例

```http
POST /HJEnergy/GetTaskList HTTP/1.1
Host: test-mp.example.com
Content-Type: application/json
Cookie: mp_session=FDFF0D7956CA3721F77E34FA513BC0897B47522357919A4EC2E8EF85F68F85233C9678A50FF9E1CC14608FD5488B478DC1CCE25A73506FC5

{"mallID": 1001, "pageIndex": 1, "pageSize": 20}
```

## 功能模块

### 1. 分类相关

| 接口 | 路径 | 方法 | 权限 | 功能 |
|------|------|------|------|------|
| GetTaskClassification | /GetTaskClassification | POST | - | 查询任务分类 |
| GetTaskType | /GetTaskType | POST | - | 查询任务形式 |

### 2. 基础配置

| 接口 | 路径 | 方法 | 权限 | 功能 |
|------|------|------|------|------|
| GetGreenEnergyConfig | /GetGreenEnergyConfig | POST | HJ_ENERGY_BASE_CONFIG | 查询基础配置 |
| UpdateExtendConfig | /UpdateExtendConfig | POST | HJ_ENERGY_BASE_CONFIG_EDIT | 更新推广配置 |
| UpdateSkinConfig | /UpdateSkinConfig | POST | HJ_ENERGY_BASE_CONFIG_EDIT | 更新皮肤配置 |
| UpdateShareConfig | /UpdateShareConfig | POST | HJ_ENERGY_BASE_CONFIG_EDIT | 更新分享配置 |
| UpdateActivityGuide | /UpdateActivityGuide | POST | HJ_ENERGY_BASE_CONFIG_EDIT | 更新活动攻略 |
| UpdateBaseConfig | /UpdateBaseConfig | POST | HJ_ENERGY_BASE_CONFIG_EDIT | 更新基础规则 |
| UpdateEnergyShop | /UpdateEnergyShop | POST | HJ_ENERGY_BASE_CONFIG_EDIT | 更新联盟商户 |
| UpdateGPSConfig | /UpdateGPSConfig | POST | HJ_ENERGY_BASE_CONFIG_EDIT | 更新GPS半径管理 |
| UpdateSaplingConfig | /UpdateSaplingConfig | POST | HJ_ENERGY_BASE_CONFIG_EDIT | 更新树苗配置 |

### 3. 任务配置

| 接口 | 路径 | 方法 | 权限 | 功能 |
|------|------|------|------|------|
| GetTaskList | /GetTaskList | POST | HJ_ENERGY_TASK_CONFIG_LIST | 查询绿能任务列表 |
| GetTaskDetail | /GetTaskDetail | POST | HJ_ENERGY_TASK_CONFIG_DETAIL | 查询绿能任务详情 |
| UpdateTaskCheckInPoint | /UpdateTaskCheckInPoint | POST | HJ_ENERGY_TASK_CONFIG_EDIT | 更新扫码任务打卡点时间戳 |
| ChangeTaskStatus | /ChangeTaskStatus | POST | HJ_ENERGY_TASK_CONFIG_CHANGE_STATUS | 修改任务状态 |
| ChangeTaskRank | /ChangeTaskRank | POST | HJ_ENERGY_TASK_CONFIG_EDIT | 修改任务权重 |
| UpdateTaskDetail | /UpdateTaskDetail | POST | HJ_ENERGY_TASK_CONFIG_EDIT | 保存/更新任务详情 |

### 4. 任务进度

| 接口 | 路径 | 方法 | 权限 | 功能 |
|------|------|------|------|------|
| GetTaskProgressList | /GetTaskProgressList | POST | HJ_ENERGY_TASK_PROGRESS_LIST | 查询任务进度列表 |
| GetTaskAuditList | /GetTaskAuditList | POST | HJ_ENERGY_TASK_PROGRESS_LIST | 查询审核任务列表 |
| ExportTaskAuditList | /ExportTaskAuditList | GET | HJ_ENERGY_TASK_PROGRESS_LIST_EXPORT | 导出审核列表 |
| GetTaskProgressDetail | /GetTaskProgressDetail | POST | HJ_ENERGY_TASK_PROGRESS_LIST | 查询任务进度明细 |
| AuditTaskProgress | /AuditTaskProgress | POST | HJ_ENERGY_TASK_AUDIT_STATUS | 审核任务 |

### 5. 兑换订单

| 接口 | 路径 | 方法 | 权限 | 功能 |
|------|------|------|------|------|
| GetExchangeOrderList | /GetExchangeOrderList | POST | HJ_ENERGY_TASK_EXCHANGE_LIST | 兑换订单列表 |
| ExportExchangeOrderList | /ExportExchangeOrderList | GET | HJ_ENERGY_TASK_EXCHANGE_LIST_EXPORT | 导出兑换订单列表 |

### 6. 绿能明细

| 接口 | 路径 | 方法 | 权限 | 功能 |
|------|------|------|------|------|
| GetEnergyList | /GetEnergyList | POST | HJ_ENERGY_TASK_ENERGY_DETAIL_LIST | 绿能明细列表 |
| ExportEnergyList | /ExportEnergyList | GET | HJ_ENERGY_TASK_ENERGY_DETAIL_LIST_EXPORT | 导出绿能明细列表 |

### 7. 碳明细

| 接口 | 路径 | 方法 | 权限 | 功能 |
|------|------|------|------|------|
| GetCarbonList | /GetCarbonList | POST | HJ_ENERGY_TASK_CARBON_LIST | 碳明细列表 |
| ExportCarbonList | /ExportCarbonList | GET | HJ_ENERGY_TASK_CARBON_LIST_EXPORT | 导出碳明细列表 |
| CarbonRetry | /CarbonRetry | POST | HJ_ENERGY_TASK_CARBON_RETRY | 发碳重试 |

### 8. 绿能账户

| 接口 | 路径 | 方法 | 权限 | 功能 |
|------|------|------|------|------|
| GetUserEnergyList | /GetUserEnergyList | POST | HJ_ENERGY_TASK_USER_ENERGY | 绿能账户列表 |
| ExportUserEnergyList | /ExportUserEnergyList | GET | HJ_ENERGY_TASK_USER_ENERGY_EXPORT | 导出绿能账户列表 |
| ExportUserEnergyListV2 | /ExportUserEnergyListV2 | POST | HJ_ENERGY_TASK_USER_ENERGY_EXPORT | 导出绿能账户列表V2 |
| ModifyEnergyByID | /ModifyEnergyByID | POST | HJ_ENERGY_TASK_USER_ENERGY_MODIFY | 管理员手动调整绿能 |

## 核心参数说明

### 通用请求参数

- `mallID`: 商场ID (必需)
- `pageIndex`: 页码 (从1开始，不能为0)
- `pageSize`: 每页条数

### 任务列表查询 (GetTaskListRequest)

详细参数说明见 [api-details.md](references/api-details.md)

### 任务进度查询 (GetTaskProgressListRequest)

详细参数说明见 [api-details.md](references/api-details.md)

### 审核任务 (AuditTaskProgressRequest)

- `id`: 任务进度ID
- `auditStatus`: 审核状态 (1=通过, 2=拒绝)
- `rejectReason`: 拒绝原因

## 动态配置

### 方式1: 环境变量 (推荐)

```bash
# Windows
set HJ_ENERGY_DOMAIN=https://test-mp.xxx.com
set HJ_ENERGY_SESSION=mp_session=xxx

# Linux/Mac
export HJ_ENERGY_DOMAIN=https://test-mp.xxx.com
export HJ_ENERGY_SESSION=mp_session=xxx
```

### 方式2: 配置文件

在项目根目录创建 `.env` 文件：

```
HJ_ENERGY_DOMAIN=https://test-mp.xxx.com
HJ_ENERGY_SESSION=mp_session=xxx
```

### 方式3: 命令行参数

```bash
python scripts/api_client.py -d test -s "mp_session=xxx" -a get_task_list -p "{\"mallID\": 1001}"
```

## 使用示例

### Python调用示例

```python
from api_client import HuiJuEnergyAPIClient

# 初始化客户端
client = HuiJuEnergyAPIClient(
    domain="https://test-mp.xxx.com",
    cookie="mp_session=xxx"
)

# 查询任务列表
result = client.get_task_list(mall_id=1001, page_index=0, page_size=20)
print(result)

# 审核任务
result = client.audit_task_progress(
    id=12345,
    audit_status=1,
    reject_reason=""
)
```

### 命令行调用

```bash
# 查询任务进度列表
python scripts/api_client.py -d test -s "mp_session=xxx" -a get_task_progress_list -p "{\"mallID\": 1001, \"pageIndex\": 0}"

# 导出审核列表
python scripts/api_client.py -d test -s "mp_session=xxx" -a export_task_audit_list -p "{\"mallID\": 1001}"

# 审核任务
python scripts/api_client.py -d test -s "mp_session=xxx" -a audit_task_progress -p "{\"id\": 12345, \"auditStatus\": 1}"
```

### 重要：Windows命令行参数传递问题

在Windows命令行（PowerShell/CMD）中调用API传递JSON参数时，`{}`、`""`等特殊符号会导致解析失败。以下是经过实测验证的解决方案：

#### 方案1：单引号包裹JSON（推荐 ⭐）

PowerShell 和 Bash 环境最简洁有效的方案：

```powershell
# PowerShell/Bash 环境
curl -X POST "https://mp-t.mallcoo.cn/api/customv3/HJEnergy/GetTaskList" `
  -H "Content-Type: application/json" `
  -H "Cookie: mp_session=FDFF0D7956CA3721F77E34FA513BC0897B47522357919A4EC2E8EF85F68F85233C9678A50FF9E1CC14608FD5488B478DC1CCE25A73506FC5" `
  -d '{"pageIndex":1,"pageSize":20,"mallID":10232}'
```

```bash
# Linux/Mac Bash 环境
curl -X POST 'https://mp-t.mallcoo.cn/api/customv3/HJEnergy/GetTaskList' \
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
curl -X POST "https://mp-t.mallcoo.cn/api/customv3/HJEnergy/GetTaskList" `
  -H "Content-Type: application/json" `
  -H "Cookie: mp_session=xxx" `
  -d @request.json
```

#### 方案3：Python代码直接调用（推荐用于脚本）

避免命令行转义问题，直接编写Python脚本调用：

```python
import requests
import json

# 配置参数
DOMAIN = "https://mp-t.mallcoo.cn/api/customv3"
SESSION = "mp_session=FDFF0D7956CA3721F77E34FA513BC0897B47522357919A4EC2E8EF85F68F85233C9678A50FF9E1CC14608FD5488B478DC1CCE25A73506FC5"
MALL_ID = 10232

# 调用接口 - 以查询任务列表为例
url = f"{DOMAIN}/HJEnergy/GetTaskList"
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

## API详细文档

详细接口参数和响应结构请参考 [api-details.md](references/api-details.md)