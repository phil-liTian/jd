package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 商户简单信息
 */
@Data
@Schema(description = "商户简单信息")
public class ShopInfo_CheckVCode implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商户ID
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID")
    private Long shopID;

    /**
     * 商户名称
     */
    @JsonProperty("ShopName")
    @Schema(description = "商户名称")
    private String shopName;

    /**
     * 商户Logo地址
     */
    @JsonProperty("Logo")
    @Schema(description = "商户Logo地址")
    private String logo;
}
