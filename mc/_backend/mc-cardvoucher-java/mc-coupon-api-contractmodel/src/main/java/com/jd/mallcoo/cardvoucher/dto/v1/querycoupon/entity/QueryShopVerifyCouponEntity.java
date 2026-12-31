package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * POS盒子查询已被核销的券明细实体
 */
@Data
@Schema(description = "POS盒子查询已被核销的券明细实体")
public class QueryShopVerifyCouponEntity implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 卡券模板ID
     */
    @JsonProperty("CardVoucherRuleID")
    @Schema(description = "卡券模板ID")
    private Long cardVoucherRuleID;

    /**
     * 卡券模板名称
     */
    @JsonProperty("CardVoucherRuleName")
    @Schema(description = "卡券模板名称")
    private String cardVoucherRuleName;

    /**
     * 卡券被核销时间
     */
    @JsonProperty("VerifyDate")
    @Schema(description = "卡券被核销时间")
    private LocalDateTime verifyDate;

    /**
     * 卡券编号
     */
    @JsonProperty("VCode")
    @Schema(description = "卡券编号")
    private String vCode;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;
}
