---
name: dev-config-usage
description: Use when reading developer-managed key-value config in mc-custom Service layer — such as tag IDs, third-party credentials, feature switches, or any runtime parameter that should not be hardcoded. Also use when the default value of a business parameter needs central control without code deployment.
---

# 研发配置使用规范（MallExtentionConfig）

## 概述

`getExtConfig` 是 `ServiceBase` 提供的研发配置读取方法，从 Mallcoo 内部配置服务按 `(MallID, ConfigKey)` 获取字符串值，内置 5 分钟 Guava 缓存。**禁止在代码中硬编码业务参数（标签 ID、开关值、外部接口凭证等），统一通过研发配置读取。**

## 写入配置（测试环境初始化）

### 方式一：脚本批量初始化（推荐）

使用 `init-dev-config.sh` 一次性写入项目所需的全部配置：

```bash
export COOKIE="<MP后台登录后的完整 Cookie>"
./init-dev-config.sh <mallId>

# 示例
export COOKIE="JSESSIONID=xxx; mp_session=yyy"
./.claude/skills/dev-config-usage/init-dev-config.sh 10232
```

**新增配置项时**，只需在脚本的 `CONFIGS` 数组中追加一行：

```bash
declare -a CONFIGS=(
  "GH_Pet_TagId|9677|宠物主人标签 ID（测试环境）"
  "GH_SomeOtherKey|value|说明"   # ← 新增
)
```

### 方式二：MP 后台接口（单条写入）

```
POST /Common/AddMallExtentionConfig
```

```json
{
  "mallID": 10232,
  "configKey": "GH_Pet_TagId",
  "configValue": "9677",
  "description": "宠物主人标签 ID（测试环境）"
}
```

操作人字段由服务端从登录态自动填充，无需传入。

---

## 调用方式

```java
// Service 继承 ServiceBase 后直接调用，无需注入任何 Bean

// 1. 读取字符串
String value = getExtConfig(mallId, "GH_Pet_TagId");

// 2. 读取并转换（含默认值）
Long tagId = getExtConfig(mallId, "GH_Pet_TagId", v -> v == null ? null : Long.parseLong(v));

// 3. 读取 JSON 对象
String json = getExtConfig(mallId, "GH_Some_Config");
JSONObject obj = JSON.parseObject(json);
```

## Key 命名规范

```
{项目缩写}_{模块}_{参数名}
```

| 示例 | 说明 |
|------|------|
| `GH_Pet_TagId` | 光环宠物模块 - 宠物标签 ID |
| `IFC_StafferCard_Config` | IFC 员工卡配置（`cardTypeID|stafferCardTypeID` 格式） |
| `SN_Company_Code` | 苏宁公司编码 |

## 典型场景：标签 ID 读取

```java
// ❌ 禁止硬编码
private static final Long PET_TAG_ID = 26141L;

// ✅ 正确：从研发配置读取
private Long getPetTagId(Long mallId) {
    return getExtConfig(mallId, "GH_Pet_TagId", v -> {
        if (v == null || v.isBlank()) return null;
        return Long.parseLong(v.trim());
    });
}

// 调用处
Long tagId = getPetTagId(mallId);
if (tagId == null) return;  // 未配置则跳过
addMemberTag(mallId, mallcardId, tagId);
```

## 常见错误

| 错误 | 修正 |
|------|------|
| `getExtConfig(mallId, key)` 返回 `null` 未处理 → NPE | 使用带 `Function` 参数的重载，指定默认值 |
| 将同一 Key 用于多个商场的不同语义 | Key 按商场缩写隔离，如 `GH_Pet_TagId` vs `BFC_Pet_TagId` |
| 在 Controller 层调用 `getExtConfig` | 仅在 Service 层调用，Controller 不继承 ServiceBase |
| 直接注入 `CustomExtConfigClient` 处理简单 key-value | 优先用 `ServiceBase.getExtConfig`，直接注入仅用于复杂 JSON 场景 |

## 与后台可配置项的区别

| | 研发配置（MallExtentionConfig） | UI 配置表（UIConfigTable） |
|---|---|---|
| 维护方 | 研发人员 | 后台运营 |
| 数据源 | Mallcoo 配置服务（HTTP） | MongoDB `UIConfigTable` |
| 读取方式 | `getExtConfig(mallId, key)` | 注入 `ConfigTableService.getConfig()` |
| 适用场景 | 标签 ID、外部凭证、开关 | 运营可编辑的文案、规则、图片 |
