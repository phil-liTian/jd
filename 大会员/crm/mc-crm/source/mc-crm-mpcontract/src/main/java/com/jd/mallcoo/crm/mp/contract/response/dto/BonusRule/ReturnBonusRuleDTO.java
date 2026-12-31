package com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

/**
 * 退货退积分规则标准DTO
 *
 * @author gelian
 * @date 2020/9/8 10:36
 */
@ApiModel(value = "退货退积分规则标准DTO")
public class ReturnBonusRuleDTO {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    private Long id;

    /**
     * 积分池ID from businesspool id
     */
    @ApiModelProperty(value = "积分池ID from businesspool id")
    private Long bonusPoolId;

    /**
     * 可退积分时间（天）
     */
    @ApiModelProperty(value = "可退积分时间（天）")
    private Integer dayLimit;

    /**
     * 积分下限
     */
    @ApiModelProperty(value = "积分下限")
    private BigDecimal minBonus;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getDayLimit() {
        return dayLimit;
    }

    public void setDayLimit(Integer dayLimit) {
        this.dayLimit = dayLimit;
    }

    public BigDecimal getMinBonus() {
        return minBonus;
    }

    public void setMinBonus(BigDecimal minBonus) {
        this.minBonus = minBonus;
    }

    public Long getBonusPoolId() {
        return this.bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }
}
