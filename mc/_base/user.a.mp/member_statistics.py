#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
专门统计Member文件夹的文件和代码行数
"""

import os
import sys

def count_files_and_lines(directory):
    """统计目录下文件数量和行数"""
    if not os.path.exists(directory):
        return 0, 0
    
    file_count = 0
    total_lines = 0
    results = []
    
    for root, dirs, files in os.walk(directory):
        for file in files:
            file_path = os.path.join(root, file)
            try:
                with open(file_path, 'r', encoding='utf-8', errors='ignore') as f:
                    lines = len(f.readlines())
                    total_lines += lines
                    file_count += 1
                    results.append(f"{file}: {lines} 行")
            except Exception as e:
                results.append(f"读取文件失败 {file}: {e}")
    
    return file_count, total_lines, results

def main():
    # 指定要统计的目录
    directory_path = ".net/Mallcoo.ClientUserCenter.NET/source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/Member"
    
    # 结果输出到文件
    output_file = "member_statistics_result.txt"
    
    with open(output_file, 'w', encoding='utf-8') as f:
        f.write(f"正在统计目录: {directory_path}\n")
        f.write("=" * 50 + "\n")
        
        file_count, total_lines, results = count_files_and_lines(directory_path)
        
        for result in results:
            f.write(result + "\n")
        
        f.write("=" * 50 + "\n")
        f.write("统计结果:\n")
        f.write(f"文件总数: {file_count} 个\n")
        f.write(f"代码总行数: {total_lines:,} 行\n")
    
    print(f"统计结果已保存到: {output_file}")

if __name__ == '__main__':
    main()