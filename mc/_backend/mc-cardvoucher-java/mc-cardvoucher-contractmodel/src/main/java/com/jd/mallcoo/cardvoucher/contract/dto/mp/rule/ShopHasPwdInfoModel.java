package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 带核销口令开关的商户信息DTO
 */
@Data
@Schema(description = "带核销口令开关的商户信息DTO")
public class ShopHasPwdInfoModel {

    /**
     * 商户ID
     */
    @JsonProperty("ID")
    @Schema(description = "商户ID")
    private Long id;

    /**
     * 所属商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "所属商场ID")
    private Long mallID;

    /**
     * 商户名
     */
    @JsonProperty("Name")
    @Schema(description = "商户名")
    private String name;

    /**
     * 商户Logo
     */
    @JsonProperty("Logo")
    @Schema(description = "商户Logo")
    private String logo;

    /**
     * 核销口令开关
     */
    @JsonProperty("HasPasswordForVerify")
    @Schema(description = "核销口令开关")
    private Boolean hasPasswordForVerify;

}
