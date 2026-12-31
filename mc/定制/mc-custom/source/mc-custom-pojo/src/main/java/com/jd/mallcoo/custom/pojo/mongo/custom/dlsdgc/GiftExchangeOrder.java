package com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 礼品兑换订单
 */
@Document(collection = "GiftExchangeOrder")
public class GiftExchangeOrder  extends BaseIDEntity {

    /**
     * 订单编号
     */
    @Field(value = "OrderNum")
    private String orderNum;

    /**
     * 用户id
     */
    @Field(value = "UserId")
    private long userId;

    /**
     * 会员卡号
     */
    @Field(value = "MemberCard")
    private String memberCard;

    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 活动ID
     */
    @Field(value = "ActivityID")
    private long activityID;

    /**
     * 活动名称
     */
    @Field(value = "ActivityName")
    private String activityName;
    /**
     * 礼品名称
     */
    @Field(value = "GiftID")
    private Long giftId;
    /**
     * 礼品名称
     */
    @Field(value = "GiftName")
    private String giftName;

    /**
     * 券名称
     */
    @Field(value = "CouponName")
    private String couponName;


    /**
     * 券编号
     */
    @Field(value = "RuleNo")
    private String ruleNo;


    /**
     * 兑换时间
     */
    @Field(value = "ExchangeTime")
    private LocalDateTime exchangeTime;


    /**
     * 实扣积分
     */
    @Field(value = "DeductBonus")
    private double deductBonus;


    /** 订单状态
     * -1:兑换失败
     * 0:兑换中
     * 1:兑换成功
     */
    @Field(value = "ExchangeStatus")
    private Integer exchangeStatus;


    /**
     * -2:发券失败
     * -1:发券超时
     * 0:未发券
     * 1:发券成功
     * 发券状态
     */
    @Field(value = "SendCouponStatus")
    private Integer sendCouponStatus;

    /**
     * -3:回退积分失败
     * -2:扣减积分超时
     * -1:扣减失败
     * 0:未扣减
     * 1:扣减成功
     * 2:回退积分成功
     * 积分扣费状态
     */
    @Field(value = "ReduceFeeStatus")
    private Integer reduceFeeStatus;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;
    /**
     * 券过期时间
     */
    @Field(value = "CouponExpiredTim")
    private LocalDateTime couponExpiredTim;
    /**
     * 券码
     */
    @Field(value = "CouponVCode")
    private String couponVCode;

    public Long getGiftId() {
        return giftId;
    }

    public void setGiftId(Long giftId) {
        this.giftId = giftId;
    }

    public LocalDateTime getCouponExpiredTim() {
        return couponExpiredTim;
    }

    public void setCouponExpiredTim(LocalDateTime couponExpiredTim) {
        this.couponExpiredTim = couponExpiredTim;
    }

    public String getCouponVCode() {
        return couponVCode;
    }

    public void setCouponVCode(String couponVCode) {
        this.couponVCode = couponVCode;
    }

    public Integer getSendCouponStatus() {
        return sendCouponStatus;
    }

    public void setSendCouponStatus(Integer sendCouponStatus) {
        this.sendCouponStatus = sendCouponStatus;
    }

    public Integer getReduceFeeStatus() {
        return reduceFeeStatus;
    }

    public void setReduceFeeStatus(Integer reduceFeeStatus) {
        this.reduceFeeStatus = reduceFeeStatus;
    }

    public String getOrderNum() {
        return orderNum;
    }

    public void setOrderNum(String orderNum) {
        this.orderNum = orderNum;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getMemberCard() {
        return memberCard;
    }

    public void setMemberCard(String memberCard) {
        this.memberCard = memberCard;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getActivityID() {
        return activityID;
    }

    public void setActivityID(long activityID) {
        this.activityID = activityID;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }


    public String getGiftName() {
        return giftName;
    }

    public void setGiftName(String giftName) {
        this.giftName = giftName;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public LocalDateTime getExchangeTime() {
        return exchangeTime;
    }

    public void setExchangeTime(LocalDateTime exchangeTime) {
        this.exchangeTime = exchangeTime;
    }

    public double getDeductBonus() {
        return deductBonus;
    }

    public void setDeductBonus(double deductBonus) {
        this.deductBonus = deductBonus;
    }

    public Integer getExchangeStatus() {
        return exchangeStatus;
    }

    public void setExchangeStatus(Integer exchangeStatus) {
        this.exchangeStatus = exchangeStatus;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}
