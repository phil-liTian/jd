package com.jd.mallcoo.service.contract.dto.v1.rule.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取指定集团券模板下分配到商场的券模板基础信息 接口入参
 */
@ApiModel("获取指定集团券模板下分配到商场的券模板基础信息 接口入参")
public class GetDistributionForGroupRuleRequest {

    @ApiModelProperty(value = "集团券模板编号【必填】", required = true)
    private String GroupRuleNo;

    @ApiModelProperty(value = "商场ID【选填，传了表示查该商场的，不传表示查所有商场的】", required = false)
    private long MallID;

    public String getGroupRuleNo() {
        return GroupRuleNo;
    }

    public void setGroupRuleNo(String GroupRuleNo) {
        this.GroupRuleNo = GroupRuleNo;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }
}
