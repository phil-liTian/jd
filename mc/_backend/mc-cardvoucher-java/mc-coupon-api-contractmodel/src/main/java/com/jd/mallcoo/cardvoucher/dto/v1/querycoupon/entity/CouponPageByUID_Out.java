package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponShowType;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 根据UID查询该用户所有指定的券
 */
@Data
@Schema(description = "根据UID查询该用户所有指定的券")
public class CouponPageByUID_Out {

    /**
     * 券ID
     */
    @JsonProperty("CouponID")
    @Schema(description = "券ID")
    private Long couponID;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 券名称(标题)
     */
    @JsonProperty("Name")
    @Schema(description = "券名称(标题)")
    private String name;

    /**
     * 卡券模板编号
     */
    @JsonProperty("CouponRuleNo")
    @Schema(description = "卡券模板编号")
    private String couponRuleNo;

    /**
     * 副标题
     */
    @JsonProperty("Subtitle")
    @Schema(description = "副标题")
    private String subtitle;

    /**
     * 卡券类型
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private CardVoucherType type;

    /**
     * 使用状态（单券状态）
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private UseCouponState useState;

    /**
     * 券展示类型
     */
    @JsonProperty("ShowType")
    @Schema(description = "券展示类型")
    private CouponShowType showType;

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
    @JsonProperty("YouHuiInfo")
    @Schema(description = "优惠说明【优惠券专用】")
    private String youHuiInfo;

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
}
