# SearchReq 拼接配置说明

## 概览
本文档说明 SearchReq 拼接配置文件的格式和使用方法，用于在查询绑车信息时动态生成链路日志查询的 SearchReq 参数。

## 配置文件位置
`assets/search-req-config.json`

## 配置文件结构

### 字段说明

#### description
- **类型**：字符串
- **描述**：配置文件的描述信息
- **示例**：`"链路日志查询 SearchReq 拼接配置模板"`

#### version
- **类型**：字符串
- **描述**：配置文件的版本号
- **示例**：`"1.0.0"`

#### url
- **类型**：字符串
- **描述**：链路日志查询的接口 URL 筛选条件
- **用途**：用于筛选特定接口的链路日志
- **示例**：`"/api/park/UserQuery/GetUserBindCarInfo"`

#### system_id
- **类型**：字符串
- **描述**：系统 ID 筛选条件
- **用途**：用于筛选特定系统的链路日志
- **示例**：`"park.api.mallcoo.cn"`

#### search_req_template
- **类型**：字符串
- **描述**：SearchReq 拼接模板
- **格式**：使用 `{字段名}` 作为占位符，实际查询时会替换为对应字段的值
- **示例**：`"{PlateNo}"`（直接使用车牌号作为 SearchReq）

#### field_mappings
- **类型**：对象
- **描述**：字段映射定义
- **用途**：定义哪些字段可以从绑车信息中提取，以及如何映射到 SearchReq 模板

每个字段映射包含：
- **source_field**：源字段名（绑车信息中的字段名）
- **description**：字段描述
- **required**：是否必需

#### examples
- **类型**：数组
- **描述**：配置示例
- **用途**：提供不同场景下的拼接示例

## 使用方法

### 步骤 1：读取配置文件
```python
import json

with open('assets/search-req-config.json', 'r', encoding='utf-8') as f:
    config = json.load(f)
```

### 步骤 2：从绑车信息中提取字段值
```python
# 假设 binding_info 是从 get_vehicle_binding.py 获取的绑车信息
binding_info = {
    "PlateNo": "京A12345",
    "UID": 1777569,
    "Mobile": "13800138000"
}

# 提取字段值
field_values = {}
for field_name, field_config in config["field_mappings"].items():
    source_field = field_config["source_field"]
    field_values[field_name] = binding_info.get(source_field, "")
```

### 步骤 3：动态拼接 SearchReq
```python
# 使用模板拼接
search_req_template = config["search_req_template"]
search_req = search_req_template.format(**field_values)

# 示例：
# 模板："{PlateNo}"
# 字段值：{"PlateNo": "京A12345"}
# 输出: "京A12345"
```

### 步骤 4：调用链路日志查询
```bash
python /workspace/projects/link-log-query/scripts/get_link_log.py \
  --mall_id 10008 \
  --url "/BindCar/BindCar" \
  --system_id "park.api.mallcoo.cn" \
  --search_req "京A12345" \
  --api_url "YOUR_LINK_LOG_API_URL"
```

## 完整示例

### 示例 1：查询绑车信息并联动查询链路日志

```bash
# 步骤 1：查询绑车信息
python /workspace/projects/vehicle-binding-troubleshoot/scripts/get_vehicle_binding.py \
  --mall_id 10008 \
  --uid 1777569

# 假设返回的绑车信息包含：
# {
#   "bind_car_list": [
#     {"PlateNo": "京A12345"},
#     {"PlateNo": "京B67890"}
#   ]
# }

# 步骤 2：根据配置文件生成 SearchReq
# 对于车牌 "京A12345"：
# SearchReq = "京A12345"（直接使用车牌号）

# 步骤 3：查询链路日志
python /workspace/projects/link-log-query/scripts/get_link_log.py \
  --mall_id 10008 \
  --url "/BindCar/BindCar" \
  --system_id "park.api.mallcoo.cn" \
  --search_req "京A12345" \
  --api_url "YOUR_LINK_LOG_API_URL"
```

### 示例 2：自定义配置

如果需要自定义 SearchReq 拼接规则，可以修改配置文件：

```json
{
  "search_req_template": "{PlateNo}",
  "field_mappings": {
    "PlateNo": {
      "source_field": "PlateNo",
      "description": "车牌号",
      "required": true
    }
  }
}
```

拼接结果：`"京A12345"`（直接使用车牌号）

## 注意事项
- 模板中的占位符 `{字段名}` 必须在 field_mappings 中定义
- 如果字段值不存在，会替换为空字符串
- 可以根据实际需求修改模板格式和字段映射
- 配置文件支持多场景示例，便于理解和使用

## 配置文件维护
- 当绑车信息字段发生变化时，需要同步更新 field_mappings
- 当链路日志查询需求变化时，可以调整 search_req_template
- 建议保留配置文件的版本号，便于追踪变更
