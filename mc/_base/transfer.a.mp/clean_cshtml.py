#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
CSHTML 快速清理工具
根据 prompts/init.md 的规则自动清理 cshtml 文件
"""

import re
import os
import sys
from pathlib import Path


class CshtmlCleaner:
    def __init__(self):
        self.issues = []
    
    def clean_file(self, file_path, dry_run=True):
        """清理单个 cshtml 文件"""
        print("\n处理文件: {}".format(file_path))
        
        with open(file_path, 'r', encoding='utf-8') as f:
            content = f.read()
        print("文件读取完成，长度: {} 字符".format(len(content)))
        
        original_content = content
        self.issues = []
        
        # 1. 删除注释
        content = self._remove_comments(content)

        # 输出发现的问题
        if self.issues:
            print(f"\n发现 {len(self.issues)} 个问题:")
            for i, issue in enumerate(self.issues, 1):
                print(f"  {i}. {issue}")
        
        if content != original_content:
            if dry_run:
                print("\n[预览模式] 将应用这些更改")
                print(f"原文件行数: {len(original_content.splitlines())}")
                print(f"清理后行数: {len(content.splitlines())}")
                return False
            else:
                with open(file_path, 'w', encoding='utf-8') as f:
                    f.write(content)
                print("\n✓ 文件已更新")
                return True
        else:
            print("\n无需清理")
            return False
    
    def _remove_comments(self, content):
        """删除所有注释"""
        # 删除 Razor 注释 @* ... *@
        old_len = len(content)
        content = re.sub(r'@\*.*?\*@', '', content, flags=re.DOTALL)
        if len(content) < old_len:
            self.issues.append("删除 Razor 注释块")
        
        # 删除 HTML 注释 <!-- ... -->
        old_len = len(content)
        content = re.sub(r'<!--.*?-->', '', content, flags=re.DOTALL)
        if len(content) < old_len:
            self.issues.append("删除 HTML 注释块")
        
        # 删除代码块中的 // 注释（保留同行其他代码）
        old_len = len(content)
        content = re.sub(r'(@{[^}]*?)//.*?(\n)', r'\1\2', content, flags=re.DOTALL)
        if len(content) < old_len:
            self.issues.append("删除代码块中的单行注释")
        
        # 删除 style 中的 CSS 注释 /* ... */
        old_len = len(content)
        content = re.sub(r'/\*.*?\*/', '', content, flags=re.DOTALL)
        if len(content) < old_len:
            self.issues.append("删除 style 中的 CSS 注释")
        
        return content
    
def main():
    if len(sys.argv) < 2:
        print("用法: python clean_cshtml.py <文件或目录> [--apply]")
        print("  --apply: 直接应用更改（否则只预览）")
        sys.exit(1)
    
    target = sys.argv[1]
    dry_run = '--apply' not in sys.argv
    
    cleaner = CshtmlCleaner()
    
    if os.path.isfile(target) and target.endswith('.cshtml'):
        cleaner.clean_file(target, dry_run)
    elif os.path.isdir(target):
        for root, dirs, files in os.walk(target):
            for file in files:
                if file.endswith('.cshtml'):
                    file_path = os.path.join(root, file)
                    cleaner.clean_file(file_path, dry_run)
    else:
        print(f"错误: {target} 不是有效的 .cshtml 文件或目录")
        sys.exit(1)
    
    if dry_run:
        print("\n" + "="*50)
        print("这是预览模式，使用 --apply 参数实际应用更改")
        print("="*50)


if __name__ == '__main__':
    main()