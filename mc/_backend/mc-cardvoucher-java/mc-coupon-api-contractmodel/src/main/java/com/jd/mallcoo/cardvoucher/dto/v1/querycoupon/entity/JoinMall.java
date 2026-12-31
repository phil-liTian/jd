package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 适用商场
 */
@Data
@Schema(description = "适用商场")
public class JoinMall implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    @JsonProperty("ID")
    @Schema(description = "商场ID")
    private Long id;

    /**
     * 商场名称
     */
    @JsonProperty("Name")
    @Schema(description = "商场名称")
    private String name;

    /**
     * 商场Logo
     */
    @JsonProperty("Logo")
    @Schema(description = "商场Logo")
    private String logo;
}
