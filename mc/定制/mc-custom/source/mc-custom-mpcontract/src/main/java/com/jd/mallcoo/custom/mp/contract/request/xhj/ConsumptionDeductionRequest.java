package com.jd.mallcoo.custom.mp.contract.request.xhj;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class ConsumptionDeductionRequest extends BaseMallIDRequest {
    @ApiModelProperty(value = "抵扣规则ID")
    private long ruleID;
    @ApiModelProperty(value = "用户会员卡号")
    private String cardNo;
    @ApiModelProperty(value = "消费总金额")
    private double amount;
    @ApiModelProperty(value = "抵扣金额")
    private double deductionAmount;
    @ApiModelProperty(value = "使用积分")
    private double useBonus;
    @ApiModelProperty(value = "商户ID")
    private Long shopID;
    @ApiModelProperty(value = "商户名称")
    private String shopName;

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public double getAmount() {
        return amount;
    }

    public void setAmount(double amount) {
        this.amount = amount;
    }

    public double getDeductionAmount() {
        return deductionAmount;
    }

    public void setDeductionAmount(double deductionAmount) {
        this.deductionAmount = deductionAmount;
    }

    public double getUseBonus() {
        return useBonus;
    }

    public void setUseBonus(double useBonus) {
        this.useBonus = useBonus;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }
}
