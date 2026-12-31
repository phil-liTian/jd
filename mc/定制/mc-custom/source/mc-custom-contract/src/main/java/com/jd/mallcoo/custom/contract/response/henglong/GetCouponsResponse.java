package com.jd.mallcoo.custom.contract.response.henglong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

/**
 * 恒隆分页查询优惠券列表 —— 返回给前端调用方的目标结构。
 * <p>由 {@link GetCouponsDto}（C# 原始返回）映射而来，字段映射规则：</p>
 * <ul>
 *   <li>CouponCode         → VCode，并据此拼接 CodeUrl（service/CreateQrCode?code={VCode}&amp;w=288&amp;h=288）</li>
 *   <li>CouponModelName    → Name</li>
 *   <li>CouponModelType    → Type</li>
 *   <li>EffectBeginTime   → EnableTime</li>
 *   <li>EffectEndTime     → OverdueTime</li>
 *   <li>CouponThumbnailUrl → LogoList（单值包成单元素列表）</li>
 *   <li>TimeDesc           → ValidityPeriodDesc</li>
 *   <li>Status             → UseState</li>
 *   <li>其余字段          → 同名透传（字段名与值不变）</li>
 * </ul>
 * <p>没有对应到原始值的字段也返回（保持 null），以匹配前端约定的固定字段集合。</p>
 *
 * @author liupeng
 */
public class GetCouponsResponse extends CouponResponse {

    @ApiModelProperty(value = "记录总数")
    @JsonProperty("RecordCount")
    private Long recordCount;

    @ApiModelProperty(value = "优惠券列表")
    @JsonProperty("Coupons")
    private List<CouponItem> coupons;

    public Long getRecordCount() {
        return recordCount;
    }

    public void setRecordCount(Long recordCount) {
        this.recordCount = recordCount;
    }

    public List<CouponItem> getCoupons() {
        return coupons;
    }

    public void setCoupons(List<CouponItem> coupons) {
        this.coupons = coupons;
    }

    /**
     * 优惠券列表元素（返回前端的目标字段，共 47 个）。
     * <p>包括：重命名映射字段 + 同名透传原始字段 + 无来源保持 null 的字段。</p>
     */
    public static class CouponItem {

        // ===== 规则编号 =====
        @ApiModelProperty(value = "规则编号")
        @JsonProperty("RuleNo")
        private String ruleNo;

        @ApiModelProperty(value = "集团规则编号")
        @JsonProperty("GroupRuleNo")
        private String groupRuleNo;

        @ApiModelProperty(value = "商铺规则编号")
        @JsonProperty("ShopRuleNo")
        private String shopRuleNo;

        // ===== 名称/类型 =====
        @ApiModelProperty(value = "优惠券名称（由原始 CouponModelName 映射）")
        @JsonProperty("Name")
        private String name;

        @ApiModelProperty(value = "副标题")
        @JsonProperty("Subtitle")
        private String subtitle;

        @ApiModelProperty(value = "单笔消费额")
        @JsonProperty("SingleCosts")
        private BigDecimal singleCosts;

        @ApiModelProperty(value = "减免金额")
        @JsonProperty("ReduceMoney")
        private BigDecimal reduceMoney;

        @ApiModelProperty(value = "抵扣金额")
        @JsonProperty("Deductible")
        private BigDecimal deductible;

        @ApiModelProperty(value = "折扣金额")
        @JsonProperty("DiscountAmount")
        private BigDecimal discountAmount;

        @ApiModelProperty(value = "抵用金额")
        @JsonProperty("InsteadMoney")
        private BigDecimal insteadMoney;

        @ApiModelProperty(value = "抵用时长")
        @JsonProperty("InsteadTime")
        private Integer insteadTime;

        @ApiModelProperty(value = "补贴")
        @JsonProperty("Subsidy")
        private BigDecimal subsidy;

        @ApiModelProperty(value = "展示类型")
        @JsonProperty("ShowType")
        private Integer showType;

        @ApiModelProperty(value = "券类型（枚举映射后）：1代金券 2折扣券 3兑换券 5停车券 15第三方礼品券；由原始 CouponModelType 映射")
        @JsonProperty("Type")
        private Integer type;

        @ApiModelProperty(value = "停车券优惠类型：1=减免时长，2=减免金额；不是停车券返回null")
        @JsonProperty("ParkingFeeType")
        private Integer parkingFeeType;

