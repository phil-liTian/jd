package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场店铺响应
 */
@Data
@Schema(description = "商场店铺响应")
public class MallShopResponse {

    /**
     * 商户ID
     */
    @JsonProperty("ID")
    @Schema(description = "商户ID")
    private Long id;

    /**
     * 商户名称
     */
    @JsonProperty("ShopName")
    @Schema(description = "商户名称")
    private String shopName;

    /**
     * 商户编号
     */
    @JsonProperty("ShopCode")
    @Schema(description = "商户编号")
    private String shopCode;
}
