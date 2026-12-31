#!/usr/bin/env python3
"""
Project Stats - 统计项目的文件数和代码行数

使用方法:
    python stats.py [项目路径] [--ext 扩展名] [--exclude 目录名]

如果不指定路径，默认统计当前目录。
如果指定 --ext，只统计特定扩展名的文件。
如果指定 --exclude，排除特定目录（可多次使用）。

示例:
    python stats.py /path/to/project
    python stats.py /path/to/project --ext .cs
    python stats.py /path/to/project --ext .java --exclude mc-mall-entity --exclude mc-mall-enum
"""

import os
import sys
from pathlib import Path
from collections import defaultdict
from datetime import datetime

EXCLUDE_DIRS = {
    '.git', '.svn', '.hg',
    'node_modules', 'venv', 'env', '.venv',
    'dist', 'build', 'out', 'target', '__pycache__',
    '.idea', '.vscode', '.joycode',
    '.cache', '.pytest_cache'
}

BINARY_EXTENSIONS = {
    '.exe', '.dll', '.so', '.dylib',
    '.png', '.jpg', '.jpeg', '.gif', '.ico', '.bmp', '.svg',
    '.pdf', '.zip', '.tar', '.gz', '.rar', '.7z',
    '.mp3', '.mp4', '.avi', '.mov', '.wav', '.flv', '.mkv',
    '.pyc', '.pyo', '.class', '.jar', '.war',
    '.db', '.sqlite', '.sqlite3'
}


def is_binary_file(file_path):
    """检查文件是否为二进制文件"""
    ext = file_path.suffix.lower()
    return ext in BINARY_EXTENSIONS


def count_lines(file_path):
    """统计文件行数"""
    try:
        with open(file_path, 'r', encoding='utf-8') as f:
            return sum(1 for _ in f)
    except UnicodeDecodeError:
        try:
            with open(file_path, 'r', encoding='latin-1') as f:
                return sum(1 for _ in f)
        except:
            return 0
    except:
        return 0


def format_number(num):
    """格式化数字，添加千位分隔符"""
    return f"{num:,}"


def format_percentage(part, total):
    """格式化百分比"""
    if total == 0:
        return "0.00%"
    return f"{(part / total * 100):.2f}%"


def print_stats(project_path, stats):
    """打印统计报告"""
    print("=" * 60)
    print("项目统计报告")
    print("=" * 60)
    print(f"项目路径: {project_path}")
    print(f"统计时间: {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}")
    print()
    
    print("【总体统计】")
    print(f"总文件数: {format_number(stats['total_files'])}")
    print(f"总代码行数: {format_number(stats['total_lines'])}")
    print(f"二进制文件: {format_number(stats['binary_files'])}")
    print(f"空文件: {format_number(stats['empty_files'])}")
    print()
    
    if stats['by_extension']:
        print("【按文件类型统计 - Top 10】")
        print(f"{'扩展名':<10} {'文件数':>10} {'行数':>12} {'占比':>10}")
        print("-" * 60)
        
        sorted_extensions = sorted(
            stats['by_extension'].items(),
            key=lambda x: x[1]['lines'],
            reverse=True
        )[:10]
        
        for ext, data in sorted_extensions:
            ext_display = ext if ext else "(无扩展名)"
            print(f"{ext_display:<10} {data['count']:>10} "
                  f"{format_number(data['lines']):>12} "
                  f"{format_percentage(data['lines'], stats['total_lines']):>10}")
        print()
    
    if stats['by_directory']:
        print("【按目录统计 - Top 10】")
        print(f"{'目录':<30} {'文件数':>10} {'行数':>12}")
        print("-" * 60)
        
        sorted_dirs = sorted(
            stats['by_directory'].items(),
            key=lambda x: x[1]['lines'],
            reverse=True
        )[:10]
        
        for dir_path, data in sorted_dirs:
            dir_display = dir_path if len(dir_path) <= 28 else "..." + dir_path[-25:]
            print(f"{dir_display:<30} {data['count']:>10} "
                  f"{format_number(data['lines']):>12}")
        print()
    
    print("=" * 60)


def analyze_project(project_path, file_filter=None, exclude_dirs=None):
    """分析项目
    
    Args:
        project_path: 项目路径
        file_filter: 文件扩展名过滤器，例如 '.cs' 或 ['.cs', '.vb']
        exclude_dirs: 要排除的目录名列表（相对于项目根目录）
    """
    project_path = Path(project_path).resolve()
    
    if file_filter and isinstance(file_filter, str):
        file_filter = [file_filter.lower()]
    elif file_filter:
        file_filter = [ext.lower() for ext in file_filter]
    
    if exclude_dirs is None:
        exclude_dirs = []
    
    exclude_dirs_lower = [d.lower() for d in exclude_dirs]
    
    stats = {
        'total_files': 0,
        'total_lines': 0,
        'binary_files': 0,
        'empty_files': 0,
        'by_extension': defaultdict(lambda: {'count': 0, 'lines': 0}),
        'by_directory': defaultdict(lambda: {'count': 0, 'lines': 0})
    }
    
    for root, dirs, files in os.walk(project_path):
        rel_root = str(Path(root).relative_to(project_path))
        
        dirs_to_remove = []
        for d in dirs:
            if d in EXCLUDE_DIRS:
                dirs_to_remove.append(d)
            else:
                rel_dir_path = str(Path(rel_root) / d) if rel_root != '.' else d
                if rel_dir_path.lower() in exclude_dirs_lower or d.lower() in exclude_dirs_lower:
                    dirs_to_remove.append(d)
        
        for d in dirs_to_remove:
            dirs.remove(d)
        
        for file in files:
            file_path = Path(root) / file
            ext = file_path.suffix.lower()
            
            if file_filter and ext not in file_filter:
                continue
            
            rel_dir = rel_root
            
            if rel_dir == '.':
                rel_dir = '<root>'
            
            stats['total_files'] += 1
            stats['by_directory'][rel_dir]['count'] += 1
            
            stats['by_extension'][ext]['count'] += 1
            
            if is_binary_file(file_path):
                stats['binary_files'] += 1
            else:
                lines = count_lines(file_path)
                stats['total_lines'] += lines
                stats['by_extension'][ext]['lines'] += lines
                stats['by_directory'][rel_dir]['lines'] += lines
                
                if lines == 0:
                    stats['empty_files'] += 1
    
    return stats


def main():
    if sys.platform == 'win32':
        import io
        sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding='utf-8')
    
    file_filter = None
    project_path = '.'
    exclude_dirs = []
    
    args = sys.argv[1:]
    i = 0
    while i < len(args):
        if args[i] == '--ext':
            if i + 1 < len(args):
                file_filter = args[i + 1]
                if not file_filter.startswith('.'):
                    file_filter = '.' + file_filter
                i += 2
            else:
                print("错误: --ext 参数需要指定扩展名")
                sys.exit(1)
        elif args[i] == '--exclude':
            if i + 1 < len(args):
                exclude_dirs.append(args[i + 1])
                i += 2
            else:
                print("错误: --exclude 参数需要指定目录名")
                sys.exit(1)
        else:
            project_path = args[i]
            i += 1
    
    if not os.path.exists(project_path):
        print(f"错误: 路径 '{project_path}' 不存在")
        sys.exit(1)
    
    if not os.path.isdir(project_path):
        print(f"错误: '{project_path}' 不是目录")
        sys.exit(1)
    
    stats = analyze_project(project_path, file_filter, exclude_dirs)
    print_stats(project_path, stats)


if __name__ == '__main__':
    main()
