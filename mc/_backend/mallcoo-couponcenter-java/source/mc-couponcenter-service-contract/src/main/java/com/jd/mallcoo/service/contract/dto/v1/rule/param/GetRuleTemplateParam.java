package com.jd.mallcoo.service.contract.dto.v1.rule.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取券模板展示模板数据 入参
 */
@ApiModel("获取券模板展示模板数据 入参")
public class GetRuleTemplateParam {

    @ApiModelProperty(value = "集团ID【集团业务必填，否则请勿传入】", required = false)
    private long GroupID;

    @ApiModelProperty(value = "商场ID【商场业务必填，集团业务请勿传入】", required = false)
    private long MallID;

    @ApiModelProperty(value = "券模板ID【与 PICMID 二选一】", required = false)
    private long RuleID;

    @ApiModelProperty(value = "投放ID【与 RuleID 二选一】", required = false)
    private long PICMID;

    public long getGroupID() {
        return GroupID;
    }

    public void setGroupID(long GroupID) {
        this.GroupID = GroupID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getRuleID() {
        return RuleID;
    }

    public void setRuleID(long RuleID) {
        this.RuleID = RuleID;
    }

    public long getPICMID() {
        return PICMID;
    }

    public void setPICMID(long PICMID) {
        this.PICMID = PICMID;
    }
}
