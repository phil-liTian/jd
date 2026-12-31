package com.jd.mallcoo.invitelease.service.contract.model.leaseoa;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 支付租借物品信息模型
 */
@Data
public class PayLeaseItemInfoModel {

    /**
     * 服务费
     */
    @JsonProperty("ServiceCharge")
    private ServiceChargeModel ServiceCharge;

    /**
     * 超时费用
     */
    @JsonProperty("OverMoney")
    private BigDecimal OverMoney;

    /**
     * 使用费用
     */
    @JsonProperty("UseMoney")
    private BigDecimal UseMoney;

    /**
     * 可用金额
     */
    @JsonProperty("AvailableMoney")
    private BigDecimal AvailableMoney;

    /**
     * 可用积分
     */
    @JsonProperty("AvailableBonus")
    private Double AvailableBonus;

    /**
     * 是否开启积分兑换
     */
    @JsonProperty("IsOpenBonusExchange")
    private boolean isOpenBonusExchange;

    /**
     * 积分兑换比例
     */
    @JsonProperty("BonusExchange")
    private Integer BonusExchange;

    /**
     * 状态
     */
    @JsonProperty("Status")
    private Integer Status;

    /**
     * 使用时间
     */
    @JsonProperty("UseTime")
    private BigDecimal UseTime;

    /**
     * 超时时间
     */
    @JsonProperty("OverTime")
    private BigDecimal OverTime;

    /**
     * 总积分
     */
    @JsonProperty("TotleBonus")
    private Double TotleBonus;

    /**
     * 使用开始时间
     */
    @JsonProperty("UseStartTime")
    private LocalDateTime UseStartTime;

    /**
     * 使用结束时间
     */
    @JsonProperty("UseEndTime")
    private LocalDateTime UseEndTime;

    /**
     * 物品ID
     */
    @JsonProperty("LID")
    private Long LID;

    /**
     * 金额
     */
    @JsonProperty("Amount")
    private Double Amount;

    /**
     * 数量
     */
    @JsonProperty("Num")
    private Integer Num;

    /**
     * 总金额
     */
    @JsonProperty("TotalMoney")
    private BigDecimal TotalMoney;

    /**
     * 服务费
     */
    @Data
    public static class ServiceChargeModel {

        /**
         * 0 按次 元
         * 1 按时长 元/半小时
         */
        @JsonProperty("ServiceType")
        private Integer ServiceType;

        /**
         * 金额
         */
        @JsonProperty("Money")
        private BigDecimal Money;

        /**
         * 不同卡级服务费
         */
        @JsonProperty("CardLevelMoneyList")
        private List<CardLevelMoney> CardLevelMoneyList;
    }

    /**
     * 不同卡级金额
     */
    @Data
    public static class CardLevelMoney {

        /**
         * 会员卡名称
         */
        @JsonProperty("Title")
        private String Title;

        /**
         * 会员卡等级[0~10 数字越大等级越高]
         */
        @JsonProperty("CardLevel")
        private Integer CardLevel;

        /**
         * 会员卡ID
         */
        @JsonProperty("CardID")
        private Long CardID;

        /**
         * 金额
         */
        @JsonProperty("Money")
        private Double Money;
    }
}
