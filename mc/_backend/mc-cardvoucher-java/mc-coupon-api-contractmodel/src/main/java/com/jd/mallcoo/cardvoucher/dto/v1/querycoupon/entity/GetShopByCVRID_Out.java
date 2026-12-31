package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 根据券模板ID获取其对应商户以及业态基本信息 实体
 */
@Data
@Schema(description = "根据券模板ID获取其对应商户以及业态基本信息 实体")
public class GetShopByCVRID_Out implements Serializable {

    private static final long serialVersionUID = 1L;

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
}
