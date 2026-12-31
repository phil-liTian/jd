package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

import java.util.List;


public class GetCouponRuleListParam {

    //
    // 摘要:
    //     实体集合
    public List<GetCouponRuleList_In> GetCouponRuleInList;

    public static class GetCouponRuleList_In
    {
        //
        // 摘要:
        //     券模板ID
        public long CVRID;
        //
        // 摘要:
        //     投放ID
        public long PutInID;
    }
    
}
