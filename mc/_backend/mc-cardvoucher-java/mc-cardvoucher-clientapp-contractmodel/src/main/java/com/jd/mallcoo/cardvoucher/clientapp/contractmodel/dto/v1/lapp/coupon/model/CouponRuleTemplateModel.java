package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity.JoinShopEntity;
import com.jd.mallcoo.cardvoucher.coupon.model.JoinMallDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.util.List;

/**
 * 卡券规则模板模型
 */
@Data
public class CouponRuleTemplateModel {

    /**
     * 卡券规则编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "卡券规则编号")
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
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 卡券类型描述
     */
    @JsonProperty("TypeDesc")
    @Schema(description = "卡券类型描述")
    private String typeDesc;

    /**
     * 券Logo集合
     */
    @JsonProperty("LogoList")
    @Schema(description = "券Logo集合")
    private List<String> logoList;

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
     * 客服电话
     */
    @JsonProperty("ConsumerHotline")
    @Schema(description = "客服电话")
    private String consumerHotline;

    /**
     * 券有效期描述
     */
    @JsonProperty("ValidityPeriod")
    @Schema(description = "券有效期描述")
    private String validityPeriod;

    /**
     * 使用时段描述
     */
    @JsonProperty("DailyPartTimeDesc")
    @Schema(description = "使用时段描述")
    private String dailyPartTimeDesc;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     *
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    @JsonProperty("JoinMallList")
    @Schema(description = "参与商场集合（适用商场）")
    private List<JoinMallDto> joinMallList;

    /**
     * 参与商家集合（核销商户）
     */
    @JsonProperty("JoinShopList")
    @Schema(description = "参与商家集合（核销商户）")
    private List<JoinShopEntity> joinShopList;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]
     */
    @JsonProperty("IsPwdForVerify")
    @Schema(description = "是否开启口令验证[如果启用了微信券体系，没有此选项]")
    private Boolean isPwdForVerify;

    /**
     * 使用须知
     */
    @JsonProperty("UseDesc")
    @Schema(description = "使用须知")
    private String useDesc;

    /**
     * 简介
     */
    @JsonProperty("Desc")
    @Schema(description = "简介")
    private String desc;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    @Schema(description = "是否第三方券")
    private Boolean isThirdVCode;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private long mallID;

    //region 停车券专用字段

    /**
     * 抵用金额(元)
     */
    @JsonProperty("InsteadMoney")
    @Schema(description = "抵用金额(元)")
    private BigDecimal insteadMoney;

    /**
     * 抵消时长(分钟)
     */
    @JsonProperty("InsteadTime")
    @Schema(description = "抵消时长(分钟)")
    private long insteadTime;

    //endregion

    /**
     * 兑换说明
     */
    @JsonProperty("ExchangeInfo")
    @Schema(description = "兑换说明")
    private String exchangeInfo;

    /**
     * 优惠说明
     */
    @JsonProperty("YouHuiInfo")
    @Schema(description = "优惠说明")
    private String youHuiInfo;

    /**
     * 单张补贴
     */
    @JsonProperty("Subsidy")
    @Schema(description = "单张补贴")
    private BigDecimal subsidy;


    /**
     * 是否支持优惠金额补差 true：支持，否则不支持
     */
    @JsonProperty("IsCompensation")
    @Schema(description = "是否支持优惠金额补差 true：支持，否则不支持")
    private Boolean isCompensation;


    /**
     * 展示类型
     *
     * <p>枚举类型: CouponShowType</p>
     */
    @JsonProperty("ShowType")
    @Schema(description = "展示类型")
    private Integer showType;

    //region 券适用业务

    /**
     * 是否全部业务都支持（true：全部业务都支持核销）
     */
    @JsonProperty("IsAllApplyBusiness")
    @Schema(description = "是否全部业务都支持（true：全部业务都支持核销）")
    private Boolean isAllApplyBusiness;

    /**
     * 支持核销的业务渠道集合
     */
    @JsonProperty("ApplyChannelList")
    @Schema(description = "支持核销的业务渠道集合")
    private List<Integer> applyChannelList;

    //endregion
}
