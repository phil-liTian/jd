package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.RecordStatusEnum;
import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.SendCouponStatusEnum;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2026/1/15
 *型动计划兑换列表
 */
public class XingdongExchangeRecordDto {

    /**
     * id
     */
    @JsonProperty("Id")
    private long id;
    
    /**
     * 活动ID
     */
    @JsonProperty("ActivityId")
    private long activityId;

    /**
     * 活动名称
     */
    @JsonProperty("ActivityName")
    private String activityName;

    /**
     * 权益ID
     */
    @JsonProperty("RightsId")
    private long rightsId;

    /**
     * 权益名称
     */
    @JsonProperty("RightsName")
    private String rightsName;

    /**
     * 权益类型 1:优惠券 2:积分 3:礼品 4:折扣券
     */
    @JsonProperty("RightsType")
    private int rightsType;

    /**
     * 用户ID
     */
    @JsonProperty("UserId")
    private long userId;

    /**
     * 用户手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 权益分类ID
     */
    @JsonProperty("RightsCategoryId")
    private long rightsCategoryId;

    /**
     * 权益分类名称
     */
    @JsonProperty("RightsCategoryName")
    private String rightsCategoryName;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 状态
     * 0：未处理
     * 1：失败
     * 2：成功
     */
    @JsonProperty("Status")
    private int status;

    /**
     * 状态名称
     * 0：未处理
     * 1：失败
     * 2：成功
     */
    @JsonProperty("StatusName")
    private String statusName;

    /**
     * 发券状态
     */
    @JsonProperty("SendCouponStatus")
    private int sendCouponStatus;

    /**
     * 发券状态名称
     */
    @JsonProperty("SendCouponStatusName")
    private String sendCouponStatusName;

    /**
     * 说明
     */
    @JsonProperty("Remarks")
    private String remarks;

    /**
     * 券码
     */
    @JsonProperty("CouponNo")
    private String couponNo;

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    public String getStatusName() {
        if (this.status == RecordStatusEnum.NONE.getCode()) {
            return "";
        } else if (this.status == RecordStatusEnum.SUCCESS.getCode()) {
            return "成功";
        } else if (this.status == RecordStatusEnum.USE.getCode()) {
            return "已使用";
        } else {
            return "失败";
        }
    }

    public String getSendCouponStatusName() {
        return CommonEnum.getEnum(this.sendCouponStatus, SendCouponStatusEnum.class).getDesc();
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public long getRightsId() {
        return rightsId;
    }

    public void setRightsId(long rightsId) {
        this.rightsId = rightsId;
    }

    public String getRightsName() {
        return rightsName;
    }

    public void setRightsName(String rightsName) {
        this.rightsName = rightsName;
    }

    public int getRightsType() {
        return rightsType;
    }

    public void setRightsType(int rightsType) {
        this.rightsType = rightsType;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getRightsCategoryId() {
        return rightsCategoryId;
    }

    public void setRightsCategoryId(long rightsCategoryId) {
        this.rightsCategoryId = rightsCategoryId;
    }

    public String getRightsCategoryName() {
        return rightsCategoryName;
    }

    public void setRightsCategoryName(String rightsCategoryName) {
        this.rightsCategoryName = rightsCategoryName;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public int getSendCouponStatus() {
        return sendCouponStatus;
    }

    public void setSendCouponStatus(int sendCouponStatus) {
        this.sendCouponStatus = sendCouponStatus;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public String getCouponNo() {
        return couponNo;
    }

    public void setCouponNo(String couponNo) {
        this.couponNo = couponNo;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}