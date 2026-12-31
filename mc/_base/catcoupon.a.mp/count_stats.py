#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import os
from datetime import datetime

def count_files(d):
    if not os.path.exists(d):
        return 0
    return sum(len(f) for _, _, f in os.walk(d))

def count_lines(d):
    if not os.path.exists(d):
        return 0
    total = 0
    for root, dirs, files in os.walk(d):
        for f in files:
            try:
                with open(os.path.join(root, f), 'r', encoding='utf-8', errors='ignore') as fh:
                    total += len(fh.readlines())
            except:
                pass
    return total

base = r'c:\Projects\catcoupon'
net_views = os.path.join(base, 'WebSite')
net_dist = os.path.join(base, 'dist', 'assets', 'scripts')
java_src = os.path.join(base, 'src')
java_pub = os.path.join(base, 'public', 'assets', 'scripts')

nf1 = count_files(net_views)
nf2 = count_files(net_dist)
nl1 = count_lines(net_views)
nl2 = count_lines(net_dist)
jf1 = count_files(java_src)
jf2 = count_files(java_pub)
jl1 = count_lines(java_src)
jl2 = count_lines(java_pub)

print(f'Net文件数: {nf1+nf2} (WebSite:{nf1} + dist:{nf2})')
print(f'Net行数: {nl1+nl2:,} (WebSite:{nl1:,} + dist:{nl2:,})')
print(f'Java文件数: {jf1+jf2} (src:{jf1} + public:{jf2})')
print(f'Java行数: {jl1+jl2:,} (src:{jl1:,} + public:{jl2:,})')

# 生成统计文档
content = f"""# 项目统计数据

## 统计维度说明

本统计文档从四个维度对项目进行数据统计：
- **Net文件数**：后端WebSite目录中的文件数量
- **Net行数**：后端WebSite目录 + dist/assets/scripts目录的总行数
- **Java文件数**：前端src目录中的文件数量
- **Java行数**：前端src目录 + public/assets/scripts目录的总行数

## 统计数据

| 维度 | 数值 | 备注 |
|------|------|------|
| Net文件数 | {nf1+nf2} | WebSite({nf1}) + dist({nf2}) |
| Net行数 | {nl1+nl2:,} | WebSite({nl1:,}) + dist({nl2:,}) |
| Java文件数 | {jf1+jf2} | src({jf1}) + public({jf2}) |
| Java行数 | {jl1+jl2:,} | src({jl1:,}) + public({jl2:,}) |

## 统计路径说明

- **Net文件路径**: `WebSite`
- **Net静态资源路径**: `dist/assets/scripts`
- **Java文件路径**: `src`
- **Java静态资源路径**: `public/assets/scripts`

## 统计时间

统计时间: {datetime.now().strftime('%Y-%m-%d')}
"""

output_path = os.path.join(base, '项目统计数据.md')
with open(output_path, 'w', encoding='utf-8') as f:
    f.write(content)
print(f'统计文档已更新: {output_path}')