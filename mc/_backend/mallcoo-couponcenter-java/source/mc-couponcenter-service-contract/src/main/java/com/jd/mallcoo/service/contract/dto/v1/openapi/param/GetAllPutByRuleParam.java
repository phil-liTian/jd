package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取指定券模板下所有的投放信息 入参
 */
@ApiModel("获取指定券模板下所有的投放信息 入参")
public class GetAllPutByRuleParam {

    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID", required = true)
    private long MallID;

    /**
     * 券模板编号
     */
    @ApiModelProperty(value = "券模板编号", required = true)
    private String RuleNo;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String ruleNo) {
        RuleNo = ruleNo;
    }
}
