package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 核销商家
 */
@Data
public class JoinShop {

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
     * 业态ID
     */
    @JsonProperty("CommercialTypeID")
    @Schema(description = "业态ID")
    private Long commercialTypeID;

    /**
     * 业态名称
     */
    @JsonProperty("CommercialTypeName")
    @Schema(description = "业态名称")
    private String commercialTypeName;
}
