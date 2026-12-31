package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 根据第三方券码，批量获取其对应的券ID信息 回参
 */
@Data
@Schema(description = "根据第三方券码，批量获取其对应的券ID信息 回参")
public class GetTPVCodeInfoListModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 卡券模板ID
     */
    @JsonProperty("CardVoucherRuleID")
    @Schema(description = "卡券模板ID")
    private Long cardVoucherRuleID;

    /**
     * 卡券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "卡券模板编号")
    private String ruleNo;

    /**
     * 卡券ID
     */
    @JsonProperty("CardVoucherInfoID")
    @Schema(description = "卡券ID")
    private Long cardVoucherInfoID;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     * <p>枚举值: 1-代金券, 2-折扣券, 3-兑换券, 4-优惠券, 5-停车券, 6-团购券, 7-入场券</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;
}
