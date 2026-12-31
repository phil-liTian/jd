package com.jd.mallcoo.custom.pojo.mongo.custom.rewardcenter;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "RewardRecord")
@AutoRepository
public class RewardRecord extends BusinessLongEntity {
    @Field("OrderId")
    private Long orderId;
    /**
     * 用户id
     */
    @Field("UserId")
    private Long userId;
    @Field("Mobile")
    private String mobile;
    @Field("CardNo")
    private String cardNo;
    @Field("RewardConfigId")
    private Long rewardConfigId;


    @Field("RewardConfigName")
    private String rewardConfigName;

    /**
     * 奖励类型
     * 1：积分奖励
     * 2：券奖励
     */
    @Field("RewardType")
    private Integer rewardType;

    /**
     * 奖励积分值
     */
    @Field("Point")
    private Double point;

    @Field("CouponName")
    private String couponName;

    @Field(value = "RuleNo")
    private String ruleNo;

    @Field(value = "Vcode")
    private String vcode;
    @Field(value = "TraceID")
    private String traceID;
    @Field(value = "Success")
    private Boolean success;
    @Field(value = "ErrMsg")
    private String errMsg;

    public String getRewardConfigName() {
        return rewardConfigName;
    }

    public void setRewardConfigName(String rewardConfigName) {
        this.rewardConfigName = rewardConfigName;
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

    public String getErrMsg() {
        return errMsg;
    }

    public void setErrMsg(String errMsg) {
        this.errMsg = errMsg;
    }

    public Boolean getSuccess() {
        return success;
    }

    public void setSuccess(Boolean success) {
        this.success = success;
    }

    public String getTraceID() {
        return traceID;
    }

    public void setTraceID(String traceID) {
        this.traceID = traceID;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getVcode() {
        return vcode;
    }

    public void setVcode(String vcode) {
        this.vcode = vcode;
    }

    public Long getOrderId() {
        return orderId;
    }

    public void setOrderId(Long orderId) {
        this.orderId = orderId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getRewardConfigId() {
        return rewardConfigId;
    }

    public void setRewardConfigId(Long rewardConfigId) {
        this.rewardConfigId = rewardConfigId;
    }

    public Integer getRewardType() {
        return rewardType;
    }

    public void setRewardType(Integer rewardType) {
        this.rewardType = rewardType;
    }

    public Double getPoint() {
        return point;
    }

    public void setPoint(Double point) {
        this.point = point;
    }
}
