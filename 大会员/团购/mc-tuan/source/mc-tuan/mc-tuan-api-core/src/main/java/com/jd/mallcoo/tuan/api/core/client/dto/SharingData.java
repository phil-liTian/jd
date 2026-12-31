package com.jd.mallcoo.tuan.api.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.common.enums.ProfitShareType;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

@Data
public class SharingData {
    @Schema(description = "分账方商户ID")
    @JsonProperty("SubMchId")
    private String subMchId;

    @Schema(description = "分账方分账金额")
    @JsonProperty("Amount")
    private BigDecimal amount;

    @Schema(description = "分账描述")
    @JsonProperty("Description")
    private String description;

    @Schema(description = "分账类型")
    @JsonProperty("Type")
    private ProfitShareType type;

    @Schema(description = "分帐方商户Id")
    @JsonProperty("MchId")
    private long mchId;

    @Schema(description = "商户ID，支持通过shopid自动定位到商户号")
    @JsonProperty("ShopId")
    private long shopId;

    @Schema(description = "分账业务订单号，如果传入需要分账，如果业务需要关心分账结构，请务必传，否则随机生成")
    @JsonProperty("ShareOrderNo")
    private String shareOrderNo;
}
