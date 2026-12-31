package com.jd.mallcoo.mp.mp.contract.response.user;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

/**
 * 奖励计划DTO
 */
@Data
@Schema(description = "奖励计划")
public class RewardPlanDTO {

    @JsonProperty("ID")
    @Schema(description = "自增主键")
    private Long id;

    @JsonProperty("StartDay")
    @Schema(description = "起始日期")
    private Integer startDay;

    @JsonProperty("EndDay")
    @Schema(description = "截止日期")
    private Integer endDay;

    @JsonProperty("CardVoucherID")
    @Schema(description = "券ID")
    private Long cardVoucherID;

    @JsonProperty("RewardTitle")
    @Schema(description = "券名称")
    private String rewardTitle;

    @JsonProperty("CardVoucherTypeID")
    @Schema(description = "卡券类型ID")
    private Integer cardVoucherTypeID;

    @JsonProperty("UseNumber")
    @Schema(description = "投放量")
    private Long useNumber;

    @JsonProperty("IsEDMaxGetInfinite")
    @Schema(description = "是否开启每日无限领取")
    private Boolean isEDMaxGetInfinite;

    @JsonProperty("PerDayLimite")
    @Schema(description = "每日上限")
    private Long perDayLimite;

    @JsonProperty("BalancePerDayLimite")
    @Schema(description = "每日剩余上限")
    private Long balancePerDayLimite;

    @JsonProperty("IsEPMaxGetInfinite")
    @Schema(description = "是否开启每人无限领取")
    private Boolean isEPMaxGetInfinite;

    @JsonProperty("PerLimit")
    @Schema(description = "每人至多领取")
    private Long perLimit;

    @JsonProperty("EPEDMaxGet")
    @Schema(description = "每人每日至多领取")
    private Long ePEDMaxGet;

    @JsonProperty("Points")
    @Schema(description = "奖励值（积分）")
    private BigDecimal points;

    @JsonProperty("GetLimit")
    @Schema(description = "每位用户领取限制")
    private Long getLimit;

    @JsonProperty("RewardType")
    @Schema(description = "奖励类型")
    private Integer rewardType;

    @JsonProperty("RefID")
    @Schema(description = "卡券系统投放量ID")
    private Long refID;
}