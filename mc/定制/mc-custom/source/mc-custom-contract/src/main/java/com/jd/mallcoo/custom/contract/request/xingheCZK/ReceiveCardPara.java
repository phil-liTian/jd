package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;

public class ReceiveCardPara extends XingHeBasePara{
    /**
     * 赠送方登录id
     */
    @JsonProperty("PreLoginId")
    private String preLoginId;

    /**
     * 赠送方登录id类型
     */
    @JsonProperty("PreLoginIdType")
    private String preLoginIdType;

    /**
     * 赠送方注册渠道
     */
    @JsonProperty("PreReChannel")
    private String preReChannel;

    /**
     * 赠送的虚拟卡卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 接收状态
     */
    @JsonProperty("Status")
    private String status;

    /**
     * 接收人手机号
     */
    @JsonProperty("ReceiveMobile")
    private String receiveMobile;

    public String getPreLoginId() {
        return preLoginId;
    }

    public void setPreLoginId(String preLoginId) {
        this.preLoginId = preLoginId;
    }

    public String getPreLoginIdType() {
        return preLoginIdType;
    }

    public void setPreLoginIdType(String preLoginIdType) {
        this.preLoginIdType = preLoginIdType;
    }

    public String getPreReChannel() {
        return preReChannel;
    }

    public void setPreReChannel(String preReChannel) {
        this.preReChannel = preReChannel;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public String getReceiveMobile() {
        return receiveMobile;
    }

    public void setReceiveMobile(String receiveMobile) {
        this.receiveMobile = receiveMobile;
    }
}
