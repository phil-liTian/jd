package com.jd.mallcoo.custom.mp.contract.request.shangjia;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class ParkPointDeductionRuleListReq extends BasePageRequest {

    @ApiModelProperty(value = "规则编号")
    private String ruleNo;

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    /**
     * 规则状态
     * 1：启用
     * 2：下架
     * 3：删除（）
     */
    @ApiModelProperty(value = "规则状态")
    private Integer ruleStatus;

    public Integer getRuleStatus() {
        return ruleStatus;
    }

    public void setRuleStatus(Integer ruleStatus) {
        this.ruleStatus = ruleStatus;
    }
}
