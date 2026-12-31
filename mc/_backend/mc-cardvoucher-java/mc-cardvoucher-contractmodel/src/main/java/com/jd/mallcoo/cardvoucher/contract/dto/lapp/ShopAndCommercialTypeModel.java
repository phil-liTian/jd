package com.jd.mallcoo.cardvoucher.contract.dto.lapp;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商户与业态
 */
@Data
@Schema(description = "商户与业态")
public class ShopAndCommercialTypeModel {

    /**
     * 业态名称
     */
    @JsonProperty("Name")
    @Schema(description = "业态名称")
    private String name;

    /**
     * 商户名称
     */
    @JsonProperty("ShopName")
    @Schema(description = "商户名称")
    private String shopName;
}
