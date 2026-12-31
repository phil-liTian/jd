package com.jd.mallcoo.service.contract.dto.v1.rule.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 根据券模板ID集合获取其对应的券模板信息集合 接口入参DTO
 */
@ApiModel("根据券模板ID集合获取其对应的券模板信息集合 接口入参DTO")
public class GetRuleListByIDsParam {

    @ApiModelProperty(value = "券模板ID集合", required = true)
    private List<Long> RuleIDs;

    public List<Long> getRuleIDs() {
        return RuleIDs;
    }

    public void setRuleIDs(List<Long> RuleIDs) {
        this.RuleIDs = RuleIDs;
    }
}
