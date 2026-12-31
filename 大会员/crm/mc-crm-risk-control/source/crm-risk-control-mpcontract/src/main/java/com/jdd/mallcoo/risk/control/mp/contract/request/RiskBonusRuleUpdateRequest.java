package com.jdd.mallcoo.risk.control.mp.contract.request;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
public class RiskBonusRuleUpdateRequest extends RiskBonusRuleInsertRequest {
    /**
     * 异常积分规则id
     */
    @NotNull
    @ApiModelProperty(value = "异常积分规则id", required = true)
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
