package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 获取券明细分页列表接口 回参DTO
 */
@Data
@Schema(description = "获取券明细分页列表接口 回参DTO")
public class CouponInfoPageModel {

    /**
     * 券ID
     */
    @JsonProperty("ID")
    @Schema(description = "券ID")
    private Long id;

    /**
     * 卡券模板ID（券中心的模板ID）
     */
    @JsonProperty("CouponCenterRuleID")
    @Schema(description = "卡券模板ID（券中心的模板ID）")
    private Long couponCenterRuleID;

    /**
     * 券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "券模板编号")
    private String ruleNo;

    /**
     * 卡券类型
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 卡券名称
     */
    @JsonProperty("Name")
    @Schema(description = "卡券名称")
    private String name;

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
    private Long mallID;

    /**
     * 商场名
     */
    @JsonProperty("MallName")
    @Schema(description = "商场名")
    private String mallName;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "昵称")
    private String nickName;

    /**
     * 会员号
     */
    @JsonProperty("CardNo")
    @Schema(description = "会员号")
    private String cardNo;

    /**
     * 手机号码
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号码")
    private String mobile;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     *
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 核销来源（1：猫管家 2：后台 3：口令核销 4：系统 6：开放平台）
     *
     * <p>枚举类型: CouponChangeChannelV2</p>
     */
    @JsonProperty("VerificationSource")
    @Schema(description = "核销来源（1：猫管家 2：后台 3：口令核销 4：系统 6：开放平台）")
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
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime operatorTime;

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
     * 验证码
     */
    @JsonProperty("VCode")
    @Schema(description = "验证码")
    private String vCode;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime createTime;

    /**
     * 最后修改时间
     */
    @JsonProperty("UpdateTime")
    @Schema(description = "最后修改时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime updateTime;

    /**
     * 使用状态（单券状态）
     *
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private Integer useState;

    /**
     * 状态
     *
     * <p>枚举类型: State</p>
     */
    @JsonProperty("State")
    @Schema(description = "状态")
    private Integer state;

    /**
     * 领取时间
     */
    @JsonProperty("ReceiveTime")
    @Schema(description = "领取时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime receiveTime;

    /**
     * 券平台类别（1：猫酷券）
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券平台类别（1：猫酷券）")
    private Integer platformType;

    /**
     * 核销方版本ID
     */
    @JsonProperty("VerifiRuleVersionID")
    @Schema(description = "核销方版本ID")
    private Long verifiRuleVersionID;

    /**
     * 第三方名称【一级渠道名称】
     */
    @JsonProperty("ThirdPartyName")
    @Schema(description = "第三方名称【一级渠道名称】")
    private String thirdPartyName;

    /**
     * 券投放主体类型
     *
     * <p>枚举类型: PutInLevelType</p>
     */
    @JsonProperty("PutInLevelType")
    @Schema(description = "券投放主体类型")
    private Integer putInLevelType;

    /**
     * 副标题
     */
    @JsonProperty("Subtitle")
    @Schema(description = "副标题")
    private String subtitle;

    /**
     * 单张成本[元]
     */
    @JsonProperty("SingleCosts")
    @Schema(description = "单张成本[元]")
    private double singleCosts;

    /**
     * 减免金额【代金券专用】
     */
    @JsonProperty("ReduceMoney")
    @Schema(description = "减免金额【代金券专用】")
    private Double reduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    @JsonProperty("Deductible")
    @Schema(description = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】")
    private Double deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    @JsonProperty("DiscountAmount")
    @Schema(description = "折扣额度【折扣券专用】")
    private Double discountAmount;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]
     */
    @JsonProperty("IsPwdForVerify")
    @Schema(description = "是否开启口令验证[如果启用了微信券体系，没有此选项]")
    private Boolean isPwdForVerify;

    /**
     * 抵用金额(元)
     */
    @JsonProperty("InsteadMoney")
    @Schema(description = "抵用金额(元)")
    private double insteadMoney;

    /**
     * 抵消时常(分钟)
     */
    @JsonProperty("InsteadTime")
    @Schema(description = "抵消时常(分钟)")
    private Long insteadTime;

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
    private double subsidy;

    /**
     * 发券渠道描述
     */
    @JsonProperty("PICName")
    @Schema(description = "发券渠道描述")
    private String picName;

    /**
     * 是否支持转赠（true：支持，false：不支持）
     */
    @JsonProperty("IsDonation")
    @Schema(description = "是否支持转赠（true：支持，false：不支持）")
    private Boolean isDonation;

    /**
     * 可转赠次数
     */
    @JsonProperty("DonationCount")
    @Schema(description = "可转赠次数")
    private Integer donationCount;
}
