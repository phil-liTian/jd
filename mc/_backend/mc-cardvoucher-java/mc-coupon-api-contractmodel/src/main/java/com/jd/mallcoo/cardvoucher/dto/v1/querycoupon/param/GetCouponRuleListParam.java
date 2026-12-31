package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param;

import java.util.List;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GetCouponRuleListIn;

/**
 * 获取券模板集合 入参
 */
public class GetCouponRuleListParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 实体集合
     */
    private List<GetCouponRuleListIn> GetCouponRuleInList;

    public List<GetCouponRuleListIn> getGetCouponRuleInList() {
        return GetCouponRuleInList;
    }

    public void setGetCouponRuleInList(List<GetCouponRuleListIn> getCouponRuleInList) {
        GetCouponRuleInList = getCouponRuleInList;
    }
}