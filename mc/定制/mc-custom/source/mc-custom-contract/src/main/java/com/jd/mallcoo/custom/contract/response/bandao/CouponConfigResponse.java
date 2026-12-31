package com.jd.mallcoo.custom.contract.response.bandao;

import io.swagger.annotations.ApiModelProperty;

/**
 * 券配置响应
 */
public class CouponConfigResponse {

    @ApiModelProperty(value = "券ID")
    private Long couponID;

    @ApiModelProperty(value = "券模版ID")
    private Long ruleID;
    
    @ApiModelProperty(value = "券编号")
    private String ruleNo;
    
    @ApiModelProperty(value = "券名称")
    private String couponName;
    
    @ApiModelProperty(value = "券有效期备注")
    private String couponYXQ;
    
    @ApiModelProperty(value = "分类ID")
    private String categoryId;
    
    @ApiModelProperty(value = "分类名称")
    private String categoryName;
    
    @ApiModelProperty(value = "子分类ID")
    private String itemId;
    
    @ApiModelProperty(value = "子分类名称")
    private String itemName;
    
    @ApiModelProperty(value = "区域ID")
    private String regionId;
    
    @ApiModelProperty(value = "区域名称")
    private String regionName;
    
    @ApiModelProperty(value = "图标URL")
    private String iconUrl;

    /**
     * 券有效期描述【老，为了兼容老版本的小程序】
     */
    @ApiModelProperty(value = "券有效期描述")
    private String ValidityPeriodDesc;
    /**
     * 券有效期描述【新】
     */
    @ApiModelProperty(value = "券有效期描述【新】")
    private String ValidityPeriodDescNew;

    @ApiModelProperty(value = "副标题")
    private String subtitle;

    @ApiModelProperty(value = "单张成本[元]")
    private Double singleCosts;

    @ApiModelProperty(value = "减免金额【代金券专用】")
    private Double reduceMoney;

    @ApiModelProperty(value = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】")
    private Double deductible;

    @ApiModelProperty(value = "折扣额度【折扣券专用】")
    private Double discountAmount;

    @ApiModelProperty(value = "抵用金额(元)")
    private Double insteadMoney;

    @ApiModelProperty(value = "抵消时常(分钟)")
    private Long insteadTime;

    @ApiModelProperty(value = "单张补贴")
    private Double subsidy;

    /**
     * 卡券类型
     * <p>
     * <p>
     * 无意义的，防止某些序列化工具在序列化时报错|0
     * 代金券|1
     * 折扣券|2
     * 兑换券|3
     * 优惠券|4
     * 停车券|5
     * 团购券|6
     * 入场券|7
     */
    @ApiModelProperty(value = "卡券类型")
    private Integer type;

    @ApiModelProperty(value = "启用时间")
    private String enableTime;
    /**
     *
     */
    @ApiModelProperty(value = "过期时间")
    private String overdueTime;

    /**
     * 使用状态（单券状态）
     * 无意义的，防止某些序列化工具在序列化时报错|0
     * 已使用|1
     * 已过期|2
     * 未使用|3
     * 转赠|4
     * 领取撤销（券作废）|5
     * 废弃|6(发券时选择必须全部成功才能成功，但是有部分失败。成功的那部分状态就变为废弃啦)
     */
    @ApiModelProperty(value = "使用状态")
    private Integer useState;

    /**
     * 商场Logo
     */
    @ApiModelProperty(value = "商场Logo")
    private String mallLogo;

    public Long getCouponID() {
        return couponID;
    }

    public void setCouponID(Long couponID) {
        this.couponID = couponID;
    }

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

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getCouponYXQ() {
        return couponYXQ;
    }

    public void setCouponYXQ(String couponYXQ) {
        this.couponYXQ = couponYXQ;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId;
    }

    public String getItemName() {
        return itemName;
    }

    public void setItemName(String itemName) {
        this.itemName = itemName;
    }

    public String getRegionId() {
        return regionId;
    }

    public void setRegionId(String regionId) {
        this.regionId = regionId;
    }

    public String getRegionName() {
        return regionName;
    }

    public void setRegionName(String regionName) {
        this.regionName = regionName;
    }

    public String getIconUrl() {
        return iconUrl;
    }

    public void setIconUrl(String iconUrl) {
        this.iconUrl = iconUrl;
    }

    public String getValidityPeriodDesc() {
        return ValidityPeriodDesc;
    }

    public void setValidityPeriodDesc(String validityPeriodDesc) {
        ValidityPeriodDesc = validityPeriodDesc;
    }

    public String getValidityPeriodDescNew() {
        return ValidityPeriodDescNew;
    }

    public void setValidityPeriodDescNew(String validityPeriodDescNew) {
        ValidityPeriodDescNew = validityPeriodDescNew;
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

    public Integer getUseState() {
        return useState;
    }

    public void setUseState(Integer useState) {
        this.useState = useState;
    }

    public String getMallLogo() {
        return mallLogo;
    }

    public void setMallLogo(String mallLogo) {
        this.mallLogo = mallLogo;
    }
}