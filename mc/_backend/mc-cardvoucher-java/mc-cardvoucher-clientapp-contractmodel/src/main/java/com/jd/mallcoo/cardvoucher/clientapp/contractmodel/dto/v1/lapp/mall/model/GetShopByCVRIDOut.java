package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.mall.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 根据券模板ID获取其对应商户以及业态基本信息 实体
 */
@Data
public class GetShopByCVRIDOut {

    /**
     * 商户ID
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID")
    private Long shopID;

    /**
     * 商户名
     */
    @JsonProperty("ShopName")
    @Schema(description = "商户名")
    private String shopName;

    /**
     * 商户Logo
     */
    @JsonProperty("Logo")
    @Schema(description = "商户Logo")
    private String logo;
}
