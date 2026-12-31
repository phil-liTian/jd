package com.jd.mallcoo.custom.mp.contract.dto.ifs;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

import java.time.LocalDateTime;

public class GetConsumeBonusRequest extends BasePageRequest {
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
     * 录入渠道  枚举类型：ConsBonusOrigin
     */
    @JsonProperty("ConsBonusOrigin")
    private Integer consBonusOrigin;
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
     * 录入时间
     */
    @JsonProperty("EnterStartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime enterStartTime;
    @JsonProperty("EnterEndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime enterEndTime;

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

    public Integer getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Integer consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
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

    public LocalDateTime getEnterStartTime() {
        return enterStartTime;
    }

    public void setEnterStartTime(LocalDateTime enterStartTime) {
        this.enterStartTime = enterStartTime;
    }

    public LocalDateTime getEnterEndTime() {
        return enterEndTime;
    }

    public void setEnterEndTime(LocalDateTime enterEndTime) {
        this.enterEndTime = enterEndTime;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public Integer getSort() {
        return sort;
    }

    public void setSort(Integer sort) {
        this.sort = sort;
    }
}
