package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

@ApiModel(value = "会员积分变更List")
public class BonusHistoryListDTO {
    @ApiModelProperty(value = "积分变更历史")
    public List<BonusHistoryDTO> bonusHistoryList;

    @ApiModelProperty(value = "积分总额")
    public BigDecimal bonus;

    @ApiModelProperty(value = "剩余活动积分")
    public BigDecimal activeBonus;

    public List<BonusHistoryDTO> getBonusHistoryList() {
        return bonusHistoryList;
    }

    public void setBonusHistoryList(List<BonusHistoryDTO> bonusHistoryList) {
        this.bonusHistoryList = bonusHistoryList;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getActiveBonus() {
        return activeBonus;
    }

    public void setActiveBonus(BigDecimal activeBonus) {
        this.activeBonus = activeBonus;
    }
}
