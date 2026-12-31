package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.math.BigDecimal;
import java.util.List;

/**
 * 卡券规则模板模型
 */
@Data
public class CouponRuleTemplateResponse {

    /**
     * 卡券规则编号
     */
    @JsonProperty("RuleNo")
    private String ruleNo;

    /**
     * 券名称(标题)
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 副标题
     */
    @JsonProperty("Subtitle")
    private String subtitle;

    /**
     * 卡券类型
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    private Integer type;

    /**
     * 卡券类型描述
     */
    @JsonProperty("TypeDesc")
    private String typeDesc;

    /**
     * 券Logo集合（已废弃）
     */
    @Deprecated
    @JsonProperty("LogoList")
    private List<String> logoList;

    /**
     * 商场Logo（已废弃）
     */
    @Deprecated
    @JsonProperty("MallLogo")
    private String mallLogo;

    /**
     * 单张成本[元]
     */
    @JsonProperty("SingleCosts")
    private BigDecimal singleCosts;

    /**
     * 减免金额【代金券专用】
     */
    @JsonProperty("ReduceMoney")
    private BigDecimal reduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    @JsonProperty("Deductible")
    private BigDecimal deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    @JsonProperty("DiscountAmount")
    private BigDecimal discountAmount;

    /**
     * 客服电话
     */
    @JsonProperty("ConsumerHotline")
    private String consumerHotline;

    /**
     * 券有效期描述
     */
    @JsonProperty("ValidityPeriod")
    private String validityPeriod;

    /**
     * 使用时段描述
     */
    @JsonProperty("DailyPartTimeDesc")
    private String dailyPartTimeDesc;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）（已废弃）
     *
     * <p>枚举类型: VerificationType</p>
     */
    @Deprecated
    @JsonProperty("Verification")
    private Integer verification;

    /**
     * 参与商场集合（已废弃，改用UseNodeList字段）
     */
    @Deprecated
    @JsonProperty("JoinMallList")
    private List<JoinMallDto> joinMallList;

    /**
     * 参与商家集合（已废弃，改用UseNodeList字段）
     */
    @Deprecated
    @JsonProperty("JoinShopList")
    private List<JoinShopDto> joinShopList;

    /**
     * 可核销方组织架构节点集合
     */
    @JsonProperty("UseNodeList")
    private List<NodeDto> useNodeList;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]（已废弃）
     */
    @Deprecated
    @JsonProperty("IsPwdForVerify")
    private Boolean isPwdForVerify;

    /**
     * 使用须知
     */
    @JsonProperty("UseDesc")
    private String useDesc;

    /**
     * 简介
     */
    @JsonProperty("Desc")
    private String desc;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    private Boolean isThirdVCode;

    /**
     * 商场ID（已废弃）
     */
    @Deprecated
    @JsonProperty("MallID")
    private long mallID;

    //region 停车券专用字段

    /**
     * 抵用金额(元)
     */
    @JsonProperty("InsteadMoney")
    private BigDecimal insteadMoney;

    /**
     * 抵消时长(分钟)
     */
    @JsonProperty("InsteadTime")
    private long insteadTime;

    //endregion

    /**
     * 兑换说明
     */
    @JsonProperty("ExchangeInfo")
    private String exchangeInfo;

    /**
     * 优惠说明
     */
    @JsonProperty("YouHuiInfo")
    private String youHuiInfo;

    /**
     * 单张补贴
     */
    @JsonProperty("Subsidy")
    private BigDecimal subsidy;

    /**
     * 是否支持优惠金额补差 true：支持，否则不支持
     */
    @JsonProperty("IsCompensation")
    private Boolean isCompensation;

    /**
     * 展示类型
     *
     * <p>枚举类型: CouponShowType</p>
     */
    @JsonProperty("ShowType")
    private Integer showType;

    /**
     * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    @JsonProperty("PartTimeList")
    private List<Integer> partTimeList;

    /**
     * 每日可用时段
     */
    @JsonProperty("DPTList")
    private List<DailyPartTimeDto> dptList;

    //region 券适用业务

    /**
     * 是否全部业务都支持（true：全部业务都支持核销）（已废弃）
     */
    @Deprecated
    @JsonProperty("IsAllApplyBusiness")
    private Boolean isAllApplyBusiness;

    /**
     * 支持核销的业务渠道集合（CouponChangeChannelV2枚举）（已废弃）
     */
    @Deprecated
    @JsonProperty("ApplyChannelList")
    private List<Integer> applyChannelList;

    //endregion

    /**
     * 操作提示 / 使用提示说明
     */
    @JsonProperty("OperationTips")
    private String operationTips;

    /**
     * 券平台类别（PlatformType 枚举类型）
     */
    @JsonProperty("PlatformType")
    private Integer platformType;
}
