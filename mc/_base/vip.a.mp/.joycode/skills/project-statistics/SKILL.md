---
name: project-statistics
description: 统计项目相关数据，从四个维度统计Net文件数、Net行数、Java文件数、Java行数。当用户需要统计项目代码行数、文件数量，或者生成项目统计数据报告时使用此skill。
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

### 1. 确定项目路径

根据用户提供的路径，确定统计的目录：
- Net文件路径: `source/Mc.MemberPro.MP/Mc.MemberPro.MP.WebSite/Views`
- Net静态资源路径: `source/Mc.MemberPro.MP/Mc.MemberPro.MP.WebSite/wwwroot/assets/scripts`
- Java文件路径: `src/templates`
- Java静态资源路径: `public/assets/scripts`

### 2. 执行统计脚本

使用 bundled script `scripts/statistics.py` 执行统计：

```bash
python3 scripts/statistics.py <workspace_path>
```

脚本会输出四个维度的统计数据。

### 3. 生成统计文档

根据统计结果生成 Markdown 格式的统计文档，包含：
- 统计维度说明
- 统计数据表格
- 统计路径说明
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
- **Java行数**：前端public目录的总行数

## 统计数据

| 维度 | 数值 | 备注 |
|------|------|------|
| Net文件数 | XX | Views目录文件数 |
| Net行数 | XX,XXX | Views(XXX) + wwwroot(XXX) |
| Java文件数 | XX | src/templates文件数 |
| Java行数 | XXX,XXX | public目录行数 |

## 统计路径说明

- **Net文件路径**: `source/Mc.MemberPro.MP/Mc.MemberPro.MP.WebSite/Views`
- **Net静态资源路径**: `source/Mc.MemberPro.MP/Mc.MemberPro.MP.WebSite/wwwroot`
- **Java文件路径**: `src/templates`
- **Java静态资源路径**: `public/assets/scripts`

## 统计时间

统计时间: YYYY-MM-DD
```

## bundled Resources

- `scripts/statistics.py` - Python统计脚本，用于快速统计项目数据