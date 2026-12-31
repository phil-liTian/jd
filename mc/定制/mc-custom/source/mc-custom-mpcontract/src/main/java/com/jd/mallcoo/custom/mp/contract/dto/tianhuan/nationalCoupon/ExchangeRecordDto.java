package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.*;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025/8/29
 */
public class ExchangeRecordDto {


    /**
     * id
     */
    @JsonProperty("Id")
    private  long id;
    /**
     * 活动Id
     */
    @JsonProperty("RecordNo")
    private  String  recordNo;
    /**
     * 活动Id
     */
    @JsonProperty("ActivityId")
    private  long activityId;
    //region 冗余券的信息
    /**
     * 活动名称
     */
    @JsonProperty("ActivityName")
    private  String activityName;

    /**
     * 活动名称
     */
    @JsonProperty("ActivityThirdId")
    private  String activityThirdId;

    /**
     * 分类id
     */
    @JsonProperty("CategoryId")
    private  long categoryId;

    /**
     * 分类id
     */
    @JsonProperty("CategoryName")
    private  String categoryName;

    /**
     * openid
     */
    @JsonProperty("OpenId")
    private String openId;

    /**
     * 用户id
     */
    @JsonProperty("UserId")
    private long userId;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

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
     * 状态
     * 0：未处理
     * 1：失败
     * 2：成功
     */
    @JsonProperty("StatusName")
    private String statusName;
    /**
     * 扣积分状态
     */
    @JsonProperty("BonusStatus")
    private  int bonusStatus;

    /**
     * 扣积分状态
     */
    @JsonProperty("BonusStatusName")
    private  String bonusStatusName;
    /**
     * 发券状态
     */
    @JsonProperty("SendCouponStatus")
    private  int sendCouponStatus;
    /**
     * 发券状态
     */
    @JsonProperty("SendCouponStatusName")
    private  String sendCouponStatusName;

    /**
     *支付方式
     */
    @JsonProperty("PaymentMethod")
    private  int paymentMethod;
    /**
     * 说明
     */
    @JsonProperty("Remarks")
    private String  remarks;
    /**
     * 猫酷积分
     */
    @JsonProperty("Bonus")
    private long bonus;

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;
    /**
     * 支付方式
     *
     */
    @JsonProperty("PaymentMethodName")
    private  String paymentMethodName;
    public String getStatusName() {
        if (this.status == RecordStatusEnum.NONE.getCode()) {
            return "";
        } else if (this.status == RecordStatusEnum.SUCCESS.getCode()) {
            return "成功";
        } else if (this.status == RecordStatusEnum.USE.getCode()) {
            return "已使用";
        }else {
            return "失败";
        }
    }
    public String getPaymentMethodName() {
        if(this.paymentMethod== PaymentMethodEnum.POINT.getCode()){
            if(this.bonus==0){
                return PaymentMethodEnum.FREE.getDesc();
            }else{
                return PaymentMethodEnum.POINT.getDesc();
            }
        }
        return CommonEnum.getEnum(this.paymentMethod, PaymentMethodEnum.class).getDesc() ;
    }

    public String getBonusStatusName() {
        return   CommonEnum.getEnum(this.bonusStatus, BonusStatusEnum.class).getDesc();
    }


    public String getSendCouponStatusName() {
        return   CommonEnum.getEnum(this.sendCouponStatus, SendCouponStatusEnum.class).getDesc();
    }


    public long getId() {
        return id;
    }

    public void setId(long id) {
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

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public String getActivityThirdId() {
        return activityThirdId;
    }

    public void setActivityThirdId(String activityThirdId) {
        this.activityThirdId = activityThirdId;
    }

    public long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(long categoryId) {
        this.categoryId = categoryId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public String getOpenId() {
        return openId;
    }

    public void setOpenId(String openId) {
        this.openId = openId;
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

    public int getBonusStatus() {
        return bonusStatus;
    }

    public void setBonusStatus(int bonusStatus) {
        this.bonusStatus = bonusStatus;
    }

    public int getSendCouponStatus() {
        return sendCouponStatus;
    }

    public void setSendCouponStatus(int sendCouponStatus) {
        this.sendCouponStatus = sendCouponStatus;
    }

    public int getPaymentMethod() {
        return paymentMethod;
    }

    public void setPaymentMethod(int paymentMethod) {
        this.paymentMethod = paymentMethod;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
