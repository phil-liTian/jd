package com.jd.paas.custom.service.core.client.coupon.dto;

public class GetMyCouponListParam extends GetMyCouponListBaseParam {

    /**
     * 每页展示条数【必填，最多每页展示 200 条】
     */
    public Integer PageSize;

    /**
     * 当前页最小ID【必填】[因为是倒序](首页则填写0)
     */
    public Long MinID;
    public Integer PageType;
    public Integer PageIndex;
}
