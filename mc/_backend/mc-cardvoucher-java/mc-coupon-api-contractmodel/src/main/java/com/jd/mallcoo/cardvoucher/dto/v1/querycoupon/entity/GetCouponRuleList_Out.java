package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.List;

/**
 * 获取券模板列表 实体
 */
@Data
@Schema(description = "获取券模板列表 实体")
public class GetCouponRuleList_Out implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 卡券模板ID
     */
    @JsonProperty("ID")
    @Schema(description = "卡券模板ID")
    private Long id;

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
     * 封面图片
     */
    @JsonProperty("CoverImage")
    @Schema(description = "封面图片")
    private String coverImage;

    /**
     * 库存总数(大于等于0)
     */
    @JsonProperty("StoreCount")
    @Schema(description = "库存总数(大于等于0)")
    private Integer storeCount;

    /**
     * 剩余库存
     */
    @JsonProperty("StoreOverGount")
    @Schema(description = "剩余库存")
    private Integer storeOverGount;

    /**
     * 投放库存总数(大于等于0)
     */
    @JsonProperty("PutInStoreCount")
    @Schema(description = "投放库存总数(大于等于0)")
    private Integer putInStoreCount;

    /**
     * 投放剩余库存
     */
    @JsonProperty("PutInStoreOverGount")
    @Schema(description = "投放剩余库存")
    private Integer putInStoreOverGount;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 参与商家集合（核销商户）
     */
    @JsonProperty("JoinShopList")
    @Schema(description = "参与商家集合（核销商户）")
    private List<JoinShop> joinShopList;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]
     */
    @JsonProperty("IsPwdForVerify")
    @Schema(description = "是否开启口令验证[如果启用了微信券体系，没有此选项]")
    private Boolean isPwdForVerify;

    /**
     * 微信审核状态
     * <p>枚举类型: CheckState</p>
     */
    @JsonProperty("WXCheckState")
    @Schema(description = "微信审核状态")
    private Integer wxCheckState;

    /**
     * 投放ID
     */
    @JsonProperty("PutInID")
    @Schema(description = "投放ID")
    private Long putInID;

    /**
     * 每人最多领取数量（输入数字正整数）
     */
    @JsonProperty("EPMaxGet")
    @Schema(description = "每人最多领取数量（输入数字正整数）")
    private Integer epMaxGet;

    /**
     * 每日最多领取数量（输入数字正整数）
     */
    @JsonProperty("EDMaxGet")
    @Schema(description = "每日最多领取数量（输入数字正整数）")
    private Integer edMaxGet;

    /**
     * 每日最多领取数量剩余（输入数字正整数）
     */
    @JsonProperty("EDMaxGetOverplus")
    @Schema(description = "每日最多领取数量剩余（输入数字正整数）")
    private Integer edMaxGetOverplus;

    /**
     * 是否开启每日无限领取
     */
    @JsonProperty("IsEDMaxGetInfinite")
    @Schema(description = "是否开启每日无限领取")
    private Boolean isEDMaxGetInfinite;

    /**
     * 是否开启每人无限领取
     */
    @JsonProperty("IsEPMaxGetInfinite")
    @Schema(description = "是否开启每人无限领取")
    private Boolean isEPMaxGetInfinite;

    /**
     * 每人每日最多领取数量（输入数字正整数）
     */
    @JsonProperty("EPEDMaxGet")
    @Schema(description = "每人每日最多领取数量（输入数字正整数）")
    private Integer epedMaxGet;

    /**
     * 是否开启每人每日无限领取
     */
    @JsonProperty("IsEPEDMaxGetInfinite")
    @Schema(description = "是否开启每人每日无限领取")
    private Boolean isEPEDMaxGetInfinite;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    @Schema(description = "是否第三方券")
    private Boolean isThirdVCode;

    //region 停车券专用字段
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
     * 单张补贴【元】
     */
    @JsonProperty("Subsidy")
    @Schema(description = "单张补贴【元】")
    private BigDecimal subsidy;

    /**
     * 券有效期描述
     */
    @JsonProperty("ValidityDateDesc")
    @Schema(description = "券有效期描述")
    private String validityDateDesc;

    /**
     * 券 Logo 集合
     */
    @JsonProperty("LogoList")
    @Schema(description = "券 Logo 集合")
    private List<String> logoList;

    @Schema(description = "可核销方集合", required = false)
    private List<NodeDto> UseNodeList;
}