        @ApiModelProperty(value = "停车券优惠值：减免时长或减免金额具体的值，不是停车券返回null")
        @JsonProperty("ParkingFeeValue")
        private BigDecimal parkingFeeValue;

        // ===== 参与范围 =====
        @ApiModelProperty(value = "参与商场集合")
        @JsonProperty("JoinMallList")
        private List<Long> joinMallList;

        @ApiModelProperty(value = "参与商铺集合")
        @JsonProperty("JoinShopList")
        private List<Long> joinShopList;

        // ===== 券ID/有效期 =====
        @ApiModelProperty(value = "券模板ID")
        @JsonProperty("CouponID")
        private Long couponID;

        @ApiModelProperty(value = "有效开始时间（由原始 EffectBeginTime 映射）")
        @JsonProperty("EnableTime")
        private String enableTime;

        @ApiModelProperty(value = "有效结束时间（由原始 EffectEndTime 映射）")
        @JsonProperty("OverdueTime")
        private String overdueTime;

        @ApiModelProperty(value = "有效期描述（由原始 TimeDesc 映射）")
        @JsonProperty("ValidityPeriodDesc")
        private String validityPeriodDesc;

        @ApiModelProperty(value = "有效期描述（新）")
        @JsonProperty("ValidityPeriodDescNew")
        private String validityPeriodDescNew;

        // ===== 券码/二维码 =====
        @ApiModelProperty(value = "券码（由原始 CouponCode 映射，用于拼接二维码地址）")
        @JsonProperty("VCode")
        private String vCode;

        @ApiModelProperty(value = "二维码图片地址：service/CreateQrCode?code={VCode}&w=288&h=288")
        @JsonProperty("CodeUrl")
        private String codeUrl;

        // ===== 状态 =====
        @ApiModelProperty(value = "券使用状态（枚举映射后）：1已使用 2已过期 3未使用 5领取撤销(券作废) 6废弃；由原始 Status 映射")
        @JsonProperty("UseState")
        private Integer useState;

        @ApiModelProperty(value = "券状态")
        @JsonProperty("State")
        private Integer state;

        // ===== 商场/第三方 =====
        @ApiModelProperty(value = "投放ID")
        @JsonProperty("PICMID")
        private Long picmid;

        @ApiModelProperty(value = "第三方ID")
        @JsonProperty("ThirdPartyID")
        private String thirdPartyID;

        @ApiModelProperty(value = "第三方项ID")
        @JsonProperty("ThirdPartyItemID")
        private String thirdPartyItemID;

        @ApiModelProperty(value = "业务ID")
        @JsonProperty("BussinessID")
        private String bussinessID;

        // ===== 媒体 =====
        @ApiModelProperty(value = "Logo图片集合（由原始 CouponThumbnailUrl 单值包成单元素列表）")
        @JsonProperty("LogoList")
        private List<String> logoList;

        @ApiModelProperty(value = "商场Logo")
        @JsonProperty("MallLogo")
        private String mallLogo;

        @ApiModelProperty(value = "核销方式")
        @JsonProperty("Verification")
        private Integer verification;

        @ApiModelProperty(value = "是否可部分时段使用")
        @JsonProperty("IsPartTimeUse")
        private Boolean isPartTimeUse;

        @ApiModelProperty(value = "平台类型")
        @JsonProperty("PlatformType")
        private Integer platformType;

        @ApiModelProperty(value = "是否补偿")
        @JsonProperty("IsCompensation")
        private Boolean isCompensation;

        @ApiModelProperty(value = "是否第三方券码")
        @JsonProperty("IsThirdVCode")
        private Boolean isThirdVCode;

        // ===== 原始字段（同名透传，未做重命名映射） =====
        @ApiModelProperty(value = "会员券记录ID（原始 CouponId 透传）")
        @JsonProperty("CouponId")
        private String couponId;

        @ApiModelProperty(value = "会员卡号（原始 MemberCode 透传）")
        @JsonProperty("MemberCode")
        private String memberCode;

        @ApiModelProperty(value = "核销扫码二维码内容（原始 CouponQrCodeContent 透传）")
        @JsonProperty("CouponQrCodeContent")
        private String couponQrCodeContent;

        @ApiModelProperty(value = "优惠内容描述（原始 DiscountValueDesc 透传）")
        @JsonProperty("DiscountValueDesc")
        private String discountValueDesc;

