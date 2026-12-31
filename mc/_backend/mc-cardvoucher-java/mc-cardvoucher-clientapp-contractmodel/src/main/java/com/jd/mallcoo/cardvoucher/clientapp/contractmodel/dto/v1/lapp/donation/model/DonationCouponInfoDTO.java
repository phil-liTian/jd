package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.donation.model;

import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity.JoinShopEntity;

import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;

/**
 * 捐赠券信息DTO
 */
public class DonationCouponInfoDTO {

    /**
     * 卡券模板编号
     */
    private String ruleNo;

    /**
     * 券名称(标题)
     */
    private String name;

    /**
     * 副标题
     */
    private String subtitle;

    /**
     * 单张成本[元]
     */
    private Double singleCosts;

    /**
     * 减免金额【代金券专用】
     */
    private Double reduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    private Double deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    private Double discountAmount;

    /**
     * 抵用金额(元)
     */
    private Double insteadMoney;

    /**
     * 抵消时常(分钟)
     */
    private Long insteadTime;

    /**
     * 单张补贴
     */
    private Double subsidy;

    /**
     * 卡券类型
     */
    private Integer type;

    /**
     * 卡券类型描述
     */
    private String typeDesc;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    private Integer verification;

    /**
     * 参与商家集合（核销商户）
     */
    private List<JoinShopEntity> joinShopList;

    /**
     * 券ID
     */
    private Long couponID;

    /**
     * 启用时间
     */
    private LocalDateTime enableTime;

    /**
     * 过期时间
     */
    private LocalDateTime overdueTime;

    /**
     * 券有效期描述
     */
    private String validityPeriodDesc;

    /**
     * 券码
     */
    private String vCode;

    /**
     * 使用状态（单券状态）
     */
    private Integer useState;

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getSubtitle() {
        return subtitle;
    }

    public void setSubtitle(String subtitle) {
        this.subtitle = subtitle;
    }

    public Double getSingleCosts() {
        return singleCosts;
    }

    public void setSingleCosts(Double singleCosts) {
        this.singleCosts = singleCosts;
    }

    public Double getReduceMoney() {
        return reduceMoney;
    }

    public void setReduceMoney(Double reduceMoney) {
        this.reduceMoney = reduceMoney;
    }

    public Double getDeductible() {
        return deductible;
    }

    public void setDeductible(Double deductible) {
        this.deductible = deductible;
    }

    public Double getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(Double discountAmount) {
        this.discountAmount = discountAmount;
    }

    public Double getInsteadMoney() {
        return insteadMoney;
    }

    public void setInsteadMoney(Double insteadMoney) {
        this.insteadMoney = insteadMoney;
    }

    public Long getInsteadTime() {
        return insteadTime;
    }

    public void setInsteadTime(Long insteadTime) {
        this.insteadTime = insteadTime;
    }

    public Double getSubsidy() {
        return subsidy;
    }

    public void setSubsidy(Double subsidy) {
        this.subsidy = subsidy;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getTypeDesc() {
        return typeDesc;
    }

    public void setTypeDesc(String typeDesc) {
        this.typeDesc = typeDesc;
    }

    public Integer getVerification() {
        return verification;
    }

    public void setVerification(Integer verification) {
        this.verification = verification;
    }

    public List<JoinShopEntity> getJoinShopList() {
        return joinShopList;
    }

    public void setJoinShopList(List<JoinShopEntity> joinShopList) {
        this.joinShopList = joinShopList;
    }

    public Long getCouponID() {
        return couponID;
    }

    public void setCouponID(Long couponID) {
        this.couponID = couponID;
    }

    public LocalDateTime getEnableTime() {
        return enableTime;
    }

    public void setEnableTime(LocalDateTime enableTime) {
        this.enableTime = enableTime;
    }

    public LocalDateTime getOverdueTime() {
        return overdueTime;
    }

    public void setOverdueTime(LocalDateTime overdueTime) {
        this.overdueTime = overdueTime;
    }

    public String getValidityPeriodDesc() {
        return validityPeriodDesc;
    }

    public void setValidityPeriodDesc(String validityPeriodDesc) {
        this.validityPeriodDesc = validityPeriodDesc;
    }

    public String getVCode() {
        return vCode;
    }

    public void setVCode(String vCode) {
        this.vCode = vCode;
    }

    public Integer getUseState() {
        return useState;
    }

    public void setUseState(Integer useState) {
        this.useState = useState;
    }
}