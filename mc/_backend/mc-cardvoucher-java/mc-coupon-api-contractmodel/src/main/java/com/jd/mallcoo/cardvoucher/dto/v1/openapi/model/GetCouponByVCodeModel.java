package com.jd.mallcoo.cardvoucher.dto.v1.openapi.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import com.jd.mallcoo.cardvoucher.dto.v1.openapi.entity.DailyPartTime;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 通过券码获取券信息接口[返回结果]
 */
@Data
@Schema(description = "通过券码获取券信息接口[返回结果]")
public class GetCouponByVCodeModel {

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
     * 券简介
     */
    @JsonProperty("CouponDesc")
    @Schema(description = "券简介")
    private String couponDesc;

    /**
     * 启用时间
     */
    @JsonProperty("EnableTime")
    @Schema(description = "启用时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime enableTime;

    /**
     * 过期时间
     */
    @JsonProperty("OverdueTime")
    @Schema(description = "过期时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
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
    private List<DailyPartTime> dptList;

    /**
     * 减免金额【代金券专用】
     */
    @JsonProperty("ReduceMoney")
    @Schema(description = "减免金额【代金券专用】")
    private BigDecimal reduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    @JsonProperty("Deductible")
    @Schema(description = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】")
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
     * 抵消时常(分钟)【停车券专用】
     */
    @JsonProperty("InsteadTime")
    @Schema(description = "抵消时常(分钟)【停车券专用】")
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

    /**
     * 使用状态 1：已使用 2：未使用
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态 1：已使用 2：未使用")
    private Integer useState;

    /**
     * 使用时间
     */
    @JsonProperty("UseTiem")
    @Schema(description = "使用时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime useTiem;

    /**
     * 券所属的用户的手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "券所属的用户的手机号")
    private String mobile;

    public GetCouponByVCodeModel() {
        partTimeList = new ArrayList<>();
        dptList = new ArrayList<>();
    }
}
