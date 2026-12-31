package com.jd.mallcoo.invitelease.api.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 通用请求
 */
@Data
@Schema(description = "通用请求")
public class CommonRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("UID")
    @Schema(description = "用户ID")
    private Long uID;

    /**
     * 是否获取实时积分
     */
    @JsonProperty("ISRealBonus")
    @Schema(description = "是否获取实时积分")
    private Boolean isRealBonus;

    /**
     * 卡号
     */
    @JsonProperty("CardNo")
    @Schema(description = "卡号")
    private String cardNo;

    public String getSearchKey() {
        return "mid:" + mallID;
    }
}