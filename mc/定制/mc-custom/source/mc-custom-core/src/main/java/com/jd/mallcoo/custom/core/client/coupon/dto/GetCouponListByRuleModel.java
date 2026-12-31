package com.jd.mallcoo.custom.core.client.coupon.dto;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/8/28 14:14
 * @Desc TODO
 */
public class GetCouponListByRuleModel {
    //
    // 摘要:
    //     满足条件的数据总条数（只有第一页的此列值是准确的，分页后此列值不准）
    public long TotalCount;

    //
    // 摘要:
    //     分页ID，用于下一次调用使用
    public long PageID;

    //
    // 摘要:
    //     券信息集合
    public List<GetRuleListByIDReponse> CouponList;
}
