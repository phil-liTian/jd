package com.jd.mallcoo.service.contract.dto.v1.rule.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 获取一批指定券模板对应的适用商户 接口入参
 */
@ApiModel("获取一批指定券模板对应的适用商户 接口入参")
public class GetJoinShopByRulesRequest {

    @ApiModelProperty(value = "商场ID", required = true)
    private long MallID;

    @ApiModelProperty(value = "券模板编号集合【三选一】", required = false)
    private List<String> RuleNoList;

    @ApiModelProperty(value = "券模板ID集合【三选一】", required = false)
    private List<Long> RuleIDList;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public List<String> getRuleNoList() {
        return RuleNoList;
    }

    public void setRuleNoList(List<String> RuleNoList) {
        this.RuleNoList = RuleNoList;
    }

    public List<Long> getRuleIDList() {
        return RuleIDList;
    }

    public void setRuleIDList(List<Long> RuleIDList) {
        this.RuleIDList = RuleIDList;
    }
}
