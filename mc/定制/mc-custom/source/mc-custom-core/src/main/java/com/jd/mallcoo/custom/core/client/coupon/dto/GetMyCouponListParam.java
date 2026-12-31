package com.jd.mallcoo.custom.core.client.coupon.dto;

public class GetMyCouponListParam extends GetMyCouponListBaseParam {

    /**
     * 每页展示条数【必填，最多每页展示 200 条】
     */
    public Integer PageSize;

    /**
     * 当前页最小ID【必填】[因为是倒序](首页则填写0)
     */
    public Long MinID;
    /**
     * 分页方式（1：按照页，2：按照页码页）
     *
     * 可用券查询，如果你用的ID分页，那么就是发券日期倒序的
     * 如果用的是页码，默认就是根据到期时间正序排列的，也即是即将过期的展示在最上面
     *
     * pageType == 2时：ReceiveTimeSort：根据券领取时间排序（1正序，2倒序）、QverdueTimeSort ： 根据券过期时间排序（1|正序，2|倒序）
     *
     */
    public Integer PageType;
    public Integer PageIndex;

    public Integer ReceiveTimeSort;
    public Integer OverdueTimeSort;
}
