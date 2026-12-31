package com.jd.mallcoo.custom.mp.contract.dto.ifs;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.consume.ConsBonusOriginEnum;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class ConsumeBonusDto {
    @ApiModelProperty(value = "用户ID", required = true)
    private Long userId;
    @ApiModelProperty(value = "会员卡号", required = true)
    private String cardNo;
    @ApiModelProperty(value = "手机号", required = true)
    private String mobile;
    @ApiModelProperty(value = "姓名", required = true)
    private String userName;
    @ApiModelProperty(value = "会员等级", required = true)
    private String cardTypeName;
    @ApiModelProperty(value = "客户经理账号", required = true)
    private String cmsUserName;
    @ApiModelProperty(value = "客户经理姓名", required = true)
    private String managerRealName;
    @ApiModelProperty(value = "项目", required = true)
    private String mallName;
    @ApiModelProperty(value = "商户", required = true)
    private String shopName;
    @ApiModelProperty(value = "业态", required = true)
    private String commercialTypeName;
    @ApiModelProperty(value = "消费时间", required = true)
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime tradeTime;
    @ApiModelProperty(value = "积分金额", required = true)
    private Double amount;
    @ApiModelProperty(value = "积分", required = true)
    private double bonus;
    /**
     * 录入渠道
     */
    @ApiModelProperty(value = "录入渠道", required = true)
    private int consBonusOrigin;
    @ApiModelProperty(value = "录入渠道", required = true)
    private String consBonusOriginStr;
    @ApiModelProperty(value = "录入时间", required = true)
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime enterTime;
    @ApiModelProperty(value = "交易流水号", required = true)
    private String tradeSerialNo;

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

    public String getCardTypeName() {
        return cardTypeName;
    }

    public void setCardTypeName(String cardTypeName) {
        this.cardTypeName = cardTypeName;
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

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public String getConsBonusOriginStr() {
        // 通过 ConsBonusOrigin赋值

        return consBonusOriginStr;
    }

    //public void setConsBonusOriginStr(String consBonusOriginStr) {
    //    this.consBonusOriginStr = consBonusOriginStr;
    //}

    public LocalDateTime getEnterTime() {
        return enterTime;
    }

    public void setEnterTime(LocalDateTime enterTime) {
        this.enterTime = enterTime;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public int getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(int consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
        var consBonusOriginEnum=CommonEnum.getEnum(this.consBonusOrigin, ConsBonusOriginEnum.class);
        if(consBonusOriginEnum!=null){
            this.consBonusOriginStr=consBonusOriginEnum.getDesc();
        }
    }
}
