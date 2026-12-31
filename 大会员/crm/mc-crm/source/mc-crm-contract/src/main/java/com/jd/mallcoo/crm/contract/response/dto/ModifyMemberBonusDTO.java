package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

/**
 * 积分变更
 */
@ApiModel(value = "积分变更")
public class ModifyMemberBonusDTO {
    public ModifyMemberBonusDTO() {
        totalBonus = BigDecimal.ZERO;
        bonus = BigDecimal.ZERO;
        getBonus = BigDecimal.ZERO;
    }

    @ApiModelProperty(value = "历史总积分(异步加积分该值无效)")
    public BigDecimal totalBonus;

    @ApiModelProperty(value = "当前可用积分(异步加积分该值无效)")
    public BigDecimal bonus;

    @ApiModelProperty(value = "本次获取积分")
    public BigDecimal getBonus;

    @ApiModelProperty(value = "积分计算详情")
    public String bonusCalculateDetail;


    @ApiModelProperty(value = "会员卡号")
    public String cardNO;


    @ApiModelProperty(value = "手机号码")
    public String mobile;

    @ApiModelProperty(value = "是否超上限")
    public boolean isUpLimit;

    /**
     * 卡级Id
     */
    @ApiModelProperty(value = "卡级Id")
    public Long cardTypeId;

    /**
     * 基础消费积分
     */
    @ApiModelProperty(value = "基础消费积分")
    public BigDecimal basicConsumeBonus;

    /**
     * 命中消费活动规则2
     */
    @ApiModelProperty(value = "命中消费活动规则2")
    public List<BonusActivityRuleInfoDTO> bonusActivityRuleInfoList;

    public List<BonusActivityRuleInfoDTO> getBonusActivityRuleInfoList() {
        return bonusActivityRuleInfoList;
    }

    public void setBonusActivityRuleInfoList(List<BonusActivityRuleInfoDTO> bonusActivityRuleInfoList) {
        this.bonusActivityRuleInfoList = bonusActivityRuleInfoList;
    }

    public boolean isUpLimit() {
        return isUpLimit;
    }

    public void setUpLimit(boolean upLimit) {
        isUpLimit = upLimit;
    }

    public BigDecimal getTotalBonus() {
        return totalBonus;
    }

    public void setTotalBonus(BigDecimal totalBonus) {
        this.totalBonus = totalBonus;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getGetBonus() {
        return getBonus;
    }

    public void setGetBonus(BigDecimal getBonus) {
        this.getBonus = getBonus;
    }

    public String getBonusCalculateDetail() {
        return bonusCalculateDetail;
    }

    public void setBonusCalculateDetail(String bonusCalculateDetail) {
        this.bonusCalculateDetail = bonusCalculateDetail;
    }

    public String getCardNO() {
        return cardNO;
    }

    public void setCardNO(String cardNO) {
        this.cardNO = cardNO;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public BigDecimal getBasicConsumeBonus() {
        return basicConsumeBonus;
    }

    public void setBasicConsumeBonus(BigDecimal basicConsumeBonus) {
        this.basicConsumeBonus = basicConsumeBonus;
    }
}
