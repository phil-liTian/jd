#!/usr/bin/env python3
"""
dotnet-to-nunjucks skill 初始化模块
"""

import os
import sys
from pathlib import Path

def get_project_root():
    """获取项目根目录"""
    # 假设脚本在.joycode/skills/dotnet-to-nunjucks/scripts/目录下
    current_dir = Path(__file__).parent.parent
    return current_dir.parent.parent.parent

def init_project():
    """初始化项目 - 复制必要的文件"""
    try:
        from .init_project import main as init_main
        return init_main()
    except ImportError:
        # 如果相对导入失败，尝试直接导入
        sys.path.append(str(Path(__file__).parent))
        from init_project import main as init_main
        return init_main()

if __name__ == '__main__':
    sys.exit(init_project())