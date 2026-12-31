package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商户数据
 */
@Data
@Schema(description = "商户数据")
public class ShopSelModel {

    /**
     * 商家ID
     */
    @JsonProperty("ID")
    @Schema(description = "商家ID")
    private Long id;

    /**
     * 商家名称
     */
    @JsonProperty("Name")
    @Schema(description = "商家名称")
    private String name;

    /**
     * 商家Logo
     */
    @JsonProperty("Logo")
    @Schema(description = "商家Logo")
    private String logo;

    /**
     * 是否开启口令核销
     */
    @JsonProperty("HasPasswordForVerify")
    @Schema(description = "是否开启口令核销")
    private boolean hasPasswordForVerify;

    /**
     * 业态ID
     */
    @JsonProperty("TypeID")
    @Schema(description = "业态ID")
    private Long typeID;
}
