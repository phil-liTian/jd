#!/bin/bash

# Admin API Swagger 文档生成脚本
# 使用 go-zero goctl 工具生成 swagger 文档

set -e

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
API_DIR="$(dirname "$SCRIPT_DIR")"
DOC_DIR="$API_DIR/admin/doc/api"
OUTPUT_DIR="$API_DIR/admin/doc/http"

echo "========================================"
echo "Admin API Swagger 文档生成工具"
echo "========================================"

# 检查 goctl 是否安装
if ! command -v goctl &> /dev/null; then
    echo "Error: goctl 未安装"
    echo ""
    echo "请先安装 goctl:"
    echo "  go install github.com/zeromicro/go-zero/tools/goctl@latest"
    echo ""
    echo "或使用以下命令安装:"
    echo "  go install github.com/zeromicro/go-zero/tools/goctl@latest"
    exit 1
fi

# 格式化 API 文件
echo "1. 格式化 API 文件..."
cd "$DOC_DIR"
goctl api format -dir . --api admin.api

# 生成 swagger 文档
echo "2. 生成 Swagger 文档..."
goctl api swagger -dir . -api admin.api --filename admin.swagger

# 复制到 http 目录
echo "3. 复制到 http 目录..."
mkdir -p "$OUTPUT_DIR"
cp "$DOC_DIR/admin.swagger.json" "$OUTPUT_DIR/"

echo ""
echo "========================================"
echo "Swagger 文档生成完成!"
echo "========================================"
echo ""
echo "生成的文件:"
echo "  - $DOC_DIR/admin.swagger.json"
echo "  - $OUTPUT_DIR/admin.swagger.json"
echo ""
echo "可以使用 Swagger UI 查看文档:"
echo "  - 访问 https://petstore.swagger.io/"
echo "  - 或使用本地 swagger UI"
echo "  - 将 admin.swagger.json 内容粘贴到 Swagger Editor"