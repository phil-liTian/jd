<!--
 * @Author: phil
 * @Date: 2026-04-21 19:42:37
-->
---
name: project-statistics
description: 统计项目相关数据，从四个维度统计Net文件数、Net行数、Java文件数、Java行数。当用户需要统计项目代码行数、文件数量，或者生成项目统计数据报告时使用此skill。使用时会主动询问使用者net文件路径、net静态资源路径、java文件路径、java静态资源路径等关键路径信息。一个一个询问。
metadata:
  short-description: 项目代码统计数据生成工具
---

# Project Statistics

用于统计项目相关数据的skill，从四个维度生成统计数据：
- **Net文件数**：后端Views目录中的文件数量
- **Net行数**：后端Views目录 + wwwroot目录的总行数
- **Java文件数**：前端src/templates目录中的文件数量
- **Java行数**：前端public目录的总行数

## 使用场景

当用户需要：
- 统计项目代码行数
- 生成项目统计数据报告
- 了解项目代码规模
- 创建项目统计文档

## 执行步骤

### 1. 路径确认阶段

技能会逐个询问以下路径信息：

1. **Net文件路径**（后端Views目录）：
   - 默认：`Mallcoo.Promotion/source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite/Views`
   - 询问："请提供Net文件路径（后端Views目录），默认为 Mallcoo.Promotion/source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite/Views，直接回车使用默认值："

2. **Net静态资源路径**（后端wwwroot目录）：
   - 默认：`Mallcoo.Promotion/source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite/wwwroot/assets/scripts`
   - 询问："请提供Net静态资源路径（后端wwwroot目录），默认为 Mallcoo.Promotion/source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite/wwwroot/assets/scripts，直接回车使用默认值："

3. **Java文件路径**（前端templates目录）：
   - 默认：`src/templates`
   - 询问："请提供Java文件路径（前端templates目录），默认为 src/templates，直接回车使用默认值："

4. **Java静态资源路径**（前端public目录）：
   - 默认：`public/assets/scripts`
   - 询问："请提供Java静态资源路径（前端public目录），默认为 public/assets/scripts，直接回车使用默认值："

### 2. 执行统计脚本

使用 bundled script `scripts/statistics.py` 执行统计：

```bash
python3 scripts/statistics.py <workspace_path> <net_views_path> <net_wwwroot_path> <java_templates_path> <java_public_path>
```

### 3. 生成统计文档

根据统计结果生成 Markdown 格式的统计文档，包含：
- 统计维度说明
- 统计数据表格
- 统计路径说明（使用用户确认的实际路径）
- 统计时间

输出文件：`项目统计数据.md`

## 输出格式

```markdown
# 项目统计数据

## 统计维度说明

本统计文档从四个维度对项目进行数据统计：
- **Net文件数**：后端Views目录中的文件数量
- **Net行数**：后端Views目录 + wwwroot目录的总行数
- **Java文件数**：前端src/templates目录中的文件数量
- **Java行数**：前端src/templates目录 + public目录的总行数

## 统计数据

| 维度 | 数值 | 备注 |
|------|------|------|
| Net文件数 | XX | Views目录文件数 |
| Net行数 | XX,XXX | Views(XXX) + wwwroot(XXX) |
| Java文件数 | XX | templates文件数 |
| Java行数 | XXX,XXX | public目录行数 |

## 统计路径说明

- **Net文件路径**: `[用户确认的实际路径]`
- **Net静态资源路径**: `[用户确认的实际路径]`
- **Java文件路径**: `[用户确认的实际路径]`
- **Java静态资源路径**: `[用户确认的实际路径]`

## 统计时间

统计时间: YYYY-MM-DD
```

## bundled Resources

- `scripts/statistics.py` - Python统计脚本，支持自定义路径参数