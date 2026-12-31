package com.jd.mallcoo.tuan.api.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class CreateOrderRequest {

    @Schema(description = "业务类型,团购传1")
    @JsonProperty("businessType")
    private int businessType;

    @Schema(description = "商品id")
    @JsonProperty("goodsId")
    private long goodsId;

    @Schema(description = "商场ID")
    @JsonProperty("mallId")
    private long mallId;

    @Schema(description = "第三方传入的订单ID")
    @JsonProperty("orderNo")
    private String orderNo;

    @Schema(description = "猫酷会员ID")
    @JsonProperty("userId")
    private long userId;

    @Schema(description = "下单数量")
    @JsonProperty("goodsCount")
    private long goodsCount;
}
