package com.jd.mallcoo.crm.mp.contract.request.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 获取指定消费积分规则
 * @author gelian
 * @date 2020/9/14 20:28
 */
@ApiModel(value = "获取指定消费积分规则")
public class GetBonusConsumeRuleRequest {
    /**
     * 主键
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "主键", required = false)
    private Long id;

    public Long getId() {
        return this.id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
