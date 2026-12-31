package com.jd.mallcoo.custom.mp.contract.dto.ifs;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.consume.ReturnChannelType;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class RefundConsumeBonusDto {
    /**
     * 退积分编号
     */
    @ApiModelProperty(value = "退积分编号", required = true)
    @JsonProperty("RefundNo")
    private Long refundNo;

    @ApiModelProperty(value = "用户ID", required = true)
    @JsonProperty("UserID")
    private Long userId;

    @ApiModelProperty(value = "会员卡No", required = true)
    @JsonProperty("CardNo")
    private String cardNo;

    @ApiModelProperty(value = "用户手机", required = true)
    @JsonProperty("Mobile")
    private String mobile;

    @ApiModelProperty(value = "用户姓名", required = true)
    @JsonProperty("UserName")
    private String userName;

    @ApiModelProperty(value = "客户经理账号", required = true)
    @JsonProperty("CmsUserName")
    private String cmsUserName;

    @ApiModelProperty(value = "客户经理姓名", required = true)
    @JsonProperty("ManagerRealName")
    private String managerRealName;

    @ApiModelProperty(value = "商场名称", required = true)
    @JsonProperty("MallName")
    private String mallName;

    @ApiModelProperty(value = "商家名称", required = true)
    @JsonProperty("ShopName")
    private String shopName;

    @ApiModelProperty(value = "业态名称", required = true)
    @JsonProperty("CommercialTypeName")
    private String commercialTypeName;

    @ApiModelProperty(value = "消费时间", required = true)
    @JsonProperty("TradeTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime tradeTime;

    @ApiModelProperty(value = "消费单号", required = true)
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    @ApiModelProperty(value = "消费金额", required = true)
    @JsonProperty("ConsumeAmount")
    private double consumeAmount;

    @ApiModelProperty(value = "退积分时间", required = true)
    @JsonProperty("RefundTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime refundTime;

    @ApiModelProperty(value = "退货金额", required = true)
    @JsonProperty("ReturnAmount")
    private double returnAmount;

    @ApiModelProperty(value = "应退积分", required = true)
    @JsonProperty("ComsumeBonus")
    private double comsumeBonus;

    @ApiModelProperty(value = "实退积分", required = true)
    @JsonProperty("RealBonus")
    private double realBonus;

    @ApiModelProperty(value = "退款渠道 枚举类型：ReturnChannelType", required = true)
    @JsonProperty("Channel")
    private int channel;

    @JsonProperty("ChannelStr")
    private String channelStr;

    public String getChannelStr() {
        return channelStr;
    }

    public Long getRefundNo() {
        return refundNo;
    }

    public void setRefundNo(Long refundNo) {
        this.refundNo = refundNo;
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

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getCmsUserName() {
        return cmsUserName;
    }

    public void setCmsUserName(String cmsUserName) {
        this.cmsUserName = cmsUserName;
    }

    public String getManagerRealName() {
        return managerRealName;
    }

    public void setManagerRealName(String managerRealName) {
        this.managerRealName = managerRealName;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public double getConsumeAmount() {
        return consumeAmount;
    }

    public void setConsumeAmount(double consumeAmount) {
        this.consumeAmount = consumeAmount;
    }

    public LocalDateTime getRefundTime() {
        return refundTime;
    }

    public void setRefundTime(LocalDateTime refundTime) {
        this.refundTime = refundTime;
    }

    public double getReturnAmount() {
        return returnAmount;
    }

    public void setReturnAmount(double returnAmount) {
        this.returnAmount = returnAmount;
    }

    public double getComsumeBonus() {
        return comsumeBonus;
    }

    public void setComsumeBonus(double comsumeBonus) {
        this.comsumeBonus = comsumeBonus;
    }

    public double getRealBonus() {
        return realBonus;
    }

    public void setRealBonus(double realBonus) {
        this.realBonus = realBonus;
    }

    public int getChannel() {
        return channel;
    }

    public void setChannel(int channel) {
        this.channel = channel;
        var returnChannelType= CommonEnum.getEnum(this.channel, ReturnChannelType.class);
        if(returnChannelType!=null){
            this.channelStr=returnChannelType.getDesc();
        }
    }
}
