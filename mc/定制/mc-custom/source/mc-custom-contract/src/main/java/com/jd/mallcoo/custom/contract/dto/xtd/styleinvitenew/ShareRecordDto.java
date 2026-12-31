package com.jd.mallcoo.custom.contract.dto.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-11-18
 */
public class ShareRecordDto {
    /**
     * Id
     */
    @ApiModelProperty(value = "Id",name = "Id")
    @JsonProperty(value = "Id")
    private String id;
    /**
     *分享的唯一Id(用于分享，不规则，无法调整)
     */
    @JsonProperty(value = "RecordNo")
    @ApiModelProperty(value = "分享的唯一Id(用于分享，不规则，无法调整)",name = "RecordNo")
    private String  recordNo;
    /**
     * 活动ID
     */
    @JsonProperty(value = "ActivityId")
    @ApiModelProperty(value = "活动ID",name = "ActivityId")
    private long activityId;
    /**
     *
     */
    @JsonProperty(value = "ActivityCouponId")
    @ApiModelProperty(value = "活动ID",name = "ActivityCouponId")
    private long activityCouponId;
    //region 领取人
    /**
     * 领取人ID
     */
    @JsonProperty(value = "ReceiverId")
    @ApiModelProperty(value = "领取人ID",name = "ReceiverId")
    private long receiverId;
    /**
     * 领取人昵称
     */
    @JsonProperty(value = "ReceiverNickName")
    @ApiModelProperty(value = "领取人昵称",name = "ReceiverNickName")
    private String receiverNickName;
    /**
     * 领取人昵称
     */
    @JsonProperty(value = "ReceiverAvatar")
    @ApiModelProperty(value = "领取人头像",name = "ReceiverAvatar")
    private String receiverAvatar;
    /**
     * 领取时间
     */
    @JsonProperty(value = "ReceiveTime")
    @ApiModelProperty(value = "领取时间",name = "ReceiveTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime receiveTime;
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
    //endregion


    public String getReceiverAvatar() {
        return receiverAvatar;
    }

    public void setReceiverAvatar(String receiverAvatar) {
        this.receiverAvatar = receiverAvatar;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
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

    public long getReceiverId() {
        return receiverId;
    }

    public void setReceiverId(long receiverId) {
        this.receiverId = receiverId;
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
}
