package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "卡券信息")
public class CouponDetail {

    @JsonProperty("CardVcode")
    @Schema(description = "券码")
    private String cardVcode;

    @JsonProperty("CouponId")
    @Schema(description = "卡券ID")
    private Long couponId;

    @JsonProperty("CouponStatus")
    @Schema(description = "卡券状态")
    private String couponStatus;

    @JsonProperty("ImgUrl")
    @Schema(description = "图片地址")
    private String imgUrl;

    @JsonProperty("Name")
    @Schema(description = "券名称")
    private String name;
}
