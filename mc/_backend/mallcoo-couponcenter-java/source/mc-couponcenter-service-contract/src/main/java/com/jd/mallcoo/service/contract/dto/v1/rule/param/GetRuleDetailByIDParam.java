package com.jd.mallcoo.service.contract.dto.v1.rule.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据券模板ID获取其对应的券模板详细信息 接口入参DTO
 */
@ApiModel("根据券模板ID获取其对应的券模板详细信息 接口入参DTO")
public class GetRuleDetailByIDParam {

    @ApiModelProperty(value = "券模板ID", required = true)
    private long RuleID;

    public long getRuleID() {
        return RuleID;
    }

    public void setRuleID(long RuleID) {
        this.RuleID = RuleID;
    }
}
