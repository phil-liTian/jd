package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-11-11
 */
@Document(collection = "XTDInviteNewActivityCoupon")
public class InviteNewActivityCoupon extends BaseMallIdEntity {
    /**
     * 活动id
     */
    @Field(value = "ActivityId")
    private long activityId;
    /**
     * 活动id
     */
    @Field(value = "ActivityCouponNo")
    private String activityCouponNo;
    //region 券信息
    /**
     * 券
     */
    @Field(value = "CouponName")
    private String couponName;
    /**
     * 券副标题
     */
    @Field(value = "CouponSubtitle")
    private String couponSubtitle;
    /**
     * 券投放ID
     */
    @Field(value = "PutID")
    private long putID;

    /**
     * 券编码
     */
    @Field(value = "RuleID")
    private long ruleID;
    /**
     * 投放量
     */
    @Field(value = "PutInCount")
    private int putInCount;

    /**
     * 派发数量
     * 单次派发数量
     */
    @Field(value = "RewardCount")
    private int rewardCount;
    /**
     * 剩余量
     */
    @Field(value = "RemainCount")
    private int remainCount;
    //endregion
    //region 商户信息
    /**
     * 商户ID
     */
    @Field(value = "ShopId")
    private long shopId;
    /**
     * 商户名称
     */
    @Field(value = "ShopName")
    private String shopName;
    /**
     * 商户logo
     */
    @Field(value = "ShopLogo")
    private String shopLogo;

    /**
     * 商户头图
     */
    @Field(value = "ShopPhoto")
    private String shopPhoto;
    //endregion
    //region 额外字段
    /**
     * 分享图
     */
    @Field(value = "SharePicture")
    private String sharePicture;
    //endregion
    /**
     * 状态
     * 1：正常
     * -1：删除
     */
    @Field(value = "Status")
    private int status;

    /**
     * 券类型
     */
    @Field(value = "Type")
    private int type;

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getActivityCouponNo() {
        return activityCouponNo;
    }

    public void setActivityCouponNo(String activityCouponNo) {
        this.activityCouponNo = activityCouponNo;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getCouponSubtitle() {
        return couponSubtitle;
    }

    public void setCouponSubtitle(String couponSubtitle) {
        this.couponSubtitle = couponSubtitle;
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

    public int getPutInCount() {
        return putInCount;
    }

    public void setPutInCount(int putInCount) {
        this.putInCount = putInCount;
    }

    public int getRewardCount() {
        return rewardCount;
    }

    public void setRewardCount(int rewardCount) {
        this.rewardCount = rewardCount;
    }

    public int getRemainCount() {
        return remainCount;
    }

    public void setRemainCount(int remainCount) {
        this.remainCount = remainCount;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getShopLogo() {
        return shopLogo;
    }

    public void setShopLogo(String shopLogo) {
        this.shopLogo = shopLogo;
    }

    public String getShopPhoto() {
        return shopPhoto;
    }

    public void setShopPhoto(String shopPhoto) {
        this.shopPhoto = shopPhoto;
    }

    public String getSharePicture() {
        return sharePicture;
    }

    public void setSharePicture(String sharePicture) {
        this.sharePicture = sharePicture;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
