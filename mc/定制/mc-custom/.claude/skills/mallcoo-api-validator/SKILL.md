---
name: mallcoo-api-validator
description: Use when testing or validating Mallcoo customV3 API endpoints via curl — covers request format, response structure validation, CRUD lifecycle testing, and data anomaly detection for any GH/BFC/CDDYC module. Triggers include "测试接口", "校验数据", "接口自测", "自行测试", "验证接口", or when given test credentials (MallID + Token).
---

# Mallcoo customV3 API 校验规范

## 概述

Mallcoo 后端接口均采用 customV3 格式：POST + JSON body，统一响应结构 `{m, e, d:{bizCode, msg, data}}`。本 skill 定义完整测试流程：请求构建 → 响应校验 → CRUD 生命周期 → 数据异常检测。

## 请求格式

```bash
curl -s -X POST http://localhost:PORT/MODULE/MethodName \
  -H "Content-Type: application/json" \
  -d '{
    "MallID": 10232,
    "Header": {
      "Token": "TOKEN_VALUE",
      "systemInfo": { "model": "iPhone 12/13 (Pro)", "SDKVersion": "3.8.10" }
    }
  }'
```

**关键字段：**
| 字段 | 说明 |
|------|------|
| `MallID` | 大写，商场 ID（光环集团=10232）|
| `Header.Token` | 登录 Token，格式 `xxxxx,memberid` |
| 业务参数 | 与 Header 同级放在根节点 |

**端口说明：**
- C 端（面向小程序）：`8082`（`mc-custom-host-api`）
- 运营后台：`8081`（`mc-custom-host-mp`）

## 响应校验规则

```python
# 标准校验逻辑（Python 伪代码）
def validate_response(res):
    assert res['m'] == 1,            # HTTP 层成功
    assert res['d']['bizCode'] == 1, # 业务层成功（必须用 bizCode，不用 m）
    data = res['d']['data']          # 实际业务数据
    return data
```

**快速校验（命令行）：**
```bash
# 一行校验 bizCode + 打印 data
curl -s -X POST URL -H "Content-Type: application/json" -d BODY | \
  python3 -c "
import json,sys
r=json.load(sys.stdin)
ok = r.get('m')==1 and r.get('d',{}).get('bizCode')==1
print('✓ OK' if ok else '✗ FAIL:', r.get('d',{}).get('msg',''))
print(json.dumps(r.get('d',{}).get('data'), ensure_ascii=False, indent=2))
"
```

## 测试工作流

```
读接口 → 无副作用接口先测 → 需登录接口 → CRUD 生命周期 → 数据异常检查 → 清理测试数据
```

### 1. 无副作用接口（GET 类）

先测列表/详情/配置类接口，校验：
- `bizCode === 1`
- `data.list` 为数组（非 null）
- 数组元素包含预期字段（id、name 等）

### 2. CRUD 生命周期测试

```bash
# Step1: 新增（用独特前缀标记测试数据）
NAME="__AutoTest_$(date +%s)"
curl ... -d "{..., \"Name\": \"$NAME\"}"

# Step2: 查列表验证新增成功，取 ID
ID=$(curl ... | python3 -c "import json,sys; l=json.load(sys.stdin)['d']['data']['list']; print(next(x['id'] for x in l if '$NAME' in x['name']))")

# Step3: 查详情验证字段完整
curl ... -d "{..., \"PetId\": $ID}"

# Step4: 删除测试数据（必须！保持测试环境干净）
curl ... -d "{..., \"PetId\": $ID}"

# Step5: 验证删除
curl ... | python3 -c "import json,sys; ids=[x['id'] for x in json.load(sys.stdin)['d']['data']['list']]; print('已删除' if $ID not in ids else '删除失败!')"
```

### 3. 数据异常检查

| 检查项 | 命令 |
|--------|------|
| 字段是否为 ID 而非名称 | `json.dumps(data, ensure_ascii=False)` 直接目视 |
| 列表排序是否正确 | 检查 sort/createTime 字段 |
| 关联字段一致性 | breedId vs breedName 是否匹配 |
| 测试数据污染 | 检查 name 中是否有 `哈哈`、`test`、`小米` 等无意义值 |

## 光环宠物模块快速参考

**端点前缀：** `http://localhost:8082/GHPet/`

| 接口 | 参数 | 需登录 | data 结构 |
|------|------|--------|-----------|
| `GetBreedList` | 无 | 否 | `{list:[{id,name,type,sort}]}` |
| `GetTagList` | 无 | 否 | `{list:[{id,name}]}` |
| `GetAgreement` | 无 | 否 | `{title,content}` |
| `GetPetList` | 无 | 是 | `{list:[{id,name,breedName,type,gender,birthday,avatar,status,createTime}]}` |
| `GetPetDetail` | `PetId:number` | 是 | `{id,name,breedId,breedName,type,gender,birthday,weight?,avatar,status,tags:[]}` |
| `SavePet` | `Name,BreedId?,BreedName,Type,Avatar` | 是 | `true` |
| `DeletePet` | `PetId:number` | 是 | `true` |

**已知数据异常：**
- `GetPetDetail.tags` 当前返回 ID 字符串而非 tag 名称（待后端修复）
- 品种名 "小米"、"大猫" 等为测试数据，非正式品种

## 常见错误

| 现象 | 原因 | 修复 |
|------|------|------|
| HTTP 405 | 用了 GET 请求 | 改为 POST |
| `bizCode: -1, msg: "未登录"` | Token 无效或过期 | 更新 Token |
| `bizCode: -1, msg: "商场不存在"` | MallID 用了小写 `mallId` | 改用 `MallID` |
| JSON 解析失败 | 服务未启动 | 检查 Java 11 启动，端口 8082 |
| `data: null` | 业务逻辑返回空 | 检查 bizCode 和 msg |
| pymongo 查数量=0 | MallID 用了字符串 | 改用整数 `MALL_ID`，不要 `str(MALL_ID)` |

## MongoDB 字段约定（GHPet 模块实测）

| 集合 | MallID 类型 | 删除方式 | 有效记录查询条件 |
|------|------------|---------|----------------|
| GHPetInfo | **int** | `IsDel=true`（系统统一逻辑删除） | `Status=1, IsDel=false` |
| GHPetBreed | **int** | `IsDel=true` | `Status=1, IsDel=false` |
| GHPetTag | **int** | `IsDel=true` | `Status=1, IsDel=false, IsEnable=1` |
| GHPetAgreement | **int** | `IsDel=true` | `IsDel=false` |

**Python pymongo 查询示例：**
```python
# 正确：MallID 用整数
db['GHPetInfo'].find_one({'MallID': 10232, 'Name': name})

# 错误：字符串会查不到任何记录
db['GHPetInfo'].find_one({'MallID': '10232', ...})  # ❌

# 删除后验证：检查 IsDel=True（系统统一逻辑删除字段）
doc = db['GHPetInfo'].find_one({'MallID': 10232, 'Name': name})
assert doc['IsDel'] == True  # ✓ 逻辑删除标志
```

**完整测试脚本：** `mc-custom/tests/test_gh_pet.py`（24 个用例，覆盖 dog/cat/other 三类型 + DB 核对）
