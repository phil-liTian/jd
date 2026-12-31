package com.jd.mallcoo.custom.mp.contract.request.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-11-21
 */
public class UpdateInviteNewActivityCouponRequest extends BaseMallIDRequest {
    /**
     * ID
     */
    @ApiModelProperty(value = "ID", name = "ID")
    @JsonProperty("ID")
    private Long id;
    /**
     * 活动id
     */
    @JsonProperty(value = "ActivityId")
    private long activityId;
    //region 券信息
    /**
     * 券
     */
    @JsonProperty(value = "CouponName")
    private String couponName;
    /**
     * 券副标题
     */
    @JsonProperty(value = "CouponSubtitle")
    private String couponSubtitle;
    /**
     * 券投放ID
     */
    @JsonProperty(value = "PutID")
    private long putID;

    /**
     * 券编码
     */
    @JsonProperty(value = "RuleID")
    private long ruleID;
    /**
     * 券编码编号
     */
    @JsonProperty(value = "RuleNo")
    private String ruleNo;
    /**
     * 投放量
     */
    @JsonProperty(value = "PutInCount")
    private int putInCount;
    /**
     * 更新投放量
     */
    @JsonProperty(value = "UpdatePutInCount")
    private int updatePutInCount;
    /**
     * 是否删除
     */
    @JsonProperty(value = "hasDel")
    private boolean hasDel;

    /**
     * 派发数量
     * 单次派发数量
     */
    @JsonProperty(value = "RewardCount")
    private int rewardCount;
    /**
     * 剩余量
     */
    @JsonProperty(value = "RemainCount")
    private int remainCount;
    //endregion
    //region 商户信息
    /**
     * 商户ID
     */
    @JsonProperty(value = "ShopId")
    private long shopId;
    /**
     * 商户名称
     */
    @JsonProperty(value = "ShopName")
    private String shopName;
    /**
     * 商户logo
     */
    @JsonProperty(value = "ShopLogo")
    private String shopLogo;

    /**
     * 商户头图
     */
    @JsonProperty(value = "ShopPhoto")
    private String shopPhoto;
    //endregion
    //region 额外字段
    /**
     * 分享图
     */
    @JsonProperty(value = "SharePicture")
    private String sharePicture;
    //endregion
    //region 券信息更新
    /**
     * 库存
     */
    @JsonProperty(value = "StoreCount")
    private int storeCount ;

    /**
     * 可用
     */
    @JsonProperty(value = "StoreOverCount")
    private int storeOverCount ;
    /**
     * 券类型
     */
    @JsonProperty(value = "TypeName")
    private String typeName;
    /**
     * 券类型
     */
    @JsonProperty(value = "Type")
    private int type;
    //endregion
    /**
     * 状态
     * 1：正常
     * -1：删除
     */
    @JsonProperty(value = "Status")
    private int status;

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

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public int getUpdatePutInCount() {
        return updatePutInCount;
    }

    public void setUpdatePutInCount(int updatePutInCount) {
        this.updatePutInCount = updatePutInCount;
    }

    public boolean isHasDel() {
        return hasDel;
    }

    public void setHasDel(boolean hasDel) {
        this.hasDel = hasDel;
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

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public int getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(int storeCount) {
        this.storeCount = storeCount;
    }

    public int getStoreOverCount() {
        return storeOverCount;
    }

    public void setStoreOverCount(int storeOverCount) {
        this.storeOverCount = storeOverCount;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}
