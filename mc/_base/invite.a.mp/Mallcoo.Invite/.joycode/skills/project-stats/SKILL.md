---
name: project-stats
description: Use when统计项目文件数、代码行数、分析项目结构，或需要了解项目规模和代码分布时
---

# Project Stats

## Overview

使用Python脚本系统化地统计项目的文件数、代码行数，并按文件类型和目录分类汇总。

**核心原则：**自动化、准确性、可排除无关目录、跨平台兼容。

## When to Use

- 需要快速了解项目规模（文件数、代码行数）
- 分析项目代码分布（按文件类型、按目录）
- 评估项目复杂度
- 生成项目统计报告
- 代码审查前了解项目结构

**When NOT to use:**
- 只需要简单统计少量文件（直接用wc -l或类似工具）
- 需要详细的代码质量分析（应使用代码分析工具）

## Core Pattern

### 统计流程

```mermaid
graph TD
    A[开始] --> B[指定项目根目录]
    B --> C[递归遍历目录树]
    C --> D{是否排除目录?}
    D -->|是| C
    D -->|否| E{是否二进制文件?}
    E -->|是| F[仅计数不计行]
    E -->|否| G[读取文件统计行数]
    F --> H[按类型分类]
    G --> H
    H --> I[按目录分类]
    I --> J[生成统计报告]
    J --> K[结束]
```

### 关键决策

| 决策点 | 推荐做法 | 原因 |
|--------|---------|------|
| 排除目录 | .git, node_modules, venv, build, dist等 | 这些是生成文件或依赖，非源代码 |
| 二进制文件 | 预定义扩展名列表，只计数不计行 | 无法按行统计 |
| 编码处理 | UTF-8优先，失败尝试latin-1 | 兼容不同编码的文本文件 |
| 空文件 | 计入文件数，行数记为0 | 空文件也是项目一部分 |
| 行数统计 | 使用生成器，不加载整个文件 | 内存高效，支持大文件 |

## Quick Reference

### 必须排除的目录

| 类型 | 目录示例 |
|------|---------|
| 版本控制 | .git, .svn, .hg |
| 依赖管理 | node_modules, venv, env, .venv |
| 构建输出 | dist, build, out, target, __pycache__ |
| IDE配置 | .idea, .vscode, .joycode |
| 缓存 | .cache, .pytest_cache |

### 常见二进制文件扩展名

```
.exe, .dll, .so, .dylib, .png, .jpg, .jpeg, .gif, 
.ico, .pdf, .zip, .tar, .gz, .rar, .7z, .mp3, .mp4, 
.avi, .mov, .wav, .flv, .mkv, .pyc, .pyo, .class
```

### 统计维度

1. **总体统计**：总文件数、总行数
2. **按文件类型**：每种扩展名的文件数和行数
3. **按目录**：每个目录的文件数和行数
4. **特殊情况**：二进制文件数、空文件数

## Implementation

使用提供的Python脚本 `stats.py` 进行统计。

### 基本用法

```bash
python stats.py [项目路径] [--ext 扩展名] [--exclude 目录名]
```

**参数说明：**
- `项目路径`：要统计的目录路径（可选，默认当前目录）
- `--ext 扩展名`：只统计指定扩展名的文件（可选）
- `--exclude 目录名`：排除指定目录（可选，可多次使用）

**示例：**
```bash
# 统计所有文件
python stats.py /path/to/project

# 只统计C#文件
python stats.py /path/to/project --ext .cs

# 只统计Java文件，排除特定目录
python stats.py /path/to/project --ext .java --exclude mc-mall-entity --exclude mc-mall-enum

# 统计Python文件，排除虚拟环境
python stats.py /path/to/project --ext .py --exclude venv --exclude .venv
```

如果不指定 `--ext` 参数，默认统计所有文件类型。
如果不指定 `--exclude` 参数，默认排除常见无关目录（.git, node_modules等）。

### 脚本功能

- 递归遍历目录树
- 自动排除常见无关目录
- 识别并跳过二进制文件
- 支持多种文本编码
- 生成详细的分类统计
- 输出格式化的统计报告

