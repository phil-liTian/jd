package com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

/**
 * 消费积分全局配置DTO
 *
 * @author gelian
 * @date 2020/9/16 16:30
 */
@ApiModel(value = "消费积分全局配置DTO")
public class BonusRuleSettingDTO {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    private Long id;

    /**
     * 额外赠送最大积分值
     */
    @ApiModelProperty(value = "主键")
    private BigDecimal extraMaxBonus;

    /**
     * 最大倍数
     */
    @ApiModelProperty(value = "主键")
    private Integer maxMultple;

    /**
     * 活动规则版本，1：代表老规则，2：代表新规则
     */
    @ApiModelProperty(value = "活动规则版本，1：代表老规则，2：代表新规则")
    private Integer activityRulesVersion;

    public Long getId() {
        return this.id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public BigDecimal getExtraMaxBonus() {
        return this.extraMaxBonus;
    }

    public void setExtraMaxBonus(BigDecimal extraMaxBonus) {
        this.extraMaxBonus = extraMaxBonus;
    }

    public Integer getMaxMultple() {
        return this.maxMultple;
    }

    public void setMaxMultple(Integer maxMultple) {
        this.maxMultple = maxMultple;
    }

    public Integer getActivityRulesVersion() {
        return activityRulesVersion;
    }

    public void setActivityRulesVersion(Integer activityRulesVersion) {
        this.activityRulesVersion = activityRulesVersion;
    }
}
