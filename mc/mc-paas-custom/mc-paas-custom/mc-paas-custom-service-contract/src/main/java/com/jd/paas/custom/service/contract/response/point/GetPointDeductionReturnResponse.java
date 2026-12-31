package com.jd.paas.custom.service.contract.response.point;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class GetPointDeductionReturnResponse {
    /**
     * 会员卡级
     */
    @ApiModelProperty(value = "会员卡级")
    @JsonProperty("CardTitle")
    private String cardTitle;

    @ApiModelProperty("会员卡卡号")
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 积分抵现规则ID
     */
    @ApiModelProperty(value = "积分抵现规则ID")
    @JsonProperty("RuleID")
    private long ruleID;

    /**
     * 积分抵现规则名称
     */
    @ApiModelProperty(value = "积分抵现规则名称")
    @JsonProperty("RuleTitle")
    private String ruleTitle;


    /**
     * 抵扣金额
     */
    @ApiModelProperty(value = "抵扣金额")
    @JsonProperty("DeductionAmount")
    private double deductionAmount;


    /**
     * 使用积分
     */
    @ApiModelProperty(value = "使用积分")
    @JsonProperty("UseBonus")
    private double useBonus;
    /**
     * 退单号
     */
    @ApiModelProperty(value = "退单号")
    @JsonProperty("ReturnOrderNo")
    private String returnOrderNo;

    /**
     * 消费单号
     */
    @ApiModelProperty(value = "原消费单号")
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 积分抵现记录编号
     */
    @ApiModelProperty(value = "原积分抵现记录编号")
    @JsonProperty("DeductionNo")
    private String deductionNo;


    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public String getRuleTitle() {
        return ruleTitle;
    }

    public void setRuleTitle(String ruleTitle) {
        this.ruleTitle = ruleTitle;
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

    public String getReturnOrderNo() {
        return returnOrderNo;
    }

    public void setReturnOrderNo(String returnOrderNo) {
        this.returnOrderNo = returnOrderNo;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getDeductionNo() {
        return deductionNo;
    }

    public void setDeductionNo(String deductionNo) {
        this.deductionNo = deductionNo;
    }
}
