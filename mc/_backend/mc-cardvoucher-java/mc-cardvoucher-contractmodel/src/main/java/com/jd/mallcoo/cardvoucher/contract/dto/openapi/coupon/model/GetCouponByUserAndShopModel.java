package com.jd.mallcoo.cardvoucher.contract.dto.openapi.coupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 获取当前用户在特点商户下可以核销的券列表接口[返回结果]
 */
@Data
@Schema(description = "获取当前用户在特点商户下可以核销的券列表接口[返回结果]")
public class GetCouponByUserAndShopModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券详情集合
     */
    @JsonProperty("CouponInfoList")
    @Schema(description = "券详情集合")
    private List<GetCouponByUserAndShop_CouponInfo> couponInfoList;

    /**
     * 当前查询条件下的数据总数量
     */
    @JsonProperty("Count")
    @Schema(description = "当前查询条件下的数据总数量")
    private Integer count;

    /**
     * 构造函数
     */
    public GetCouponByUserAndShopModel() {
        this.couponInfoList = new ArrayList<>();
    }

    /**
     * 券详情信息
     */
    @Data
    @Schema(description = "券详情信息")
    public static class GetCouponByUserAndShop_CouponInfo implements Serializable {

        private static final long serialVersionUID = 1L;

        /**
         * 券ID
         */
        @JsonProperty("CouponID")
        @Schema(description = "券ID")
        private Long couponID;

        /**
         * 券标题(名称)
         */
        @JsonProperty("CouponName")
        @Schema(description = "券标题(名称)")
        private String couponName;

        /**
         * 卡券模板编号
         */
        @JsonProperty("CouponRuleNo")
        @Schema(description = "卡券模板编号")
        private String couponRuleNo;

        /**
         * 券副标题
         */
        @JsonProperty("CouponSubtitle")
        @Schema(description = "券副标题")
        private String couponSubtitle;

        /**
         * 卡券类型
         */
        @JsonProperty("CouponType")
        @Schema(description = "卡券类型")
        private Integer couponType;

        /**
         * 券码
         */
        @JsonProperty("VCode")
        @Schema(description = "券码")
        private String vCode;

        /**
         * 启用时间
         */
        @JsonProperty("EnableTime")
        @Schema(description = "启用时间")
        private LocalDateTime enableTime;

        /**
         * 过期时间
         */
        @JsonProperty("OverdueTime")
        @Schema(description = "过期时间")
        private LocalDateTime overdueTime;

        /**
         * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
         */
        @JsonProperty("PartTimeList")
        @Schema(description = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)")
        private List<Integer> partTimeList;

        /**
         * 每日可用时段
         */
        @JsonProperty("DPTList")
        @Schema(description = "每日可用时段")
        private List<DailyPartTimeInfo> dptList;

        /**
         * 券简介
         */
        @JsonProperty("CouponDesc")
        @Schema(description = "券简介")
        private String couponDesc;

        /**
         * 减免金额【代金券专用】
         */
        @JsonProperty("ReduceMoney")
        @Schema(description = "减免金额【代金券专用】")
        private BigDecimal reduceMoney;

        /**
         * 抵扣条件(消费满多少元可用)【代金券专用】
         */
        @JsonProperty("Deductible")
        @Schema(description = "抵扣条件(消费满多少元可用)【代金券专用】")
        private BigDecimal deductible;

        /**
         * 折扣额度【折扣券专用】
         */
        @JsonProperty("DiscountAmount")
        @Schema(description = "折扣额度【折扣券专用】")
        private BigDecimal discountAmount;

        /**
         * 抵用金额(元)【停车券专用】
         */
        @JsonProperty("InsteadMoney")
        @Schema(description = "抵用金额(元)【停车券专用】")
        private BigDecimal insteadMoney;

        /**
         * 抵消时长(分钟)【停车券专用】
         */
        @JsonProperty("InsteadTime")
        @Schema(description = "抵消时长(分钟)【停车券专用】")
        private Long insteadTime;

        /**
         * 兑换说明【兑换券专用】
         */
        @JsonProperty("ExchangeInfo")
        @Schema(description = "兑换说明【兑换券专用】")
        private String exchangeInfo;

        /**
         * 优惠说明【优惠券专用】
         */
        @JsonProperty("PromotionInfo")
        @Schema(description = "优惠说明【优惠券专用】")
        private String promotionInfo;

        public GetCouponByUserAndShop_CouponInfo() {
            this.partTimeList = new ArrayList<>();
            this.dptList = new ArrayList<>();
        }
    }

    /**
     * 每日可用时段信息
     */
    @Data
    @Schema(description = "每日可用时段信息")
    public static class DailyPartTimeInfo implements Serializable {

        private static final long serialVersionUID = 1L;

        /**
         * 星期(存储：1 [代表周一]，2 [代表周二]...)
         */
        @JsonProperty("Week")
        @Schema(description = "星期(存储：1 [代表周一]，2 [代表周二]...)")
        private Integer week;

        /**
         * 适用时段[开始]
         */
        @JsonProperty("TimeBegin")
        @Schema(description = "适用时段[开始]")
        private String timeBegin;

        /**
         * 适用时段[结束]
         */
        @JsonProperty("TimeEnd")
        @Schema(description = "适用时段[结束]")
        private String timeEnd;
    }
}
