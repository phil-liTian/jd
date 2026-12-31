#!/bin/bash

# 删除 src/views 目录下所有 .cshtml 和 .js 文件的脚本
# Delete all .cshtml and .js files in src/views directory

echo "=========================================="
echo "开始删除 src/views 目录下的 .cshtml 和 .js 文件"
echo "=========================================="

# 统计文件数量
cshtml_count=$(find src/views -name "*.cshtml" -type f | wc -l)
js_count=$(find src/views -name "*.js" -type f | wc -l)

echo "找到 $cshtml_count 个 .cshtml 文件"
echo "找到 $js_count 个 .js 文件"
echo ""

# 删除 .cshtml 文件
echo "正在删除 .cshtml 文件..."
find src/views -name "*.cshtml" -type f -print -delete
echo ""

# 删除 .js 文件
echo "正在删除 .js 文件..."
find src/views -name "*.js" -type f -print -delete
echo ""

echo "=========================================="
echo "删除完成！"
echo "共删除 $cshtml_count 个 .cshtml 文件"
echo "共删除 $js_count 个 .js 文件"
echo "=========================================="
