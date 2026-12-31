package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "团购商品传输对象")
public class TuanGoodsDto {
    @Schema(description = "卡券规则Id")
    @JsonProperty("Id")
    private long id;

    @Schema(description = "卡券名")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "有效期")
    @JsonProperty("expDate")
    private String expDate;

    @Schema(description = "卡券类型\n1   代金券\n2   折扣券\n3   兑换券\n4   优惠券\n5   停车券\n6   团购券")
    @JsonProperty("Type")
    private int type;

    @Schema(description = "投放Id")
    @JsonProperty("CouponPutId")
    private long couponPutId;
}
