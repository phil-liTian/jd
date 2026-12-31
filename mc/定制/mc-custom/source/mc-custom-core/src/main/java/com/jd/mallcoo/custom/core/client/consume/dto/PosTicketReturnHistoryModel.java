package com.jd.mallcoo.custom.core.client.consume.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * 拍照申请记录退货历史模型
 *
 * @author system
 * @date 2025-12-18
 */
public class PosTicketReturnHistoryModel {
    
    /**
     * 退货时间
     */
    @ApiModelProperty(value = "退货时间", name = "returnTime")
    @JsonProperty("ReturnTime")
    private String returnTime;
    
    /**
     * 退货金额
     */
    @ApiModelProperty(value = "退货金额", name = "returnAmount")
    @JsonProperty("ReturnAmount")
    private Double returnAmount;
    
    /**
     * 消费积分
     */
    @ApiModelProperty(value = "消费积分", name = "comsumeBonus")
    @JsonProperty("ComsumeBonus")
    private Double comsumeBonus;
    
    /**
     * 实际积分
     */
    @ApiModelProperty(value = "实际积分", name = "realBonus")
    @JsonProperty("RealBonus")
    private Double realBonus;
    
    /**
     * 积分差额
     */
    @ApiModelProperty(value = "积分差额", name = "bonusAmountDifference")
    @JsonProperty("BonusAmountDifference")
    private Double bonusAmountDifference;

    @JsonProperty("Remarks")
    private String Remarks;

    public String getRemarks() {
        return Remarks;
    }

    public void setRemarks(String remarks) {
        Remarks = remarks;
    }

    public String getReturnTime() {
        return returnTime;
    }

    public void setReturnTime(String returnTime) {
        this.returnTime = returnTime;
    }

    public Double getReturnAmount() {
        return returnAmount;
    }

    public void setReturnAmount(Double returnAmount) {
        this.returnAmount = returnAmount;
    }

    public Double getComsumeBonus() {
        return comsumeBonus;
    }

    public void setComsumeBonus(Double comsumeBonus) {
        this.comsumeBonus = comsumeBonus;
    }

    public Double getRealBonus() {
        return realBonus;
    }

    public void setRealBonus(Double realBonus) {
        this.realBonus = realBonus;
    }

    public Double getBonusAmountDifference() {
        return bonusAmountDifference;
    }

    public void setBonusAmountDifference(Double bonusAmountDifference) {
        this.bonusAmountDifference = bonusAmountDifference;
    }
}