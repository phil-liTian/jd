package com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 礼品兑换活动券信息
 */
@Document(collection = "GiftCouponInfo")
public class GiftCouponInfo extends BaseMallIdEntity {

    /**活动ID*/
    @Field(value = "ActivityID")
    private long activityID;


    /**
     * 券编号
     */
    @Field(value = "RuleNo")
    private String ruleNo;

    /**
     * 券类型
     */
    @Field(value = "Type")
    private Integer type;

    /**
     * 券类型
     */
    @Field(value = "TypeName")
    private String typeName;

    /**
     * 券名称
     */
    @Field(value = "CouponName")
    private String couponName;

    /**
     * 券名称
     */
    @Field(value = "SubName")
    private String subName;

    /**
     *  投放量
     */
    @Field(value = "PutInCount")
    private Integer putInCount;

    /**
     *  剩余量
     */
    @Field(value = "RemainCount")
    private Integer remainCount;

    /**
     * 总库存
     */
    @Field(value = "StoreCount")
    private Integer storeCount;

    /**
     * 总可用
     */
    @Field(value = "StoreOverCount")
    private Integer storeOverCount;

    /**
     * 发放方
     */
    @Field(value = "MallOrShopName")
    private String mallOrShopName;

    /**
     * 是否支持口令验证
     */
    @Field(value = "IsPwdForVerify")
    private boolean isPwdForVerify;

    /**券 有效期 备注*/
    @Field(value = "CouponYXQ")
    private String couponYXQ;

    /**
     * 券Icon
     */
    @Field(value = "Icon")
    private String icon;

    /**
     * 限定月领取数量 0;不限制
     */
    @Field(value = "RewardCount")
    private Integer rewardCount;

    /**
     * 券投放ID
     */
    @Field(value = "PutID")
    private long putID;

    /**
     *  券ID
     */
    @Field(value = "RuleID")
    private long ruleID;

    /**礼品名称*/
    @Field(value = "GiftName")
    private String giftName;

    /**备注*/
    @Field(value = "Remarks")
    private String remarks;

    /**区间标识*/
    @Field(value = "GiftIdentifier")
    private String giftIdentifier;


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

    public String getCouponYXQ() {
        return couponYXQ;
    }

    public void setCouponYXQ(String couponYXQ) {
        this.couponYXQ = couponYXQ;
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
}
