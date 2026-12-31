# 权限点管理 Skill

## 触发条件

新增功能模块需要在权限平台注册权限点时调用。

---

## 使用方式

执行时需要用户提供目标环境的 Cookie。每次操作前提示：

> 请提供 Cookie（浏览器开发者工具 → Network → 任意请求 → Request Headers → Cookie）
> 测试环境：mp-t.mallcoo.cn　　生产环境：mp.mallcoo.cn

---

## 固化脚本

### 查询现有权限结构

```bash
#!/usr/bin/env bash
# 用法: ./query-permissions.sh <HOST> <COOKIE>
# 示例: ./query-permissions.sh mp-t.mallcoo.cn 'mp_session=xxx;login_param=xxx'
HOST=$1; COOKIE=$2
curl -s "https://$HOST/api/pmsn/permission/permissions/structure" \
  -H 'content-type: application/json' \
  -b "$COOKIE" \
  --data-raw '{"siteIds":[76]}' | python3 -c "
import json,sys
data = json.load(sys.stdin)
for g in data['d'][0]['group']:
    print(f'Group: {g[\"id\"]} | {g[\"name\"]}')
    for c in g.get('children', []):
        print(f'  {c[\"id\"]} | {c[\"name\"]} | {c[\"desc\"]}')
"
```

### 创建权限分组（商场不存在时）

```bash
#!/usr/bin/env bash
# 用法: ./create-group.sh <HOST> <COOKIE> <商场名称>
HOST=$1; COOKIE=$2; NAME=$3
curl -s "https://$HOST/api/pmsn/permission/insert" \
  -H 'content-type: application/json' \
  -b "$COOKIE" \
  --data-raw "{\"siteId\":76,\"name\":\"$NAME\",\"desc\":\"$NAME\"}"
# 返回 {"m":1} 表示成功，再运行 query-permissions.sh 确认新分组 ID
```

### 批量创建权限点

```bash
#!/usr/bin/env bash
# 用法: ./create-permissions.sh <HOST> <COOKIE> <PARENT_ID>
# PARENT_ID: 商场分组 ID（从 query-permissions.sh 获取）
# 修改下方 ITEMS 数组后执行
HOST=$1; COOKIE=$2; PARENT_ID=$3

ITEMS=(
  "GHPETView|宠物-列表查看"
  "GHPETExport|宠物-列表导出"
  "GHPETBreedManage|宠物-品种管理"
  "GHPETTagManage|宠物-标签管理"
  "GHPETAgreementEdit|宠物-协议编辑"
)

for item in "${ITEMS[@]}"; do
  NAME="${item%%|*}"; DESC="${item##*|}"
  RESP=$(curl -s "https://$HOST/api/pmsn/permission/insert" \
    -H 'content-type: application/json' \
    -b "$COOKIE" \
    --data-raw "{\"siteId\":76,\"name\":\"$NAME\",\"desc\":\"$DESC\",\"parentId\":$PARENT_ID}")
  echo "$NAME => $RESP"
  # m=1 成功 | m=521 已存在（跳过）
done
```

### 更新权限点描述

```bash
#!/usr/bin/env bash
# 用法: ./update-permission.sh <HOST> <COOKIE> <ID> <NAME> <DESC> <PARENT_ID>
HOST=$1; COOKIE=$2; ID=$3; NAME=$4; DESC=$5; PARENT_ID=$6
curl -s "https://$HOST/api/pmsn/permission/update/$ID" \
  -H 'content-type: application/json' \
  -b "$COOKIE" \
  --data-raw "{\"name\":\"$NAME\",\"desc\":\"$DESC\",\"parentId\":$PARENT_ID}"
```

---

## API 说明

| 接口 | 方法 | 用途 |
|------|------|------|
| `/api/pmsn/permission/permissions/structure` | POST | 查询权限树（传 `{"siteIds":[76]}`）|
| `/api/pmsn/permission/insert` | POST | 创建分组或权限点 |
| `/api/pmsn/permission/update/{id}` | POST | 更新 name/desc |

**siteId=76**：mc-custom 定制后台应用 ID，固定值。

返回码：`m=1` 成功，`m=521` name 已存在。

---

## 命名规范

- 权限点 name（code）：`{商场缩写}{模块}{操作}`，纯英文，PascalCase，例如 `GHPETView`
- 权限点 desc：`{模块}-{操作}`，中文，例如 `宠物-列表查看`
- 操作类型：`View`（列表查看）、`Export`（导出）、`Manage`（增删改）、`Edit`（编辑）、`Add`（新增）

---

## 已注册权限点记录

### 光环集团宠物管理

| code | desc | 测试 ID | 生产 ID |
|------|------|--------|--------|
| GHPETView | 宠物-列表查看 | 5816 | 5332 |
| GHPETExport | 宠物-列表导出 | 5817 | 5333 |
| GHPETBreedManage | 宠物-品种管理 | 5818 | 5334 |
| GHPETTagManage | 宠物-标签管理 | 5819 | 5335 |
| GHPETAgreementEdit | 宠物-协议编辑 | 5820 | 5336 |

测试分组：光环集团 groupId=5815　　生产分组：光环集团 groupId=5331
