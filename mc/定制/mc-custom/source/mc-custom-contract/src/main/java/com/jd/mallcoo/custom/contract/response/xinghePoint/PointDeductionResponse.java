package com.jd.mallcoo.custom.contract.response.xinghePoint;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class PointDeductionResponse {
    /**
     * 会员卡级
     */
    @ApiModelProperty(value = "会员卡级")
    @JsonProperty("CardTitle")
    private String cardTitle;

    @ApiModelProperty("会员卡卡号")
    @JsonProperty("CardNo")
    private String cardNo;

    @ApiModelProperty("入参:会员码")
    @JsonProperty("DynamicMallCardNo")
    private String dynamicMallCardNo;

    /**
     * 剩余积分
     */
    @ApiModelProperty(value = "剩余积分")
    @JsonProperty("Bonus")
    private double bonus;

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

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getDynamicMallCardNo() {
        return dynamicMallCardNo;
    }

    public void setDynamicMallCardNo(String dynamicMallCardNo) {
        this.dynamicMallCardNo = dynamicMallCardNo;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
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
}
