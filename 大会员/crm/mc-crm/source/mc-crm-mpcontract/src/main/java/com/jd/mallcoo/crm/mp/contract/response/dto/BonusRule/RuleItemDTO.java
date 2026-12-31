package com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

/**
 * 积分规则明细DTO
 * @author gelian
 * @date 2020/9/8 20:23
 */
@ApiModel(value = "消费积分规则标准DTO")
public class RuleItemDTO {
    /**
     * 序号：1,2,3,4
     */
    @ApiModelProperty(value = "序号：1,2,3,4")
    private Long id;

    /**
     * 规则ID
     */
    @ApiModelProperty(value = "规则ID")
    private long bonusRuleId;

    /**
     * 单笔销售金额（左开>）
     */
    @ApiModelProperty(value = "单笔销售金额（左开>）")
    private BigDecimal beginTotalAmount;

    /**
     * 单笔销售金额（右闭<=）
     */
    @ApiModelProperty(value = "单笔销售金额（右闭<=）")
    private BigDecimal endTotalAmount;

    /**
     * 单位
     */
    @ApiModelProperty(value = "单位")
    private BigDecimal unit;

    /**
     * 单位积分（每消费x钱获得y积分，x就是单位，y就是单位积分）
     */
    @ApiModelProperty(value = "单位积分（每消费x钱获得y积分，x就是单位，y就是单位积分）")
    private BigDecimal bonus;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public long getBonusRuleId() {
        return bonusRuleId;
    }

    public void setBonusRuleId(long bonusRuleId) {
        this.bonusRuleId = bonusRuleId;
    }

    public BigDecimal getBeginTotalAmount() {
        return beginTotalAmount;
    }

    public void setBeginTotalAmount(BigDecimal beginTotalAmount) {
        this.beginTotalAmount = beginTotalAmount;
    }

    public BigDecimal getEndTotalAmount() {
        return endTotalAmount;
    }

    public void setEndTotalAmount(BigDecimal endTotalAmount) {
        this.endTotalAmount = endTotalAmount;
    }

    public BigDecimal getUnit() {
        return unit;
    }

    public void setUnit(BigDecimal unit) {
        this.unit = unit;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }
}
