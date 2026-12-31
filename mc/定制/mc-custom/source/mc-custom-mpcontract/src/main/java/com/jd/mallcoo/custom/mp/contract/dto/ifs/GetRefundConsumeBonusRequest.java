package com.jd.mallcoo.custom.mp.contract.dto.ifs;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

import java.time.LocalDateTime;

public class GetRefundConsumeBonusRequest extends BasePageRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    private Long userId;
    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 会员卡等级
     */
    @JsonProperty("CardTypeID")
    private Long cardTypeId;
    /**
     * 退货渠道 枚举类型：ReturnChannelType
     */
    @JsonProperty("Channel")
    private Integer channel;
    /**
     * 客户经理账号
     */
    @JsonProperty("CmsUserName")
    private String cmsUserName;
    /**
     * 消费时间
     */
    @JsonProperty("TradeStartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime tradeStartTime;
    @JsonProperty("TradeEndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime tradeEndTime;
    /**
     * 消费金额-区间
     */
    @JsonProperty("ConsumeMinAmount")
    private Double consumeMinAmount;
    /**
     * 消费金额 -区间
     */
    @JsonProperty("ConsumeMaxAmount")
    private Double consumeMaxAmount;
    /**
     * 退积分时间
     */
    @JsonProperty("RefundStartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime refundStartTime;
    @JsonProperty("RefundEndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime refundEndTime;
    /**
     * 退货金额
     */
    @JsonProperty("ReturnMinAmount")
    private Double returnMinAmount;
    @JsonProperty("ReturnMaxAmount")
    private Double returnMaxAmount;

    @JsonProperty("UserName")
    private String userName;


    /**
     *  1、消费金额倒序；2、消费金额正序
     */
    @JsonProperty("Sort")
    private Integer sort;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public Integer getChannel() {
        return channel;
    }

    public void setChannel(Integer channel) {
        this.channel = channel;
    }

    public String getCmsUserName() {
        return cmsUserName;
    }

    public void setCmsUserName(String cmsUserName) {
        this.cmsUserName = cmsUserName;
    }

    public LocalDateTime getTradeStartTime() {
        return tradeStartTime;
    }

    public void setTradeStartTime(LocalDateTime tradeStartTime) {
        this.tradeStartTime = tradeStartTime;
    }

    public LocalDateTime getTradeEndTime() {
        return tradeEndTime;
    }

    public void setTradeEndTime(LocalDateTime tradeEndTime) {
        this.tradeEndTime = tradeEndTime;
    }

    public LocalDateTime getRefundStartTime() {
        return refundStartTime;
    }

    public void setRefundStartTime(LocalDateTime refundStartTime) {
        this.refundStartTime = refundStartTime;
    }

    public LocalDateTime getRefundEndTime() {
        return refundEndTime;
    }

    public void setRefundEndTime(LocalDateTime refundEndTime) {
        this.refundEndTime = refundEndTime;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public Double getConsumeMinAmount() {
        return consumeMinAmount;
    }

    public void setConsumeMinAmount(Double consumeMinAmount) {
        this.consumeMinAmount = consumeMinAmount;
    }

    public Double getConsumeMaxAmount() {
        return consumeMaxAmount;
    }

    public void setConsumeMaxAmount(Double consumeMaxAmount) {
        this.consumeMaxAmount = consumeMaxAmount;
    }

    public Double getReturnMinAmount() {
        return returnMinAmount;
    }

    public void setReturnMinAmount(Double returnMinAmount) {
        this.returnMinAmount = returnMinAmount;
    }

    public Double getReturnMaxAmount() {
        return returnMaxAmount;
    }

    public void setReturnMaxAmount(Double returnMaxAmount) {
        this.returnMaxAmount = returnMaxAmount;
    }

    public Integer getSort() {
        return sort;
    }

    public void setSort(Integer sort) {
        this.sort = sort;
    }
}
