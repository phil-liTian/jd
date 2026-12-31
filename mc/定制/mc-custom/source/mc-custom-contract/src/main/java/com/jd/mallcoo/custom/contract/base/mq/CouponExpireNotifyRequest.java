package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;

import java.time.LocalDateTime;

public class CouponExpireNotifyRequest implements ICustomValidate {
    /**
     * 券ID【冗余，兼容老玩法】
     */
    @JsonProperty("CouponID")
    private Long couponID;

    /**
     * 过期时间
     */
    @JsonProperty("OverdueTime")
//    @JsonFormat(shape=JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
    private String overdueTime;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    private Long userID;

    /**
     * 券码 - 发券时仅第三方券会有值且与券包展示逻辑一致；核销、过期、作废时都有值。
     */
    @JsonProperty("VCode")
    private String vCode;

    /**
     * 券投放渠道枚举
     */
    @JsonProperty("ChannelEnumValue")
    private Integer channelEnumValue;

    /**
     * 第三方ID【一级渠道ID】
     */
    @JsonProperty("ThirdPartyID")
    private String thirdPartyID;

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
     */
    @JsonProperty("ThirdPartyItemID")
    private String thirdPartyItemID;
    /**
     * 事务ID【三级渠道ID】
     */
    @JsonProperty("BussinessID")
    private String bussinessID;

    /**
     * 追踪ID【四级渠道ID】
     */
    @JsonProperty("TraceID")
    private String traceID;

    public Long getCouponID() {
        return couponID;
    }

    public void setCouponID(Long couponID) {
        this.couponID = couponID;
    }

    public String getOverdueTime() {
        return overdueTime;
    }

    public void setOverdueTime(String overdueTime) {
        this.overdueTime = overdueTime;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public Integer getChannelEnumValue() {
        return channelEnumValue;
    }

    public void setChannelEnumValue(Integer channelEnumValue) {
        this.channelEnumValue = channelEnumValue;
    }

    public String getThirdPartyID() {
        return thirdPartyID;
    }

    public void setThirdPartyID(String thirdPartyID) {
        this.thirdPartyID = thirdPartyID;
    }

    public String getThirdPartyItemID() {
        return thirdPartyItemID;
    }

    public void setThirdPartyItemID(String thirdPartyItemID) {
        this.thirdPartyItemID = thirdPartyItemID;
    }

    public String getBussinessID() {
        return bussinessID;
    }

    public void setBussinessID(String bussinessID) {
        this.bussinessID = bussinessID;
    }

    public String getTraceID() {
        return traceID;
    }

    public void setTraceID(String traceID) {
        this.traceID = traceID;
    }

    @Override
    public String validate() {
        return null;
    }
}
