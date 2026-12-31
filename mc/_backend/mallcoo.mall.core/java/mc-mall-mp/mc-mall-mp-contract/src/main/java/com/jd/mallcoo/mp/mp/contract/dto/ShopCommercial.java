package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商家业态
 */
@Data
@Schema(description = "商家业态")
public class ShopCommercial {

    /**
     * 业态ID
     */
    @JsonProperty("ID")
    @Schema(description = "业态ID")
    private Long id;

    /**
     * 业态名称
     */
    @JsonProperty("Name")
    @Schema(description = "业态名称")
    private String name;
}
