package com.jd.mallcoo.crm.mp.contract.request.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 获取消费积分活动规则DTO
 * @author gelian
 * @date 2020/9/14 20:32
 */
@ApiModel(value = "获取消费积分活动规则DTO")
public class GetActivityRuleDetailRequest {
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
