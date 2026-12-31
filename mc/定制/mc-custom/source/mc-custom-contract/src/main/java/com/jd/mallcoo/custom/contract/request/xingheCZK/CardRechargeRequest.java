package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

public class CardRechargeRequest extends BaseUserIdRequest {

    /**
     * 登记编号 //关联值 充值表/购卡订单表
     */
    @ApiModelProperty(value = "登记编号")
    private String registrationNo;

    @ApiModelProperty(value = "充值主卡卡号")
    private String cardNo;

    @ApiModelProperty(value = "主卡名称")
    private String cardName;

    /**
     * 购买卡面额
     */
    @ApiModelProperty(value = "充值金额")
    private BigDecimal displayAmount;

    /**
     * 储值卡售价(元）
     */
    @ApiModelProperty(value = "储值卡售价")
    private BigDecimal salesAmount;

    @ApiModelProperty(value = "抵扣券-券码")
    private List<String> vCodeList;

    @ApiModelProperty(value = "使用积分")
    private Integer useBonus;
    /**
     * 实付金额
     */
    @ApiModelProperty(value = "实付金额")
    private BigDecimal payAmount;


    @ApiModelProperty(value = "支付回调地址")
    private String callbackUrl;

    public String getCallbackUrl() {
        return callbackUrl;
    }

    public void setCallbackUrl(String callbackUrl) {
        this.callbackUrl = callbackUrl;
    }


    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public BigDecimal getSalesAmount() {
        return salesAmount;
    }

    public void setSalesAmount(BigDecimal salesAmount) {
        this.salesAmount = salesAmount;
    }

    public List<String> getvCodeList() {
        return vCodeList;
    }

    public void setvCodeList(List<String> vCodeList) {
        this.vCodeList = vCodeList;
    }

    public Integer getUseBonus() {
        return useBonus;
    }

    public void setUseBonus(Integer useBonus) {
        this.useBonus = useBonus;
    }

    public String getRegistrationNo() {
        return registrationNo;
    }

    public void setRegistrationNo(String registrationNo) {
        this.registrationNo = registrationNo;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public BigDecimal getDisplayAmount() {
        return displayAmount;
    }

    public void setDisplayAmount(BigDecimal displayAmount) {
        this.displayAmount = displayAmount;
    }

    public BigDecimal getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(BigDecimal payAmount) {
        this.payAmount = payAmount;
    }
}
