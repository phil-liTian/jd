package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-04-14
 */
public  class MQMallCardLogOffRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId ;
    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    private long userId ;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 会员ID
     */
    @JsonProperty("MallCardID")
    private long mallCardId ;
    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo ;
    /**
     * 第三方会员ID
     */
    @JsonProperty("RefID")
    private String refId ;
    /**
     * 会员卡类型ID
     */
    @JsonProperty("CardTypeID")
    private Long cardTypeID;
    /**
     * 会员卡名称
     */
    @JsonProperty("CardTitle")
    private String cardTitle ;
    /**
     * 注销方式
     */
    @JsonProperty("LoginOffWays")
    private Integer loginOffWays ;
    /**
     * 备注
     */
    @JsonProperty("Remarks")
    private String remarks ;
    /**
     * 注销时间
     */
    @JsonProperty("CreateTime")
    private String createTime ;
    /**
     * 操作人ID
     */
    @JsonProperty("UpdatorID")
    private long updatorID ;
    /**
     * 操作人
     */
    @JsonProperty("Updator")
    private String updator ;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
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

    public long getMallCardId() {
        return mallCardId;
    }

    public void setMallCardId(long mallCardId) {
        this.mallCardId = mallCardId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public Long getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Long cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getLoginOffWays() {
        return loginOffWays;
    }

    public void setLoginOffWays(Integer loginOffWays) {
        this.loginOffWays = loginOffWays;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public String getCreateTime() {
        return createTime;
    }

    public void setCreateTime(String createTime) {
        this.createTime = createTime;
    }

    public long getUpdatorID() {
        return updatorID;
    }

    public void setUpdatorID(long updatorID) {
        this.updatorID = updatorID;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }
}
