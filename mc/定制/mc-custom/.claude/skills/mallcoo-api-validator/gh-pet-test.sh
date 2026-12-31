#!/usr/bin/env bash
# 光环宠物 C端接口完整测试脚本
# 用法: ./gh-pet-test.sh [TOKEN] [MALLID]
# 示例: ./gh-pet-test.sh "FR_Tv7jRV0OEhBuy_pE0Nwqe6Aj2ErgE,15296" 10232

BASE_URL="http://localhost:8082"
TOKEN="${1:-FR_Tv7jRV0OEhBuy_pE0Nwqe6Aj2ErgE,15296}"
MALL_ID="${2:-10232}"
TEST_NAME="__AutoTest_$(date +%s)"
PASS=0
FAIL=0
WARNINGS=()

# ─── 工具函数 ────────────────────────────────────────────

post() {
  curl -s -X POST "$BASE_URL/$1" \
    -H "Content-Type: application/json" \
    -d "$2"
}

base_body() {
  echo "{\"MallID\":$MALL_ID,\"Header\":{\"Token\":\"$TOKEN\",\"systemInfo\":{\"model\":\"iPhone 12/13 (Pro)\",\"SDKVersion\":\"3.8.10\"}}}"
}

body_with() {
  # 合并额外字段到 base body
  local extra="$1"
  echo "{\"MallID\":$MALL_ID,$extra,\"Header\":{\"Token\":\"$TOKEN\",\"systemInfo\":{\"model\":\"iPhone 12/13 (Pro)\",\"SDKVersion\":\"3.8.10\"}}}"
}

check() {
  local name="$1"
  local res="$2"
  local extra_check="${3:-}"

  local m biz_code msg
  m=$(echo "$res" | python3 -c "import json,sys; r=json.load(sys.stdin); print(r.get('m',''))" 2>/dev/null)
  biz_code=$(echo "$res" | python3 -c "import json,sys; r=json.load(sys.stdin); print(r.get('d',{}).get('bizCode',''))" 2>/dev/null)
  msg=$(echo "$res" | python3 -c "import json,sys; r=json.load(sys.stdin); print(r.get('d',{}).get('msg',''))" 2>/dev/null)

  if [[ "$m" == "1" && "$biz_code" == "1" ]]; then
    echo "  ✓ $name"
    PASS=$((PASS+1))
    # 执行额外校验
    if [[ -n "$extra_check" ]]; then
      eval "$extra_check"
    fi
  else
    echo "  ✗ $name → m=$m bizCode=$biz_code msg=$msg"
    FAIL=$((FAIL+1))
  fi
}

warn() {
  WARNINGS+=("⚠  $1")
}

get_data() {
  echo "$1" | python3 -c "import json,sys; print(json.dumps(json.load(sys.stdin).get('d',{}).get('data'), ensure_ascii=False))" 2>/dev/null
}

# ─── 测试执行 ────────────────────────────────────────────

echo ""
echo "════════════════════════════════════════"
echo "  光环宠物 C端接口测试"
echo "  BASE_URL : $BASE_URL"
echo "  MallID   : $MALL_ID"
echo "  Token    : ${TOKEN:0:20}..."
echo "════════════════════════════════════════"
echo ""

# 1. GetBreedList
echo "[1/7] GetBreedList 品种列表"
RES=$(post "GHPet/GetBreedList" "$(base_body)")
check "GetBreedList" "$RES"
DATA=$(get_data "$RES")
COUNT=$(echo "$DATA" | python3 -c "import json,sys; l=json.load(sys.stdin)['list']; print(len(l))" 2>/dev/null)
echo "       品种数量: $COUNT"
# 校验字段完整性
echo "$DATA" | python3 -c "
import json,sys
items = json.load(sys.stdin)['list']
missing = [x for x in items if not all(k in x for k in ['id','name','type','sort'])]
if missing: print(f'  ⚠  缺少字段的品种: {[x[\"id\"] for x in missing]}')
else: print('       字段完整性: ✓')
" 2>/dev/null
echo ""

# 2. GetTagList
echo "[2/7] GetTagList 标签列表"
RES=$(post "GHPet/GetTagList" "$(base_body)")
check "GetTagList" "$RES"
echo "$DATA_RAW" 2>/dev/null
TAG_DATA=$(get_data "$RES")
TAG_COUNT=$(echo "$TAG_DATA" | python3 -c "import json,sys; print(len(json.load(sys.stdin)['list']))" 2>/dev/null)
echo "       标签数量: $TAG_COUNT"
echo ""

# 3. GetAgreement
echo "[3/7] GetAgreement 服务协议"
RES=$(post "GHPet/GetAgreement" "$(base_body)")
check "GetAgreement" "$RES"
AGR_DATA=$(get_data "$RES")
AGR_TITLE=$(echo "$AGR_DATA" | python3 -c "import json,sys; print(json.load(sys.stdin).get('title',''))" 2>/dev/null)
HAS_CONTENT=$(echo "$AGR_DATA" | python3 -c "import json,sys; c=json.load(sys.stdin).get('content',''); print('有' if len(c)>0 else '空')" 2>/dev/null)
echo "       标题: $AGR_TITLE | 正文: $HAS_CONTENT"
[[ "$AGR_TITLE" == "协议名称" ]] && warn "GetAgreement.title='协议名称' 疑为占位测试数据"
echo ""

