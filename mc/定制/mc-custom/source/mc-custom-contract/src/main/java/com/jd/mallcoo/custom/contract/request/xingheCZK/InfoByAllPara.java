package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;

public class InfoByAllPara {
    /**
     * 私钥
     */
    @JsonProperty("PrivateKey")
    private String privateKey;

    /**
     * 加密字符串
     */
    @JsonProperty("Mac")
    private String mac;

    /**
     * 请求数据类型
     */
    @JsonProperty("Type")
    private String type;

    /**
     * 发卡机构号
     */
    @JsonProperty("IssuerId")
    private String issuerId;

    /**
     * 卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 密码
     */
    @JsonProperty("CardPwd")
    private String cardPwd;

    /**
     * 手机号
     */
    @JsonProperty("IsVerifyPassword")
    private String isVerifyPassword;

    public String getPrivateKey() {
        return privateKey;
    }

    public void setPrivateKey(String privateKey) {
        this.privateKey = privateKey;
    }

    public String getMac() {
        return mac;
    }

    public void setMac(String mac) {
        this.mac = mac;
    }

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public String getIssuerId() {
        return issuerId;
    }

    public void setIssuerId(String issuerId) {
        this.issuerId = issuerId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getCardPwd() {
        return cardPwd;
    }

    public void setCardPwd(String cardPwd) {
        this.cardPwd = cardPwd;
    }

    public String getIsVerifyPassword() {
        return isVerifyPassword;
    }

    public void setIsVerifyPassword(String isVerifyPassword) {
        this.isVerifyPassword = isVerifyPassword;
    }
}
