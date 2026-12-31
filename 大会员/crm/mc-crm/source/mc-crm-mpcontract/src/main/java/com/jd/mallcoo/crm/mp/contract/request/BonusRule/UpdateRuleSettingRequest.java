package com.jd.mallcoo.crm.mp.contract.request.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;

/**
 * 编辑消费积分全局配置接口入参
 *
 * @author gelian
 * @date 2020/9/16 16:34
 */
@ApiModel(value = "编辑消费积分全局配置接口入参")
public class UpdateRuleSettingRequest {
    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;

    /**
     * 项目id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;

    /**
     * 额外赠送最大积分值
     */
    @ApiModelProperty(value = "主键",required = false)
    private BigDecimal extraMaxBonus;

    /**
     * 最大倍数
     */
    @ApiModelProperty(value = "主键",required = false)
    private Integer maxMultple;

    public Long getGroupId() {
        return this.groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return this.projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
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
}
