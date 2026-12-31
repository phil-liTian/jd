package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model;

import java.util.ArrayList;
import java.util.List;

import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.GetRules_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取可用券模板【出参】
 */
@ApiModel("获取可用券模板【出参】")
public class GetRulesModel {

    @ApiModelProperty(value = "实体集合", required = false)
    private List<GetRules_Out> GetRulesList;

    @ApiModelProperty(value = "符合当前查询条件的总条数", required = false)
    private long Count;

    public GetRulesModel() {
        GetRulesList = new ArrayList<>();
    }

    public List<GetRules_Out> getGetRulesList() {
        return GetRulesList;
    }

    public void setGetRulesList(List<GetRules_Out> GetRulesList) {
        this.GetRulesList = GetRulesList;
    }

    public long getCount() {
        return Count;
    }

    public void setCount(long Count) {
        this.Count = Count;
    }
}
