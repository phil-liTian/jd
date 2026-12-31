package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-08-26
 */
@Document(collection = "THNationalExchangeRecord")
public class NationalExchangeRecord extends BaseIDEntity {

    /**
     * 活动Id
     */
    @Field("RecordNo")
    private  String  recordNo;
    /**
     * 活动Id
     */
    @Field("ActivityId")
    private  long activityId;
    //region 冗余券的信息
    /**
     * 活动名称
     */
    @Field("ActivityName")
    private  String activityName;

    /**
     * 活动名称
     */
    @Field("ActivityThirdId")
    private  String activityThirdId;

    /**
     * 分类id
     */
    @Field("CategoryId")
    private  long categoryId;

    /**
     * 分类id
     */
    @Field("CategoryName")
    private  String categoryName;

    /**
     * 全民惠openid
     */
    @Field("OpenId")
    private String openId;

    /**
     * miniOpenId
     */
    @Field("MiniOpenId")
    private String miniOpenId;

    /**
     * 用户id
     */
    @Field("UserId")
    private long userId;

    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @Field("CardNo")
    private String cardNo;

    /**
     * 状态
     * 0：未处理
     * 1：失败
     * 2：成功
     */
    @Field("Status")
    private int status;
    /**
     * 扣积分状态
     */
    @Field("BonusStatus")
    private  int bonusStatus;
    /**
     * 发券状态
     */
    @Field("SendCouponStatus")
    private  int sendCouponStatus;

    /**
     *支付方式
     */
    @Field("PaymentMethod")
    private  int paymentMethod;
    /**
     * 说明
     */
    @Field("Remarks")
    private String  remarks;
    /**
     * 日志
     */
    @Field("Logs")
    private List<ConciseOperateLog> logs;
    /**
     * 猫酷积分
     */
    @Field("Bonus")
    private long bonus;

    /**
     * 数量
     */
    @Field("Count")
    private long count;


    /**
     * 券码
     */
    @Field("CouponNo")
    private String couponNo;

    //region 核销信息
    /**
     * 优惠金额
     */
    @Field("DiscountAmount")
    private BigDecimal discountAmount;
    /**
     * 流水号
     */
    @Field("SerialNo")
    private String serialNo;
    /**
     * 消费时间
     */
    @Field("UseTime")
    private LocalDateTime useTime;
    //endregion

    public BigDecimal getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(BigDecimal discountAmount) {
        this.discountAmount = discountAmount;
    }

    public LocalDateTime getUseTime() {
        return useTime;
    }

    public void setUseTime(LocalDateTime useTime) {
        this.useTime = useTime;
    }

    public String getSerialNo() {
        return serialNo;
    }

    public void setSerialNo(String serialNo) {
        this.serialNo = serialNo;
    }

    public String getMiniOpenId() {
        return miniOpenId;
    }

    public void setMiniOpenId(String miniOpenId) {
        this.miniOpenId = miniOpenId;
    }

    public String getCouponNo() {
        return couponNo;
    }

    public void setCouponNo(String couponNo) {
        this.couponNo = couponNo;
    }

    public long getCount() {
        return count;
    }

    public void setCount(long count) {
        this.count = count;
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

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public List<ConciseOperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<ConciseOperateLog> logs) {
        this.logs = logs;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getActivityThirdId() {
        return activityThirdId;
    }

    public void setActivityThirdId(String activityThirdId) {
        this.activityThirdId = activityThirdId;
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
}
