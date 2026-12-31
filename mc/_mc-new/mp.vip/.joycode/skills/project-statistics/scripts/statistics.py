#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
项目统计数据生成脚本
统计四个维度：Net文件数、Net行数、Java文件数、Java行数
"""

import os
import sys
from datetime import datetime


def count_files(directory):
    """统计目录下文件数量"""
    if not os.path.exists(directory):
        return 0
    count = 0
    for root, dirs, files in os.walk(directory):
        count += len(files)
    return count


def count_lines(directory):
    """统计目录下所有文件的总行数"""
    if not os.path.exists(directory):
        return 0
    total_lines = 0
    for root, dirs, files in os.walk(directory):
        for file in files:
            file_path = os.path.join(root, file)
            try:
                with open(file_path, 'r', encoding='utf-8', errors='ignore') as f:
                    total_lines += len(f.readlines())
            except Exception:
                # 忽略无法读取的文件
                pass
    return total_lines


def generate_statistics(workspace_path):
    """生成项目统计数据"""
    
    # Net文件路径
    net_views_path = os.path.join(workspace_path, 'source/Mc.MemberPro.MP/Mc.MemberPro.MP.WebSite/Views')
    net_wwwroot_path = os.path.join(workspace_path, 'source/Mc.MemberPro.MP/Mc.MemberPro.MP.WebSite/wwwroot/assets/scripts')
    
    # Java文件路径
    java_templates_path = os.path.join(workspace_path, 'src/templates')
    java_public_path = os.path.join(workspace_path, 'public/assets/scripts')
    
    # 统计Net - 包含Views和wwwroot目录的文件数
    net_views_file_count = count_files(net_views_path)
    net_wwwroot_file_count = count_files(net_wwwroot_path)
    net_file_count = net_views_file_count + net_wwwroot_file_count
    
    net_views_lines = count_lines(net_views_path)
    net_wwwroot_lines = count_lines(net_wwwroot_path)
    net_total_lines = net_views_lines + net_wwwroot_lines
    
    # 统计Java - 包含templates和public目录的文件数
    java_templates_file_count = count_files(java_templates_path)
    java_public_file_count = count_files(java_public_path)
    java_file_count = java_templates_file_count + java_public_file_count
    
    java_templates_lines = count_lines(java_templates_path)
    java_public_lines = count_lines(java_public_path)
    java_total_lines = java_templates_lines + java_public_lines
    
    return {
        'net_file_count': net_file_count,
        'net_views_file_count': net_views_file_count,
        'net_wwwroot_file_count': net_wwwroot_file_count,
        'net_views_lines': net_views_lines,
        'net_wwwroot_lines': net_wwwroot_lines,
        'net_total_lines': net_total_lines,
        'java_file_count': java_file_count,
        'java_templates_file_count': java_templates_file_count,
        'java_public_file_count': java_public_file_count,
        'java_templates_lines': java_templates_lines,
        'java_public_lines': java_public_lines,
        'java_total_lines': java_total_lines,
    }


def generate_markdown(data, output_path):
    """生成Markdown格式的统计文档"""
    from datetime import datetime
    
    content = f"""# 项目统计数据

## 统计维度说明

本统计文档从四个维度对项目进行数据统计：
- **Net文件数**：后端Views目录中的文件数量
- **Net行数**：后端Views目录 + wwwroot目录的总行数
- **Java文件数**：前端src/templates目录中的文件数量
- **Java行数**：前端src/templates目录 + public目录的总行数

## 统计数据

| 维度 | 数值 | 备注 |
|------|------|------|
| Net文件数 | {data['net_file_count']} | Views({data['net_views_file_count']}) + wwwroot({data['net_wwwroot_file_count']}) |
| Net行数 | {data['net_total_lines']:,} | Views({data['net_views_lines']:,}) + wwwroot({data['net_wwwroot_lines']:,}) |
| Java文件数 | {data['java_file_count']} | templates({data['java_templates_file_count']}) + public({data['java_public_file_count']}) |
| Java行数 | {data['java_total_lines']:,} | templates({data['java_templates_lines']:,}) + public({data['java_public_lines']:,}) |

## 统计路径说明

- **Net文件路径**: `source/Mc.MemberPro.MP/Mc.MemberPro.MP.WebSite/Views`
- **Net静态资源路径**: `source/Mc.MemberPro.MP/Mc.MemberPro.MP.WebSite/wwwroot`
- **Java文件路径**: `src/templates`
- **Java静态资源路径**: `public`

## 统计时间

统计时间: {datetime.now().strftime('%Y-%m-%d')}
"""
    
    with open(output_path, 'w', encoding='utf-8') as f:
        f.write(content)
    
    print(f"统计文档已生成: {output_path}")


def main():
    if len(sys.argv) < 2:
        # 使用当前工作目录作为默认
        workspace_path = os.getcwd()
    else:
        workspace_path = sys.argv[1]
    
    print(f"工作目录: {workspace_path}")
    print("开始统计...")
    
    # 生成统计数据
    data = generate_statistics(workspace_path)
    
    # 打印结果
    print("\n=== 统计结果 ===")
    print(f"Net文件数: {data['net_file_count']} (Views: {data['net_views_file_count']} + wwwroot: {data['net_wwwroot_file_count']})")
    print(f"Net行数: {data['net_total_lines']:,} (Views: {data['net_views_lines']:,} + wwwroot: {data['net_wwwroot_lines']:,})")
    print(f"Java文件数: {data['java_file_count']} (templates: {data['java_templates_file_count']} + public: {data['java_public_file_count']})")
    print(f"Java行数: {data['java_total_lines']:,} (templates: {data['java_templates_lines']:,} + public: {data['java_public_lines']:,})")
    
    # 生成Markdown文档
    output_path = os.path.join(workspace_path, '项目统计数据.md')
    generate_markdown(data, output_path)


if __name__ == '__main__':
    main()