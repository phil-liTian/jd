#!/bin/bash

# 为缺少 page.ts 的文件夹创建 page.ts 文件
# Folders with index.vue but no page.ts

folders=(
  "src/views/SCActivity"
  "src/views/DepositConfig"
  "src/views/CustomerCategory"
  "src/views/MallSummaryReport"
  "src/views/ShopAddress"
  "src/views/Label"
  "src/views/PromotionCoupon"
  "src/views/Product"
  "src/views/ProductModule"
  "src/views/PhotoManage"
  "src/views/ReturnOrder"
  "src/views/MaterialPubWish"
  "src/views/JDSendConfig"
  "src/views/LineConfig"
  "src/views/ProductType"
)

content='export default {
  title: '"'"''"'"',
  appId: 5,
  //permission: ['"'"'JD_ProductImport'"'"'],
}
'

echo "=========================================="
echo "开始创建 page.ts 文件"
echo "=========================================="

for folder in "${folders[@]}"; do
  if [ -f "$folder/index.vue" ] && [ ! -f "$folder/page.ts" ]; then
    echo "创建: $folder/page.ts"
    echo "$content" > "$folder/page.ts"
  else
    echo "跳过: $folder (已存在 page.ts 或没有 index.vue)"
  fi
done

echo "=========================================="
echo "完成！共处理 ${#folders[@]} 个文件夹"
echo "=========================================="
