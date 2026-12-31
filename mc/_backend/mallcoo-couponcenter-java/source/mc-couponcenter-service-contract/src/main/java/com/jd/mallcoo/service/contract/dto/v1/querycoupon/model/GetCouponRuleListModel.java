package com.jd.mallcoo.service.contract.dto.v1.querycoupon.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.GetCouponRuleList_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 获取券模板集合 出参
 */
@ApiModel("获取券模板集合 出参")
public class GetCouponRuleListModel {

    @ApiModelProperty(value = "实体集合", required = false)
    private List<GetCouponRuleList_Out> GetCouponRuleOutList;

    public List<GetCouponRuleList_Out> getGetCouponRuleOutList() {
        return GetCouponRuleOutList;
    }

    public void setGetCouponRuleOutList(List<GetCouponRuleList_Out> getCouponRuleOutList) {
        GetCouponRuleOutList = getCouponRuleOutList;
    }
}
