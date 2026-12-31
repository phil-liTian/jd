package com.jd.mallcoo.mp.pojo.entity.promotion;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.util.List;

/**
 * 奖励计划
 */
@Data
public class RewardPlan {

    /**
     * 自增主键
     */
    @Field("ID")
    private Long id;

    /**
     * 起始日期
     */
    @Field("StartDay")
    private Integer startDay;

    /**
     * 截止日期
     */
    @Field("EndDay")
    private Integer endDay;

    /**
     * 券ID
     */
    @Field("CardVoucherID")
    private Long cardVoucherID;

    /**
     * 券名称
     */
    @Field("RewardTitle")
    private String rewardTitle;

    /**
     * 卡券类型ID
     */
    @Field("CardVoucherTypeID")
    private Integer cardVoucherTypeID;

    /**
     * 投放量
     */
    @Field("UseNumber")
    private Long useNumber;

    /**
     * 是否开启每日无限领取
     */
    @Field("IsEDMaxGetInfinite")
    private Boolean isEDMaxGetInfinite;

    /**
     * 每日上限
     */
    @Field("PerDayLimite")
    private Long perDayLimite;

    /**
     * 每日剩余上限
     */
    @Field("BalancePerDayLimite")
    private Long balancePerDayLimite;

    /**
     * 是否开启每人无限领取
     */
    @Field("IsEPMaxGetInfinite")
    private Boolean isEPMaxGetInfinite;

    /**
     * 每人至多领取
     */
    @Field("PerLimit")
    private Long perLimit;

    /**
     * 每人每日至多领取
     */
    @Field("EPEDMaxGet")
    private Long ePEDMaxGet;

    /**
     * 奖励值（积分）
     */
    @Field("Points")
    private BigDecimal points;

    /**
     * 每位用户领取限制
     */
    @Field("GetLimit")
    private Long getLimit;

    /**
     * 奖励类型
     */
    @Field("RewardType")
    private Integer rewardType;

    /**
     * 卡券系统投放量ID
     */
    @Field("RefID")
    private Long refID;
}
