# 权限点管理 Skill

## 触发条件

新增功能模块需要在权限平台注册权限点时调用。

---

## 使用方式

执行时需要用户提供目标环境的 Cookie。每次操作前提示：

> 请提供 Cookie（浏览器开发者工具 → Network → 任意请求 → Request Headers → Cookie）
> 测试环境：mp-t.mallcoo.cn　　生产环境：mp.mallcoo.cn

所有操作通过 `permission_manager.py` 执行，禁止直接用 curl 拼接中文参数（Windows 下编码不可靠会导致乱码）。

---

## 固化脚本

脚本位于 `scripts/` 目录，使用 Python 3 实现（无额外依赖）。

### 查询现有权限结构

```python
python3 scripts/query_permissions.py <HOST> <COOKIE>
# 示例: python3 scripts/query_permissions.py mp-t.mallcoo.cn 'mp_session=xxx;login_param=xxx'
## 命令速查

```bash
# 查询权限结构（确认分组 ID）
python permission_manager.py query <host> "<cookie>"

# 创建权限分组（商场分组不存在时）
python permission_manager.py create-group <host> "<cookie>" "<分组名>"

# 创建单个权限点
python permission_manager.py create <host> "<cookie>" <parent_id> "<name>" "<desc>"

# 更新权限点名称/描述
python permission_manager.py update <host> "<cookie>" <id> "<name>" "<desc>" [parent_id]
>>>>>>> a06d5fe20607b5fd401a5da0fa81349aec501ae5
```

脚本路径：`.claude/skills/permission-management/permission_manager.py`

---

## 典型操作流程

```python
python3 scripts/create_group.py <HOST> <COOKIE> <商场名称>
# 成功后再运行 query_permissions.py 确认新分组 ID
```

### 批量创建权限点

修改 `scripts/create_permissions.py` 顶部的 `ITEMS` 列表，然后执行：

```python
python3 scripts/create_permissions.py <HOST> <COOKIE> <PARENT_ID>
# PARENT_ID: 商场分组 ID（从 query_permissions.py 获取）
# 返回: m=1 成功 | m=521 已存在（跳过）
```

### 更新权限点描述

```python
python3 scripts/update_permission.py <HOST> <COOKIE> <ID> <NAME> <DESC> <PARENT_ID>
```
```bash
# 1. 查询确认商场分组是否存在
python permission_manager.py query mp-t.mallcoo.cn "mp_session=xxx"

# 2. 不存在则创建分组，再次 query 获取新分组 ID
python permission_manager.py create-group mp-t.mallcoo.cn "mp_session=xxx" "新嘉中心"

# 3. 批量创建权限点（逐条执行或在脚本中循环）
python permission_manager.py create mp-t.mallcoo.cn "mp_session=xxx" 5821 "XJZX_QRUpgradeConfig" "QR升级配置-列表查看"
python permission_manager.py create mp-t.mallcoo.cn "mp_session=xxx" 5821 "XJZX_QRUpgradeConfig_Edit" "QR升级配置-编辑"
python permission_manager.py create mp-t.mallcoo.cn "mp_session=xxx" 5821 "XJZX_QRUpgradeRecord" "QR升级记录-列表查看"
python permission_manager.py create mp-t.mallcoo.cn "mp_session=xxx" 5821 "XJZX_QRUpgradeRecord_Export" "QR升级记录-导出"
```

返回码：`[OK]` 成功，`[SKIP]` 已存在，`[ERR]` 异常。
>>>>>>> a06d5fe20607b5fd401a5da0fa81349aec501ae5

---

## API 说明

| 接口 | 方法 | 用途 |
|------|------|------|
| `/api/pmsn/permission/permissions/structure` | POST | 查询权限树（传 `{"siteIds":[76]}`）|
| `/api/pmsn/permission/insert` | POST | 创建分组或权限点 |
| `/api/pmsn/permission/update/{id}` | POST | 更新 name/desc |

**siteId=76**：mc-custom 定制后台应用 ID，固定值。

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

### 新嘉中心 QR升级

| code | desc | 测试 ID | 生产 ID |
|------|------|--------|--------|
| XJZX_QRUpgradeConfig | QR升级配置-列表查看 | 5822 | 5338 |
| XJZX_QRUpgradeConfig_Edit | QR升级配置-编辑 | 5823 | 5339 |
| XJZX_QRUpgradeRecord | QR升级记录-列表查看 | 5824 | 5340 |
| XJZX_QRUpgradeRecord_Export | QR升级记录-导出 | 5825 | 5341 |

测试分组：新嘉中心 groupId=5821　　生产分组：新嘉中心 groupId=5337

### 荟聚月租车协议授权

| code | desc | 测试 ID | 生产 ID |
|------|------|--------|--------|
| HJ_Month_Car_Agreement_Auth_List | 月租车-协议授权列表 | 5826 | 5342 |
| HJ_Month_Car_Agreement_Auth_Export | 月租车-协议授权导出 | 5827 | 5343 |

测试分组：荟聚相关定制 groupId=3843　　生产分组：荟聚定制 groupId=3629
### 新天地V3 会员权益管理

| code | desc | 测试 ID | 生产 ID |
|------|------|--------|--------|
| XTD3RightsView | 会员权益-列表查看 | 5872 | 5371 |
| XTD3RightsManage | 会员权益-增删改 | 5873 | 5372 |
| XTD3RightsCategoryManage | 权益分类-增删改 | 5874 | 5373 |
| XTD3RightsGlobalConfigManage | 全局配置-增删改 | 5875 | 5374 |

测试分组：新天地定制 groupId=3741　　生产分组：新天地定制 groupId=3490

### 身份展示配置

| code | desc | 测试 ID | 生产 ID |
|------|------|--------|--------|
| IdentityDisplayConfig | 身份展示配置 | 6065 | 待注册 |

测试分组：珠光集团 groupId=5633
