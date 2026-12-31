package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GetShopByCVRID_Out;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 根据券模板ID获取其对应商户以及业态基本信息 出参
 */
@Data
@Schema(description = "根据券模板ID获取其对应商户以及业态基本信息 出参")
public class GetShopByCVRIDModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 业态ID
     */
    @JsonProperty("TypeID")
    @Schema(description = "业态ID")
    private Long typeID;

    /**
     * 业态名
     */
    @JsonProperty("TypeName")
    @Schema(description = "业态名")
    private String typeName;

    /**
     * 对应商户列表
     */
    @JsonProperty("ShopList")
    @Schema(description = "对应商户列表")
    private List<GetShopByCVRID_Out> shopList;
}
