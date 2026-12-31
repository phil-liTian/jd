#!/bin/bash
# 批量修复Java项目编译错误的脚本

# 1. 查找所有缺少getter/setter的类并添加Lombok @Data注解
echo "修复缺少getter/setter的类..."
find "/d/WorkSpace/mallcoo.mall.core/java/mc-mall-mp" -name "*Request.java" -o -name "*Response.java" | while read file; do
    if ! grep -q "@Data" "$file" && ! grep -q "public.*get.*()" "$file"; then
        echo "需要添加@Data: $file"
    fi
done

# 2. 从.NET项目搜索缺失的实体类
echo ""
echo "需要创建的实体类："
echo "- Template"
echo "- News" 
echo "- MallConfig"
echo "- MallCardSetting"
echo "- Region"
echo "- ProductModule"
echo "- ProductPackage"
echo "- InternationalMobileCode"

# 3. 编译命令
echo ""
echo "编译命令："
echo '"D:\Program Files\apache-maven-3.9.11\bin\mvn" clean compile -f "D:\WorkSpace\mallcoo.mall.core\java\mc-mall-mp\pom.xml"'

echo ""
echo "请按以下步骤修复："
echo "1. 为所有Request/Response类添加@Data注解（如果没有的话）"
echo "2. 从.NET项目迁移缺失的实体类到Java项目"
echo "3. 确保所有枚举类都存在"
echo "4. 重新编译"
