package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 获取猫管家投放的券模板列表参数
 */
@Data
@Schema(description = "获取猫管家投放的券模板列表参数")
public class GetCouponListByIDParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【与商户ID二者必填一项】
     */
    @Schema(description = "商场ID【与商户ID二者必填一项】")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 商户ID【与商场ID二者必填一项】
     */
    @Schema(description = "商户ID【与商场ID二者必填一项】")
    @JsonProperty("ShopID")
    private Long shopID;

    /**
     * 用户ID 【商场ID同一套】
     */
    @Schema(description = "用户ID 【商场ID同一套】")
    @JsonProperty("UserID")
    private Long userID;
}
