package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * 撤销核销 Check 实体
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "撤销核销 Check 实体")
public class CouponInfo_CancelVerifiCheck extends CouponInfo_CancelVerifi implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     * <p>枚举值: 1-代金券, 2-折扣券, 3-兑换券, 4-优惠券, 5-停车券, 6-团购券, 7-入场券</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 卡券名称
     */
    @JsonProperty("Name")
    @Schema(description = "卡券名称")
    private String name;

    /**
     * 手机号码
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号码")
    private String mobile;

    /**
     * 卡券副标题
     */
    @JsonProperty("Subtitle")
    @Schema(description = "卡券副标题")
    private String subtitle;

    /**
     * 核销时间（如果已核销的话，则有核销时间）
     */
    @JsonProperty("OperatorTime")
    @Schema(description = "核销时间（如果已核销的话，则有核销时间）")
    private LocalDateTime operatorTime;
}
