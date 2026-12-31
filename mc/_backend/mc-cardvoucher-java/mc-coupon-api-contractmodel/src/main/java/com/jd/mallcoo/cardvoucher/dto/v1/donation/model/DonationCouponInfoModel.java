package com.jd.mallcoo.cardvoucher.dto.v1.donation.model;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.JoinShop;

/**
 * 转赠对应券相关信息Model
 */
public class DonationCouponInfoModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 卡券模板编号
     */
    private String RuleNo;

    /**
     * 券名称(标题)
     */
    private String Name;

    /**
     * 副标题
     */
    private String Subtitle;

    /**
     * 单张成本[元]
     */
    private Double SingleCosts;

    /**
     * 减免金额【代金券专用】
     */
    private Double ReduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    private Double Deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    private Double DiscountAmount;

    /**
     * 抵用金额(元)
     */
    private Double InsteadMoney;

    /**
     * 抵消时长(分钟)
     */
    private Long InsteadTime;

    /**
     * 单张补贴
     */
    private Double Subsidy;

    /**
     * 卡券类型
     */
    private Integer Type;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    private Integer Verification;

    /**
     * 参与商家集合（核销商户）
     */
    private List<JoinShop> JoinShopList;

    /**
     * 可核销方组织架构节点集合
     */
    private List<CardVoucherRuleOrgDTO> UseNodeList;

    /**
     * 券ID
     */
    private long CouponID;

    /**
     * 启用时间
     */
    private LocalDateTime EnableTime;

    /**
     * 过期时间
     */
    private LocalDateTime OverdueTime;

    /**
     * 券有效期描述
     */
    private String ValidityPeriodDesc;

    /**
     * 券码
     */
    private String VCode;

    /**
     * 使用状态（单券状态）
     */
    private Integer UseState;

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String ruleNo) {
        RuleNo = ruleNo;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getSubtitle() {
        return Subtitle;
    }

    public void setSubtitle(String subtitle) {
        Subtitle = subtitle;
    }

    public Double getSingleCosts() {
        return SingleCosts;
    }

    public void setSingleCosts(Double singleCosts) {
        SingleCosts = singleCosts;
    }

    public Double getReduceMoney() {
        return ReduceMoney;
    }

    public void setReduceMoney(Double reduceMoney) {
        ReduceMoney = reduceMoney;
    }

    public Double getDeductible() {
        return Deductible;
    }

    public void setDeductible(Double deductible) {
        Deductible = deductible;
    }

    public Double getDiscountAmount() {
        return DiscountAmount;
    }

    public void setDiscountAmount(Double discountAmount) {
        DiscountAmount = discountAmount;
    }

    public Double getInsteadMoney() {
        return InsteadMoney;
    }

    public void setInsteadMoney(Double insteadMoney) {
        InsteadMoney = insteadMoney;
    }

    public Long getInsteadTime() {
        return InsteadTime;
    }

    public void setInsteadTime(Long insteadTime) {
        InsteadTime = insteadTime;
    }

    public Double getSubsidy() {
        return Subsidy;
    }

    public void setSubsidy(Double subsidy) {
        Subsidy = subsidy;
    }

    public Integer getType() {
        return Type;
    }

    public void setType(Integer type) {
        Type = type;
    }

    public Integer getVerification() {
        return Verification;
    }

    public void setVerification(Integer verification) {
        Verification = verification;
    }

    public List<JoinShop> getJoinShopList() {
        return JoinShopList;
    }

    public void setJoinShopList(List<JoinShop> joinShopList) {
        JoinShopList = joinShopList;
    }

    public List<CardVoucherRuleOrgDTO> getUseNodeList() {
        return UseNodeList;
    }

    public void setUseNodeList(List<CardVoucherRuleOrgDTO> useNodeList) {
        UseNodeList = useNodeList;
    }

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long couponID) {
        CouponID = couponID;
    }

    public LocalDateTime getEnableTime() {
        return EnableTime;
    }

    public void setEnableTime(LocalDateTime enableTime) {
        EnableTime = enableTime;
    }

    public LocalDateTime getOverdueTime() {
        return OverdueTime;
    }

    public void setOverdueTime(LocalDateTime overdueTime) {
        OverdueTime = overdueTime;
    }

    public String getValidityPeriodDesc() {
        return ValidityPeriodDesc;
    }

    public void setValidityPeriodDesc(String validityPeriodDesc) {
        ValidityPeriodDesc = validityPeriodDesc;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String vCode) {
        VCode = vCode;
    }

    public Integer getUseState() {
        return UseState;
    }

    public void setUseState(Integer useState) {
        UseState = useState;
    }
}