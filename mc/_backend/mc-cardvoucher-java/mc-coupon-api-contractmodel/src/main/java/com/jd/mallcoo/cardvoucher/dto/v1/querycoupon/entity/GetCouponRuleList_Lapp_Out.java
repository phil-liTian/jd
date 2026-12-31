package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 获取可以显示在前台的卡券模板集合【C端接口】 实体
 */
@Data
@Schema(description = "获取可以显示在前台的卡券模板集合【C端接口】 实体")
public class GetCouponRuleList_Lapp_Out implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 卡券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "卡券模板ID")
    private Long cvrid;

    /**
     * 卡券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "卡券模板编号")
    private String ruleNo;

    /**
     * 券名称(标题)
     */
    @JsonProperty("Name")
    @Schema(description = "券名称(标题)")
    private String name;

    /**
     * 副标题
     */
    @JsonProperty("Subtitle")
    @Schema(description = "副标题")
    private String subtitle;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 封面图片
     */
    @JsonProperty("CoverImage")
    @Schema(description = "封面图片")
    private String coverImage;

    /**
     * 剩余库存
     */
    @JsonProperty("StoreOverGount")
    @Schema(description = "剩余库存")
    private Integer storeOverGount;

    /**
     * 领取状态
     * <p>枚举类型: ReceiveState</p>
     */
    @JsonProperty("ReceiveState")
    @Schema(description = "领取状态")
    private Integer receiveState;

    /**
     * 券ID
     */
    @JsonProperty("CVIID")
    @Schema(description = "券ID")
    private Long cviid;

    /**
     * 过期状态 true：过期 false：未过期
     */
    @JsonProperty("IsExpire")
    @Schema(description = "过期状态 true：过期 false：未过期")
    private Boolean isExpire;

    /**
     * 投放券模板ID
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放券模板ID")
    private Long picmid;

    /**
     * 单张成本[元]
     */
    @JsonProperty("SingleCosts")
    @Schema(description = "单张成本[元]")
    private BigDecimal singleCosts;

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
     * 单张补贴【元】
     */
    @JsonProperty("Subsidy")
    @Schema(description = "单张补贴【元】")
    private BigDecimal subsidy;

    /**
     * 每人最大领取数量
     */
    @JsonProperty("EPMaxGetCount")
    @Schema(description = "每人最大领取数量")
    private Integer epMaxGetCount;

    /**
     * 当前用户已领取数量
     */
    @JsonProperty("UserGetCount")
    @Schema(description = "当前用户已领取数量")
    private Integer userGetCount;

    /**
     * 是否固定日期
     * @deprecated 使用ValidityDateDesc
     */
    @Deprecated
    @JsonProperty("IsFixedDate")
    @Schema(description = "是否固定日期")
    private Boolean isFixedDate;

    /**
     * 固定日期[开始]
     * @deprecated 使用ValidityDateDesc
     */
    @Deprecated
    @JsonProperty("FixedDateBegin")
    @Schema(description = "固定日期[开始]")
    private LocalDateTime fixedDateBegin;

    /**
     * 固定日期[结束]
     * @deprecated 使用ValidityDateDesc
     */
    @Deprecated
    @JsonProperty("FixedDateEnd")
    @Schema(description = "固定日期[结束]")
    private LocalDateTime fixedDateEnd;

    /**
     * 延后生效天数
     * @deprecated 使用ValidityDateDesc
     */
    @Deprecated
    @JsonProperty("DelayEffectiveDays")
    @Schema(description = "延后生效天数")
    private Integer delayEffectiveDays;

    /**
     * 有效天数
     * @deprecated 使用ValidityDateDesc
     */
    @Deprecated
    @JsonProperty("EffectiveDays")
    @Schema(description = "有效天数")
    private Integer effectiveDays;

    /**
     * 券有效期描述
     */
    @JsonProperty("ValidityDateDesc")
    @Schema(description = "券有效期描述")
    private String validityDateDesc;

    /**
     * 库存总数(大于等于0)
     */
    @JsonProperty("StoreCount")
    @Schema(description = "库存总数(大于等于0)")
    private Integer storeCount;

    /**
     * 是否发送到微信
     */
    @JsonProperty("IsSendWX")
    @Schema(description = "是否发送到微信")
    private Boolean isSendWX;

    /**
     * 是否需要校验使用者手机
     */
    @JsonProperty("IsVerifyPhone")
    @Schema(description = "是否需要校验使用者手机")
    private Boolean isVerifyPhone;

    /**
     * 是否开启每人无限领取
     */
    @JsonProperty("IsEPMaxGetInfinite")
    @Schema(description = "是否开启每人无限领取")
    private Boolean isEPMaxGetInfinite;

    /**
     * 是否开启每日无限领取
     */
    @JsonProperty("IsEDMaxGetInfinite")
    @Schema(description = "是否开启每日无限领取")
    private Boolean isEDMaxGetInfinite;

    /**
     * 是否开启每人每日无限领取
     */
    @JsonProperty("IsEPEDMaxGetInfinite")
    @Schema(description = "是否开启每人每日无限领取")
    private Boolean isEPEDMaxGetInfinite;

    /**
     * 当天已发放的数量
     */
    @JsonProperty("TodayIssuedQuantity")
    @Schema(description = "当天已发放的数量")
    private Integer todayIssuedQuantity;

    /**
     * 每日最多领取数量（输入数字正整数）
     */
    @JsonProperty("EDMaxGet")
    @Schema(description = "每日最多领取数量（输入数字正整数）")
    private Integer edMaxGet;
}