### 输出示例

```
========================================
项目统计报告
========================================
项目路径: /path/to/project
统计时间: 2026-03-31 10:30:45

【总体统计】
总文件数: 325
总代码行数: 69,596
二进制文件: 2
空文件: 16

【按文件类型统计 - Top 10】
扩展名    文件数    行数      占比
--------  --------  --------  --------
.md       81        28,966    41.62%
.py       29        15,325    22.02%
.vue      8         8,106     11.65%
...

【按目录统计 - Top 10】
目录                      文件数    行数
------------------------  --------  --------
net2java/scripts          26        14,843
net2java/docs             23        10,640
...
```

## Common Mistakes

### ❌ 忘记排除依赖目录

**问题：**统计了node_modules或venv，导致结果虚高

**解决：**确保排除列表包含所有依赖和构建目录

### ❌ 将二进制文件按文本处理

**问题：**尝试读取图片、编译文件等导致错误

**解决：**使用扩展名白名单或黑名单，遇到解码错误时跳过

### ❌ 编码问题导致统计失败

**问题：**某些文件使用非UTF-8编码，导致读取失败

**解决：**先尝试UTF-8，失败后尝试latin-1（可以读取任何字节序列）

### ❌ 内存溢出处理大文件

**问题：**将整个文件加载到内存统计行数

**解决：**使用生成器 `sum(1 for _ in file)` 逐行计数

### ❌ 统计了无关的生成文件

**问题：**统计了编译输出、日志文件等

**解决：**扩展排除目录列表，包含所有生成文件目录

## Real-World Impact

**示例场景：**分析mc-skills项目

- **统计时间：**325个文件，约3秒完成
- **发现：**项目以Markdown文档（41.62%）和Python脚本（22.02%）为主
- **价值：**快速了解项目结构，无需手动检查每个目录

## Advanced Usage

### 按文件类型过滤

使用 `--ext` 参数只统计特定类型的文件：

**统计.NET项目的C#代码：**
```bash
python stats.py /path/to/dotnet/project --ext .cs
```

**统计Java项目的Java代码：**
```bash
python stats.py /path/to/java/project --ext .java
```

**统计Python项目的Python代码：**
```bash
python stats.py /path/to/python/project --ext .py
```

**应用场景：**
- 专注于核心代码统计，排除配置文件和文档
- 对比不同语言在混合项目中的占比
- 评估特定语言模块的代码量

### 排除特定目录

使用 `--exclude` 参数排除不需要统计的目录（可多次使用）：

**排除自动生成的实体类和枚举：**
```bash
python stats.py /path/to/java/project --ext .java --exclude mc-mall-entity --exclude mc-mall-enum
```

**排除测试目录和文档目录：**
```bash
python stats.py /path/to/project --ext .java --exclude test --exclude docs
```

**应用场景：**
- 排除自动生成的代码（如实体类、枚举类）
- 排除测试代码，只统计业务代码
- 排除特定模块，聚焦核心功能

**示例对比：**
```bash
# 统计所有Java代码
python stats.py /project --ext .java
# 结果：4,558 文件，460,243 行

# 排除实体和枚举后
python stats.py /project --ext .java --exclude mc-mall-entity --exclude mc-mall-enum
# 结果：4,106 文件，425,299 行
# 减少：452 文件，34,944 行
```

### 自定义排除目录

修改脚本中的 `EXCLUDE_DIRS` 列表：

```python
EXCLUDE_DIRS = {
    '.git', 'node_modules', 'venv', '__pycache__',
    # 添加自定义排除目录
    'custom_exclude'
}
```

### 自定义二进制文件类型

修改 `BINARY_EXTENSIONS` 集合：

```python
BINARY_EXTENSIONS = {
    '.exe', '.dll', '.png', '.jpg',
    # 添加自定义二进制扩展名
    '.custom'
}
```

### 输出到文件

```bash
python stats.py /path/to/project > stats_report.txt
```

### 集成到CI/CD

在持续集成中自动生成统计报告，跟踪项目规模变化。