        @ApiModelProperty(value = "优惠说明（原始 CouponDiscountDetails 透传）")
        @JsonProperty("CouponDiscountDetails")
        private String couponDiscountDetails;

        @ApiModelProperty(value = "使用须知（原始 CouponUsageInstructions 透传）")
        @JsonProperty("CouponUsageInstructions")
        private String couponUsageInstructions;

        @ApiModelProperty(value = "使用金额门槛类型（原始 UseConditionsType 透传）")
        @JsonProperty("UseConditionsType")
        private Integer useConditionsType;

        @ApiModelProperty(value = "使用金额门槛（原始 UseConditionsAmount 透传）")
        @JsonProperty("UseConditionsAmount")
        private BigDecimal useConditionsAmount;

        @ApiModelProperty(value = "可用时段文字描述（原始 TimeDesc 透传）")
        @JsonProperty("TimeDesc")
        private String timeDesc;

        // ===== getters / setters =====

        public String getRuleNo() {
            return ruleNo;
        }

        public void setRuleNo(String ruleNo) {
            this.ruleNo = ruleNo;
        }

        public String getGroupRuleNo() {
            return groupRuleNo;
        }

        public void setGroupRuleNo(String groupRuleNo) {
            this.groupRuleNo = groupRuleNo;
        }

        public String getShopRuleNo() {
            return shopRuleNo;
        }

