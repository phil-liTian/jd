package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 核销商家
 */
@Data
public class JoinShopEntity {

    /**
     * 商场ID（商家对应的商场ID）
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID（商家对应的商场ID）")
    private Long mallID;

    /**
     * 商家ID
     */
    @JsonProperty("ID")
    @Schema(description = "商家ID")
    private Long id;

    /**
     * 商家名称
     */
    @JsonProperty("Name")
    @Schema(description = "商家名称")
    private String name;

    /**
     * 商家Logo
     */
    @JsonProperty("Logo")
    @Schema(description = "商家Logo")
    private String logo;
}
