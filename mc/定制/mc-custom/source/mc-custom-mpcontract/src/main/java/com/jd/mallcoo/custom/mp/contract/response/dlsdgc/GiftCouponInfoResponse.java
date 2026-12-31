package com.jd.mallcoo.custom.mp.contract.response.dlsdgc;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class GiftCouponInfoResponse extends BaseDto {

    /*活动ID*/
    @ApiModelProperty(value = "活动ID")
    private long activityID;

    /// <summary>
    /// 券编号
    /// </summary>
    @ApiModelProperty(value = "券编号")
    private String ruleNo;

    /// <summary>
    /// 券类型
    /// </summary>
    @ApiModelProperty(value = "券类型")
    private Integer type;

    /// <summary>
    /// 券类型
    /// </summary>
    @ApiModelProperty(value = "券类型")
    private String typeName;

    /// <summary>
    /// 券名称
    /// </summary>
    @ApiModelProperty(value = "券名称")
    private String couponName;

    /// <summary>
    /// 券名称
    /// </summary>
    @ApiModelProperty(value = "券名称")
    private String subName;

    /// <summary>
    /// 投放量
    /// </summary>
    @ApiModelProperty(value = "投放量")
    private Integer putInCount;

    /// <summary>
    /// 剩余量
    /// </summary>
    @ApiModelProperty(value = "剩余量")
    private Integer remainCount;

    /// <summary>
    /// 总库存
    /// </summary>
    @ApiModelProperty(value = "总库存")
    private Integer storeCount;

    /// <summary>
    /// 总可用
    /// </summary>
    @ApiModelProperty(value = "总可用")
    private Integer storeOverCount;

    /// <summary>
    /// 发放方
    /// </summary>
    @ApiModelProperty(value = "发放方")
    private String mallOrShopName;

    /// <summary>
    /// 是否支持口令验证
    /// </summary>
    @ApiModelProperty(value = "是否支持口令验证")
    private boolean isPwdForVerify;


    /// <summary>
    /// 券Icon
    /// </summary>
    @ApiModelProperty(value = "券Icon")
    private String icon;

    /// <summary>
    /// 限定月领取数量 0;不限制
    /// </summary>
    @ApiModelProperty(value = "限定月领取数量")
    private Integer rewardCount;

    /// <summary>
    /// 券投放ID
    /// </summary>
    @ApiModelProperty(value = "券投放ID")
    private long putID;

    /// <summary>
    /// 券ID
    /// </summary>
    @ApiModelProperty(value = "券ID")
    private long ruleID;

    /*礼品名称*/
    @ApiModelProperty(value = "礼品名称")
    private String giftName;

    /*备注*/
    @ApiModelProperty(value = "备注")
    private String remarks;

    /*区间标识*/
    @ApiModelProperty(value = "区间标识")
    private String giftIdentifier;


    /**
     * 记录创建时间
     */
    @ApiModelProperty("更新时间")
    private String updateTimeStr;

    /**
     * 记录创建时间
     */
    @ApiModelProperty("创建时间")
    private String createTimeStr;


    /// <summary>
    /// 更新券数量
    /// 添加为正数
    /// 减少为负数
    /// </summary>
    @ApiModelProperty(value = "更新券数量")
    private Integer updatePutInCount;


    public long getActivityID() {
        return activityID;
    }

    public void setActivityID(long activityID) {
        this.activityID = activityID;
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

    public boolean getIsPwdForVerify(){
        return isPwdForVerify;
    }
    public void setIsPwdForVerify(boolean pwdForVerify){
        this.isPwdForVerify = pwdForVerify;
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

    public String getGiftName() {
        return giftName;
    }

    public void setGiftName(String giftName) {
        this.giftName = giftName;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public String getGiftIdentifier() {
        return giftIdentifier;
    }

    public void setGiftIdentifier(String giftIdentifier) {
        this.giftIdentifier = giftIdentifier;
    }

    public String getUpdateTimeStr() {
        return updateTimeStr;
    }

    public void setUpdateTimeStr(String updateTimeStr) {
        this.updateTimeStr = updateTimeStr;
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }


    public Integer getUpdatePutInCount() {
        return updatePutInCount;
    }

    public void setUpdatePutInCount(Integer updatePutInCount) {
        this.updatePutInCount = updatePutInCount;
    }
}
