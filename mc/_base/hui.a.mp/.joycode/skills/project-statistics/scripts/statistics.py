#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
项目统计数据生成脚本
统计四个维度：Net文件数、Net行数、Java文件数、Java行数
支持自定义路径参数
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


def get_user_path_input(prompt, default_path):
    """获取用户输入的路径，支持默认值"""
    user_input = input(f"{prompt} (默认: {default_path}): ").strip()
    return user_input if user_input else default_path


def generate_statistics(workspace_path, net_views_path, net_wwwroot_path, java_templates_path, java_public_path):
    """生成项目统计数据"""
    
    # 转换相对路径为绝对路径
    net_views_abs = os.path.join(workspace_path, net_views_path) if not os.path.isabs(net_views_path) else net_views_path
    net_wwwroot_abs = os.path.join(workspace_path, net_wwwroot_path) if not os.path.isabs(net_wwwroot_path) else net_wwwroot_path
    java_templates_abs = os.path.join(workspace_path, java_templates_path) if not os.path.isabs(java_templates_path) else java_templates_path
    java_public_abs = os.path.join(workspace_path, java_public_path) if not os.path.isabs(java_public_path) else java_public_path
    
    print(f"\n=== 统计路径 ===")
    print(f"Net文件路径: {net_views_abs}")
    print(f"Net静态资源路径: {net_wwwroot_abs}")
    print(f"Java文件路径: {java_templates_abs}")
    print(f"Java静态资源路径: {java_public_abs}")
    
    # 统计Net - Views目录
    net_views_file_count = count_files(net_views_abs)
    net_views_lines = count_lines(net_views_abs)
    
    # 统计Net - wwwroot目录
    net_wwwroot_file_count = count_files(net_wwwroot_abs)
    net_wwwroot_lines = count_lines(net_wwwroot_abs)
    
    net_file_count = net_views_file_count + net_wwwroot_file_count
    net_total_lines = net_views_lines + net_wwwroot_lines
    
    # 统计Java - templates目录
    java_templates_file_count = count_files(java_templates_abs)
    java_templates_lines = count_lines(java_templates_abs)
    
    # 统计Java - public目录
    java_public_file_count = count_files(java_public_abs)
    java_public_lines = count_lines(java_public_abs)
    
    java_file_count = java_templates_file_count + java_public_file_count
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
        'paths': {
            'net_views': net_views_path,
            'net_wwwroot': net_wwwroot_path,
            'java_templates': java_templates_path,
            'java_public': java_public_path
        }
    }


def generate_markdown(data, output_path, workspace_path):
    """生成Markdown格式的统计文档"""
    from datetime import datetime
    
    paths = data['paths']
    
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

- **Net文件路径**: `{paths['net_views']}`
- **Net静态资源路径**: `{paths['net_wwwroot']}`
- **Java文件路径**: `{paths['java_templates']}`
- **Java静态资源路径**: `{paths['java_public']}`

## 统计时间

统计时间: {datetime.now().strftime('%Y-%m-%d')}
"""
    
    with open(output_path, 'w', encoding='utf-8') as f:
        f.write(content)
    
    print(f"\n统计文档已生成: {output_path}")


def main():
    if len(sys.argv) < 2:
        # 交互式模式 - 逐个询问路径
        print("=== 项目统计数据生成工具 ===")
        workspace_path = input("请提供工作空间路径（直接回车使用当前目录）: ").strip()
        if not workspace_path:
            workspace_path = os.getcwd()
        
        print(f"\n工作目录: {workspace_path}")
        print("\n请提供各统计路径（直接回车使用默认值）：")
        
        # 逐个询问路径
        net_views_path = get_user_path_input(
            "Net文件路径（后端Views目录）",
            "Mallcoo.Promotion/source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite/Views"
        )
        
        net_wwwroot_path = get_user_path_input(
            "Net静态资源路径（后端wwwroot目录）",
            "Mallcoo.Promotion/source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite/wwwroot/assets/scripts"
        )
        
        java_templates_path = get_user_path_input(
            "Java文件路径（前端templates目录）",
            "src/templates"
        )
        
        java_public_path = get_user_path_input(
            "Java静态资源路径（前端public目录）",
            "public/assets/scripts"
        )
        
    elif len(sys.argv) == 6:
        # 命令行参数模式
        workspace_path = sys.argv[1]
        net_views_path = sys.argv[2]
        net_wwwroot_path = sys.argv[3]
        java_templates_path = sys.argv[4]
        java_public_path = sys.argv[5]
        
        print(f"工作目录: {workspace_path}")
        print("开始统计...")
        
    else:
        print("用法:")
        print("  交互式模式: python3 statistics.py")
        print("  命令行模式: python3 statistics.py <workspace_path> <net_views_path> <net_wwwroot_path> <java_templates_path> <java_public_path>")
        sys.exit(1)
    
    # 生成统计数据
    data = generate_statistics(workspace_path, net_views_path, net_wwwroot_path, java_templates_path, java_public_path)
    
    # 打印结果
    print("\n=== 统计结果 ===")
    print(f"Net文件数: {data['net_file_count']} (Views: {data['net_views_file_count']} + wwwroot: {data['net_wwwroot_file_count']})")
    print(f"Net行数: {data['net_total_lines']:,} (Views: {data['net_views_lines']:,} + wwwroot: {data['net_wwwroot_lines']:,})")
    print(f"Java文件数: {data['java_file_count']} (templates: {data['java_templates_file_count']} + public: {data['java_public_file_count']})")
    print(f"Java行数: {data['java_total_lines']:,} (templates: {data['java_templates_lines']:,} + public: {data['java_public_lines']:,})")
    
    # 生成Markdown文档
    output_path = os.path.join(workspace_path, '项目统计数据.md')
    generate_markdown(data, output_path, workspace_path)


if __name__ == '__main__':
    main()