package com.jd.mallcoo.cardvoucher.dto.v1.querycvr.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 商户信息
 */
@Data
@Schema(description = "商户信息")
public class ShopVerificationModel implements Serializable {

    private static final long serialVersionUID = 1L;

    public ShopVerificationModel() {
        this.mct = new MallCommercialType();
    }

    /**
     * 商户ID
     */
    @JsonProperty("ID")
    @Schema(description = "商户ID")
    private Long id;

    /**
     * 商户名称(品牌名称)
     */
    @JsonProperty("Name")
    @Schema(description = "商户名称(品牌名称)")
    private String name;

    /**
     * 商户Logo(品牌Logo)
     */
    @JsonProperty("Logo")
    @Schema(description = "商户Logo(品牌Logo)")
    private String logo;

    /**
     * 是否开启核销口令
     */
    @JsonProperty("HasPasswordForVerify")
    @Schema(description = "是否开启核销口令")
    private Boolean hasPasswordForVerify;

    /**
     * 开启口令核销的模块（Enum->QrCodeType）
     */
    @JsonProperty("FunModuleList")
    @Schema(description = "开启口令核销的模块（Enum->QrCodeType）")
    private List<Integer> funModuleList;

    /**
     * 业态信息
     */
    @JsonProperty("MCT")
    @Schema(description = "业态信息")
    private MallCommercialType mct;
}
