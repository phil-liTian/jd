package com.jd.mallcoo.invitelease.mp.contract.response.leaseoa;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

 /**
  * 支付租借物品信息模型
  */
@Data
@Schema(description = "支付租借物品信息模型")
public class PayLeaseItemInfoModel {

    /**
     * 服务费
     */
    @JsonProperty("ServiceCharge")
    @Schema(description = "服务费")
    private ServiceChargeModel ServiceCharge;

    /**
     * 超时费用
     */
    @JsonProperty("OverMoney")
    @Schema(description = "超时费用")
    private BigDecimal OverMoney;

    /**
     * 使用费用
     */
    @JsonProperty("UseMoney")
    @Schema(description = "使用费用")
    private BigDecimal UseMoney;

    /**
     * 可用金额
     */
    @JsonProperty("AvailableMoney")
    @Schema(description = "可用金额")
    private BigDecimal AvailableMoney;

    /**
     * 可用积分
     */
    @JsonProperty("AvailableBonus")
    @Schema(description = "可用积分")
    private Double AvailableBonus;

    /**
     * 是否开启积分兑换
     */
    @JsonProperty("IsOpenBonusExchange")
    @Schema(description = "是否开启积分兑换")
    private boolean isOpenBonusExchange;

    /**
     * 积分兑换比例
     */
    @JsonProperty("BonusExchange")
    @Schema(description = "积分兑换比例")
    private Integer BonusExchange;

    /**
     * 状态
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer Status;

    /**
     * 使用时间
     */
    @JsonProperty("UseTime")
    @Schema(description = "使用时间")
    private BigDecimal UseTime;

    /**
     * 超时时间
     */
    @JsonProperty("OverTime")
    @Schema(description = "超时时间")
    private BigDecimal OverTime;

    /**
     * 总积分
     */
    @JsonProperty("TotleBonus")
    @Schema(description = "总积分")
    private Double TotleBonus;

    /**
     * 使用开始时间
     */
    @JsonProperty("UseStartTime")
    @Schema(description = "使用开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime UseStartTime;

    /**
     * 使用结束时间
     */
    @JsonProperty("UseEndTime")
    @Schema(description = "使用结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime UseEndTime;

    /**
     * 物品ID
     */
    @JsonProperty("LID")
    @Schema(description = "物品ID")
    private Long LID;

    /**
     * 金额
     */
    @JsonProperty("Amount")
    @Schema(description = "金额")
    private Double Amount;

    /**
     * 数量
     */
    @JsonProperty("Num")
    @Schema(description = "数量")
    private Integer Num;

    /**
     * 总金额
     */
    @JsonProperty("TotalMoney")
    @Schema(description = "总金额")
    private BigDecimal TotalMoney;

    /**
     * 服务费
     */
    @Data
    @Schema(description = "服务费")
    public static class ServiceChargeModel {

        /**
         * 0 按次 元
         * 1 按时长 元/半小时
         */
        @JsonProperty("ServiceType")
        @Schema(description = "0 按次 元 1 按时长 元/半小时")
        private Integer ServiceType;

        /**
         * 金额
         */
        @JsonProperty("Money")
        @Schema(description = "金额")
        private BigDecimal Money;

        /**
         * 不同卡级服务费
         */
        @JsonProperty("CardLevelMoneyList")
        @Schema(description = "不同卡级服务费")
        private List<CardLevelMoney> CardLevelMoneyList;
    }

    /**
     * 不同卡级金额
     */
    @Data
    @Schema(description = "不同卡级金额")
    public static class CardLevelMoney {

        /**
         * 会员卡名称
         */
        @JsonProperty("Title")
        @Schema(description = "会员卡名称")
        private String Title;

        /**
         * 会员卡等级[0~10 数字越大等级越高]
         */
        @JsonProperty("CardLevel")
        @Schema(description = "会员卡等级[0~10 数字越大等级越高]")
        private Integer CardLevel;

        /**
         * 会员卡ID
         */
        @JsonProperty("CardID")
        @Schema(description = "会员卡ID")
        private Long CardID;

        /**
         * 金额
         */
        @JsonProperty("Money")
        @Schema(description = "金额")
        private Double Money;
    }
}
