#!/bin/bash
set -euo pipefail

SRC=/Users/litian.phil/phil/java/0resource/mall
DST=/Users/litian.phil/phil/java/mall/Backend

# Swagger2 -> OpenAPI3 + com.macro.mall -> com.phil.mall
xform() {
  sed -e 's|com\.macro\.mall|com.phil.mall|g' \
      -e '/^import io\.swagger\.annotations\.Api;$/d' \
      -e 's|^import io\.swagger\.annotations\.ApiOperation;$|import io.swagger.v3.oas.annotations.Operation;|' \
      -e 's|^import io\.swagger\.annotations\.ApiModelProperty;$|import io.swagger.v3.oas.annotations.media.Schema;|' \
      -e '/^@Api(tags = /d' \
      -e 's|@ApiOperation(value = |@Operation(description = |g' \
      -e 's|@ApiOperation(|@Operation(description = |g' \
      -e 's|@ApiModelProperty(value = |@Schema(description = |g' \
      -e 's|@ApiModelProperty(|@Schema(description = |g' \
      -e '/^ \* Created by macro on /d' \
      "$1" > "$2"
}

port() { # port <relative-src> <relative-dst>
  local s="$SRC/$1" d="$DST/$2"
  [ -f "$s" ] || { echo "MISSING SRC: $s"; exit 1; }
  mkdir -p "$(dirname "$d")"
  xform "$s" "$d"
  echo "  -> $2"
}

MBG_J=mall-mbg/src/main/java/com
MBG_X=mall-mbg/src/main/resources/com
ADM_J=mall-admin/src/main/java/com
ADM_R=mall-admin/src/main/resources

echo "== mall-mbg model =="
for n in OmsCompanyAddress OmsOrderOperateHistory OmsOrderReturnApply OmsOrderReturnReason; do
  port "$MBG_J/macro/mall/model/$n.java"          "$MBG_J/phil/mall/model/$n.java"
  port "$MBG_J/macro/mall/model/${n}Example.java" "$MBG_J/phil/mall/model/${n}Example.java"
done

echo "== mall-mbg mapper =="
for n in OmsCompanyAddress OmsOrderOperateHistory OmsOrderReturnApply OmsOrderReturnReason; do
  port "$MBG_J/macro/mall/mapper/${n}Mapper.java" "$MBG_J/phil/mall/mapper/${n}Mapper.java"
  port "$MBG_X/macro/mall/mapper/${n}Mapper.xml"  "$MBG_X/phil/mall/mapper/${n}Mapper.xml"
done

echo "== mall-admin controller =="
for n in OmsCompanyAddressController OmsOrderController OmsOrderReturnApplyController \
         OmsOrderReturnReasonController OmsOrderSettingController; do
  port "$ADM_J/macro/mall/controller/$n.java" "$ADM_J/phil/mall/controller/$n.java"
done

echo "== mall-admin dao =="
for n in OmsOrderDao OmsOrderOperateHistoryDao OmsOrderReturnApplyDao; do
  port "$ADM_J/macro/mall/dao/$n.java" "$ADM_J/phil/mall/dao/$n.java"
  port "$ADM_R/dao/$n.xml"             "$ADM_R/dao/$n.xml"
done

echo "== mall-admin dto =="
for n in OmsMoneyInfoParam OmsOrderDeliveryParam OmsOrderDetail OmsOrderQueryParam \
         OmsOrderReturnApplyResult OmsReceiverInfoParam OmsReturnApplyQueryParam OmsUpdateStatusParam; do
  port "$ADM_J/macro/mall/dto/$n.java" "$ADM_J/phil/mall/dto/$n.java"
done

echo "== mall-admin service =="
for n in OmsCompanyAddressService OmsOrderReturnApplyService OmsOrderReturnReasonService \
         OmsOrderService OmsOrderSettingService; do
  port "$ADM_J/macro/mall/service/$n.java"            "$ADM_J/phil/mall/service/$n.java"
  port "$ADM_J/macro/mall/service/impl/${n}Impl.java" "$ADM_J/phil/mall/service/impl/${n}Impl.java"
done

echo "DONE"
