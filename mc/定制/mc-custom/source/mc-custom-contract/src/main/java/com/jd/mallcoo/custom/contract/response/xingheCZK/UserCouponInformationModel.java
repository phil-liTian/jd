package com.jd.mallcoo.custom.contract.response.xingheCZK;

import io.swagger.annotations.ApiModelProperty;

/**
 * 用户券信息
 */
public class UserCouponInformationModel {

    /**
     *  券ID
     */
    @ApiModelProperty(value = "券ID")
    private long ruleID;

    /**
     * 券编号
     */
    @ApiModelProperty(value = "券编号")
    private String ruleNo;

    /**
     * 券类型
     */
    @ApiModelProperty(value = "券类型")
    private Integer type;

    /**
     * 券类型名称
     */
    @ApiModelProperty(value = "券类型名称")
    private String typeName;

    /**
     * 券名称
     */
    @ApiModelProperty(value = "券名称")
    private String couponName;

    /**
     * 券名称副标题
     */
    @ApiModelProperty(value = "券名称副标题")
    private String subName;

    /**
     * 发放方
     */
    @ApiModelProperty(value = "发放方")
    private String mallOrShopName;

    /**
     * 券Icon
     */
    @ApiModelProperty(value = "券Icon")
    private String icon;

    /**
     * 限定月领取数量 0;不限制
     */
    @ApiModelProperty(value = "限定月领取数量")
    private Integer rewardCount;

    /**
     * 是否支持口令验证
     */
    @ApiModelProperty(value = "是否支持口令验证")
    private boolean hasPwdForVerify;

    /**券 有效期 备注*/
    @ApiModelProperty(value = "券有效期")
    private String couponYXQ;

    @ApiModelProperty(value = "券码")
    private String vCode;

    /**
     * 减免金额【代金券专用】
     */
    @ApiModelProperty(value = "减免金额")
    private Double reduceMoney;
    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    @ApiModelProperty(value = "抵扣条件")
    private Double deductible;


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

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getSubName() {
        return subName;
    }

    public void setSubName(String subName) {
        this.subName = subName;
    }

    public String getMallOrShopName() {
        return mallOrShopName;
    }

    public void setMallOrShopName(String mallOrShopName) {
        this.mallOrShopName = mallOrShopName;
    }

    public String getIcon() {
        return icon;
    }

    public void setIcon(String icon) {
        this.icon = icon;
    }

    public Integer getRewardCount() {
        return rewardCount;
    }

    public void setRewardCount(Integer rewardCount) {
        this.rewardCount = rewardCount;
    }

    public boolean isHasPwdForVerify() {
        return hasPwdForVerify;
    }

    public void setHasPwdForVerify(boolean hasPwdForVerify) {
        this.hasPwdForVerify = hasPwdForVerify;
    }

    public String getCouponYXQ() {
        return couponYXQ;
    }

    public void setCouponYXQ(String couponYXQ) {
        this.couponYXQ = couponYXQ;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }
}
