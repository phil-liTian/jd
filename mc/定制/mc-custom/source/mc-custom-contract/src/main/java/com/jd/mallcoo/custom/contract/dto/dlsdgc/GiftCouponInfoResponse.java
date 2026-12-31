package com.jd.mallcoo.custom.contract.dto.dlsdgc;
import io.swagger.annotations.ApiModelProperty;

public class GiftCouponInfoResponse {

    /**活动ID*/
    @ApiModelProperty(value = "活动ID")
    private long activityID;

    /**
     *  券编号
     */
    @ApiModelProperty(value = "券编号")
    private String ruleNo;

    /**
     * 券类型
     */
    @ApiModelProperty(value = "券类型")
    private Integer type;

    /**
     *券类型
     */
    @ApiModelProperty(value = "券类型")
    private String typeName;

    /**
     * 券名称
     */
    @ApiModelProperty(value = "券名称")
    private String couponName;

    /**
     *  券名称
     */
    @ApiModelProperty(value = "券名称")
    private String subName;

    /**
     * 投放量
     */
    @ApiModelProperty(value = "投放量")
    private Integer putInCount;

    /**
     * 剩余量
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
     *  是否支持口令验证
     */
    @ApiModelProperty(value = "是否支持口令验证")
    private boolean isPwdForVerify;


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
     * 券ID
     */
    @ApiModelProperty(value = "券ID")
    private long ruleID;

    /**
     * 礼品名称
     */
    @ApiModelProperty(value = "礼品名称")
    private String giftName;

    /**
     * 备注
     */
    @ApiModelProperty(value = "备注")
    private String remarks;

    /**
     * 区间标识
     */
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


    /**
     * 更新券数量
     * 添加为正数
     * 减少为负数
     */
    @ApiModelProperty(value = "更新券数量")
    private Integer updatePutInCount;
    /**
     *
     */
    @ApiModelProperty(value = "礼品ID")
    private Long id;

    public boolean isPwdForVerify() {
        return isPwdForVerify;
    }

    public void setPwdForVerify(boolean pwdForVerify) {
        isPwdForVerify = pwdForVerify;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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
