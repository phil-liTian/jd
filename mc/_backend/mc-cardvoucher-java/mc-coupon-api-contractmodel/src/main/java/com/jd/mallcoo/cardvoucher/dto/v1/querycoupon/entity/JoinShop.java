package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.math.BigDecimal;

/**
 * 核销商家
 */
@Data
@Schema(description = "核销商家")
public class JoinShop implements Serializable {

    private static final long serialVersionUID = 1L;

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

    /**
     * 补差比例（例：75%在此处值为 75.0）
     */
    @JsonProperty("CompenScale")
    @Schema(description = "补差比例（例：75%在此处值为 75.0）")
    private BigDecimal compenScale;
}
