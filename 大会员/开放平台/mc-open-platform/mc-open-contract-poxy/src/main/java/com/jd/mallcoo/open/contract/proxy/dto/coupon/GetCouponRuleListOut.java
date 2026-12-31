package com.jd.mallcoo.open.contract.proxy.dto.coupon;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

public class GetCouponRuleListOut {

    /**
     * 卡券模板ID
     */
    @JsonProperty("ID")
    private Long id;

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

//    /**
//     * 参与商场集合（核销商场）
//     */
//    @JsonProperty("JoinMallList")
//    private List<JoinMall> joinMallList;
//
//    /**
//     * 参与商家集合（核销商户）
//     */
//    @JsonProperty("JoinShopList")
//    private List<JoinShop> joinShopList;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]
     */
    @JsonProperty("IsPwdForVerify")
    private Boolean isPwdForVerify;

    /**
     * 微信审核状态
     */
    @JsonProperty("WXCheckState")
    private Integer wxCheckState;

    /**
     * 投放ID
     */
    @JsonProperty("PutInID")
    private Long putInID;

    /**
     * 每人最多领取数量（输入数字正整数）
     */
    @JsonProperty("EPMaxGet")
    private Integer epMaxGet;

    /**
     * 每日最多领取数量（输入数字正整数）
     */
    @JsonProperty("EDMaxGet")
    private Integer edMaxGet;

    /**
     * 每日最多领取数量剩余（输入数字正整数）
     */
    @JsonProperty("EDMaxGetOverplus")
    private Integer edMaxGetOverplus;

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
    private Integer epedMaxGet;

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

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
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

    public String getCoverImage() {
        return coverImage;
    }

    public void setCoverImage(String coverImage) {
        this.coverImage = coverImage;
    }

    public Integer getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(Integer storeCount) {
        this.storeCount = storeCount;
    }

    public Integer getStoreOverGount() {
        return storeOverGount;
    }

    public void setStoreOverGount(Integer storeOverGount) {
        this.storeOverGount = storeOverGount;
    }

    public Integer getPutInStoreCount() {
        return putInStoreCount;
    }

    public void setPutInStoreCount(Integer putInStoreCount) {
        this.putInStoreCount = putInStoreCount;
    }

    public Integer getPutInStoreOverGount() {
        return putInStoreOverGount;
    }

    public void setPutInStoreOverGount(Integer putInStoreOverGount) {
        this.putInStoreOverGount = putInStoreOverGount;
    }

    public Integer getVerification() {
        return verification;
    }

    public void setVerification(Integer verification) {
        this.verification = verification;
    }

    public Boolean getIsPwdForVerify() {
        return isPwdForVerify;
    }

    public void setIsPwdForVerify(Boolean isPwdForVerify) {
        this.isPwdForVerify = isPwdForVerify;
    }

    public Integer getWxCheckState() {
        return wxCheckState;
    }

    public void setWxCheckState(Integer wxCheckState) {
        this.wxCheckState = wxCheckState;
    }

    public Long getPutInID() {
        return putInID;
    }

    public void setPutInID(Long putInID) {
        this.putInID = putInID;
    }

    public Integer getEpMaxGet() {
        return epMaxGet;
    }

    public void setEpMaxGet(Integer epMaxGet) {
        this.epMaxGet = epMaxGet;
    }

    public Integer getEdMaxGet() {
        return edMaxGet;
    }

    public void setEdMaxGet(Integer edMaxGet) {
        this.edMaxGet = edMaxGet;
    }

    public Integer getEdMaxGetOverplus() {
        return edMaxGetOverplus;
    }

    public void setEdMaxGetOverplus(Integer edMaxGetOverplus) {
        this.edMaxGetOverplus = edMaxGetOverplus;
    }

    public Boolean getIsEDMaxGetInfinite() {
        return isEDMaxGetInfinite;
    }

    public void setIsEDMaxGetInfinite(Boolean isEDMaxGetInfinite) {
        this.isEDMaxGetInfinite = isEDMaxGetInfinite;
    }

    public Boolean getIsEPMaxGetInfinite() {
        return isEPMaxGetInfinite;
    }

    public void setIsEPMaxGetInfinite(Boolean isEPMaxGetInfinite) {
        this.isEPMaxGetInfinite = isEPMaxGetInfinite;
    }

    public Integer getEpedMaxGet() {
        return epedMaxGet;
    }

    public void setEpedMaxGet(Integer epedMaxGet) {
        this.epedMaxGet = epedMaxGet;
    }

    public Boolean getIsEPEDMaxGetInfinite() {
        return isEPEDMaxGetInfinite;
    }

    public void setIsEPEDMaxGetInfinite(Boolean isEPEDMaxGetInfinite) {
        this.isEPEDMaxGetInfinite = isEPEDMaxGetInfinite;
    }

    public Boolean getIsThirdVCode() {
        return isThirdVCode;
    }

    public void setIsThirdVCode(Boolean isThirdVCode) {
        this.isThirdVCode = isThirdVCode;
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

    public Boolean getIsCompensation() {
        return isCompensation;
    }

    public void setIsCompensation(Boolean isCompensation) {
        this.isCompensation = isCompensation;
    }

    public Boolean getIsCompenScale() {
        return isCompenScale;
    }

    public void setIsCompenScale(Boolean isCompenScale) {
        this.isCompenScale = isCompenScale;
    }

    public String getValidityDateDesc() {
        return validityDateDesc;
    }

    public void setValidityDateDesc(String validityDateDesc) {
        this.validityDateDesc = validityDateDesc;
    }

    public List<String> getLogoList() {
        return logoList;
    }

    public void setLogoList(List<String> logoList) {
        this.logoList = logoList;
    }
}
