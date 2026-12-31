package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.DailyPartTime;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.JoinShop;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 根据CouponID或VCode获取指定券的明细 出参
 */
@Data
@Schema(description = "根据CouponID或VCode获取指定券的明细 出参")
public class CouponByIDOrVCodeModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券ID
     */
    @JsonProperty("CouponID")
    @Schema(description = "券ID")
    private Long couponID;

    /**
     * 券模板编码
     */
    @JsonProperty("CouponRuleNo")
    @Schema(description = "券模板编码")
    private String couponRuleNo;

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
     * 使用状态（单券状态）
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private Integer useState;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 简介
     */
    @JsonProperty("Desc")
    @Schema(description = "简介")
    private String desc;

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

    //region 停车券专用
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
    //endregion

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
     * 启用时间（券明细）
     */
    @JsonProperty("EnableTime")
    @Schema(description = "启用时间（券明细）")
    private LocalDateTime enableTime;

    /**
     * 过期时间（券明细）
     */
    @JsonProperty("OverdueTime")
    @Schema(description = "过期时间（券明细）")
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

    //region 核销相关信息
    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 核销来源（1:猫管家 2：后台 3：口令核销 4 系统）
     * <p>枚举类型: CouponChangeChannelV2</p>
     */
    @JsonProperty("VerificationSource")
    @Schema(description = "核销来源（1:猫管家 2：后台 3：口令核销 4 系统）")
    private Integer verificationSource;

    /**
     * 核销商户ID
     */
    @JsonProperty("OperatorShopID")
    @Schema(description = "核销商户ID")
    private Long operatorShopID;

    /**
     * 核销商户名称
     */
    @JsonProperty("OperatorShopName")
    @Schema(description = "核销商户名称")
    private String operatorShopName;

    /**
     * 核销商场ID
     */
    @JsonProperty("OperatorMallID")
    @Schema(description = "核销商场ID")
    private Long operatorMallID;

    /**
     * 核销商场名称
     */
    @JsonProperty("OperatorMallName")
    @Schema(description = "核销商场名称")
    private String operatorMallName;

    /**
     * 核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】
     */
    @JsonProperty("OperatorID")
    @Schema(description = "核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】")
    private Long operatorID;

    /**
     * 核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】
     */
    @JsonProperty("OperatorName")
    @Schema(description = "核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】")
    private String operatorName;

    /**
     * 核销时间
     */
    @JsonProperty("OperatorTime")
    @Schema(description = "核销时间")
    private LocalDateTime operatorTime;
    //endregion

    /**
     * 参与商家集合（核销商户）
     */
    @JsonProperty("JoinShopList")
    @Schema(description = "参与商家集合（核销商户）")
    private List<JoinShop> joinShopList;

    /**
     * 客服电话
     */
    @JsonProperty("ConsumerHotline")
    @Schema(description = "客服电话")
    private String consumerHotline;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]
     * 仅做展示用，开放平台暂不支持口令核销
     */
    @JsonProperty("IsPwdForVerify")
    @Schema(description = "是否开启口令验证[如果启用了微信券体系，没有此选项]")
    private Boolean isPwdForVerify;

    /**
     * 展示类型
     * <p>枚举类型: CouponShowType</p>
     */
    @JsonProperty("ShowType")
    @Schema(description = "展示类型")
    private Integer showType;

    /**
     * 操作提示
     */
    @JsonProperty("OperationTips")
    @Schema(description = "操作提示")
    private String operationTips;

    /**
     * 使用须知
     */
    @JsonProperty("UseDesc")
    @Schema(description = "使用须知")
    private String useDesc;

    /**
     * 单张补贴[元]【优惠券专用】
     */
    @JsonProperty("Subsidy")
    @Schema(description = "单张补贴[元]【优惠券专用】")
    private BigDecimal subsidy;

    /**
     * 单张成本[元]【优惠券专用】
     */
    @JsonProperty("SingleCosts")
    @Schema(description = "单张成本[元]【优惠券专用】")
    private BigDecimal singleCosts;
}
