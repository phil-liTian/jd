package com.jd.mallcoo.custom.contract.request.xinghePoint;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class PointDeductionUseRequest extends PointDeductionRequest {

    /**
     * 规则ID
     */
    @ApiModelProperty(value = "规则ID")
    @JsonProperty("RuleID")
    private Long ruleID;

    /**
     * 消费单号
     */
    @ApiModelProperty(value = "消费单号")
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 抵扣金额
     */
    @ApiModelProperty(value = "抵扣金额")
    @JsonProperty("DeductionAmount")
    private double deductionAmount;

    public Long getRuleID() {
        return ruleID;
    }

    public void setRuleID(Long ruleID) {
        this.ruleID = ruleID;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public double getDeductionAmount() {
        return deductionAmount;
    }

    public void setDeductionAmount(double deductionAmount) {
        this.deductionAmount = deductionAmount;
    }
}
