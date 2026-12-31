package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 获取投放的券模板基本信息列表 出参
 */
@Data
public class GetRuleByPutIDsResponse {

    /**
     * 券模板ID
     */
    @JsonProperty("CouponRuleID")
    private long couponRuleID;

    /**
     * 券模板编号
     */
    @JsonProperty("RuleNo")
    private String ruleNo;

    /**
     * 原投放ID已废弃，实际返回券模板ID（CVRID）的值
     */
    @JsonProperty("PICMID")
    private long picmid;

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
     * 单张成本[元]
     */
    @JsonProperty("SingleCosts")
    private double singleCosts;

    /**
     * 卡券类型（CardVoucherType 枚举类型）
     */
    @JsonProperty("Type")
    private int type;

    /**
     * 卡券类型描述
     */
    @JsonProperty("TypeDesc")
    private String typeDesc;

    /**
     * 券有效期描述
     */
    @JsonProperty("ValidityPeriod")
    private String validityPeriod;

    /**
     * 券Logo集合（已废弃）
     */
    @JsonProperty("LogoList")
    @Deprecated
    private List<String> logoList;

    /**
     * 商场Logo（已废弃）
     */
    @JsonProperty("MallLogo")
    @Deprecated
    private String mallLogo;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）（VerificationType 枚举类型）（已废弃）
     */
    @JsonProperty("Verification")
    @Deprecated
    private int verification;

    /**
     * 参与商场集合（已废弃，改用UseNodeList字段）
     */
    @JsonProperty("JoinMallList")
    @Deprecated
    private List<JoinMallDto> joinMallList;

    /**
     * 参与商家集合（已废弃，改用UseNodeList字段）
     */
    @JsonProperty("JoinShopList")
    @Deprecated
    private List<JoinShopDto> joinShopList;

    /**
     * 可核销方组织架构节点集合
     */
    @JsonProperty("UseNodeList")
    private List<NodeDto> useNodeList;

    /**
     * 券平台类别（PlatformType 枚举类型）
     */
    @JsonProperty("PlatformType")
    private int platformType;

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
     * 抵用金额(元)
     */
    @JsonProperty("InsteadMoney")
    private double insteadMoney;

    /**
     * 抵消时常(分钟)
     */
    @JsonProperty("InsteadTime")
    private long insteadTime;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    private boolean isThirdVCode;

    /**
     * 客服电话
     */
    @JsonProperty("ConsumerHotline")
    private String consumerHotline;

    /**
     * 简介
     */
    @JsonProperty("Desc")
    private String desc;

    /**
     * 有效期类别（IndateType 枚举类型）
     */
    @JsonProperty("IndateType")
    private int indateType;

    /**
     * 固定日期[开始]
     */
    @JsonProperty("FixedDateBegin")
    private LocalDateTime fixedDateBegin;

    /**
     * 固定日期[结束]
     */
    @JsonProperty("FixedDateEnd")
    private LocalDateTime fixedDateEnd;

    /**
     * 延后生效天数
     */
    @JsonProperty("DelayEffectiveDays")
    private int delayEffectiveDays;

    /**
     * 延后生效天数的时分秒
     */
    @JsonProperty("DelayEffectiveTime")
    private String delayEffectiveTime;

    /**
     * 有效天数
     */
    @JsonProperty("EffectiveDays")
    private int effectiveDays;

    /**
     * 有效天数的时分秒
     */
    @JsonProperty("EffectiveTime")
    private String effectiveTime;

    /**
     * 相对有效期周期类别（DateCycleType 枚举类型）
     */
    @JsonProperty("DateCycleType")
    private int dateCycleType;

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

    /**
     * 使用须知
     */
    @JsonProperty("UseDesc")
    private String useDesc;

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
    private double subsidy;

    /**
     * 库存总数(大于等于0)
     */
    @JsonProperty("StoreCount")
    private int storeCount;

    /**
     * 剩余库存
     */
    @JsonProperty("StoreOverCount")
    private int storeOverCount;

    /**
     * 库存总数(大于等于0)（已废弃）
     */
    @JsonProperty("PutStoreCount")
    @Deprecated
    private int putStoreCount;

    /**
     * 剩余库存（已废弃）
     */
    @JsonProperty("PutStoreOverCount")
    @Deprecated
    private int putStoreOverCount;

    /**
     * 每人最多领取数量（已废弃）
     */
    @JsonProperty("EPMaxGet")
    @Deprecated
    private int ePMaxGet;

    /**
     * 是否开启每人无限领取（已废弃）
     */
    @JsonProperty("IsEPMaxGetInfinite")
    @Deprecated
    private boolean isEPMaxGetInfinite;

    /**
     * 每日最多领取数量（已废弃）
     */
    @JsonProperty("EDMaxGet")
    @Deprecated
    private int eDMaxGet;

    /**
     * 是否开启每日无限领取（已废弃）
     */
    @JsonProperty("IsEDMaxGetInfinite")
    @Deprecated
    private boolean isEDMaxGetInfinite;

    /**
     * 每人每日最多领取数量（已废弃）
     */
    @JsonProperty("EPEDMaxGet")
    @Deprecated
    private int ePEDMaxGet;

    /**
     * 是否开启每人每日无限领取（已废弃）
     */
    @JsonProperty("IsEPEDMaxGetInfinite")
    @Deprecated
    private boolean isEPEDMaxGetInfinite;

    /**
     * 指定用户已领取数量（已废弃）
     */
    @JsonProperty("EPGet")
    @Deprecated
    private int ePGet;

    /**
     * 今日已领取数量（已废弃）
     */
    @JsonProperty("EDGet")
    @Deprecated
    private int eDGet;

    /**
     * 指定用户今日最多领取数量（已废弃）
     */
    @JsonProperty("EPEDGet")
    @Deprecated
    private int ePEDGet;

    public boolean getIsThirdVCode() {
        return isThirdVCode;
    }

    public void setIsThirdVCode(boolean thirdVCode) {
        isThirdVCode = thirdVCode;
    }

    public boolean getIsEPMaxGetInfinite() {
        return isEPMaxGetInfinite;
    }

    public void setIsEPMaxGetInfinite(boolean EPMaxGetInfinite) {
        isEPMaxGetInfinite = EPMaxGetInfinite;
    }

    public boolean getIsEDMaxGetInfinite() {
        return isEDMaxGetInfinite;
    }

    public void setIsEDMaxGetInfinite(boolean EDMaxGetInfinite) {
        isEDMaxGetInfinite = EDMaxGetInfinite;
    }

    public boolean getIsEPEDMaxGetInfinite() {
        return isEPEDMaxGetInfinite;
    }

    public void setIsEPEDMaxGetInfinite(boolean EPEDMaxGetInfinite) {
        isEPEDMaxGetInfinite = EPEDMaxGetInfinite;
    }
}
