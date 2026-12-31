package com.jd.mallcoo.service.contract.dto.v1.querycoupon.param;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.GetCouponRuleList_In;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 获取卡券规则列表 入参
 */
@ApiModel("获取卡券规则列表 入参")
public class GetCouponRuleListParam {
    @ApiModelProperty(value = "实体集合", required = true)
    private List<GetCouponRuleList_In> GetCouponRuleInList;

    public List<GetCouponRuleList_In> getGetCouponRuleInList() {
        return GetCouponRuleInList;
    }

    public void setGetCouponRuleInList(List<GetCouponRuleList_In> GetCouponRuleInList) {
        this.GetCouponRuleInList = GetCouponRuleInList;
    }
}
