package com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-11-23
 */
public class InviteNewRecordDto  extends BaseEntityDto {
    /**
     * 分享的唯一Id(用于分享，不规则，无法调整)
     */
    @JsonProperty(value = "RecordNo")
    private String recordNo;
    /**
     * 活动ID
     */
    @JsonProperty(value = "ActivityId")
    private long activityId;
    /**
     *
     */
    @JsonProperty(value = "ActivityCouponId")
    private long activityCouponId;
    //region 分享人信息
    /**
     * 分享人手机号
     * 如果自领取则为空
     */
    @JsonProperty(value = "SharerMobile")
    private String sharerMobile;
    /**
     * 分享人昵称
     */
    @JsonProperty(value = "SharerNickName")
    private String sharerNickName;
    //endregion
    //region 领取人
    /**
     * 领取人手机号
     * 如果自领取则为空
     */
    @JsonProperty(value = "ReceiverMobile")
    private String receiverMobile;
    /**
     * 领取人昵称
     */
    @JsonProperty(value = "ReceiverNickName")
    private String receiverNickName;
    /**
     * 领取时间
     */
    @JsonProperty(value = "ReceiveTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime receiveTime;
    //endregion
    //region 券相关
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
    //endregion
    //region 商户相关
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
    //endregion
    //region 状态
    /**
     * 领取状态
     * 1：正常
     * 0：待领取
     * -1：领取失败
     * -2：草稿
     */
    @JsonProperty(value = "ReceiverStatus")
    private int receiverStatus;
    /**
     * 领取备注
     */
    @JsonProperty(value = "ReceiverRemarks")
    private String receiverRemarks;
    /**
     * 是否已使用
     */
    @JsonProperty(value = "HasUse")
    private boolean hasUse;
    /**
     * 使用时间
     */
    @JsonProperty(value = "UseTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime useTime;
    //endregion
    /**
     * 领取奖励ID
     * 没奖励则为空
     */
    @JsonProperty(value = "ReceiveRewardId")
    private Long receiveRewardId;
    /**
     * 核销奖励ID
     * 没奖励则为空
     */
    @JsonProperty(value = "WriteOffRewardId")
    private Long writeOffRewardId;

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

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public long getActivityCouponId() {
        return activityCouponId;
    }

    public void setActivityCouponId(long activityCouponId) {
        this.activityCouponId = activityCouponId;
    }

    public String getSharerMobile() {
        return sharerMobile;
    }

    public void setSharerMobile(String sharerMobile) {
        this.sharerMobile = sharerMobile;
    }

    public String getReceiverMobile() {
        return receiverMobile;
    }

    public void setReceiverMobile(String receiverMobile) {
        this.receiverMobile = receiverMobile;
    }

    public String getSharerNickName() {
        return sharerNickName;
    }

    public void setSharerNickName(String sharerNickName) {
        this.sharerNickName = sharerNickName;
    }


    public String getReceiverNickName() {
        return receiverNickName;
    }

    public void setReceiverNickName(String receiverNickName) {
        this.receiverNickName = receiverNickName;
    }

    public LocalDateTime getReceiveTime() {
        return receiveTime;
    }

    public void setReceiveTime(LocalDateTime receiveTime) {
        this.receiveTime = receiveTime;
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

    public int getReceiverStatus() {
        return receiverStatus;
    }

    public void setReceiverStatus(int receiverStatus) {
        this.receiverStatus = receiverStatus;
    }

    public String getReceiverRemarks() {
        return receiverRemarks;
    }

    public void setReceiverRemarks(String receiverRemarks) {
        this.receiverRemarks = receiverRemarks;
    }

    public boolean isHasUse() {
        return hasUse;
    }

    public void setHasUse(boolean hasUse) {
        this.hasUse = hasUse;
    }

    public LocalDateTime getUseTime() {
        return useTime;
    }

    public void setUseTime(LocalDateTime useTime) {
        this.useTime = useTime;
    }

    public Long getReceiveRewardId() {
        return receiveRewardId;
    }

    public void setReceiveRewardId(Long receiveRewardId) {
        this.receiveRewardId = receiveRewardId;
    }

    public Long getWriteOffRewardId() {
        return writeOffRewardId;
    }

    public void setWriteOffRewardId(Long writeOffRewardId) {
        this.writeOffRewardId = writeOffRewardId;
    }
}