        public void setShopRuleNo(String shopRuleNo) {
            this.shopRuleNo = shopRuleNo;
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

        public BigDecimal getSingleCosts() {
            return singleCosts;
        }

        public void setSingleCosts(BigDecimal singleCosts) {
            this.singleCosts = singleCosts;
        }

        public BigDecimal getReduceMoney() {
            return reduceMoney;
        }

        public void setReduceMoney(BigDecimal reduceMoney) {
            this.reduceMoney = reduceMoney;
        }

        public BigDecimal getDeductible() {
            return deductible;
        }

        public void setDeductible(BigDecimal deductible) {
            this.deductible = deductible;
        }

        public BigDecimal getDiscountAmount() {
            return discountAmount;
        }

        public void setDiscountAmount(BigDecimal discountAmount) {
            this.discountAmount = discountAmount;
        }

        public BigDecimal getInsteadMoney() {
            return insteadMoney;
        }

        public void setInsteadMoney(BigDecimal insteadMoney) {
            this.insteadMoney = insteadMoney;
        }

        public Integer getInsteadTime() {
            return insteadTime;
        }

        public void setInsteadTime(Integer insteadTime) {
            this.insteadTime = insteadTime;
        }

        public BigDecimal getSubsidy() {
            return subsidy;
        }

        public void setSubsidy(BigDecimal subsidy) {
            this.subsidy = subsidy;
        }

        public Integer getShowType() {
            return showType;
        }

        public void setShowType(Integer showType) {
            this.showType = showType;
        }

        public Integer getType() {
            return type;
        }

        public void setType(Integer type) {
            this.type = type;
        }

        public Integer getParkingFeeType() {
            return parkingFeeType;
        }

        public void setParkingFeeType(Integer parkingFeeType) {
            this.parkingFeeType = parkingFeeType;
        }

        public BigDecimal getParkingFeeValue() {
            return parkingFeeValue;
        }

        public void setParkingFeeValue(BigDecimal parkingFeeValue) {
            this.parkingFeeValue = parkingFeeValue;
        }

        public List<Long> getJoinMallList() {
            return joinMallList;
        }

        public void setJoinMallList(List<Long> joinMallList) {
            this.joinMallList = joinMallList;
        }

        public List<Long> getJoinShopList() {
            return joinShopList;
        }

        public void setJoinShopList(List<Long> joinShopList) {
            this.joinShopList = joinShopList;
        }

        public Long getCouponID() {
            return couponID;
        }

        public void setCouponID(Long couponID) {
            this.couponID = couponID;
        }

        public String getEnableTime() {
            return enableTime;
        }

        public void setEnableTime(String enableTime) {
            this.enableTime = enableTime;
        }

        public String getOverdueTime() {
            return overdueTime;
        }

        public void setOverdueTime(String overdueTime) {
            this.overdueTime = overdueTime;
        }

        public String getValidityPeriodDesc() {
            return validityPeriodDesc;
        }

        public void setValidityPeriodDesc(String validityPeriodDesc) {
            this.validityPeriodDesc = validityPeriodDesc;
        }

        public String getValidityPeriodDescNew() {
            return validityPeriodDescNew;
        }

        public void setValidityPeriodDescNew(String validityPeriodDescNew) {
            this.validityPeriodDescNew = validityPeriodDescNew;
        }

        public String getVCode() {
            return vCode;
        }

        public void setVCode(String vCode) {
            this.vCode = vCode;
        }

        public String getCodeUrl() {
            return codeUrl;
        }

        public void setCodeUrl(String codeUrl) {
            this.codeUrl = codeUrl;
        }

        public Integer getUseState() {
            return useState;
        }

        public void setUseState(Integer useState) {
            this.useState = useState;
        }

        public Integer getState() {
            return state;
        }

        public void setState(Integer state) {
            this.state = state;
        }

        public Long getPicmid() {
            return picmid;
        }

        public void setPicmid(Long picmid) {
            this.picmid = picmid;
        }

        public String getThirdPartyID() {
            return thirdPartyID;
        }

        public void setThirdPartyID(String thirdPartyID) {
            this.thirdPartyID = thirdPartyID;
        }

        public String getThirdPartyItemID() {
            return thirdPartyItemID;
        }

        public void setThirdPartyItemID(String thirdPartyItemID) {
            this.thirdPartyItemID = thirdPartyItemID;
        }

        public String getBussinessID() {
            return bussinessID;
        }

        public void setBussinessID(String bussinessID) {
            this.bussinessID = bussinessID;
        }

        public List<String> getLogoList() {
            return logoList;
        }

        public void setLogoList(List<String> logoList) {
            this.logoList = logoList;
        }

        public String getMallLogo() {
            return mallLogo;
        }

        public void setMallLogo(String mallLogo) {
            this.mallLogo = mallLogo;
        }

        public Integer getVerification() {
            return verification;
        }

        public void setVerification(Integer verification) {
            this.verification = verification;
        }

        public Boolean getIsPartTimeUse() {
            return isPartTimeUse;
        }

        public void setIsPartTimeUse(Boolean isPartTimeUse) {
            this.isPartTimeUse = isPartTimeUse;
        }

        public Integer getPlatformType() {
            return platformType;
        }

        public void setPlatformType(Integer platformType) {
            this.platformType = platformType;
        }

        public Boolean getIsCompensation() {
            return isCompensation;
        }

        public void setIsCompensation(Boolean isCompensation) {
            this.isCompensation = isCompensation;
        }

        public Boolean getIsThirdVCode() {
            return isThirdVCode;
        }

        public void setIsThirdVCode(Boolean isThirdVCode) {
            this.isThirdVCode = isThirdVCode;
        }

        public String getCouponId() {
            return couponId;
        }

        public void setCouponId(String couponId) {
            this.couponId = couponId;
        }

        public String getMemberCode() {
            return memberCode;
        }

        public void setMemberCode(String memberCode) {
            this.memberCode = memberCode;
        }

        public String getCouponQrCodeContent() {
            return couponQrCodeContent;
        }

        public void setCouponQrCodeContent(String couponQrCodeContent) {
            this.couponQrCodeContent = couponQrCodeContent;
        }

        public String getDiscountValueDesc() {
            return discountValueDesc;
        }

        public void setDiscountValueDesc(String discountValueDesc) {
            this.discountValueDesc = discountValueDesc;
        }

        public String getCouponDiscountDetails() {
            return couponDiscountDetails;
        }

        public void setCouponDiscountDetails(String couponDiscountDetails) {
            this.couponDiscountDetails = couponDiscountDetails;
        }

        public String getCouponUsageInstructions() {
            return couponUsageInstructions;
        }

        public void setCouponUsageInstructions(String couponUsageInstructions) {
            this.couponUsageInstructions = couponUsageInstructions;
        }

        public Integer getUseConditionsType() {
            return useConditionsType;
        }

        public void setUseConditionsType(Integer useConditionsType) {
            this.useConditionsType = useConditionsType;
        }

        public BigDecimal getUseConditionsAmount() {
            return useConditionsAmount;
        }

        public void setUseConditionsAmount(BigDecimal useConditionsAmount) {
            this.useConditionsAmount = useConditionsAmount;
        }

        public String getTimeDesc() {
            return timeDesc;
        }

        public void setTimeDesc(String timeDesc) {
            this.timeDesc = timeDesc;
        }
    }
}
