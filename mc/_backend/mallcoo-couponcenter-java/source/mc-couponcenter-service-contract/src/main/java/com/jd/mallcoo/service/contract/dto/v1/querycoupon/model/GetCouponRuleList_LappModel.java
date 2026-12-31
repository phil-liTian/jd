package com.jd.mallcoo.service.contract.dto.v1.querycoupon.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.GetCouponRuleList_Lapp_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 获取可以显示在前台的卡券模板集合【C端接口】
 */
@ApiModel("获取可以显示在前台的卡券模板集合【C端接口】")
public class GetCouponRuleList_LappModel {

    @ApiModelProperty(value = "实体集合", required = false)
    private List<GetCouponRuleList_Lapp_Out> GetCouponRuleList_LappOutList;

    public List<GetCouponRuleList_Lapp_Out> getGetCouponRuleList_LappOutList() {
        return GetCouponRuleList_LappOutList;
    }

    public void setGetCouponRuleList_LappOutList(List<GetCouponRuleList_Lapp_Out> getCouponRuleList_LappOutList) {
        GetCouponRuleList_LappOutList = getCouponRuleList_LappOutList;
    }
}
