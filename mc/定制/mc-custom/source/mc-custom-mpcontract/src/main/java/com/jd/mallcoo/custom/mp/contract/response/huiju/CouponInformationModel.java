package com.jd.mallcoo.custom.mp.contract.response.huiju;


import io.swagger.annotations.ApiModelProperty;

import java.io.Serializable;

/**
 * 券信息
 */
public class CouponInformationModel implements Serializable {
    public CouponInformationModel() {
    }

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
     * 券类型
     */
    @ApiModelProperty(value = "券类型名称")
    private String typeName;

    /**
     * 券名称
     */
    @ApiModelProperty(value = "券名称")
    private String couponName;

    /**
     * 券名称
     */
    @ApiModelProperty(value = "券名称副标题")
    private String subName;

    /**
     *  投放量
     */
    @ApiModelProperty(value = "投放量")
    private Integer putInCount;

    /**
     *  剩余量
     */
    @ApiModelProperty(value = "剩余量")
    private Integer remainCount;

    /**
     * 总库存
     */
    @ApiModelProperty(value = "总库存")
    private Integer storeCount;

    /**
     * 总可用
     */
    @ApiModelProperty(value = "总可用")
    private Integer storeOverCount;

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
     * 券投放ID
     */
    @ApiModelProperty(value = "券投放ID")
    private long putID;

    /**
     *  券ID
     */
    @ApiModelProperty(value = "券ID")
    private long ruleID;


    /**
     * 是否支持口令验证
     */
    @ApiModelProperty(value = "是否支持口令验证")
    private boolean hasPwdForVerify;

    /**券 有效期 备注*/
    @ApiModelProperty(value = "券 有效期")
    private String couponYXQ;


    /// <summary>
    /// 更新券数量
    /// 添加为正数
    /// 减少为负数
    /// </summary>
    @ApiModelProperty(value = "更新券数量")
    private Integer updatePutInCount;

    private Integer limit;

    /**
     * 单次发放券数量
     */
    @ApiModelProperty(value = "单次发放券数量")
    private Integer sendCount;

    public Integer getSendCount() {
        return sendCount;
    }

    public void setSendCount(Integer sendCount) {
        this.sendCount = sendCount;
    }

    public Integer getLimit() {
        return limit;
    }

    public void setLimit(Integer limit) {
        this.limit = limit;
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

    public Integer getPutInCount() {
        return putInCount;
    }

    public void setPutInCount(Integer putInCount) {
        this.putInCount = putInCount;
    }

    public Integer getRemainCount() {
        return remainCount;
    }

    public void setRemainCount(Integer remainCount) {
        this.remainCount = remainCount;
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

    public long getPutID() {
        return putID;
    }

    public void setPutID(long putID) {
        this.putID = putID;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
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

    public Integer getUpdatePutInCount() {
        return updatePutInCount;
    }

    public void setUpdatePutInCount(Integer updatePutInCount) {
        this.updatePutInCount = updatePutInCount;
    }
}
