#!/usr/bin/env python3
"""
初始化项目脚本 - 将reference目录下的文件复制到项目相应位置
"""

import os
import shutil
import sys
from pathlib import Path

def copy_file(src, dst):
    """复制文件并创建目标目录"""
    try:
        # 确保目标目录存在
        dst_dir = os.path.dirname(dst)
        if not os.path.exists(dst_dir):
            os.makedirs(dst_dir, exist_ok=True)
        
        # 复制文件
        shutil.copy2(src, dst)
        print(f"✓ 复制文件: {src} -> {dst}")
        return True
    except Exception as e:
        print(f"✗ 复制文件失败: {src} -> {dst}: {str(e)}")
        return False

def main():
    """主函数"""
    # 获取当前脚本所在目录
    script_dir = Path(__file__).parent.parent
    reference_dir = script_dir / 'reference'
    
    # 获取项目根目录（假设脚本在.joycode/skills/dotnet-to-nunjucks/scripts/目录下）
    project_root = script_dir.parent.parent.parent
    
    print(f"项目根目录: {project_root}")
    print(f"参考文件目录: {reference_dir}")
    
    # 定义文件映射关系
    file_mappings = [
        # JavaScript文件 -> public/assets/js/
        (reference_dir / 'formatDate.js', project_root / 'public' / 'assets' / 'js' / 'formatDate.js'),
        (reference_dir / 'formatImg.js', project_root / 'public' / 'assets' / 'js' / 'formatImg.js'),
        (reference_dir / 'mc_Pager.js', project_root / 'public' / 'assets' / 'js' / 'mc_Pager.js'),
        (reference_dir / 'nunjucks.min.js', project_root / 'public' / 'assets' / 'js' / 'nunjucks.min.js'),
        (reference_dir / 'premission.js', project_root / 'public' / 'assets' / 'js' / 'permissions.js'),
        
        # TypeScript插件文件 -> src/plugins/
        (reference_dir / 'nunjucks-build-plugin.ts', project_root / 'src' / 'plugins' / 'nunjucks-build-plugin.ts'),
        (reference_dir / 'nunjucks-dev-plugin.ts', project_root / 'src' / 'plugins' / 'nunjucks-dev-plugin.ts'),
        
        # Vite配置文件 -> 项目根目录
        (reference_dir / 'vite.config.ts', project_root / 'vite.config.ts'),

        # mock 配置
        (reference_dir / 'demo.js', project_root / 'mock' / 'demo.js'),

         # 初始化index.html文件
        (reference_dir / 'index.html', project_root / 'index.html'),

         # 初始化home.njk文件
        (reference_dir / 'home.njk', project_root / 'src' / 'templates' / 'home.njk'),

        # 初始化.gitignore文件
        (reference_dir / '.gitignore', project_root / '.gitignore'),
        
        # 状态字典文件 -> src/plugins/
        (reference_dir / 'status-dict.ts', project_root / 'src' / 'plugins' / 'status-dict.ts'),
    ]
    
    # 检查参考文件是否存在
    missing_files = []
    for src, _ in file_mappings:
        if not src.exists():
            missing_files.append(str(src))
    
    if missing_files:
        print(f"✗ 以下参考文件不存在:")
        for file in missing_files:
            print(f"  - {file}")
        return 1
    
    # 复制文件
    success_count = 0
    total_count = len(file_mappings)
    
    print(f"\n开始复制 {total_count} 个文件...")
    
    for src, dst in file_mappings:
        if copy_file(str(src), str(dst)):
            success_count += 1
    
    # 复制结果统计
    print(f"\n复制完成: {success_count}/{total_count} 个文件成功")
    
    if success_count == total_count:
        print("✓ 所有文件复制成功!")
        return 0
    else:
        print(f"✗ {total_count - success_count} 个文件复制失败")
        return 1

if __name__ == '__main__':
    sys.exit(main())