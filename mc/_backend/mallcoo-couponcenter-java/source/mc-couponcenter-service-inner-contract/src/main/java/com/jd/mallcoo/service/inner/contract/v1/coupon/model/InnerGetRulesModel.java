package com.jd.mallcoo.service.inner.contract.v1.coupon.model;

import com.jd.mallcoo.service.inner.contract.v1.coupon.entity.InnerGetRules_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.ArrayList;
import java.util.List;

/**
 * 获取券信息 内部接口
 */
@ApiModel("获取券信息 内部接口")
public class InnerGetRulesModel {

    @ApiModelProperty(value = "券信息集合", required = false)
    private List<InnerGetRules_Out> GetRulesList;

    @ApiModelProperty(value = "数据总数量", required = false)
    private long Count;

    /**
     * 默认构造函数
     */
    public InnerGetRulesModel() {
        GetRulesList = new ArrayList<>();
    }

    public List<InnerGetRules_Out> getGetRulesList() {
        return GetRulesList;
    }

    public void setGetRulesList(List<InnerGetRules_Out> GetRulesList) {
        this.GetRulesList = GetRulesList;
    }

    public long getCount() {
        return Count;
    }

    public void setCount(long Count) {
        this.Count = Count;
    }
}
