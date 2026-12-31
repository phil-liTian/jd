package com.jd.mallcoo.cardvoucher.contract.dto.lapp;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券详细信息【C端】
 */
@Data
@Schema(description = "券详细信息【C端】")
public class CouponInfoBuyModel {

    /**
     * 券ID
     */
    @JsonProperty("CardVoucherInfoID")
    @Schema(description = "券ID")
    private Long cardVoucherInfoID;

    /**
     * 券名称
     */
    @JsonProperty("Name")
    @Schema(description = "券名称")
    private String name;

    /**
     * 卡券类型名称
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型名称")
    private Integer type;

    /**
     * 有效期
     */
    @JsonProperty("expDate")
    @Schema(description = "有效期")
    private String expDate;

    /**
     * 使用状态（单券状态）
     *
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private Integer useState;

    /**
     * 状态
     *
     * <p>枚举类型: State</p>
     */
    @JsonProperty("State")
    @Schema(description = "状态")
    private Integer state;
}
