package com.jd.mallcoo.custom.mpcore.client.coupon.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * 根据券模板ID获取其对应的券模板详细信息 接口回参DTO
 */
public class GetRuleDetailByIDModel {
    /**
     * 券中心的卡券模板ID
     */
    @JsonProperty("RuleID")
    private Long ruleID;

    /**
     * 券中心的卡券模板编号
     */
    @JsonProperty("RuleNo")
    private String ruleNo;

    /**
     * 券模块的券模板ID
     */
    @JsonProperty("PlatformID")
    private Long platformID;

    /**
     * 卡券模板编号（各券模块自己的编号）
     */
    @JsonProperty("PlatformRuleNo")
    private String platformRuleNo;

    /**
     * 券名称(标题)
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 卡券类型
     */
    @JsonProperty("Type")
    private Integer type;

    /**
     * 副标题
     */
    @JsonProperty("Subtitle")
    private String subtitle;

    /**
     * 单张成本[元]
     */
    @JsonProperty("SingleCosts")
    private Double singleCosts;

    /**
     * 卡券颜色
     */
    @JsonProperty("Color")
    private String color;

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
     * 简介
     */
    @JsonProperty("Desc")
    private String desc;

    /**
     * 封面图片
     */
    @JsonProperty("CoverImage")
    private String coverImage;

    /**
     * 客服电话
     */
    @JsonProperty("ConsumerHotline")
    private String consumerHotline;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    private Boolean isThirdVCode;

    /**
     * 库存总数(大于等于0)
     */
    @JsonProperty("StoreCount")
    private Integer storeCount;

    /**
     * 剩余库存
     */
    @JsonProperty("StoreOverCount")
    private Integer storeOverCount;

    /**
     * 券模板有效期描述
     */
    @JsonProperty("ValidityDateDesc")
    private String validityDateDesc;

    /**
     * 有效期类别
     */
    @JsonProperty("IndateType")
    private Integer indateType;

    /**
     * 固定日期[开始]
     */
    @JsonProperty("FixedDateBegin")
    private String fixedDateBegin;

    /**
     * 固定日期[结束]
     */
    @JsonProperty("FixedDateEnd")
    private String fixedDateEnd;

    /**
     * 延后生效天数
     */
    @JsonProperty("DelayEffectiveDays")
    private Integer delayEffectiveDays;

    /**
     * 延后生效天数的时分秒
     */
    @JsonProperty("DelayEffectiveTime")
    private String delayEffectiveTime;

    /**
     * 有效天数
     */
    @JsonProperty("EffectiveDays")
    private Integer effectiveDays;

    /**
     * 有效天数的时分秒
     */
    @JsonProperty("EffectiveTime")
    private String effectiveTime;

    /**
     * 相对有效期周期类别
     */
    @JsonProperty("DateCycleType")
    private Integer dateCycleType;

    /**
     * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    @JsonProperty("PartTimeList")
    private List<Integer> partTimeList;

    /**
     * 券使用时段描述
     */
    @JsonProperty("PartTimeDesc")
    private String partTimeDesc;

    /**
     * 用户是否可以分享领券链接
     */
    @JsonProperty("IsShareLQLink")
    private Boolean isShareLQLink;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    @JsonProperty("Verification")
    private Integer verification;

    /**
     * 参与商场集合（核销商场）
     */
    @JsonProperty("JoinMallList")
    private List<Object> joinMallList;

