package com.jd.mallcoo.crm.mp.contract.request.BonusPool;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 删除指定积分清零规则
 * @author gelian
 * @date 2020/9/15 9:48
 */
@ApiModel(value = "删除指定积分清零规则")
public class DeleteBonusClearRuleRequest {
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
