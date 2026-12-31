package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;

public class CardNewPresentPara extends XingHeBasePara{
    /**
     * 卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 受赠人登录id
     */
    @JsonProperty("RecLoginId")
    private String recLoginId;

    /**
     * 受赠人登录id类型
     */
    @JsonProperty("RecLoginIdType")
    private String recLoginIdType;

    /**
     * 赠言
     */
    @JsonProperty("Message")
    private String message;

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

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

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }
}
