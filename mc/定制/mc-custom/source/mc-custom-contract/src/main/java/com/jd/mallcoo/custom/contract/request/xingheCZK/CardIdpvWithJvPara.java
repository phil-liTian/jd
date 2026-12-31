package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;

public class CardIdpvWithJvPara {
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
     * 门店号
     */
    @JsonProperty("MerId")
    private String merId;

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
    @JsonProperty("MobilePhone")
    private String mobilePhone;

    /**
     * 充值订单号
     */
    @JsonProperty("BillNo")
    private String billNo;

    /**
     * 充值金额
     */
    @JsonProperty("Amount")
    private String amount;

    /**
     * 有效期
     */
    @JsonProperty("ExpiryDate")
    private String expiryDate;

    /**
     * 城市jv
     */
    @JsonProperty("Jv")
    private String jv;

    /**
     * 城市名称
     */
    @JsonProperty("CityName")
    private String cityName;

    /**
     * 充值渠道
     * 家乐福Pay: CARREFOURPAY
     */
    @JsonProperty("BuyChannel")
    private String buyChannel;

    /**
     * 操作来源
     * 微信：WECHATWEIXIN
     * 微信小程序：WECHATAPPLET
     * 手机App：APP
     */
    @JsonProperty("Source")
    private String source;

    /**
     * 注册渠道
     */
    @JsonProperty("Channel")
    private String channel;

    /**
     * 登录id
     */
    @JsonProperty("LoginId")
    private String loginId;

    /**
     * 登录id类型
     */
    @JsonProperty("LoginIdType")
    private String loginIdType;

    /**
     * 语言类型
     */
    @JsonProperty("Lg")
    private String lg;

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

    public String getMerId() {
        return merId;
    }

    public void setMerId(String merId) {
        this.merId = merId;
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

    public String getMobilePhone() {
        return mobilePhone;
    }

    public void setMobilePhone(String mobilePhone) {
        this.mobilePhone = mobilePhone;
    }

    public String getBillNo() {
        return billNo;
    }

    public void setBillNo(String billNo) {
        this.billNo = billNo;
    }

    public String getAmount() {
        return amount;
    }

    public void setAmount(String amount) {
        this.amount = amount;
    }

    public String getExpiryDate() {
        return expiryDate;
    }

    public void setExpiryDate(String expiryDate) {
        this.expiryDate = expiryDate;
    }

    public String getJv() {
        return jv;
    }

    public void setJv(String jv) {
        this.jv = jv;
    }

    public String getCityName() {
        return cityName;
    }

    public void setCityName(String cityName) {
        this.cityName = cityName;
    }

    public String getBuyChannel() {
        return buyChannel;
    }

    public void setBuyChannel(String buyChannel) {
        this.buyChannel = buyChannel;
    }

    public String getSource() {
        return source;
    }

    public void setSource(String source) {
        this.source = source;
    }

    public String getChannel() {
        return channel;
    }

    public void setChannel(String channel) {
        this.channel = channel;
    }

    public String getLoginId() {
        return loginId;
    }

    public void setLoginId(String loginId) {
        this.loginId = loginId;
    }

    public String getLoginIdType() {
        return loginIdType;
    }

    public void setLoginIdType(String loginIdType) {
        this.loginIdType = loginIdType;
    }

    public String getLg() {
        return lg;
    }

    public void setLg(String lg) {
        this.lg = lg;
    }
}
