package com.jd.mallcoo.tuan.mp.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.common.enums.CardVoucherType;
import com.jd.mallcoo.tuan.mp.core.client.dto.JoinMall;
import com.jd.mallcoo.tuan.mp.core.client.dto.JoinShop;
import lombok.Data;

import java.util.List;

/**
 * 实体
 */
@Data
public class GetCouponRuleListOut {

    /**
     * 卡券模板ID
     */
    @JsonProperty("ID")
    private Long iD;

    /**
     * 卡券模板编号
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
     */
    @JsonProperty("Type")
    private Integer type;

    /**
     * 单张成本[元]
     */
    @JsonProperty("SingleCosts")
    private Double singleCosts;

    /**
     * 减免金额【代金券专用】
     */
    @JsonProperty("ReduceMoney")
    private Double reduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    @JsonProperty("Deductible")
    private Double deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    @JsonProperty("DiscountAmount")
    private Double discountAmount;

    /**
     * 封面图片
     */
    @JsonProperty("CoverImage")
    private String coverImage;

    /**
     * 库存总数(大于等于0)
     */
    @JsonProperty("StoreCount")
    private Integer storeCount;

    /**
     * 剩余库存
     */
    @JsonProperty("StoreOverGount")
    private Integer storeOverGount;

    /**
     * 投放库存总数(大于等于0)
     */
    @JsonProperty("PutInStoreCount")
    private Integer putInStoreCount;

    /**
     * 投放剩余库存
     */
    @JsonProperty("PutInStoreOverGount")
    private Integer putInStoreOverGount;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    @JsonProperty("Verification")
    private Integer verification;

    /**
     * 参与商场集合（核销商场）
     */
    @JsonProperty("JoinMallList")
    private List<JoinMall> joinMallList;

    /**
     * 参与商家集合（核销商户）
     */
    @JsonProperty("JoinShopList")
    private List<JoinShop> joinShopList;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]
     */
    @JsonProperty("IsPwdForVerify")
    private Boolean isPwdForVerify;

    /**
     * 微信审核状态
     */
    @JsonProperty("WXCheckState")
    private Integer wXCheckState;

    /**
     * 投放ID
     */
    @JsonProperty("PutInID")
    private Long putInID;

    /**
     * 每人最多领取数量（输入数字正整数）
     */
    @JsonProperty("EPMaxGet")
    private Integer ePMaxGet;

    /**
     * 每日最多领取数量（输入数字正整数）
     */
    @JsonProperty("EDMaxGet")
    private Integer eDMaxGet;

    /**
     * 每日最多领取数量剩余（输入数字正整数）
     */
    @JsonProperty("EDMaxGetOverplus")
    private Integer eDMaxGetOverplus;

    /**
     * 是否开启每日无限领取
     */
    @JsonProperty("IsEDMaxGetInfinite")
    private Boolean isEDMaxGetInfinite;

    /**
     * 是否开启每人无限领取
     */
    @JsonProperty("IsEPMaxGetInfinite")
    private Boolean isEPMaxGetInfinite;

    /**
     * 每人每日最多领取数量（输入数字正整数）
     */
    @JsonProperty("EPEDMaxGet")
    private Integer ePEDMaxGet;

    /**
     * 是否开启每人每日无限领取
     */
    @JsonProperty("IsEPEDMaxGetInfinite")
    private Boolean isEPEDMaxGetInfinite;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    private Boolean isThirdVCode;

    /**
     * 抵用金额(元)
     */
    @JsonProperty("InsteadMoney")
    private Double insteadMoney;

    /**
     * 抵消时常(分钟)
     */
    @JsonProperty("InsteadTime")
    private Long insteadTime;

    /**
     * 单张补贴
     */
    @JsonProperty("Subsidy")
    private Double subsidy;

    /**
     * 是否支持优惠金额补差 true：支持，否则不支持
     */
    @JsonProperty("IsCompensation")
    private Boolean isCompensation;

    /**
     * 是否开启按补贴比例配置补差 true：开启，false：关闭
     */
    @JsonProperty("IsCompenScale")
    private Boolean isCompenScale;

    /**
     * 券有效期描述
     */
    @JsonProperty("ValidityDateDesc")
    private String validityDateDesc;

    /**
     * 券 Logo 集合
     */
    @JsonProperty("LogoList")
    private List<String> logoList;
}
