package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-21
 */
@ApiModel
public class ReturnBonusProcessDTO {
    /**
     * 退货退积分步骤，分为1/2/3步。
     */
    @ApiModelProperty(value = "退货退积分步骤，分为1/2/3步")
    private Integer step;
    /**
     * 是否需要补差价
     */
    @ApiModelProperty(value = "是否需要补差价")
    private Boolean isBonusDifference;
    /**
     * 是否完成
     */
    @ApiModelProperty(value = "是否完成")
    private Boolean isComplete;
    /**
     * 消费积分记录
     */
    @ApiModelProperty(value = "消费积分记录")
    private ConsBonusHistoryDTO consBonusHistory;
    /**
     * 退货退积分记录
     */
    @ApiModelProperty(value = "退货退积分记录")
    private ReturnBonusHistoryDTO returnBonusHistory;
    /**
     * 会员简要信息
     */
    @ApiModelProperty(value = "会员简要信息")
    private MemberSimpleDTO member;


    public Integer getStep() {
        return step;
    }

    public void setStep(Integer step) {
        this.step = step;
    }

    public boolean isBonusDifference() {
        return isBonusDifference;
    }

    public void setBonusDifference(boolean bonusDifference) {
        isBonusDifference = bonusDifference;
    }

    public boolean isComplete() {
        return isComplete;
    }

    public void setComplete(boolean complete) {
        isComplete = complete;
    }

    public ConsBonusHistoryDTO getConsBonusHistory() {
        return consBonusHistory;
    }

    public void setConsBonusHistory(ConsBonusHistoryDTO consBonusHistory) {
        this.consBonusHistory = consBonusHistory;
    }

    public ReturnBonusHistoryDTO getReturnBonusHistory() {
        return returnBonusHistory;
    }

    public void setReturnBonusHistory(ReturnBonusHistoryDTO returnBonusHistory) {
        this.returnBonusHistory = returnBonusHistory;
    }

    public MemberSimpleDTO getMember() {
        return member;
    }

    public void setMember(MemberSimpleDTO member) {
        this.member = member;
    }
}
