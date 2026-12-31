package com.jd.mallcoo.custom.contract.dto.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class RecordByShareNoDto {
    /**
     *分享的唯一Id(用于分享，不规则，无法调整)
     */
    @JsonProperty(value = "RecordNo")
    @ApiModelProperty(value = "分享的唯一Id(用于分享，不规则，无法调整)",name = "RecordNo")
    private String  recordNo;
    /**
     * 活动ID
     */
    @ApiModelProperty(value = "活动ID",name = "ActivityId")
    @JsonProperty("ActivityId")
    private long activityId;

    /**
     *商户&券ID
     */
    @JsonProperty(value = "ActivityCouponId")
    @ApiModelProperty(value = "活动ID",name = "ActivityCouponId")
    private long activityCouponId;
    //region 分享人信息
    /**
     * 分享人用户ID
     * 如果自领取则则为0
     */
    @JsonProperty(value = "SharerId")
    @ApiModelProperty(value = "分享人用户ID",name = "SharerId")
    private long sharerId;
    /**
     * 分享人昵称
     */
    @JsonProperty(value = "SharerNickName")
    @ApiModelProperty(value = "分享人昵称",name = "SharerNickName")
    private String sharerNickName;
    //endregion
    //region 券相关
    /**
     * 券
     */
    @JsonProperty(value = "CouponName")
    @ApiModelProperty(value = "券",name = "CouponName")
    private String couponName;
    /**
     * 券副标题
     */
    @JsonProperty(value = "CouponSubtitle")
    @ApiModelProperty(value = "券副标题",name = "CouponSubtitle")
    private String couponSubtitle;
    /**
     * 剩余量
     */
    @JsonProperty(value = "RemainCount")
    @ApiModelProperty(value = "剩余量",name = "RemainCount")
    private int remainCount;
    //endregion
    //region 状态
    /**
     * 领取状态
     * 1：正常
     * 0：待领取
     * -1：删除
     */
    @JsonProperty(value = "ReceiverStatus")
    @ApiModelProperty(value =  "领取状态(1：已领取，0：待领取，-1：领取失败)",name = "ReceiverStatus")
    private int receiverStatus;
    //endregion
    //region 商户信息
    /**
     * 商户ID
     */
    @JsonProperty(value = "ShopId")
    @ApiModelProperty(value =  "商户ID",name = "ShopId")
    private long shopId;
    /**
     * 商户名称
     */
    @JsonProperty(value = "ShopName")
    @ApiModelProperty(value =  "商户名称",name = "ShopName")
    private String shopName;
    /**
     * 商户logo
     */
    @JsonProperty(value = "ShopLogo")
    @ApiModelProperty(value =  "商户logo",name = "ShopLogo")
    private String shopLogo;

    /**
     * 商户头图
     */
    @JsonProperty(value = "ShopPhoto")
    @ApiModelProperty(value =  "商户头图",name = "ShopPhoto")
    private String shopPhoto;
    //endregion


    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public long getSharerId() {
        return sharerId;
    }

    public void setSharerId(long sharerId) {
        this.sharerId = sharerId;
    }

    public String getSharerNickName() {
        return sharerNickName;
    }

    public void setSharerNickName(String sharerNickName) {
        this.sharerNickName = sharerNickName;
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

    public int getRemainCount() {
        return remainCount;
    }

    public void setRemainCount(int remainCount) {
        this.remainCount = remainCount;
    }

    public int getReceiverStatus() {
        return receiverStatus;
    }

    public void setReceiverStatus(int receiverStatus) {
        this.receiverStatus = receiverStatus;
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

    public long getActivityCouponId() {
        return activityCouponId;
    }

    public void setActivityCouponId(long activityCouponId) {
        this.activityCouponId = activityCouponId;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }
}
