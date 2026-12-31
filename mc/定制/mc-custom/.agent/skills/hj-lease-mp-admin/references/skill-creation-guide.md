# Skill创建经验总结 - 可复用提示词工程

## 创建流程概览

```
1. 理解业务需求 → 2. 梳理接口代码 → 3. 设计Skill结构 → 4. 实现调用能力 → 5. 打包发布
```

---

## 一、理解业务需求

### 提示词模板
```
梳理理解 {模块名}/{功能名} 的相关MP后台接口，生成一个Skill，提供给外部调用，
例如openclaw，可以方便用户直接通过对话的形式操作{功能名}后台的相关功能
```

### 需要了解的内容
- 所属模块 (如: mc-custom-host-mp)
- 功能名称 (如: 荟聚物品租借)
- 涉及的数据模型 (物品、订单等)
- 核心业务流程

---

## 二、梳理接口代码

### 需要阅读的关键文件

| 文件类型 | 说明 | 查找方式 |
|---------|------|----------|
| Controller | 接口入口、路径、权限 | grep "Controller" |
| Service | 业务逻辑实现 | grep "Service" |
| Request/Response | 请求参数结构 | grep "Request" |
| Enum | 状态/类型枚举 | grep "Enum" |
| PermissionList | 权限标识 | grep "HJ_LEASE" |

### 接口梳理清单

```markdown
## 接口清单

### 1. {功能模块1}
| 接口 | 路径 | 方法 | 权限 | 功能 |
|------|------|------|------|------|
| xxx | /xxx | POST | PERM_XXX | 功能描述 |

### 2. {功能模块2}
...
```

---

## 三、设计Skill结构

### 标准目录结构
```
skill-name/
├── SKILL.md              # 主技能文件 (必需)
│   ├── name:             # 技能名称 (kebab-case)
│   └── description:      # 触发描述 (包含场景、用途)
├── references/           # 参考文档 (可选)
│   └── api-details.md   # 详细API说明
├── scripts/              # 可执行脚本 (可选)
│   └── api_client.py    # 接口调用客户端
└── assets/               # 静态资源 (可选)
```

### SKILL.md 核心内容

```yaml
---
name: skill-name
description: |
  {功能名}MP后台管理接口集成Skill。支持{业务描述}。
  包括：(1) {功能点1} (2) {功能点2}。
  当用户需要操作{功能名}后台功能时使用此Skill，如{使用场景}
---
```

---

## 四、实现外部调用能力

### 1. 环境配置支持

```python
# 默认环境域名
DEFAULT_DOMAINS = {
    "dev": "https://dev-mp.xxx.com",
    "test": "https://test-mp.xxx.com",
    "prod": "https://mp.xxx.com"
}
```

### 2. 鉴权配置支持

```python
# Cookie鉴权
self.session.headers.update({
    "Cookie": cookie  # mp_session=xxx
})
```

### 3. 动态参数支持

```python
# 环境变量方式
os.environ.get("HJ_LEASE_DOMAIN")
os.environ.get("HJ_LEASE_SESSION")

# 命令行参数
parser.add_argument("--domain", "-d")
parser.add_argument("--cookie", "-c")
```

### 4. 参数自动转换

```python
# snake_case → camelCase
def _convert_params(params):
    mapping = {
        "item_id": "id",
        "order_status": "orderStatus",
        # ...
    }
```

---

## 五、自然语言调用示例

在Skill中提供用户可能说的自然语言示例：

| 用户意图 | 接口 | 参数 |
|---------|------|------|
| "查询所有待归还的订单" | get_lease_order_list | {"order_status": 6} |
| "上架物品" | change_lease_item_status | {"status": 1} |
| "导出本月订单" | export_lease_order_list | {"time_start": "2024-01-01"} |

---

## 六、验证与打包

```bash
# 验证Skill
python skill-creator/scripts/quick_validate.py .agent/skills/skill-name

# 打包Skill
python skill-creator/scripts/package_skill.py .agent/skills/skill-name
```

---

## 七、常见问题处理

### 1. 编码问题
```python
# 读写文件时指定UTF-8
with open(path, 'w', encoding='utf-8', newline='\n') as f:
    f.write(content)
```

### 2. 验证脚本编码
```python
# 修改 quick_validate.py
content = skill_md.read_text(encoding='utf-8')
```

### 3. YAML frontmatter格式
```yaml
---
name: hj-lease-mp-admin
description: 简洁的描述，避免使用< >角括号
---
```

---

## 快速创建新Skill的提示词模板

```
请帮我创建一个Skill，名称为 {skill-name}，用于 {功能描述}。

需要包含：
1. 业务功能：
   - 模块: {module-name}
   - Controller: {Controller路径}
   - 接口列表: {接口1}, {接口2}...

2. 外部调用能力：
   - 支持多环境: dev/test/prod
   - 鉴权方式: {Cookie/Token等}
   - 动态参数: 支持环境变量/命令行传入

3. 目录结构：
   - SKILL.md: 主文件
   - references/: API详细文档
   - scripts/: 调用客户端脚本