    /**
     * 参与商家集合（核销商户）
     */
    @JsonProperty("JoinShopList")
    private List<Object> joinShopList;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]
     */
    @JsonProperty("IsPwdForVerify")
    private Boolean isPwdForVerify;

    /**
     * 操作提示 / 使用提示说明
     */
    @JsonProperty("OperationTips")
    private String operationTips;

    /**
     * 使用须知
     */
    @JsonProperty("UseDesc")
    private String useDesc;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 商场Logo
     */
    @JsonProperty("MallLogo")
    private String mallLogo;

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
    private Double subsidy;

    /**
     * 是否支持优惠金额补差 true：支持，否则不支持
     */
    @JsonProperty("IsCompensation")
    private Boolean isCompensation;

    /**
     * 展示类型
     */
    @JsonProperty("ShowType")
    private Integer showType;

    /**
     * 每日可用时段
     */
    @JsonProperty("DPTList")
    private List<Object> dptList;

    /**
     * 是否全部业务都支持（true：全部业务都支持核销）
     */
    @JsonProperty("IsAllApplyBusiness")
    private Boolean isAllApplyBusiness;

    /**
     * 支持核销的业务渠道集合
     */
    @JsonProperty("ApplyChannelList")
    private List<Object> applyChannelList;

    /**
     * 券平台类别
     */
    @JsonProperty("PlatformType")
    private Integer platformType;

    /**
     * 券使用按钮
     */
    @JsonProperty("UseButton")
    private Object useButton;

    /**
     * 集团ID【集团券有值】
     */
    @JsonProperty("GroupID")
    private Long groupID;

    /**
     * 集团券模板ID【仅集团券模板分配到商场去的此列有值】
     */
    @JsonProperty("GroupRuleID")
    private Long groupRuleID;

    /**
     * 集团券模板编号【仅集团券模板分配到商场去的此列有值】
     */
    @JsonProperty("GroupRuleNo")
    private String groupRuleNo;

    /**
     * 券所属层级
     */
    @JsonProperty("LevelType")
    private Integer levelType;

    /**
     * 备用字段1
     */
    @JsonProperty("Remark1")
    private Object remark1;

    /**
     * 备用字段2
     */
    @JsonProperty("Remark2")
    private Object remark2;

    /**
     * 备用字段3
     */
    @JsonProperty("Remark3")
    private Object remark3;

    /**
     * 备用字段4
     */
    @JsonProperty("Remark4")
    private Object remark4;

    /**
     * 备用字段5
     */
    @JsonProperty("Remark5")
    private Object remark5;

    /**
     * 备用字段6
     */
    @JsonProperty("Remark6")
    private Object remark6;

    /**
     * 备用字段7
     */
    @JsonProperty("Remark7")
    private Object remark7;

    /**
     * 备用字段8
     */
    @JsonProperty("Remark8")
    private Object remark8;

    /**
     * 备用字段9
     */
    @JsonProperty("Remark9")
    private Object remark9;

    /**
     * 备用字段10
     */
    @JsonProperty("Remark10")
    private Object remark10;

    // Getters and Setters
    public Long getRuleID() {
        return ruleID;
    }

    public void setRuleID(Long ruleID) {
        this.ruleID = ruleID;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public Long getPlatformID() {
        return platformID;
    }

    public void setPlatformID(Long platformID) {
        this.platformID = platformID;
    }

    public String getPlatformRuleNo() {
        return platformRuleNo;
    }

    public void setPlatformRuleNo(String platformRuleNo) {
        this.platformRuleNo = platformRuleNo;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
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

    public String getColor() {
        return color;
    }

    public void setColor(String color) {
        this.color = color;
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

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getCoverImage() {
        return coverImage;
    }

    public void setCoverImage(String coverImage) {
        this.coverImage = coverImage;
    }

    public String getConsumerHotline() {
        return consumerHotline;
    }

    public void setConsumerHotline(String consumerHotline) {
        this.consumerHotline = consumerHotline;
    }

    public Boolean getIsThirdVCode() {
        return isThirdVCode;
    }

    public void setIsThirdVCode(Boolean isThirdVCode) {
        this.isThirdVCode = isThirdVCode;
    }

    public Integer getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(Integer storeCount) {
        this.storeCount = storeCount;
    }

    public Integer getStoreOverCount() {
        return storeOverCount;
    }

    public void setStoreOverCount(Integer storeOverCount) {
        this.storeOverCount = storeOverCount;
    }

    public String getValidityDateDesc() {
        return validityDateDesc;
    }

    public void setValidityDateDesc(String validityDateDesc) {
        this.validityDateDesc = validityDateDesc;
    }

    public Integer getIndateType() {
        return indateType;
    }

    public void setIndateType(Integer indateType) {
        this.indateType = indateType;
    }

    public String getFixedDateBegin() {
        return fixedDateBegin;
    }

    public void setFixedDateBegin(String fixedDateBegin) {
        this.fixedDateBegin = fixedDateBegin;
    }

    public String getFixedDateEnd() {
        return fixedDateEnd;
    }

    public void setFixedDateEnd(String fixedDateEnd) {
        this.fixedDateEnd = fixedDateEnd;
    }

    public Integer getDelayEffectiveDays() {
        return delayEffectiveDays;
    }

    public void setDelayEffectiveDays(Integer delayEffectiveDays) {
        this.delayEffectiveDays = delayEffectiveDays;
    }

    public String getDelayEffectiveTime() {
        return delayEffectiveTime;
    }

    public void setDelayEffectiveTime(String delayEffectiveTime) {
        this.delayEffectiveTime = delayEffectiveTime;
    }

    public Integer getEffectiveDays() {
        return effectiveDays;
    }

    public void setEffectiveDays(Integer effectiveDays) {
        this.effectiveDays = effectiveDays;
    }

    public String getEffectiveTime() {
        return effectiveTime;
    }

    public void setEffectiveTime(String effectiveTime) {
        this.effectiveTime = effectiveTime;
    }

    public Integer getDateCycleType() {
        return dateCycleType;
    }

    public void setDateCycleType(Integer dateCycleType) {
        this.dateCycleType = dateCycleType;
    }

    public List<Integer> getPartTimeList() {
        return partTimeList;
    }

    public void setPartTimeList(List<Integer> partTimeList) {
        this.partTimeList = partTimeList;
    }

    public String getPartTimeDesc() {
        return partTimeDesc;
    }

    public void setPartTimeDesc(String partTimeDesc) {
        this.partTimeDesc = partTimeDesc;
    }

    public Boolean getIsShareLQLink() {
        return isShareLQLink;
    }

    public void setIsShareLQLink(Boolean isShareLQLink) {
        this.isShareLQLink = isShareLQLink;
    }

    public Integer getVerification() {
        return verification;
    }

    public void setVerification(Integer verification) {
        this.verification = verification;
    }

    public List<Object> getJoinMallList() {
        return joinMallList;
    }

    public void setJoinMallList(List<Object> joinMallList) {
        this.joinMallList = joinMallList;
    }

    public List<Object> getJoinShopList() {
        return joinShopList;
    }

    public void setJoinShopList(List<Object> joinShopList) {
        this.joinShopList = joinShopList;
    }

    public Boolean getIsPwdForVerify() {
        return isPwdForVerify;
    }

    public void setIsPwdForVerify(Boolean isPwdForVerify) {
        this.isPwdForVerify = isPwdForVerify;
    }

    public String getOperationTips() {
        return operationTips;
    }

    public void setOperationTips(String operationTips) {
        this.operationTips = operationTips;
    }

    public String getUseDesc() {
        return useDesc;
    }

    public void setUseDesc(String useDesc) {
        this.useDesc = useDesc;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public String getMallLogo() {
        return mallLogo;
    }

    public void setMallLogo(String mallLogo) {
        this.mallLogo = mallLogo;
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

    public String getExchangeInfo() {
        return exchangeInfo;
    }

    public void setExchangeInfo(String exchangeInfo) {
        this.exchangeInfo = exchangeInfo;
    }

    public String getYouHuiInfo() {
        return youHuiInfo;
    }

    public void setYouHuiInfo(String youHuiInfo) {
        this.youHuiInfo = youHuiInfo;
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

    public Integer getShowType() {
        return showType;
    }

    public void setShowType(Integer showType) {
        this.showType = showType;
    }

    public List<Object> getDptList() {
        return dptList;
    }

    public void setDptList(List<Object> dptList) {
        this.dptList = dptList;
    }

    public Boolean getIsAllApplyBusiness() {
        return isAllApplyBusiness;
    }

    public void setIsAllApplyBusiness(Boolean isAllApplyBusiness) {
        this.isAllApplyBusiness = isAllApplyBusiness;
    }

    public List<Object> getApplyChannelList() {
        return applyChannelList;
    }

    public void setApplyChannelList(List<Object> applyChannelList) {
        this.applyChannelList = applyChannelList;
    }

    public Integer getPlatformType() {
        return platformType;
    }

    public void setPlatformType(Integer platformType) {
        this.platformType = platformType;
    }

    public Object getUseButton() {
        return useButton;
    }

    public void setUseButton(Object useButton) {
        this.useButton = useButton;
    }

    public Long getGroupID() {
        return groupID;
    }

    public void setGroupID(Long groupID) {
        this.groupID = groupID;
    }

    public Long getGroupRuleID() {
        return groupRuleID;
    }

    public void setGroupRuleID(Long groupRuleID) {
        this.groupRuleID = groupRuleID;
    }

    public String getGroupRuleNo() {
        return groupRuleNo;
    }

    public void setGroupRuleNo(String groupRuleNo) {
        this.groupRuleNo = groupRuleNo;
    }

    public Integer getLevelType() {
        return levelType;
    }

    public void setLevelType(Integer levelType) {
        this.levelType = levelType;
    }

    public Object getRemark1() {
        return remark1;
    }

    public void setRemark1(Object remark1) {
        this.remark1 = remark1;
    }

    public Object getRemark2() {
        return remark2;
    }

    public void setRemark2(Object remark2) {
        this.remark2 = remark2;
    }

    public Object getRemark3() {
        return remark3;
    }

    public void setRemark3(Object remark3) {
        this.remark3 = remark3;
    }

    public Object getRemark4() {
        return remark4;
    }

    public void setRemark4(Object remark4) {
        this.remark4 = remark4;
    }

    public Object getRemark5() {
        return remark5;
    }

    public void setRemark5(Object remark5) {
        this.remark5 = remark5;
    }

    public Object getRemark6() {
        return remark6;
    }

    public void setRemark6(Object remark6) {
        this.remark6 = remark6;
    }

    public Object getRemark7() {
        return remark7;
    }

    public void setRemark7(Object remark7) {
        this.remark7 = remark7;
    }

    public Object getRemark8() {
        return remark8;
    }

    public void setRemark8(Object remark8) {
        this.remark8 = remark8;
    }

    public Object getRemark9() {
        return remark9;
    }

    public void setRemark9(Object remark9) {
        this.remark9 = remark9;
    }

    public Object getRemark10() {
        return remark10;
    }

    public void setRemark10(Object remark10) {
        this.remark10 = remark10;
    }
}