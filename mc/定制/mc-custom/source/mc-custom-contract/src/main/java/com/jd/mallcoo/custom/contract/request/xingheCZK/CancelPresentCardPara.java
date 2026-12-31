package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;

public class CancelPresentCardPara extends XingHeBasePara{
    /**
     * 接收方登录id
     */
    @JsonProperty("RecLoginId")
    private String recLoginId;

    /**
     * 接收方登录id类型
     */
    @JsonProperty("RecLoginIdType")
    private String recLoginIdType;

    /**
     * 接收方注册渠道
     */
    @JsonProperty("RecReChannel")
    private String recReChannel;

    /**
     * 赠送的虚拟卡卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    public String getRecLoginId() {
        return recLoginId;
    }

    public void setRecLoginId(String recLoginId) {
        this.recLoginId = recLoginId;
    }

    public String getRecLoginIdType() {
        return recLoginIdType;
    }

    public void setRecLoginIdType(String recLoginIdType) {
        this.recLoginIdType = recLoginIdType;
    }

    public String getRecReChannel() {
        return recReChannel;
    }

    public void setRecReChannel(String recReChannel) {
        this.recReChannel = recReChannel;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }
}
