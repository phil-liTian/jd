package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "预约租借请求")
public class BookLeaseRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("Count")
    @Schema(description = "数量默认是1")
    private Integer count = 1;

    @JsonProperty("LID")
    @Schema(description = "货物ID")
    private Long lID;

    @JsonProperty("AddressId")
    @Schema(description = "领取地点")
    private String addressId;

    @JsonProperty("CallbackUrl")
    @Schema(description = "支付成功URL")
    private String callbackUrl;
}