# 4. GetPetList
echo "[4/7] GetPetList 宠物列表"
RES=$(post "GHPet/GetPetList" "$(base_body)")
check "GetPetList" "$RES"
PET_DATA=$(get_data "$RES")
PET_COUNT=$(echo "$PET_DATA" | python3 -c "import json,sys; print(len(json.load(sys.stdin)['list']))" 2>/dev/null)
echo "       宠物数量: $PET_COUNT"
# 校验每条必要字段
echo "$PET_DATA" | python3 -c "
import json,sys
items = json.load(sys.stdin)['list']
required = ['id','name','breedName','type','gender','birthday','avatar','status','createTime']
for item in items:
    missing = [k for k in required if k not in item or item[k] is None]
    if missing:
        print(f'  ⚠  id={item[\"id\"]} 缺少字段: {missing}')
print(f'       列表字段完整性: ✓')
" 2>/dev/null
FIRST_PET_ID=$(echo "$PET_DATA" | python3 -c "import json,sys; l=json.load(sys.stdin)['list']; print(l[0]['id'] if l else '')" 2>/dev/null)
echo ""

# 5. GetPetDetail
if [[ -n "$FIRST_PET_ID" ]]; then
  echo "[5/7] GetPetDetail 宠物详情 (id=$FIRST_PET_ID)"
  RES=$(post "GHPet/GetPetDetail" "$(body_with "\"PetId\":$FIRST_PET_ID")")
  check "GetPetDetail" "$RES"
  DETAIL=$(get_data "$RES")
  echo "$DETAIL" | python3 -c "
import json,sys
d = json.load(sys.stdin)
required = ['id','name','breedId','breedName','type','gender','birthday','avatar','status','tags']
missing = [k for k in required if k not in d]
if missing: print(f'  ⚠  缺少字段: {missing}')
else: print('       详情字段完整性: ✓')
# 已知问题: tags 返回 ID 而非名称
tags = d.get('tags', [])
if tags and all(isinstance(t, str) and t.isdigit() for t in tags):
    print('  ⚠  tags 字段返回 ID 字符串而非标签名称（已知问题，待后端修复）')
" 2>/dev/null
  echo ""
else
  echo "[5/7] GetPetDetail — 跳过（列表为空）"
  echo ""
fi

# 6. SavePet (新增) → 7. DeletePet (清理)
echo "[6/7] SavePet 新增宠物"
BREED_ID=$(echo "$(get_data "$(post GHPet/GetBreedList "$(base_body)")")" | python3 -c "import json,sys; l=json.load(sys.stdin)['list']; print(l[0]['id'] if l else 1)" 2>/dev/null)
BREED_NAME=$(echo "$(get_data "$(post GHPet/GetBreedList "$(base_body)")")" | python3 -c "import json,sys; l=json.load(sys.stdin)['list']; print(l[0]['name'] if l else '贵宾犬')" 2>/dev/null)
SAVE_BODY=$(cat <<EOF
"Name":"$TEST_NAME","BreedId":$BREED_ID,"BreedName":"$BREED_NAME","Type":"dog","Gender":"boy","Birthday":"2024-01-01","Avatar":"test/auto_test.jpg"
EOF
)
RES=$(post "GHPet/SavePet" "$(body_with "$SAVE_BODY")")
check "SavePet (新增)" "$RES"
echo ""

echo "[7/7] DeletePet 删除测试数据"
# 查找刚创建的测试宠物
NEW_ID=$(post "GHPet/GetPetList" "$(base_body)" | python3 -c "
import json,sys
l = json.load(sys.stdin)['d']['data']['list']
found = next((x['id'] for x in l if '$TEST_NAME' in x.get('name','')), None)
print(found or '')
" 2>/dev/null)

if [[ -n "$NEW_ID" ]]; then
  RES=$(post "GHPet/DeletePet" "$(body_with "\"PetId\":$NEW_ID")")
  check "DeletePet (id=$NEW_ID)" "$RES"
  # 验证删除
  STILL_EXISTS=$(post "GHPet/GetPetList" "$(base_body)" | python3 -c "
import json,sys
l = json.load(sys.stdin)['d']['data']['list']
print('yes' if any(x['id']==$NEW_ID for x in l) else 'no')
" 2>/dev/null)
  if [[ "$STILL_EXISTS" == "no" ]]; then
    echo "       删除验证: ✓ id=$NEW_ID 已从列表移除"
  else
    echo "       删除验证: ✗ id=$NEW_ID 仍存在于列表"
    FAIL=$((FAIL+1))
  fi
else
  echo "  ⚠  未找到测试宠物，跳过删除"
fi
echo ""

# ─── 汇总 ────────────────────────────────────────────────

echo "════════════════════════════════════════"
echo "  测试结果汇总"
echo "  通过: $PASS  失败: $FAIL"
if [[ ${#WARNINGS[@]} -gt 0 ]]; then
  echo ""
  echo "  数据质量警告："
  for w in "${WARNINGS[@]}"; do
    echo "  $w"
  done
fi
echo "════════════════════════════════════════"
echo ""

[[ $FAIL -eq 0 ]] && exit 0 || exit 1
